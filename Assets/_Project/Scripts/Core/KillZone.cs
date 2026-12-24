using ShiftRun.Player;
using UnityEngine;

namespace ShiftRun.Core
{
    /// <summary>Large trigger below the track: entering it kills the runner as a fall.</summary>
    [DisallowMultipleComponent]
    public sealed class KillZone : MonoBehaviour
    {
        private void OnTriggerEnter(Collider other)
        {
            RunnerController runner = other.GetComponent<RunnerController>();
            if (runner != null)
            {
                runner.Kill(DeathCause.Fell);
            }
        }
    }
}
