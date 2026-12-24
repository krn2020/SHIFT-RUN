using System;

namespace ShiftRun.Core
{
    /// <summary>The two layers of the SHIFT RUN world.</summary>
    public enum DimensionId
    {
        Reality = 0,
        Echo = 1
    }

    /// <summary>Bit mask of dimensions, used by segment definitions and dimension-bound objects.</summary>
    [Flags]
    public enum DimensionMask
    {
        None = 0,
        Reality = 1 << 0,
        Echo = 1 << 1,
        Both = Reality | Echo
    }

    public static class DimensionMaskUtility
    {
        public static DimensionMask ToMask(DimensionId id)
        {
            return id == DimensionId.Reality ? DimensionMask.Reality : DimensionMask.Echo;
        }

        public static bool Contains(this DimensionMask mask, DimensionId id)
        {
            return (mask & ToMask(id)) != 0;
        }

        public static DimensionId Opposite(this DimensionId id)
        {
            return id == DimensionId.Reality ? DimensionId.Echo : DimensionId.Reality;
        }
    }
}
