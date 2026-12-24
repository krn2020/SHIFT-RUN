using ShiftRun.Player;
using UnityEngine;

namespace ShiftRun.Track
{
    /// <summary>
    /// Visual-only scripted pursuer drone for the Hunter segment. Flies behind the runner as pressure
    /// and never changes collisions or route logic.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class PursuerDrone : MonoBehaviour
    {
        [SerializeField] private RunnerController runner;
        [SerializeField] private TrackDirector trackDirector;
        [SerializeField] private Transform visualRoot;
        [SerializeField] private Vector3 followOffset = new Vector3(-1.55f, 1.35f, -3.6f);
        [SerializeField] private float bobAmplitude = 0.12f;
        [SerializeField] private float bobSpeed = 2.6f;
        [SerializeField] private float followSharpness = 6f;

        private bool _wasVisible;

        private void Start()
        {
            if (runner == null)
            {
                runner = RunnerController.Instance;
            }

            if (trackDirector == null)
            {
                trackDirector = TrackDirector.Instance;
            }

            if (visualRoot != null)
            {
                visualRoot.gameObject.SetActive(false);
            }
        }

        private void Update()
        {
            bool shouldShow = runner != null && trackDirector != null && runner.IsAlive &&
                              trackDirector.CurrentSegment != null &&
                              (trackDirector.CurrentSegment.Definition.Tags & SegmentTag.Pursuer) != 0;

            if (visualRoot != null && visualRoot.gameObject.activeSelf != shouldShow)
            {
                visualRoot.gameObject.SetActive(shouldShow);
            }

            if (!shouldShow)
            {
                _wasVisible = false;
                return;
            }

            Vector3 desired = runner.transform.position + followOffset;
            desired.y += Mathf.Sin(Time.time * bobSpeed) * bobAmplitude;
            if (!_wasVisible)
            {
                transform.position = desired;
                _wasVisible = true;
            }

            float t = 1f - Mathf.Exp(-followSharpness * Time.deltaTime);
            transform.position = Vector3.Lerp(transform.position, desired, t);
            Quaternion desiredRotation = Quaternion.Euler(4f, 14f + Mathf.Sin(Time.time * 1.7f) * 8f, Mathf.Sin(Time.time * 2.1f) * 6f);
            transform.rotation = Quaternion.Slerp(transform.rotation, desiredRotation, t);
        }
    }
}
