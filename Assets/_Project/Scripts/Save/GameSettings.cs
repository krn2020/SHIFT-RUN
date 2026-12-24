using System;

namespace ShiftRun.Save
{
    /// <summary>Player-facing settings persisted between launches.</summary>
    [Serializable]
    public sealed class GameSettings
    {
        public const float DefaultMusicVolume = 0.55f;
        public const float DefaultSfxVolume = 0.8f;
        public const float DefaultGyroSensitivity = 1f;
        public const float MinGyroSensitivity = 0.25f;
        public const float MaxGyroSensitivity = 2.5f;

        public float MusicVolume = DefaultMusicVolume;
        public float SfxVolume = DefaultSfxVolume;
        public bool VibrationEnabled = true;
        public bool GyroEnabled = true;
        public float GyroSensitivity = DefaultGyroSensitivity;
        public bool InvertGyro = false;
    }
}
