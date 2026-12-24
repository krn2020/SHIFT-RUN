namespace ShiftRun.Save
{
    /// <summary>PlayerPrefs keys used for local persistence. Prefixed to avoid collisions.</summary>
    public static class SaveKeys
    {
        public const string BestScore = "shift_run.best_score";
        public const string BestDistance = "shift_run.best_distance";
        public const string MusicVolume = "shift_run.settings.music";
        public const string SfxVolume = "shift_run.settings.sfx";
        public const string Vibration = "shift_run.settings.vibration";
        public const string GyroEnabled = "shift_run.settings.gyro_enabled";
        public const string GyroSensitivity = "shift_run.settings.gyro_sensitivity";
        public const string GyroInvert = "shift_run.settings.gyro_invert";
    }
}
