using System.Collections.Generic;
using UnityEngine;

namespace ShiftRun.Track
{
    /// <summary>Hand-authored order of segment prefabs for the Prototype Run.</summary>
    [CreateAssetMenu(menuName = "Shift Run/Track/Track Sequence", fileName = "TrackSequence")]
    public sealed class TrackSequence : ScriptableObject
    {
        [SerializeField] private List<TrackSegment> segments = new List<TrackSegment>();

        public IReadOnlyList<TrackSegment> Segments => segments;

        public void Validate(List<string> errors)
        {
            if (segments == null || segments.Count == 0)
            {
                errors.Add("sequence has no segments");
                return;
            }

            TrackSegment previous = null;
            string previousId = null;
            for (int i = 0; i < segments.Count; i++)
            {
                TrackSegment segment = segments[i];
                if (segment == null)
                {
                    errors.Add($"segment[{i}] is null");
                    previous = null;
                    continue;
                }

                if (segment.Definition == null)
                {
                    errors.Add($"segment[{i}] '{segment.name}' has no SegmentDefinition");
                    previous = segment;
                    continue;
                }

                var nested = new List<string>();
                segment.Definition.Validate(nested);
                for (int n = 0; n < nested.Count; n++)
                {
                    errors.Add($"segment[{i}] '{segment.Definition.SegmentId}': {nested[n]}");
                }

                if (previousId != null && previousId == segment.Definition.SegmentId)
                {
                    errors.Add($"segment[{i}] duplicates previous segmentId '{previousId}'");
                }

                if (previous != null && previous.Definition != null &&
                    previous.Definition.ExitType != segment.Definition.EntryType)
                {
                    errors.Add($"segment[{i}] entry type does not match previous exit type");
                }

                previous = segment;
                previousId = segment.Definition.SegmentId;
            }
        }
    }
}
