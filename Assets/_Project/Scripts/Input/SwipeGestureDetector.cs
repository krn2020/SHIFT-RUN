using UnityEngine;

namespace ShiftRun.Input
{
    /// <summary>
    /// Pure swipe recogniser: one touch produces at most one command, short taps and slow drags are
    /// ignored. Independent from Unity input APIs so it can be covered by EditMode tests.
    /// </summary>
    public sealed class SwipeGestureDetector
    {
        private readonly float _minDistancePixels;
        private readonly float _maxDuration;

        private bool _tracking;
        private bool _consumed;
        private Vector2 _startPosition;
        private float _startTime;

        public SwipeGestureDetector(float minDistancePixels, float maxDuration)
        {
            _minDistancePixels = Mathf.Max(1f, minDistancePixels);
            _maxDuration = Mathf.Max(0.01f, maxDuration);
        }

        public static RunnerCommand? Classify(Vector2 delta, float duration, float minDistancePixels, float maxDuration)
        {
            if (duration < 0f || duration > maxDuration)
            {
                return null;
            }

            float absX = Mathf.Abs(delta.x);
            float absY = Mathf.Abs(delta.y);
            if (Mathf.Max(absX, absY) < minDistancePixels)
            {
                return null;
            }

            if (absX >= absY)
            {
                return delta.x < 0f ? RunnerCommand.MoveLaneLeft : RunnerCommand.MoveLaneRight;
            }

            return delta.y < 0f ? RunnerCommand.Slide : RunnerCommand.Jump;
        }

        public void PointerDown(Vector2 position, float time)
        {
            _tracking = true;
            _consumed = false;
            _startPosition = position;
            _startTime = time;
        }

        /// <summary>Call every frame while the pointer is pressed. Returns a command once per gesture.</summary>
        public RunnerCommand? PointerMove(Vector2 position, float time)
        {
            if (!_tracking || _consumed)
            {
                return null;
            }

            float elapsed = time - _startTime;
            if (elapsed > _maxDuration)
            {
                _tracking = false;
                return null;
            }

            RunnerCommand? command = Classify(position - _startPosition, elapsed, _minDistancePixels, _maxDuration);
            if (command.HasValue)
            {
                _consumed = true;
            }

            return command;
        }

        public void PointerUp()
        {
            _tracking = false;
            _consumed = false;
        }

        public void Cancel()
        {
            _tracking = false;
            _consumed = false;
        }
    }
}
