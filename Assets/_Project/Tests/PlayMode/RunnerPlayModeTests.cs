using System;
using System.Collections;
using NUnit.Framework;
using ShiftRun.Core;
using ShiftRun.Input;
using ShiftRun.Obstacles;
using ShiftRun.Player;
using UnityEngine;
using UnityEngine.TestTools;

namespace ShiftRun.Tests.PlayMode
{
    /// <summary>TEST_PLAN.md §3.1–3.7: runner movement, pause, lanes, jump, slide, death and collision.</summary>
    public sealed class RunnerPlayModeTests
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
        public IEnumerator Running_MovesRunnerForwardAutomatically()
        {
            RunnerConfig config = _h.Config<RunnerConfig>();
            GameFlow flow = _h.CreateFlow();
            _h.CreateFloor();
            RunnerController runner = _h.CreateRunner(Vector3.zero, config);
            yield return _h.StartRunning(flow);

            float startZ = runner.transform.position.z;
            yield return PlayModeHarness.WaitScaled(0.4f);

            Assert.AreEqual(RunnerController.RunnerState.Running, runner.State, "Runner should enter Running automatically.");
            Assert.Greater(runner.transform.position.z - startZ, 2f, "Runner should cover forward distance during Running.");
            Assert.Greater(runner.Distance, 2f);
            Assert.AreEqual(config.StartingLane, runner.CurrentLane);
            Assert.AreEqual(config.GetLaneX(config.StartingLane), runner.transform.position.x, 0.05f);
            Assert.Less(Mathf.Abs(runner.transform.position.y), 0.25f, "Runner should stay on the floor while running.");
            Assert.IsTrue(runner.IsAlive);
        }

        [UnityTest]
        public IEnumerator Paused_StopsRunnerAndResumeContinues()
        {
            RunnerConfig config = _h.Config<RunnerConfig>();
            GameFlow flow = _h.CreateFlow();
            _h.CreateFloor();
            RunnerController runner = _h.CreateRunner(Vector3.zero, config);
            yield return _h.StartRunning(flow);
            yield return PlayModeHarness.WaitScaled(0.15f);
            Assert.Greater(runner.transform.position.z, 0.5f);

            flow.PauseRun();
            Assert.AreEqual(GameState.Paused, flow.State);
            Assert.AreEqual(0f, Time.timeScale, 0.0001f);

            Vector3 pausedPosition = runner.transform.position;
            float pausedDistance = runner.Distance;
            for (int i = 0; i < 6; i++)
            {
                yield return null;
            }

            Assert.AreEqual(pausedPosition.z, runner.transform.position.z, 0.0001f, "Runner must not move while Paused.");
            Assert.AreEqual(pausedDistance, runner.Distance, 0.0001f);

            flow.ResumeRun();
            Assert.AreEqual(GameState.Running, flow.State);
            Assert.AreEqual(1f, Time.timeScale, 0.0001f);
            yield return PlayModeHarness.WaitScaled(0.2f);
            Assert.Greater(runner.transform.position.z, pausedPosition.z + 0.5f, "Runner should keep moving after Resume.");
        }

        [UnityTest]
        public IEnumerator LaneChange_ReachesTargetLaneAndClampsAtTrackEdges()
        {
            RunnerConfig config = _h.Config<RunnerConfig>();
            GameFlow flow = _h.CreateFlow();
            _h.CreateFloor();
            RunnerController runner = _h.CreateRunner(Vector3.zero, config);
            yield return _h.StartRunning(flow);
            yield return null;

            int leftEdge = 0;
            int rightEdge = config.LaneCount - 1;
            float leftX = config.GetLaneX(leftEdge);
            float rightX = config.GetLaneX(rightEdge);
            float minX = runner.transform.position.x;
            float maxX = runner.transform.position.x;

            runner.ApplyCommand(RunnerCommand.MoveLaneLeft);
            Assert.AreEqual(leftEdge, runner.TargetLane, "One command should move exactly one lane.");
            yield return PlayModeHarness.WaitScaled(0.35f);
            minX = Mathf.Min(minX, runner.transform.position.x);
            Assert.AreEqual(leftX, runner.transform.position.x, 0.05f, "Runner should settle in the left lane.");
            Assert.AreEqual(leftEdge, runner.CurrentLane);

            runner.ApplyCommand(RunnerCommand.MoveLaneLeft);
            Assert.AreEqual(leftEdge, runner.TargetLane, "Lane change beyond the left edge must be ignored.");
            yield return PlayModeHarness.WaitScaled(0.1f);

            runner.ApplyCommand(RunnerCommand.MoveLaneRight);
            runner.ApplyCommand(RunnerCommand.MoveLaneRight);
            Assert.AreEqual(rightEdge, runner.TargetLane, "Rapid inputs should chain lanes up to the right edge.");
            yield return PlayModeHarness.WaitScaled(0.45f);
            maxX = Mathf.Max(maxX, runner.transform.position.x);
            Assert.AreEqual(rightX, runner.transform.position.x, 0.05f, "Runner should settle in the right lane.");

            runner.ApplyCommand(RunnerCommand.MoveLaneRight);
            Assert.AreEqual(rightEdge, runner.TargetLane, "Lane change beyond the right edge must be ignored.");
            yield return PlayModeHarness.WaitScaled(0.1f);
            maxX = Mathf.Max(maxX, runner.transform.position.x);

            Assert.GreaterOrEqual(minX, leftX - 0.05f, "Runner left the track on the left.");
            Assert.LessOrEqual(maxX, rightX + 0.05f, "Runner left the track on the right.");
            Assert.GreaterOrEqual(runner.transform.position.x, leftX - 0.001f);
            Assert.LessOrEqual(runner.transform.position.x, rightX + 0.001f);
        }

        [UnityTest]
        public IEnumerator Jump_ReturnsToRunningAfterLanding()
        {
            RunnerConfig config = _h.Config<RunnerConfig>();
            GameFlow flow = _h.CreateFlow();
            _h.CreateFloor();
            RunnerController runner = _h.CreateRunner(Vector3.zero, config);
            yield return _h.StartRunning(flow);
            yield return PlayModeHarness.WaitScaled(0.1f);

            runner.ApplyCommand(RunnerCommand.Jump);
            Assert.AreEqual(RunnerController.RunnerState.Jumping, runner.State);

            float maxY = 0f;
            float deadline = Time.realtimeSinceStartup + 3f;
            while (runner.State == RunnerController.RunnerState.Jumping && Time.realtimeSinceStartup < deadline)
            {
                maxY = Mathf.Max(maxY, runner.transform.position.y);
                yield return null;
            }

            Assert.AreEqual(RunnerController.RunnerState.Running, runner.State, "Jump should end back in Running.");
            Assert.Greater(maxY, 0.8f, "Jump should visibly lift the runner from the floor.");
            Assert.Less(Mathf.Abs(runner.transform.position.y), 0.25f, "Landing should return the runner to floor level.");
            Assert.IsTrue(runner.IsAlive);
        }

        [UnityTest]
        public IEnumerator Slide_ShrinksCapsuleAndRestoresAfterDuration()
        {
            RunnerConfig config = _h.Config<RunnerConfig>();
            GameFlow flow = _h.CreateFlow();
            _h.CreateFloor();
            RunnerController runner = _h.CreateRunner(Vector3.zero, config);
            var controller = runner.GetComponent<CharacterController>();
            yield return _h.StartRunning(flow);
            yield return PlayModeHarness.WaitScaled(0.1f);

            runner.ApplyCommand(RunnerCommand.Slide);
            Assert.AreEqual(RunnerController.RunnerState.Sliding, runner.State);
            Assert.AreEqual(config.SlideHeight, controller.height, 0.001f, "Slide should lower the capsule.");
            Assert.AreEqual(config.SlideHeight * 0.5f, controller.center.y, 0.001f);

            yield return PlayModeHarness.WaitUntil(
                () => runner.State == RunnerController.RunnerState.Running,
                2.5f,
                "Slide did not finish in time.");

            Assert.AreEqual(config.StandingHeight, controller.height, 0.001f, "Slide must restore standing height.");
            Assert.AreEqual(config.StandingHeight * 0.5f, controller.center.y, 0.001f, "Slide must restore capsule centre.");
            Assert.Greater(runner.transform.position.y, -0.5f, "Runner should not fall through the floor after sliding.");
            Assert.IsTrue(runner.IsAlive);
        }

        [UnityTest]
        public IEnumerator Collision_WithLethalObstacle_EndsRunExactlyOnce()
        {
            RunnerConfig config = _h.Config<RunnerConfig>();
            GameFlow flow = _h.CreateFlow();
            _h.CreateFloor();
            RunnerController runner = _h.CreateRunner(Vector3.zero, config);
            CreateObstacle(new Vector3(0f, 1f, 6f), new Vector3(2.4f, 2f, 1f), lethal: true);

            int killEvents = 0;
            Action<DeathCause> onKilled = _ => killEvents++;
            GameEvents.RunnerKilled += onKilled;
            try
            {
                yield return _h.StartRunning(flow);
                yield return PlayModeHarness.WaitUntil(
                    () => runner.State == RunnerController.RunnerState.Dead,
                    4f,
                    "Runner never collided with the lethal obstacle.");

                Assert.AreEqual(GameState.GameOver, flow.State);
                Assert.AreEqual(RunEndReason.Collision, flow.EndReason);
                Assert.AreEqual(1, killEvents);

                float deathZ = runner.transform.position.z;
                runner.Kill(DeathCause.Collision);
                for (int i = 0; i < 4; i++)
                {
                    yield return null;
                }

                Assert.AreEqual(1, killEvents, "Kill and GameOver must only fire once.");
                Assert.AreEqual(deathZ, runner.transform.position.z, 0.0001f, "Dead runner must not keep moving.");
                Assert.AreEqual(GameState.GameOver, flow.State);
                Assert.AreEqual(RunEndReason.Collision, flow.EndReason);
            }
            finally
            {
                GameEvents.RunnerKilled -= onKilled;
            }
        }

        [UnityTest]
        public IEnumerator Collision_WithNonLethalObstacle_DoesNotEndRun()
        {
            RunnerConfig config = _h.Config<RunnerConfig>();
            GameFlow flow = _h.CreateFlow();
            _h.CreateFloor();
            RunnerController runner = _h.CreateRunner(Vector3.zero, config);
            CreateObstacle(new Vector3(0f, 1f, 4f), new Vector3(2.4f, 2f, 1f), lethal: false);
            yield return _h.StartRunning(flow);

            yield return PlayModeHarness.WaitScaled(0.8f);

            Assert.Greater(runner.transform.position.z, 6f, "Runner should pass through a non-lethal obstacle.");
            Assert.IsTrue(runner.IsAlive);
            Assert.AreEqual(GameState.Running, flow.State);
        }

        [UnityTest]
        public IEnumerator FallBelowDeathHeight_EndsRunAsFell()
        {
            RunnerConfig config = _h.Config<RunnerConfig>();
            GameFlow flow = _h.CreateFlow();
            RunnerController runner = _h.CreateRunner(Vector3.zero, config);
            yield return _h.StartRunning(flow);

            yield return PlayModeHarness.WaitUntil(
                () => runner.State == RunnerController.RunnerState.Dead,
                4f,
                "Runner never fell below FallDeathY.");

            Assert.AreEqual(GameState.GameOver, flow.State);
            Assert.AreEqual(RunEndReason.Fell, flow.EndReason);
            Assert.Less(runner.transform.position.y, config.FallDeathY + 1f);
        }

        private GameObject CreateObstacle(Vector3 position, Vector3 size, bool lethal)
        {
            GameObject go = _h.Root("[Obstacle]");
            go.transform.position = position;
            var box = go.AddComponent<BoxCollider>();
            box.size = size;
            box.isTrigger = true;
            var obstacle = go.AddComponent<Obstacle>();
            PlayModeHarness.SetField(obstacle, "lethal", lethal);
            Physics.SyncTransforms();
            return go;
        }
    }
}
