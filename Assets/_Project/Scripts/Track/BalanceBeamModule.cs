using ShiftRun.Player;
using UnityEngine;

namespace ShiftRun.Track
{
    /// <summary>
    /// Balance/gyro test module: entering the trigger starts the runner's balancing state on a
    /// narrow beam. Drift parameters are authored per module; input comes from gyro or touch fallback.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class BalanceBeamModule : MonoBehaviour
    {
        [SerializeField] private Transform beamEnd;
        [SerializeField] private float centerX = 0f;
        [SerializeField] private float maxOffset = 1.3f;
        [SerializeField] private float driftSpeed = 1.4f;
        [SerializeField] private float driftFrequency = 1f;
        [SerializeField] private float driftPhase = Mathf.PI;
        [SerializeField] private float correctionSpeed = 1.8f;

        private bool _used;
        private float _beamEndZ;

        public bool HasBeenUsed => _used;

        private void Start()
        {
            if (beamEnd != null)
            {
                _beamEndZ = beamEnd.position.z;
            }
        }

        private void OnTriggerEnter(Collider other)
        {
            if (_used || beamEnd == null)
            {
                return;
            }

            RunnerController runner = other.GetComponent<RunnerController>();
            if (runner == null)
            {
                return;
            }

            if (runner.BeginBalance(centerX, maxOffset, _beamEndZ, driftSpeed, driftFrequency, driftPhase, correctionSpeed))
            {
                _used = true;
            }
        }
    }
}
