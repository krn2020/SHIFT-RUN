using ShiftRun.Art;
using ShiftRun.Core;
using ShiftRun.Dimensions;
using ShiftRun.Input;
using ShiftRun.Player;
using ShiftRun.Save;
using ShiftRun.Scoring;
using UnityEditor;
using UnityEngine;

namespace ShiftRun.EditorTools
{
    /// <summary>Creates (or loads) the tuning and art-direction ScriptableObjects and writes defaults.</summary>
    internal sealed class BuilderConfigs
    {
        public RunnerConfig Runner;
        public InputConfig Input;
        public DimensionConfig Dimension;
        public EchoTrailConfig EchoTrail;
        public ScoreConfig Score;
        public ArtConfig Art;

        public static BuilderConfigs CreateOrLoad()
        {
            BuilderUtil.EnsureFolder(ProjectBuilder.Root + "/Data/Movement");
            BuilderUtil.EnsureFolder(ProjectBuilder.Root + "/Data/Dimensions");
            BuilderUtil.EnsureFolder(ProjectBuilder.Root + "/Data/Scoring");
            BuilderUtil.EnsureFolder(ProjectBuilder.Root + "/Data/Art");
            BuilderUtil.EnsureFolder(ProjectBuilder.Root + "/Settings/Input");

            var configs = new BuilderConfigs();
            configs.Runner = LoadOrCreate<RunnerConfig>(ProjectBuilder.Root + "/Data/Movement/RunnerConfig.asset");
            BuilderUtil.Set(configs.Runner, "forwardSpeed", 10f);
            BuilderUtil.Set(configs.Runner, "maxForwardSpeed", 16f);
            BuilderUtil.Set(configs.Runner, "speedIncreasePerSecond", 0f);
            BuilderUtil.SetFloatArray(configs.Runner, "laneX", new[] { -2f, 0f, 2f });
            BuilderUtil.Set(configs.Runner, "startingLane", 1);
            BuilderUtil.Set(configs.Runner, "laneChangeDuration", 0.16f);
            BuilderUtil.Set(configs.Runner, "jumpHeight", 1.9f);
            BuilderUtil.Set(configs.Runner, "gravity", -38f);
            BuilderUtil.Set(configs.Runner, "slideDuration", 0.75f);
            BuilderUtil.Set(configs.Runner, "standingHeight", 2f);
            BuilderUtil.Set(configs.Runner, "slideHeight", 0.85f);
            BuilderUtil.Set(configs.Runner, "bodyRadius", 0.34f);
            BuilderUtil.Set(configs.Runner, "fallDeathY", -5f);
            BuilderUtil.Set(configs.Runner, "grindSnapSpeed", 12f);
            EditorUtility.SetDirty(configs.Runner);

            configs.Input = LoadOrCreate<InputConfig>(ProjectBuilder.Root + "/Settings/Input/InputConfig.asset");
            BuilderUtil.Set(configs.Input, "swipeMinDistancePixels", 72f);
            BuilderUtil.Set(configs.Input, "referenceDpi", 160f);
            BuilderUtil.Set(configs.Input, "swipeMaxDuration", 0.7f);
            BuilderUtil.Set(configs.Input, "gyroDeadZoneDegrees", 4f);
            BuilderUtil.Set(configs.Input, "gyroFullScaleDegrees", 30f);
            BuilderUtil.Set(configs.Input, "gyroSensitivityScale", 1f);
            EditorUtility.SetDirty(configs.Input);

            configs.Dimension = LoadOrCreate<DimensionConfig>(ProjectBuilder.Root + "/Data/Dimensions/DimensionConfig.asset");
            BuilderUtil.Set(configs.Dimension, "initialDimension", (int)DimensionId.Reality);
            BuilderUtil.Set(configs.Dimension, "shiftCooldown", 1f);
            BuilderUtil.Set(configs.Dimension, "perfectShiftCooldownFactor", 0.5f);
            BuilderUtil.Set(configs.Dimension, "transitionDuration", 0.35f);
            BuilderUtil.Set(configs.Dimension, "realityTheme.ambient", new Color(0.32f, 0.38f, 0.44f, 1f));
            BuilderUtil.Set(configs.Dimension, "realityTheme.fog", new Color(0.12f, 0.17f, 0.22f, 1f));
            BuilderUtil.Set(configs.Dimension, "realityTheme.background", new Color(0.085f, 0.12f, 0.16f, 1f));
            BuilderUtil.Set(configs.Dimension, "realityTheme.keyLight", new Color(0.82f, 0.90f, 0.96f, 1f));
            BuilderUtil.Set(configs.Dimension, "realityTheme.keyLightIntensity", 1.35f);
            BuilderUtil.Set(configs.Dimension, "echoTheme.ambient", new Color(0.31f, 0.30f, 0.44f, 1f));
            BuilderUtil.Set(configs.Dimension, "echoTheme.fog", new Color(0.17f, 0.15f, 0.29f, 1f));
            BuilderUtil.Set(configs.Dimension, "echoTheme.background", new Color(0.12f, 0.11f, 0.20f, 1f));
            BuilderUtil.Set(configs.Dimension, "echoTheme.keyLight", new Color(0.80f, 0.76f, 1f, 1f));
            BuilderUtil.Set(configs.Dimension, "echoTheme.keyLightIntensity", 1.28f);
            EditorUtility.SetDirty(configs.Dimension);

            configs.EchoTrail = LoadOrCreate<EchoTrailConfig>(ProjectBuilder.Root + "/Data/Dimensions/EchoTrailConfig.asset");
            BuilderUtil.Set(configs.EchoTrail, "trailDuration", 9f);
            BuilderUtil.Set(configs.EchoTrail, "warningDuration", 1.8f);
            BuilderUtil.Set(configs.EchoTrail, "blinkHz", 7f);
            EditorUtility.SetDirty(configs.EchoTrail);

            configs.Score = LoadOrCreate<ScoreConfig>(ProjectBuilder.Root + "/Data/Scoring/ScoreConfig.asset");
            BuilderUtil.Set(configs.Score, "pointsPerMeter", 1f);
            BuilderUtil.Set(configs.Score, "shardScore", (int)25);
            BuilderUtil.Set(configs.Score, "perfectShiftBonus", (int)100);
            BuilderUtil.Set(configs.Score, "comboMultiplierStep", 0.1f);
            BuilderUtil.Set(configs.Score, "maxMultiplier", 5f);
            BuilderUtil.Set(configs.Score, "maxCombo", 40);
            BuilderUtil.Set(configs.Score, "comboTimeout", 5f);
            EditorUtility.SetDirty(configs.Score);

            configs.Art = LoadOrCreate<ArtConfig>(ProjectBuilder.Root + "/Data/Art/ArtConfig.asset");
            WriteArtDefaults(configs.Art);
            EditorUtility.SetDirty(configs.Art);

            return configs;
        }

        private static void WriteArtDefaults(ArtConfig art)
        {
            // Approved "Cinematic Fantasy Sci-Fi" palette for Neon District.
            BuilderUtil.Set(art, "realityDeep", Hex("18232D"));
            BuilderUtil.Set(art, "realitySlate", Hex("354450"));
            BuilderUtil.Set(art, "realityStone", Hex("77858B"));
            BuilderUtil.Set(art, "realityAmber", Hex("D39B53"));
            BuilderUtil.Set(art, "realityTeal", Hex("4FAFC1"));

            BuilderUtil.Set(art, "echoVoid", Hex("29233F"));
            BuilderUtil.Set(art, "echoMauve", Hex("55466F"));
            BuilderUtil.Set(art, "echoLilac", Hex("81749E"));
            BuilderUtil.Set(art, "echoCyan", Hex("62CDE6"));
            BuilderUtil.Set(art, "echoGold", Hex("E6B96C"));

            BuilderUtil.Set(art, "hazardOrange", Hex("F26A32"));
            BuilderUtil.Set(art, "hazardAmber", Hex("F2B94B"));
            BuilderUtil.Set(art, "hazardRed", Hex("D94B45"));
            BuilderUtil.Set(art, "collectibleGold", Hex("FFD166"));

            BuilderUtil.Set(art, "playerSuit", Hex("22323E"));
            BuilderUtil.Set(art, "playerFabric", Hex("D39B53"));
            BuilderUtil.Set(art, "playerGlow", Hex("62CDE6"));

            BuilderUtil.Set(art, "telegraphLeadTime", 1.4f);
            BuilderUtil.Set(art, "telegraphMinLead", 1.2f);
            BuilderUtil.Set(art, "telegraphMaxLead", 1.6f);
            BuilderUtil.Set(art, "telegraphPulseHz", 3.2f);
            BuilderUtil.Set(art, "telegraphIdleEmission", 0.35f);
            BuilderUtil.Set(art, "telegraphAlertEmission", 2.6f);

            BuilderUtil.Set(art, "shiftFlashDuration", 0.55f);
            BuilderUtil.Set(art, "shiftRingStartRadius", 0.9f);
            BuilderUtil.Set(art, "shiftRingEndRadius", 7.2f);
            BuilderUtil.Set(art, "shiftSecondRingDelay", 0.07f);
            BuilderUtil.Set(art, "shiftCurtainHeight", 3.8f);
            BuilderUtil.Set(art, "perfectShiftRingBoost", 1.3f);
            BuilderUtil.Set(art, "shiftFlashLightIntensity", 5f);
            BuilderUtil.Set(art, "lowParticleCount", 8);
            BuilderUtil.Set(art, "mediumParticleCount", 18);
            BuilderUtil.Set(art, "highParticleCount", 32);

            BuilderUtil.Set(art, "trailPulseHz", 2.2f);
            BuilderUtil.Set(art, "trailIdleEmission", 1.4f);
            BuilderUtil.Set(art, "trailActiveEmission", 2.4f);
            BuilderUtil.Set(art, "trailWarningEmission", 3.2f);
            BuilderUtil.Set(art, "trailSparkRateNormal", 6f);
            BuilderUtil.Set(art, "trailSparkRateWarning", 14f);
        }

        private static Color Hex(string hex)
        {
            return ColorUtility.TryParseHtmlString("#" + hex, out Color color) ? color : Color.magenta;
        }

        private static T LoadOrCreate<T>(string path) where T : ScriptableObject
        {
            T asset = AssetDatabase.LoadAssetAtPath<T>(path);
            if (asset == null)
            {
                asset = ScriptableObject.CreateInstance<T>();
                AssetDatabase.CreateAsset(asset, path);
            }

            return asset;
        }
    }
}
