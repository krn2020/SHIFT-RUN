using UnityEngine;

namespace ShiftRun.Player
{
    /// <summary>Lightweight placeholder feedback: leans into lane changes, squashes on slide and grind.</summary>
    public sealed class RunnerVisualController : MonoBehaviour
    {
        [SerializeField] private RunnerController runner;
        [SerializeField] private Transform visualRoot;
        [SerializeField] private float leanAngle = 16f;
        [SerializeField] private float slidePitch = 16f;
        [SerializeField] private float response = 14f;

        private void Awake()
        {
            if (runner == null)
            {
                runner = GetComponent<RunnerController>();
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

            switch (runner.State)
            {
                case RunnerController.RunnerState.Sliding:
                    targetScale = new Vector3(1.12f, 0.55f, 1.12f);
                    targetPitch = slidePitch;
                    break;
                case RunnerController.RunnerState.Jumping:
                    targetScale = new Vector3(0.94f, 1.08f, 0.94f);
                    targetPitch = -6f;
                    break;
                case RunnerController.RunnerState.Grinding:
                    targetScale = new Vector3(0.88f, 1.06f, 0.96f);
                    targetPitch = 8f;
                    break;
                case RunnerController.RunnerState.Balancing:
                    targetRoll = -runner.BalanceInputApplied * 20f;
                    targetPitch = 4f;
                    break;
                default:
                    float delta = (runner.TargetLaneX - runner.CurrentX) / runner.Config.LaneSpacing;
                    targetRoll = -Mathf.Clamp(delta, -1f, 1f) * leanAngle;
                    break;
            }

            float blend = 1f - Mathf.Exp(-response * dt);
            visualRoot.localRotation = Quaternion.Slerp(visualRoot.localRotation, Quaternion.Euler(targetPitch, 0f, targetRoll), blend);
            visualRoot.localScale = Vector3.Lerp(visualRoot.localScale, targetScale, blend);
        }
    }
}
