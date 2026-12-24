using ShiftRun.Core;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace ShiftRun.UI
{
    /// <summary>
    /// Pause overlay. Shown whenever <see cref="GameFlow"/> is in the Paused state (including
    /// automatic pause on focus loss). Also handles Escape on desktop for quick testing.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class PauseMenuController : MonoBehaviour
    {
        [SerializeField] private GameObject panelRoot;
        [SerializeField] private Button resumeButton;
        [SerializeField] private Button restartButton;
        [SerializeField] private Button menuButton;
        [SerializeField] private Button settingsButton;
        [SerializeField] private SettingsPanel settingsPanel;

        private GameFlow _flow;
        private bool _wired;

        public bool IsOpen => panelRoot != null && panelRoot.activeSelf;

        /// <summary>Lets the HUD hand over its scene's GameFlow reference at runtime.</summary>
        public void Bind(GameFlow flow)
        {
            if (flow == null || _flow == flow)
            {
                return;
            }

            if (_flow != null)
            {
                _flow.StateChanged -= HandleStateChanged;
            }

            _flow = flow;
            _flow.StateChanged += HandleStateChanged;
            HandleStateChanged(_flow.State);
        }

        private void Awake()
        {
            Wire();
            if (panelRoot != null)
            {
                panelRoot.SetActive(false);
            }
        }

        private void OnEnable()
        {
            if (_flow == null && GameFlow.Instance != null)
            {
                Bind(GameFlow.Instance);
            }
        }

        private void Start()
        {
            if (_flow == null && GameFlow.Instance != null)
            {
                Bind(GameFlow.Instance);
            }
        }

        private void OnDisable()
        {
            if (_flow != null)
            {
                _flow.StateChanged -= HandleStateChanged;
            }
        }

        private void OnDestroy()
        {
            if (!_wired)
            {
                return;
            }

            resumeButton.onClick.RemoveListener(HandleResume);
            restartButton.onClick.RemoveListener(HandleRestart);
            menuButton.onClick.RemoveListener(HandleMenu);
            settingsButton.onClick.RemoveListener(HandleSettings);
        }

        private void Update()
        {
            Keyboard keyboard = Keyboard.current;
            if (keyboard == null || !keyboard.escapeKey.wasPressedThisFrame)
            {
                return;
            }

            GameFlow flow = _flow != null ? _flow : GameFlow.Instance;
            if (flow == null)
            {
                return;
            }

            if (flow.State == GameState.Running || flow.State == GameState.Countdown)
            {
                flow.PauseRun();
            }
            else if (flow.State == GameState.Paused)
            {
                if (settingsPanel != null && settingsPanel.IsOpen)
                {
                    settingsPanel.Close();
                }
                else
                {
                    flow.ResumeRun();
                }
            }
        }

        private void Wire()
        {
            if (_wired || panelRoot == null || resumeButton == null || restartButton == null ||
                menuButton == null || settingsButton == null)
            {
                return;
            }

            _wired = true;
            resumeButton.onClick.AddListener(HandleResume);
            restartButton.onClick.AddListener(HandleRestart);
            menuButton.onClick.AddListener(HandleMenu);
            settingsButton.onClick.AddListener(HandleSettings);
        }

        private void HandleStateChanged(GameState state)
        {
            if (panelRoot == null)
            {
                return;
            }

            bool show = state == GameState.Paused;
            if (panelRoot.activeSelf == show)
            {
                return;
            }

            panelRoot.SetActive(show);
            if (show && settingsPanel != null && settingsPanel.IsOpen)
            {
                settingsPanel.Close();
            }
        }

        private void HandleResume()
        {
            PlayClick();
            GameFlow flow = _flow != null ? _flow : GameFlow.Instance;
            if (flow != null)
            {
                flow.ResumeRun();
            }
        }

        private void HandleRestart()
        {
            PlayClick();
            GameFlow flow = _flow != null ? _flow : GameFlow.Instance;
            if (flow != null)
            {
                flow.RestartRun();
            }
        }

        private void HandleMenu()
        {
            PlayClick();
            GameFlow flow = _flow != null ? _flow : GameFlow.Instance;
            if (flow != null)
            {
                flow.ReturnToMenu();
            }
        }

        private void HandleSettings()
        {
            PlayClick();
            if (settingsPanel != null)
            {
                settingsPanel.Open();
            }
        }

        private static void PlayClick()
        {
            if (GameServices.Instance != null)
            {
                GameServices.Instance.Audio.PlaySfx(SfxId.UiClick);
            }
        }
    }
}
