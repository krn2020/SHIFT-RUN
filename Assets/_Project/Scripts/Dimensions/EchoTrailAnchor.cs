using ShiftRun.Core;
using ShiftRun.Player;
using UnityEngine;

namespace ShiftRun.Dimensions
{
    /// <summary>
    /// Echo Trail anchor: when the runner performs a SHIFT into Echo inside the anchor zone, the
    /// pre-authored trail platforms are enabled for a limited time with a blink warning. The trail
    /// never deactivates while the runner is still above it and is cleaned up on death/restart.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class EchoTrailAnchor : MonoBehaviour
    {
        [SerializeField] private EchoTrailConfig config;
        [SerializeField] private GameObject trailRoot;
        [SerializeField] private GameObject anchorIdleVisual;
        [SerializeField] private GameObject anchorActiveVisual;
        [SerializeField] private float trailStartOffsetZ = 14f;
        [SerializeField] private float trailEndOffsetZ = 34f;

        private Renderer[] _trailRenderers;
        private bool _activated;
        private bool _holding;
        private bool _playerInZone;
        private bool _subscribed;
        private bool _blinkApplied;
        private float _timeRemaining;
        private float _trailStartZ;
        private float _trailEndZ;

        public bool IsActivated => _activated;
        public bool IsHolding => _holding;
        public bool PlayerInZone => _playerInZone;
        public float TimeRemaining => _timeRemaining;

        private void Awake()
        {
            if (trailRoot != null)
            {
                _trailRenderers = trailRoot.GetComponentsInChildren<Renderer>(true);
            }
            else
            {
                _trailRenderers = new Renderer[0];
            }
        }

        private void Start()
        {
            float anchorZ = transform.position.z;
            _trailStartZ = anchorZ + trailStartOffsetZ;
            _trailEndZ = anchorZ + trailEndOffsetZ;

            if (DimensionController.Instance != null)
            {
                DimensionController.Instance.DimensionChanged += HandleDimensionChanged;
                _subscribed = true;
            }

            Deactivate();
        }

        private void OnDestroy()
        {
            if (_subscribed && DimensionController.Instance != null)
            {
                DimensionController.Instance.DimensionChanged -= HandleDimensionChanged;
            }
        }

        private void OnTriggerEnter(Collider other)
        {
            if (other.GetComponent<RunnerController>() == null)
            {
                return;
            }

            _playerInZone = true;
            TryActivate();
        }

        private void OnTriggerExit(Collider other)
        {
            if (other.GetComponent<RunnerController>() != null)
            {
                _playerInZone = false;
            }
        }

        private void Update()
        {
            if (!_activated)
            {
                return;
            }

            RunnerController runner = RunnerController.Instance;
            if (runner == null || !runner.IsAlive)
            {
                Deactivate();
                return;
            }

            float dt = Time.deltaTime;
            _timeRemaining -= dt;

            float playerZ = runner.transform.position.z;
            bool inTrailRange = playerZ >= _trailStartZ && playerZ <= _trailEndZ;

            if (_timeRemaining <= 0f)
            {
                if (inTrailRange)
                {
                    _holding = true;
                }
                else
                {
                    Deactivate();
                    return;
                }
            }

            float warning = config != null ? config.WarningDuration : 1.5f;
            bool danger = _holding || _timeRemaining <= warning;
            ApplyBlink(danger);
        }

        private void HandleDimensionChanged(DimensionId previous, DimensionId current)
        {
            if (current == DimensionId.Echo)
            {
                TryActivate();
            }
        }

        private void TryActivate()
        {
            if (_activated || !_playerInZone)
            {
                return;
            }

            if (DimensionController.Instance == null || DimensionController.Instance.CurrentDimension != DimensionId.Echo)
            {
                return;
            }

            Activate();
        }

        private void Activate()
        {
            _activated = true;
            _holding = false;
            _timeRemaining = config != null ? config.TrailDuration : 9f;
            _blinkApplied = false;

            if (trailRoot != null)
            {
                trailRoot.SetActive(true);
            }

            SetAllRenderers(true);
            if (anchorIdleVisual != null)
            {
                anchorIdleVisual.SetActive(false);
            }

            if (anchorActiveVisual != null)
            {
                anchorActiveVisual.SetActive(true);
            }

            if (GameServices.Instance != null)
            {
                GameServices.Instance.Audio.PlaySfx(SfxId.TrailActivate);
            }
        }

        private void Deactivate()
        {
            _activated = false;
            _holding = false;
            _timeRemaining = 0f;
            _blinkApplied = false;

            SetAllRenderers(true);
            if (trailRoot != null)
            {
                trailRoot.SetActive(false);
            }

            if (anchorIdleVisual != null)
            {
                anchorIdleVisual.SetActive(true);
            }

            if (anchorActiveVisual != null)
            {
                anchorActiveVisual.SetActive(false);
            }
        }

        private void ApplyBlink(bool danger)
        {
            if (!danger)
            {
                if (_blinkApplied)
                {
                    _blinkApplied = false;
                    SetAllRenderers(true);
                }

                return;
            }

            _blinkApplied = true;
            float hz = config != null ? config.BlinkHz : 7f;
            bool visible = Mathf.FloorToInt(Time.time * hz) % 2 == 0;
            SetAllRenderers(visible);
        }

        private void SetAllRenderers(bool enabledState)
        {
            if (_trailRenderers == null)
            {
                return;
            }

            for (int i = 0; i < _trailRenderers.Length; i++)
            {
                Renderer renderer = _trailRenderers[i];
                if (renderer != null)
                {
                    renderer.enabled = enabledState;
                }
            }
        }
    }
}
