using System;
using UnityEngine;

namespace ShiftRun.Save
{
    /// <summary>
    /// Holds the current <see cref="GameSettings"/>, clamps values and persists every change.
    /// Raises <see cref="Changed"/> so audio/input/UI can react.
    /// </summary>
    public sealed class SettingsService
    {
        private readonly ISaveService _save;

        public GameSettings Current { get; private set; }
        public event Action Changed;

        public SettingsService(ISaveService save)
        {
            _save = save ?? throw new ArgumentNullException(nameof(save));
            Current = new GameSettings();
            Load();
        }

        private void Load()
        {
            Current.MusicVolume = Mathf.Clamp01(_save.GetFloat(SaveKeys.MusicVolume, GameSettings.DefaultMusicVolume));
            Current.SfxVolume = Mathf.Clamp01(_save.GetFloat(SaveKeys.SfxVolume, GameSettings.DefaultSfxVolume));
            Current.VibrationEnabled = _save.GetInt(SaveKeys.Vibration, 1) != 0;
            Current.GyroEnabled = _save.GetInt(SaveKeys.GyroEnabled, 1) != 0;
            Current.GyroSensitivity = Mathf.Clamp(
                _save.GetFloat(SaveKeys.GyroSensitivity, GameSettings.DefaultGyroSensitivity),
                GameSettings.MinGyroSensitivity,
                GameSettings.MaxGyroSensitivity);
            Current.InvertGyro = _save.GetInt(SaveKeys.GyroInvert, 0) != 0;
        }

        public void SetMusicVolume(float value)
        {
            value = Mathf.Clamp01(value);
            if (Mathf.Approximately(Current.MusicVolume, value)) return;
            Current.MusicVolume = value;
            _save.SetFloat(SaveKeys.MusicVolume, value);
            Commit();
        }

        public void SetSfxVolume(float value)
        {
            value = Mathf.Clamp01(value);
            if (Mathf.Approximately(Current.SfxVolume, value)) return;
            Current.SfxVolume = value;
            _save.SetFloat(SaveKeys.SfxVolume, value);
            Commit();
        }

        public void SetVibrationEnabled(bool enabled)
        {
            if (Current.VibrationEnabled == enabled) return;
            Current.VibrationEnabled = enabled;
            _save.SetInt(SaveKeys.Vibration, enabled ? 1 : 0);
            Commit();
        }

        public void SetGyroEnabled(bool enabled)
        {
            if (Current.GyroEnabled == enabled) return;
            Current.GyroEnabled = enabled;
            _save.SetInt(SaveKeys.GyroEnabled, enabled ? 1 : 0);
            Commit();
        }

        public void SetGyroSensitivity(float value)
        {
            value = Mathf.Clamp(value, GameSettings.MinGyroSensitivity, GameSettings.MaxGyroSensitivity);
            if (Mathf.Approximately(Current.GyroSensitivity, value)) return;
            Current.GyroSensitivity = value;
            _save.SetFloat(SaveKeys.GyroSensitivity, value);
            Commit();
        }

        public void SetInvertGyro(bool invert)
        {
            if (Current.InvertGyro == invert) return;
            Current.InvertGyro = invert;
            _save.SetInt(SaveKeys.GyroInvert, invert ? 1 : 0);
            Commit();
        }

        public void SetAll(GameSettings settings)
        {
            if (settings == null) return;
            Current.MusicVolume = Mathf.Clamp01(settings.MusicVolume);
            Current.SfxVolume = Mathf.Clamp01(settings.SfxVolume);
            Current.VibrationEnabled = settings.VibrationEnabled;
            Current.GyroEnabled = settings.GyroEnabled;
            Current.GyroSensitivity = Mathf.Clamp(settings.GyroSensitivity, GameSettings.MinGyroSensitivity, GameSettings.MaxGyroSensitivity);
            Current.InvertGyro = settings.InvertGyro;

            _save.SetFloat(SaveKeys.MusicVolume, Current.MusicVolume);
            _save.SetFloat(SaveKeys.SfxVolume, Current.SfxVolume);
            _save.SetInt(SaveKeys.Vibration, Current.VibrationEnabled ? 1 : 0);
            _save.SetInt(SaveKeys.GyroEnabled, Current.GyroEnabled ? 1 : 0);
            _save.SetFloat(SaveKeys.GyroSensitivity, Current.GyroSensitivity);
            _save.SetInt(SaveKeys.GyroInvert, Current.InvertGyro ? 1 : 0);
            Commit();
        }

        private void Commit()
        {
            _save.Save();
            Changed?.Invoke();
        }
    }
}
