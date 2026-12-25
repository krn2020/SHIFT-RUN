using UnityEngine;

namespace ShiftRun.CameraSystem
{
    /// <summary>
    /// Third-person portrait follow camera with smoothing; no Cinemachine dependency for the MVP.
    /// Horizontal and forward motion use <see cref="smoothTime"/>; vertical motion is damped more
    /// strongly so jump arcs and landings do not bob the whole frame.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class FollowCamera : MonoBehaviour
    {
        [SerializeField] private Transform target;
        [SerializeField] private Vector3 offset = new Vector3(0f, 4.9f, -7.6f);
        [SerializeField] private Vector3 lookAtOffset = new Vector3(0f, 1.1f, 8f);
        [SerializeField] private float smoothTime = 0.12f;
        [SerializeField] private float verticalSmoothTime = 0.38f;
        [SerializeField] private bool snapOnStart = true;

        private Vector3 _positionVelocity;
        private float _positionYVelocity;
        private Vector3 _lookVelocity;
        private float _lookYVelocity;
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
            _positionYVelocity = 0f;
            _lookVelocity = Vector3.zero;
            _lookYVelocity = 0f;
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

            float ySmoothTime = verticalSmoothTime > 0f ? verticalSmoothTime : smoothTime;
            Vector3 desiredPosition = target.position + offset;
            Vector3 desiredLookAt = target.position + lookAtOffset;

            Vector3 position = transform.position;
            var planarPositionTarget = new Vector3(desiredPosition.x, position.y, desiredPosition.z);
            position = Vector3.SmoothDamp(position, planarPositionTarget, ref _positionVelocity, smoothTime, Mathf.Infinity, dt);
            position.y = Mathf.SmoothDamp(transform.position.y, desiredPosition.y, ref _positionYVelocity, ySmoothTime, Mathf.Infinity, dt);
            transform.position = position;

            var planarLookTarget = new Vector3(desiredLookAt.x, _smoothedLookAt.y, desiredLookAt.z);
            _smoothedLookAt = Vector3.SmoothDamp(_smoothedLookAt, planarLookTarget, ref _lookVelocity, smoothTime, Mathf.Infinity, dt);
            _smoothedLookAt.y = Mathf.SmoothDamp(_smoothedLookAt.y, desiredLookAt.y, ref _lookYVelocity, ySmoothTime, Mathf.Infinity, dt);
            transform.rotation = Quaternion.LookRotation(_smoothedLookAt - transform.position, Vector3.up);
        }
    }
}
