using System.Collections.Generic;
using NUnit.Framework;
using ShiftRun.Save;

namespace ShiftRun.Tests.EditMode
{
    public sealed class SettingsServiceTests
    {
        private sealed class InMemorySaveService : ISaveService
        {
            private readonly Dictionary<string, float> _floats = new Dictionary<string, float>();
            private readonly Dictionary<string, int> _ints = new Dictionary<string, int>();
            private readonly Dictionary<string, string> _strings = new Dictionary<string, string>();
            public int SaveCallCount;

            public float GetFloat(string key, float defaultValue) => _floats.TryGetValue(key, out float v) ? v : defaultValue;
            public int GetInt(string key, int defaultValue) => _ints.TryGetValue(key, out int v) ? v : defaultValue;
            public string GetString(string key, string defaultValue) => _strings.TryGetValue(key, out string v) ? v : defaultValue;
            public void SetFloat(string key, float value) => _floats[key] = value;
            public void SetInt(string key, int value) => _ints[key] = value;
            public void SetString(string key, string value) => _strings[key] = value;
            public bool HasKey(string key) => _floats.ContainsKey(key) || _ints.ContainsKey(key) || _strings.ContainsKey(key);
            public void Save() => SaveCallCount++;
        }

        [Test]
        public void Constructor_LoadsDefaultsWhenNothingStored()
        {
            var save = new InMemorySaveService();
            var settings = new SettingsService(save);

            Assert.AreEqual(GameSettings.DefaultMusicVolume, settings.Current.MusicVolume, 0.0001f);
            Assert.AreEqual(GameSettings.DefaultSfxVolume, settings.Current.SfxVolume, 0.0001f);
            Assert.IsTrue(settings.Current.VibrationEnabled);
            Assert.IsTrue(settings.Current.GyroEnabled);
            Assert.AreEqual(GameSettings.DefaultGyroSensitivity, settings.Current.GyroSensitivity, 0.0001f);
            Assert.IsFalse(settings.Current.InvertGyro);
        }

        [Test]
        public void Setters_ClampPersistAndRaiseChanged()
        {
            var save = new InMemorySaveService();
            var settings = new SettingsService(save);
            int changes = 0;
            settings.Changed += () => changes++;

            settings.SetMusicVolume(1.7f);
            settings.SetSfxVolume(-0.4f);
            settings.SetGyroSensitivity(99f);
            settings.SetVibrationEnabled(false);
            settings.SetGyroEnabled(false);
            settings.SetInvertGyro(true);

            Assert.AreEqual(1f, settings.Current.MusicVolume, 0.0001f);
            Assert.AreEqual(0f, settings.Current.SfxVolume, 0.0001f);
            Assert.AreEqual(GameSettings.MaxGyroSensitivity, settings.Current.GyroSensitivity, 0.0001f);
            Assert.IsFalse(settings.Current.VibrationEnabled);
            Assert.IsFalse(settings.Current.GyroEnabled);
            Assert.IsTrue(settings.Current.InvertGyro);
            Assert.AreEqual(6, changes);
            Assert.AreEqual(6, save.SaveCallCount);
            Assert.AreEqual(1f, save.GetFloat(SaveKeys.MusicVolume, 0f), 0.0001f);
            Assert.AreEqual(0, save.GetInt(SaveKeys.Vibration, 1));
            Assert.AreEqual(1, save.GetInt(SaveKeys.GyroInvert, 0));
        }

        [Test]
        public void Constructor_ClampsOutOfRangeStoredValues()
        {
            var save = new InMemorySaveService();
            save.SetFloat(SaveKeys.MusicVolume, 5f);
            save.SetFloat(SaveKeys.SfxVolume, -2f);
            save.SetFloat(SaveKeys.GyroSensitivity, 0.01f);

            var settings = new SettingsService(save);

            Assert.AreEqual(1f, settings.Current.MusicVolume, 0.0001f);
            Assert.AreEqual(0f, settings.Current.SfxVolume, 0.0001f);
            Assert.AreEqual(GameSettings.MinGyroSensitivity, settings.Current.GyroSensitivity, 0.0001f);
        }

        [Test]
        public void SettingSameValue_DoesNotSaveOrNotify()
        {
            var save = new InMemorySaveService();
            var settings = new SettingsService(save);
            int changes = 0;
            settings.Changed += () => changes++;

            settings.SetVibrationEnabled(settings.Current.VibrationEnabled);
            settings.SetMusicVolume(settings.Current.MusicVolume);

            Assert.AreEqual(0, changes);
            Assert.AreEqual(0, save.SaveCallCount);
        }
    }
}
