using System;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace ShiftRun.Core
{
    /// <summary>
    /// Owns the run state machine (Countdown -> Running -> Paused / GameOver) and scene transitions.
    /// Does not move the runner or resolve collisions directly.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class GameFlow : MonoBehaviour
    {
        public static GameFlow Instance { get; private set; }

        [SerializeField] private float countdownDuration = 1.4f;
        [SerializeField] private string gameplaySceneName = "NeonDistrict_Prototype";
        [SerializeField] private string mainMenuSceneName = "MainMenu";
        [SerializeField] private bool autoStartCountdown = true;

        private GameState _state = GameState.MainMenu;
        private GameState _stateBeforePause = GameState.Running;
        private float _countdownRemaining;
        private RunEndReason _endReason = RunEndReason.None;

        public GameState State => _state;
        public RunEndReason EndReason => _endReason;
        public float CountdownRemaining => _countdownRemaining;
        public float CountdownDuration => countdownDuration;

        public event Action<GameState> StateChanged;
        public event Action<RunEndReason> RunEnded;

        private void Awake()
        {
            Instance = this;
        }

        private void OnEnable()
        {
            GameEvents.RunnerKilled += HandleRunnerKilled;
        }

        private void OnDisable()
        {
            GameEvents.RunnerKilled -= HandleRunnerKilled;
            Time.timeScale = 1f;
        }

        private void OnDestroy()
        {
            if (Instance == this)
            {
                Instance = null;
            }
        }

        private void Start()
        {
            Time.timeScale = 1f;
            if (autoStartCountdown)
            {
                BeginCountdown();
            }
            else
            {
                SetState(GameState.MainMenu);
            }
        }

        private void Update()
        {
            if (_state != GameState.Countdown)
            {
                return;
            }

            _countdownRemaining -= Time.deltaTime;
            if (_countdownRemaining <= 0f)
            {
                _countdownRemaining = 0f;
                SetState(GameState.Running);
            }
        }

        private void OnApplicationFocus(bool hasFocus)
        {
            if (!hasFocus)
            {
                PauseRun();
            }
        }

        private void OnApplicationPause(bool pauseStatus)
        {
            if (pauseStatus)
            {
                PauseRun();
            }
        }

        public void BeginCountdown()
        {
            Time.timeScale = 1f;
            _countdownRemaining = Mathf.Max(0f, countdownDuration);
            _endReason = RunEndReason.None;
            SetState(GameState.Countdown);
        }

        public void PauseRun()
        {
            if (_state != GameState.Running && _state != GameState.Countdown)
            {
                return;
            }

            _stateBeforePause = _state;
            Time.timeScale = 0f;
            SetState(GameState.Paused);
        }

        public void ResumeRun()
        {
            if (_state != GameState.Paused)
            {
                return;
            }

            Time.timeScale = 1f;
            SetState(_stateBeforePause);
        }

        public void EndRun(RunEndReason reason)
        {
            if (_state != GameState.Running && _state != GameState.Countdown)
            {
                return;
            }

            _endReason = reason;
            Time.timeScale = 1f;
            SetState(GameState.GameOver);
            RunEnded?.Invoke(reason);
        }

        public void CompleteRun()
        {
            EndRun(RunEndReason.Completed);
        }

        public void RestartRun()
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene(gameplaySceneName);
        }

        public void ReturnToMenu()
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene(mainMenuSceneName);
        }

        private void HandleRunnerKilled(DeathCause cause)
        {
            if (_state != GameState.Running && _state != GameState.Countdown)
            {
                return;
            }

            EndRun(cause == DeathCause.Fell ? RunEndReason.Fell : RunEndReason.Collision);
        }

        private void SetState(GameState next)
        {
            if (_state == next)
            {
                return;
            }

            _state = next;
            StateChanged?.Invoke(next);
        }
    }
}
