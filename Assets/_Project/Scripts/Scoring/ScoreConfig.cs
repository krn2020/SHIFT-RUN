using UnityEngine;

namespace ShiftRun.Scoring
{
    /// <summary>Balancing values for score, shards and the combo multiplier.</summary>
    [CreateAssetMenu(menuName = "Shift Run/Config/Score Config", fileName = "ScoreConfig")]
    public sealed class ScoreConfig : ScriptableObject
    {
        [SerializeField] private float pointsPerMeter = 1f;
        [SerializeField] private int shardScore = 25;
        [SerializeField] private int perfectShiftBonus = 100;
        [SerializeField] private float comboMultiplierStep = 0.1f;
        [SerializeField] private float maxMultiplier = 5f;
        [SerializeField] private int maxCombo = 40;
        [SerializeField] private float comboTimeout = 5f;

        public float PointsPerMeter => pointsPerMeter;
        public int ShardScore => shardScore;
        public int PerfectShiftBonus => perfectShiftBonus;
        public float ComboMultiplierStep => comboMultiplierStep;
        public float MaxMultiplier => maxMultiplier;
        public int MaxCombo => maxCombo;
        public float ComboTimeout => comboTimeout;

        public bool Validate(out string error)
        {
            if (pointsPerMeter < 0f || shardScore < 0 || perfectShiftBonus < 0)
            {
                error = "score rewards cannot be negative";
                return false;
            }

            if (comboMultiplierStep < 0f || maxMultiplier < 1f)
            {
                error = "combo values are invalid";
                return false;
            }

            if (maxCombo < 0 || comboTimeout <= 0f)
            {
                error = "maxCombo must be >= 0 and comboTimeout must be > 0";
                return false;
            }

            error = null;
            return true;
        }
    }
}
