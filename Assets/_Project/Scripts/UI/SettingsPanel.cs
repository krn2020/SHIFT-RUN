using System.Globalization;
using ShiftRun.Core;
using ShiftRun.Save;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ShiftRun.UI
{
    /// <summary>
    /// Shared settings overlay used from the main menu and the pause menu. Applies every change
    /// immediately through <see cref="SettingsService"/> (which persists to disk).
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class SettingsPanel : MonoBehaviour
    {
        [SerializeField] private GameObject panelRoot;
        [SerializeField] private Slider musicSlider;
        [SerializeField] private Slider sfxSlider;
        [SerializeField] private Slider gyroSensitivitySlider;
        [SerializeField] private Toggle vibrationToggle;
        [SerializeField] private Toggle gyroToggle;
        [SerializeField] private Toggle gyroInvertToggle;
        [SerializeField] private TextMeshProUGUI gyroSensitivityValue;
        [SerializeField] private Button closeButton;

        private SettingsService _settings;
        private bool _wired;

        public bool IsOpen => panelRoot != null && panelRoot.activeSelf;

        private void Awake()
        {
            _settings = GameServices.Instance != null ? GameServices.Instance.Settings : null;
            Wire();
        }

        private void OnEnable()
        {
            if (_settings != null)
            {
                _settings.Changed += RefreshFromSettings;
            }

            RefreshFromSettings();
        }

        private void OnDisable()
        {
            if (_settings != null)
            {
                _settings.Changed -= RefreshFromSettings;
            }
        }

        private void OnDestroy()
        {
            if (!_wired)
            {
                return;
            }

            musicSlider.onValueChanged.RemoveListener(HandleMusic);
            sfxSlider.onValueChanged.RemoveListener(HandleSfx);
            gyroSensitivitySlider.onValueChanged.RemoveListener(HandleGyroSensitivity);
            vibrationToggle.onValueChanged.RemoveListener(HandleVibration);
            gyroToggle.onValueChanged.RemoveListener(HandleGyroEnabled);
            gyroInvertToggle.onValueChanged.RemoveListener(HandleGyroInvert);
            closeButton.onClick.RemoveListener(Close);
        }

        public void Open()
        {
            Wire();
            if (panelRoot != null)
            {
                panelRoot.SetActive(true);
            }

            RefreshFromSettings();
        }

        public void Close()
        {
            PlayClick();
            if (panelRoot != null)
            {
                panelRoot.SetActive(false);
            }
        }

        public void RefreshFromSettings()
        {
            if (_settings == null)
            {
                _settings = GameServices.Instance != null ? GameServices.Instance.Settings : null;
            }

            if (_settings == null || !_wired)
            {
                return;
            }

            GameSettings current = _settings.Current;
            musicSlider.SetValueWithoutNotify(current.MusicVolume);
            sfxSlider.SetValueWithoutNotify(current.SfxVolume);
            gyroSensitivitySlider.SetValueWithoutNotify(current.GyroSensitivity);
            vibrationToggle.SetIsOnWithoutNotify(current.VibrationEnabled);
            gyroToggle.SetIsOnWithoutNotify(current.GyroEnabled);
            gyroInvertToggle.SetIsOnWithoutNotify(current.InvertGyro);
            if (gyroSensitivityValue != null)
            {
                gyroSensitivityValue.text = current.GyroSensitivity.ToString("0.00", CultureInfo.InvariantCulture);
            }
        }

        private void Wire()
        {
            if (_wired || musicSlider == null || sfxSlider == null || gyroSensitivitySlider == null ||
                vibrationToggle == null || gyroToggle == null || gyroInvertToggle == null || closeButton == null)
            {
                return;
            }

            _wired = true;
            musicSlider.onValueChanged.AddListener(HandleMusic);
            sfxSlider.onValueChanged.AddListener(HandleSfx);
            gyroSensitivitySlider.onValueChanged.AddListener(HandleGyroSensitivity);
            vibrationToggle.onValueChanged.AddListener(HandleVibration);
            gyroToggle.onValueChanged.AddListener(HandleGyroEnabled);
            gyroInvertToggle.onValueChanged.AddListener(HandleGyroInvert);
            closeButton.onClick.AddListener(Close);
        }

        private void HandleMusic(float value)
        {
            if (_settings != null)
            {
                _settings.SetMusicVolume(value);
            }
        }

        private void HandleSfx(float value)
        {
            if (_settings != null)
            {
                _settings.SetSfxVolume(value);
            }
        }

        private void HandleGyroSensitivity(float value)
        {
            if (_settings != null)
            {
                _settings.SetGyroSensitivity(value);
            }
        }

        private void HandleVibration(bool value)
        {
            if (_settings != null)
            {
                _settings.SetVibrationEnabled(value);
            }
        }

        private void HandleGyroEnabled(bool value)
        {
            if (_settings != null)
            {
                _settings.SetGyroEnabled(value);
            }
        }

        private void HandleGyroInvert(bool value)
        {
            if (_settings != null)
            {
                _settings.SetInvertGyro(value);
            }
        }

        private static void PlayClick()
        {
            if (GameServices.Instance != null)
            {
                GameServices.Instance.Audio.PlaySfx(SfxId.UiClick);
            }
        }
    }
}
