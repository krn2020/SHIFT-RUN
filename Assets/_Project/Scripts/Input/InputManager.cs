using System;
using ShiftRun.Core;
using UnityEngine;
using UnityEngine.InputSystem;
using Gyroscope = UnityEngine.InputSystem.Gyroscope;

namespace ShiftRun.Input
{
    /// <summary>
    /// Single input layer: turns touch swipes, UI buttons, keyboard (editor fallback) and the
    /// gyroscope into <see cref="RunnerCommand"/> events and a normalised balance value.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class InputManager : MonoBehaviour
    {
        public static InputManager Instance { get; private set; }

        [SerializeField] private InputConfig config;

        private SwipeGestureDetector _swipe;
        private bool _pendingCommandQueued;
        private RunnerCommand _pendingCommand;
        private float _touchBalance;
        private bool _gyroRequested;
        private bool _subscribedToFlow;

        public InputConfig Config => config;
        public float BalanceInput { get; private set; }
        public bool GyroRequested => _gyroRequested;
        public bool GyroAvailable => Gyroscope.current != null;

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
            ResetTransientState();
            if (_gyroRequested)
            {
                SetGyroDeviceEnabled(false);
            }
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
            }
        }

        private void HandleFlowStateChanged(GameState state)
        {
            if (state != GameState.Running)
            {
                ResetTransientState();
            }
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

        /// <summary>Gyro is only read while a balance segment explicitly requests it.</summary>
        public void RequestGyro(bool requested)
        {
            if (_gyroRequested == requested)
            {
                return;
            }

            _gyroRequested = requested;
            SetGyroDeviceEnabled(requested);
            if (!requested)
            {
                BalanceInput = 0f;
            }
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
            if (Mathf.Abs(_touchBalance) > 0.01f)
            {
                BalanceInput = Mathf.Clamp(_touchBalance, -1f, 1f);
                return;
            }

            if (!_gyroRequested)
            {
                BalanceInput = 0f;
                return;
            }

            var settings = GameServices.Instance != null ? GameServices.Instance.Settings.Current : null;
            bool gyroEnabled = settings == null || settings.GyroEnabled;
            Gyroscope gyro = Gyroscope.current;
            if (!gyroEnabled || gyro == null)
            {
                BalanceInput = 0f;
                return;
            }

            float raw = gyro.angularVelocity.ReadValue().z;
            float deadZone = config != null ? config.GyroDeadZone : 0.15f;
            float fullScale = config != null ? config.GyroFullScale : 2f;
            float value = 0f;
            if (Mathf.Abs(raw) > deadZone)
            {
                float sign = Mathf.Sign(raw);
                float normalized = Mathf.Clamp01((Mathf.Abs(raw) - deadZone) / Mathf.Max(0.01f, fullScale - deadZone));
                float sensitivity = config != null ? config.GyroSensitivityScale : 1f;
                if (settings != null)
                {
                    sensitivity *= settings.GyroSensitivity;
                    if (settings.InvertGyro)
                    {
                        sign = -sign;
                    }
                }

                value = Mathf.Clamp(sign * normalized * sensitivity, -1f, 1f);
            }

            BalanceInput = value;
        }

        private void SetGyroDeviceEnabled(bool enabled)
        {
            Gyroscope gyro = Gyroscope.current;
            if (gyro == null)
            {
                return;
            }

            if (enabled)
            {
                InputSystem.EnableDevice(gyro);
            }
            else
            {
                InputSystem.DisableDevice(gyro);
            }
        }
    }
}
