using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace ShiftRun.Core
{
    /// <summary>Simple render quality tier; Auto resolves to one of these at startup.</summary>
    public enum QualityTier
    {
        Low = 0,
        Medium = 1,
        High = 2
    }

    /// <summary>
    /// Applies a simple Low/Medium/High render profile at startup. Auto picks the tier from
    /// device class (desktop/editor = High, Android = cores + RAM thresholds). Only runtime
    /// copies of the URP asset and QualitySettings are touched; no assets are saved.
    /// </summary>
    public sealed class QualityService
    {
        public const int HighTierMinCores = 8;
        public const int HighTierMinMemoryMb = 6144;
        public const int MediumTierMinCores = 6;
        public const int MediumTierMinMemoryMb = 4096;

        private const float LowRenderScale = 0.70f;
        private const float MediumRenderScale = 0.85f;
        private const float HighRenderScale = 1.0f;

        private const int LowMsaa = 1;
        private const int MediumMsaa = 1;
        private const int HighMsaa = 2;

        private const float LowShadowDistance = 16f;
        private const float MediumShadowDistance = 30f;
        private const float HighShadowDistance = 48f;

        private const int LowShadowResolution = 512;
        private const int MediumShadowResolution = 1024;
        private const int HighShadowResolution = 2048;

        public QualityTier AppliedTier { get; private set; }
        public bool HasApplied { get; private set; }

        /// <summary>Pure tier selection used by <see cref="ApplyAuto"/>; kept static for tests.</summary>
        public static QualityTier ResolveAutoTier(bool isMobile, int processorCount, int systemMemoryMb)
        {
            if (!isMobile)
            {
                return QualityTier.High;
            }

            if (processorCount >= HighTierMinCores && systemMemoryMb >= HighTierMinMemoryMb)
            {
                return QualityTier.High;
            }

            if (processorCount >= MediumTierMinCores && systemMemoryMb >= MediumTierMinMemoryMb)
            {
                return QualityTier.Medium;
            }

            return QualityTier.Low;
        }

        public void ApplyAuto()
        {
            QualityTier tier = ResolveAutoTier(
                Application.isMobilePlatform,
                SystemInfo.processorCount,
                SystemInfo.systemMemorySize);
            Apply(tier);
        }

        public void Apply(QualityTier tier)
        {
            switch (tier)
            {
                case QualityTier.Low:
                    ApplyProfile(LowRenderScale, LowMsaa, LowShadowDistance, LowShadowResolution, UnityEngine.ShadowQuality.Disable);
                    break;
                case QualityTier.Medium:
                    ApplyProfile(MediumRenderScale, MediumMsaa, MediumShadowDistance, MediumShadowResolution, UnityEngine.ShadowQuality.HardOnly);
                    break;
                default:
                    tier = QualityTier.High;
                    ApplyProfile(HighRenderScale, HighMsaa, HighShadowDistance, HighShadowResolution, UnityEngine.ShadowQuality.All);
                    break;
            }

            AppliedTier = tier;
            HasApplied = true;
        }

        private static void ApplyProfile(
            float renderScale,
            int msaaSamples,
            float shadowDistance,
            int shadowResolution,
            UnityEngine.ShadowQuality shadowQuality)
        {
            if (GraphicsSettings.currentRenderPipeline is UniversalRenderPipelineAsset urp)
            {
                urp.renderScale = renderScale;
                urp.msaaSampleCount = msaaSamples;
                urp.shadowDistance = shadowDistance;
                urp.shadowCascadeCount = 1;
                urp.mainLightShadowmapResolution = shadowResolution;
            }

            QualitySettings.shadows = shadowQuality;
            QualitySettings.shadowDistance = shadowDistance;
            QualitySettings.shadowCascades = 1;
            QualitySettings.antiAliasing = msaaSamples <= 1 ? 0 : msaaSamples;
        }
    }
}
