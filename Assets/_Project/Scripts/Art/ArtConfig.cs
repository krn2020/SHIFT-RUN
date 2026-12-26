using ShiftRun.Core;
using UnityEngine;

namespace ShiftRun.Art
{
    /// <summary>
    /// Central art-direction settings for Neon District: Reality/Echo palettes, hazard and
    /// collectible accents, telegraph timing window, SHIFT transition budgets and Echo Trail glow.
    /// Materials, VFX and telegraphs read their values from this single asset.
    /// </summary>
    [CreateAssetMenu(menuName = "Shift Run/Config/Art Config", fileName = "ArtConfig")]
    public sealed class ArtConfig : ScriptableObject
    {
        [Header("Reality palette")]
        [SerializeField] private Color realityDeep = new Color(0.125f, 0.169f, 0.196f, 1f);
        [SerializeField] private Color realitySlate = new Color(0.275f, 0.333f, 0.357f, 1f);
        [SerializeField] private Color realityStone = new Color(0.49f, 0.525f, 0.525f, 1f);
        [SerializeField] private Color realityAmber = new Color(0.827f, 0.588f, 0.325f, 1f);
        [SerializeField] private Color realityTeal = new Color(0.310f, 0.620f, 0.655f, 1f);

        [Header("Echo palette")]
        [SerializeField] private Color echoVoid = new Color(0.176f, 0.188f, 0.267f, 1f);
        [SerializeField] private Color echoMauve = new Color(0.286f, 0.282f, 0.365f, 1f);
        [SerializeField] private Color echoLilac = new Color(0.455f, 0.455f, 0.510f, 1f);
        [SerializeField] private Color echoCyan = new Color(0.310f, 0.720f, 0.835f, 1f);
        [SerializeField] private Color echoGold = new Color(0.835f, 0.690f, 0.455f, 1f);

        [Header("Hazards & collectibles")]
        [SerializeField] private Color hazardOrange = new Color(0.910f, 0.345f, 0.180f, 1f);
        [SerializeField] private Color hazardAmber = new Color(0.960f, 0.690f, 0.255f, 1f);
        [SerializeField] private Color hazardRed = new Color(0.835f, 0.220f, 0.205f, 1f);
        [SerializeField] private Color collectibleGold = new Color(0.980f, 0.760f, 0.365f, 1f);

        [Header("Runner")]
        [SerializeField] private Color playerSuit = new Color(0.105f, 0.145f, 0.176f, 1f);
        [SerializeField] private Color playerFabric = new Color(0.725f, 0.286f, 0.235f, 1f);
        [SerializeField] private Color playerGlow = new Color(0.384f, 0.804f, 0.902f, 1f);

        [Header("Obstacle telegraphs")]
        [Tooltip("Ideal warning time before an obstacle, seconds. Kept inside [min, max].")]
        [SerializeField] private float telegraphLeadTime = 1.4f;
        [SerializeField] private float telegraphMinLead = 1.2f;
        [SerializeField] private float telegraphMaxLead = 1.6f;
        [SerializeField] private float telegraphPulseHz = 3.2f;
        [SerializeField] private float telegraphIdleEmission = 0.35f;
        [SerializeField] private float telegraphAlertEmission = 2.6f;

        [Header("SHIFT transition VFX")]
        [SerializeField] private float shiftFlashDuration = 0.55f;
        [SerializeField] private float shiftRingStartRadius = 0.9f;
        [SerializeField] private float shiftRingEndRadius = 7.2f;
        [SerializeField] private float shiftSecondRingDelay = 0.07f;
        [SerializeField] private float shiftCurtainHeight = 3.8f;
        [SerializeField] private float perfectShiftRingBoost = 1.3f;
        [SerializeField] private float shiftFlashLightIntensity = 5f;
        [SerializeField] private int lowParticleCount = 8;
        [SerializeField] private int mediumParticleCount = 18;
        [SerializeField] private int highParticleCount = 32;

        [Header("Echo Trail visuals")]
        [SerializeField] private float trailPulseHz = 2.2f;
        [SerializeField] private float trailIdleEmission = 1.4f;
        [SerializeField] private float trailActiveEmission = 2.4f;
        [SerializeField] private float trailWarningEmission = 3.2f;
        [SerializeField] private float trailSparkRateNormal = 6f;
        [SerializeField] private float trailSparkRateWarning = 14f;

        public Color RealityDeep => realityDeep;
        public Color RealitySlate => realitySlate;
        public Color RealityStone => realityStone;
        public Color RealityAmber => realityAmber;
        public Color RealityTeal => realityTeal;

        public Color EchoVoid => echoVoid;
        public Color EchoMauve => echoMauve;
        public Color EchoLilac => echoLilac;
        public Color EchoCyan => echoCyan;
        public Color EchoGold => echoGold;

        public Color HazardOrange => hazardOrange;
        public Color HazardAmber => hazardAmber;
        public Color HazardRed => hazardRed;
        public Color CollectibleGold => collectibleGold;

        public Color PlayerSuit => playerSuit;
        public Color PlayerFabric => playerFabric;
        public Color PlayerGlow => playerGlow;

        public float TelegraphLeadTime => telegraphLeadTime;
        public float TelegraphMinLead => telegraphMinLead;
        public float TelegraphMaxLead => telegraphMaxLead;
        public float TelegraphPulseHz => telegraphPulseHz;
        public float TelegraphIdleEmission => telegraphIdleEmission;
        public float TelegraphAlertEmission => telegraphAlertEmission;

        public float ShiftFlashDuration => shiftFlashDuration;
        public float ShiftRingStartRadius => shiftRingStartRadius;
        public float ShiftRingEndRadius => shiftRingEndRadius;
        public float ShiftSecondRingDelay => shiftSecondRingDelay;
        public float ShiftCurtainHeight => shiftCurtainHeight;
        public float PerfectShiftRingBoost => perfectShiftRingBoost;
        public float ShiftFlashLightIntensity => shiftFlashLightIntensity;

        public float TrailPulseHz => trailPulseHz;
        public float TrailIdleEmission => trailIdleEmission;
        public float TrailActiveEmission => trailActiveEmission;
        public float TrailWarningEmission => trailWarningEmission;
        public float TrailSparkRateNormal => trailSparkRateNormal;
        public float TrailSparkRateWarning => trailSparkRateWarning;

        /// <summary>Clamps the configured telegraph lead into the approved 1.2–1.6 s window.</summary>
        public float ResolveTelegraphLead()
        {
            return Mathf.Clamp(telegraphLeadTime, telegraphMinLead, telegraphMaxLead);
        }

        /// <summary>Particle budget for the given render quality tier.</summary>
        public int GetParticleCount(QualityTier tier)
        {
            switch (tier)
            {
                case QualityTier.Low:
                    return Mathf.Max(0, lowParticleCount);
                case QualityTier.Medium:
                    return Mathf.Max(0, mediumParticleCount);
                default:
                    return Mathf.Max(0, highParticleCount);
            }
        }

        public bool Validate(out string error)
        {
            if (telegraphMinLead <= 0f || telegraphMaxLead < telegraphMinLead)
            {
                error = "telegraph lead window must satisfy 0 < min <= max";
                return false;
            }

            if (telegraphPulseHz <= 0f)
            {
                error = "telegraphPulseHz must be > 0";
                return false;
            }

            if (telegraphAlertEmission < telegraphIdleEmission)
            {
                error = "telegraphAlertEmission must be >= telegraphIdleEmission";
                return false;
            }

            if (shiftFlashDuration <= 0f || shiftRingEndRadius <= shiftRingStartRadius)
            {
                error = "SHIFT ring duration/radius are invalid";
                return false;
            }

            if (shiftSecondRingDelay < 0f || shiftCurtainHeight <= 0f || perfectShiftRingBoost < 1f)
            {
                error = "SHIFT VFX parameters are invalid";
                return false;
            }

            if (lowParticleCount < 0 || mediumParticleCount < 0 || highParticleCount < 0)
            {
                error = "particle budgets must be >= 0";
                return false;
            }

            if (trailPulseHz <= 0f || trailWarningEmission < trailActiveEmission || trailActiveEmission < trailIdleEmission)
            {
                error = "Echo Trail glow parameters are invalid";
                return false;
            }

            if (trailSparkRateNormal < 0f || trailSparkRateWarning < 0f)
            {
                error = "Echo Trail spark rates must be >= 0";
                return false;
            }

            error = null;
            return true;
        }
    }
}
