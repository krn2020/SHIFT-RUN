using System;
using ShiftRun.Core;
using ShiftRun.Player;
using ShiftRun.Save;
using UnityEngine;

namespace ShiftRun.Scoring
{
    /// <summary>
    /// Feeds score events into <see cref="ScoreLedger"/>, persists best score/distance on run end
    /// and publishes the final result. Never touches UI directly.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class ScoreManager : MonoBehaviour
    {
        [SerializeField] private ScoreConfig config;
        [SerializeField] private RunnerController runner;
        [SerializeField] private GameFlow gameFlow;

        private ScoreLedger _ledger;
        private float _lastRunnerDistance;
        private bool _finalized;
        private bool _subscribedToFlow;
        private RunResult _lastResult;

        public ScoreConfig Config => config;
        public ScoreLedger Ledger => _ledger;
        public int Score => _ledger != null ? _ledger.Score : 0;
        public float Distance => _ledger != null ? _ledger.Distance : 0f;
        public int Shards => _ledger != null ? _ledger.Shards : 0;
        public int Combo => _ledger != null ? _ledger.Combo : 0;
        public float Multiplier => _ledger != null ? _ledger.Multiplier : 1f;
        public bool IsFinalized => _finalized;
        public RunResult LastResult => _lastResult;

        public event Action<RunResult> RunFinalized;

        private void Awake()
        {
            if (config == null)
            {
                Debug.LogError($"[ScoreManager] '{name}' has no ScoreConfig assigned.", this);
                return;
            }

            _ledger = new ScoreLedger(config);
        }

        private void OnEnable()
        {
            GameEvents.CollectibleCollected += HandleCollectible;
            GameEvents.PerfectShift += HandlePerfectShift;
            TrySubscribeFlow();
        }

        private void Start()
        {
            TrySubscribeFlow();
            if (runner != null)
            {
                _lastRunnerDistance = runner.Distance;
            }
        }

        private void OnDisable()
        {
            GameEvents.CollectibleCollected -= HandleCollectible;
            GameEvents.PerfectShift -= HandlePerfectShift;
            if (_subscribedToFlow && gameFlow != null)
            {
                gameFlow.RunEnded -= HandleRunEnded;
            }

            _subscribedToFlow = false;
        }

        private void TrySubscribeFlow()
        {
            if (_subscribedToFlow || gameFlow == null)
            {
                return;
            }

            gameFlow.RunEnded += HandleRunEnded;
            _subscribedToFlow = true;
        }

        private void Update()
        {
            if (_finalized || _ledger == null)
            {
                return;
            }

            if (gameFlow != null && gameFlow.State != GameState.Running)
            {
                return;
            }

            float dt = Time.deltaTime;
            if (dt <= 0f)
            {
                return;
            }

            float currentDistance = runner != null ? runner.Distance : 0f;
            float delta = Mathf.Max(0f, currentDistance - _lastRunnerDistance);
            _lastRunnerDistance = currentDistance;
            if (delta > 0f)
            {
                _ledger.AddDistance(delta);
            }

            _ledger.Tick(dt);
        }

        private void HandleCollectible(int value)
        {
            if (_finalized || _ledger == null)
            {
                return;
            }

            _ledger.AddCollectible(value);
        }

        private void HandlePerfectShift(Vector3 position)
        {
            if (_finalized || _ledger == null)
            {
                return;
            }

            _ledger.AddPerfectShift();
        }

        private void HandleRunEnded(RunEndReason reason)
        {
            if (_finalized || _ledger == null)
            {
                return;
            }

            float currentDistance = runner != null ? runner.Distance : 0f;
            float delta = Mathf.Max(0f, currentDistance - _lastRunnerDistance);
            if (delta > 0f)
            {
                _ledger.AddDistance(delta);
                _lastRunnerDistance = currentDistance;
            }

            _finalized = true;

            int score = _ledger.Score;
            float distance = _ledger.Distance;
            int shards = _ledger.Shards;

            ISaveService save = GameServices.Instance != null ? GameServices.Instance.Save : null;
            int previousBestScore = save != null ? save.GetInt(SaveKeys.BestScore, 0) : 0;
            float previousBestDistance = save != null ? save.GetFloat(SaveKeys.BestDistance, 0f) : 0f;

            bool newBestScore = score > previousBestScore;
            bool newBestDistance = distance > previousBestDistance + 0.01f;
            if (save != null && (newBestScore || newBestDistance))
            {
                if (newBestScore)
                {
                    save.SetInt(SaveKeys.BestScore, score);
                }

                if (newBestDistance)
                {
                    save.SetFloat(SaveKeys.BestDistance, distance);
                }

                save.Save();
            }

            _lastResult = new RunResult
            {
                Reason = reason,
                Score = score,
                Distance = distance,
                Shards = shards,
                BestScore = Mathf.Max(previousBestScore, score),
                BestDistance = Mathf.Max(previousBestDistance, distance),
                IsNewBestScore = newBestScore,
                IsNewBestDistance = newBestDistance
            };

            RunFinalized?.Invoke(_lastResult);
        }
    }
}
