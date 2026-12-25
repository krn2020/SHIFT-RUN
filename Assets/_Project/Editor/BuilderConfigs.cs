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
    /// <summary>Creates (or loads) the tuning ScriptableObjects and writes the MVP defaults.</summary>
    internal sealed class BuilderConfigs
    {
        public RunnerConfig Runner;
        public InputConfig Input;
        public DimensionConfig Dimension;
        public EchoTrailConfig EchoTrail;
        public ScoreConfig Score;

        public static BuilderConfigs CreateOrLoad()
        {
            BuilderUtil.EnsureFolder(ProjectBuilder.Root + "/Data/Movement");
            BuilderUtil.EnsureFolder(ProjectBuilder.Root + "/Data/Dimensions");
            BuilderUtil.EnsureFolder(ProjectBuilder.Root + "/Data/Scoring");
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

            return configs;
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
