using System.Collections.Generic;
using UnityEngine;

namespace ShiftRun.Dimensions
{
    /// <summary>Runtime registry of scene dimension objects; used for state application and safety checks.</summary>
    public static class DimensionObjectRegistry
    {
        private static readonly List<DimensionObject> Objects = new List<DimensionObject>(128);

        public static IReadOnlyList<DimensionObject> All => Objects;

        public static void Register(DimensionObject obj)
        {
            if (obj != null && !Objects.Contains(obj))
            {
                Objects.Add(obj);
            }
        }

        public static void Unregister(DimensionObject obj)
        {
            if (obj != null)
            {
                Objects.Remove(obj);
            }
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics()
        {
            Objects.Clear();
        }
    }
}
