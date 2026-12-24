using ShiftRun.Core;
using ShiftRun.Dimensions;
using ShiftRun.Input;
using ShiftRun.Player;
using ShiftRun.Scoring;
using ShiftRun.Track;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ShiftRun.UI
{
    /// <summary>
    /// In-run HUD: score, distance, shards, combo, dimension badge, SHIFT readiness, segment hint,
    /// countdown text, SHIFT flash and Pause/SHIFT buttons. Reads state; never owns gameplay rules.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class HUDController : MonoBehaviour
    {
        [Header("Scene references")]
        [SerializeField] private GameFlow gameFlow;
        [SerializeField] private RunnerController runner;
        [SerializeField] private ScoreManager scoreManager;
        [SerializeField] private DimensionController dimensionController;
        [SerializeField] private TrackDirector trackDirector;

        [Header("Text")]
        [SerializeField] private TextMeshProUGUI scoreText;
        [SerializeField] private TextMeshProUGUI distanceText;
        [SerializeField] private TextMeshProUGUI shardsText;
        [SerializeField] private TextMeshProUGUI comboText;
        [SerializeField] private TextMeshProUGUI dimensionText;
        [SerializeField] private TextMeshProUGUI shiftStateText;
        [SerializeField] private TextMeshProUGUI hintText;
        [SerializeField] private TextMeshProUGUI countdownText;

        [Header("Visuals")]
        [SerializeField] private Image dimensionBadge;
        [SerializeField] private Image shiftFlash;
        [SerializeField] private Color realityColor = new Color(0.22f, 0.86f, 1f, 1f);
        [SerializeField] private Color echoColor = new Color(0.82f, 0.36f, 1f, 1f);
        [SerializeField] private float flashDecayPerSecond = 2.6f;
        [SerializeField] private float hintDuration = 6.5f;
        [SerializeField] private float goTextDuration = 0.6f;

        [Header("Buttons")]
        [SerializeField] private Button pauseButton;
        [SerializeField] private Button shiftButton;
        [SerializeField] private PauseMenuController pauseMenu;

        private int _lastScore = int.MinValue;
        private int _lastDistance = int.MinValue;
        private int _lastShards = int.MinValue;
        private int _lastComboKey = -1;
        private int _lastCountdownNumber = -1;
        private float _comboShownMultiplier;
        private float _hintUntil;
        private float _flashAlpha;
        private float _goTextUntil;
        private bool _showingHint;
        private bool _showingCountdown;
        private bool _showingGo;
        private bool _showingCombo;
        private bool _subscribed;

        private void OnEnable()
        {
            GameEvents.CollectibleCollected += HandleCollectible;
            GameEvents.PerfectShift += HandlePerfectShift;
            GameFlow flow = ResolveFlow();
            if (flow != null)
            {
                flow.StateChanged += HandleStateChanged;
            }

            DimensionController dimensions = ResolveDimensions();
            if (dimensions != null)
            {
                dimensions.DimensionChanged += HandleDimensionChanged;
            }

            TrackDirector track = ResolveTrack();
            if (track != null)
            {
                track.SegmentEntered += HandleSegmentEntered;
            }

            _subscribed = true;
            WireButtons();
        }

        private void Start()
        {
            if (pauseMenu != null && gameFlow != null)
            {
                pauseMenu.Bind(gameFlow);
            }

            if (trackDirector != null && trackDirector.CurrentSegment != null)
            {
                HandleSegmentEntered(trackDirector.CurrentSegment, trackDirector.CurrentSegmentIndex);
            }

            RefreshDimensionVisuals(true);
            RefreshCountdown(true);
        }

        private void OnDisable()
        {
            GameEvents.CollectibleCollected -= HandleCollectible;
            GameEvents.PerfectShift -= HandlePerfectShift;
            if (_subscribed)
            {
                if (gameFlow != null) gameFlow.StateChanged -= HandleStateChanged;
                if (dimensionController != null) dimensionController.DimensionChanged -= HandleDimensionChanged;
                if (trackDirector != null) trackDirector.SegmentEntered -= HandleSegmentEntered;
            }

            _subscribed = false;
            UnwireButtons();
        }

        private void Update()
        {
            UpdateScoreTexts();
            UpdateCombo();
            UpdateShiftReadiness();
            UpdateCountdown();
            UpdateHint();
            UpdateFlash();
        }

        private void WireButtons()
        {
            if (pauseButton != null)
            {
                pauseButton.onClick.AddListener(HandlePausePressed);
            }

            if (shiftButton != null)
            {
                shiftButton.onClick.AddListener(HandleShiftPressed);
            }
        }

        private void UnwireButtons()
        {
            if (pauseButton != null)
            {
                pauseButton.onClick.RemoveListener(HandlePausePressed);
            }

            if (shiftButton != null)
            {
                shiftButton.onClick.RemoveListener(HandleShiftPressed);
            }
        }

        private void HandlePausePressed()
        {
            PlayClick();
            GameFlow flow = ResolveFlow();
            if (flow != null)
            {
                flow.PauseRun();
            }
        }

        private void HandleShiftPressed()
        {
            InputManager input = InputManager.Instance;
            if (input != null)
            {
                input.IssueCommand(RunnerCommand.Shift);
            }
        }

        private void HandleCollectible(int value)
        {
            _lastShards = int.MinValue;
            _lastComboKey = -1;
        }

        private void HandlePerfectShift(Vector3 position)
        {
            _flashAlpha = 1f;
            _lastComboKey = -1;
        }

        private void HandleDimensionChanged(DimensionId previous, DimensionId current)
        {
            _flashAlpha = Mathf.Max(_flashAlpha, 0.75f);
            _lastComboKey = -1;
            RefreshDimensionVisuals(false);
        }

        private void HandleStateChanged(GameState state)
        {
            if (state == GameState.Running)
            {
                _goTextUntil = Time.unscaledTime + goTextDuration;
            }

            if (state == GameState.GameOver || state == GameState.Paused)
            {
                _showingCountdown = false;
                if (countdownText != null)
                {
                    countdownText.gameObject.SetActive(false);
                }
            }
        }

        private void HandleSegmentEntered(TrackSegment segment, int index)
        {
            if (segment == null || segment.Definition == null)
            {
                return;
            }

            string hint = segment.Definition.Hint;
            if (string.IsNullOrWhiteSpace(hint))
            {
                _showingHint = false;
                if (hintText != null)
                {
                    hintText.gameObject.SetActive(false);
                }

                return;
            }

            if (hintText != null)
            {
                hintText.text = hint;
                hintText.gameObject.SetActive(true);
            }

            _hintUntil = Time.unscaledTime + hintDuration;
            _showingHint = true;
        }

        private void UpdateScoreTexts()
        {
            ScoreManager scoring = ResolveScore();
            if (scoreText != null)
            {
                int score = scoring != null ? scoring.Score : 0;
                if (score != _lastScore)
                {
                    _lastScore = score;
                    scoreText.SetText("{0}", score);
                }
            }

            if (distanceText != null)
            {
                float distance = scoring != null ? scoring.Distance : (runner != null ? runner.Distance : 0f);
                int meters = Mathf.FloorToInt(Mathf.Max(0f, distance));
                if (meters != _lastDistance)
                {
                    _lastDistance = meters;
                    distanceText.SetText("{0} М", meters);
                }
            }

            if (shardsText != null)
            {
                int shards = scoring != null ? scoring.Shards : 0;
                if (shards != _lastShards)
                {
                    _lastShards = shards;
                    shardsText.SetText("{0}", shards);
                }
            }
        }

        private void UpdateCombo()
        {
            if (comboText == null)
            {
                return;
            }

            ScoreManager scoring = ResolveScore();
            int combo = scoring != null ? scoring.Combo : 0;
            float multiplier = scoring != null ? scoring.Multiplier : 1f;
            if (combo <= 1)
            {
                if (_showingCombo)
                {
                    _showingCombo = false;
                    comboText.gameObject.SetActive(false);
                    _lastComboKey = -1;
                }

                return;
            }

            int key = Mathf.RoundToInt(multiplier * 10f) * 1000 + Mathf.Min(combo, 999);
            if (key == _lastComboKey && _showingCombo)
            {
                return;
            }

            _lastComboKey = key;
            _comboShownMultiplier = multiplier;
            if (!_showingCombo)
            {
                _showingCombo = true;
                comboText.gameObject.SetActive(true);
            }

            comboText.text = string.Concat("x", _comboShownMultiplier.ToString("0.0"), "  КОМБО ", combo.ToString());
        }

        private void UpdateShiftReadiness()
        {
            if (shiftStateText == null)
            {
                return;
            }

            DimensionController dimensions = ResolveDimensions();
            float cooldown = dimensions != null ? dimensions.CooldownRemaining : 0f;
            bool active = dimensions != null && gameFlow != null && gameFlow.State == GameState.Running;
            if (!active)
            {
                shiftStateText.text = "SHIFT";
                if (shiftButton != null)
                {
                    shiftButton.interactable = false;
                }

                return;
            }

            if (cooldown > 0.01f)
            {
                shiftStateText.text = string.Concat("SHIFT ", cooldown.ToString("0.0"), "с");
                if (shiftButton != null)
                {
                    shiftButton.interactable = false;
                }
            }
            else
            {
                shiftStateText.text = "SHIFT ГОТОВ";
                if (shiftButton != null)
                {
                    shiftButton.interactable = true;
                }
            }
        }

        private void RefreshCountdown(bool force)
        {
            if (!force)
            {
                UpdateCountdown();
                return;
            }

            _showingCountdown = false;
            _showingGo = false;
            _lastCountdownNumber = -1;
            if (countdownText != null)
            {
                countdownText.gameObject.SetActive(false);
            }

            UpdateCountdown();
        }

        private void UpdateCountdown()
        {
            GameFlow flow = ResolveFlow();
            if (flow == null)
            {
                return;
            }

            if (flow.State == GameState.Countdown && countdownText != null)
            {
                float duration = Mathf.Max(0.01f, flow.CountdownDuration);
                float step = duration / 3f;
                int number = Mathf.Clamp(Mathf.CeilToInt(flow.CountdownRemaining / step), 1, 3);
                if (!_showingCountdown || number != _lastCountdownNumber)
                {
                    _showingCountdown = true;
                    _showingGo = false;
                    _lastCountdownNumber = number;
                    countdownText.gameObject.SetActive(true);
                    countdownText.SetText("{0}", number);
                    PlaySfx(SfxId.CountdownTick);
                }

                return;
            }

            if (flow.State == GameState.Running && countdownText != null)
            {
                if (Time.unscaledTime < _goTextUntil)
                {
                    if (!_showingGo)
                    {
                        _showingCountdown = false;
                        _showingGo = true;
                        _lastCountdownNumber = -1;
                        countdownText.gameObject.SetActive(true);
                        countdownText.text = "GO!";
                    }
                }
                else if (_showingGo || _showingCountdown)
                {
                    _showingGo = false;
                    _showingCountdown = false;
                    countdownText.gameObject.SetActive(false);
                }

                return;
            }

            if (_showingCountdown || _showingGo)
            {
                _showingGo = false;
                _showingCountdown = false;
                if (countdownText != null)
                {
                    countdownText.gameObject.SetActive(false);
                }
            }
        }

        private void UpdateHint()
        {
            if (!_showingHint || hintText == null)
            {
                return;
            }

            if (Time.unscaledTime >= _hintUntil)
            {
                _showingHint = false;
                hintText.gameObject.SetActive(false);
            }
        }

        private void UpdateFlash()
        {
            if (shiftFlash == null)
            {
                return;
            }

            if (_flashAlpha <= 0.001f)
            {
                if (shiftFlash.gameObject.activeSelf)
                {
                    shiftFlash.gameObject.SetActive(false);
                }

                return;
            }

            _flashAlpha = Mathf.Max(0f, _flashAlpha - flashDecayPerSecond * Time.unscaledDeltaTime);
            if (!shiftFlash.gameObject.activeSelf)
            {
                shiftFlash.gameObject.SetActive(true);
            }

            Color color = shiftFlash.color;
            color.a = _flashAlpha * 0.55f;
            shiftFlash.color = color;
        }

        private void RefreshDimensionVisuals(bool force)
        {
            DimensionController dimensions = ResolveDimensions();
            if (dimensions == null)
            {
                return;
            }

            bool echo = dimensions.CurrentDimension == DimensionId.Echo;
            Color tint = echo ? echoColor : realityColor;
            if (dimensionBadge != null)
            {
                dimensionBadge.color = tint;
                // Shape differentiates the layers as well: square = Reality, diamond = Echo.
                dimensionBadge.rectTransform.localRotation = echo ? Quaternion.Euler(0f, 0f, 45f) : Quaternion.identity;
            }

            if (shiftFlash != null)
            {
                shiftFlash.color = new Color(tint.r, tint.g, tint.b, shiftFlash.color.a);
            }

            if (dimensionText != null)
            {
                dimensionText.text = echo ? "ЭХО" : "ЯВЬ";
                dimensionText.color = tint;
            }
        }

        private GameFlow ResolveFlow()
        {
            if (gameFlow == null)
            {
                gameFlow = GameFlow.Instance;
            }

            return gameFlow;
        }

        private ScoreManager ResolveScore()
        {
            return scoreManager;
        }

        private DimensionController ResolveDimensions()
        {
            if (dimensionController == null)
            {
                dimensionController = DimensionController.Instance;
            }

            return dimensionController;
        }

        private TrackDirector ResolveTrack()
        {
            if (trackDirector == null)
            {
                trackDirector = TrackDirector.Instance;
            }

            return trackDirector;
        }

        private static void PlayClick()
        {
            PlaySfx(SfxId.UiClick);
        }

        private static void PlaySfx(SfxId id)
        {
            if (GameServices.Instance != null)
            {
                GameServices.Instance.Audio.PlaySfx(id);
            }
        }
    }
}
