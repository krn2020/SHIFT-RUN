using UnityEngine;

namespace ShiftRun.Input
{
    /// <summary>
    /// Pure tilt math for the balance section. Converts device attitude or gravity readings to a
    /// roll angle in degrees (positive = top of the device tilted to the right, i.e. steer right)
    /// and normalises that angle into the -1..1 balance input.
    /// </summary>
    public static class TiltBalanceMath
    {
        public const float QuaternionEpsilon = 1e-6f;
        public const float MinPlanarMagnitude = 0.05f;

        /// <summary>True when the quaternion is finite and non-degenerate.</summary>
        public static bool IsValidQuaternion(Quaternion value)
        {
            if (float.IsNaN(value.x) || float.IsNaN(value.y) || float.IsNaN(value.z) || float.IsNaN(value.w) ||
                float.IsInfinity(value.x) || float.IsInfinity(value.y) || float.IsInfinity(value.z) || float.IsInfinity(value.w))
            {
                return false;
            }

            float magnitudeSquared = value.x * value.x + value.y * value.y + value.z * value.z + value.w * value.w;
            return magnitudeSquared > QuaternionEpsilon;
        }

        /// <summary>
        /// Roll in degrees relative to <paramref name="neutral"/> based on two device attitude
        /// quaternions. Positive degrees mean the top of the device moved to the right.
        /// </summary>
        public static bool TryRollDegreesFromAttitude(Quaternion neutral, Quaternion current, out float rollDegrees)
        {
            rollDegrees = 0f;
            if (!IsValidQuaternion(neutral) || !IsValidQuaternion(current))
            {
                return false;
            }

            Quaternion normalizedNeutral = Quaternion.Normalize(neutral);
            Quaternion normalizedCurrent = Quaternion.Normalize(current);
            Quaternion relative = Quaternion.Inverse(normalizedNeutral) * normalizedCurrent;

            // Project the device's right axis into the neutral screen plane. Tilting the top of
            // the device to the right rotates the right axis downwards, so the angle is negated.
            Vector3 right = relative * Vector3.right;
            if (right.x * right.x + right.y * right.y < MinPlanarMagnitude * MinPlanarMagnitude)
            {
                return false;
            }

            rollDegrees = -Mathf.Atan2(right.y, right.x) * Mathf.Rad2Deg;
            return true;
        }

        /// <summary>
        /// Roll in degrees derived from an accelerometer reading that includes gravity. The
        /// Input System reports the gravity direction in device space (roughly (0,-1,0) while
        /// the device is held upright), so tilting the top right yields a positive angle.
        /// </summary>
        public static bool TryRollDegreesFromAcceleration(Vector3 acceleration, out float rollDegrees)
        {
            rollDegrees = 0f;
            if (float.IsNaN(acceleration.x) || float.IsNaN(acceleration.y) || float.IsNaN(acceleration.z) ||
                float.IsInfinity(acceleration.x) || float.IsInfinity(acceleration.y) || float.IsInfinity(acceleration.z))
            {
                return false;
            }

            // Gravity vector projected onto the screen plane (x right, y up). A device lying
            // flat has almost no planar projection and provides no reliable roll.
            float planarX = acceleration.x;
            float planarY = -acceleration.y;
            if (planarX * planarX + planarY * planarY < MinPlanarMagnitude * MinPlanarMagnitude)
            {
                return false;
            }

            rollDegrees = Mathf.Atan2(planarX, planarY) * Mathf.Rad2Deg;
            return true;
        }

        /// <summary>Shortest signed difference between two roll angles in degrees.</summary>
        public static float RelativeAngle(float neutralDegrees, float currentDegrees)
        {
            return Mathf.DeltaAngle(neutralDegrees, currentDegrees);
        }

        /// <summary>
        /// Applies dead zone, full-scale range, sensitivity multiplier and inversion to a tilt
        /// angle in degrees and clamps the result to -1..1.
        /// </summary>
        public static float NormalizeTilt(float tiltDegrees, float deadZoneDegrees, float fullScaleDegrees, float sensitivity, bool invert)
        {
            if (float.IsNaN(tiltDegrees) || float.IsInfinity(tiltDegrees))
            {
                return 0f;
            }

            float deadZone = Mathf.Max(0f, deadZoneDegrees);
            float fullScale = Mathf.Max(deadZone + 0.01f, fullScaleDegrees);
            float magnitude = Mathf.Abs(tiltDegrees);
            if (magnitude <= deadZone)
            {
                return 0f;
            }

            float normalized = Mathf.Clamp01((magnitude - deadZone) / (fullScale - deadZone));
            float sign = tiltDegrees >= 0f ? 1f : -1f;
            if (invert)
            {
                sign = -sign;
            }

            float value = sign * normalized * Mathf.Max(0f, sensitivity);
            return Mathf.Clamp(value, -1f, 1f);
        }
    }
}
