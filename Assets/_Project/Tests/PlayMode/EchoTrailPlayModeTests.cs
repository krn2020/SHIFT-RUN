using System.Collections;
using NUnit.Framework;
using ShiftRun.Core;
using ShiftRun.Dimensions;
using ShiftRun.Player;
using UnityEngine;
using UnityEngine.TestTools;

namespace ShiftRun.Tests.PlayMode
{
    /// <summary>TEST_PLAN.md В§3.10вЂ“3.11: Echo Trail activation, timeout, holding and cleanup lifecycle.</summary>
    public sealed class EchoTrailPlayModeTests
    {
        private PlayModeHarness _h;

        [SetUp]
        public void SetUp()
        {
            _h = new PlayModeHarness();
        }

        [UnityTearDown]
        public IEnumerator TearDown()
        {
            _h.Dispose();
            yield return null;
        }

        [UnityTest]
        public IEnumerator EchoTrail_ActivatesInEcho_AndDeactivatesWhenTimerExpires()
        {
            EchoTrailConfig trailConfig = CreateTrailConfig(trailDuration: 1.2f, warningDuration: 0.4f);
            var rig = CreateEchoRig(out RunnerController runner, out DimensionController dimensions);
            yield return _h.StartRunning(rig.Flow);
            Assert.AreEqual(ShiftOutcome.Success, dimensions.TryShift(), "Setup: shift to Echo must succeed.");

            TrailRig trail = CreateAnchor(runner, trailConfig);
            yield return PlayModeHarness.WaitUntil(() => trail.Anchor.IsActivated, 2f, "Echo Trail anchor never activated in Echo.");
            float activatedAt = Time.time;

            Assert.IsTrue(trail.Root.activeSelf, "Trail root must be enabled while active.");
            Assert.IsTrue(trail.ColliderLive, "Temporary trail platforms must have active colliders.");
            Assert.IsTrue(dimensions.CurrentDimension == DimensionId.Echo);

            yield return PlayModeHarness.WaitUntil(() => !trail.Anchor.IsActivated, 4f, "Echo Trail never expired.");
            float activeDuration = Time.time - activatedAt;

            Assert.Greater(activeDuration, 1.0f, "Echo Trail disappeared earlier than its timer.");
            Assert.Less(activeDuration, 2.2f, "Echo Trail stayed active far longer than its timer.");
            Assert.IsFalse(trail.Root.activeSelf, "Trail root must be disabled after timeout.");
            Assert.IsFalse(trail.ColliderLive, "Temporary platform colliders must be off after timeout.");
            Assert.AreEqual(0f, trail.Anchor.TimeRemaining, 0.0001f);
            Assert.IsTrue(runner.IsAlive);
        }

        [UnityTest]
        public IEnumerator EchoTrail_HoldsWhileRunnerIsAboveTrail_AndDeactivatesAfterRunnerLeaves()
        {
            EchoTrailConfig trailConfig = CreateTrailConfig(trailDuration: 0.4f, warningDuration: 0.1f);
            var rig = CreateEchoRig(out RunnerController runner, out DimensionController dimensions);
            yield return _h.StartRunning(rig.Flow);
            Assert.AreEqual(ShiftOutcome.Success, dimensions.TryShift(), "Setup: shift to Echo must succeed.");

            // Trail range starts at the anchor and ends 8 m ahead, so the runner is over it when the timer expires.
            TrailRig trail = CreateAnchor(runner, trailConfig, trailStartOffsetZ: 0f, trailEndOffsetZ: 8f);
            yield return PlayModeHarness.WaitUntil(() => trail.Anchor.IsActivated, 2f, "Echo Trail anchor never activated in Echo.");
            float activatedAt = Time.time;

            yield return PlayModeHarness.WaitUntil(() => Time.time - activatedAt > 0.65f, 2f);
            Assert.IsTrue(trail.Anchor.IsActivated, "Trail must not vanish under the runner when its timer expires.");
            Assert.IsTrue(trail.Anchor.IsHolding, "Anchor should report holding while the runner is above the trail.");
            Assert.IsTrue(trail.Root.activeSelf);

            yield return PlayModeHarness.WaitUntil(() => !trail.Anchor.IsActivated, 4f, "Held Echo Trail never deactivated after the runner left it.");
            Assert.Greater(runner.transform.position.z, trail.Anchor.transform.position.z + 7.5f, "Trail should only end once the runner has left its range.");
            Assert.IsFalse(trail.Anchor.IsHolding);
            Assert.IsFalse(trail.Root.activeSelf);
            Assert.IsFalse(trail.ColliderLive);
        }

        [UnityTest]
        public IEnumerator EchoTrail_TimerIsFrozenDuringPause_ThenCleanupCompletesAfterResume()
        {
            EchoTrailConfig trailConfig = CreateTrailConfig(trailDuration: 1.0f, warningDuration: 0.3f);
            var rig = CreateEchoRig(out RunnerController runner, out DimensionController dimensions);
            yield return _h.StartRunning(rig.Flow);
            Assert.AreEqual(ShiftOutcome.Success, dimensions.TryShift(), "Setup: shift to Echo must succeed.");

            TrailRig trail = CreateAnchor(runner, trailConfig);
            yield return PlayModeHarness.WaitUntil(() => trail.Anchor.IsActivated, 2f, "Echo Trail anchor never activated in Echo.");
            yield return PlayModeHarness.WaitScaled(0.25f);

            rig.Flow.PauseRun();
            float remainingAtPause = trail.Anchor.TimeRemaining;
            for (int i = 0; i < 6; i++)
            {
                yield return null;
            }

            Assert.AreEqual(GameState.Paused, rig.Flow.State);
            Assert.IsTrue(trail.Anchor.IsActivated, "Trail state must be preserved while paused.");
            Assert.IsTrue(trail.Root.activeSelf);
            Assert.AreEqual(remainingAtPause, trail.Anchor.TimeRemaining, 0.001f, "Trail timer must not tick during Pause.");

            rig.Flow.ResumeRun();
            yield return PlayModeHarness.WaitUntil(() => !trail.Anchor.IsActivated, 4f, "Echo Trail never cleaned up after Resume.");
            Assert.IsFalse(trail.Root.activeSelf, "Trail root must be disabled after cleanup.");
            Assert.IsFalse(trail.ColliderLive);
        }

        [UnityTest]
        public IEnumerator EchoTrail_DeactivatesWhenRunnerDies()
        {
            EchoTrailConfig trailConfig = CreateTrailConfig(trailDuration: 5f, warningDuration: 1f);
            var rig = CreateEchoRig(out RunnerController runner, out DimensionController dimensions);
            yield return _h.StartRunning(rig.Flow);
            Assert.AreEqual(ShiftOutcome.Success, dimensions.TryShift(), "Setup: shift to Echo must succeed.");

            TrailRig trail = CreateAnchor(runner, trailConfig);
            yield return PlayModeHarness.WaitUntil(() => trail.Anchor.IsActivated, 2f, "Echo Trail anchor never activated in Echo.");
            Assert.IsTrue(trail.Root.activeSelf);

            runner.Kill(DeathCause.Collision);
            Assert.AreEqual(GameState.GameOver, rig.Flow.State);
            yield return null;
            yield return null;

            Assert.IsFalse(trail.Anchor.IsActivated, "Trail must be cleaned up on runner death.");
            Assert.IsFalse(trail.Root.activeSelf, "Trail platforms must be disabled after runner death.");
            Assert.IsFalse(trail.ColliderLive);
        }

        private EchoTrailConfig CreateTrailConfig(float trailDuration, float warningDuration)
        {
            EchoTrailConfig config = _h.Config<EchoTrailConfig>();
            PlayModeHarness.SetField(config, "trailDuration", trailDuration);
            PlayModeHarness.SetField(config, "warningDuration", warningDuration);
            return config;
        }

        private (GameFlow Flow, RunnerController Runner, DimensionController Dimensions) CreateEchoRig(out RunnerController runner, out DimensionController dimensions)
        {
            RunnerConfig runnerConfig = _h.Config<RunnerConfig>();
            DimensionConfig dimensionConfig = _h.Config<DimensionConfig>();
            GameFlow flow = _h.CreateFlow();
            _h.CreateFloor();
            runner = _h.CreateRunner(Vector3.zero, runnerConfig);
            dimensions = _h.CreateDimensionController(dimensionConfig, runner);
            return (flow, runner, dimensions);
        }

        private TrailRig CreateAnchor(RunnerController runner, EchoTrailConfig config, float trailStartOffsetZ = 14f, float trailEndOffsetZ = 34f)
        {
            GameObject trailRoot = _h.Root("[TrailRoot]");
            GameObject slab = GameObject.CreatePrimitive(PrimitiveType.Cube);
            _h.Track(slab);
            slab.name = "TrailSlab";
            slab.transform.SetParent(trailRoot.transform, false);
            slab.transform.localPosition = new Vector3(0f, 3f, 16f);

            EchoTrailAnchor anchor = null;
            _h.CreateTriggerModule(
                "[EchoTrailAnchor]",
                runner.transform.position + new Vector3(0f, 1f, 0.9f),
                new Vector3(4f, 3f, 1.6f),
                go =>
                {
                    anchor = go.AddComponent<EchoTrailAnchor>();
                    PlayModeHarness.SetField(anchor, "config", config);
                    PlayModeHarness.SetField(anchor, "trailRoot", trailRoot);
                    PlayModeHarness.SetField(anchor, "trailStartOffsetZ", trailStartOffsetZ);
                    PlayModeHarness.SetField(anchor, "trailEndOffsetZ", trailEndOffsetZ);
                });

            return new TrailRig
            {
                Anchor = anchor,
                Root = trailRoot,
                SlabCollider = slab.GetComponent<Collider>(),
                SlabRenderer = slab.GetComponent<Renderer>()
            };
        }

        private sealed class TrailRig
        {
            public EchoTrailAnchor Anchor;
            public GameObject Root;
            public Collider SlabCollider;
            public Renderer SlabRenderer;
            public bool ColliderLive => SlabCollider != null && SlabCollider.enabled && SlabCollider.gameObject.activeInHierarchy;
        }
    }
}
