using UnityEngine;

namespace ShiftRun.Scoring
{
    /// <summary>Immutable view of the current run score values.</summary>
    public struct ScoreSnapshot
    {
        public int Score;
        public float Distance;
        public int Shards;
        public int Combo;
        public float Multiplier;
    }

    /// <summary>Final result of a finished run, including record comparison.</summary>
    public struct RunResult
    {
        public Core.RunEndReason Reason;
        public int Score;
        public float Distance;
        public int Shards;
        public int BestScore;
        public float BestDistance;
        public bool IsNewBestScore;
        public bool IsNewBestDistance;
    }
}
