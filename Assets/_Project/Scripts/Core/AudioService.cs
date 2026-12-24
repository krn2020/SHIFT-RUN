using System;
using ShiftRun.Save;
using UnityEngine;

namespace ShiftRun.Core
{
    /// <summary>
    /// Persistent audio service. Uses small procedurally generated placeholder clips so the MVP
    /// needs no licensed audio assets; volumes follow <see cref="SettingsService"/>.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class AudioService : MonoBehaviour
    {
        private const int SampleRate = 44100;
        private const float BaseMusicGain = 0.6f;

        private SettingsService _settings;
        private AudioSource _sfxSource;
        private AudioSource _musicSource;
        private AudioClip[] _sfxClips;
        private AudioClip _musicClip;

        public void Initialize(SettingsService settings)
        {
            _settings = settings;
            _sfxSource = gameObject.AddComponent<AudioSource>();
            _sfxSource.playOnAwake = false;
            _sfxSource.spatialBlend = 0f;

            _musicSource = gameObject.AddComponent<AudioSource>();
            _musicSource.playOnAwake = false;
            _musicSource.loop = true;
            _musicSource.spatialBlend = 0f;

            BuildClips();

            _musicClip = BuildMusicLoop();
            _musicSource.clip = _musicClip;
            _musicSource.volume = _settings.Current.MusicVolume * BaseMusicGain;
            _musicSource.Play();
            _settings.Changed += ApplyVolumes;
        }

        private void OnDestroy()
        {
            if (_settings != null)
            {
                _settings.Changed -= ApplyVolumes;
            }
        }

        private void ApplyVolumes()
        {
            if (_musicSource != null && _settings != null)
            {
                _musicSource.volume = _settings.Current.MusicVolume * BaseMusicGain;
            }
        }

        public void PlaySfx(SfxId id)
        {
            if (_sfxSource == null || _sfxClips == null || _settings == null)
            {
                return;
            }

            int index = (int)id;
            if (index < 0 || index >= _sfxClips.Length || _sfxClips[index] == null)
            {
                return;
            }

            float volume = _settings.Current.SfxVolume;
            if (volume <= 0.001f)
            {
                return;
            }

            _sfxSource.PlayOneShot(_sfxClips[index], volume);
        }

        private void BuildClips()
        {
            int count = Enum.GetValues(typeof(SfxId)).Length;
            _sfxClips = new AudioClip[count];

            _sfxClips[(int)SfxId.UiClick] = BuildClip("sfx_ui_click", 0.05f,
                (t, n) => Mathf.Sin(TwoPi * 920f * t) * Mathf.Pow(1f - n, 2f) * 0.5f);

            _sfxClips[(int)SfxId.Lane] = BuildClip("sfx_lane", 0.045f,
                (t, n) => Mathf.Sin(TwoPi * 620f * t) * Mathf.Pow(1f - n, 2f) * 0.35f);

            _sfxClips[(int)SfxId.Jump] = BuildClip("sfx_jump", 0.15f,
                (t, n) => Chirp(t, 0.15f, 360f, 780f) * (1f - n) * 0.45f);

            _sfxClips[(int)SfxId.Slide] = BuildClip("sfx_slide", 0.22f,
                (t, n) => (Mathf.Sin(TwoPi * 150f * t) * 0.6f + Mathf.Sin(TwoPi * 83f * t) * 0.4f
                           + Mathf.PerlinNoise(t * 900f, 0.37f) * 0.25f - 0.125f) * Mathf.Pow(1f - n, 2f) * 0.7f);

            _sfxClips[(int)SfxId.Shift] = BuildClip("sfx_shift", 0.24f,
                (t, n) => (Chirp(t, 0.24f, 240f, 1320f) * 0.6f + Mathf.Sin(TwoPi * 1320f * t) * 0.2f) * Mathf.Sin(Mathf.PI * n) * 0.55f);

            _sfxClips[(int)SfxId.ShiftReject] = BuildClip("sfx_shift_reject", 0.18f,
                (t, n) => Mathf.Sign(Mathf.Sin(TwoPi * ChirpPhase(t, 0.18f, 170f, 110f))) * 0.16f * Mathf.Pow(1f - n, 1.5f));

            _sfxClips[(int)SfxId.PerfectShift] = BuildClip("sfx_perfect_shift", 0.4f,
                (t, n) =>
                {
                    float freq = n < 0.34f ? 660f : (n < 0.67f ? 880f : 1320f);
                    float local = n < 0.34f ? n / 0.34f : (n < 0.67f ? (n - 0.34f) / 0.33f : (n - 0.67f) / 0.33f);
                    return Mathf.Sin(TwoPi * freq * t) * Mathf.Pow(1f - local, 1.4f) * 0.42f;
                });

            _sfxClips[(int)SfxId.Collect] = BuildClip("sfx_collect", 0.13f,
                (t, n) => Chirp(t, 0.13f, 880f, 1560f) * Mathf.Pow(1f - n, 1.2f) * 0.45f);

            _sfxClips[(int)SfxId.Hit] = BuildClip("sfx_hit", 0.32f,
                (t, n) => (Mathf.Sin(TwoPi * (140f * t - 190f * t * t)) * 0.85f
                           + (Mathf.PerlinNoise(t * 500f, 2.7f) - 0.5f) * 0.5f) * Mathf.Pow(1f - n, 1.6f) * 0.8f);

            _sfxClips[(int)SfxId.TrailActivate] = BuildClip("sfx_trail_activate", 0.6f,
                (t, n) => (Mathf.Sin(TwoPi * 440f * t) + Mathf.Sin(TwoPi * 660f * t) * 0.7f + Mathf.Sin(TwoPi * 990f * t) * 0.5f)
                          * Mathf.Sin(Mathf.PI * n) * (0.75f + 0.25f * Mathf.Sin(TwoPi * 12f * t)) * 0.28f);

            _sfxClips[(int)SfxId.CountdownTick] = BuildClip("sfx_countdown", 0.09f,
                (t, n) => Mathf.Sin(TwoPi * 540f * t) * Mathf.Pow(1f - n, 2f) * 0.45f);

            _sfxClips[(int)SfxId.Complete] = BuildClip("sfx_complete", 0.7f,
                (t, n) =>
                {
                    int step = Mathf.Min(3, (int)(n * 4f));
                    float[] notes = { 523.25f, 659.25f, 783.99f, 1046.5f };
                    float local = (n * 4f) - step;
                    return Mathf.Sin(TwoPi * notes[step] * t) * Mathf.Pow(1f - local, 1.2f) * 0.4f;
                });
        }

        private const float TwoPi = Mathf.PI * 2f;

        private static float ChirpPhase(float t, float duration, float fromHz, float toHz)
        {
            return fromHz * t + 0.5f * (toHz - fromHz) * t * t / duration;
        }

        private static float Chirp(float t, float duration, float fromHz, float toHz)
        {
            return Mathf.Sin(TwoPi * ChirpPhase(t, duration, fromHz, toHz));
        }

        private static AudioClip BuildClip(string clipName, float duration, Func<float, float, float> generator)
        {
            int samples = Mathf.Max(1, Mathf.RoundToInt(duration * SampleRate));
            var data = new float[samples];
            for (int i = 0; i < samples; i++)
            {
                float t = i / (float)SampleRate;
                float n = samples > 1 ? i / (float)(samples - 1) : 1f;
                data[i] = Mathf.Clamp(generator(t, n), -1f, 1f);
            }

            var clip = AudioClip.Create(clipName, samples, 1, SampleRate, false);
            clip.SetData(data, 0);
            return clip;
        }

        private static AudioClip BuildMusicLoop()
        {
            const float duration = 8f;
            int samples = Mathf.RoundToInt(duration * SampleRate);
            var data = new float[samples];

            // Am - F - C - G pad, two seconds per chord, low volume placeholder loop.
            float[][] chords =
            {
                new[] { 220.00f, 261.63f, 329.63f },
                new[] { 174.61f, 220.00f, 261.63f },
                new[] { 261.63f, 329.63f, 392.00f },
                new[] { 196.00f, 246.94f, 293.66f }
            };
            float[] bass = { 110.00f, 87.31f, 130.81f, 98.00f };

            for (int i = 0; i < samples; i++)
            {
                float t = i / (float)SampleRate;
                int chord = Mathf.Min(3, (int)(t / 2f));
                float local = t - chord * 2f;
                float attack = Mathf.Clamp01(local / 0.35f);
                float release = Mathf.Clamp01((2f - local) / 0.5f);
                float env = attack * release;
                float value = 0f;
                float[] notes = chords[chord];
                for (int k = 0; k < notes.Length; k++)
                {
                    float detune = 1f + (k - 1) * 0.0025f;
                    value += Mathf.Sin(TwoPi * notes[k] * detune * t) * 0.16f;
                }

                value *= env;
                value += Mathf.Sin(TwoPi * bass[chord] * t) * 0.22f * env;
                value += Mathf.Sin(TwoPi * bass[chord] * 2f * t) * 0.05f * Mathf.Clamp01(Mathf.Sin(TwoPi * 2f * local)) * env;
                data[i] = Mathf.Clamp(value * 0.5f, -1f, 1f);
            }

            var clip = AudioClip.Create("music_neon_district_loop", samples, 1, SampleRate, false);
            clip.SetData(data, 0);
            return clip;
        }
    }
}
