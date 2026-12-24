using System.Collections.Generic;
using ShiftRun.Core;
using UnityEngine;

namespace ShiftRun.Track
{
    public enum TrackConnectionType
    {
        Straight = 0
    }

    [System.Flags]
    public enum SegmentTag
    {
        None = 0,
        Intro = 1 << 0,
        ShiftTutorial = 1 << 1,
        Parkour = 1 << 2,
        EchoTrail = 1 << 3,
        Pursuer = 1 << 4,
        Final = 1 << 5,
        Balance = 1 << 6
    }

    /// <summary>Authoring metadata for a track segment prefab.</summary>
    [CreateAssetMenu(menuName = "Shift Run/Track/Segment Definition", fileName = "SegmentDefinition")]
    public sealed class SegmentDefinition : ScriptableObject
    {
        [SerializeField] private string segmentId = "segment";
        [SerializeField] private string displayName = "Segment";
        [SerializeField, TextArea] private string hint = "";
        [SerializeField] private float length = 100f;
        [SerializeField] private TrackConnectionType entryType = TrackConnectionType.Straight;
        [SerializeField] private TrackConnectionType exitType = TrackConnectionType.Straight;
        [SerializeField] private DimensionMask allowedDimensions = DimensionMask.Both;
        [SerializeField] private bool allowShift = false;
        [SerializeField] private SegmentTag tags = SegmentTag.None;
        [SerializeField] private bool hasParkourModule = false;
        [SerializeField] private bool hasEchoTrail = false;
        [SerializeField, Range(1, 5)] private int difficulty = 1;

        public string SegmentId => segmentId;
        public string DisplayName => displayName;
        public string Hint => hint;
        public float Length => length;
        public TrackConnectionType EntryType => entryType;
        public TrackConnectionType ExitType => exitType;
        public DimensionMask AllowedDimensions => allowedDimensions;
        public bool AllowShift => allowShift;
        public SegmentTag Tags => tags;
        public bool HasParkourModule => hasParkourModule;
        public bool HasEchoTrail => hasEchoTrail;
        public int Difficulty => difficulty;

        public void Validate(List<string> errors)
        {
            if (string.IsNullOrWhiteSpace(segmentId))
            {
                errors.Add("segmentId is empty");
            }

            if (length <= 0f)
            {
                errors.Add("length must be > 0");
            }

            if (allowedDimensions == DimensionMask.None)
            {
                errors.Add("allowedDimensions must include at least one dimension");
            }

            if ((tags & SegmentTag.Parkour) != 0 && !hasParkourModule)
            {
                errors.Add("Parkour tag requires hasParkourModule");
            }

            if ((tags & SegmentTag.EchoTrail) != 0 && !hasEchoTrail)
            {
                errors.Add("EchoTrail tag requires hasEchoTrail");
            }

            if ((tags & SegmentTag.ShiftTutorial) != 0 && !allowShift)
            {
                errors.Add("ShiftTutorial tag requires allowShift");
            }
        }
    }
}
