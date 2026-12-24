using System.Collections;
using NUnit.Framework;
using ShiftRun.Core;
using ShiftRun.Dimensions;
using ShiftRun.Input;
using ShiftRun.Player;
using ShiftRun.Save;
using ShiftRun.Scoring;
using ShiftRun.Track;
using ShiftRun.UI;
using TMPro;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UI;

namespace ShiftRun.Tests.PlayMode
{
    /// <summary>
    /// End-to-end smoke tests against the real built scenes (Bootstrap, MainMenu, NeonDistrict_Prototype):
    /// boot flow, HUD/pause/results wiring and run restart with scene reload.
    /// </summary>
    public sealed class SceneFlowPlayModeTests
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
        public IEnumerator BootstrapScene_LoadsMainMenu_AndStartButtonLaunchesGameplay()
        {
            yield return PlayModeHarness.LoadScene("Bootstrap");

            yield return PlayModeHarness.WaitUntil(
                () => Object.FindFirstObjectByType<MainMenuController>() != null,
                5f,
                "Bootstrap scene never transitioned to the MainMenu.");

            MainMenuController menu = Object.FindFirstObjectByType<MainMenuController>();
            Assert.IsNotNull(menu, "MainMenu scene must contain MainMenuController.");
            Assert.AreEqual("MainMenu", UnityEngine.SceneManagement.SceneManager.GetActiveScene().name);
            Assert.IsNotNull(GameServices.Instance, "Persistent services must exist after scene load.");
            Assert.IsNotNull(GameServices.Instance.Settings);
            Assert.IsNotNull(GameServices.Instance.Audio);
            Assert.IsNotNull(GameServices.Instance.Quality, "Quality service must be created with persistent services.");
            Assert.IsTrue(GameServices.Instance.Quality.HasApplied, "Auto quality profile must be applied at startup.");
            Assert.AreEqual(QualityTier.High, GameServices.Instance.Quality.AppliedTier, "Desktop/editor Auto profile should resolve to High.");
            Assert.IsNotNull(Object.FindFirstObjectByType<Canvas>(), "MainMenu must have a UI Canvas.");
            Assert.IsNotNull(Object.FindFirstObjectByType<UnityEngine.EventSystems.EventSystem>(), "MainMenu must have an EventSystem.");

            yield return null; // let MainMenuController.Start wire the buttons

            Button startButton = PlayModeHarness.GetField<Button>(menu, "startButton");
            Assert.IsNotNull(startButton, "MainMenu start button must be assigned.");
            startButton.onClick.Invoke();

            yield return PlayModeHarness.WaitUntil(
                () => GameFlow.Instance != null && GameFlow.Instance.State == GameState.Running,
                6f,
                "Start button never launched the gameplay run.");

            Assert.AreEqual("NeonDistrict_Prototype", UnityEngine.SceneManagement.SceneManager.GetActiveScene().name);
            Assert.IsNotNull(RunnerController.Instance, "Gameplay scene must spawn the runner.");
            Assert.IsNotNull(TrackDirector.Instance, "Gameplay scene must build the track.");
            Assert.AreEqual(7, TrackDirector.Instance.Segments.Count, "Prototype Run must contain all 7 authored segments.");

            yield return PlayModeHarness.WaitScaled(0.3f);
            Assert.Greater(RunnerController.Instance.transform.position.z, 0.5f, "Runner should be moving once the run starts.");
        }

        [UnityTest]
        public IEnumerator GameplayScene_BootsWithAuthoredTrackHudAndPauseOverlay()
        {
            yield return PlayModeHarness.LoadScene("NeonDistrict_Prototype");

            GameFlow flow = GameFlow.Instance;
            RunnerController runner = RunnerController.Instance;
            TrackDirector track = TrackDirector.Instance;
            DimensionController dimensions = DimensionController.Instance;
            InputManager input = InputManager.Instance;
            HUDController hud = Object.FindFirstObjectByType<HUDController>();
            PauseMenuController pauseMenu = Object.FindFirstObjectByType<PauseMenuController>();
            ResultsPanel results = Object.FindFirstObjectByType<ResultsPanel>();

            Assert.IsNotNull(flow, "Gameplay scene must have GameFlow.");
            Assert.IsNotNull(runner, "Gameplay scene must have RunnerController.");
            Assert.IsNotNull(track, "Gameplay scene must have TrackDirector.");
            Assert.IsNotNull(dimensions, "Gameplay scene must have DimensionController.");
            Assert.IsNotNull(input, "Gameplay scene must have InputManager.");
            Assert.IsNotNull(hud, "Gameplay scene must have HUDController.");
            Assert.IsNotNull(pauseMenu, "Gameplay scene must have PauseMenuController.");
            Assert.IsNotNull(results, "Gameplay scene must have ResultsPanel.");
            Assert.IsNotNull(Object.FindFirstObjectByType<ScoreManager>(), "Gameplay scene must have ScoreManager.");

            Assert.AreEqual(7, track.Segments.Count, "Prototype Run must contain all 7 authored segments.");
            Assert.AreEqual(1000f, track.TotalLength, 0.5f, "Prototype Run length must match the authored 1000 m track.");

            yield return PlayModeHarness.WaitUntil(
                () => flow.State == GameState.Running,
                5f,
                "Gameplay scene never finished its countdown.");

            yield return PlayModeHarness.WaitScaled(0.35f);

            TextMeshProUGUI scoreText = PlayModeHarness.GetField<TextMeshProUGUI>(hud, "scoreText");
            TextMeshProUGUI distanceText = PlayModeHarness.GetField<TextMeshProUGUI>(hud, "distanceText");
            Assert.IsNotNull(scoreText);
            Assert.IsNotNull(distanceText);
            Assert.IsTrue(int.TryParse(scoreText.text, out int hudScore) && hudScore > 0, $"HUD score did not update: '{scoreText.text}'.");
            Assert.IsTrue(distanceText.text.EndsWith("М"), $"HUD distance should use the formatted metre label: '{distanceText.text}'.");
            Assert.IsFalse(pauseMenu.IsOpen, "Pause overlay must be closed during Running.");
            Assert.IsFalse(results.IsOpen, "Results overlay must be closed during Running.");

            // First segment is the intro: SHIFT is intentionally locked there.
            Assert.IsFalse(track.CurrentSegment.Definition.AllowShift, "S01 should keep SHIFT disabled for the intro.");
            Assert.AreEqual(ShiftOutcome.RejectedSegment, dimensions.TryShift(), "SHIFT in a locked segment must be rejected.");
            Assert.AreEqual(DimensionId.Reality, dimensions.CurrentDimension);

            flow.PauseRun();
            Assert.AreEqual(GameState.Paused, flow.State);
            Assert.AreEqual(0f, Time.timeScale, 0.0001f);
            yield return null;
            Assert.IsTrue(pauseMenu.IsOpen, "Pause overlay must open while Paused.");

            flow.ResumeRun();
            Assert.AreEqual(GameState.Running, flow.State);
            Assert.AreEqual(1f, Time.timeScale, 0.0001f);
            yield return null;
            Assert.IsFalse(pauseMenu.IsOpen, "Pause overlay must close after Resume.");

            Vector3 positionAfterResume = runner.transform.position;
            yield return PlayModeHarness.WaitScaled(0.2f);
            Assert.Greater(runner.transform.position.z, positionAfterResume.z + 0.5f, "Runner should continue after Resume.");
        }

        [UnityTest]
        public IEnumerator GameplayScene_RunnerKilled_ShowsResults_AndRestartReloadsFreshRun()
        {
            yield return PlayModeHarness.LoadScene("NeonDistrict_Prototype");
            GameFlow flow = GameFlow.Instance;
            RunnerController runner = RunnerController.Instance;
            ScoreManager scoreManager = Object.FindFirstObjectByType<ScoreManager>();
            ResultsPanel results = Object.FindFirstObjectByType<ResultsPanel>();
            Assert.IsNotNull(flow);
            Assert.IsNotNull(runner);
            Assert.IsNotNull(scoreManager);
            Assert.IsNotNull(results);

            yield return PlayModeHarness.WaitUntil(
                () => flow.State == GameState.Running,
                5f,
                "Gameplay scene never finished its countdown.");
            yield return PlayModeHarness.WaitScaled(0.4f);
            Assert.Greater(scoreManager.Score, 0, "Score should accumulate from distance during Running.");

            GameFlow firstFlow = flow;
            RunnerController firstRunner = runner;
            int previousScore = scoreManager.Score;
            runner.Kill(DeathCause.Collision);
            Assert.AreEqual(GameState.GameOver, flow.State);
            Assert.AreEqual(RunEndReason.Collision, flow.EndReason);
            yield return null;

            Assert.IsTrue(scoreManager.IsFinalized, "ScoreManager must finalize on death.");
            Assert.IsTrue(results.IsOpen, "Results overlay must open after Game Over.");
            TextMeshProUGUI titleText = PlayModeHarness.GetField<TextMeshProUGUI>(results, "titleText");
            TextMeshProUGUI scoreText = PlayModeHarness.GetField<TextMeshProUGUI>(results, "scoreText");
            GameObject newBestBadge = PlayModeHarness.GetField<GameObject>(results, "newBestBadge");
            Assert.AreEqual("СТОЛКНОВЕНИЕ", titleText.text);
            Assert.AreEqual(scoreManager.Score.ToString(), scoreText.text, "Results score must match the finalized run score.");
            Assert.IsTrue(newBestBadge.activeSelf, "First run with cleared records must show the new best badge.");
            Assert.AreEqual(scoreManager.Score, PlayerPrefs.GetInt(SaveKeys.BestScore, 0), "Best score must be saved locally on run end.");

            flow.RestartRun();
            yield return PlayModeHarness.WaitUntil(
                () => GameFlow.Instance != null && !ReferenceEquals(GameFlow.Instance, firstFlow),
                5f,
                "RestartRun did not reload the gameplay scene.");
            flow = GameFlow.Instance;
            runner = RunnerController.Instance;
            scoreManager = Object.FindFirstObjectByType<ScoreManager>();
            results = Object.FindFirstObjectByType<ResultsPanel>();

            Assert.IsTrue(flow != null);
            Assert.IsTrue(runner != null);
            Assert.IsTrue(scoreManager != null);
            Assert.IsTrue(results != null);
            Assert.IsFalse(ReferenceEquals(firstRunner, runner), "Restart must create a fresh runner instance.");
            Assert.Less(runner.transform.position.z, 1.5f, "Runner must start again at the track start.");
            Assert.IsFalse(results.IsOpen, "Results overlay must be closed on a fresh run.");
            Assert.IsFalse(scoreManager.IsFinalized, "Fresh run must have a new unfinalized score ledger.");
            Assert.AreEqual(1f, Time.timeScale, 0.0001f, "Restart must restore normal time scale.");

            EchoTrailAnchor[] anchors = Object.FindObjectsByType<EchoTrailAnchor>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            Assert.GreaterOrEqual(anchors.Length, 1, "Gameplay scene must contain authored Echo Trail anchors.");
            for (int i = 0; i < anchors.Length; i++)
            {
                Assert.IsFalse(anchors[i].IsActivated, $"Echo Trail anchor '{anchors[i].name}' must start inactive after restart.");
                GameObject trailRoot = PlayModeHarness.GetField<GameObject>(anchors[i], "trailRoot");
                Assert.IsTrue(trailRoot == null || !trailRoot.activeSelf, $"Echo Trail root under '{anchors[i].name}' must start disabled after restart.");
            }

            yield return PlayModeHarness.WaitUntil(
                () => flow.State == GameState.Running,
                5f,
                "Reloaded gameplay scene never reached Running.");
            yield return PlayModeHarness.WaitScaled(0.1f);
            Assert.Less(scoreManager.Score, previousScore, "Reloaded run must start scoring from zero.");
            Assert.Less(runner.Distance, 4f, "Reloaded runner must start from the track beginning.");
            Assert.IsTrue(runner.IsAlive);
        }
    }
}
