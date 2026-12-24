namespace ShiftRun.Core
{
    /// <summary>Central wrapper so vibration always respects the player's setting.</summary>
    public static class Haptics
    {
        public static void Pulse(bool vibrationEnabled)
        {
            if (!vibrationEnabled)
            {
                return;
            }

#if UNITY_ANDROID && !UNITY_EDITOR
            UnityEngine.Handheld.Vibrate();
#endif
        }
    }
}
