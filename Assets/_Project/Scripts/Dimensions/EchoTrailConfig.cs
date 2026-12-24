using UnityEngine;

namespace ShiftRun.Dimensions
{
    /// <summary>Tuning for temporary Echo Trail routes.</summary>
    [CreateAssetMenu(menuName = "Shift Run/Config/Echo Trail Config", fileName = "EchoTrailConfig")]
    public sealed class EchoTrailConfig : ScriptableObject
    {
        [SerializeField] private float trailDuration = 9f;
        [SerializeField] private float warningDuration = 1.5f;
        [SerializeField] private float blinkHz = 7f;

        public float TrailDuration => trailDuration;
        public float WarningDuration => warningDuration;
        public float BlinkHz => blinkHz;

        public bool Validate(out string error)
        {
            if (trailDuration <= 0f)
            {
                error = "trailDuration must be > 0";
                return false;
            }

            if (warningDuration < 0f || warningDuration >= trailDuration)
            {
                error = "warningDuration must be >= 0 and shorter than trailDuration";
                return false;
            }

            if (blinkHz <= 0f)
            {
                error = "blinkHz must be > 0";
                return false;
            }

            error = null;
            return true;
        }
    }
}
