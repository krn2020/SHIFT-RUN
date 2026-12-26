using UnityEngine;

namespace ShiftRun.Player
{
    /// <summary>
    /// Lightweight procedural runner feedback: leans into lane changes, pitches on slide,
    /// tucks in jump/grind and drives arm/leg swing plus a subtle stride bob while running.
    /// All limb pivots are optional serialized references; missing ones are safely ignored.
    /// </summary>
    public sealed class RunnerVisualController : MonoBehaviour
    {
        [SerializeField] private RunnerController runner;
        [SerializeField] private Transform visualRoot;
        [SerializeField] private float leanAngle = 16f;
        [SerializeField] private float slidePitch = 16f;
        [SerializeField] private float response = 14f;

        [Header("Stride animation (optional)")]
        [SerializeField] private Transform bodyRoot;
        [SerializeField] private Transform armLeftPivot;
        [SerializeField] private Transform armRightPivot;
        [SerializeField] private Transform legLeftPivot;
        [SerializeField] private Transform legRightPivot;
        [SerializeField] private Transform scarf;
        [SerializeField] private float strideSpeed = 10.5f;
        [SerializeField] private float swingAngle = 32f;
        [SerializeField] private float bobAmplitude = 0.045f;
        [SerializeField] private float scarfSway = 16f;

        private Quaternion _armLeftBase;
        private Quaternion _armRightBase;
        private Quaternion _legLeftBase;
        private Quaternion _legRightBase;
        private Quaternion _scarfBase;
        private Vector3 _bodyBasePosition;
        private bool _strideCached;

        private void Awake()
        {
            if (runner == null)
            {
                runner = GetComponent<RunnerController>();
            }

            CacheStridePivots();
        }

        private void CacheStridePivots()
        {
            if (_strideCached)
            {
                return;
            }

            _strideCached = true;
            if (bodyRoot != null)
            {
                _bodyBasePosition = bodyRoot.localPosition;
            }

            if (armLeftPivot != null)
            {
                _armLeftBase = armLeftPivot.localRotation;
            }

            if (armRightPivot != null)
            {
                _armRightBase = armRightPivot.localRotation;
            }

            if (legLeftPivot != null)
            {
                _legLeftBase = legLeftPivot.localRotation;
            }

            if (legRightPivot != null)
            {
                _legRightBase = legRightPivot.localRotation;
            }

            if (scarf != null)
            {
                _scarfBase = scarf.localRotation;
            }
        }

        private void LateUpdate()
        {
            if (runner == null || visualRoot == null || runner.Config == null)
            {
                return;
            }

            float dt = Time.deltaTime;
            if (dt <= 0f)
            {
                return;
            }

            Vector3 targetScale = Vector3.one;
            float targetPitch = 0f;
            float targetRoll = 0f;
            float swing = 0f;
            float phase = 0f;
            float bob = 0f;
            float scarfFlutter = 0f;

            switch (runner.State)
            {
                case RunnerController.RunnerState.Sliding:
                    targetScale = new Vector3(1.12f, 0.55f, 1.12f);
                    targetPitch = slidePitch;
                    swing = -24f;
                    break;
                case RunnerController.RunnerState.Jumping:
                    targetScale = new Vector3(0.94f, 1.08f, 0.94f);
                    targetPitch = -6f;
                    swing = 42f;
                    scarfFlutter = -18f;
                    break;
                case RunnerController.RunnerState.Grinding:
                    targetScale = new Vector3(0.88f, 1.06f, 0.96f);
                    targetPitch = 8f;
                    swing = 14f;
                    phase = Time.time * strideSpeed * 0.5f;
                    bob = Mathf.Sin(phase) * bobAmplitude * 0.5f;
                    scarfFlutter = 24f;
                    break;
                case RunnerController.RunnerState.Balancing:
                    targetRoll = -runner.BalanceInputApplied * 20f;
                    targetPitch = 4f;
                    phase = Time.time * strideSpeed * 0.55f;
                    swing = Mathf.Sin(phase) * swingAngle * 0.45f;
                    scarfFlutter = Mathf.Sin(phase) * scarfSway * 0.4f;
                    break;
                default:
                    float delta = (runner.TargetLaneX - runner.CurrentX) / runner.Config.LaneSpacing;
                    targetRoll = -Mathf.Clamp(delta, -1f, 1f) * leanAngle;
                    float speedFactor = Mathf.Clamp(runner.CurrentSpeed / Mathf.Max(0.01f, runner.Config.ForwardSpeed), 0.4f, 1.6f);
                    phase = Time.time * strideSpeed * speedFactor;
                    swing = Mathf.Sin(phase) * swingAngle;
                    bob = Mathf.Abs(Mathf.Sin(phase)) * bobAmplitude;
                    scarfFlutter = Mathf.Sin(phase * 2f) * scarfSway;
                    break;
            }

            float blend = 1f - Mathf.Exp(-response * dt);
            visualRoot.localRotation = Quaternion.Slerp(visualRoot.localRotation, Quaternion.Euler(targetPitch, 0f, targetRoll), blend);
            visualRoot.localScale = Vector3.Lerp(visualRoot.localScale, targetScale, blend);

            ApplyStride(swing, bob, scarfFlutter, dt, blend);
        }

        private void ApplyStride(float swing, float bob, float scarfFlutter, float dt, float blend)
        {
            if (!_strideCached)
            {
                CacheStridePivots();
            }

            if (bodyRoot != null)
            {
                bodyRoot.localPosition = Vector3.Lerp(bodyRoot.localPosition, _bodyBasePosition + Vector3.up * bob, blend);
            }

            float limbBlend = 1f - Mathf.Exp(-response * 1.4f * dt);
            if (armLeftPivot != null)
            {
                armLeftPivot.localRotation = Quaternion.Slerp(armLeftPivot.localRotation, _armLeftBase * Quaternion.Euler(swing, 0f, 0f), limbBlend);
            }

            if (armRightPivot != null)
            {
                armRightPivot.localRotation = Quaternion.Slerp(armRightPivot.localRotation, _armRightBase * Quaternion.Euler(-swing, 0f, 0f), limbBlend);
            }

            if (legLeftPivot != null)
            {
                legLeftPivot.localRotation = Quaternion.Slerp(legLeftPivot.localRotation, _legLeftBase * Quaternion.Euler(-swing * 0.85f, 0f, 0f), limbBlend);
            }

            if (legRightPivot != null)
            {
                legRightPivot.localRotation = Quaternion.Slerp(legRightPivot.localRotation, _legRightBase * Quaternion.Euler(swing * 0.85f, 0f, 0f), limbBlend);
            }

            if (scarf != null)
            {
                scarf.localRotation = Quaternion.Slerp(scarf.localRotation, _scarfBase * Quaternion.Euler(scarfFlutter, 0f, scarfFlutter * 0.25f), limbBlend);
            }
        }
    }
}
