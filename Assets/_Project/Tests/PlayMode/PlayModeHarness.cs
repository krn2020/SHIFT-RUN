using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using NUnit.Framework;
using ShiftRun.Core;
using ShiftRun.Dimensions;
using ShiftRun.Input;
using ShiftRun.Player;
using ShiftRun.Save;
using ShiftRun.Scoring;
using ShiftRun.Track;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace ShiftRun.Tests.PlayMode
{
    /// <summary>
    /// Shared scene rig for PlayMode tests. Builds minimal gameplay objects with default configs,
    /// exposes reflection helpers for [SerializeField] dependencies and guarantees cleanup.
    /// </summary>
    internal sealed class PlayModeHarness
    {
        private readonly List<GameObject> _roots = new List<GameObject>();
        private readonly List<UnityEngine.Object> _assets = new List<UnityEngine.Object>();

        // ------------------------------------------------------------------ reflection

        public static void SetField(object target, string fieldName, object value)
        {
            FieldInfo field = FindField(target.GetType(), fieldName);
            if (field == null)
            {
                throw new ArgumentException($"Field '{fieldName}' was not found on {target.GetType().Name}.");
            }

            field.SetValue(target, value);
        }

        public static T GetField<T>(object target, string fieldName)
        {
            FieldInfo field = FindField(target.GetType(), fieldName);
            if (field == null)
            {
                throw new ArgumentException($"Field '{fieldName}' was not found on {target.GetType().Name}.");
            }

            return (T)field.GetValue(target);
        }

        private static FieldInfo FindField(Type type, string fieldName)
        {
            while (type != null)
            {
                FieldInfo field = type.GetField(fieldName, BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public);
                if (field != null)
                {
                    return field;
                }

                type = type.BaseType;
            }

            return null;
        }

        // ------------------------------------------------------------------ creation

        public T Config<T>() where T : ScriptableObject
        {
            T asset = ScriptableObject.CreateInstance<T>();
            _assets.Add(asset);
            return asset;
        }

        public void Track(GameObject root)
        {
            if (root != null && !_roots.Contains(root))
            {
                _roots.Add(root);
            }
        }

        public GameObject Root(string name)
        {
            var go = new GameObject(name);
            _roots.Add(go);
            return go;
        }

        public GameObject InactiveRoot(string name)
        {
            var go = new GameObject(name);
            go.SetActive(false);
            _roots.Add(go);
            return go;
        }

        public GameObject CreateFloor()
        {
            GameObject go = Root("[Floor]");
            go.transform.position = new Vector3(0f, -0.5f, 400f);
            var box = go.AddComponent<BoxCollider>();
            box.size = new Vector3(40f, 1f, 1400f);
            return go;
        }

        public GameFlow CreateFlow(float countdownDuration = 0f)
        {
            GameObject go = InactiveRoot("[GameFlow]");
            var flow = go.AddComponent<GameFlow>();
            SetField(flow, "countdownDuration", countdownDuration);
            SetField(flow, "autoStartCountdown", false);
            go.SetActive(true);
            return flow;
        }

        public InputManager CreateInputManager(InputConfig config = null)
        {
            GameObject go = InactiveRoot("[InputManager]");
            var input = go.AddComponent<InputManager>();
            SetField(input, "config", config ?? Config<InputConfig>());
            go.SetActive(true);
            return input;
        }

        public RunnerController CreateRunner(Vector3 position, RunnerConfig config = null)
        {
            config = config ?? Config<RunnerConfig>();
            GameObject go = InactiveRoot("Runner");
            go.transform.position = position;
            go.AddComponent<CharacterController>();
            var runner = go.AddComponent<RunnerController>();
            SetField(runner, "config", config);
            go.SetActive(true);
            Physics.SyncTransforms();
            return runner;
        }

        public DimensionController CreateDimensionController(DimensionConfig config, RunnerController runner, TrackDirector trackDirector = null)
        {
            GameObject go = InactiveRoot("[DimensionController]");
            var controller = go.AddComponent<DimensionController>();
            SetField(controller, "config", config ?? Config<DimensionConfig>());
            SetField(controller, "runner", runner);
            SetField(controller, "trackDirector", trackDirector);
            go.SetActive(true);
            return controller;
        }

        public ScoreManager CreateScoreManager(ScoreConfig config, RunnerController runner, GameFlow flow)
        {
            GameObject go = InactiveRoot("[ScoreManager]");
            var score = go.AddComponent<ScoreManager>();
            SetField(score, "config", config ?? Config<ScoreConfig>());
            SetField(score, "runner", runner);
            SetField(score, "gameFlow", flow);
            go.SetActive(true);
            return score;
        }

        public TrackDirector CreateTrackDirector(TrackSequence sequence, RunnerController runner)
        {
            GameObject go = InactiveRoot("[TrackDirector]");
            var director = go.AddComponent<TrackDirector>();
            SetField(director, "sequence", sequence);
            SetField(director, "trackRoot", null);
            SetField(director, "runner", runner);
            go.SetActive(true);
            return director;
        }

        public DimensionObject CreateDimensionObject(string name, Vector3 position, Vector3 size, DimensionMask activeIn, bool isTrigger = false)
        {
            GameObject go = InactiveRoot(name);
            go.transform.position = position;
            var box = go.AddComponent<BoxCollider>();
            box.size = size;
            box.isTrigger = isTrigger;
            var dimensionObject = go.AddComponent<DimensionObject>();
            SetField(dimensionObject, "activeIn", activeIn);
            go.SetActive(true);
            Physics.SyncTransforms();
            return dimensionObject;
        }

        public SegmentDefinition CreateSegmentDefinition(string id, float length, bool allowShift, DimensionMask allowed, SegmentTag tags = SegmentTag.None)
        {
            SegmentDefinition definition = Config<SegmentDefinition>();
            SetField(definition, "segmentId", id);
            SetField(definition, "displayName", id);
            SetField(definition, "length", length);
            SetField(definition, "allowShift", allowShift);
            SetField(definition, "allowedDimensions", allowed);
            SetField(definition, "tags", tags);
            return definition;
        }

        /// <summary>Creates an inactive template object that TrackDirector can clone as a segment.</summary>
        public TrackSegment CreateSegmentTemplate(string name, SegmentDefinition definition)
        {
            GameObject go = InactiveRoot(name);
            var segment = go.AddComponent<TrackSegment>();
            SetField(segment, "definition", definition);
            return segment;
        }

        public TrackSequence CreateSequence(params TrackSegment[] segments)
        {
            TrackSequence sequence = Config<TrackSequence>();
            SetField(sequence, "segments", new List<TrackSegment>(segments));
            return sequence;
        }

        public GameObject CreateTriggerModule(string name, Vector3 position, Vector3 size, Action<GameObject> configure = null)
        {
            GameObject go = InactiveRoot(name);
            go.transform.position = position;
            var box = go.AddComponent<BoxCollider>();
            box.isTrigger = true;
            box.size = size;
            configure?.Invoke(go);
            go.SetActive(true);
            Physics.SyncTransforms();
            return go;
        }

        // ------------------------------------------------------------------ coroutines

        public IEnumerator StartRunning(GameFlow flow)
        {
            yield return null;
            flow.BeginCountdown();
            float deadline = Time.realtimeSinceStartup + 3f;
            while (flow.State != GameState.Running && Time.realtimeSinceStartup < deadline)
            {
                yield return null;
            }

            Assert.AreEqual(GameState.Running, flow.State, "GameFlow did not reach Running.");
        }

        public static IEnumerator WaitScaled(float seconds, float timeoutSeconds = 8f)
        {
            float start = Time.time;
            float deadline = Time.realtimeSinceStartup + timeoutSeconds;
            while (Time.time - start < seconds && Time.realtimeSinceStartup < deadline)
            {
                yield return null;
            }
        }

        public static IEnumerator WaitUntil(Func<bool> predicate, float timeoutSeconds = 3f, string message = null)
        {
            float deadline = Time.realtimeSinceStartup + timeoutSeconds;
            while (!predicate() && Time.realtimeSinceStartup < deadline)
            {
                yield return null;
            }

            Assert.IsTrue(predicate(), message ?? "Condition was not met in time.");
        }

        public static IEnumerator LoadScene(string sceneName)
        {
            AsyncOperation operation = SceneManager.LoadSceneAsync(sceneName, LoadSceneMode.Single);
            Assert.IsNotNull(operation, $"Scene '{sceneName}' is not available in Build Settings.");
            while (!operation.isDone)
            {
                yield return null;
            }

            yield return null;
        }

        /// <summary>Unloads every loaded scene and leaves one empty active scene for the next test.</summary>
        public static IEnumerator ResetToEmptyScene()
        {
            Time.timeScale = 1f;
            Scene cleanup = SceneManager.CreateScene("PlayModeCleanup");
            SceneManager.SetActiveScene(cleanup);
            for (int i = SceneManager.sceneCount - 1; i >= 0; i--)
            {
                Scene scene = SceneManager.GetSceneAt(i);
                if (scene == cleanup || !scene.isLoaded || !scene.IsValid() || scene.name == "DontDestroyOnLoad")
                {
                    continue;
                }

                AsyncOperation unload = SceneManager.UnloadSceneAsync(scene);
                while (unload != null && !unload.isDone)
                {
                    yield return null;
                }
            }

            yield return null;
        }

        // ------------------------------------------------------------------ player prefs

        public static (bool hadScore, int score, bool hadDistance, float distance) BackupBest()
        {
            return (
                PlayerPrefs.HasKey(SaveKeys.BestScore),
                PlayerPrefs.GetInt(SaveKeys.BestScore, 0),
                PlayerPrefs.HasKey(SaveKeys.BestDistance),
                PlayerPrefs.GetFloat(SaveKeys.BestDistance, 0f));
        }

        public static void RestoreBest((bool hadScore, int score, bool hadDistance, float distance) backup)
        {
            if (backup.hadScore)
            {
                PlayerPrefs.SetInt(SaveKeys.BestScore, backup.score);
            }
            else
            {
                PlayerPrefs.DeleteKey(SaveKeys.BestScore);
            }

            if (backup.hadDistance)
            {
                PlayerPrefs.SetFloat(SaveKeys.BestDistance, backup.distance);
            }
            else
            {
                PlayerPrefs.DeleteKey(SaveKeys.BestDistance);
            }

            PlayerPrefs.Save();
        }

        public static void ClearBest()
        {
            PlayerPrefs.DeleteKey(SaveKeys.BestScore);
            PlayerPrefs.DeleteKey(SaveKeys.BestDistance);
            PlayerPrefs.Save();
        }

        // ------------------------------------------------------------------ cleanup

        public void Dispose()
        {
            Time.timeScale = 1f;
            for (int i = _roots.Count - 1; i >= 0; i--)
            {
                if (_roots[i] != null)
                {
                    UnityEngine.Object.DestroyImmediate(_roots[i]);
                }
            }

            _roots.Clear();
            for (int i = _assets.Count - 1; i >= 0; i--)
            {
                if (_assets[i] != null)
                {
                    UnityEngine.Object.DestroyImmediate(_assets[i]);
                }
            }

            _assets.Clear();
        }
    }
}
