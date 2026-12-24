using ShiftRun.Core;
using ShiftRun.Player;
using UnityEngine;

namespace ShiftRun.Track
{
    /// <summary>Trigger at the end of the Prototype Run; completes the run exactly once.</summary>
    [DisallowMultipleComponent]
    public sealed class FinishLine : MonoBehaviour
    {
        private bool _triggered;

        private void OnTriggerEnter(Collider other)
        {
            if (_triggered)
            {
                return;
            }

            if (other.GetComponent<RunnerController>() == null)
            {
                return;
            }

            _triggered = true;
            if (GameFlow.Instance != null)
            {
                GameFlow.Instance.CompleteRun();
            }
        }
    }
}
