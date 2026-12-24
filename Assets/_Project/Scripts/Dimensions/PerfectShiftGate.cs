using ShiftRun.Player;
using UnityEngine;

namespace ShiftRun.Dimensions
{
    /// <summary>Trigger volume marking a timing window where switching dimensions grants a Perfect Shift.</summary>
    [DisallowMultipleComponent]
    public sealed class PerfectShiftGate : MonoBehaviour
    {
        private bool _playerInside;
        private bool _consumed;
        private DimensionController _registeredWith;

        public bool IsPlayerInside => _playerInside;
        public bool Consumed => _consumed;

        private void Start()
        {
            if (DimensionController.Instance != null)
            {
                DimensionController.Instance.RegisterGate(this);
                _registeredWith = DimensionController.Instance;
            }
        }

        private void OnDestroy()
        {
            if (_registeredWith != null)
            {
                _registeredWith.UnregisterGate(this);
            }
        }

        public void Consume()
        {
            _consumed = true;
        }

        private void OnTriggerEnter(Collider other)
        {
            if (other.GetComponent<RunnerController>() != null)
            {
                _playerInside = true;
            }
        }

        private void OnTriggerExit(Collider other)
        {
            if (other.GetComponent<RunnerController>() != null)
            {
                _playerInside = false;
            }
        }
    }
}
