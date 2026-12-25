using System.Collections.Generic;
using NUnit.Framework;
using ShiftRun.Core;
using ShiftRun.Dimensions;
using ShiftRun.Input;
using ShiftRun.Player;
using ShiftRun.Scoring;
using ShiftRun.Track;
using UnityEngine;

namespace ShiftRun.Tests.EditMode
{
    public sealed class ConfigValidationTests
    {
        private readonly List<Object> _created = new List<Object>();

        private T Create<T>() where T : ScriptableObject
        {
            T asset = ScriptableObject.CreateInstance<T>();
            _created.Add(asset);
            return asset;
        }

        [TearDown]
        public void TearDown()
        {
            for (int i = 0; i < _created.Count; i++)
            {
                if (_created[i] != null)
                {
                    Object.DestroyImmediate(_created[i]);
                }
            }

            _created.Clear();
        }

        [Test]
        public void AllConfigs_DefaultValuesAreValid()
        {
            Assert.IsTrue(Create<RunnerConfig>().Validate(out string runnerError), runnerError);
            Assert.IsTrue(Create<InputConfig>().Validate(out string inputError), inputError);
            Assert.IsTrue(Create<DimensionConfig>().Validate(out string dimensionError), dimensionError);
            Assert.IsTrue(Create<EchoTrailConfig>().Validate(out string trailError), trailError);
            Assert.IsTrue(Create<ScoreConfig>().Validate(out string scoreError), scoreError);
        }

        [Test]
        public void RunnerConfig_LaneGeometryDefaultsMatchDesign()
        {
            RunnerConfig config = Create<RunnerConfig>();

            Assert.AreEqual(3, config.LaneCount);
            Assert.AreEqual(-2f, config.GetLaneX(0));
            Assert.AreEqual(0f, config.GetLaneX(1));
            Assert.AreEqual(2f, config.GetLaneX(2));
            Assert.AreEqual(1, config.StartingLane);
            Assert.AreEqual(10f, config.ForwardSpeed);
            Assert.AreEqual(2f, config.LaneSpacing, 0.0001f);
        }

        [Test]
        public void DimensionConfig_ThemesDifferBetweenLayers()
        {
            DimensionConfig config = Create<DimensionConfig>();

            WorldTheme reality = config.GetTheme(DimensionId.Reality);
            WorldTheme echo = config.GetTheme(DimensionId.Echo);

            Assert.AreNotEqual(reality.background, echo.background);
            Assert.AreNotEqual(reality.fog, echo.fog);
            Assert.AreEqual(DimensionId.Reality, config.InitialDimension);
        }

        [Test]
        public void SegmentDefinition_DefaultIsValid()
        {
            SegmentDefinition definition = Create<SegmentDefinition>();
            var errors = new List<string>();
            definition.Validate(errors);

            Assert.IsEmpty(errors);
            Assert.IsFalse(definition.AllowShift);
            Assert.AreEqual(DimensionMask.Both, definition.AllowedDimensions);
        }

        [TestCase(DimensionMask.None)]
        public void SegmentDefinition_RejectsEmptyDimensionMask(DimensionMask mask)
        {
            SegmentDefinition definition = Create<SegmentDefinition>();
            var so = new UnityEditor.SerializedObject(definition);
            so.FindProperty("allowedDimensions").intValue = (int)mask;
            so.ApplyModifiedPropertiesWithoutUndo();

            var errors = new List<string>();
            definition.Validate(errors);

            Assert.IsNotEmpty(errors);
        }

        [Test]
        public void SegmentDefinition_RejectsTagWithoutMatchingFeature()
        {
            SegmentDefinition definition = Create<SegmentDefinition>();
            var so = new UnityEditor.SerializedObject(definition);
            so.FindProperty("tags").intValue = (int)(SegmentTag.Parkour | SegmentTag.EchoTrail | SegmentTag.ShiftTutorial);
            so.ApplyModifiedPropertiesWithoutUndo();

            var errors = new List<string>();
            definition.Validate(errors);

            Assert.AreEqual(3, errors.Count);
        }

        [Test]
        public void InputConfig_DefaultTiltRangeIsValid()
        {
            InputConfig config = Create<InputConfig>();

            Assert.AreEqual(4f, config.GyroDeadZoneDegrees);
            Assert.AreEqual(30f, config.GyroFullScaleDegrees);
            Assert.IsTrue(config.Validate(out string error), error);
        }

        [Test]
        public void InputConfig_RejectsFullScaleNotGreaterThanDeadZone()
        {
            InputConfig config = Create<InputConfig>();
            var so = new UnityEditor.SerializedObject(config);
            so.FindProperty("gyroDeadZoneDegrees").floatValue = 30f;
            so.FindProperty("gyroFullScaleDegrees").floatValue = 30f;
            so.ApplyModifiedPropertiesWithoutUndo();

            Assert.IsFalse(config.Validate(out string error));
            Assert.AreEqual("gyroFullScaleDegrees must be greater than gyroDeadZoneDegrees", error);
        }

        [Test]
        public void InputConfig_RejectsNegativeDeadZone()
        {
            InputConfig config = Create<InputConfig>();
            var so = new UnityEditor.SerializedObject(config);
            so.FindProperty("gyroDeadZoneDegrees").floatValue = -1f;
            so.ApplyModifiedPropertiesWithoutUndo();

            Assert.IsFalse(config.Validate(out string error));
            Assert.AreEqual("gyroDeadZoneDegrees must be >= 0", error);
        }

        [Test]
        public void DimensionMask_ContainsAndOppositeWork()
        {
            Assert.IsTrue(DimensionMask.Both.Contains(DimensionId.Reality));
            Assert.IsTrue(DimensionMask.Both.Contains(DimensionId.Echo));
            Assert.IsFalse(DimensionMask.Reality.Contains(DimensionId.Echo));
            Assert.AreEqual(DimensionId.Echo, DimensionId.Reality.Opposite());
            Assert.AreEqual(DimensionId.Reality, DimensionId.Echo.Opposite());
        }
    }
}
