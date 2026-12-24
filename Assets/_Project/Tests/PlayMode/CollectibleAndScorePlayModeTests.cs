using System;
using System.Collections;
using NUnit.Framework;
using ShiftRun.Collectibles;
using ShiftRun.Core;
using ShiftRun.Player;
using ShiftRun.Save;
using ShiftRun.Scoring;
using UnityEngine;
using UnityEngine.TestTools;

namespace ShiftRun.Tests.PlayMode
{
    /// <summary>TEST_PLAN.md §3.12 + score persistence: collectible single grant and best-score saving.</summary>
    public sealed class CollectibleAndScorePlayModeTests
    {
        private PlayModeHarness _h;
        private (bool hadScore, int score, bool hadDistance, float distance) _bestBackup;

        [SetUp]
        public void SetUp()
        {
            _h = new PlayModeHarness();
            _bestBackup = PlayModeHarness.BackupBest();
            PlayModeHarness.ClearBest();
        }

        [UnityTearDown]
        public IEnumerator TearDown()
        {
            _h.Dispose();
            PlayModeHarness.RestoreBest(_bestBackup);
            yield return null;
        }

        [UnityTest]
        public IEnumerator Collectible_GrantsOnce_AndCannotBeCollectedAgainAfterReactivation()
        {
            RunnerConfig runnerConfig = _h.Config<RunnerConfig>();
            GameFlow flow = _h.CreateFlow();
            _h.CreateFloor();
            RunnerController runner = _h.CreateRunner(Vector3.zero, runnerConfig);
            ScoreManager scoreManager = _h.CreateScoreManager(null, runner, flow);
            Collectible collectible = CreateCollectible(new Vector3(0f, 1f, 4f));

            int collectedEvents = 0;
            Action<int> onCollected = _ => collectedEvents++;
            GameEvents.CollectibleCollected += onCollected;
            try
            {
                yield return _h.StartRunning(flow);
                yield return PlayModeHarness.WaitUntil(() => collectible.IsCollected, 3f, "Runner never collected the Echo Shard.");

                Assert.AreEqual(1, collectedEvents, "Collectible event must fire exactly once.");
                Assert.AreEqual(1, scoreManager.Shards);
                Assert.AreEqual(1, scoreManager.Combo);
                Assert.GreaterOrEqual(scoreManager.Score, 25, "Shard score must be added to the run score.");
                Assert.IsFalse(collectible.gameObject.activeSelf, "Collected shard hides itself.");

                // Simulate a pool handing the same object out again without resetting its collected flag.
                collectible.gameObject.SetActive(true);
                collectible.transform.position = runner.transform.position + new Vector3(0f, 1f, 1f);
                Physics.SyncTransforms();
                yield return PlayModeHarness.WaitScaled(0.4f);

                Assert.AreEqual(1, collectedEvents, "A returned collectible must not grant its reward a second time.");
                Assert.AreEqual(1, scoreManager.Shards);
                Assert.IsTrue(collectible.IsCollected);
                Assert.IsTrue(collectible.gameObject.activeSelf, "Re-collected guard should simply ignore the runner.");
            }
            finally
            {
                GameEvents.CollectibleCollected -= onCollected;
            }
        }

        [UnityTest]
        public IEnumerator RunEnd_PersistsBestScoreAndDistance_WhenNewRecord()
        {
            RunnerConfig runnerConfig = _h.Config<RunnerConfig>();
            ScoreConfig scoreConfig = _h.Config<ScoreConfig>();
            GameFlow flow = _h.CreateFlow();
            _h.CreateFloor();
            RunnerController runner = _h.CreateRunner(Vector3.zero, runnerConfig);
            ScoreManager scoreManager = _h.CreateScoreManager(scoreConfig, runner, flow);
            yield return _h.StartRunning(flow);
            yield return PlayModeHarness.WaitScaled(0.4f);

            runner.Kill(DeathCause.Collision);

            Assert.AreEqual(GameState.GameOver, flow.State);
            Assert.IsTrue(scoreManager.IsFinalized, "ScoreManager must finalize when the run ends.");
            RunResult result = scoreManager.LastResult;
            Assert.Greater(result.Score, 0);
            Assert.Greater(result.Distance, 2f);
            Assert.AreEqual(RunEndReason.Collision, result.Reason);
            Assert.IsTrue(result.IsNewBestScore);
            Assert.IsTrue(result.IsNewBestDistance);
            Assert.AreEqual(result.Score, PlayerPrefs.GetInt(SaveKeys.BestScore, 0), "Best score must be written to local save.");
            Assert.AreEqual(result.Distance, PlayerPrefs.GetFloat(SaveKeys.BestDistance, 0f), 0.001f, "Best distance must be written to local save.");
            Assert.AreEqual(result.Score, result.BestScore);
            Assert.AreEqual(result.Distance, result.BestDistance, 0.001f);

            // Further kills/finish events must not double-finalize the run.
            runner.Kill(DeathCause.Fell);
            flow.CompleteRun();
            Assert.AreEqual(result.Score, scoreManager.LastResult.Score);
            Assert.AreEqual(RunEndReason.Collision, scoreManager.LastResult.Reason);
        }

        [UnityTest]
        public IEnumerator RunEnd_DoesNotOverwriteHigherStoredBest()
        {
            const int storedBestScore = 999999;
            const float storedBestDistance = 8888f;
            PlayerPrefs.SetInt(SaveKeys.BestScore, storedBestScore);
            PlayerPrefs.SetFloat(SaveKeys.BestDistance, storedBestDistance);
            PlayerPrefs.Save();

            RunnerConfig runnerConfig = _h.Config<RunnerConfig>();
            GameFlow flow = _h.CreateFlow();
            _h.CreateFloor();
            RunnerController runner = _h.CreateRunner(Vector3.zero, runnerConfig);
            ScoreManager scoreManager = _h.CreateScoreManager(null, runner, flow);
            yield return _h.StartRunning(flow);
            yield return PlayModeHarness.WaitScaled(0.3f);

            runner.Kill(DeathCause.Collision);

            RunResult result = scoreManager.LastResult;
            Assert.IsTrue(scoreManager.IsFinalized);
            Assert.IsFalse(result.IsNewBestScore, "A lower score must not be flagged as a new best.");
            Assert.IsFalse(result.IsNewBestDistance, "A lower distance must not be flagged as a new best.");
            Assert.AreEqual(storedBestScore, PlayerPrefs.GetInt(SaveKeys.BestScore, 0), "Stored best score must remain untouched.");
            Assert.AreEqual(storedBestDistance, PlayerPrefs.GetFloat(SaveKeys.BestDistance, 0f), 0.001f, "Stored best distance must remain untouched.");
            Assert.AreEqual(storedBestScore, result.BestScore);
            Assert.AreEqual(storedBestDistance, result.BestDistance, 0.001f);
        }

        private Collectible CreateCollectible(Vector3 position)
        {
            GameObject go = _h.InactiveRoot("[EchoShard]");
            go.transform.position = position;
            var box = go.AddComponent<BoxCollider>();
            box.isTrigger = true;
            box.size = new Vector3(1.6f, 2.4f, 1.4f);
            var collectible = go.AddComponent<Collectible>();
            go.SetActive(true);
            Physics.SyncTransforms();
            return collectible;
        }
    }
}
