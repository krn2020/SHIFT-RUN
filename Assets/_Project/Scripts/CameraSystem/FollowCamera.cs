using UnityEngine;

namespace ShiftRun.CameraSystem
{
    /// <summary>Third-person portrait follow camera with smoothing; no Cinemachine dependency for the MVP.</summary>
    [DisallowMultipleComponent]
    public sealed class FollowCamera : MonoBehaviour
    {
        [SerializeField] private Transform target;
        [SerializeField] private Vector3 offset = new Vector3(0f, 4.6f, -7.2f);
        [SerializeField] private Vector3 lookAtOffset = new Vector3(0f, 1.2f, 7.5f);
        [SerializeField] private float smoothTime = 0.12f;
        [SerializeField] private bool snapOnStart = true;

        private Vector3 _positionVelocity;
        private Vector3 _lookVelocity;
        private Vector3 _smoothedLookAt;

        private void Start()
        {
            if (snapOnStart)
            {
                Snap();
            }
        }

        public void Snap()
        {
            if (target == null)
            {
                return;
            }

            transform.position = target.position + offset;
            _smoothedLookAt = target.position + lookAtOffset;
            transform.rotation = Quaternion.LookRotation(_smoothedLookAt - transform.position, Vector3.up);
            _positionVelocity = Vector3.zero;
            _lookVelocity = Vector3.zero;
        }

        private void LateUpdate()
        {
            if (target == null)
            {
                return;
            }

            float dt = Time.deltaTime;
            if (dt <= 0f)
            {
                return;
            }

            Vector3 desiredPosition = target.position + offset;
            transform.position = Vector3.SmoothDamp(transform.position, desiredPosition, ref _positionVelocity, smoothTime, Mathf.Infinity, dt);

            Vector3 desiredLookAt = target.position + lookAtOffset;
            _smoothedLookAt = Vector3.SmoothDamp(_smoothedLookAt, desiredLookAt, ref _lookVelocity, smoothTime, Mathf.Infinity, dt);
            transform.rotation = Quaternion.LookRotation(_smoothedLookAt - transform.position, Vector3.up);
        }
    }
}
