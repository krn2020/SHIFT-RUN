using System;
using ShiftRun.Core;
using UnityEngine;
using UnityEngine.InputSystem;

namespace ShiftRun.Input
{
    /// <summary>
    /// Single input layer: turns touch swipes, UI buttons, keyboard (editor fallback) and device
    /// tilt (attitude sensor with accelerometer fallback) into <see cref="RunnerCommand"/> events
    /// and a normalised balance value.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class InputManager : MonoBehaviour
    {
        public const float TouchBalanceThreshold = 0.01f;

        public static InputManager Instance { get; private set; }

        [SerializeField] private InputConfig config;

        private SwipeGestureDetector _swipe;
        private bool _pendingCommandQueued;
        private RunnerCommand _pendingCommand;
        private float _touchBalance;
        private bool _gyroRequested;
        private bool _subscribedToFlow;

        private InputDevice _enabledSensor;
        private bool _enabledSensorIsAttitude;
        private bool _needsCalibration;
        private Quaternion _neutralAttitude = Quaternion.identity;
        private float _neutralAccelerometerRoll;

        public InputConfig Config => config;
        public float BalanceInput { get; private set; }
        public bool GyroRequested => _gyroRequested;
        public bool GyroAvailable => TryGetActiveSensor(out _, out _);

        public event Action<RunnerCommand> CommandIssued;

        private void Awake()
        {
            Instance = this;
            float minPixels = config != null ? config.SwipeMinDistancePixels : 72f;
            float referenceDpi = config != null ? config.ReferenceDpi : 160f;
            float dpi = Screen.dpi;
            if (dpi > 1f)
            {
                minPixels *= dpi / Mathf.Max(1f, referenceDpi);
            }

            float maxDuration = config != null ? config.SwipeMaxDuration : 0.7f;
            _swipe = new SwipeGestureDetector(minPixels, maxDuration);
        }

        private void OnEnable()
        {
            if (GameFlow.Instance != null)
            {
                GameFlow.Instance.StateChanged += HandleFlowStateChanged;
                _subscribedToFlow = true;
            }
        }

        private void Start()
        {
            if (!_subscribedToFlow && GameFlow.Instance != null)
            {
                GameFlow.Instance.StateChanged += HandleFlowStateChanged;
                _subscribedToFlow = true;
            }
        }

        private void OnDisable()
        {
            if (_subscribedToFlow && GameFlow.Instance != null)
            {
                GameFlow.Instance.StateChanged -= HandleFlowStateChanged;
            }

            _subscribedToFlow = false;
            _gyroRequested = false;
            DisableSensor();
            ResetTransientState();
        }

        private void OnDestroy()
        {
            if (Instance == this)
            {
                Instance = null;
            }
        }

        private void OnApplicationFocus(bool hasFocus)
        {
            if (!hasFocus)
            {
                ResetTransientState();
                DisableSensor();
            }
        }

        private void OnApplicationPause(bool pauseStatus)
        {
            if (pauseStatus)
            {
                ResetTransientState();
                DisableSensor();
                return;
            }

            if (_gyroRequested && IsGyroAllowedBySettings() && CanAcceptGameplayInput())
            {
                EnableSensorForBalance();
            }
        }

        private void HandleFlowStateChanged(GameState state)
        {
            if (state == GameState.Running)
            {
                if (_gyroRequested && IsGyroAllowedBySettings())
                {
                    EnableSensorForBalance();
                }

                return;
            }

            ResetTransientState();
            DisableSensor();
        }

        private void Update()
        {
            bool acceptInput = CanAcceptGameplayInput();
            if (!acceptInput)
            {
                _pendingCommandQueued = false;
                _swipe.Cancel();
                BalanceInput = 0f;
                return;
            }

            ReadKeyboard();
            ReadTouch();
            UpdateBalance();

            if (_pendingCommandQueued)
            {
                _pendingCommandQueued = false;
                IssueCommand(_pendingCommand);
            }
        }

        /// <summary>Entry point for UI buttons, touch balance controls and tests.</summary>
        public void IssueCommand(RunnerCommand command)
        {
            if (!CanAcceptGameplayInput())
            {
                return;
            }

            CommandIssued?.Invoke(command);
        }

        public void SetTouchBalance(float value)
        {
            _touchBalance = Mathf.Clamp(value, -1f, 1f);
        }

        public void ClearTouchBalance()
        {
            _touchBalance = 0f;
        }

        /// <summary>
        /// Tilt sensor is only powered while a balance segment explicitly requests it and the
        /// gyroscope setting is enabled. Neutral orientation is recalibrated on every enable.
        /// </summary>
        public void RequestGyro(bool requested)
        {
            if (requested)
            {
                _gyroRequested = true;
                EnableSensorForBalance();
                return;
            }

            _gyroRequested = false;
            DisableSensor();
            BalanceInput = 0f;
        }

        public void ResetTransientState()
        {
            _pendingCommandQueued = false;
            _touchBalance = 0f;
            _swipe?.Cancel();
            BalanceInput = 0f;
        }

        private bool CanAcceptGameplayInput()
        {
            GameFlow flow = GameFlow.Instance;
            return flow == null || flow.State == GameState.Running;
        }

        private void Enqueue(RunnerCommand command)
        {
            _pendingCommand = command;
            _pendingCommandQueued = true;
        }

        private void ReadKeyboard()
        {
            Keyboard keyboard = Keyboard.current;
            if (keyboard == null)
            {
                return;
            }

            if (keyboard.aKey.wasPressedThisFrame || keyboard.leftArrowKey.wasPressedThisFrame)
            {
                Enqueue(RunnerCommand.MoveLaneLeft);
            }
            else if (keyboard.dKey.wasPressedThisFrame || keyboard.rightArrowKey.wasPressedThisFrame)
            {
                Enqueue(RunnerCommand.MoveLaneRight);
            }
            else if (keyboard.wKey.wasPressedThisFrame || keyboard.upArrowKey.wasPressedThisFrame || keyboard.spaceKey.wasPressedThisFrame)
            {
                Enqueue(RunnerCommand.Jump);
            }
            else if (keyboard.sKey.wasPressedThisFrame || keyboard.downArrowKey.wasPressedThisFrame)
            {
                Enqueue(RunnerCommand.Slide);
            }
            else if (keyboard.leftShiftKey.wasPressedThisFrame || keyboard.eKey.wasPressedThisFrame)
            {
                Enqueue(RunnerCommand.Shift);
            }
        }

        private void ReadTouch()
        {
            Touchscreen touchscreen = Touchscreen.current;
            if (touchscreen == null)
            {
                return;
            }

            var primary = touchscreen.primaryTouch;
            bool pressed = primary.press.isPressed;
            if (primary.press.wasPressedThisFrame)
            {
                _swipe.PointerDown(primary.position.ReadValue(), Time.unscaledTime);
                return;
            }

            if (!pressed)
            {
                if (primary.press.wasReleasedThisFrame)
                {
                    _swipe.PointerUp();
                }

                return;
            }

            Vector2 position = primary.position.ReadValue();
            RunnerCommand? command = _swipe.PointerMove(position, Time.unscaledTime);
            if (command.HasValue)
            {
                Enqueue(command.Value);
            }
        }

        private void UpdateBalance()
        {
            bool gyroAllowed = IsGyroAllowedBySettings();
            if (!_gyroRequested || !gyroAllowed)
            {
                if (_enabledSensor != null)
                {
                    DisableSensor();
                }
            }
            else if (_enabledSensor == null || !_enabledSensor.added)
            {
                EnableSensorForBalance();
            }

            if (Mathf.Abs(_touchBalance) > TouchBalanceThreshold)
            {
                BalanceInput = Mathf.Clamp(_touchBalance, -1f, 1f);
                return;
            }

            if (!_gyroRequested || !gyroAllowed)
            {
                BalanceInput = 0f;
                return;
            }

            if (_enabledSensor == null || !TryReadTiltDegrees(out float tiltDegrees))
            {
                BalanceInput = 0f;
                return;
            }

            float deadZone = config != null ? config.GyroDeadZoneDegrees : 4f;
            float fullScale = config != null ? config.GyroFullScaleDegrees : 30f;
            float sensitivity = config != null ? config.GyroSensitivityScale : 1f;
            bool invert = false;
            var settings = GetSettings();
            if (settings != null)
            {
                sensitivity *= settings.GyroSensitivity;
                invert = settings.InvertGyro;
            }

            BalanceInput = TiltBalanceMath.NormalizeTilt(tiltDegrees, deadZone, fullScale, sensitivity, invert);
        }

        private bool TryReadTiltDegrees(out float tiltDegrees)
        {
            tiltDegrees = 0f;
            if (_enabledSensor == null || !_enabledSensor.added)
            {
                return false;
            }

            if (_enabledSensorIsAttitude)
            {
                if (!(_enabledSensor is AttitudeSensor attitude))
                {
                    return false;
                }

                Quaternion current = attitude.attitude.ReadValue();
                if (_needsCalibration)
                {
                    // Wait for a fresh sensor sample so an enabled device's default state
                    // can never be captured as the neutral pose.
                    if (!_enabledSensor.wasUpdatedThisFrame || !TiltBalanceMath.IsValidQuaternion(current))
                    {
                        return false;
                    }

                    _neutralAttitude = Quaternion.Normalize(current);
                    _needsCalibration = false;
                    return true;
                }

                return TiltBalanceMath.TryRollDegreesFromAttitude(_neutralAttitude, current, out tiltDegrees);
            }

            if (!(_enabledSensor is Accelerometer accelerometer))
            {
                return false;
            }

            Vector3 acceleration = accelerometer.acceleration.ReadValue();
            if (!TiltBalanceMath.TryRollDegreesFromAcceleration(acceleration, out float currentRoll))
            {
                return false;
            }

            if (_needsCalibration)
            {
                if (!_enabledSensor.wasUpdatedThisFrame)
                {
                    return false;
                }

                _neutralAccelerometerRoll = currentRoll;
                _needsCalibration = false;
                tiltDegrees = 0f;
                return true;
            }

            tiltDegrees = TiltBalanceMath.RelativeAngle(_neutralAccelerometerRoll, currentRoll);
            return true;
        }

        private void EnableSensorForBalance()
        {
            if (!_gyroRequested || !IsGyroAllowedBySettings())
            {
                return;
            }

            if (!TryGetActiveSensor(out InputDevice sensor, out bool isAttitude))
            {
                return;
            }

            bool sensorChanged = !ReferenceEquals(_enabledSensor, sensor) || _enabledSensorIsAttitude != isAttitude;
            if (sensorChanged)
            {
                DisableSensor();
                _enabledSensor = sensor;
                _enabledSensorIsAttitude = isAttitude;
                _needsCalibration = true;
            }

            if (_enabledSensor != null && !_enabledSensor.enabled)
            {
                InputSystem.EnableDevice(_enabledSensor);
                _needsCalibration = true;
            }
        }

        private void DisableSensor()
        {
            if (_enabledSensor != null && _enabledSensor.added && _enabledSensor.enabled)
            {
                InputSystem.DisableDevice(_enabledSensor);
            }

            _enabledSensor = null;
            _enabledSensorIsAttitude = false;
            _needsCalibration = false;
        }

        private static bool TryGetActiveSensor(out InputDevice sensor, out bool isAttitude)
        {
            AttitudeSensor attitude = AttitudeSensor.current;
            if (attitude != null && attitude.added)
            {
                sensor = attitude;
                isAttitude = true;
                return true;
            }

            Accelerometer accelerometer = Accelerometer.current;
            if (accelerometer != null && accelerometer.added)
            {
                sensor = accelerometer;
                isAttitude = false;
                return true;
            }

            sensor = null;
            isAttitude = false;
            return false;
        }

        private static Save.GameSettings GetSettings()
        {
            return GameServices.Instance != null ? GameServices.Instance.Settings.Current : null;
        }

        private static bool IsGyroAllowedBySettings()
        {
            Save.GameSettings settings = GetSettings();
            return settings == null || settings.GyroEnabled;
        }
    }
}
