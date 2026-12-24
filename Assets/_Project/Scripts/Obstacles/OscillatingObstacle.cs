using UnityEngine;

namespace ShiftRun.Obstacles
{
    /// <summary>Moves an obstacle (e.g. a sliding cargo block) sideways across lanes in a sine pattern.</summary>
    [DisallowMultipleComponent]
    public sealed class OscillatingObstacle : MonoBehaviour
    {
        [SerializeField] private float amplitude = 2f;
        [SerializeField] private float speed = 1.25f;
        [SerializeField] private float phase = 0f;
        [SerializeField] private bool pauseWhenNotRunning = true;

        private Vector3 _baseLocalPosition;
        private bool _cached;

        private void Awake()
        {
            CacheBase();
        }

        private void Update()
        {
            if (!_cached)
            {
                CacheBase();
            }

            if (pauseWhenNotRunning && Core.GameFlow.Instance != null && Core.GameFlow.Instance.State != Core.GameState.Running)
            {
                return;
            }

            Vector3 position = _baseLocalPosition;
            position.x += Mathf.Sin(Time.time * speed + phase) * amplitude;
            transform.localPosition = position;
        }

        private void CacheBase()
        {
            _baseLocalPosition = transform.localPosition;
            _cached = true;
        }
    }
}
