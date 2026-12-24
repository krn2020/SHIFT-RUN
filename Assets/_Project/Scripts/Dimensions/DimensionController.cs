using System;
using System.Collections.Generic;
using ShiftRun.Core;
using ShiftRun.Input;
using ShiftRun.Player;
using ShiftRun.Track;
using UnityEngine;

namespace ShiftRun.Dimensions
{
    /// <summary>
    /// Owns the active Reality/Echo layer. Validates SHIFT requests against segment rules, cooldown
    /// and geometry safety, applies the state to world objects and raises feedback events.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class DimensionController : MonoBehaviour
    {
        public static DimensionController Instance { get; private set; }

        [SerializeField] private DimensionConfig config;
        [SerializeField] private RunnerController runner;
        [SerializeField] private TrackDirector trackDirector;

        private readonly List<PerfectShiftGate> _gates = new List<PerfectShiftGate>(4);
        private float _cooldownRemaining;
        private bool _subscribedToInput;

        public DimensionId CurrentDimension { get; private set; } = DimensionId.Reality;
        public DimensionConfig Config => config;
        public float CooldownRemaining => _cooldownRemaining;
        public float CooldownDuration => config != null ? config.ShiftCooldown : 1f;
        public IReadOnlyList<PerfectShiftGate> Gates => _gates;
        public bool LastShiftWasPerfect { get; private set; }

        public event Action<DimensionId, DimensionId> DimensionChanged;
        public event Action<ShiftOutcome> ShiftResolved;

        private void Awake()
        {
            Instance = this;
            CurrentDimension = config != null ? config.InitialDimension : DimensionId.Reality;
            ApplyDimensionToAll();
        }

        private void Start()
        {
            // Re-apply after every scene object finished its OnEnable registration.
            ApplyDimensionToAll();
            if (InputManager.Instance != null)
            {
                InputManager.Instance.CommandIssued += HandleCommand;
                _subscribedToInput = true;
            }
        }

        private void OnDestroy()
        {
            if (_subscribedToInput && InputManager.Instance != null)
            {
                InputManager.Instance.CommandIssued -= HandleCommand;
            }

            if (Instance == this)
            {
                Instance = null;
            }
        }

        private void Update()
        {
            if (_cooldownRemaining <= 0f)
            {
                return;
            }

            _cooldownRemaining = Mathf.Max(0f, _cooldownRemaining - Time.deltaTime);
        }

        public void RegisterGate(PerfectShiftGate gate)
        {
            if (gate != null && !_gates.Contains(gate))
            {
                _gates.Add(gate);
            }
        }

        public void UnregisterGate(PerfectShiftGate gate)
        {
            if (gate != null)
            {
                _gates.Remove(gate);
            }
        }

        /// <summary>Attempts to switch between Reality and Echo. Returns the concrete outcome.</summary>
        public ShiftOutcome TryShift()
        {
            if (runner == null || !runner.IsAlive)
            {
                return ShiftOutcome.RejectedNotRunning;
            }

            if (GameFlow.Instance != null && GameFlow.Instance.State != GameState.Running)
            {
                return ShiftOutcome.RejectedNotRunning;
            }

            if (_cooldownRemaining > 0f)
            {
                return Reject(ShiftOutcome.RejectedCooldown);
            }

            TrackSegment segment = trackDirector != null ? trackDirector.CurrentSegment : null;
            if (segment != null && segment.Definition != null)
            {
                if (!segment.Definition.AllowShift)
                {
                    return Reject(ShiftOutcome.RejectedSegment);
                }

                DimensionId candidate = CurrentDimension.Opposite();
                if (!segment.Definition.AllowedDimensions.Contains(candidate))
                {
                    return Reject(ShiftOutcome.RejectedUnsafe);
                }
            }

            DimensionId target = CurrentDimension.Opposite();
            if (!IsSafeToSwitch(target))
            {
                return Reject(ShiftOutcome.RejectedUnsafe);
            }

            DimensionId previous = CurrentDimension;
            CurrentDimension = target;
            ApplyDimensionToAll();

            bool perfect = false;
            for (int i = 0; i < _gates.Count; i++)
            {
                PerfectShiftGate gate = _gates[i];
                if (gate != null && gate.IsPlayerInside && !gate.Consumed)
                {
                    gate.Consume();
                    perfect = true;
                    break;
                }
            }

            LastShiftWasPerfect = perfect;
            float cooldown = config != null ? config.ShiftCooldown : 1f;
            if (perfect)
            {
                cooldown *= config != null ? config.PerfectShiftCooldownFactor : 1f;
            }

            _cooldownRemaining = cooldown;

            DimensionChanged?.Invoke(previous, target);

            GameSettingsView settings = new GameSettingsView(GameServices.Instance != null ? GameServices.Instance.Settings.Current : null);
            if (perfect)
            {
                GameEvents.RaisePerfectShift(runner.transform.position);
                PlaySfx(SfxId.PerfectShift);
                Haptics.Pulse(settings.VibrationEnabled);
            }
            else
            {
                PlaySfx(SfxId.Shift);
            }

            ShiftOutcome outcome = perfect ? ShiftOutcome.Perfect : ShiftOutcome.Success;
            ShiftResolved?.Invoke(outcome);
            return outcome;
        }

        public void ApplyDimensionToAll()
        {
            IReadOnlyList<DimensionObject> all = DimensionObjectRegistry.All;
            for (int i = 0; i < all.Count; i++)
            {
                DimensionObject obj = all[i];
                if (obj != null)
                {
                    obj.ApplyDimension(CurrentDimension);
                }
            }
        }

        /// <summary>True when switching would not place the runner inside an object lethal in the target layer.</summary>
        public bool IsSafeToSwitch(DimensionId target)
        {
            if (runner == null)
            {
                return true;
            }

            Bounds playerBounds = runner.BodyBounds;
            playerBounds.Expand(-0.02f);
            IReadOnlyList<DimensionObject> all = DimensionObjectRegistry.All;
            for (int i = 0; i < all.Count; i++)
            {
                DimensionObject obj = all[i];
                if (obj == null)
                {
                    continue;
                }

                if (obj.IsActiveIn(CurrentDimension) || !obj.IsActiveIn(target))
                {
                    continue;
                }

                if (obj.Overlaps(playerBounds))
                {
                    return false;
                }
            }

            return true;
        }

        private void HandleCommand(RunnerCommand command)
        {
            if (command == RunnerCommand.Shift)
            {
                TryShift();
            }
        }

        private ShiftOutcome Reject(ShiftOutcome outcome)
        {
            LastShiftWasPerfect = false;
            PlaySfx(SfxId.ShiftReject);
            ShiftResolved?.Invoke(outcome);
            return outcome;
        }

        private static void PlaySfx(SfxId id)
        {
            if (GameServices.Instance != null)
            {
                GameServices.Instance.Audio.PlaySfx(id);
            }
        }

        private readonly struct GameSettingsView
        {
            private readonly Save.GameSettings _settings;

            public GameSettingsView(Save.GameSettings settings)
            {
                _settings = settings;
            }

            public bool VibrationEnabled => _settings == null || _settings.VibrationEnabled;
        }
    }
}
