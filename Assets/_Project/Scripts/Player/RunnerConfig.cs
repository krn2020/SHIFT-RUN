using UnityEngine;

namespace ShiftRun.Player
{
    /// <summary>Central tuning for runner movement. No magic numbers in runner code.</summary>
    [CreateAssetMenu(menuName = "Shift Run/Config/Runner Config", fileName = "RunnerConfig")]
    public sealed class RunnerConfig : ScriptableObject
    {
        [Header("Forward motion")]
        [SerializeField] private float forwardSpeed = 10f;
        [SerializeField] private float maxForwardSpeed = 16f;
        [SerializeField] private float speedIncreasePerSecond = 0f;

        [Header("Lanes")]
        [SerializeField] private float[] laneX = { -2f, 0f, 2f };
        [SerializeField, Range(0, 2)] private int startingLane = 1;
        [SerializeField] private float laneChangeDuration = 0.16f;

        [Header("Jump")]
        [SerializeField] private float jumpHeight = 1.9f;
        [SerializeField] private float gravity = -38f;

        [Header("Slide")]
        [SerializeField] private float slideDuration = 0.75f;
        [SerializeField] private float standingHeight = 2f;
        [SerializeField] private float slideHeight = 0.85f;

        [Header("Body")]
        [SerializeField] private float bodyRadius = 0.34f;
        [SerializeField] private float fallDeathY = -5f;

        [Header("Rail grind")]
        [SerializeField] private float grindSnapSpeed = 12f;

        public float ForwardSpeed => forwardSpeed;
        public float MaxForwardSpeed => maxForwardSpeed;
        public float SpeedIncreasePerSecond => speedIncreasePerSecond;
        public int StartingLane => startingLane;
        public float LaneChangeDuration => laneChangeDuration;
        public float JumpHeight => jumpHeight;
        public float Gravity => gravity;
        public float SlideDuration => slideDuration;
        public float StandingHeight => standingHeight;
        public float SlideHeight => slideHeight;
        public float BodyRadius => bodyRadius;
        public float FallDeathY => fallDeathY;
        public float GrindSnapSpeed => grindSnapSpeed;

        public int LaneCount => laneX != null ? laneX.Length : 0;

        /// <summary>World X coordinate of a lane; out-of-range indices are clamped to the outer lane.</summary>
        public float GetLaneX(int laneIndex)
        {
            if (laneX == null || laneX.Length == 0)
            {
                return 0f;
            }

            return laneX[Mathf.Clamp(laneIndex, 0, laneX.Length - 1)];
        }

        public float LaneChangeSpeed
        {
            get
            {
                if (laneX == null || laneX.Length < 2)
                {
                    return 12f;
                }

                float spacing = Mathf.Abs(laneX[1] - laneX[0]);
                return spacing / Mathf.Max(0.01f, laneChangeDuration);
            }
        }

        public float LaneSpacing
        {
            get
            {
                if (laneX == null || laneX.Length < 2)
                {
                    return 2f;
                }

                return Mathf.Max(0.1f, Mathf.Abs(laneX[1] - laneX[0]));
            }
        }

        public bool Validate(out string error)
        {
            if (laneX == null || laneX.Length < 2)
            {
                error = "laneX must contain at least 2 lanes";
                return false;
            }

            for (int i = 1; i < laneX.Length; i++)
            {
                if (laneX[i] <= laneX[i - 1])
                {
                    error = "laneX must be strictly increasing";
                    return false;
                }
            }

            if (startingLane < 0 || startingLane >= laneX.Length)
            {
                error = "startingLane is out of range";
                return false;
            }

            if (forwardSpeed <= 0f || maxForwardSpeed < forwardSpeed)
            {
                error = "forwardSpeed must be > 0 and maxForwardSpeed >= forwardSpeed";
                return false;
            }

            if (laneChangeDuration <= 0f)
            {
                error = "laneChangeDuration must be > 0";
                return false;
            }

            if (jumpHeight <= 0f || gravity >= 0f)
            {
                error = "jumpHeight must be > 0 and gravity must be negative";
                return false;
            }

            if (standingHeight <= 0f || slideHeight <= 0f || slideHeight >= standingHeight)
            {
                error = "slideHeight must be > 0 and lower than standingHeight";
                return false;
            }

            if (bodyRadius <= 0f || bodyRadius >= (laneX[1] - laneX[0]) * 0.5f)
            {
                error = "bodyRadius is invalid for the configured lanes";
                return false;
            }

            if (fallDeathY >= 0f)
            {
                error = "fallDeathY must be negative";
                return false;
            }

            error = null;
            return true;
        }
    }
}
