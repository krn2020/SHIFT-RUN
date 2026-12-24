using System;
using UnityEngine;

namespace ShiftRun.Scoring
{
    /// <summary>
    /// Pure score/combo rules. No Unity scene dependencies, so it is covered by EditMode tests and
    /// reused by <see cref="ScoreManager"/>.
    /// </summary>
    public sealed class ScoreLedger
    {
        private readonly ScoreConfig _config;
        private float _scoreExact;
        private float _comboTimer;
        private int _combo;
        private int _shards;

        public ScoreLedger(ScoreConfig config)
        {
            _config = config ?? throw new ArgumentNullException(nameof(config));
        }

        public int Score => Mathf.FloorToInt(_scoreExact + 0.0001f);
        public float Distance { get; private set; }
        public int Shards => _shards;
        public int Combo => _combo;
        public float ComboTimeRemaining => _comboTimer;

        public float Multiplier => Mathf.Min(_config.MaxMultiplier, 1f + _combo * _config.ComboMultiplierStep);

        public void Reset()
        {
            _scoreExact = 0f;
            Distance = 0f;
            _shards = 0;
            _combo = 0;
            _comboTimer = 0f;
        }

        public void AddDistance(float meters)
        {
            if (meters <= 0f)
            {
                return;
            }

            Distance += meters;
            _scoreExact += meters * _config.PointsPerMeter * Multiplier;
        }

        public void AddCollectible(int value)
        {
            int count = Mathf.Max(1, value);
            _shards += count;
            _scoreExact += _config.ShardScore * count * Multiplier;
            PushCombo();
        }

        public void AddPerfectShift()
        {
            _scoreExact += _config.PerfectShiftBonus * Multiplier;
            PushCombo();
        }

        public void Tick(float deltaTime)
        {
            if (deltaTime <= 0f || _combo <= 0)
            {
                return;
            }

            _comboTimer -= deltaTime;
            if (_comboTimer <= 0f)
            {
                _combo = 0;
                _comboTimer = 0f;
            }
        }

        public ScoreSnapshot Snapshot()
        {
            return new ScoreSnapshot
            {
                Score = Score,
                Distance = Distance,
                Shards = _shards,
                Combo = _combo,
                Multiplier = Multiplier
            };
        }

        private void PushCombo()
        {
            _combo = Mathf.Min(_config.MaxCombo, _combo + 1);
            _comboTimer = _config.ComboTimeout;
        }
    }
}
