using System;
using ShiftRun.Core;
using UnityEngine;

namespace ShiftRun.Dimensions
{
    [Serializable]
    public struct WorldTheme
    {
        public Color ambient;
        public Color fog;
        public Color background;
        public Color keyLight;
        public float keyLightIntensity;
    }

    /// <summary>SHIFT rules and per-dimension lighting themes.</summary>
    [CreateAssetMenu(menuName = "Shift Run/Config/Dimension Config", fileName = "DimensionConfig")]
    public sealed class DimensionConfig : ScriptableObject
    {
        [SerializeField] private DimensionId initialDimension = DimensionId.Reality;
        [SerializeField] private float shiftCooldown = 1f;
        [SerializeField, Range(0f, 1f)] private float perfectShiftCooldownFactor = 0.5f;
        [SerializeField] private float transitionDuration = 0.35f;

        [Header("Reality theme")]
        [SerializeField] private WorldTheme realityTheme = new WorldTheme
        {
            ambient = new Color(0.32f, 0.38f, 0.44f),
            fog = new Color(0.12f, 0.17f, 0.22f),
            background = new Color(0.085f, 0.12f, 0.16f),
            keyLight = new Color(0.82f, 0.90f, 0.96f),
            keyLightIntensity = 1.35f
        };

        [Header("Echo theme")]
        [SerializeField] private WorldTheme echoTheme = new WorldTheme
        {
            ambient = new Color(0.31f, 0.30f, 0.44f),
            fog = new Color(0.17f, 0.15f, 0.29f),
            background = new Color(0.12f, 0.11f, 0.20f),
            keyLight = new Color(0.80f, 0.76f, 1f),
            keyLightIntensity = 1.28f
        };

        public DimensionId InitialDimension => initialDimension;
        public float ShiftCooldown => shiftCooldown;
        public float PerfectShiftCooldownFactor => perfectShiftCooldownFactor;
        public float TransitionDuration => transitionDuration;

        public WorldTheme GetTheme(DimensionId dimension)
        {
            return dimension == DimensionId.Reality ? realityTheme : echoTheme;
        }

        public bool Validate(out string error)
        {
            if (shiftCooldown < 0f)
            {
                error = "shiftCooldown must be >= 0";
                return false;
            }

            if (transitionDuration < 0f)
            {
                error = "transitionDuration must be >= 0";
                return false;
            }

            error = null;
            return true;
        }
    }
}
