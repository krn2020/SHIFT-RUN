using NUnit.Framework;
using ShiftRun.Input;
using UnityEngine;

namespace ShiftRun.Tests.EditMode
{
    /// <summary>Pure math tests for tilt calculation, neutral calibration and balance normalisation.</summary>
    public sealed class TiltBalanceMathTests
    {
        private static readonly Quaternion Identity = Quaternion.identity;

        [Test]
        public void Attitude_IdentityNeutral_ReadsZeroRoll()
        {
            bool valid = TiltBalanceMath.TryRollDegreesFromAttitude(Identity, Identity, out float roll);

            Assert.IsTrue(valid);
            Assert.AreEqual(0f, roll, 0.001f);
        }

        [Test]
        public void Attitude_TiltTopRight_IsPositiveRoll()
        {
            Quaternion tiltedRight = Quaternion.AngleAxis(-20f, Vector3.forward);

            bool valid = TiltBalanceMath.TryRollDegreesFromAttitude(Identity, tiltedRight, out float roll);

            Assert.IsTrue(valid);
            Assert.AreEqual(20f, roll, 0.001f, "Top of the device tilted right must steer right (positive).");
        }

        [Test]
        public void Attitude_TiltTopLeft_IsNegativeRoll()
        {
            Quaternion tiltedLeft = Quaternion.AngleAxis(20f, Vector3.forward);

            bool valid = TiltBalanceMath.TryRollDegreesFromAttitude(Identity, tiltedLeft, out float roll);

            Assert.IsTrue(valid);
            Assert.AreEqual(-20f, roll, 0.001f, "Top of the device tilted left must steer left (negative).");
        }

        [Test]
        public void Attitude_NeutralCalibrationRemovesHeldOffset()
        {
            Quaternion neutral = Quaternion.Euler(0f, 25f, -12f);
            Quaternion current = neutral * Quaternion.AngleAxis(-15f, Vector3.forward);

            bool valid = TiltBalanceMath.TryRollDegreesFromAttitude(neutral, current, out float roll);

            Assert.IsTrue(valid);
            Assert.AreEqual(15f, roll, 0.01f, "Roll must be measured relative to the calibrated neutral pose.");
        }

        [Test]
        public void Attitude_InvalidQuaternion_IsRejected()
        {
            bool zeroValid = TiltBalanceMath.TryRollDegreesFromAttitude(Identity, new Quaternion(0f, 0f, 0f, 0f), out float zeroRoll);
            Assert.IsFalse(zeroValid);
            Assert.AreEqual(0f, zeroRoll);

            bool nanValid = TiltBalanceMath.TryRollDegreesFromAttitude(Identity, new Quaternion(float.NaN, 0f, 0f, 1f), out float nanRoll);
            Assert.IsFalse(nanValid);
            Assert.AreEqual(0f, nanRoll);

            Assert.IsFalse(TiltBalanceMath.IsValidQuaternion(new Quaternion(0f, 0f, 0f, 0f)));
            Assert.IsTrue(TiltBalanceMath.IsValidQuaternion(Identity));
        }

        [Test]
        public void Attitude_RightAxisPointingOutOfScreen_HasNoPlanarRoll()
        {
            Quaternion yawed = Quaternion.AngleAxis(90f, Vector3.up);

            bool valid = TiltBalanceMath.TryRollDegreesFromAttitude(Identity, yawed, out float roll);

            Assert.IsFalse(valid, "A right axis pointing along screen normal cannot be projected to a roll angle.");
            Assert.AreEqual(0f, roll);
        }

        [Test]
        public void Accelerometer_UprightNeutral_ReadsZeroRoll()
        {
            bool valid = TiltBalanceMath.TryRollDegreesFromAcceleration(new Vector3(0f, -1f, 0f), out float roll);

            Assert.IsTrue(valid);
            Assert.AreEqual(0f, roll, 0.001f);
        }

        [Test]
        public void Accelerometer_TiltTopRight_IsPositiveRoll()
        {
            const float degrees = 25f;
            float radians = degrees * Mathf.Deg2Rad;
            var gravity = new Vector3(Mathf.Sin(radians), -Mathf.Cos(radians), 0f);

            bool valid = TiltBalanceMath.TryRollDegreesFromAcceleration(gravity, out float roll);

            Assert.IsTrue(valid);
            Assert.AreEqual(degrees, roll, 0.001f, "Gravity tilted toward device +X means the top is tilted right.");
        }

        [Test]
        public void Accelerometer_TiltTopLeft_IsNegativeRoll()
        {
            const float degrees = 25f;
            float radians = degrees * Mathf.Deg2Rad;
            var gravity = new Vector3(-Mathf.Sin(radians), -Mathf.Cos(radians), 0f);

            bool valid = TiltBalanceMath.TryRollDegreesFromAcceleration(gravity, out float roll);

            Assert.IsTrue(valid);
            Assert.AreEqual(-degrees, roll, 0.001f);
        }

        [Test]
        public void Accelerometer_FlatOrInvalidReading_IsRejected()
        {
            Assert.IsFalse(TiltBalanceMath.TryRollDegreesFromAcceleration(new Vector3(0f, 0f, -1f), out float flatRoll));
            Assert.AreEqual(0f, flatRoll);
            Assert.IsFalse(TiltBalanceMath.TryRollDegreesFromAcceleration(Vector3.zero, out float zeroRoll));
            Assert.AreEqual(0f, zeroRoll);
            Assert.IsFalse(TiltBalanceMath.TryRollDegreesFromAcceleration(new Vector3(float.NaN, -1f, 0f), out float nanRoll));
            Assert.AreEqual(0f, nanRoll);
        }

        [Test]
        public void RelativeAngle_HandlesWrapAround()
        {
            Assert.AreEqual(20f, TiltBalanceMath.RelativeAngle(170f, -170f), 0.001f);
            Assert.AreEqual(-20f, TiltBalanceMath.RelativeAngle(-170f, 170f), 0.001f);
            Assert.AreEqual(0f, TiltBalanceMath.RelativeAngle(15f, 15f), 0.001f);
        }

        [Test]
        public void NormalizeTilt_RespectsDeadZoneAndFullScale()
        {
            Assert.AreEqual(0f, TiltBalanceMath.NormalizeTilt(0f, 4f, 30f, 1f, false), 0.0001f);
            Assert.AreEqual(0f, TiltBalanceMath.NormalizeTilt(4f, 4f, 30f, 1f, false), 0.0001f, "Dead zone boundary is ignored.");
            Assert.AreEqual(0f, TiltBalanceMath.NormalizeTilt(-4f, 4f, 30f, 1f, false), 0.0001f);

            const float mid = 17f; // (17 - 4) / (30 - 4) = 0.5
            Assert.AreEqual(0.5f, TiltBalanceMath.NormalizeTilt(mid, 4f, 30f, 1f, false), 0.0001f);
            Assert.AreEqual(-0.5f, TiltBalanceMath.NormalizeTilt(-mid, 4f, 30f, 1f, false), 0.0001f);
            Assert.AreEqual(1f, TiltBalanceMath.NormalizeTilt(30f, 4f, 30f, 1f, false), 0.0001f);
            Assert.AreEqual(-1f, TiltBalanceMath.NormalizeTilt(-30f, 4f, 30f, 1f, false), 0.0001f);
            Assert.AreEqual(1f, TiltBalanceMath.NormalizeTilt(80f, 4f, 30f, 1f, false), 0.0001f, "Full range is clamped.");
            Assert.AreEqual(-1f, TiltBalanceMath.NormalizeTilt(-80f, 4f, 30f, 1f, false), 0.0001f);
        }

        [Test]
        public void NormalizeTilt_AppliesSensitivityAndInversion()
        {
            Assert.AreEqual(0.25f, TiltBalanceMath.NormalizeTilt(17f, 4f, 30f, 0.5f, false), 0.0001f);
            Assert.AreEqual(1f, TiltBalanceMath.NormalizeTilt(30f, 4f, 30f, 2.5f, false), 0.0001f, "Sensitivity must not exceed 1.");
            Assert.AreEqual(-0.5f, TiltBalanceMath.NormalizeTilt(17f, 4f, 30f, 1f, true), 0.0001f);
            Assert.AreEqual(0.5f, TiltBalanceMath.NormalizeTilt(-17f, 4f, 30f, 1f, true), 0.0001f);
        }

        [Test]
        public void NormalizeTilt_HandlesInvalidInputAndDegenerateRanges()
        {
            Assert.AreEqual(0f, TiltBalanceMath.NormalizeTilt(float.NaN, 4f, 30f, 1f, false), 0.0001f);
            Assert.AreEqual(0f, TiltBalanceMath.NormalizeTilt(float.PositiveInfinity, 4f, 30f, 1f, false), 0.0001f);
            Assert.AreEqual(0f, TiltBalanceMath.NormalizeTilt(10f, 4f, 30f, 0f, false), 0.0001f);
            Assert.AreEqual(1f, TiltBalanceMath.NormalizeTilt(20f, 10f, 5f, 1f, false), 0.0001f, "Invalid fullScale must not divide by zero.");
        }
    }
}
