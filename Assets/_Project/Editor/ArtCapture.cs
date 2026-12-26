using System.IO;
using ShiftRun.Core;
using ShiftRun.Dimensions;
using ShiftRun.Player;
using ShiftRun.Track;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace ShiftRun.EditorTools
{
    /// <summary>
    /// Look-dev capture utility. Renders the real preview scenes and drives the real gameplay scene
    /// through Play Mode to write PNG frames under Logs/art_capture. Editor-only; never in the player build.
    /// Run with: Unity.exe -batchmode -projectPath . -executeMethod ShiftRun.EditorTools.ArtCapture.&lt;Entry&gt;
    /// (no -quit / no -nographics so the editor keeps pumping frames and uses the GPU).
    /// </summary>
    public static class ArtCapture
    {
        public const string OutputDir = "Logs/art_capture";
        private const string PlayModePendingKey = "ShiftRun.ArtCapture.PlayModePending";

        // ------------------------------------------------------------------ static scenes

        /// <summary>Renders ArtPreview.unity (six obstacle types + captions) to a 1920x1080 PNG.</summary>
        public static void CaptureArtPreview()
        {
            Directory.CreateDirectory(OutputDir);
            EditorSceneManager.OpenScene(ProjectBuilder.ScenesDir + "/ArtPreview.unity", OpenSceneMode.Single);
            Camera camera = Object.FindFirstObjectByType<Camera>();
            CaptureCameraToFile(camera, 1920, 1080, OutputDir + "/01_art_preview.png");
            Finish();
        }

        /// <summary>Renders the MainMenu scene (diorama + real menu UI) to a 1080x1920 portrait PNG.</summary>
        public static void CaptureMainMenuDiorama()
        {
            Directory.CreateDirectory(OutputDir);
            EditorSceneManager.OpenScene(ProjectBuilder.MainMenuScenePath, OpenSceneMode.Single);
            Camera camera = Object.FindFirstObjectByType<Camera>();
            CaptureCameraToFile(camera, 1080, 1920, OutputDir + "/02_main_menu.png");
            Finish();
        }

        public static void CaptureCameraToFile(Camera camera, int width, int height, string path)
        {
            if (camera == null)
            {
                Debug.LogError("[ArtCapture] camera is null for " + path);
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(path) ?? ".");
            RenderTexture previousTarget = camera.targetTexture;
            RenderTexture previousActive = RenderTexture.active;
            RenderTexture rt = RenderTexture.GetTemporary(width, height, 24, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB);
            try
            {
                camera.targetTexture = rt;
                // The first post-processed frame after opening a scene in edit mode can carry
                // uninitialised volume overrides; render twice so the volume stack history settles.
                camera.Render();
                camera.Render();
                RenderTexture.active = rt;
                var texture = new Texture2D(width, height, TextureFormat.RGB24, false, false);
                texture.ReadPixels(new Rect(0, 0, width, height), 0, 0);
                texture.Apply(false, false);
                File.WriteAllBytes(path, texture.EncodeToPNG());
                Object.DestroyImmediate(texture);
                Debug.Log("[ArtCapture] saved " + path + " (" + width + "x" + height + ")");
            }
            finally
            {
                camera.targetTexture = previousTarget;
                RenderTexture.active = previousActive;
                RenderTexture.ReleaseTemporary(rt);
            }
        }

        // ------------------------------------------------------------------ play mode capture

        private const float TutorialGateZ = 198f;

        private enum Step
        {
            WaitRunning,
            ApproachShiftGate,
            RequestShift,
            CaptureShiftFlash,
            CaptureAfterglow,
            CaptureEcho,
            Done
        }

        private static Step _step;
        private static float _stepStartRealtime;
        private static float _playStartRealtime;
        private static Camera _gameCamera;
        private static DimensionController _dimensionController;
        private static RunnerController _runner;
        private static int _shotIndex;
        private static bool _subscribed;

        /// <summary>
        /// Domain reloads when entering Play Mode reset static subscribers; re-attach the tick hook
        /// when a capture session was pending.
        /// </summary>
        [InitializeOnLoadMethod]
        private static void ReattachPlayModeHook()
        {
            if (!SessionState.GetBool(PlayModePendingKey, false) || _subscribed)
            {
                return;
            }

            _subscribed = true;
            _step = Step.WaitRunning;
            EditorApplication.update += TickPlayMode;
            Debug.Log("[ArtCapture] re-attached play mode tick after domain reload");
        }

        /// <summary>
        /// Opens the gameplay scene, enters Play Mode and captures real in-game frames:
        /// the Reality opening, the S02 SHIFT tutorial gate, a live SHIFT (flash + afterglow)
        /// and the Echo run behind it. Writes PNGs to Logs/art_capture and exits the editor when done.
        /// </summary>
        public static void CaptureGameplayPlayMode()
        {
            Directory.CreateDirectory(OutputDir);
            EditorSceneManager.OpenScene(ProjectBuilder.GameplayScenePath, OpenSceneMode.Single);
            _step = Step.WaitRunning;
            _shotIndex = 0;
            _gameCamera = null;
            _dimensionController = null;
            _runner = null;
            _playStartRealtime = 0f;
            _stepStartRealtime = Time.realtimeSinceStartup;
            SessionState.SetBool(PlayModePendingKey, true);
            if (!_subscribed)
            {
                _subscribed = true;
                EditorApplication.update += TickPlayMode;
            }

            EditorApplication.EnterPlaymode();
        }

        private static void TickPlayMode()
        {
            if (_step == Step.Done)
            {
                return;
            }

            if (!EditorApplication.isPlaying)
            {
                if (Time.realtimeSinceStartup - _stepStartRealtime > 20f)
                {
                    Debug.LogError("[ArtCapture] Play Mode never started; aborting.");
                    Cleanup();
                    if (Application.isBatchMode)
                    {
                        EditorApplication.Exit(2);
                    }
                }

                return;
            }

            if (_gameCamera == null)
            {
                _gameCamera = Camera.main;
                _dimensionController = Object.FindFirstObjectByType<DimensionController>();
                _runner = RunnerController.Instance;
                _playStartRealtime = Time.realtimeSinceStartup;
                _stepStartRealtime = _playStartRealtime;
                Debug.Log("[ArtCapture] play mode started: camera=" + (_gameCamera != null) +
                          " dimensions=" + (_dimensionController != null) + " runner=" + (_runner != null));
                return;
            }

            float elapsed = Time.realtimeSinceStartup - _stepStartRealtime;
            float sincePlay = Time.realtimeSinceStartup - _playStartRealtime;

            switch (_step)
            {
                case Step.WaitRunning:
                    // Countdown is 1.4 s; let the runner cover the first few metres of S01, then jump to the S02 tutorial gate.
                    if (GameFlow.Instance != null && GameFlow.Instance.State == GameState.Running && sincePlay > 1.95f)
                    {
                        Shot("03_gameplay_reality");
                        TeleportRunner(_runner, new Vector3(0f, 0f, TutorialGateZ - 4f));
                        Advance(Step.ApproachShiftGate);
                    }

                    break;

                case Step.ApproachShiftGate:
                    if (elapsed > 0.12f)
                    {
                        Shot("04_shift_gate_approach");
                        Advance(Step.RequestShift);
                    }

                    break;

                case Step.RequestShift:
                    if (_dimensionController != null)
                    {
                        ShiftOutcome outcome = _dimensionController.TryShift();
                        Debug.Log("[ArtCapture] shift outcome=" + outcome + " -> dimension=" + _dimensionController.CurrentDimension);
                    }

                    Advance(Step.CaptureShiftFlash);
                    break;

                case Step.CaptureShiftFlash:
                    // Long flash is 0.55 s: grab the middle of the burst where rings, curtains and light peak.
                    if (elapsed > 0.13f)
                    {
                        Shot("05_shift_transition");
                        Advance(Step.CaptureAfterglow);
                    }

                    break;

                case Step.CaptureAfterglow:
                    if (elapsed > 0.34f)
                    {
                        Shot("06_shift_afterglow");
                        Advance(Step.CaptureEcho);
                    }

                    break;

                case Step.CaptureEcho:
                    if (elapsed > 0.95f)
                    {
                        Shot("07_gameplay_echo");
                        Finish();
                    }

                    break;
            }
        }

        private static void TeleportRunner(RunnerController runner, Vector3 position)
        {
            if (runner == null)
            {
                return;
            }

            CharacterController controller = runner.GetComponent<CharacterController>();
            bool wasEnabled = controller != null && controller.enabled;
            if (controller != null)
            {
                controller.enabled = false;
            }

            runner.transform.position = position;
            if (controller != null)
            {
                controller.enabled = wasEnabled;
            }

            Physics.SyncTransforms();
        }

        private static void Advance(Step next)
        {
            _step = next;
            _stepStartRealtime = Time.realtimeSinceStartup;
        }

        private static void Shot(string shotName)
        {
            _shotIndex++;
            string path = OutputDir + "/" + shotName + ".png";
            if (_gameCamera != null && !_gameCamera.targetTexture)
            {
                CaptureCameraToFile(_gameCamera, 1080, 1920, path);
            }

            Debug.Log("[ArtCapture] shot " + _shotIndex + " " + shotName +
                      " runnerZ=" + (_runner != null ? _runner.transform.position.z.ToString("0.0") : "?") +
                      " dim=" + (_dimensionController != null ? _dimensionController.CurrentDimension.ToString() : "?") +
                      " flow=" + (GameFlow.Instance != null ? GameFlow.Instance.State.ToString() : "?"));
        }

        private static void Finish()
        {
            Cleanup();
            if (Application.isBatchMode)
            {
                EditorApplication.Exit(0);
            }
        }

        private static void Cleanup()
        {
            _step = Step.Done;
            SessionState.SetBool(PlayModePendingKey, false);
            if (_subscribed)
            {
                EditorApplication.update -= TickPlayMode;
                _subscribed = false;
            }
        }
    }
}
