using System;
using UnityEngine;

namespace ShiftRun.Core
{
    /// <summary>
    /// Scene-wide gameplay signals. Keeps gameplay components decoupled from each other;
    /// subscribers must unsubscribe in OnDisable/OnDestroy.
    /// </summary>
    public static class GameEvents
    {
        public static event Action<int> CollectibleCollected;
        public static event Action<DeathCause> RunnerKilled;
        public static event Action<Vector3> PerfectShift;

        public static void RaiseCollectibleCollected(int value)
        {
            CollectibleCollected?.Invoke(value);
        }

        public static void RaiseRunnerKilled(DeathCause cause)
        {
            RunnerKilled?.Invoke(cause);
        }

        public static void RaisePerfectShift(Vector3 position)
        {
            PerfectShift?.Invoke(position);
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics()
        {
            CollectibleCollected = null;
            RunnerKilled = null;
            PerfectShift = null;
        }
    }
}
