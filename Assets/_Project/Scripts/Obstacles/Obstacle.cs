using UnityEngine;

namespace ShiftRun.Obstacles
{
    /// <summary>
    /// Lethal obstacle marker. Collision is resolved by the runner's capsule overlap scan against
    /// this object's enabled trigger collider, so dimension toggles automatically disable lethality.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class Obstacle : MonoBehaviour
    {
        [SerializeField] private bool lethal = true;

        public bool IsLethal => lethal && isActiveAndEnabled;
    }
}
