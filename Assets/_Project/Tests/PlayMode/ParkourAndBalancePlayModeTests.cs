using System.Collections;
using NUnit.Framework;
using ShiftRun.Core;
using ShiftRun.Input;
using ShiftRun.Player;
using ShiftRun.Track;
using UnityEngine;
using UnityEngine.TestTools;

namespace ShiftRun.Tests.PlayMode
{
    /// <summary>TEST_PLAN.md §4.4–4.5 automation: rail-grind parkour module and balance beam with gyro/touch fallback.</summary>
    public sealed class ParkourAndBalancePlayModeTests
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
        public IEnumerator ParkourRail_AttachesRunnerAndReleasesAtRailEnd()
        {
            RunnerConfig runnerConfig = _h.Config<RunnerConfig>();
            GameFlow flow = _h.CreateFlow();
            _h.CreateFloor();
            RunnerController runner = _h.CreateRunner(Vector3.zero, runnerConfig);
            yield return _h.StartRunning(flow);
            yield return PlayModeHarness.WaitScaled(0.1f);

            const float railX = 1.0f;
            const float railHeight = 1.1f;
            float railStartZ = runner.transform.position.z + 1.2f;
            float railEndZ = railStartZ + 5f;

            Transform railStart = _h.Root("[RailStart]").transform;
            railStart.position = new Vector3(railX, 0f, railStartZ);
            Transform railEnd = _h.Root("[RailEnd]").transform;
            railEnd.position = new Vector3(railX, 0f, railEndZ);

            ParkourRailModule module = null;
            _h.CreateTriggerModule(
                "[ParkourRailModule]",
                new Vector3(0f, 1f, railStartZ),
                new Vector3(4f, 3f, 0.4f),
                go =>
                {
                    module = go.AddComponent<ParkourRailModule>();
                    PlayModeHarness.SetField(module, "railStart", railStart);
                    PlayModeHarness.SetField(module, "railEnd", railEnd);
                    PlayModeHarness.SetField(module, "railHeight", railHeight);
                });

            yield return PlayModeHarness.WaitUntil(
                () => runner.State == RunnerController.RunnerState.Grinding,
                2f,
                "Runner never attached to the parkour rail.");
            Assert.IsTrue(module.HasBeenUsed);

            yield return PlayModeHarness.WaitUntil(
                () => runner.State == RunnerController.RunnerState.Running,
                3f,
                "Runner never released at the rail end.");

            Assert.GreaterOrEqual(runner.transform.position.z, railEndZ - 0.05f, "Grind should carry the runner to the rail end.");
            Assert.AreEqual(railX, runner.transform.position.x, 0.08f, "Grind should snap the runner onto the rail line.");
            Assert.AreEqual(railHeight, runner.transform.position.y, 0.1f, "Grind should hold the runner at rail height.");
            Assert.IsTrue(runner.IsAlive);
        }

        [UnityTest]
        public IEnumerator BalanceBeam_RequestsGyro_AcceptTouchFallback_AndCompletes()
        {
            RunnerConfig runnerConfig = _h.Config<RunnerConfig>();
            InputConfig inputConfig = _h.Config<InputConfig>();
            GameFlow flow = _h.CreateFlow();
            _h.CreateFloor();
            InputManager input = _h.CreateInputManager(inputConfig);
            RunnerController runner = _h.CreateRunner(Vector3.zero, runnerConfig);
            yield return _h.StartRunning(flow);
            yield return PlayModeHarness.WaitScaled(0.1f);

            float beamStartZ = runner.transform.position.z + 1.0f;
            float beamEndZ = beamStartZ + 6f;
            Transform beamEnd = _h.Root("[BeamEnd]").transform;
            beamEnd.position = new Vector3(0f, 0f, beamEndZ);

            BalanceBeamModule beam = null;
            _h.CreateTriggerModule(
                "[BalanceBeamModule]",
                new Vector3(0f, 1f, beamStartZ),
                new Vector3(6f, 3f, 0.5f),
                go =>
                {
                    beam = go.AddComponent<BalanceBeamModule>();
                    PlayModeHarness.SetField(beam, "beamEnd", beamEnd);
                    PlayModeHarness.SetField(beam, "centerX", 0f);
                    PlayModeHarness.SetField(beam, "maxOffset", 1.3f);
                    PlayModeHarness.SetField(beam, "driftSpeed", 0.4f);
                    PlayModeHarness.SetField(beam, "driftFrequency", 1f);
                    PlayModeHarness.SetField(beam, "driftPhase", 0f);
                    PlayModeHarness.SetField(beam, "correctionSpeed", 1.8f);
                });

            yield return PlayModeHarness.WaitUntil(
                () => runner.State == RunnerController.RunnerState.Balancing,
                2f,
                "Runner never started balancing.");
            Assert.IsTrue(beam.HasBeenUsed);
            Assert.IsTrue(input.GyroRequested, "Balance section must request the gyroscope only while balancing.");
            Assert.AreEqual(0f, runner.transform.position.x, 0.05f, "Runner should snap to the beam centre.");
            Assert.AreEqual(0f, runner.BalanceOffsetNormalized, 0.05f);

            // Gyro hardware is absent in the test environment: touch fallback must still steer the runner.
            input.SetTouchBalance(1f);
            yield return PlayModeHarness.WaitScaled(0.25f);
            Assert.AreEqual(1f, runner.BalanceInputApplied, 0.01f, "Touch fallback value must reach the runner.");
            Assert.Greater(runner.transform.position.x, 0.1f, "Touch fallback should move the runner to the right on the beam.");
            Assert.Greater(runner.BalanceOffsetNormalized, 0f);
            input.ClearTouchBalance();

            yield return PlayModeHarness.WaitUntil(
                () => runner.State == RunnerController.RunnerState.Running,
                3f,
                "Runner never completed the balance beam.");
            Assert.IsTrue(runner.IsAlive);
            Assert.AreEqual(GameState.Running, flow.State);
            Assert.IsFalse(input.GyroRequested, "Gyroscope must be released after the balance section ends.");
        }

        [UnityTest]
        public IEnumerator BalanceBeam_DriftingOffBeam_KillsRunnerAsFellAndReleasesGyro()
        {
            RunnerConfig runnerConfig = _h.Config<RunnerConfig>();
            InputConfig inputConfig = _h.Config<InputConfig>();
            GameFlow flow = _h.CreateFlow();
            _h.CreateFloor();
            InputManager input = _h.CreateInputManager(inputConfig);
            RunnerController runner = _h.CreateRunner(Vector3.zero, runnerConfig);
            yield return _h.StartRunning(flow);
            yield return PlayModeHarness.WaitScaled(0.1f);

            float beamStartZ = runner.transform.position.z + 1.0f;
            Transform beamEnd = _h.Root("[BeamEnd]").transform;
            beamEnd.position = new Vector3(0f, 0f, beamStartZ + 20f);

            _h.CreateTriggerModule(
                "[BalanceBeamModule]",
                new Vector3(0f, 1f, beamStartZ),
                new Vector3(6f, 3f, 0.5f),
                go =>
                {
                    var beam = go.AddComponent<BalanceBeamModule>();
                    PlayModeHarness.SetField(beam, "beamEnd", beamEnd);
                    PlayModeHarness.SetField(beam, "centerX", 0f);
                    PlayModeHarness.SetField(beam, "maxOffset", 0.4f);
                    PlayModeHarness.SetField(beam, "driftSpeed", 2.5f);
                    PlayModeHarness.SetField(beam, "driftFrequency", 1f);
                    PlayModeHarness.SetField(beam, "driftPhase", 0f);
                    PlayModeHarness.SetField(beam, "correctionSpeed", 1.8f);
                });

            yield return PlayModeHarness.WaitUntil(
                () => runner.State == RunnerController.RunnerState.Balancing,
                2f,
                "Runner never started balancing.");
            Assert.IsTrue(input.GyroRequested);

            yield return PlayModeHarness.WaitUntil(
                () => runner.State == RunnerController.RunnerState.Dead,
                4f,
                "Runner never fell off the balance beam.");

            Assert.AreEqual(GameState.GameOver, flow.State);
            Assert.AreEqual(RunEndReason.Fell, flow.EndReason, "Falling off the beam must count as a fall.");
            Assert.IsFalse(input.GyroRequested, "Killing the runner while balancing must release the gyroscope.");
        }
    }
}
