using NUnit.Framework;
using ShiftRun.Art;
using ShiftRun.Core;
using UnityEngine;

namespace ShiftRun.Tests.EditMode
{
    public sealed class ArtConfigTests
    {
        private ArtConfig _config;

        [SetUp]
        public void SetUp()
        {
            _config = ScriptableObject.CreateInstance<ArtConfig>();
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(_config);
        }

        [Test]
        public void ArtConfig_DefaultsAreValidAndUseApprovedPalette()
        {
            Assert.IsTrue(_config.Validate(out string error), error);
            // Sprint Review 03 palette: slightly desaturated, less bloom-prone hazard/collectible tones.
            Assert.AreEqual(new Color(0.910f, 0.345f, 0.180f, 1f), _config.HazardOrange);
            Assert.AreEqual(new Color(0.960f, 0.690f, 0.255f, 1f), _config.HazardAmber);
            Assert.AreEqual(new Color(0.835f, 0.220f, 0.205f, 1f), _config.HazardRed);
            Assert.AreEqual(new Color(0.980f, 0.760f, 0.365f, 1f), _config.CollectibleGold);
            Assert.AreNotEqual(_config.RealityDeep, _config.EchoVoid);
            Assert.AreNotEqual(_config.RealityTeal, _config.EchoCyan);
        }

        [Test]
        public void ArtConfig_TelegraphLead_IsClampedToApprovedWindow()
        {
            Assert.AreEqual(1.4f, _config.ResolveTelegraphLead(), 0.0001f);
            var so = new UnityEditor.SerializedObject(_config);
            so.FindProperty("telegraphLeadTime").floatValue = 0.4f;
            so.ApplyModifiedPropertiesWithoutUndo();
            Assert.AreEqual(1.2f, _config.ResolveTelegraphLead(), 0.0001f);
            so.FindProperty("telegraphLeadTime").floatValue = 4f;
            so.ApplyModifiedPropertiesWithoutUndo();
            Assert.AreEqual(1.6f, _config.ResolveTelegraphLead(), 0.0001f);
        }

        [Test]
        public void ArtConfig_ParticleBudget_ScalesWithQualityTier()
        {
            Assert.Less(_config.GetParticleCount(QualityTier.Low), _config.GetParticleCount(QualityTier.Medium));
            Assert.Less(_config.GetParticleCount(QualityTier.Medium), _config.GetParticleCount(QualityTier.High));
            Assert.GreaterOrEqual(_config.GetParticleCount(QualityTier.Low), 0);
        }

        [Test]
        public void ObstacleTelegraph_AlertLevel_RampsWithinLeadDistance()
        {
            // At 10 m/s and 1.4 s lead the telegraph starts roughly 14 m ahead.
            Assert.AreEqual(0f, ObstacleTelegraph.ComputeAlertLevel(40f, 10f, _config), 0.0001f);
            Assert.AreEqual(0f, ObstacleTelegraph.ComputeAlertLevel(-3f, 10f, _config), 0.0001f);
            float mid = ObstacleTelegraph.ComputeAlertLevel(7f, 10f, _config);
            float near = ObstacleTelegraph.ComputeAlertLevel(1f, 10f, _config);
            Assert.Greater(mid, 0f);
            Assert.Greater(near, mid);
            Assert.LessOrEqual(near, 1f);
            // Faster runner: same deltaZ is closer in time, so the alert must be at least as high.
            Assert.GreaterOrEqual(ObstacleTelegraph.ComputeAlertLevel(7f, 16f, _config), mid);
        }

        [Test]
        public void ArtConfig_RejectsInvalidTelegraphWindow()
        {
            var so = new UnityEditor.SerializedObject(_config);
            so.FindProperty("telegraphMinLead").floatValue = 2f;
            so.FindProperty("telegraphMaxLead").floatValue = 1f;
            so.ApplyModifiedPropertiesWithoutUndo();
            Assert.IsFalse(_config.Validate(out string error));
            Assert.IsNotEmpty(error);
        }
    }
}
