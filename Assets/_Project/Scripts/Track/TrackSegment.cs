using UnityEngine;

namespace ShiftRun.Track
{
    /// <summary>Marker component on a track segment prefab root; exposes its <see cref="SegmentDefinition"/>.</summary>
    [DisallowMultipleComponent]
    public sealed class TrackSegment : MonoBehaviour
    {
        [SerializeField] private SegmentDefinition definition;

        public SegmentDefinition Definition => definition;
        public float Length => definition != null ? definition.Length : 0f;

        private void OnValidate()
        {
            if (definition == null)
            {
                Debug.LogWarning($"[TrackSegment] '{name}' has no SegmentDefinition assigned.", this);
            }
        }
    }
}
