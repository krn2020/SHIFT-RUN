using ShiftRun.Player;
using UnityEngine;

namespace ShiftRun.Track
{
    /// <summary>
    /// Rail-grind parkour module. Entering the entry trigger on the rail lane attaches the runner
    /// to the rail until its end; after that the module stays inactive for the run.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class ParkourRailModule : MonoBehaviour
    {
        [SerializeField] private Transform railStart;
        [SerializeField] private Transform railEnd;
        [SerializeField] private float railHeight = 1f;

        private bool _used;
        private float _railEndZ;

        public bool HasBeenUsed => _used;

        private void Start()
        {
            if (railEnd != null)
            {
                _railEndZ = railEnd.position.z;
            }
        }

        private void OnTriggerEnter(Collider other)
        {
            if (_used || railStart == null || railEnd == null)
            {
                return;
            }

            RunnerController runner = other.GetComponent<RunnerController>();
            if (runner == null)
            {
                return;
            }

            if (runner.BeginGrind(railStart.position.x, railHeight, _railEndZ))
            {
                _used = true;
            }
        }
    }
}
