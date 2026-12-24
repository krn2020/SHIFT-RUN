using NUnit.Framework;
using ShiftRun.Scoring;
using UnityEngine;

namespace ShiftRun.Tests.EditMode
{
    public sealed class ScoreLedgerTests
    {
        private ScoreConfig _config;
        private ScoreLedger _ledger;

        [SetUp]
        public void SetUp()
        {
            _config = ScriptableObject.CreateInstance<ScoreConfig>();
            _ledger = new ScoreLedger(_config);
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(_config);
        }

        [Test]
        public void AddDistance_AccumulatesScoreAtBaseMultiplier()
        {
            _ledger.AddDistance(10f);
            _ledger.AddDistance(5.5f);

            Assert.AreEqual(15.5f, _ledger.Distance, 0.0001f);
            Assert.AreEqual(15, _ledger.Score);
            Assert.AreEqual(1f, _ledger.Multiplier, 0.0001f);
        }

        [Test]
        public void AddCollectible_GrantsShardScoreAndIncreasesCombo()
        {
            _ledger.AddCollectible(1);
            _ledger.AddCollectible(1);

            Assert.AreEqual(2, _ledger.Shards);
            Assert.AreEqual(2, _ledger.Combo);
            Assert.AreEqual(1.2f, _ledger.Multiplier, 0.0001f);
            Assert.AreEqual(25 + 27.5f, _ledger.Score, 0.51f);
        }

        [Test]
        public void AddPerfectShift_GrantsBonusAndCombo()
        {
            _ledger.AddPerfectShift();

            Assert.AreEqual(100, _ledger.Score);
            Assert.AreEqual(1, _ledger.Combo);
            Assert.AreEqual(1.1f, _ledger.Multiplier, 0.0001f);
        }

        [Test]
        public void Multiplier_IsCappedAtConfiguredMaximum()
        {
            for (int i = 0; i < 100; i++)
            {
                _ledger.AddCollectible(1);
            }

            Assert.AreEqual(40, _ledger.Combo);
            Assert.AreEqual(5f, _ledger.Multiplier, 0.0001f);
        }

        [Test]
        public void Tick_ResetsComboAfterTimeout()
        {
            _ledger.AddCollectible(1);
            _ledger.Tick(2f);
            Assert.AreEqual(1, _ledger.Combo);

            _ledger.Tick(4f);
            Assert.AreEqual(0, _ledger.Combo);
            Assert.AreEqual(1f, _ledger.Multiplier, 0.0001f);
        }

        [Test]
        public void Reset_ClearsAllRunState()
        {
            _ledger.AddDistance(50f);
            _ledger.AddCollectible(2);
            _ledger.AddPerfectShift();
            _ledger.Reset();

            Assert.AreEqual(0, _ledger.Score);
            Assert.AreEqual(0f, _ledger.Distance);
            Assert.AreEqual(0, _ledger.Shards);
            Assert.AreEqual(0, _ledger.Combo);
        }

        [Test]
        public void Snapshot_ReflectsCurrentValues()
        {
            _ledger.AddDistance(12f);
            _ledger.AddCollectible(3);
            ScoreSnapshot snapshot = _ledger.Snapshot();

            Assert.AreEqual(_ledger.Score, snapshot.Score);
            Assert.AreEqual(12f, snapshot.Distance, 0.0001f);
            Assert.AreEqual(3, snapshot.Shards);
            Assert.AreEqual(1, snapshot.Combo);
            Assert.AreEqual(1.1f, snapshot.Multiplier, 0.0001f);
        }
    }
}
