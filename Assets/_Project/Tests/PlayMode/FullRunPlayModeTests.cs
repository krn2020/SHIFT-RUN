using System.Collections;
using System.Collections.Generic;
using NUnit.Framework;
using ShiftRun.Core;
using ShiftRun.Dimensions;
using ShiftRun.Obstacles;
using ShiftRun.Player;
using ShiftRun.Save;
using ShiftRun.Scoring;
using ShiftRun.Track;
using ShiftRun.UI;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UI;

namespace ShiftRun.Tests.PlayMode
{
    /// <summary>
    /// Full-route audit on the authored NeonDistrict_Prototype scene: S01–S07 sequence and geometry,
    /// dimension barriers/gates from S02 through S07, completion at The Breach finish line and Retry.
    /// </summary>
    public sealed class FullRunPlayModeTests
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
            yield return PlayModeHarness.ResetToEmptyScene();
        }

        [UnityTest]
        public IEnumerator PrototypeRun_SevenSegments_AreOrderedWithAuthoredRouteGeometry()
        {
            yield return PlayModeHarness.LoadScene("NeonDistrict_Prototype");
            TrackDirector track = TrackDirector.Instance;
            Assert.IsNotNull(track, "Gameplay scene must spawn TrackDirector.");
            Assert.AreEqual(7, track.Segments.Count, "Prototype Run must load all seven segments.");
            Assert.AreEqual(1000f, track.TotalLength, 0.01f, "Prototype Run must total 1000 m.");

            string[] ids = { "S01_Rooftop", "S02_FirstShift", "S03_ParkourRail", "S04_BalanceBeam", "S05_EchoBridge", "S06_Hunter", "S07_TheBreach" };
            float[] lengths = { 150f, 160f, 140f, 90f, 150f, 140f, 170f };
            bool[] allowShift = { false, true, false, false, true, false, true };
            SegmentTag[] tags =
            {
                SegmentTag.Intro,
                SegmentTag.ShiftTutorial,
                SegmentTag.Parkour,
                SegmentTag.Balance,
                SegmentTag.EchoTrail,
                SegmentTag.Pursuer,
                SegmentTag.Final | SegmentTag.EchoTrail
            };

            float cursor = 0f;
            for (int i = 0; i < track.Segments.Count; i++)
            {
                TrackSegment segment = track.Segments[i];
                Assert.IsNotNull(segment, $"Segment slot {i} is empty.");
                Assert.IsNotNull(segment.Definition, $"Segment {i} has no definition.");
                Assert.AreEqual(ids[i], segment.Definition.SegmentId, $"Unexpected segment order at slot {i}.");
                Assert.AreEqual(lengths[i], segment.Definition.Length, 0.01f, $"Unexpected length for {ids[i]}.");
                Assert.AreEqual(cursor, segment.transform.position.z, 0.01f, $"{ids[i]} must start at cumulative route z={cursor}.");
                Assert.AreEqual(allowShift[i], segment.Definition.AllowShift, $"Unexpected SHIFT rule for {ids[i]}.");
                Assert.AreEqual(tags[i], segment.Definition.Tags, $"Unexpected tags for {ids[i]}.");
                Assert.AreEqual(TrackConnectionType.Straight, segment.Definition.EntryType);
                Assert.AreEqual(TrackConnectionType.Straight, segment.Definition.ExitType);
                cursor += lengths[i];
            }

            TrackSegment s01 = track.Segments[0];
            Assert.AreEqual(false, s01.Definition.HasParkourModule);
            AssertPlacements(s01, "LowHurdle", new Vector2(0f, 28f), new Vector2(0f, 44f), new Vector2(0f, 88f), new Vector2(0f, 126f));
            AssertPlacements(s01, "OverheadBeam", new Vector2(0f, 58f), new Vector2(0f, 100f), new Vector2(0f, 136f));
            AssertPlacements(s01, "FullBlocker", new Vector2(-2f, 70f), new Vector2(2f, 112f));

            TrackSegment s02 = track.Segments[1];
            AssertPlacements(s02, "LowHurdle", new Vector2(0f, 18f), new Vector2(0f, 86f), new Vector2(0f, 148f));
            AssertPlacements(s02, "OverheadBeam", new Vector2(0f, 28f), new Vector2(0f, 98f));
            AssertPlacements(s02, "FullBlocker", new Vector2(-2f, 38f));
            AssertPlacements(s02, "PerfectShiftGate", new Vector2(0f, 48f), new Vector2(0f, 118f));
            AssertGateLength(s02, 48f, 6f);
            AssertGateLength(s02, 118f, 6f);
            AssertBarrier(s02, "RealityBarrier", 66f, DimensionId.Reality);
            AssertBarrier(s02, "EchoBarrier", 136f, DimensionId.Echo);

            TrackSegment s03 = track.Segments[2];
            Assert.IsTrue(s03.Definition.HasParkourModule, "S03 must declare its parkour rail module.");
            AssertPlacements(s03, "LowHurdle", new Vector2(0f, 18f), new Vector2(-2f, 60f), new Vector2(2f, 76f), new Vector2(0f, 110f));
            AssertPlacements(s03, "OverheadBeam", new Vector2(2f, 52f), new Vector2(-2f, 84f), new Vector2(0f, 122f));
            AssertPlacements(s03, "FullBlocker", new Vector2(-2f, 44f), new Vector2(2f, 68f), new Vector2(-2f, 92f), new Vector2(2f, 132f));
            AssertPlacements(s03, "ParkourRailModule", new Vector2(0f, 34f));
            AssertPlacements(s03, "RailStart", new Vector2(0f, 34f));
            AssertPlacements(s03, "RailEnd", new Vector2(0f, 98f));
            ParkourRailModule rail = s03.GetComponentInChildren<ParkourRailModule>(true);
            Assert.IsNotNull(rail);
            Assert.AreEqual(1.1f, PlayModeHarness.GetField<float>(rail, "railHeight"), 0.001f);

            TrackSegment s04 = track.Segments[3];
            AssertPlacements(s04, "BalanceBeamModule", new Vector2(0f, 15.5f));
            AssertPlacements(s04, "BeamEnd", new Vector2(0f, 72f));
            AssertPlacements(s04, "KillZone", new Vector2(0f, 46f));
            AssertPlacements(s04, "BalanceBeam", new Vector2(0f, 46f));
            BalanceBeamModule beam = s04.GetComponentInChildren<BalanceBeamModule>(true);
            Assert.IsNotNull(beam);
            Assert.AreEqual(0f, PlayModeHarness.GetField<float>(beam, "centerX"), 0.001f);
            Assert.AreEqual(1.3f, PlayModeHarness.GetField<float>(beam, "maxOffset"), 0.001f);

            TrackSegment s05 = track.Segments[4];
            Assert.IsTrue(s05.Definition.HasEchoTrail, "S05 must declare its Echo Trail anchor.");
            AssertPlacements(s05, "LowHurdle", new Vector2(0f, 12f), new Vector2(0f, 74f), new Vector2(0f, 112f));
            AssertPlacements(s05, "OverheadBeam", new Vector2(0f, 20f), new Vector2(0f, 86f), new Vector2(0f, 124f));
            AssertPlacements(s05, "FullBlocker", new Vector2(-2f, 98f), new Vector2(2f, 98f), new Vector2(2f, 134f));
            AssertPlacements(s05, "EchoTrailAnchor", new Vector2(0f, 24f));
            AssertPlacements(s05, "PerfectShiftGate", new Vector2(0f, 28f));
            AssertGateLength(s05, 28f, 4f);
            AssertPlacements(s05, "KillZone", new Vector2(0f, 54f));
            AssertAnchorOffsets(s05, 16f, 44f);

            TrackSegment s06 = track.Segments[5];
            Assert.AreEqual(1, s06.GetComponentsInChildren<PursuerDrone>(true).Length, "S06 must contain the pursuer drone.");
            AssertPlacements(s06, "LowHurdle", new Vector2(0f, 12f), new Vector2(-2f, 44f), new Vector2(-2f, 60f), new Vector2(0f, 84f), new Vector2(0f, 108f), new Vector2(0f, 132f));
            AssertPlacements(s06, "OverheadBeam", new Vector2(0f, 28f), new Vector2(2f, 44f), new Vector2(0f, 68f), new Vector2(0f, 92f), new Vector2(0f, 124f));
            AssertPlacements(s06, "FullBlocker", new Vector2(-2f, 20f), new Vector2(2f, 36f), new Vector2(0f, 60f), new Vector2(-2f, 76f), new Vector2(2f, 76f), new Vector2(2f, 116f));
            AssertPlacements(s06, "OscillatingBarrier", new Vector2(0f, 52f), new Vector2(0f, 100f));

            TrackSegment s07 = track.Segments[6];
            Assert.IsTrue(s07.Definition.HasEchoTrail, "S07 must declare its Echo Trail anchor.");
            AssertPlacements(s07, "LowHurdle", new Vector2(0f, 10f), new Vector2(0f, 48f), new Vector2(0f, 112f), new Vector2(0f, 144f));
            AssertPlacements(s07, "OverheadBeam", new Vector2(0f, 18f), new Vector2(0f, 70f), new Vector2(0f, 128f), new Vector2(0f, 154f));
            AssertPlacements(s07, "FullBlocker", new Vector2(-2f, 26f), new Vector2(2f, 26f), new Vector2(-2f, 120f), new Vector2(2f, 136f));
            AssertPlacements(s07, "PerfectShiftGate", new Vector2(0f, 28f), new Vector2(0f, 54f), new Vector2(0f, 78f));
            AssertGateLength(s07, 28f, 4f);
            AssertGateLength(s07, 54f, 4f);
            AssertGateLength(s07, 78f, 4f);
            AssertBarrier(s07, "RealityBarrier", 38f, DimensionId.Reality);
            AssertBarrier(s07, "EchoBarrier", 64f, DimensionId.Echo);
            AssertPlacements(s07, "EchoTrailAnchor", new Vector2(0f, 74f));
            AssertAnchorOffsets(s07, 12f, 34f);
            AssertPlacements(s07, "KillZone", new Vector2(0f, 96f));
            AssertPlacements(s07, "FinishLine", new Vector2(0f, 163f));

            FinishLine finish = s07.GetComponentInChildren<FinishLine>(true);
            Assert.IsNotNull(finish);
            Assert.IsNotNull(finish.GetComponent<Collider>(), "Finish line must expose a trigger collider.");
            Assert.IsTrue(finish.GetComponent<Collider>().isTrigger, "Finish line collider must be a trigger.");
            Assert.Less(finish.transform.position.z - s07.transform.position.z, s07.Length, "Finish line must sit before the route end.");
            foreach (Obstacle obstacle in s07.GetComponentsInChildren<Obstacle>(true))
            {
                Assert.Less(obstacle.transform.position.z, finish.transform.position.z, $"Obstacle '{obstacle.name}' lies beyond the finish line.");
            }
        }

        [UnityTest]
        public IEnumerator PrototypeRun_ShiftGatesDriveDimensions_AcrossS02AndTheBreach()
        {
            yield return PlayModeHarness.LoadScene("NeonDistrict_Prototype");
            GameFlow flow = GameFlow.Instance;
            RunnerController runner = RunnerController.Instance;
            TrackDirector track = TrackDirector.Instance;
            DimensionController dimensions = DimensionController.Instance;
            Assert.IsNotNull(flow);
            Assert.IsNotNull(runner);
            Assert.IsNotNull(track);
            Assert.IsNotNull(dimensions);

            yield return PlayModeHarness.WaitUntil(() => flow.State == GameState.Running, 5f, "Gameplay never reached Running.");
            Assert.AreEqual(DimensionId.Reality, dimensions.CurrentDimension);

            // S02: first gate switches Reality -> Echo, passing the Reality-only barrier.
            PerfectShiftGate gate198 = FindGateAt(198f);
            yield return EnterGate(runner, gate198, 198f);
            Assert.AreEqual(1, track.CurrentSegmentIndex, "Runner should be tracked in S02.");
            Assert.AreEqual(ShiftOutcome.Perfect, dimensions.TryShift(), "SHIFT inside the S02 gate should be perfect.");
            Assert.AreEqual(DimensionId.Echo, dimensions.CurrentDimension);
            DimensionObject barrier216 = FindBarrierAt(216f);
            Assert.IsFalse(barrier216.CurrentlyActive, "Reality barrier must vanish in Echo.");
            Assert.IsFalse(barrier216.GetComponent<Collider>().enabled);

            yield return PlayModeHarness.WaitUntil(() => dimensions.CooldownRemaining <= 0f, 3f, "SHIFT cooldown never expired.");
            // S02: second gate switches Echo -> Reality, passing the Echo-only barrier.
            PerfectShiftGate gate268 = FindGateAt(268f);
            yield return EnterGate(runner, gate268, 268f);
            Assert.AreEqual(1, track.CurrentSegmentIndex);
            Assert.AreEqual(ShiftOutcome.Perfect, dimensions.TryShift());
            Assert.AreEqual(DimensionId.Reality, dimensions.CurrentDimension);
            DimensionObject barrier286 = FindBarrierAt(286f);
            Assert.IsFalse(barrier286.CurrentlyActive, "Echo barrier must vanish in Reality.");

            yield return PlayModeHarness.WaitUntil(() => dimensions.CooldownRemaining <= 0f, 3f, "SHIFT cooldown never expired.");
            // S07: first gate switches Reality -> Echo, passing the Reality-only barrier.
            PerfectShiftGate gate858 = FindGateAt(858f);
            yield return EnterGate(runner, gate858, 858f);
            Assert.AreEqual(6, track.CurrentSegmentIndex, "Runner should be tracked in The Breach.");
            Assert.AreEqual(ShiftOutcome.Perfect, dimensions.TryShift());
            Assert.AreEqual(DimensionId.Echo, dimensions.CurrentDimension);
            DimensionObject barrier868 = FindBarrierAt(868f);
            Assert.IsFalse(barrier868.CurrentlyActive);
            Assert.IsFalse(barrier868.GetComponent<Collider>().enabled);

            yield return PlayModeHarness.WaitUntil(() => dimensions.CooldownRemaining <= 0f, 3f, "SHIFT cooldown never expired.");
            // S07: second gate switches Echo -> Reality, passing the Echo-only barrier.
            PerfectShiftGate gate884 = FindGateAt(884f);
            yield return EnterGate(runner, gate884, 884f);
            Assert.AreEqual(ShiftOutcome.Perfect, dimensions.TryShift());
            Assert.AreEqual(DimensionId.Reality, dimensions.CurrentDimension);
            DimensionObject barrier894 = FindBarrierAt(894f);
            Assert.IsFalse(barrier894.CurrentlyActive);

            yield return PlayModeHarness.WaitUntil(() => dimensions.CooldownRemaining <= 0f, 3f, "SHIFT cooldown never expired.");
            // S07: third gate switches Reality -> Echo inside the anchor zone and raises the Echo Trail.
            EchoTrailAnchor anchor = Object.FindFirstObjectByType<EchoTrailAnchor>();
            Assert.IsNotNull(anchor);
            Assert.AreEqual(904f, anchor.transform.position.z, 0.1f, "The Breach anchor must sit at the final gap.");
            PerfectShiftGate gate908 = FindGateAt(908f);
            Teleport(runner, new Vector3(0f, 0f, 908f));
            yield return PlayModeHarness.WaitUntil(
                () => gate908.IsPlayerInside && anchor.PlayerInZone,
                2f,
                "Runner never entered the S07 gate and anchor zone.");
            yield return null;
            Assert.AreEqual(ShiftOutcome.Perfect, dimensions.TryShift());
            Assert.AreEqual(DimensionId.Echo, dimensions.CurrentDimension);
            yield return PlayModeHarness.WaitUntil(() => anchor.IsActivated, 2f, "Echo Trail anchor never activated at The Breach gap.");
            Assert.AreEqual(GameState.Running, flow.State);
            Assert.IsTrue(runner.IsAlive);
        }

        [UnityTest]
        public IEnumerator PrototypeRun_TheBreachFinishLine_CompletesRun_AndRetryReloadsFreshRoute()
        {
            yield return PlayModeHarness.LoadScene("NeonDistrict_Prototype");
            GameFlow flow = GameFlow.Instance;
            RunnerController runner = RunnerController.Instance;
            TrackDirector track = TrackDirector.Instance;
            DimensionController dimensions = DimensionController.Instance;
            Assert.IsNotNull(flow);
            Assert.IsNotNull(runner);
            Assert.IsNotNull(track);
            Assert.IsNotNull(dimensions);
            Assert.AreEqual(7, track.Segments.Count);

            yield return PlayModeHarness.WaitUntil(() => flow.State == GameState.Running, 5f, "Gameplay never reached Running.");
            Assert.AreEqual(DimensionId.Reality, dimensions.CurrentDimension);

            // Place the runner directly in front of the authored S07 finish line (z = 830 + 163).
            Teleport(runner, new Vector3(0f, 0f, 990.6f));
            yield return PlayModeHarness.WaitUntil(
                () => flow.State == GameState.GameOver,
                3f,
                "Crossing The Breach finish line never ended the run.");
            Assert.AreEqual(RunEndReason.Completed, flow.EndReason, "Finish line must end the run as Completed.");
            Assert.IsTrue(runner.IsAlive, "Finishing the route must not kill the runner.");
            Assert.GreaterOrEqual(runner.transform.position.z, 992f, "Runner must have crossed the finish line at z = 993.");

            ScoreManager scoreManager = Object.FindFirstObjectByType<ScoreManager>();
            ResultsPanel results = Object.FindFirstObjectByType<ResultsPanel>();
            Assert.IsNotNull(scoreManager);
            Assert.IsNotNull(results);
            yield return null;
            Assert.IsTrue(scoreManager.IsFinalized, "Completion must finalize the score.");
            Assert.IsTrue(results.IsOpen, "Results overlay must open after completion.");
            TextMeshProUGUI titleText = PlayModeHarness.GetField<TextMeshProUGUI>(results, "titleText");
            Assert.AreEqual("ЗАБЕГ ЗАВЕРШЁН", titleText.text);
            Assert.AreEqual(scoreManager.Score.ToString(), PlayModeHarness.GetField<TextMeshProUGUI>(results, "scoreText").text);
            Assert.AreEqual(scoreManager.Score, PlayerPrefs.GetInt(SaveKeys.BestScore, 0), "Completed run score must be saved as the local best.");

            int completedScore = scoreManager.Score;
            Button retryButton = PlayModeHarness.GetField<Button>(results, "retryButton");
            Assert.IsNotNull(retryButton, "Results panel must expose its Retry button.");
            retryButton.onClick.Invoke();

            yield return PlayModeHarness.WaitUntil(
                () => GameFlow.Instance != null && !ReferenceEquals(GameFlow.Instance, flow),
                5f,
                "Retry did not reload the gameplay scene.");
            GameFlow freshFlow = GameFlow.Instance;
            RunnerController freshRunner = RunnerController.Instance;
            TrackDirector freshTrack = TrackDirector.Instance;
            ResultsPanel freshResults = Object.FindFirstObjectByType<ResultsPanel>();
            ScoreManager freshScore = Object.FindFirstObjectByType<ScoreManager>();
            DimensionController freshDimensions = DimensionController.Instance;
            Assert.IsNotNull(freshFlow);
            Assert.IsNotNull(freshRunner);
            Assert.IsNotNull(freshTrack);
            Assert.IsNotNull(freshResults);
            Assert.IsNotNull(freshScore);
            Assert.IsNotNull(freshDimensions);
            Assert.IsFalse(ReferenceEquals(runner, freshRunner), "Retry must create a fresh runner.");
            Assert.AreEqual(7, freshTrack.Segments.Count, "Retry must reload all seven segments.");
            Assert.Less(freshRunner.transform.position.z, 1.5f, "Retry must start from the route beginning.");
            Assert.IsFalse(freshResults.IsOpen, "Results overlay must be closed on a fresh run.");
            Assert.IsFalse(freshScore.IsFinalized, "Fresh run must have a new score ledger.");
            Assert.AreEqual(DimensionId.Reality, freshDimensions.CurrentDimension, "Fresh run must reset to Reality.");
            EchoTrailAnchor[] anchors = Object.FindObjectsByType<EchoTrailAnchor>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            Assert.GreaterOrEqual(anchors.Length, 2, "Authored run must contain both Echo Trail anchors.");
            for (int i = 0; i < anchors.Length; i++)
            {
                Assert.IsFalse(anchors[i].IsActivated, $"Anchor '{anchors[i].name}' must start inactive after Retry.");
            }

            yield return PlayModeHarness.WaitUntil(() => freshFlow.State == GameState.Running, 5f, "Reloaded route never reached Running.");
            yield return PlayModeHarness.WaitScaled(0.15f);
            Assert.Less(freshScore.Score, completedScore, "Fresh run must start scoring from zero.");
            Assert.Less(freshRunner.Distance, 4f);
            Assert.IsTrue(freshRunner.IsAlive);
        }

        private static IEnumerator EnterGate(RunnerController runner, PerfectShiftGate gate, float gateZ)
        {
            Assert.IsNotNull(gate, $"Perfect Shift gate at z={gateZ} is missing.");
            Teleport(runner, new Vector3(0f, 0f, gateZ));
            yield return PlayModeHarness.WaitUntil(() => gate.IsPlayerInside, 2f, $"Runner never entered gate at z={gateZ}.");
            yield return null;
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

        private static PerfectShiftGate FindGateAt(float worldZ)
        {
            PerfectShiftGate[] gates = Object.FindObjectsByType<PerfectShiftGate>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            for (int i = 0; i < gates.Length; i++)
            {
                if (Mathf.Abs(gates[i].transform.position.z - worldZ) < 0.5f)
                {
                    return gates[i];
                }
            }

            return null;
        }

        private static DimensionObject FindBarrierAt(float worldZ)
        {
            DimensionObject[] objects = Object.FindObjectsByType<DimensionObject>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            for (int i = 0; i < objects.Length; i++)
            {
                if (objects[i].name.Contains("Barrier") && Mathf.Abs(objects[i].transform.position.z - worldZ) < 0.5f)
                {
                    return objects[i];
                }
            }

            Assert.Fail($"Dimension barrier at z={worldZ} is missing.");
            return null;
        }

        private static void AssertPlacements(TrackSegment segment, string objectName, params Vector2[] expected)
        {
            Transform root = segment.transform;
            var found = new List<Vector2>();
            Transform[] all = root.GetComponentsInChildren<Transform>(true);
            for (int i = 0; i < all.Length; i++)
            {
                if (all[i].name == objectName)
                {
                    found.Add(new Vector2(all[i].position.x, all[i].position.z - root.position.z));
                }
            }

            Assert.AreEqual(expected.Length, found.Count, $"Unexpected number of '{objectName}' in {segment.Definition.SegmentId}.");
            for (int e = 0; e < expected.Length; e++)
            {
                int match = found.FindIndex(p => Mathf.Abs(p.x - expected[e].x) < 0.01f && Mathf.Abs(p.y - expected[e].y) < 0.01f);
                Assert.GreaterOrEqual(match, 0, $"Missing '{objectName}' at x={expected[e].x}, z={expected[e].y} in {segment.Definition.SegmentId}.");
                found.RemoveAt(match);
            }
        }

        private static void AssertGateLength(TrackSegment segment, float localZ, float expectedLength)
        {
            PerfectShiftGate[] gates = segment.GetComponentsInChildren<PerfectShiftGate>(true);
            for (int i = 0; i < gates.Length; i++)
            {
                if (Mathf.Abs(gates[i].transform.position.z - segment.transform.position.z - localZ) < 0.1f)
                {
                    BoxCollider collider = gates[i].GetComponent<BoxCollider>();
                    Assert.IsNotNull(collider);
                    Assert.AreEqual(expectedLength, collider.size.z, 0.01f, $"Unexpected gate length at {segment.Definition.SegmentId} z={localZ}.");
                    return;
                }
            }

            Assert.Fail($"Gate at local z={localZ} is missing in {segment.Definition.SegmentId}.");
        }

        private static void AssertBarrier(TrackSegment segment, string barrierName, float localZ, DimensionId activeIn)
        {
            DimensionObject[] objects = segment.GetComponentsInChildren<DimensionObject>(true);
            for (int i = 0; i < objects.Length; i++)
            {
                if (objects[i].name == barrierName && Mathf.Abs(objects[i].transform.position.z - segment.transform.position.z - localZ) < 0.1f)
                {
                    Assert.IsTrue(objects[i].IsActiveIn(activeIn), $"{barrierName} must be active in {activeIn}.");
                    Assert.IsFalse(objects[i].IsActiveIn(activeIn.Opposite()), $"{barrierName} must be inactive in {activeIn.Opposite()}.");
                    return;
                }
            }

            Assert.Fail($"Barrier '{barrierName}' at local z={localZ} is missing in {segment.Definition.SegmentId}.");
        }

        private static void AssertAnchorOffsets(TrackSegment segment, float trailStartOffsetZ, float trailEndOffsetZ)
        {
            EchoTrailAnchor anchor = segment.GetComponentInChildren<EchoTrailAnchor>(true);
            Assert.IsNotNull(anchor, $"Echo Trail anchor is missing in {segment.Definition.SegmentId}.");
            Assert.AreEqual(trailStartOffsetZ, PlayModeHarness.GetField<float>(anchor, "trailStartOffsetZ"), 0.01f);
            Assert.AreEqual(trailEndOffsetZ, PlayModeHarness.GetField<float>(anchor, "trailEndOffsetZ"), 0.01f);
        }
    }
}
