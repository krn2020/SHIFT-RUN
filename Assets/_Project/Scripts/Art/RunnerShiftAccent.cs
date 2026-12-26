using ShiftRun.Core;
using ShiftRun.Dimensions;
using UnityEngine;

namespace ShiftRun.Art
{
    /// <summary>
    /// Drives the runner's SHIFT module sign, visor and warm fabric accents: the glow follows the
    /// active dimension (warm amber in Reality, electric cyan in Echo) and blinks red when a SHIFT
    /// request is rejected. Visual only, uses MaterialPropertyBlock (no material instances).
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class RunnerShiftAccent : MonoBehaviour
    {
        private static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");
        private static readonly int EmissionColorId = Shader.PropertyToID("_EmissionColor");

        [SerializeField] private ArtConfig artConfig;
        [SerializeField] private Renderer signRenderer;
        [SerializeField] private Renderer visorRenderer;
        [SerializeField] private Renderer[] accentRenderers;
        [SerializeField] private float rejectFlashDuration = 0.3f;
        [SerializeField] private float blendSharpness = 9f;

        private DimensionController _dimensions;
        private MaterialPropertyBlock _block;
        private Color _currentGlow;
        private Color _targetGlow;
        private float _rejectTimer;
        private bool _subscribed;

        private void Awake()
        {
            _block = new MaterialPropertyBlock();
        }

        private void Start()
        {
            _dimensions = DimensionController.Instance;
            if (_dimensions != null)
            {
                _dimensions.DimensionChanged += HandleDimensionChanged;
                _dimensions.ShiftResolved += HandleShiftResolved;
                _subscribed = true;
                _targetGlow = ResolveDimensionColor(_dimensions.CurrentDimension);
            }
            else
            {
                _targetGlow = artConfig != null ? artConfig.RealityAmber : Color.white;
            }

            _currentGlow = _targetGlow;
            ApplyGlow(_currentGlow, 0f);
        }

        private void OnDestroy()
        {
            if (_subscribed && _dimensions != null)
            {
                _dimensions.DimensionChanged -= HandleDimensionChanged;
                _dimensions.ShiftResolved -= HandleShiftResolved;
            }
        }

        private void Update()
        {
            if (artConfig == null)
            {
                return;
            }

            float dt = Time.unscaledDeltaTime;
            float blend = 1f - Mathf.Exp(-blendSharpness * dt);
            _currentGlow = Color.Lerp(_currentGlow, _targetGlow, blend);
            if (_rejectTimer > 0f)
            {
                _rejectTimer = Mathf.Max(0f, _rejectTimer - dt);
            }

            float flash = _rejectTimer > 0f ? Mathf.Clamp01(_rejectTimer / 0.3f) : 0f;
            ApplyGlow(_currentGlow, flash);
        }

        private void HandleDimensionChanged(DimensionId previous, DimensionId current)
        {
            _targetGlow = ResolveDimensionColor(current);
        }

        private void HandleShiftResolved(ShiftOutcome outcome)
        {
            if (outcome != ShiftOutcome.Success && outcome != ShiftOutcome.Perfect)
            {
                _rejectTimer = rejectFlashDuration;
            }
        }

        private Color ResolveDimensionColor(DimensionId dimension)
        {
            if (artConfig == null)
            {
                return Color.white;
            }

            return dimension == DimensionId.Echo ? artConfig.EchoCyan : artConfig.RealityAmber;
        }

        private void ApplyGlow(Color glow, float rejectFlash)
        {
            if (artConfig == null)
            {
                return;
            }

            Color rejectColor = artConfig.HazardRed;
            float flashPulse = 0.6f + 0.4f * Mathf.Sin(Time.unscaledTime * 28f);
            Color emissionColor = Color.Lerp(glow, rejectColor, rejectFlash * flashPulse);
            float emission = Mathf.Lerp(2.1f, 3.2f, rejectFlash) * (1f + rejectFlash * flashPulse * 0.6f);
            Color finalEmission = emissionColor * emission;
            Color baseColor = Color.Lerp(emissionColor * 0.25f, emissionColor, 0.5f + 0.5f * rejectFlash);

            ApplyTo(signRenderer, baseColor, finalEmission);
            if (visorRenderer != null)
            {
                float visorMul = Mathf.Lerp(1f, 0.25f, rejectFlash);
                ApplyTo(visorRenderer, baseColor * 0.4f, Color.Lerp(artConfig.PlayerGlow, emissionColor, 0.5f) * (2.0f * visorMul));
            }

            Color fabricGlow = Color.Lerp(emissionColor, artConfig.PlayerFabric, 0.45f);
            Color fabricEmission = fabricGlow * Mathf.Lerp(0.9f, 2.4f, rejectFlash);
            if (accentRenderers != null)
            {
                for (int i = 0; i < accentRenderers.Length; i++)
                {
                    ApplyTo(accentRenderers[i], fabricGlow * 0.55f, fabricEmission);
                }
            }
        }

        private void ApplyTo(Renderer renderer, Color baseColor, Color emission)
        {
            if (renderer == null)
            {
                return;
            }

            _block.Clear();
            _block.SetColor(BaseColorId, baseColor);
            _block.SetColor(EmissionColorId, emission);
            renderer.SetPropertyBlock(_block);
        }
    }
}
