using System.Collections.Generic;
using ShiftRun.CameraSystem;
using ShiftRun.Core;
using ShiftRun.Dimensions;
using ShiftRun.Input;
using ShiftRun.Player;
using ShiftRun.Scoring;
using ShiftRun.Track;
using ShiftRun.UI;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;

namespace ShiftRun.EditorTools
{
    /// <summary>Builds and saves the three MVP scenes: Bootstrap, MainMenu and NeonDistrict_Prototype.</summary>
    internal static class BuilderScenes
    {
        private const string GameplaySceneName = "NeonDistrict_Prototype";
        private const string MainMenuSceneName = "MainMenu";
        private const string PostFxPath = ProjectBuilder.DataDir + "/PostFx/NeonDistrictPostFx.asset";

        // ------------------------------------------------------------------ scenes

        public static void BuildGameplayScene(BuilderMaterials materials, BuilderConfigs configs, TrackSequence sequence, GameObject runnerPrefab, TMP_FontAsset font, Sprite circleSprite)
        {
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            ConfigureEnvironment(
                ambient: new Color(0.16f, 0.22f, 0.30f),
                fog: new Color(0.05f, 0.09f, 0.14f),
                background: new Color(0.03f, 0.05f, 0.09f),
                fogDensity: 0.011f);

            Light keyLight = CreateDirectionalLight("Key Light", new Vector3(50f, -28f, 0f), new Color(0.72f, 0.86f, 1f), 1.25f, LightShadows.Soft, 60f);
            CreatePointLight("Fill Light Magenta", new Vector3(-5.5f, 4.6f, -2.5f), new Color(1f, 0.25f, 0.75f), 7f, 22f);
            CreatePointLight("Fill Light Cyan", new Vector3(5.5f, 4.2f, 1.5f), new Color(0.2f, 0.8f, 1f), 6f, 20f);

            // Track runtime container and runner.
            var trackRoot = new GameObject("[Track Runtime]");
            trackRoot.transform.SetParent(null, false);

            var runnerObject = (GameObject)PrefabUtility.InstantiatePrefab(runnerPrefab);
            if (runnerObject == null)
            {
                throw new System.InvalidOperationException("Could not instantiate Runner.prefab.");
            }

            runnerObject.name = "Runner";
            runnerObject.transform.position = Vector3.zero;
            runnerObject.transform.rotation = Quaternion.identity;
            var runner = runnerObject.GetComponent<RunnerController>();
            if (runner == null)
            {
                throw new System.InvalidOperationException("Runner.prefab has no RunnerController.");
            }

            // Camera.
            Camera camera = CreateGameplayCamera(runner.transform, new Vector3(0f, 4.9f, -7.6f), new Vector3(0f, 1.1f, 8f), 64f);
            CreatePostFxVolume();

            // Systems.
            var systems = new GameObject("[Systems]");

            var flow = systems.AddComponent<GameFlow>();
            BuilderUtil.Set(flow, "countdownDuration", 1.4f);
            BuilderUtil.Set(flow, "gameplaySceneName", GameplaySceneName);
            BuilderUtil.Set(flow, "mainMenuSceneName", MainMenuSceneName);
            BuilderUtil.SetBool(flow, "autoStartCountdown", true);

            var input = systems.AddComponent<InputManager>();
            BuilderUtil.Set(input, "config", configs.Input);

            var trackDirector = systems.AddComponent<TrackDirector>();
            BuilderUtil.Set(trackDirector, "sequence", sequence);
            BuilderUtil.Set(trackDirector, "trackRoot", trackRoot.transform);
            BuilderUtil.Set(trackDirector, "runner", runner);

            var dimensions = systems.AddComponent<DimensionController>();
            BuilderUtil.Set(dimensions, "config", configs.Dimension);
            BuilderUtil.Set(dimensions, "runner", runner);
            BuilderUtil.Set(dimensions, "trackDirector", trackDirector);

            var theme = systems.AddComponent<WorldThemeController>();
            BuilderUtil.Set(theme, "dimensionController", dimensions);
            BuilderUtil.Set(theme, "dimensionConfig", configs.Dimension);
            BuilderUtil.Set(theme, "targetCamera", camera);
            BuilderUtil.Set(theme, "keyLight", keyLight);

            var score = systems.AddComponent<ScoreManager>();
            BuilderUtil.Set(score, "config", configs.Score);
            BuilderUtil.Set(score, "runner", runner);
            BuilderUtil.Set(score, "gameFlow", flow);

            // UI and EventSystem.
            BuilderUi.CreateGameplayUi(flow, runner, score, dimensions, trackDirector, font, circleSprite);
            CreateEventSystem();

            if (!EditorSceneManager.SaveScene(scene, ProjectBuilder.GameplayScenePath))
            {
                throw new System.InvalidOperationException("Failed to save gameplay scene.");
            }
        }

        public static void BuildMainMenuScene(BuilderMaterials materials, BuilderConfigs configs, GameObject runnerPrefab, TMP_FontAsset font, Sprite circleSprite)
        {
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            ConfigureEnvironment(
                ambient: new Color(0.13f, 0.17f, 0.27f),
                fog: new Color(0.04f, 0.06f, 0.12f),
                background: new Color(0.02f, 0.03f, 0.065f),
                fogDensity: 0.013f);

            CreateDirectionalLight("Key Light", new Vector3(48f, -32f, 0f), new Color(0.72f, 0.86f, 1f), 1.3f, LightShadows.Soft, 60f);
            CreatePointLight("Rim Light Violet", new Vector3(-4.5f, 3.4f, -1.5f), new Color(0.7f, 0.3f, 1f), 8f, 16f);
            CreatePointLight("Rim Light Amber", new Vector3(3.6f, 2.2f, 2.5f), new Color(1f, 0.5f, 0.15f), 5f, 12f);

            var cameraObject = new GameObject("Main Camera");
            cameraObject.tag = "MainCamera";
            var camera = cameraObject.AddComponent<Camera>();
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = new Color(0.02f, 0.03f, 0.065f);
            camera.fieldOfView = 46f;
            camera.nearClipPlane = 0.1f;
            camera.farClipPlane = 130f;
            camera.allowHDR = true;
            camera.allowMSAA = true;
            cameraObject.AddComponent<AudioListener>();
            cameraObject.transform.position = new Vector3(3.1f, 2.75f, -7.4f);
            cameraObject.transform.rotation = Quaternion.LookRotation(new Vector3(-0.9f, 1.7f, 2.6f) - cameraObject.transform.position, Vector3.up);

            BuildMenuDiorama(materials);
            BuilderUi.CreateMainMenuUi(font, circleSprite);
            CreateEventSystem();

            if (!EditorSceneManager.SaveScene(scene, ProjectBuilder.MainMenuScenePath))
            {
                throw new System.InvalidOperationException("Failed to save main menu scene.");
            }
        }

        public static void BuildBootstrapScene()
        {
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            ConfigureEnvironment(
                ambient: new Color(0.05f, 0.07f, 0.10f),
                fog: new Color(0.02f, 0.03f, 0.05f),
                background: new Color(0.02f, 0.03f, 0.05f),
                fogDensity: 0f);

            var cameraObject = new GameObject("Bootstrap Camera");
            cameraObject.tag = "MainCamera";
            var camera = cameraObject.AddComponent<Camera>();
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = new Color(0.02f, 0.03f, 0.05f);
            cameraObject.AddComponent<AudioListener>();
            cameraObject.transform.position = new Vector3(0f, 4f, -8f);

            var bootstrapRoot = new GameObject("[Bootstrap]");
            var bootstrap = bootstrapRoot.AddComponent<GameBootstrap>();
            BuilderUtil.Set(bootstrap, "mainMenuSceneName", MainMenuSceneName);

            if (!EditorSceneManager.SaveScene(scene, ProjectBuilder.BootstrapScenePath))
            {
                throw new System.InvalidOperationException("Failed to save bootstrap scene.");
            }
        }

        public static void ApplyBuildSettings()
        {
            var scenes = new List<EditorBuildSettingsScene>
            {
                new EditorBuildSettingsScene(ProjectBuilder.BootstrapScenePath, true),
                new EditorBuildSettingsScene(ProjectBuilder.MainMenuScenePath, true),
                new EditorBuildSettingsScene(ProjectBuilder.GameplayScenePath, true)
            };
            EditorBuildSettings.scenes = scenes.ToArray();
        }

        // ------------------------------------------------------------------ helpers

        private static void ConfigureEnvironment(Color ambient, Color fog, Color background, float fogDensity)
        {
            RenderSettings.skybox = null;
            RenderSettings.ambientMode = AmbientMode.Flat;
            RenderSettings.ambientLight = ambient;
            RenderSettings.fog = fogDensity > 0f;
            RenderSettings.fogMode = FogMode.ExponentialSquared;
            RenderSettings.fogColor = fog;
            RenderSettings.fogDensity = fogDensity;
            RenderSettings.reflectionIntensity = 0.4f;
        }

        private static Light CreateDirectionalLight(string name, Vector3 euler, Color color, float intensity, LightShadows shadows, float shadowStrength)
        {
            var go = new GameObject(name);
            go.transform.rotation = Quaternion.Euler(euler);
            var light = go.AddComponent<Light>();
            light.type = LightType.Directional;
            light.color = color;
            light.intensity = intensity;
            light.shadows = shadows;
            light.shadowStrength = shadowStrength;
            light.shadowBias = 0.05f;
            light.shadowNormalBias = 0.4f;
            return light;
        }

        private static Light CreatePointLight(string name, Vector3 position, Color color, float intensity, float range)
        {
            var go = new GameObject(name);
            go.transform.position = position;
            var light = go.AddComponent<Light>();
            light.type = LightType.Point;
            light.color = color;
            light.intensity = intensity;
            light.range = range;
            light.shadows = LightShadows.None;
            return light;
        }

        private static Camera CreateGameplayCamera(Transform target, Vector3 offset, Vector3 lookAtOffset, float fieldOfView)
        {
            var go = new GameObject("Main Camera");
            go.tag = "MainCamera";
            var camera = go.AddComponent<Camera>();
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = new Color(0.03f, 0.05f, 0.09f);
            camera.fieldOfView = fieldOfView;
            camera.nearClipPlane = 0.1f;
            camera.farClipPlane = 150f;
            camera.allowHDR = true;
            camera.allowMSAA = true;
            go.AddComponent<AudioListener>();

            var extra = go.AddComponent<UniversalAdditionalCameraData>();
            extra.renderPostProcessing = true;

            go.transform.position = target.position + offset;
            go.transform.rotation = Quaternion.LookRotation(target.position + lookAtOffset - go.transform.position, Vector3.up);

            var follow = go.AddComponent<FollowCamera>();
            BuilderUtil.Set(follow, "target", target);
            BuilderUtil.Set(follow, "offset", offset);
            BuilderUtil.Set(follow, "lookAtOffset", lookAtOffset);
            BuilderUtil.Set(follow, "smoothTime", 0.12f);
            BuilderUtil.Set(follow, "verticalSmoothTime", 0.38f);
            BuilderUtil.SetBool(follow, "snapOnStart", true);
            return camera;
        }

        private static void CreatePostFxVolume()
        {
            BuilderUtil.EnsureFolder(ProjectBuilder.DataDir + "/PostFx");
            VolumeProfile profile = AssetDatabase.LoadAssetAtPath<VolumeProfile>(PostFxPath);
            if (profile == null)
            {
                profile = ScriptableObject.CreateInstance<VolumeProfile>();
                AssetDatabase.CreateAsset(profile, PostFxPath);
            }

            if (!profile.TryGet(out Bloom bloom))
            {
                bloom = profile.Add<Bloom>(true);
                if (!AssetDatabase.Contains(bloom))
                {
                    AssetDatabase.AddObjectToAsset(bloom, profile);
                }
            }

            bloom.active = true;
            bloom.intensity.Override(0.85f);
            bloom.threshold.Override(0.9f);
            bloom.scatter.Override(0.72f);
            EditorUtility.SetDirty(bloom);
            EditorUtility.SetDirty(profile);

            var go = new GameObject("Global Volume");
            var volume = go.AddComponent<Volume>();
            volume.isGlobal = true;
            volume.priority = 0f;
            volume.sharedProfile = profile;
        }

        private static void CreateEventSystem()
        {
            var go = new GameObject("[EventSystem]");
            go.AddComponent<EventSystem>();
            go.AddComponent<InputSystemUIInputModule>();
        }

        // ------------------------------------------------------------------ main menu diorama

        private static void BuildMenuDiorama(BuilderMaterials m)
        {
            var root = new GameObject("[Diorama]");
            Transform t = root.transform;

            // Elevated stage with curbs and lane guides.
            BuilderUtil.CreateVisual(PrimitiveType.Cube, "StageSlab", t, new Vector3(0f, -0.25f, 4.4f), new Vector3(8.2f, 0.5f, 17f), m.TrackConcrete);
            BuilderUtil.CreateVisual(PrimitiveType.Cube, "CurbL", t, new Vector3(-4.3f, 0.28f, 4.4f), new Vector3(0.55f, 0.75f, 17f), m.BuildingDark);
            BuilderUtil.CreateVisual(PrimitiveType.Cube, "CurbR", t, new Vector3(4.3f, 0.28f, 4.4f), new Vector3(0.55f, 0.75f, 17f), m.BuildingDark);
            BuilderUtil.CreateVisual(PrimitiveType.Cube, "CurbGlowL", t, new Vector3(-4.0f, 0.69f, 4.4f), new Vector3(0.08f, 0.05f, 17f), m.NeonCyan);
            BuilderUtil.CreateVisual(PrimitiveType.Cube, "CurbGlowR", t, new Vector3(4.0f, 0.69f, 4.4f), new Vector3(0.08f, 0.05f, 17f), m.NeonCyan);
            BuilderUtil.CreateVisual(PrimitiveType.Cube, "LaneLineL", t, new Vector3(-1f, 0.016f, 4.4f), new Vector3(0.08f, 0.03f, 16.4f), m.TrackEdge);
            BuilderUtil.CreateVisual(PrimitiveType.Cube, "LaneLineR", t, new Vector3(1f, 0.016f, 4.4f), new Vector3(0.08f, 0.03f, 16.4f), m.TrackEdge);

            // Neon arch behind the runner.
            BuilderUtil.CreateVisual(PrimitiveType.Cube, "ArchPylonL", t, new Vector3(-3.2f, 2.2f, 3.4f), new Vector3(0.24f, 4.4f, 0.3f), m.NeonCyan);
            BuilderUtil.CreateVisual(PrimitiveType.Cube, "ArchPylonR", t, new Vector3(3.2f, 2.2f, 3.4f), new Vector3(0.24f, 4.4f, 0.3f), m.NeonCyan);
            BuilderUtil.CreateVisual(PrimitiveType.Cube, "ArchBeam", t, new Vector3(0f, 4.38f, 3.4f), new Vector3(6.6f, 0.22f, 0.3f), m.NeonMagenta);
            BuilderUtil.CreateVisual(PrimitiveType.Cube, "ArchBeacon", t, new Vector3(0f, 4.38f, 3.2f), new Vector3(0.5f, 0.5f, 0.5f), m.NeonAmber, Quaternion.Euler(0f, 0f, 45f));

            // Runner showcase pose (visual only: no RunnerController, so nothing moves in the menu).
            var runner = new GameObject("RunnerDiorama");
            runner.transform.SetParent(t, false);
            runner.transform.localPosition = new Vector3(-1.65f, 0f, 1.25f);
            runner.transform.localRotation = Quaternion.Euler(0f, 12f, 0f);
            BuilderPrefabs.CreateRunnerVisual(runner.transform, m);

            // Floating Echo shards around the diorama.
            Vector3[] shardPositions =
            {
                new Vector3(-2.8f, 1.8f, 2.5f), new Vector3(-2.25f, 2.65f, 2.9f), new Vector3(-0.45f, 2.35f, 2.6f),
                new Vector3(1.15f, 1.55f, 1.7f), new Vector3(2.35f, 2.75f, 2.2f), new Vector3(1.9f, 3.35f, 3.1f),
                new Vector3(-0.9f, 3.3f, 3.3f), new Vector3(2.85f, 1.35f, 0.7f)
            };
            for (int i = 0; i < shardPositions.Length; i++)
            {
                BuilderUtil.CreateVisual(PrimitiveType.Cube, "MenuShard" + i, t, shardPositions[i],
                    new Vector3(0.34f, 0.34f, 0.34f), m.Shard, Quaternion.Euler(20f * i, 45f, 45f));
            }

            // Neon city backdrop on both sides and ahead.
            var rng = new System.Random(4242);
            for (int side = -1; side <= 1; side += 2)
            {
                float z = 3.4f;
                while (z < 34f)
                {
                    float depth = Next(rng, 3.6f, 6.4f);
                    float width = Next(rng, 3.0f, 5.2f);
                    float height = Next(rng, 7f, 20f);
                    float centerZ = z + depth * 0.5f;
                    float centerX = side * (6.4f + width * 0.5f + Next(rng, 0f, 2.6f));
                    Material body = rng.NextDouble() < 0.5 ? m.BuildingDark : m.BuildingMid;
                    BuilderUtil.CreateVisual(PrimitiveType.Cube, "MenuTower", t, new Vector3(centerX, height * 0.5f, centerZ), new Vector3(width, height, depth), body);
                    BuilderUtil.CreateVisual(PrimitiveType.Cube, "MenuTowerCap", t, new Vector3(centerX, height + 0.35f, centerZ), new Vector3(width * 0.6f, 0.7f, depth * 0.6f), m.BuildingDark);

                    float faceX = centerX - side * (width * 0.5f + 0.05f);
                    int windows = 2 + rng.Next(3);
                    for (int w = 0; w < windows; w++)
                    {
                        Material windowMat = w == 0 ? m.WindowWarm : (rng.NextDouble() < 0.5 ? m.NeonCyan : m.NeonViolet);
                        float wy = height * Next(rng, 0.28f, 0.78f);
                        float wz = centerZ + Next(rng, -depth * 0.3f, depth * 0.3f);
                        BuilderUtil.CreateVisual(PrimitiveType.Cube, "MenuWindow", t, new Vector3(faceX, wy, wz), new Vector3(0.08f, Next(rng, 0.6f, 1.1f), Next(rng, 1.4f, 2.4f)), windowMat);
                    }

                    Material signMat = side < 0 ? m.NeonMagenta : m.NeonAmber;
                    BuilderUtil.CreateVisual(PrimitiveType.Cube, "MenuSign", t, new Vector3(faceX - side * 0.07f, height * Next(rng, 0.55f, 0.8f), centerZ + Next(rng, -depth * 0.25f, depth * 0.25f)),
                        new Vector3(0.14f, Next(rng, 2.2f, 4.2f), Next(rng, 0.35f, 0.6f)), signMat);
                    z += depth + Next(rng, 1.4f, 3.2f);
                }
            }

            // Far skyline closing the horizon.
            for (int i = 0; i < 7; i++)
            {
                float x = -16f + i * 5.3f + Next(rng, -1f, 1f);
                float z = 30f + Next(rng, 0f, 10f);
                float height = Next(rng, 10f, 26f);
                BuilderUtil.CreateVisual(PrimitiveType.Cube, "MenuFarTower", t, new Vector3(x, height * 0.5f, z), new Vector3(Next(rng, 3.4f, 5.4f), height, 5f), m.BuildingDark);
                BuilderUtil.CreateVisual(PrimitiveType.Cube, "MenuFarGlow", t, new Vector3(x, height * Next(rng, 0.55f, 0.82f), z - 2.56f), new Vector3(1.2f, Next(rng, 0.5f, 1.4f), 0.08f),
                    rng.NextDouble() < 0.5 ? m.NeonCyan : m.NeonViolet);
            }

            // Elevated skybridge silhouette.
            BuilderUtil.CreateVisual(PrimitiveType.Cube, "SkyBridge", t, new Vector3(0f, 6.4f, 17f), new Vector3(22f, 0.45f, 2.2f), m.BuildingMid);
            BuilderUtil.CreateVisual(PrimitiveType.Cube, "SkyBridgeGlow", t, new Vector3(0f, 6.2f, 15.85f), new Vector3(22f, 0.07f, 0.08f), m.NeonAmber);
        }

        private static float Next(System.Random rng, float min, float max)
        {
            return min + (float)rng.NextDouble() * (max - min);
        }
    }
}
