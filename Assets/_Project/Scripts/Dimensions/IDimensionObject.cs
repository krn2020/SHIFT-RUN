using ShiftRun.Core;

namespace ShiftRun.Dimensions
{
    /// <summary>Common contract for objects that exist or collide only in certain dimensions.</summary>
    public interface IDimensionObject
    {
        bool IsActiveIn(DimensionId dimension);
        void ApplyDimension(DimensionId activeDimension);
    }
}
