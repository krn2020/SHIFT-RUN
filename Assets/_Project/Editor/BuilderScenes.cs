using System.Collections.Generic;
using ShiftRun.Art;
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
    /// <summary>
    /// Builds and saves the MVP scenes (Bootstrap, MainMenu, NeonDistrict_Prototype) and the
    /// editor-only ArtPreview showroom. All visual tuning comes from <see cref="ArtConfig"/>.
    /// </summary>
    internal static class BuilderScenes
    {
        private const string GameplaySceneName = "NeonDistrict_Prototype";
        private const string MainMenuSceneName = "MainMenu";
        private const string PostFxPath = ProjectBuilder.DataDir + "/PostFx/NeonDistrictPostFx.asset";

        public const string ArtPreviewScenePath = ProjectBuilder.ScenesDir + "/ArtPreview.unity";

        // ------------------------------------------------------------------ gameplay scene

        public static void BuildGameplayScene(BuilderMaterials materials, BuilderConfigs configs, TrackSequence sequence, GameObject runnerPrefab, TMP_FontAsset font, Sprite circleSprite)
        {
            ArtConfig art = configs.Art;
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            ConfigureEnvironment(
                ambient: new Color(0.34f, 0.35f, 0.35f),
                fog: new Color(0.14f, 0.16f, 0.17f),
                background: new Color(0.065f, 0.078f, 0.086f),
                fogDensity: 0.0085f);

            // Key light: cool moonlit tone. Warm amber + teal fills frame the city without HDR overblow.
            Light keyLight = CreateDirectionalLight("Key Light", new Vector3(52f, -34f, 0f), new Color(0.91f, 0.89f, 0.82f), 1.28f, LightShadows.Soft, 0.62f);
            CreatePointLight("Fill Light Amber", new Vector3(-5.6f, 4.4f, -2.6f), Color.Lerp(art.RealityAmber, Color.white, 0.12f), 5.5f, 18f);
            CreatePointLight("Fill Light Teal", new Vector3(5.8f, 4.0f, 1.5f), Color.Lerp(art.RealityTeal, Color.white, 0.08f), 4.6f, 18f);
            CreatePointLight("Rim Light Far", new Vector3(0f, 5.6f, 9f), Color.Lerp(art.RealityAmber, art.HazardOrange, 0.35f), 4.2f, 22f);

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

            // Camera (fixed portrait follow rig shared with FollowCameraPlayModeTests).
            Camera camera = CreateGameplayCamera(runner.transform, new Vector3(0f, 4.9f, -7.6f), new Vector3(0f, 1.1f, 8f), 64f, new Color(0.085f, 0.12f, 0.16f));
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

            AddShiftVfx(systems, materials, runner, dimensions);

            // UI and EventSystem.
            BuilderUi.CreateGameplayUi(flow, runner, score, dimensions, trackDirector, font, circleSprite);
            CreateEventSystem();

            if (!EditorSceneManager.SaveScene(scene, ProjectBuilder.GameplayScenePath))
            {
                throw new System.InvalidOperationException("Failed to save gameplay scene.");
            }
        }

        // ------------------------------------------------------------------ SHIFT VFX rig

        /// <summary>
        /// Creates the pooled world-space SHIFT transition rig: two LineRenderer rings (Sprites/Default
        /// + vertex colors), a track-edge curtain rig, a small particle burst and a short flash light.
        /// </summary>
        private static void AddShiftVfx(GameObject systems, BuilderMaterials m, RunnerController runner, DimensionController dimensions)
        {
            var vfxRoot = new GameObject("[Shift VFX]");
            vfxRoot.transform.SetParent(systems.transform, false);

            LineRenderer primary = CreateShiftRing("ShiftRingPrimary", vfxRoot.transform, m.VfxRing, 0.12f);
            LineRenderer secondary = CreateShiftRing("ShiftRingSecondary", vfxRoot.transform, m.VfxRing, 0.075f);

            var rig = new GameObject("ShiftFollowRig");
            rig.transform.SetParent(vfxRoot.transform, false);
            rig.transform.localPosition = new Vector3(0f, 0f, 3.6f);

            GameObject curtainL = Visual("ShiftCurtainLeft", rig.transform, new Vector3(-5.6f, 1.9f, 0f), new Vector3(2.8f, 3.8f, 0.02f), m.VfxCurtain);
            GameObject curtainR = Visual("ShiftCurtainRight", rig.transform, new Vector3(5.6f, 1.9f, 0f), new Vector3(2.8f, 3.8f, 0.02f), m.VfxCurtain);
            curtainL.SetActive(false);
            curtainR.SetActive(false);

            ParticleSystem sparks = CreateShiftSparks(vfxRoot.transform, m);

            Light flash = CreatePointLight("ShiftFlashLight", Vector3.zero, Color.white, 0f, 10f);
            flash.transform.SetParent(vfxRoot.transform, true);
            flash.enabled = false;

            var controller = systems.AddComponent<ShiftTransitionController>();
            BuilderUtil.Set(controller, "dimensionController", dimensions);
            BuilderUtil.Set(controller, "runner", runner);
            BuilderUtil.Set(controller, "artConfig", m.Art);
            BuilderUtil.Set(controller, "ringPrimary", primary);
            BuilderUtil.Set(controller, "ringSecondary", secondary);
            BuilderUtil.Set(controller, "followRig", rig.transform);
            BuilderUtil.Set(controller, "curtainLeft", curtainL.transform);
            BuilderUtil.Set(controller, "curtainRight", curtainR.transform);
            var curtainRenderers = new List<Object>
            {
                curtainL.GetComponent<Renderer>(),
                curtainR.GetComponent<Renderer>()
            };
            BuilderUtil.SetArray(controller, "curtainRenderers", curtainRenderers);
            BuilderUtil.Set(controller, "sparks", sparks);
            BuilderUtil.Set(controller, "flashLight", flash);
            BuilderUtil.Set(controller, "curtainSideX", 5.6f);
            BuilderUtil.Set(controller, "curtainForwardZ", 3.6f);
            BuilderUtil.Set(controller, "curtainBaseY", 1.9f);
        }

        private static LineRenderer CreateShiftRing(string ringName, Transform parent, Material material, float width)
        {
            GameObject go = BuilderUtil.CreateChild(ringName, parent);
            var ring = go.AddComponent<LineRenderer>();
            ring.sharedMaterial = material;
            ring.useWorldSpace = true;
            ring.loop = true;
            ring.positionCount = 40;
            ring.widthMultiplier = width;
            ring.numCornerVertices = 2;
            ring.numCapVertices = 2;
            ring.textureMode = LineTextureMode.Stretch;
            ring.alignment = LineAlignment.View;
            ring.shadowCastingMode = ShadowCastingMode.Off;
            ring.receiveShadows = false;
            ring.startColor = Color.white;
            ring.endColor = Color.white;
            ring.enabled = false;
            return ring;
        }

        private static ParticleSystem CreateShiftSparks(Transform parent, BuilderMaterials m)
        {
            GameObject go = BuilderUtil.CreateChild("ShiftSparks", parent);
            var ps = go.AddComponent<ParticleSystem>();
            var main = ps.main;
            main.loop = false;
            main.playOnAwake = false;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.startLifetime = new ParticleSystem.MinMaxCurve(0.3f, 0.65f);
            main.startSpeed = new ParticleSystem.MinMaxCurve(3f, 6.5f);
            main.startSize = new ParticleSystem.MinMaxCurve(0.05f, 0.12f);
            main.startColor = new ParticleSystem.MinMaxGradient(Color.white);
            main.gravityModifier = 0.35f;
            main.maxParticles = 64;

            var emission = ps.emission;
            emission.enabled = false;
            emission.rateOverTime = 0f;

            var shape = ps.shape;
            shape.enabled = true;
            shape.shapeType = ParticleSystemShapeType.Sphere;
            shape.radius = 0.35f;

            var renderer = go.GetComponent<ParticleSystemRenderer>();
            renderer.sharedMaterial = m.VfxSpark;
            renderer.renderMode = ParticleSystemRenderMode.Billboard;
            renderer.shadowCastingMode = ShadowCastingMode.Off;
            renderer.receiveShadows = false;
            return ps;
        }

        // ------------------------------------------------------------------ main menu scene

        public static void BuildMainMenuScene(BuilderMaterials materials, BuilderConfigs configs, GameObject runnerPrefab, TMP_FontAsset font, Sprite circleSprite)
        {
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            ConfigureEnvironment(
                ambient: new Color(0.31f, 0.33f, 0.43f),
                fog: new Color(0.105f, 0.11f, 0.18f),
                background: new Color(0.07f, 0.08f, 0.135f),
                fogDensity: 0.0115f);

            CreateDirectionalLight("Key Light", new Vector3(48f, -32f, 0f), new Color(0.80f, 0.86f, 1f), 1.28f, LightShadows.Soft, 0.6f);
            CreatePointLight("Rim Light Amber", new Vector3(-4.5f, 3.2f, -1.4f), Color.Lerp(configs.Art.RealityAmber, Color.white, 0.1f), 6.5f, 15f);
            CreatePointLight("Rim Light Cyan", new Vector3(3.8f, 2.4f, 2.4f), Color.Lerp(configs.Art.EchoCyan, Color.white, 0.1f), 5.2f, 14f);

            var cameraObject = new GameObject("Main Camera");
            cameraObject.tag = "MainCamera";
            var camera = cameraObject.AddComponent<Camera>();
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = new Color(0.07f, 0.08f, 0.135f);
            camera.fieldOfView = 46f;
            camera.nearClipPlane = 0.1f;
            camera.farClipPlane = 130f;
            camera.allowHDR = true;
            camera.allowMSAA = true;
            cameraObject.AddComponent<AudioListener>();
            cameraObject.transform.position = new Vector3(3.35f, 2.95f, -8.5f);
            cameraObject.transform.rotation = Quaternion.LookRotation(new Vector3(-0.8f, 1.6f, 2.8f) - cameraObject.transform.position, Vector3.up);

            BuildMenuDiorama(materials, configs.Art);
            BuilderUi.CreateMainMenuUi(font, circleSprite);
            CreateEventSystem();

            if (!EditorSceneManager.SaveScene(scene, ProjectBuilder.MainMenuScenePath))
            {
                throw new System.InvalidOperationException("Failed to save main menu scene.");
            }
        }

        // ------------------------------------------------------------------ bootstrap scene

        public static void BuildBootstrapScene()
        {
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            ConfigureEnvironment(
                ambient: new Color(0.07f, 0.08f, 0.11f),
                fog: new Color(0.03f, 0.035f, 0.055f),
                background: new Color(0.025f, 0.03f, 0.05f),
                fogDensity: 0f);

            var cameraObject = new GameObject("Bootstrap Camera");
            cameraObject.tag = "MainCamera";
            var camera = cameraObject.AddComponent<Camera>();
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = new Color(0.025f, 0.03f, 0.05f);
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

        // ------------------------------------------------------------------ art preview scene

        /// <summary>
        /// Editor-only showroom with all six obstacle types, telegraphs, the runner visual and both
        /// dimension layers. Not included in build settings; meant for look-dev screenshots.
        /// </summary>
        public static void BuildArtPreviewScene(BuilderMaterials materials, BuilderConfigs configs, TMP_FontAsset font)
        {
            ArtConfig art = configs.Art;
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            ConfigureEnvironment(
                ambient: new Color(0.38f, 0.38f, 0.36f),
                fog: new Color(0.12f, 0.13f, 0.14f),
                background: new Color(0.05f, 0.065f, 0.075f),
                fogDensity: 0.0045f);

            CreateDirectionalLight("Key Light", new Vector3(48f, -34f, 0f), new Color(0.90f, 0.94f, 0.99f), 1.35f, LightShadows.Soft, 0.55f);
            CreatePointLight("Warm Fill", new Vector3(-8.5f, 4.6f, 7f), Color.Lerp(art.RealityAmber, Color.white, 0.12f), 6f, 20f);
            CreatePointLight("Cool Fill", new Vector3(8.5f, 4.2f, 15f), Color.Lerp(art.RealityTeal, Color.white, 0.1f), 5.5f, 20f);
            CreatePointLight("Echo Fill", new Vector3(-7.5f, 4.2f, 16f), Color.Lerp(art.EchoLilac, Color.white, 0.25f), 4.5f, 18f);

            var cameraObject = new GameObject("Main Camera");
            cameraObject.tag = "MainCamera";
            var camera = cameraObject.AddComponent<Camera>();
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = new Color(0.075f, 0.105f, 0.14f);
            camera.fieldOfView = 52f;
            camera.nearClipPlane = 0.1f;
            camera.farClipPlane = 160f;
            camera.allowHDR = true;
            camera.allowMSAA = true;
            cameraObject.AddComponent<AudioListener>();
            var extra = cameraObject.AddComponent<UniversalAdditionalCameraData>();
            extra.renderPostProcessing = true;
            cameraObject.transform.position = new Vector3(0f, 8.6f, -8.2f);
            cameraObject.transform.rotation = Quaternion.LookRotation(new Vector3(0f, 1.5f, 13.0f) - cameraObject.transform.position, Vector3.up);
            CreatePostFxVolume();

            BuildPreviewStage(materials, configs, font, cameraObject.transform);

            if (!EditorSceneManager.SaveScene(scene, ArtPreviewScenePath))
            {
                throw new System.InvalidOperationException("Failed to save art preview scene.");
            }
        }

        private static void BuildPreviewStage(BuilderMaterials m, BuilderConfigs configs, TMP_FontAsset font, Transform cameraTransform)
        {
            ArtConfig art = configs.Art;
            var root = new GameObject("[ArtPreview]");
            Transform t = root.transform;

            // Showroom plaza (x -16..16, z -3..29) with a game-style runway strip in the foreground.
            BuilderUtil.CreateSolid(PrimitiveType.Cube, "PreviewPlaza", t, new Vector3(0f, -0.25f, 13f), new Vector3(32f, 0.5f, 32f), m.RealityConcrete);
            const float runwayStart = -3f;
            const float runwayEnd = 7.8f;
            float runwayCenter = (runwayStart + runwayEnd) * 0.5f;
            float runwayLength = runwayEnd - runwayStart;
            BuilderUtil.CreateSolid(PrimitiveType.Cube, "PreviewRunway", t, new Vector3(0f, -0.25f, runwayCenter), new Vector3(8.2f, 0.5f, runwayLength), m.RealityConcrete);
            Visual("PreviewDeckL", t, new Vector3(-2f, 0.006f, runwayCenter), new Vector3(1.9f, 0.02f, runwayLength - 0.2f), m.RealityDark);
            Visual("PreviewDeckC", t, new Vector3(0f, 0.006f, runwayCenter), new Vector3(1.9f, 0.02f, runwayLength - 0.2f), m.RealityWet);
            Visual("PreviewDeckR", t, new Vector3(2f, 0.006f, runwayCenter), new Vector3(1.9f, 0.02f, runwayLength - 0.2f), m.RealityMid);
            Visual("PreviewLaneL", t, new Vector3(-1f, 0.02f, runwayCenter), new Vector3(0.07f, 0.03f, runwayLength - 0.4f), m.RealityLine);
            Visual("PreviewLaneR", t, new Vector3(1f, 0.02f, runwayCenter), new Vector3(0.07f, 0.03f, runwayLength - 0.4f), m.RealityLine);
            Visual("PreviewInlayL", t, new Vector3(-3.08f, 0.018f, runwayCenter), new Vector3(0.1f, 0.025f, runwayLength - 0.5f), m.RealitySteel);
            Visual("PreviewInlayR", t, new Vector3(3.08f, 0.018f, runwayCenter), new Vector3(0.1f, 0.025f, runwayLength - 0.5f), m.RealitySteel);

            for (int side = -1; side <= 1; side += 2)
            {
                string tag = side < 0 ? "L" : "R";
                Visual("PreviewCurb" + tag, t, new Vector3(side * 4.02f, 0.3f, runwayCenter), new Vector3(0.5f, 0.8f, runwayLength), m.RealityDark);
                Visual("PreviewCurbCap" + tag, t, new Vector3(side * 4.02f, 0.74f, runwayCenter), new Vector3(0.62f, 0.09f, runwayLength), m.RealitySteel);
                Visual("PreviewCurbGlow" + tag, t, new Vector3(side * 3.74f, 0.71f, runwayCenter), new Vector3(0.06f, 0.06f, runwayLength), m.RealityLine);
                for (float z = -1f; z < runwayEnd - 0.8f; z += 2.8f)
                {
                    Visual("PreviewCurbStud" + tag, t, new Vector3(side * 3.73f, 0.26f, z), new Vector3(0.09f, 0.3f, 0.5f), m.NeonAmber);
                    Visual("PreviewCurbStudBack" + tag, t, new Vector3(side * 4.02f, 0.42f, z), new Vector3(0.54f, 0.08f, 0.14f), m.RealitySteel);
                }
            }

            for (int i = 0; i < 3; i++)
            {
                CreateChevron(t, "PreviewChevron" + i, new Vector3(0f, 0.032f, 0.2f + i * 2.6f), 0.84f, 0.36f, 0.06f, m.RealityLine);
            }

            // Six obstacle types in two depth layers. The tall overhead beam sits on the outer right column
            // so the far centre exhibit (oscillating barrier) stays visible; near row keeps a low silhouette in the middle.
            Transform gameplay = BuilderUtil.CreateChild("PreviewObstacles", t).transform;
            BuilderPrefabs.CreateLowHurdle(gameplay, m, -10f, 9f);
            BuilderPrefabs.CreateFullBlocker(gameplay, m, 0f, 9f);
            BuilderPrefabs.CreateOverheadBeam(gameplay, m, 10f, 9f);

            GameObject realityBarrier = BuilderPrefabs.CreateDimensionBarrier(gameplay, m, 21f, DimensionId.Reality);
            realityBarrier.transform.localPosition = new Vector3(-8.5f, 0f, 21f);
            BuilderPrefabs.CreateOscillatingBarrier(gameplay, m, 21f, 0f, 1.6f, 0f);
            GameObject echoBarrier = BuilderPrefabs.CreateDimensionBarrier(gameplay, m, 21f, DimensionId.Echo);
            echoBarrier.transform.localPosition = new Vector3(8.5f, 0f, 21f);

            // Floating shard pickups leading the eye into the exhibits.
            BuilderPrefabs.CreateShard(gameplay, m, -1.6f, 1.2f, 5.0f, 1);
            BuilderPrefabs.CreateShard(gameplay, m, 0f, 1.35f, 6.4f, 1);
            BuilderPrefabs.CreateShard(gameplay, m, 1.6f, 1.2f, 5.0f, 1);

            // Static runner showcase pose, three-quarter front to camera (no RunnerController: nothing moves).
            var runner = new GameObject("PreviewRunner");
            runner.transform.SetParent(t, false);
            runner.transform.localPosition = new Vector3(-1.5f, 0f, 2.0f);
            runner.transform.localRotation = Quaternion.Euler(0f, 155f, 0f);
            BuilderPrefabs.CreateRunnerVisual(runner.transform, m);

            // World-space captions above each exhibit (facing the preview camera). Reading order is left to right.
            CreatePreviewLabel(t, font, cameraTransform, "01 · ПРЫЖОК", "LOW HURDLE", new Vector3(-9.7f, 2.55f, 9.4f), art.HazardAmber, 1.95f, 5.8f);
            CreatePreviewLabel(t, font, cameraTransform, "02 · СМЕНА ПОЛОСЫ", "FULL BLOCKER", new Vector3(-3.35f, 2.6f, 9.4f), art.HazardRed, 1.85f, 5.4f);
            CreatePreviewLabel(t, font, cameraTransform, "03 · ПОДКАТ", "OVERHEAD BEAM", new Vector3(9.7f, 5.55f, 9.4f), art.HazardOrange, 1.95f, 5.8f);
            CreatePreviewLabel(t, font, cameraTransform, "04 · ТОЛЬКО В ЯВИ", "REALITY BARRIER", new Vector3(-10.2f, 6.15f, 21f), art.RealityTeal, 3.1f, 10.8f);
            CreatePreviewLabel(t, font, cameraTransform, "05 · ТАЙМИНГ", "OSCILLATING BARRIER", new Vector3(0f, 4.95f, 21f), art.HazardAmber, 3.1f, 11.4f);
            CreatePreviewLabel(t, font, cameraTransform, "06 · ТОЛЬКО В ЭХО", "ECHO BARRIER", new Vector3(10.2f, 6.15f, 21f), art.EchoCyan, 3.1f, 10.8f);
            CreatePreviewLabel(t, font, cameraTransform, "NEON DISTRICT · ART LOOK-DEV", "ЯВЬ / ЭХО · 6 ТИПОВ ПРЕПЯТСТВИЙ", new Vector3(0f, 8.65f, 3.0f), art.RealityAmber, 2.15f, 12.5f);

            BuildPreviewBackdrop(m, art, t);
        }

        private static void CreatePreviewLabel(Transform parent, TMP_FontAsset font, Transform cameraTransform, string heading, string sub, Vector3 position, Color accent, float fontSize, float width)
        {
            var go = new GameObject("Label_" + heading, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            go.transform.localPosition = position;
            Vector3 toCamera = cameraTransform.position - position;
            toCamera.y = 0f;
            if (toCamera.sqrMagnitude > 0.0001f)
            {
                // TMP world text faces its local -Z, so its forward points away from the camera.
                go.transform.localRotation = Quaternion.LookRotation(-toCamera.normalized, Vector3.up);
            }

            var tmp = go.AddComponent<TextMeshPro>();
            tmp.font = font;
            tmp.fontSize = fontSize;
            tmp.alignment = TextAlignmentOptions.Center;
            tmp.color = new Color(0.93f, 0.96f, 0.99f, 1f);
            tmp.rectTransform.sizeDelta = new Vector2(width, fontSize * 1.15f);
            tmp.text = $"<color=#{ColorUtility.ToHtmlStringRGB(accent)}><b>{heading}</b></color>\n<size=56%><color=#D7DEE4>{sub}</color></size>";
            tmp.ForceMeshUpdate();
        }

        private static void BuildPreviewBackdrop(BuilderMaterials m, ArtConfig art, Transform t)
        {
            var rng = new System.Random(9191);

            // Reality city and metro are deliberately grouped on the LEFT.
            float z = -3f;
            while (z < 50f)
            {
                float depth = Next(rng, 7f, 10f);
                float width = Next(rng, 4.8f, 7f);
                float height = Next(rng, 10f, 22f);
                float centerZ = z + depth * 0.5f;
                float centerX = -(11.5f + width * 0.5f + Next(rng, 0f, 3f));
                Material body = rng.NextDouble() < 0.5 ? m.RealityDark : m.RealityConcrete;
                Visual("PreviewRealityTower", t, new Vector3(centerX, height * 0.5f - 1.5f, centerZ),
                    new Vector3(width, height + 3f, depth), body);
                Visual("PreviewRealityCap", t, new Vector3(centerX, height + 1.4f, centerZ),
                    new Vector3(width * 0.7f, 0.45f, depth * 0.7f), m.RealitySteel);
                float faceX = centerX + width * 0.5f + 0.06f;
                for (int b = 0; b < 4; b++)
                {
                    Material window = b % 2 == 0 ? m.WindowWarm : m.WindowCool;
                    Visual("PreviewRealityWindow", t,
                        new Vector3(faceX, Next(rng, height * 0.3f, height * 0.84f), centerZ + Next(rng, -depth * 0.3f, depth * 0.3f)),
                        new Vector3(0.07f, 0.34f, Next(rng, 1.0f, 2.4f)), window);
                }
                z += depth + Next(rng, 2.5f, 4.5f);
            }

            // A compact metro carriage sits on a parallel line left of the runway.
            const float trainX = -7.6f;
            const float trainZ = 20f;
            Visual("PreviewMetroRailL", t, new Vector3(trainX - 0.78f, 0.1f, 22f), new Vector3(0.14f, 0.22f, 34f), m.RealitySteel);
            Visual("PreviewMetroRailR", t, new Vector3(trainX + 0.78f, 0.1f, 22f), new Vector3(0.14f, 0.22f, 34f), m.RealitySteel);
            Visual("PreviewTrainBody", t, new Vector3(trainX, 1.5f, trainZ), new Vector3(2.45f, 2.2f, 13f), m.RealityMid, null, true);
            Visual("PreviewTrainRoof", t, new Vector3(trainX, 2.68f, trainZ), new Vector3(2.25f, 0.2f, 12.6f), m.RealitySteel);
            for (int i = 0; i < 5; i++)
            {
                Visual("PreviewTrainWindow", t, new Vector3(trainX + 1.24f, 1.78f, trainZ - 5f + i * 2.45f),
                    new Vector3(0.04f, 0.7f, 1.55f), i % 2 == 0 ? m.WindowWarm : m.WindowCool);
            }
            Visual("PreviewTrainTailLightL", t, new Vector3(trainX - 0.8f, 0.88f, trainZ - 6.55f),
                new Vector3(0.18f, 0.25f, 0.06f), m.NeonCoral);
            Visual("PreviewTrainTailLightR", t, new Vector3(trainX + 0.8f, 0.88f, trainZ - 6.55f),
                new Vector3(0.18f, 0.25f, 0.06f), m.NeonCoral);

            // Echo isles, a stepped route, portal and citadel occupy the RIGHT.
            for (int i = 0; i < 5; i++)
            {
                float x = 7.4f + (i % 2) * 1.8f;
                float iz = 7f + i * 7.5f;
                float iy = 2.8f + (i % 3) * 0.7f;
                Visual("PreviewEchoStepBase", t, new Vector3(x, iy - 0.35f, iz), new Vector3(3.4f, 0.65f, 4.0f), m.EchoStone,
                    Quaternion.Euler(0f, i % 2 == 0 ? -8f : 8f, 0f));
                Visual("PreviewEchoStepTop", t, new Vector3(x, iy, iz), new Vector3(3.15f, 0.16f, 3.8f), m.EchoCyan);
                Visual("PreviewEchoStepGold", t, new Vector3(x, iy + 0.1f, iz - 1.88f), new Vector3(2.7f, 0.08f, 0.08f), m.EchoGold);
            }

            float castleX = 14f;
            float castleZ = 37f;
            Visual("PreviewCitadelIsland", t, new Vector3(castleX, 6.0f, castleZ), new Vector3(13.5f, 0.9f, 10f), m.EchoStone);
            Visual("PreviewCitadelKeep", t, new Vector3(castleX, 9.4f, castleZ), new Vector3(4.2f, 6.2f, 4.2f), m.EchoMauve);
            Visual("PreviewCitadelKeepCap", t, new Vector3(castleX, 12.7f, castleZ), new Vector3(2.7f, 0.5f, 2.7f), m.EchoLilac);
            for (int side = -1; side <= 1; side += 2)
            {
                for (int fore = -1; fore <= 1; fore += 2)
                {
                    float tx = castleX + side * 4.5f;
                    float tz = castleZ + fore * 3.0f;
                    Visual("PreviewCitadelTower", t, new Vector3(tx, 8.5f, tz), new Vector3(1.1f, 4.6f, 1.1f), m.EchoStone);
                    BuilderUtil.CreateVisual(PrimitiveType.Cylinder, "PreviewCitadelSpireBase", t,
                        new Vector3(tx, 10.95f, tz), new Vector3(0.62f, 0.52f, 0.62f), m.EchoGold);
                    BuilderUtil.CreateVisual(PrimitiveType.Cylinder, "PreviewCitadelSpireTip", t,
                        new Vector3(tx, 11.75f, tz), new Vector3(0.34f, 0.36f, 0.34f), m.EchoLilac);
                }
            }

            // Large circular portal ring facing the runner camera.
            const int ringSegments = 24;
            Vector3 portalCenter = new Vector3(9.5f, 6.6f, 26f);
            const float radius = 3.2f;
            for (int i = 0; i < ringSegments; i++)
            {
                float a0 = i / (float)ringSegments * Mathf.PI * 2f;
                float a1 = (i + 1) / (float)ringSegments * Mathf.PI * 2f;
                Vector3 p0 = portalCenter + new Vector3(Mathf.Cos(a0) * radius, Mathf.Sin(a0) * radius, 0f);
                Vector3 p1 = portalCenter + new Vector3(Mathf.Cos(a1) * radius, Mathf.Sin(a1) * radius, 0f);
                BuilderUtil.CreateBeam("PreviewPortalRim" + i, t, p0, p1, 0.11f, m.EchoCyan, false, 0.5f);
            }

            // Jagged seam at the world boundary (outside the gameplay curb).
            Vector3 seamPrev = new Vector3(5.2f, 0.6f, 2f);
            for (int i = 0; i < 5; i++)
            {
                Vector3 seamNext = new Vector3(5.3f + Mathf.Sin(i * 1.8f) * 0.28f, 8f + Mathf.Sin(i) * 1.2f, 6f + i * 8.8f);
                BuilderUtil.CreateBeam("PreviewRift" + i, t, seamPrev, seamNext, 0.1f, m.EchoCyan, false, 0.45f);
                seamPrev = seamNext;
            }

            // Quiet far skyline: only behind the Reality city, not mirrored behind the Echo citadel.
            for (int i = 0; i < 6; i++)
            {
                float x = -24f - i * 6.0f;
                float zFar = 50f + Next(rng, 0f, 8f);
                float height = Next(rng, 24f, 42f);
                Visual("PreviewFarTower", t, new Vector3(x, height * 0.5f - 3f, zFar),
                    new Vector3(Next(rng, 5f, 7.6f), height + 6f, 6f), m.RealityDark);
                Visual("PreviewFarGlow", t, new Vector3(x, height * 0.6f, zFar - 3.06f),
                    new Vector3(1.5f, 0.9f, 0.08f), m.WindowWarm);
            }
        }

        // ------------------------------------------------------------------ helpers

        private static GameObject Visual(string name, Transform parent, Vector3 position, Vector3 scale, Material material, Quaternion? rotation = null, bool castShadows = false)
        {
            return BuilderUtil.CreateVisual(PrimitiveType.Cube, name, parent, position, scale, material, rotation, castShadows);
        }

        private static void CreateChevron(Transform parent, string name, Vector3 center, float width, float depth, float thickness, Material material)
        {
            Vector3 apex = center + new Vector3(0f, 0f, depth * 0.5f);
            BuilderUtil.CreateBeam(name + "_L", parent, center + new Vector3(-width * 0.5f, 0f, -depth * 0.5f), apex, thickness, material, false, 0.45f);
            BuilderUtil.CreateBeam(name + "_R", parent, center + new Vector3(width * 0.5f, 0f, -depth * 0.5f), apex, thickness, material, false, 0.45f);
        }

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

        private static Camera CreateGameplayCamera(Transform target, Vector3 offset, Vector3 lookAtOffset, float fieldOfView, Color backgroundColor)
        {
            var go = new GameObject("Main Camera");
            go.tag = "MainCamera";
            var camera = go.AddComponent<Camera>();
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = backgroundColor;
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

            // Restrained bloom: only hot emissive accents glow; HDR threshold keeps the city readable.
            bloom.active = true;
            bloom.intensity.Override(0.28f);
            bloom.threshold.Override(1.22f);
            bloom.scatter.Override(0.48f);
            EditorUtility.SetDirty(bloom);

            // ACES tone mapping keeps saturated HDR emission (amber / teal / cyan / violet) from clipping to white.
            if (!profile.TryGet(out Tonemapping toneMapping))
            {
                toneMapping = profile.Add<Tonemapping>(true);
                if (!AssetDatabase.Contains(toneMapping))
                {
                    AssetDatabase.AddObjectToAsset(toneMapping, profile);
                }
            }

            toneMapping.active = true;
            toneMapping.mode.Override(TonemappingMode.ACES);
            EditorUtility.SetDirty(toneMapping);

            // Gentle grade: lift the midtones a little so the wet deck and silhouettes stay readable on mobile.
            if (!profile.TryGet(out ColorAdjustments colorAdjustments))
            {
                colorAdjustments = profile.Add<ColorAdjustments>(true);
                if (!AssetDatabase.Contains(colorAdjustments))
                {
                    AssetDatabase.AddObjectToAsset(colorAdjustments, profile);
                }
            }

            colorAdjustments.active = true;
            colorAdjustments.postExposure.Override(0.18f);
            colorAdjustments.contrast.Override(7f);
            colorAdjustments.saturation.Override(-4f);
            EditorUtility.SetDirty(colorAdjustments);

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

        private static void BuildMenuDiorama(BuilderMaterials m, ArtConfig art)
        {
            var root = new GameObject("[Diorama]");
            Transform t = root.transform;
            var rng = new System.Random(4242);

            // Elevated stage with layered deck plates, curbs and lane guides.
            Visual("StageSlab", t, new Vector3(0f, -0.25f, 4.4f), new Vector3(8.2f, 0.5f, 17f), m.RealityConcrete);
            Visual("StageDeckL", t, new Vector3(-2f, 0.008f, 4.4f), new Vector3(1.9f, 0.02f, 16.4f), m.RealityDark);
            Visual("StageDeckC", t, new Vector3(0f, 0.008f, 4.4f), new Vector3(1.9f, 0.02f, 16.4f), m.RealityWet);
            Visual("StageDeckR", t, new Vector3(2f, 0.008f, 4.4f), new Vector3(1.9f, 0.02f, 16.4f), m.RealityMid);
            Visual("LaneLineL", t, new Vector3(-1f, 0.024f, 4.4f), new Vector3(0.07f, 0.03f, 16f), m.RealityLine);
            Visual("LaneLineR", t, new Vector3(1f, 0.024f, 4.4f), new Vector3(0.07f, 0.03f, 16f), m.RealityLine);

            for (int side = -1; side <= 1; side += 2)
            {
                string tag = side < 0 ? "L" : "R";
                Visual("Curb" + tag, t, new Vector3(side * 4.3f, 0.3f, 4.4f), new Vector3(0.55f, 0.8f, 17f), m.RealityDark);
                Visual("CurbCap" + tag, t, new Vector3(side * 4.3f, 0.74f, 4.4f), new Vector3(0.66f, 0.08f, 17f), m.RealitySteel);
                Visual("CurbGlow" + tag, t, new Vector3(side * 4.0f, 0.62f, 4.4f), new Vector3(0.06f, 0.06f, 16.6f), m.NeonAmber);
                for (float z = 1.4f; z < 12.4f; z += 3.4f)
                {
                    Visual("CurbStud" + tag, t, new Vector3(side * 4.0f, 0.26f, z), new Vector3(0.09f, 0.3f, 0.46f), m.NeonAmber);
                }
            }

            // Forward floor chevrons in the center lane.
            for (int i = 0; i < 4; i++)
            {
                CreateChevron(t, "StageChevron" + i, new Vector3(0f, 0.034f, 5.4f + i * 2.6f), 0.86f, 0.38f, 0.06f, m.GateGlow);
            }

            // Ceremonial shift gate framing the runner.
            float gateZ = 3.4f;
            for (int side = -1; side <= 1; side += 2)
            {
                string tag = side < 0 ? "L" : "R";
                Visual("ArchBase" + tag, t, new Vector3(side * 3.25f, 0.3f, gateZ), new Vector3(0.56f, 0.6f, 0.64f), m.RealitySteel);
                Visual("ArchPylon" + tag, t, new Vector3(side * 3.25f, 2.25f, gateZ), new Vector3(0.26f, 3.5f, 0.42f), m.EchoLilac);
                Visual("ArchPylonGlow" + tag, t, new Vector3(side * (3.25f - 0.14f), 2.25f, gateZ), new Vector3(0.05f, 3.2f, 0.2f), m.GateCool);
                Visual("ArchPylonGlowBack" + tag, t, new Vector3(side * 3.25f, 2.25f, gateZ + 0.22f), new Vector3(0.14f, 3.2f, 0.04f), m.GateGlow);
                Visual("ArchCap" + tag, t, new Vector3(side * 3.25f, 4.06f, gateZ), new Vector3(0.44f, 0.16f, 0.62f), m.HazardDark);
                Visual("ArchCrystal" + tag, t, new Vector3(side * 3.25f, 4.42f, gateZ), new Vector3(0.24f, 0.24f, 0.24f), m.GateGlow, Quaternion.Euler(0f, 45f, 45f));
            }

            Visual("ArchBeam", t, new Vector3(0f, 4.12f, gateZ), new Vector3(6.5f, 0.16f, 0.38f), m.EchoLilac);
            Visual("ArchBeamGlow", t, new Vector3(0f, 4.01f, gateZ - 0.16f), new Vector3(6.1f, 0.05f, 0.05f), m.GateCool);
            Visual("ArchBeamGlowBack", t, new Vector3(0f, 4.01f, gateZ + 0.16f), new Vector3(6.1f, 0.05f, 0.05f), m.GateGlow);
            Visual("ArchBeacon", t, new Vector3(0f, 4.12f, gateZ - 0.18f), new Vector3(0.46f, 0.46f, 0.16f), m.ShardCore, Quaternion.Euler(0f, 0f, 45f));
            Visual("ArchBeaconFrame", t, new Vector3(0f, 4.12f, gateZ - 0.1f), new Vector3(0.58f, 0.58f, 0.1f), m.GateGlow, Quaternion.Euler(0f, 0f, 45f));
            for (int i = -2; i <= 2; i++)
            {
                if (i == 0)
                {
                    continue;
                }

                float x = i * 1.08f;
                float drop = 0.24f + (Mathf.Abs(i) % 2) * 0.14f;
                Visual("ArchTab" + (i + 2), t, new Vector3(x, 4.02f - drop * 0.5f, gateZ), new Vector3(0.05f, drop, 0.05f), m.GateCool);
                Visual("ArchTabTip" + (i + 2), t, new Vector3(x, 4.0f - drop, gateZ), new Vector3(0.15f, 0.15f, 0.15f), m.GateGlow, Quaternion.Euler(0f, 0f, 45f));
            }

            Visual("ArchFloorL", t, new Vector3(-3.1f, 0.03f, gateZ), new Vector3(0.1f, 0.045f, 0.8f), m.GateGlow);
            Visual("ArchFloorR", t, new Vector3(3.1f, 0.03f, gateZ), new Vector3(0.1f, 0.045f, 0.8f), m.GateGlow);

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
                Quaternion spin = Quaternion.Euler(20f * i, 45f, 45f);
                Visual("MenuShard" + i, t, shardPositions[i], new Vector3(0.34f, 0.34f, 0.34f), m.Shard, spin);
                Visual("MenuShardCore" + i, t, shardPositions[i], new Vector3(0.11f, 0.56f, 0.11f), m.ShardCore, spin);
            }

            // Reality city flanking the runway.
            for (int side = -1; side <= 1; side += 2)
            {
                float z = 3.4f;
                while (z < 34f)
                {
                    float depth = Next(rng, 3.6f, 6.4f);
                    float width = Next(rng, 3.0f, 5.2f);
                    float height = Next(rng, 7f, 20f);
                    float centerZ = z + depth * 0.5f;
                    float centerX = side * (6.6f + width * 0.5f + Next(rng, 0f, 2.6f));
                    Material body = Pick(rng, m.RealityDark, m.RealityConcrete, m.RealityMid);
                    Visual("MenuTower", t, new Vector3(centerX, height * 0.5f - 1.5f, centerZ), new Vector3(width, height + 3f, depth), body);
                    Visual("MenuTowerCap", t, new Vector3(centerX, height + 0.5f, centerZ), new Vector3(width * 0.64f, 0.5f, depth * 0.64f), m.RealitySteel);
                    Visual("MenuTowerSpire", t, new Vector3(centerX, height + 2.1f, centerZ), new Vector3(0.12f, 2.8f, 0.12f), m.RealitySteel);
                    Visual("MenuTowerLamp", t, new Vector3(centerX, height + 3.6f, centerZ), new Vector3(0.22f, 0.22f, 0.22f), Pick(rng, m.NeonCoral, m.NeonAmber));

                    float faceX = centerX - side * (width * 0.5f + 0.06f);
                    int windows = 2 + rng.Next(3);
                    for (int w = 0; w < windows; w++)
                    {
                        Material windowMat = w == 0 ? m.WindowWarm : Pick(rng, m.WindowCool, m.WindowWarm, m.NeonTeal);
                        float wy = Next(rng, height * 0.28f, height * 0.84f);
                        float wz = centerZ + Next(rng, -depth * 0.28f, depth * 0.28f);
                        Visual("MenuWindow", t, new Vector3(faceX, wy, wz), new Vector3(0.08f, Next(rng, 0.36f, 0.62f), Next(rng, depth * 0.32f, depth * 0.62f)), windowMat);
                    }

                    Material signMat = side < 0 ? m.NeonAmber : Pick(rng, m.NeonTeal, m.NeonCoral);
                    Visual("MenuSign", t, new Vector3(faceX - side * 0.06f, height * Next(rng, 0.5f, 0.78f), centerZ + Next(rng, -depth * 0.22f, depth * 0.22f)),
                        new Vector3(0.1f, Next(rng, 1.8f, 3.4f), Next(rng, 0.24f, 0.42f)), signMat);
                    Visual("MenuLedge", t, new Vector3(centerX - side * (width * 0.5f + 0.16f), height * Next(rng, 0.28f, 0.42f), centerZ),
                        new Vector3(0.34f, 0.14f, depth * 0.82f), m.RealitySteel);
                    z += depth + Next(rng, 1.4f, 3.2f);
                }

                // Echo islands drifting between the towers (the other dimension).
                for (int i = 0; i < 2; i++)
                {
                    float ix = side * Next(rng, 9.6f, 12.6f);
                    float iz = 9.5f + i * 10.5f + Next(rng, -1.4f, 1.4f);
                    float iy = Next(rng, 6.2f, 9.4f);
                    float iw = Next(rng, 4.8f, 6.6f);
                    float idp = Next(rng, 3.8f, 5.4f);
                    Visual("MenuIsle", t, new Vector3(ix, iy, iz), new Vector3(iw, 0.56f, idp), m.EchoMauve);
                    Visual("MenuIsleTop", t, new Vector3(ix, iy + 0.32f, iz), new Vector3(iw * 0.82f, 0.14f, idp * 0.82f), m.EchoStone);
                    Visual("MenuIsleRim", t, new Vector3(ix - side * (iw * 0.5f - 0.05f), iy + 0.08f, iz), new Vector3(0.08f, 0.16f, idp * 0.86f), m.EchoCyan);
                    Visual("MenuIsleCrystal", t, new Vector3(ix - side * iw * 0.22f, iy + 1.3f, iz), new Vector3(0.46f, 1.9f, 0.46f), m.EchoLilac, Quaternion.Euler(0f, 30f, side * 7f));
                    Visual("MenuIsleTip", t, new Vector3(ix - side * iw * 0.22f, iy + 2.32f, iz), new Vector3(0.22f, 0.22f, 0.22f), m.EchoGold, Quaternion.Euler(0f, 45f, 45f));
                }
            }

            // Rift portal far behind the runway: the cinematic focal point.
            float riftZ = 23.5f;
            for (int side = -1; side <= 1; side += 2)
            {
                string tag = side < 0 ? "L" : "R";
                Visual("RiftPylonBase" + tag, t, new Vector3(side * 4.1f, 0.9f, riftZ), new Vector3(1.2f, 1.8f, 1.2f), m.EchoStone);
                Visual("RiftPylon" + tag, t, new Vector3(side * 4.1f, 5.2f, riftZ), new Vector3(0.62f, 7.4f, 0.62f), m.EchoMauve);
                Visual("RiftPylonGlow" + tag, t, new Vector3(side * (4.1f - 0.34f), 5.2f, riftZ), new Vector3(0.08f, 6.6f, 0.18f), m.EchoCyan);
                Visual("RiftPylonGold" + tag, t, new Vector3(side * 4.1f, 5.0f, riftZ - 0.33f), new Vector3(0.18f, 0.7f, 0.06f), m.EchoGold);
                Visual("RiftCrystal" + tag, t, new Vector3(side * 4.1f, 9.5f, riftZ), new Vector3(0.7f, 1.1f, 0.7f), m.EchoLilac, Quaternion.Euler(0f, 45f, 45f));
            }

            Visual("RiftLintel", t, new Vector3(0f, 8.9f, riftZ), new Vector3(9.4f, 0.5f, 0.7f), m.EchoMauve);
            Visual("RiftLintelGlow", t, new Vector3(0f, 8.6f, riftZ - 0.36f), new Vector3(7.8f, 0.09f, 0.08f), m.EchoCyan);
            Visual("RiftCore", t, new Vector3(0f, 5.1f, riftZ + 0.2f), new Vector3(5.4f, 6.4f, 0.12f), m.RiftDeep);
            Visual("RiftCoreFrame", t, new Vector3(0f, 5.1f, riftZ - 0.02f), new Vector3(6.5f, 7.5f, 0.1f), m.EchoMauve);
            Visual("RiftCoreGlow", t, new Vector3(0f, 8.35f, riftZ), new Vector3(3.2f, 0.18f, 0.18f), m.EchoCyan);
            Visual("RiftHangCrystal", t, new Vector3(0f, 7.35f, riftZ), new Vector3(0.66f, 0.9f, 0.66f), m.EchoGold, Quaternion.Euler(0f, 45f, 45f));
            Visual("RiftLeftWing", t, new Vector3(-2.7f, 7.7f, riftZ), new Vector3(0.34f, 1.5f, 0.34f), m.EchoLilac, Quaternion.Euler(0f, 0f, 30f));
            Visual("RiftRightWing", t, new Vector3(2.7f, 7.7f, riftZ), new Vector3(0.34f, 1.5f, 0.34f), m.EchoLilac, Quaternion.Euler(0f, 0f, -30f));

            // Distant skyline closing the horizon.
            for (int i = 0; i < 7; i++)
            {
                float x = -16f + i * 5.3f + Next(rng, -1f, 1f);
                float z = 30f + Next(rng, 0f, 10f);
                float height = Next(rng, 10f, 26f);
                Visual("MenuFarTower", t, new Vector3(x, height * 0.5f - 2f, z), new Vector3(Next(rng, 3.4f, 5.4f), height + 4f, 5f), m.RealityDark);
                Visual("MenuFarGlow", t, new Vector3(x, height * Next(rng, 0.55f, 0.82f), z - 2.56f), new Vector3(1.2f, Next(rng, 0.5f, 1.4f), 0.08f),
                    Pick(rng, m.NeonAmber, m.NeonTeal, m.WindowWarm, m.NeonCoral));
            }

            // Elevated skybridge silhouette.
            Visual("SkyBridge", t, new Vector3(0f, 6.6f, 16f), new Vector3(22f, 0.45f, 2.2f), m.RealityMid);
            Visual("SkyBridgeDeck", t, new Vector3(0f, 6.92f, 16f), new Vector3(22f, 0.14f, 1.9f), m.RealityDark);
            Visual("SkyBridgeGlow", t, new Vector3(0f, 6.36f, 14.86f), new Vector3(22f, 0.07f, 0.08f), m.NeonAmber);
            Visual("SkyBridgeWindowA", t, new Vector3(-5.5f, 7.12f, 14.9f), new Vector3(5.2f, 0.32f, 0.08f), m.WindowWarm);
            Visual("SkyBridgeWindowB", t, new Vector3(5.2f, 7.12f, 14.9f), new Vector3(6.2f, 0.32f, 0.08f), m.WindowCool);
        }

        private static Material Pick(System.Random rng, params Material[] options)
        {
            return options[rng.Next(options.Length)];
        }

        private static float Next(System.Random rng, float min, float max)
        {
            return min + (float)rng.NextDouble() * (max - min);
        }
    }
}
