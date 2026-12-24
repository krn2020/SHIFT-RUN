using ShiftRun.Core;
using ShiftRun.Dimensions;
using ShiftRun.Player;
using ShiftRun.Scoring;
using ShiftRun.Track;
using ShiftRun.UI;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

namespace ShiftRun.EditorTools
{
    /// <summary>Creates uGUI/TMP screens for the main menu and gameplay HUD, wired to controllers.</summary>
    internal static class BuilderUi
    {
        private const float RefW = 1080f;
        private const float RefH = 1920f;

        private static readonly Color PanelColor = new Color(0.035f, 0.045f, 0.075f, 0.88f);
        private static readonly Color PanelSoft = new Color(0.035f, 0.045f, 0.075f, 0.62f);
        private static readonly Color DimColor = new Color(0.008f, 0.012f, 0.025f, 0.84f);
        private static readonly Color Cyan = new Color(0.22f, 0.86f, 1f, 1f);
        private static readonly Color Violet = new Color(0.82f, 0.36f, 1f, 1f);
        private static readonly Color Amber = new Color(1f, 0.64f, 0.22f, 1f);
        private static readonly Color TextMain = new Color(0.94f, 0.97f, 1f, 1f);
        private static readonly Color TextMuted = new Color(0.60f, 0.72f, 0.84f, 1f);
        private static readonly Color ButtonPrimary = new Color(0.06f, 0.46f, 0.66f, 0.98f);
        private static readonly Color ButtonSecondary = new Color(0.07f, 0.10f, 0.16f, 0.96f);
        private static readonly Color ToggleBg = new Color(0.07f, 0.11f, 0.17f, 1f);
        private static readonly Color TrackBg = new Color(0.10f, 0.15f, 0.22f, 1f);

        // ------------------------------------------------------------------ main menu

        /// <summary>Creates the main menu canvas, diorama UI and settings overlay; returns the canvas root.</summary>
        public static GameObject CreateMainMenuUi(TMP_FontAsset font, Sprite sprite)
        {
            GameObject root = CreateCanvas("[UI]");
            Transform safe = CreateSafeArea(root.transform);
            var canvas = root.GetComponent<Canvas>();
            canvas.sortingOrder = 10;

            // Title block.
            TextMeshProUGUI title = AddText("Title", safe, font, "SHIFT RUN", 118f, TextMain, TextAlignmentOptions.Center, true);
            Place(title.rectTransform, Anchor(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -150f), new Vector2(1000f, 150f));

            TextMeshProUGUI subtitle = AddText("Subtitle", safe, font, "NEON DISTRICT  //  ПРОТОТИП", 32f, Cyan, TextAlignmentOptions.Center, true);
            Place(subtitle.rectTransform, Anchor(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -300f), new Vector2(980f, 50f));

            // Local records check.
            Image records = AddImage("RecordsPanel", safe, sprite, PanelColor, Image.Type.Sliced, false);
            Place(records.rectTransform, Anchor(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -410f), new Vector2(880f, 270f));

            TextMeshProUGUI recordsTitle = AddText("RecordsTitle", records.transform, font, "ЛУЧШИЙ РЕЗУЛЬТАТ", 28f, TextMuted, TextAlignmentOptions.Center, true);
            Place(recordsTitle.rectTransform, Anchor(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -24f), new Vector2(760f, 42f));

            TextMeshProUGUI scoreLabel = AddText("ScoreLabel", records.transform, font, "СЧЁТ", 26f, TextMuted, TextAlignmentOptions.Left, false);
            Place(scoreLabel.rectTransform, Anchor(0f, 1f), new Vector2(0f, 1f), new Vector2(64f, -88f), new Vector2(360f, 38f));

            TextMeshProUGUI bestScoreText = AddText("BestScoreText", records.transform, font, "0", 72f, Amber, TextAlignmentOptions.Left, true);
            Place(bestScoreText.rectTransform, Anchor(0f, 1f), new Vector2(0f, 1f), new Vector2(64f, -122f), new Vector2(370f, 96f));

            TextMeshProUGUI distanceLabel = AddText("DistanceLabel", records.transform, font, "ЛУЧШАЯ ДИСТАНЦИЯ", 26f, TextMuted, TextAlignmentOptions.Right, false);
            Place(distanceLabel.rectTransform, Anchor(1f, 1f), new Vector2(1f, 1f), new Vector2(-64f, -88f), new Vector2(390f, 38f));

            TextMeshProUGUI bestDistanceText = AddText("BestDistanceText", records.transform, font, "0 М", 56f, Cyan, TextAlignmentOptions.Right, true);
            Place(bestDistanceText.rectTransform, Anchor(1f, 1f), new Vector2(1f, 1f), new Vector2(-64f, -128f), new Vector2(380f, 84f));

            Button startButton = CreateButton("StartButton", safe, sprite, font, "СТАРТ", Anchor(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                new Vector2(0f, -110f), new Vector2(780f, 172f), ButtonPrimary, TextMain, 64f, Image.Type.Sliced);
            Button settingsButton = CreateButton("SettingsButton", safe, sprite, font, "НАСТРОЙКИ", Anchor(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                new Vector2(0f, -310f), new Vector2(600f, 124f), ButtonSecondary, TextMain, 42f, Image.Type.Sliced);

            TextMeshProUGUI hint = AddText("ControlsHint", safe, font,
                "СВАЙПЫ: ВЛЕВО / ВПРАВО — ПОЛОСЫ\nВВЕРХ — ПРЫЖОК · ВНИЗ — ПОДКАТ\nSHIFT — СМЕНА ИЗМЕРЕНИЯ",
                28f, TextMuted, TextAlignmentOptions.Center, false);
            Place(hint.rectTransform, Anchor(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 200f), new Vector2(980f, 150f));

            TextMeshProUGUI footer = AddText("Footer", safe, font, "PROTOTYPE RUN  ·  ЛОКАЛЬНАЯ СОХРАНКА", 22f, new Color(0.45f, 0.56f, 0.68f, 1f), TextAlignmentOptions.Center, false);
            Place(footer.rectTransform, Anchor(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 70f), new Vector2(960f, 40f));

            SettingsPanel settingsPanel = AddSettingsPanel(root, safe, font, sprite);

            var menu = root.AddComponent<MainMenuController>();
            BuilderUtil.Set(menu, "gameplaySceneName", "NeonDistrict_Prototype");
            BuilderUtil.Set(menu, "startButton", startButton);
            BuilderUtil.Set(menu, "settingsButton", settingsButton);
            BuilderUtil.Set(menu, "settingsPanel", settingsPanel);
            BuilderUtil.Set(menu, "bestScoreText", bestScoreText);
            BuilderUtil.Set(menu, "bestDistanceText", bestDistanceText);
            return root;
        }

        // ------------------------------------------------------------------ gameplay HUD

        /// <summary>Creates the gameplay HUD, pause, results and settings overlays; returns the HUD controller.</summary>
        public static HUDController CreateGameplayUi(
            GameFlow flow,
            RunnerController runner,
            ScoreManager scoreManager,
            DimensionController dimensionController,
            TrackDirector trackDirector,
            TMP_FontAsset font,
            Sprite sprite)
        {
            GameObject root = CreateCanvas("[UI]");
            Transform safe = CreateSafeArea(root.transform);

            // SHIFT flash (below every HUD element, above the 3D view).
            Image shiftFlash = AddImage("ShiftFlash", safe, null, new Color(1f, 1f, 1f, 0f), Image.Type.Simple, false);
            Stretch(shiftFlash.rectTransform);
            shiftFlash.gameObject.SetActive(false);

            // Score panel.
            Image scorePanel = AddImage("ScorePanel", safe, sprite, PanelSoft, Image.Type.Sliced, false);
            Place(scorePanel.rectTransform, Anchor(0f, 1f), new Vector2(0f, 1f), new Vector2(32f, -32f), new Vector2(460f, 210f));

            TextMeshProUGUI scoreLabel = AddText("ScoreLabel", scorePanel.transform, font, "СЧЁТ", 26f, TextMuted, TextAlignmentOptions.Left, true);
            Place(scoreLabel.rectTransform, Anchor(0f, 1f), new Vector2(0f, 1f), new Vector2(28f, -16f), new Vector2(360f, 38f));

            TextMeshProUGUI scoreText = AddText("ScoreText", scorePanel.transform, font, "0", 76f, TextMain, TextAlignmentOptions.Left, true);
            Place(scoreText.rectTransform, Anchor(0f, 1f), new Vector2(0f, 1f), new Vector2(28f, -48f), new Vector2(410f, 96f));

            TextMeshProUGUI distanceText = AddText("DistanceText", scorePanel.transform, font, "0 М", 34f, Cyan, TextAlignmentOptions.Left, true);
            Place(distanceText.rectTransform, Anchor(0f, 0f), new Vector2(0f, 0f), new Vector2(30f, 16f), new Vector2(380f, 48f));

            // Pause button.
            Button pauseButton = CreateButton("PauseButton", safe, sprite, font, "II", Anchor(1f, 1f), new Vector2(1f, 1f),
                new Vector2(-32f, -32f), new Vector2(106f, 106f), PanelSoft, TextMain, 42f, Image.Type.Simple);

            // Dimension indicator.
            Image dimensionPanel = AddImage("DimensionPanel", safe, sprite, PanelSoft, Image.Type.Sliced, false);
            Place(dimensionPanel.rectTransform, Anchor(1f, 1f), new Vector2(1f, 1f), new Vector2(-32f, -152f), new Vector2(340f, 96f));

            Image dimensionBadge = AddImage("DimensionBadge", dimensionPanel.transform, sprite, Cyan, Image.Type.Simple, false);
            Place(dimensionBadge.rectTransform, Anchor(1f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(-56f, 0f), new Vector2(62f, 62f));

            TextMeshProUGUI dimensionText = AddText("DimensionText", dimensionPanel.transform, font, "ЯВЬ", 46f, Cyan, TextAlignmentOptions.Right, true);
            Place(dimensionText.rectTransform, Anchor(1f, 0.5f), new Vector2(1f, 0.5f), new Vector2(-100f, 0f), new Vector2(214f, 64f));

            TextMeshProUGUI shiftStateText = AddText("ShiftStateText", safe, font, "SHIFT", 32f, TextMain, TextAlignmentOptions.Right, true);
            Place(shiftStateText.rectTransform, Anchor(1f, 1f), new Vector2(1f, 1f), new Vector2(-36f, -258f), new Vector2(380f, 48f));

            // Shards counter.
            Image shardsPanel = AddImage("ShardsPanel", safe, sprite, PanelSoft, Image.Type.Sliced, false);
            Place(shardsPanel.rectTransform, Anchor(0f, 1f), new Vector2(0f, 1f), new Vector2(32f, -256f), new Vector2(286f, 76f));

            Image shardIcon = AddImage("ShardIcon", shardsPanel.transform, sprite, Amber, Image.Type.Simple, false);
            Place(shardIcon.rectTransform, Anchor(0f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(42f, 0f), new Vector2(30f, 30f));
            shardIcon.rectTransform.localRotation = Quaternion.Euler(0f, 0f, 45f);

            TextMeshProUGUI shardsText = AddText("ShardsText", shardsPanel.transform, font, "0", 42f, Amber, TextAlignmentOptions.Left, true);
            Place(shardsText.rectTransform, Anchor(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(76f, 0f), new Vector2(120f, 56f));

            TextMeshProUGUI shardsLabel = AddText("ShardsLabel", shardsPanel.transform, font, "ОСКОЛКИ", 24f, TextMuted, TextAlignmentOptions.Right, false);
            Place(shardsLabel.rectTransform, Anchor(1f, 0.5f), new Vector2(1f, 0.5f), new Vector2(-20f, 0f), new Vector2(160f, 40f));

            // Segment hint and combo.
            TextMeshProUGUI hintText = AddText("HintText", safe, font, "", 34f, new Color(0.86f, 0.96f, 1f, 1f), TextAlignmentOptions.Top, true);
            Place(hintText.rectTransform, Anchor(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -352f), new Vector2(980f, 120f));
            hintText.gameObject.SetActive(false);

            TextMeshProUGUI comboText = AddText("ComboText", safe, font, "", 38f, Amber, TextAlignmentOptions.Center, true);
            Place(comboText.rectTransform, Anchor(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -462f), new Vector2(900f, 64f));
            comboText.gameObject.SetActive(false);

            TextMeshProUGUI countdownText = AddText("CountdownText", safe, font, "3", 230f, TextMain, TextAlignmentOptions.Center, true);
            Place(countdownText.rectTransform, Anchor(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, 150f), new Vector2(860f, 320f));
            countdownText.gameObject.SetActive(false);

            // Bottom controls: touch balance fallback and SHIFT.
            Button leftBalance = CreateButton("BalanceLeftButton", safe, sprite, font, "<", Anchor(0f, 0f), new Vector2(0f, 0f),
                new Vector2(40f, 52f), new Vector2(150f, 150f), new Color(0.035f, 0.045f, 0.075f, 0.58f), TextMain, 68f, Image.Type.Simple);
            BalanceHoldButton leftHold = leftBalance.gameObject.AddComponent<BalanceHoldButton>();
            BuilderUtil.Set(leftHold, "value", -1f);

            Button rightBalance = CreateButton("BalanceRightButton", safe, sprite, font, ">", Anchor(1f, 0f), new Vector2(1f, 0f),
                new Vector2(-40f, 52f), new Vector2(150f, 150f), new Color(0.035f, 0.045f, 0.075f, 0.58f), TextMain, 68f, Image.Type.Simple);
            BalanceHoldButton rightHold = rightBalance.gameObject.AddComponent<BalanceHoldButton>();
            BuilderUtil.Set(rightHold, "value", 1f);

            TextMeshProUGUI balanceCaption = AddText("BalanceCaption", safe, font, "БАЛАНС", 22f, new Color(0.60f, 0.72f, 0.84f, 0.85f), TextAlignmentOptions.Center, false);
            Place(balanceCaption.rectTransform, Anchor(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 32f), new Vector2(360f, 32f));

            Button shiftButton = CreateButton("ShiftButton", safe, sprite, font, "SHIFT", Anchor(1f, 0f), new Vector2(1f, 0f),
                new Vector2(-40f, 232f), new Vector2(196f, 196f), new Color(0.10f, 0.42f, 0.68f, 0.98f), TextMain, 40f, Image.Type.Simple);

            // Pause overlay.
            GameObject pauseOverlay = CreateOverlay("PauseOverlay", safe, sprite, out RectTransform pauseCard);
            Place(pauseCard, Anchor(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(820f, 1000f));

            TextMeshProUGUI pauseTitle = AddText("PauseTitle", pauseCard, font, "ПАУЗА", 68f, TextMain, TextAlignmentOptions.Center, true);
            Place(pauseTitle.rectTransform, Anchor(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -56f), new Vector2(700f, 92f));

            TextMeshProUGUI pauseSub = AddText("PauseSub", pauseCard, font, "ЗАБЕГ ПРИОСТАНОВЛЕН", 26f, TextMuted, TextAlignmentOptions.Center, false);
            Place(pauseSub.rectTransform, Anchor(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -146f), new Vector2(700f, 40f));

            Button resumeButton = CreateButton("ResumeButton", pauseCard, sprite, font, "ПРОДОЛЖИТЬ", Anchor(0.5f, 1f), new Vector2(0.5f, 1f),
                new Vector2(0f, -230f), new Vector2(660f, 136f), ButtonPrimary, TextMain, 44f, Image.Type.Sliced);
            Button pauseRestartButton = CreateButton("PauseRestartButton", pauseCard, sprite, font, "ЗАНОВО", Anchor(0.5f, 1f), new Vector2(0.5f, 1f),
                new Vector2(0f, -392f), new Vector2(660f, 124f), ButtonSecondary, TextMain, 40f, Image.Type.Sliced);
            Button pauseSettingsButton = CreateButton("PauseSettingsButton", pauseCard, sprite, font, "НАСТРОЙКИ", Anchor(0.5f, 1f), new Vector2(0.5f, 1f),
                new Vector2(0f, -542f), new Vector2(660f, 124f), ButtonSecondary, TextMain, 40f, Image.Type.Sliced);
            Button pauseMenuButton = CreateButton("PauseMenuButton", pauseCard, sprite, font, "В МЕНЮ", Anchor(0.5f, 1f), new Vector2(0.5f, 1f),
                new Vector2(0f, -692f), new Vector2(660f, 124f), ButtonSecondary, TextMain, 40f, Image.Type.Sliced);

            TextMeshProUGUI pauseHint = AddText("PauseHint", pauseCard, font, "ESC — ПРОДОЛЖИТЬ", 24f, TextMuted, TextAlignmentOptions.Center, false);
            Place(pauseHint.rectTransform, Anchor(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 50f), new Vector2(700f, 36f));

            // Results overlay.
            GameObject resultsOverlay = CreateOverlay("ResultsOverlay", safe, sprite, out RectTransform resultsCard);
            Place(resultsCard, Anchor(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(880f, 1300f));

            TextMeshProUGUI resultsTitle = AddText("ResultsTitle", resultsCard, font, "ЗАБЕГ ЗАВЕРШЁН", 56f, TextMain, TextAlignmentOptions.Center, true);
            Place(resultsTitle.rectTransform, Anchor(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -52f), new Vector2(780f, 80f));

            Image newBestBadgeImage = AddImage("NewBestBadge", resultsCard, sprite, Amber, Image.Type.Sliced, false);
            Place(newBestBadgeImage.rectTransform, Anchor(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -146f), new Vector2(430f, 54f));
            TextMeshProUGUI newBestText = AddText("NewBestText", newBestBadgeImage.transform, font, "НОВЫЙ РЕКОРД!", 26f, Color.black, TextAlignmentOptions.Center, true);
            Stretch(newBestText.rectTransform);
            newBestBadgeImage.gameObject.SetActive(false);

            TextMeshProUGUI resultsScoreLabel = AddText("ResultsScoreLabel", resultsCard, font, "СЧЁТ", 28f, TextMuted, TextAlignmentOptions.Center, true);
            Place(resultsScoreLabel.rectTransform, Anchor(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -232f), new Vector2(700f, 40f));
            TextMeshProUGUI resultsScore = AddText("ResultsScoreText", resultsCard, font, "0", 100f, Amber, TextAlignmentOptions.Center, true);
            Place(resultsScore.rectTransform, Anchor(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -264f), new Vector2(760f, 130f));

            TextMeshProUGUI resultsDistanceLabel = AddText("ResultsDistanceLabel", resultsCard, font, "ДИСТАНЦИЯ", 32f, TextMuted, TextAlignmentOptions.Left, false);
            Place(resultsDistanceLabel.rectTransform, Anchor(0f, 1f), new Vector2(0f, 1f), new Vector2(64f, -444f), new Vector2(400f, 48f));
            TextMeshProUGUI resultsDistance = AddText("ResultsDistanceText", resultsCard, font, "0 М", 42f, TextMain, TextAlignmentOptions.Right, true);
            Place(resultsDistance.rectTransform, Anchor(1f, 1f), new Vector2(1f, 1f), new Vector2(-64f, -440f), new Vector2(360f, 54f));

            TextMeshProUGUI resultsShardsLabel = AddText("ResultsShardsLabel", resultsCard, font, "ЭХО-ОСКОЛКИ", 32f, TextMuted, TextAlignmentOptions.Left, false);
            Place(resultsShardsLabel.rectTransform, Anchor(0f, 1f), new Vector2(0f, 1f), new Vector2(64f, -522f), new Vector2(420f, 48f));
            TextMeshProUGUI resultsShards = AddText("ResultsShardsText", resultsCard, font, "0", 42f, Amber, TextAlignmentOptions.Right, true);
            Place(resultsShards.rectTransform, Anchor(1f, 1f), new Vector2(1f, 1f), new Vector2(-64f, -518f), new Vector2(360f, 54f));

            Image divider = AddImage("Divider", resultsCard, null, new Color(0.30f, 0.44f, 0.58f, 0.35f), Image.Type.Simple, false);
            Place(divider.rectTransform, Anchor(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -594f), new Vector2(752f, 3f));

            TextMeshProUGUI resultsBestScoreLabel = AddText("ResultsBestScoreLabel", resultsCard, font, "ЛУЧШИЙ СЧЁТ", 32f, TextMuted, TextAlignmentOptions.Left, false);
            Place(resultsBestScoreLabel.rectTransform, Anchor(0f, 1f), new Vector2(0f, 1f), new Vector2(64f, -634f), new Vector2(420f, 48f));
            TextMeshProUGUI resultsBestScore = AddText("ResultsBestScoreText", resultsCard, font, "0", 42f, Amber, TextAlignmentOptions.Right, true);
            Place(resultsBestScore.rectTransform, Anchor(1f, 1f), new Vector2(1f, 1f), new Vector2(-64f, -630f), new Vector2(360f, 54f));

            TextMeshProUGUI resultsBestDistanceLabel = AddText("ResultsBestDistanceLabel", resultsCard, font, "ЛУЧШАЯ ДИСТАНЦИЯ", 32f, TextMuted, TextAlignmentOptions.Left, false);
            Place(resultsBestDistanceLabel.rectTransform, Anchor(0f, 1f), new Vector2(0f, 1f), new Vector2(64f, -714f), new Vector2(440f, 48f));
            TextMeshProUGUI resultsBestDistance = AddText("ResultsBestDistanceText", resultsCard, font, "0 М", 42f, Cyan, TextAlignmentOptions.Right, true);
            Place(resultsBestDistance.rectTransform, Anchor(1f, 1f), new Vector2(1f, 1f), new Vector2(-64f, -710f), new Vector2(360f, 54f));

            Button retryButton = CreateButton("RetryButton", resultsCard, sprite, font, "ЗАНОВО", Anchor(0.5f, 0f), new Vector2(0.5f, 0f),
                new Vector2(0f, 190f), new Vector2(700f, 136f), ButtonPrimary, TextMain, 48f, Image.Type.Sliced);
            Button resultsMenuButton = CreateButton("ResultsMenuButton", resultsCard, sprite, font, "В МЕНЮ", Anchor(0.5f, 0f), new Vector2(0.5f, 0f),
                new Vector2(0f, 56f), new Vector2(640f, 110f), ButtonSecondary, TextMain, 38f, Image.Type.Sliced);

            // Wiring.
            SettingsPanel settingsPanel = AddSettingsPanel(root, safe, font, sprite);

            HUDController hud = root.AddComponent<HUDController>();
            BuilderUtil.Set(hud, "gameFlow", flow);
            BuilderUtil.Set(hud, "runner", runner);
            BuilderUtil.Set(hud, "scoreManager", scoreManager);
            BuilderUtil.Set(hud, "dimensionController", dimensionController);
            BuilderUtil.Set(hud, "trackDirector", trackDirector);
            BuilderUtil.Set(hud, "scoreText", scoreText);
            BuilderUtil.Set(hud, "distanceText", distanceText);
            BuilderUtil.Set(hud, "shardsText", shardsText);
            BuilderUtil.Set(hud, "comboText", comboText);
            BuilderUtil.Set(hud, "dimensionText", dimensionText);
            BuilderUtil.Set(hud, "shiftStateText", shiftStateText);
            BuilderUtil.Set(hud, "hintText", hintText);
            BuilderUtil.Set(hud, "countdownText", countdownText);
            BuilderUtil.Set(hud, "dimensionBadge", dimensionBadge);
            BuilderUtil.Set(hud, "shiftFlash", shiftFlash);
            BuilderUtil.Set(hud, "realityColor", Cyan);
            BuilderUtil.Set(hud, "echoColor", Violet);
            BuilderUtil.Set(hud, "pauseButton", pauseButton);
            BuilderUtil.Set(hud, "shiftButton", shiftButton);

            PauseMenuController pause = root.AddComponent<PauseMenuController>();
            BuilderUtil.Set(pause, "panelRoot", pauseOverlay);
            BuilderUtil.Set(pause, "resumeButton", resumeButton);
            BuilderUtil.Set(pause, "restartButton", pauseRestartButton);
            BuilderUtil.Set(pause, "menuButton", pauseMenuButton);
            BuilderUtil.Set(pause, "settingsButton", pauseSettingsButton);
            BuilderUtil.Set(pause, "settingsPanel", settingsPanel);
            BuilderUtil.Set(hud, "pauseMenu", pause);

            ResultsPanel results = root.AddComponent<ResultsPanel>();
            BuilderUtil.Set(results, "panelRoot", resultsOverlay);
            BuilderUtil.Set(results, "scoreManager", scoreManager);
            BuilderUtil.Set(results, "gameFlow", flow);
            BuilderUtil.Set(results, "titleText", resultsTitle);
            BuilderUtil.Set(results, "scoreText", resultsScore);
            BuilderUtil.Set(results, "distanceText", resultsDistance);
            BuilderUtil.Set(results, "shardsText", resultsShards);
            BuilderUtil.Set(results, "bestScoreText", resultsBestScore);
            BuilderUtil.Set(results, "bestDistanceText", resultsBestDistance);
            BuilderUtil.Set(results, "newBestBadge", newBestBadgeImage.gameObject);
            BuilderUtil.Set(results, "retryButton", retryButton);
            BuilderUtil.Set(results, "menuButton", resultsMenuButton);

            pauseOverlay.SetActive(false);
            resultsOverlay.SetActive(false);
            return hud;
        }

        // ------------------------------------------------------------------ settings overlay

        private static SettingsPanel AddSettingsPanel(GameObject host, Transform parent, TMP_FontAsset font, Sprite sprite)
        {
            GameObject overlay = CreateOverlay("SettingsOverlay", parent, sprite, out RectTransform card);
            Place(card, Anchor(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(908f, 1330f));

            TextMeshProUGUI title = AddText("SettingsTitle", card, font, "НАСТРОЙКИ", 56f, TextMain, TextAlignmentOptions.Center, true);
            Place(title.rectTransform, Anchor(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -48f), new Vector2(760f, 80f));

            float y = 158f;
            Slider musicSlider = AddSliderRow(card, font, sprite, "МУЗЫКА", y, 0f, 1f, 0.55f);
            y += 152f;
            Slider sfxSlider = AddSliderRow(card, font, sprite, "ЗВУКИ", y, 0f, 1f, 0.8f);
            y += 152f;
            TextMeshProUGUI gyroSensitivityValue;
            Slider gyroSensitivitySlider = AddSliderRow(card, font, sprite, "ЧУВСТВИТЕЛЬНОСТЬ ГИРОСКОПА", y, 0.25f, 2.5f, 1f, out gyroSensitivityValue);
            y += 166f;

            Toggle vibrationToggle = AddToggleRow(card, font, sprite, "ВИБРАЦИЯ", y, true);
            y += 104f;
            Toggle gyroToggle = AddToggleRow(card, font, sprite, "ГИРОСКОП", y, true);
            y += 104f;
            Toggle gyroInvertToggle = AddToggleRow(card, font, sprite, "ИНВЕРТИРОВАТЬ ГИРОСКОП", y, false);
            y += 104f;

            TextMeshProUGUI note = AddText("GyroNote", card, font, "ГИРОСКОП СЧИТЫВАЕТСЯ ТОЛЬКО НА СЕГМЕНТАХ БАЛАНСА.\nНА УСТРОЙСТВАХ БЕЗ ГИРОСКОПА ИСПОЛЬЗУЙТЕ КНОПКИ < >.",
                23f, TextMuted, TextAlignmentOptions.Center, false);
            Place(note.rectTransform, Anchor(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -y - 6f), new Vector2(760f, 84f));

            Button closeButton = CreateButton("SettingsCloseButton", card, sprite, font, "ЗАКРЫТЬ", Anchor(0.5f, 0f), new Vector2(0.5f, 0f),
                new Vector2(0f, 50f), new Vector2(660f, 118f), ButtonPrimary, TextMain, 44f, Image.Type.Sliced);

            SettingsPanel panel = host.AddComponent<SettingsPanel>();
            BuilderUtil.Set(panel, "panelRoot", overlay);
            BuilderUtil.Set(panel, "musicSlider", musicSlider);
            BuilderUtil.Set(panel, "sfxSlider", sfxSlider);
            BuilderUtil.Set(panel, "gyroSensitivitySlider", gyroSensitivitySlider);
            BuilderUtil.Set(panel, "vibrationToggle", vibrationToggle);
            BuilderUtil.Set(panel, "gyroToggle", gyroToggle);
            BuilderUtil.Set(panel, "gyroInvertToggle", gyroInvertToggle);
            BuilderUtil.Set(panel, "gyroSensitivityValue", gyroSensitivityValue);
            BuilderUtil.Set(panel, "closeButton", closeButton);
            overlay.SetActive(false);
            return panel;
        }

        private static Slider AddSliderRow(Transform card, TMP_FontAsset font, Sprite sprite, string label, float topY, float min, float max, float value)
        {
            return AddSliderRow(card, font, sprite, label, topY, min, max, value, false, out _);
        }

        private static Slider AddSliderRow(Transform card, TMP_FontAsset font, Sprite sprite, string label, float topY, float min, float max, float value, out TextMeshProUGUI valueText)
        {
            return AddSliderRow(card, font, sprite, label, topY, min, max, value, true, out valueText);
        }

        private static Slider AddSliderRow(Transform card, TMP_FontAsset font, Sprite sprite, string label, float topY, float min, float max, float value, bool showValue, out TextMeshProUGUI valueText)
        {
            RectTransform row = UiRect("Row_" + label, card);
            Place(row, Anchor(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -topY), new Vector2(764f, 152f));

            TextMeshProUGUI caption = AddText("Label", row, font, label, 30f, TextMain, TextAlignmentOptions.Left, true);
            Place(caption.rectTransform, Anchor(0f, 1f), new Vector2(0f, 1f), new Vector2(0f, 0f), new Vector2(560f, 44f));

            valueText = null;
            if (showValue)
            {
                valueText = AddText("Value", row, font, value.ToString("0.00"), 30f, Cyan, TextAlignmentOptions.Right, true);
                Place(valueText.rectTransform, Anchor(1f, 1f), new Vector2(1f, 1f), new Vector2(0f, 0f), new Vector2(180f, 44f));
            }

            return CreateSlider("Slider", row, new Vector2(0f, 66f), new Vector2(764f, 48f), min, max, value, Cyan, sprite);
        }

        private static Toggle AddToggleRow(Transform card, TMP_FontAsset font, Sprite sprite, string label, float topY, bool initial)
        {
            RectTransform row = UiRect("Row_" + label, card);
            Place(row, Anchor(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -topY), new Vector2(764f, 96f));

            TextMeshProUGUI caption = AddText("Label", row, font, label, 30f, TextMain, TextAlignmentOptions.Left, true);
            Place(caption.rectTransform, Anchor(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(0f, 0f), new Vector2(600f, 60f));

            RectTransform toggleRect = UiRect("Toggle", row);
            Place(toggleRect, Anchor(1f, 0.5f), new Vector2(1f, 0.5f), new Vector2(0f, 0f), new Vector2(100f, 58f));

            Image background = toggleRect.gameObject.AddComponent<Image>();
            background.sprite = sprite;
            background.color = ToggleBg;
            background.type = Image.Type.Sliced;
            background.raycastTarget = true;

            Image checkmark = AddImage("Checkmark", toggleRect, sprite, Cyan, Image.Type.Simple, false);
            Place(checkmark.rectTransform, Anchor(1f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(-30f, 0f), new Vector2(38f, 38f));

            var toggle = toggleRect.gameObject.AddComponent<Toggle>();
            toggle.targetGraphic = background;
            toggle.graphic = checkmark;
            toggle.isOn = initial;
            toggle.toggleTransition = Toggle.ToggleTransition.None;
            toggle.navigation = new Navigation { mode = Navigation.Mode.None };
            ColorBlock colors = toggle.colors;
            colors.normalColor = Color.white;
            colors.highlightedColor = new Color(0.9f, 0.97f, 1f, 1f);
            colors.pressedColor = new Color(0.7f, 0.85f, 0.95f, 1f);
            colors.selectedColor = Color.white;
            colors.disabledColor = new Color(0.5f, 0.5f, 0.5f, 0.6f);
            colors.fadeDuration = 0.06f;
            toggle.colors = colors;
            return toggle;
        }

        private static Slider CreateSlider(string name, Transform parent, Vector2 topLeft, Vector2 size, float min, float max, float value, Color fillColor, Sprite sprite)
        {
            RectTransform root = UiRect(name, parent);
            Place(root, Anchor(0f, 1f), new Vector2(0f, 1f), new Vector2(topLeft.x, -topLeft.y), size);

            Image background = AddImage("Background", root, sprite, TrackBg, Image.Type.Sliced, true);
            background.rectTransform.anchorMin = new Vector2(0f, 0.5f);
            background.rectTransform.anchorMax = new Vector2(1f, 0.5f);
            background.rectTransform.pivot = new Vector2(0.5f, 0.5f);
            background.rectTransform.anchoredPosition = Vector2.zero;
            background.rectTransform.sizeDelta = new Vector2(-40f, 16f);

            RectTransform fillArea = UiRect("Fill Area", root);
            fillArea.anchorMin = new Vector2(0f, 0.5f);
            fillArea.anchorMax = new Vector2(1f, 0.5f);
            fillArea.pivot = new Vector2(0.5f, 0.5f);
            fillArea.anchoredPosition = Vector2.zero;
            fillArea.sizeDelta = new Vector2(-40f, 16f);

            Image fill = AddImage("Fill", fillArea, sprite, fillColor, Image.Type.Sliced, true);
            fill.rectTransform.anchorMin = Vector2.zero;
            fill.rectTransform.anchorMax = Vector2.one;
            fill.rectTransform.offsetMin = Vector2.zero;
            fill.rectTransform.offsetMax = Vector2.zero;

            RectTransform handleArea = UiRect("Handle Slide Area", root);
            handleArea.anchorMin = new Vector2(0f, 0.5f);
            handleArea.anchorMax = new Vector2(1f, 0.5f);
            handleArea.pivot = new Vector2(0.5f, 0.5f);
            handleArea.anchoredPosition = Vector2.zero;
            handleArea.sizeDelta = new Vector2(-40f, 40f);

            Image handle = AddImage("Handle", handleArea, sprite, TextMain, Image.Type.Simple, true);
            handle.rectTransform.anchorMin = new Vector2(0f, 0.5f);
            handle.rectTransform.anchorMax = new Vector2(0f, 0.5f);
            handle.rectTransform.pivot = new Vector2(0.5f, 0.5f);
            handle.rectTransform.sizeDelta = new Vector2(36f, 36f);
            handle.rectTransform.anchoredPosition = Vector2.zero;

            var slider = root.gameObject.AddComponent<Slider>();
            slider.fillRect = fill.rectTransform;
            slider.handleRect = handle.rectTransform;
            slider.targetGraphic = handle;
            slider.direction = Slider.Direction.LeftToRight;
            slider.minValue = min;
            slider.maxValue = max;
            slider.wholeNumbers = false;
            slider.navigation = new Navigation { mode = Navigation.Mode.None };
            ColorBlock colors = slider.colors;
            colors.normalColor = Color.white;
            colors.highlightedColor = new Color(1f, 1f, 1f, 1f);
            colors.pressedColor = new Color(0.75f, 0.92f, 1f, 1f);
            colors.selectedColor = Color.white;
            colors.disabledColor = new Color(0.5f, 0.5f, 0.5f, 0.6f);
            colors.fadeDuration = 0.06f;
            slider.colors = colors;
            slider.SetValueWithoutNotify(value);
            return slider;
        }

        // ------------------------------------------------------------------ primitives

        private static Vector2 Anchor(float x, float y)
        {
            return new Vector2(x, y);
        }

        private static GameObject CreateCanvas(string name)
        {
            var root = new GameObject(name, typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            var canvas = root.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.pixelPerfect = false;

            var scaler = root.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(RefW, RefH);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            scaler.matchWidthOrHeight = 0.5f;
            scaler.referencePixelsPerUnit = 100f;
            return root;
        }

        private static Transform CreateSafeArea(Transform canvas)
        {
            RectTransform safe = UiRect("SafeArea", canvas);
            Stretch(safe);
            safe.gameObject.AddComponent<SafeAreaFitter>();
            return safe;
        }

        private static GameObject CreateOverlay(string name, Transform parent, Sprite sprite, out RectTransform card)
        {
            RectTransform overlay = UiRect(name, parent);
            Stretch(overlay);

            Image dim = AddImage("Dim", overlay, null, DimColor, Image.Type.Simple, true);
            Stretch(dim.rectTransform);

            Image cardImage = AddImage("Card", overlay, sprite, PanelColor, Image.Type.Sliced, false);
            card = cardImage.rectTransform;
            return overlay.gameObject;
        }

        private static RectTransform UiRect(string name, Transform parent)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            var rect = (RectTransform)go.transform;
            rect.localScale = Vector3.one;
            rect.anchoredPosition3D = Vector3.zero;
            return rect;
        }

        private static RectTransform Place(RectTransform rect, Vector2 anchor, Vector2 pivot, Vector2 anchoredPosition, Vector2 sizeDelta)
        {
            rect.anchorMin = anchor;
            rect.anchorMax = anchor;
            rect.pivot = pivot;
            rect.anchoredPosition = anchoredPosition;
            rect.sizeDelta = sizeDelta;
            return rect;
        }

        private static RectTransform Place(RectTransform rect, Vector2 anchor, Vector2 pivot, Vector2 anchoredPosition, float width, float height)
        {
            return Place(rect, anchor, pivot, anchoredPosition, new Vector2(width, height));
        }

        private static RectTransform Stretch(RectTransform rect, float left = 0f, float bottom = 0f, float right = 0f, float top = 0f)
        {
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.offsetMin = new Vector2(left, bottom);
            rect.offsetMax = new Vector2(-right, -top);
            return rect;
        }

        private static Image AddImage(string name, Transform parent, Sprite sprite, Color color, Image.Type type, bool raycast)
        {
            RectTransform rect = UiRect(name, parent);
            var image = rect.gameObject.AddComponent<Image>();
            image.sprite = sprite;
            image.color = color;
            image.type = type;
            image.raycastTarget = raycast;
            return image;
        }

        private static TextMeshProUGUI AddText(string name, Transform parent, TMP_FontAsset font, string content, float fontSize, Color color, TextAlignmentOptions alignment, bool bold)
        {
            RectTransform rect = UiRect(name, parent);
            var text = rect.gameObject.AddComponent<TextMeshProUGUI>();
            text.font = font;
            text.fontSharedMaterial = font.material;
            text.fontSize = fontSize;
            text.color = color;
            text.alignment = alignment;
            text.text = content;
            text.raycastTarget = false;
            text.margin = Vector4.zero;
            if (bold)
            {
                text.fontStyle = FontStyles.Bold;
            }

            return text;
        }

        private static Button CreateButton(string name, Transform parent, Sprite sprite, TMP_FontAsset font, string label,
            Vector2 anchor, Vector2 pivot, Vector2 anchoredPosition, Vector2 size, Color background, Color textColor, float fontSize, Image.Type imageType)
        {
            RectTransform rect = UiRect(name, parent);
            Place(rect, anchor, pivot, anchoredPosition, size);
            var image = rect.gameObject.AddComponent<Image>();
            image.sprite = sprite;
            image.color = background;
            image.type = imageType;
            image.raycastTarget = true;

            var button = rect.gameObject.AddComponent<Button>();
            button.targetGraphic = image;
            button.transition = Selectable.Transition.ColorTint;
            ColorBlock colors = button.colors;
            colors.normalColor = Color.white;
            colors.highlightedColor = new Color(0.86f, 0.95f, 1f, 1f);
            colors.pressedColor = new Color(0.60f, 0.78f, 0.94f, 1f);
            colors.selectedColor = Color.white;
            colors.disabledColor = new Color(0.45f, 0.45f, 0.5f, 0.65f);
            colors.colorMultiplier = 1f;
            colors.fadeDuration = 0.08f;
            button.colors = colors;
            button.navigation = new Navigation { mode = Navigation.Mode.None };

            TextMeshProUGUI text = AddText("Label", rect, font, label, fontSize, textColor, TextAlignmentOptions.Center, true);
            Stretch(text.rectTransform, 12f, 6f, 12f, 6f);
            return button;
        }
    }
}
