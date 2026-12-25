using UnityEngine;

namespace ShiftRun.Input
{
    /// <summary>Gesture and tilt-balance tuning for <see cref="InputManager"/>.</summary>
    [CreateAssetMenu(menuName = "Shift Run/Config/Input Config", fileName = "InputConfig")]
    public sealed class InputConfig : ScriptableObject
    {
        [Header("Swipe recognition")]
        [SerializeField] private float swipeMinDistancePixels = 72f;
        [SerializeField] private float referenceDpi = 160f;
        [SerializeField] private float swipeMaxDuration = 0.7f;

        [Header("Gyroscope balance (tilt degrees)")]
        [SerializeField, Range(0f, 30f)] private float gyroDeadZoneDegrees = 4f;
        [SerializeField, Range(5f, 90f)] private float gyroFullScaleDegrees = 30f;
        [SerializeField, Range(0.1f, 3f)] private float gyroSensitivityScale = 1f;

        public float SwipeMinDistancePixels => swipeMinDistancePixels;
        public float ReferenceDpi => referenceDpi;
        public float SwipeMaxDuration => swipeMaxDuration;
        public float GyroDeadZoneDegrees => gyroDeadZoneDegrees;
        public float GyroFullScaleDegrees => gyroFullScaleDegrees;
        public float GyroSensitivityScale => gyroSensitivityScale;

        public bool Validate(out string error)
        {
            if (swipeMinDistancePixels <= 0f)
            {
                error = "swipeMinDistancePixels must be > 0";
                return false;
            }

            if (swipeMaxDuration <= 0f)
            {
                error = "swipeMaxDuration must be > 0";
                return false;
            }

            if (referenceDpi <= 0f)
            {
                error = "referenceDpi must be > 0";
                return false;
            }

            if (gyroDeadZoneDegrees < 0f)
            {
                error = "gyroDeadZoneDegrees must be >= 0";
                return false;
            }

            if (gyroFullScaleDegrees <= gyroDeadZoneDegrees)
            {
                error = "gyroFullScaleDegrees must be greater than gyroDeadZoneDegrees";
                return false;
            }

            error = null;
            return true;
        }
    }
}
