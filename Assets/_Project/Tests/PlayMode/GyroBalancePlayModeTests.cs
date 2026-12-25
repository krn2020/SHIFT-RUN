using System.Collections;
using NUnit.Framework;
using ShiftRun.Core;
using ShiftRun.Input;
using ShiftRun.Save;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.TestTools;

namespace ShiftRun.Tests.PlayMode
{
    /// <summary>
    /// Tilt input integration: attitude sensor, accelerometer fallback, no-sensor touch fallback,
    /// neutral calibration, touch priority and sensor lifecycle across pause/resume/disable.
    /// </summary>
    public sealed class GyroBalancePlayModeTests
    {
        private PlayModeHarness _h;
        private AttitudeSensor _attitude;
        private Accelerometer _accelerometer;

        [SetUp]
        public void SetUp()
        {
            _h = new PlayModeHarness();
        }

        [UnityTearDown]
        public IEnumerator TearDown()
        {
            if (_attitude != null && _attitude.added)
            {
                InputSystem.RemoveDevice(_attitude);
            }

            if (_accelerometer != null && _accelerometer.added)
            {
                InputSystem.RemoveDevice(_accelerometer);
            }

            _attitude = null;
            _accelerometer = null;
            _h.Dispose();
            yield return null;
        }

        [UnityTest]
        public IEnumerator Attitude_TiltRightAndLeft_DrivesBalance_AndReleasesSensor()
        {
            InputManager input = _h.CreateInputManager();
            _attitude = InputSystem.AddDevice<AttitudeSensor>("TestAttitude");
            InputSystem.DisableDevice(_attitude);
            yield return null;

            Assert.IsTrue(input.GyroAvailable, "Attitude sensor must make tilt input available.");
            Assert.IsFalse(_attitude.enabled, "Sensor must stay off until a balance segment requests it.");
            Assert.AreEqual(0f, input.BalanceInput);

            input.RequestGyro(true);
            Assert.IsTrue(input.GyroRequested);
            Assert.IsTrue(_attitude.enabled, "RequestGyro(true) must enable the attitude sensor.");

            _attitude.attitude.QueueValueChange(Quaternion.identity);
            yield return null;
            Assert.AreEqual(0f, input.BalanceInput, 0.0001f, "First fresh sample must calibrate as neutral.");

            _attitude.attitude.QueueValueChange(Quaternion.AngleAxis(-20f, Vector3.forward));
            yield return null;
            float expected = ExpectedBalance(20f);
            Assert.Greater(expected, 0.1f);
            Assert.AreEqual(expected, input.BalanceInput, 0.02f, "Tilting the top of the device right must produce positive balance.");

            _attitude.attitude.QueueValueChange(Quaternion.AngleAxis(20f, Vector3.forward));
            yield return null;
            Assert.AreEqual(-expected, input.BalanceInput, 0.02f, "Tilting the top of the device left must produce negative balance.");

            _attitude.attitude.QueueValueChange(Quaternion.AngleAxis(-2f, Vector3.forward));
            yield return null;
            Assert.AreEqual(0f, input.BalanceInput, 0.0001f, "Tilt inside the dead zone must read zero.");

            input.RequestGyro(false);
            Assert.IsFalse(input.GyroRequested);
            Assert.IsFalse(_attitude.enabled, "RequestGyro(false) must power down the sensor.");
            Assert.AreEqual(0f, input.BalanceInput);
        }

        [UnityTest]
        public IEnumerator Attitude_UsesRelativeTiltFromCalibratedNeutral()
        {
            InputManager input = _h.CreateInputManager();
            _attitude = InputSystem.AddDevice<AttitudeSensor>("TestAttitude");
            input.RequestGyro(true);

            Quaternion neutral = Quaternion.Euler(0f, 20f, -12f);
            _attitude.attitude.QueueValueChange(neutral);
            yield return null;
            yield return null;
            Assert.AreEqual(0f, input.BalanceInput, 0.0001f, "Calibrated neutral pose must read zero even when physically tilted.");

            _attitude.attitude.QueueValueChange(neutral * Quaternion.AngleAxis(-18f, Vector3.forward));
            yield return null;
            Assert.AreEqual(ExpectedBalance(18f), input.BalanceInput, 0.02f, "Tilt must be measured relative to the calibrated neutral pose.");
        }

        [UnityTest]
        public IEnumerator Accelerometer_IsUsedWhenAttitudeIsUnavailable()
        {
            InputManager input = _h.CreateInputManager();
            _accelerometer = InputSystem.AddDevice<Accelerometer>("TestAccelerometer");
            InputSystem.DisableDevice(_accelerometer);
            yield return null;

            Assert.IsTrue(input.GyroAvailable, "Accelerometer must be accepted as a tilt fallback.");
            Assert.IsFalse(_accelerometer.enabled);

            input.RequestGyro(true);
            Assert.IsTrue(_accelerometer.enabled, "RequestGyro(true) must enable the accelerometer fallback.");

            _accelerometer.acceleration.QueueValueChange(new Vector3(0f, -1f, 0f));
            yield return null;
            yield return null;
            Assert.AreEqual(0f, input.BalanceInput, 0.0001f, "Upright gravity reading must calibrate as neutral.");

            const float degrees = 25f;
            float radians = degrees * Mathf.Deg2Rad;
            _accelerometer.acceleration.QueueValueChange(new Vector3(Mathf.Sin(radians), -Mathf.Cos(radians), 0f));
            yield return null;
            Assert.AreEqual(ExpectedBalance(degrees), input.BalanceInput, 0.02f, "Gravity tilt to the right must produce positive balance.");

            _accelerometer.acceleration.QueueValueChange(new Vector3(-Mathf.Sin(radians), -Mathf.Cos(radians), 0f));
            yield return null;
            Assert.AreEqual(-ExpectedBalance(degrees), input.BalanceInput, 0.02f, "Gravity tilt to the left must produce negative balance.");

            _accelerometer.acceleration.QueueValueChange(new Vector3(0f, 0f, -1f));
            yield return null;
            Assert.AreEqual(0f, input.BalanceInput, 0.0001f, "Flat device orientation has no usable roll and must read zero.");

            input.RequestGyro(false);
            Assert.IsFalse(_accelerometer.enabled, "RequestGyro(false) must power down the accelerometer.");
            Assert.AreEqual(0f, input.BalanceInput);
        }

        [UnityTest]
        public IEnumerator NoSensor_GyroUnavailable_AndTouchFallbackStillWorks()
        {
            InputManager input = _h.CreateInputManager();
            bool noSensor = AttitudeSensor.current == null && Accelerometer.current == null;
            if (noSensor)
            {
                Assert.IsFalse(input.GyroAvailable, "Without sensors tilt input must be reported unavailable.");
            }

            input.RequestGyro(true);
            yield return null;
            Assert.AreEqual(0f, input.BalanceInput);

            input.SetTouchBalance(0.6f);
            yield return null;
            Assert.AreEqual(0.6f, input.BalanceInput, 0.0001f, "Touch fallback must work regardless of sensor availability.");

            _attitude = InputSystem.AddDevice<AttitudeSensor>("TestAttitude");
            yield return null;
            Assert.IsTrue(input.GyroAvailable, "Sensor added after request must become available.");
            Assert.IsTrue(_attitude.enabled, "Sensor added while balancing must be enabled for the active request.");
            _attitude.attitude.QueueValueChange(Quaternion.identity);
            yield return null;
            _attitude.attitude.QueueValueChange(Quaternion.AngleAxis(-25f, Vector3.forward));
            yield return null;
            Assert.AreEqual(0.6f, input.BalanceInput, 0.0001f, "Touch input must take priority over tilt.");

            input.ClearTouchBalance();
            _attitude.attitude.QueueValueChange(Quaternion.identity);
            yield return null;
            yield return null;
            Assert.AreEqual(0f, input.BalanceInput, 0.0001f, "Neutral sample after touch release must calibrate to zero.");
            _attitude.attitude.QueueValueChange(Quaternion.AngleAxis(-25f, Vector3.forward));
            yield return null;
            Assert.AreEqual(ExpectedBalance(25f), input.BalanceInput, 0.02f, "Tilt must resume after touch is released.");

            input.RequestGyro(false);
        }

        [UnityTest]
        public IEnumerator PauseAndResume_DisablesSensorAndRecalibratesNeutral()
        {
            GameFlow flow = _h.CreateFlow();
            InputManager input = _h.CreateInputManager();
            _attitude = InputSystem.AddDevice<AttitudeSensor>("TestAttitude");
            yield return _h.StartRunning(flow);

            input.RequestGyro(true);
            _attitude.attitude.QueueValueChange(Quaternion.identity);
            yield return null;
            yield return null;
            _attitude.attitude.QueueValueChange(Quaternion.AngleAxis(-20f, Vector3.forward));
            yield return null;
            Assert.Greater(input.BalanceInput, 0.1f);

            flow.PauseRun();
            yield return null;
            Assert.IsFalse(_attitude.enabled, "Pausing must power down the tilt sensor.");
            Assert.IsTrue(input.GyroRequested, "Balance request must survive a pause.");
            Assert.AreEqual(0f, input.BalanceInput, 0.0001f);

            flow.ResumeRun();
            _attitude.attitude.QueueValueChange(Quaternion.AngleAxis(-10f, Vector3.forward));
            yield return null;
            yield return null;
            Assert.IsTrue(_attitude.enabled, "Resuming must re-enable the tilt sensor.");
            Assert.AreEqual(0f, input.BalanceInput, 0.0001f, "Resume must recalibrate the neutral pose.");

            _attitude.attitude.QueueValueChange(Quaternion.AngleAxis(-30f, Vector3.forward));
            yield return null;
            Assert.AreEqual(ExpectedBalance(20f), input.BalanceInput, 0.02f, "Tilt after resume must be relative to the new neutral.");
        }

        [UnityTest]
        public IEnumerator OnDisable_ReleasesSensorAndClearsRequest()
        {
            InputManager input = _h.CreateInputManager();
            _attitude = InputSystem.AddDevice<AttitudeSensor>("TestAttitude");
            yield return null;

            input.RequestGyro(true);
            Assert.IsTrue(_attitude.enabled);

            input.gameObject.SetActive(false);
            yield return null;
            Assert.IsFalse(input.GyroRequested, "Disabling input must clear the gyro request.");
            Assert.IsFalse(_attitude.enabled, "Disabling input must power down the sensor.");
        }

        private static float ExpectedBalance(float tiltDegrees)
        {
            float sensitivity = 1f;
            bool invert = false;
            if (GameServices.Instance != null)
            {
                GameSettings settings = GameServices.Instance.Settings.Current;
                sensitivity *= settings.GyroSensitivity;
                invert = settings.InvertGyro;
            }

            return TiltBalanceMath.NormalizeTilt(tiltDegrees, 4f, 30f, sensitivity, invert);
        }
    }
}
