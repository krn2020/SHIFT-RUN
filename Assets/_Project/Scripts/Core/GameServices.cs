using ShiftRun.Save;
using UnityEngine;

namespace ShiftRun.Core
{
    /// <summary>
    /// Persistent application services (save storage, settings, audio). Created once before the
    /// first scene loads so every scene can rely on it without scene references.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class GameServices : MonoBehaviour
    {
        public static GameServices Instance { get; private set; }

        public ISaveService Save { get; private set; }
        public SettingsService Settings { get; private set; }
        public AudioService Audio { get; private set; }
        public QualityService Quality { get; private set; }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void Bootstrap()
        {
            if (Instance != null)
            {
                return;
            }

            var root = new GameObject("[GameServices]");
            DontDestroyOnLoad(root);
            var services = root.AddComponent<GameServices>();
            services.Initialize();

            Application.targetFrameRate = 60;
            Screen.sleepTimeout = SleepTimeout.NeverSleep;
        }

        private void Initialize()
        {
            Instance = this;
            Save = new PlayerPrefsSaveService();
            Settings = new SettingsService(Save);
            Quality = new QualityService();
            Quality.ApplyAuto();
            Audio = gameObject.AddComponent<AudioService>();
            Audio.Initialize(Settings);
        }

        private void OnDestroy()
        {
            if (Instance == this)
            {
                Instance = null;
            }
        }
    }
}
