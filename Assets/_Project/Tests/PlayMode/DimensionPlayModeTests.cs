using System.Collections;
using System.Collections.Generic;
using NUnit.Framework;
using ShiftRun.Core;
using ShiftRun.Dimensions;
using ShiftRun.Player;
using ShiftRun.Track;
using UnityEngine;
using UnityEngine.TestTools;

namespace ShiftRun.Tests.PlayMode
{
    /// <summary>TEST_PLAN.md §3.8–3.9: Reality/Echo switching, safe-shift validation, segment rules and Perfect Shift.</summary>
    public sealed class DimensionPlayModeTests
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
        public IEnumerator Shift_TogglesDimensionCollidersAndEnforcesCooldown()
        {
            RunnerConfig runnerConfig = _h.Config<RunnerConfig>();
            DimensionConfig dimensionConfig = _h.Config<DimensionConfig>();
            GameFlow flow = _h.CreateFlow();
            _h.CreateFloor();
            RunnerController runner = _h.CreateRunner(Vector3.zero, runnerConfig);
            DimensionController dimensions = _h.CreateDimensionController(dimensionConfig, runner);
            DimensionObject realityObj = _h.CreateDimensionObject("[RealityBlock]", new Vector3(20f, 1f, 20f), new Vector3(0.5f, 0.5f, 0.5f), DimensionMask.Reality);
            DimensionObject echoObj = _h.CreateDimensionObject("[EchoBlock]", new Vector3(20f, 1f, 30f), new Vector3(0.5f, 0.5f, 0.5f), DimensionMask.Echo);
            DimensionObject sharedObj = _h.CreateDimensionObject("[SharedBlock]", new Vector3(20f, 1f, 40f), new Vector3(0.5f, 0.5f, 0.5f), DimensionMask.Both);

            var transitions = new List<DimensionId>();
            dimensions.DimensionChanged += (_, to) => transitions.Add(to);

            yield return _h.StartRunning(flow);
            yield return null;

            Assert.AreEqual(DimensionId.Reality, dimensions.CurrentDimension);
            Assert.IsTrue(realityObj.CurrentlyActive);
            Assert.IsTrue(realityObj.GetComponent<Collider>().enabled);
            Assert.IsFalse(echoObj.CurrentlyActive);
            Assert.IsFalse(echoObj.GetComponent<Collider>().enabled);
            Assert.IsTrue(sharedObj.GetComponent<Collider>().enabled);

            Assert.AreEqual(ShiftOutcome.Success, dimensions.TryShift());
            Assert.AreEqual(DimensionId.Echo, dimensions.CurrentDimension);
            Assert.IsFalse(realityObj.CurrentlyActive);
            Assert.IsFalse(realityObj.GetComponent<Collider>().enabled, "Reality collider must turn off in Echo.");
            Assert.IsTrue(echoObj.CurrentlyActive);
            Assert.IsTrue(echoObj.GetComponent<Collider>().enabled, "Echo collider must turn on in Echo.");
            Assert.IsTrue(sharedObj.GetComponent<Collider>().enabled, "Shared objects must stay active.");
            Assert.AreEqual(1, transitions.Count);
            Assert.AreEqual(DimensionId.Echo, transitions[0]);

            Assert.AreEqual(ShiftOutcome.RejectedCooldown, dimensions.TryShift(), "Immediate second SHIFT must hit cooldown.");
            Assert.AreEqual(DimensionId.Echo, dimensions.CurrentDimension);
            Assert.IsTrue(echoObj.GetComponent<Collider>().enabled);
            Assert.Greater(dimensions.CooldownRemaining, 0f);

            yield return PlayModeHarness.WaitUntil(
                () => dimensions.CooldownRemaining <= 0f,
                3f,
                "Shift cooldown never expired.");

            Assert.AreEqual(ShiftOutcome.Success, dimensions.TryShift());
            Assert.AreEqual(DimensionId.Reality, dimensions.CurrentDimension);
            Assert.IsTrue(realityObj.GetComponent<Collider>().enabled);
            Assert.IsFalse(echoObj.GetComponent<Collider>().enabled);
            Assert.AreEqual(2, transitions.Count);
            Assert.AreEqual(DimensionId.Reality, transitions[1]);
        }

        [UnityTest]
        public IEnumerator Shift_UnsafeTargetOverlappingRunner_IsRejectedWithoutSideEffects()
        {
            RunnerConfig runnerConfig = _h.Config<RunnerConfig>();
            DimensionConfig dimensionConfig = _h.Config<DimensionConfig>();
            GameFlow flow = _h.CreateFlow();
            _h.CreateFloor();
            RunnerController runner = _h.CreateRunner(Vector3.zero, runnerConfig);
            DimensionController dimensions = _h.CreateDimensionController(dimensionConfig, runner);
            DimensionObject realityObj = _h.CreateDimensionObject("[RealityBlock]", new Vector3(20f, 1f, 20f), new Vector3(0.5f, 0.5f, 0.5f), DimensionMask.Reality);
            yield return _h.StartRunning(flow);

            // Echo-only cargo block spawned at the runner's current location: switching now would embed the runner inside it.
            Vector3 blockerPosition = runner.transform.position + Vector3.up * 1f;
            DimensionObject echoBlocker = _h.CreateDimensionObject("[EchoCrate]", blockerPosition, new Vector3(1.8f, 2.4f, 1.4f), DimensionMask.Echo);

            Assert.AreEqual(ShiftOutcome.RejectedUnsafe, dimensions.TryShift(), "Unsafe SHIFT must be rejected.");
            Assert.AreEqual(DimensionId.Reality, dimensions.CurrentDimension, "Dimension must not change on a rejected SHIFT.");
            Assert.IsFalse(echoBlocker.CurrentlyActive, "Unsafe target object must stay inactive.");
            Assert.IsFalse(echoBlocker.GetComponent<Collider>().enabled, "Unsafe target collider must stay disabled.");
            Assert.IsTrue(realityObj.GetComponent<Collider>().enabled);
            Assert.AreEqual(0f, dimensions.CooldownRemaining, 0.0001f, "Rejected SHIFT must not start a cooldown.");
            Assert.IsTrue(runner.IsAlive);

            // Once the runner has moved past the crate the same SHIFT becomes safe.
            yield return PlayModeHarness.WaitScaled(0.4f);
            Assert.AreEqual(ShiftOutcome.Success, dimensions.TryShift(), "SHIFT should succeed once the blocker no longer overlaps the runner.");
            Assert.AreEqual(DimensionId.Echo, dimensions.CurrentDimension);
            Assert.IsTrue(echoBlocker.GetComponent<Collider>().enabled);
            Assert.IsTrue(runner.IsAlive);
        }

        [UnityTest]
        public IEnumerator Shift_RespectsSegmentAllowShiftAndAllowedDimensions()
        {
            RunnerConfig runnerConfig = _h.Config<RunnerConfig>();
            DimensionConfig dimensionConfig = _h.Config<DimensionConfig>();
            GameFlow flow = _h.CreateFlow();
            _h.CreateFloor();
            RunnerController runner = _h.CreateRunner(Vector3.zero, runnerConfig);

            SegmentDefinition locked = _h.CreateSegmentDefinition("locked", 60f, allowShift: false, allowed: DimensionMask.Both);
            SegmentDefinition realityOnly = _h.CreateSegmentDefinition("reality_only", 60f, allowShift: true, allowed: DimensionMask.Reality);
            SegmentDefinition open = _h.CreateSegmentDefinition("open", 60f, allowShift: true, allowed: DimensionMask.Both);
            TrackSequence sequence = _h.CreateSequence(
                _h.CreateSegmentTemplate("Seg_Locked", locked),
                _h.CreateSegmentTemplate("Seg_RealityOnly", realityOnly),
                _h.CreateSegmentTemplate("Seg_Open", open));
            TrackDirector track = _h.CreateTrackDirector(sequence, runner);
            DimensionController dimensions = _h.CreateDimensionController(dimensionConfig, runner, track);
            yield return _h.StartRunning(flow);
            yield return null;

            Assert.AreEqual(0, track.CurrentSegmentIndex);
            Assert.AreEqual(ShiftOutcome.RejectedSegment, dimensions.TryShift(), "Segments with allowShift=false must reject SHIFT.");
            Assert.AreEqual(DimensionId.Reality, dimensions.CurrentDimension);
            Assert.AreEqual(0f, dimensions.CooldownRemaining, 0.0001f);

            Teleport(runner, new Vector3(runner.transform.position.x, 0f, 65f));
            yield return null;
            yield return null;
            Assert.AreEqual(1, track.CurrentSegmentIndex, "TrackDirector should track the runner's current segment.");
            Assert.AreEqual(ShiftOutcome.RejectedUnsafe, dimensions.TryShift(), "Target dimension outside allowedDimensions must be rejected.");
            Assert.AreEqual(DimensionId.Reality, dimensions.CurrentDimension);

            Teleport(runner, new Vector3(runner.transform.position.x, 0f, 125f));
            yield return null;
            yield return null;
            Assert.AreEqual(2, track.CurrentSegmentIndex);
            Assert.AreEqual(ShiftOutcome.Success, dimensions.TryShift(), "Open segment should allow SHIFT.");
            Assert.AreEqual(DimensionId.Echo, dimensions.CurrentDimension);
        }

        [UnityTest]
        public IEnumerator PerfectShiftGate_GrantsPerfectOutcomeShorterCooldownAndBonusEvent()
        {
            RunnerConfig runnerConfig = _h.Config<RunnerConfig>();
            DimensionConfig dimensionConfig = _h.Config<DimensionConfig>();
            GameFlow flow = _h.CreateFlow();
            _h.CreateFloor();
            RunnerController runner = _h.CreateRunner(Vector3.zero, runnerConfig);
            DimensionController dimensions = _h.CreateDimensionController(dimensionConfig, runner);

            int perfectEvents = 0;
            System.Action<Vector3> onPerfect = _ => perfectEvents++;
            GameEvents.PerfectShift += onPerfect;
            try
            {
                yield return _h.StartRunning(flow);

                PerfectShiftGate gate = null;
                GameObject gateGo = _h.CreateTriggerModule(
                    "[PerfectShiftGate]",
                    runner.transform.position + new Vector3(0f, 1f, 0.9f),
                    new Vector3(4f, 3f, 1.6f),
                    go => gate = go.AddComponent<PerfectShiftGate>());

                yield return PlayModeHarness.WaitUntil(
                    () => gate.IsPlayerInside,
                    2f,
                    "Runner never entered the Perfect Shift gate.");
                yield return null;

                bool registered = false;
                for (int i = 0; i < dimensions.Gates.Count; i++)
                {
                    if (dimensions.Gates[i] == gate)
                    {
                        registered = true;
                    }
                }

                Assert.IsTrue(registered, "Gate should register itself with DimensionController.");
                Assert.AreEqual(ShiftOutcome.Perfect, dimensions.TryShift());
                Assert.AreEqual(DimensionId.Echo, dimensions.CurrentDimension);
                Assert.IsTrue(gate.Consumed, "Perfect gate should be consumed by the SHIFT.");
                Assert.IsTrue(dimensions.LastShiftWasPerfect);
                Assert.AreEqual(1, perfectEvents, "Perfect Shift bonus event must fire once.");
                Assert.AreEqual(
                    dimensions.CooldownDuration * dimensions.Config.PerfectShiftCooldownFactor,
                    dimensions.CooldownRemaining,
                    0.01f,
                    "Perfect Shift should shorten the cooldown.");
            }
            finally
            {
                GameEvents.PerfectShift -= onPerfect;
            }
        }

        private static void Teleport(RunnerController runner, Vector3 position)
        {
            var controller = runner.GetComponent<CharacterController>();
            bool wasEnabled = controller.enabled;
            controller.enabled = false;
            runner.transform.position = position;
            controller.enabled = wasEnabled;
            Physics.SyncTransforms();
        }
    }
}
