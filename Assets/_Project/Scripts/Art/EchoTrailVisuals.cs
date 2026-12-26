using ShiftRun.Core;
using ShiftRun.Dimensions;
using UnityEngine;

namespace ShiftRun.Art
{
    /// <summary>
    /// Read-only presentation layer for the Echo Trail anchor: pulses the energized bridge glow,
    /// raises emission on warning strips/beacons when the trail is about to expire or is being
    /// held above the runner, and scales spark emission with the quality tier. Never changes
    /// activation, timers or colliders — <see cref="EchoTrailAnchor"/> stays the single source of truth.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class EchoTrailVisuals : MonoBehaviour
    {
        private static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");
        private static readonly int EmissionColorId = Shader.PropertyToID("_EmissionColor");

        [SerializeField] private EchoTrailAnchor anchor;
        [SerializeField] private EchoTrailConfig config;
        [SerializeField] private ArtConfig artConfig;
        [SerializeField] private Renderer[] trailPulseRenderers;
        [SerializeField] private Renderer[] warningBeaconRenderers;
        [SerializeField] private ParticleSystem trailSparks;

        private MaterialPropertyBlock _block;
        private float _warningBlend;

        private void Awake()
        {
            _block = new MaterialPropertyBlock();
        }

        private void Update()
        {
            if (anchor == null || artConfig == null)
            {
                return;
            }

            bool activated = anchor.IsActivated;
            if (!activated)
            {
                _warningBlend = 0f;
                if (trailSparks != null && trailSparks.isPlaying)
                {
                    trailSparks.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
                }

                return;
            }

            float warningDuration = config != null ? config.WarningDuration : 1.5f;
            bool warning = anchor.IsHolding || anchor.TimeRemaining <= warningDuration;
            float dt = Time.deltaTime;
            if (dt > 0f)
            {
                _warningBlend = Mathf.MoveTowards(_warningBlend, warning ? 1f : 0f, dt * 6f);
            }

            float pulse = 0.5f + 0.5f * Mathf.Sin(Time.time * artConfig.TrailPulseHz * Mathf.PI * 2f);
            UpdateTrailGlow(activated, pulse);
            UpdateWarningBeacons(activated, pulse);
            UpdateSparks(activated, warning);
        }

        private void UpdateTrailGlow(bool activated, float pulse)
        {
            if (trailPulseRenderers == null)
            {
                return;
            }

            Color idle = artConfig.EchoCyan;
            Color active = Color.Lerp(artConfig.EchoCyan, artConfig.EchoGold, 0.35f + 0.15f * pulse);
            Color warningColor = artConfig.HazardAmber;
            float baseEmission;
            Color color;
            if (!activated)
            {
                baseEmission = 0f;
                color = idle;
            }
            else
            {
                float level = Mathf.Lerp(artConfig.TrailActiveEmission, artConfig.TrailWarningEmission, _warningBlend);
                baseEmission = level * (0.78f + 0.22f * pulse);
                color = Color.Lerp(active, warningColor, _warningBlend * (0.55f + 0.35f * pulse));
            }

            Color emission = color * baseEmission;
            Color baseColor = color * 0.28f;
            for (int i = 0; i < trailPulseRenderers.Length; i++)
            {
                Apply(trailPulseRenderers[i], baseColor, emission);
            }
        }

        private void UpdateWarningBeacons(bool activated, float pulse)
        {
            if (warningBeaconRenderers == null)
            {
                return;
            }

            float glow = activated ? 0.6f + 0.4f * _warningBlend : 0.2f;
            float blink = _warningBlend > 0.01f ? Mathf.Lerp(0.45f, 1f, pulse) : 1f;
            Color color = Color.Lerp(artConfig.EchoCyan, artConfig.HazardRed, _warningBlend);
            Color emission = color * (artConfig.TrailActiveEmission * glow * blink);
            Color baseColor = color * 0.3f;
            for (int i = 0; i < warningBeaconRenderers.Length; i++)
            {
                Apply(warningBeaconRenderers[i], baseColor, emission);
            }
        }

        private void UpdateSparks(bool activated, bool warning)
        {
            if (trailSparks == null)
            {
                return;
            }

            if (!activated)
            {
                return;
            }

            float scale = 1f;
            if (GameServices.Instance != null && GameServices.Instance.Quality != null && GameServices.Instance.Quality.HasApplied)
            {
                switch (GameServices.Instance.Quality.AppliedTier)
                {
                    case QualityTier.Low:
                        scale = 0.35f;
                        break;
                    case QualityTier.Medium:
                        scale = 0.7f;
                        break;
                }
            }

            float rate = (warning ? artConfig.TrailSparkRateWarning : artConfig.TrailSparkRateNormal) * scale;
            var emission = trailSparks.emission;
            emission.enabled = rate > 0.01f;
            emission.rateOverTime = rate;

            if (!trailSparks.isPlaying)
            {
                trailSparks.Play(true);
            }
        }

        private void Apply(Renderer renderer, Color baseColor, Color emission)
        {
            if (renderer == null)
            {
                return;
            }

            if (_block == null)
            {
                _block = new MaterialPropertyBlock();
            }

            _block.Clear();
            _block.SetColor(BaseColorId, baseColor);
            _block.SetColor(EmissionColorId, emission);
            renderer.SetPropertyBlock(_block);
        }
    }
}
