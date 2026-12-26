using System;
using System.Collections.Generic;
using System.IO;
using ShiftRun.Track;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace ShiftRun.EditorTools
{
    /// <summary>
    /// One-click deterministic content builder: tuning configs, placeholder materials, segment
    /// prefabs, the Prototype Run sequence, runner prefab, the three scenes and project settings.
    /// Run from the "SHIFT RUN" menu or headless via -executeMethod ShiftRun.EditorTools.ProjectBuilder.BuildAll.
    /// </summary>
    public static class ProjectBuilder
    {
        public const string Root = "Assets/_Project";
        public const string ScenesDir = Root + "/Scenes";
        public const string PrefabsDir = Root + "/Prefabs";
        public const string SegmentsDir = PrefabsDir + "/TrackSegments";
        public const string ArtDir = Root + "/Art";
        public const string UiArtDir = ArtDir + "/UI";
        public const string DataDir = Root + "/Data";

        public const string BootstrapScenePath = ScenesDir + "/Bootstrap.unity";
        public const string MainMenuScenePath = ScenesDir + "/MainMenu.unity";
        public const string GameplayScenePath = ScenesDir + "/NeonDistrict_Prototype.unity";

        public const string DefaultFontPath = "Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF.asset";

        [MenuItem("SHIFT RUN/1. Build Project Content", priority = 1)]
        public static void BuildAll()
        {
            try
            {
                BuildInternal();
                Debug.Log("[ProjectBuilder] BuildAll finished successfully.");
            }
            catch (Exception exception)
            {
                Debug.LogError("[ProjectBuilder] BuildAll failed: " + exception);
                if (Application.isBatchMode)
                {
                    EditorApplication.Exit(1);
                }

                throw;
            }
        }

        [MenuItem("SHIFT RUN/2. Open Gameplay Scene", priority = 2)]
        public static void OpenGameplayScene()
        {
            if (!File.Exists(GameplayScenePath))
            {
                Debug.LogWarning("[ProjectBuilder] Gameplay scene is missing; run BuildAll first.");
                return;
            }

            EditorSceneManager.OpenScene(GameplayScenePath, OpenSceneMode.Single);
        }

        [MenuItem("SHIFT RUN/3. Open Main Menu Scene", priority = 3)]
        public static void OpenMainMenuScene()
        {
            if (!File.Exists(MainMenuScenePath))
            {
                Debug.LogWarning("[ProjectBuilder] Main menu scene is missing; run BuildAll first.");
                return;
            }

            EditorSceneManager.OpenScene(MainMenuScenePath, OpenSceneMode.Single);
        }

        private static void BuildInternal()
        {
            EnsureFolders();

            TMP_FontAsset font = LoadDefaultFont();
            if (font == null)
            {
                throw new InvalidOperationException(
                    "TMP default font asset is missing. Import 'Window > TextMeshPro > Import TMP Essential Resources' " +
                    "or extract TMP Essential Resources.unitypackage before building content.");
            }

            Sprite circleSprite = CreateCircleSprite();
            BuilderConfigs configs = BuilderConfigs.CreateOrLoad();
            BuilderMaterials materials = BuilderMaterials.Create(configs.Art);

            GameObject runnerPrefab = BuilderPrefabs.BuildRunnerPrefab(materials, configs.Runner);
            List<TrackSegment> segmentPrefabs = BuilderTrack.BuildSegmentPrefabs(materials, configs);
            TrackSequence sequence = BuilderTrack.CreateSequence(segmentPrefabs);

            BuilderScenes.BuildGameplayScene(materials, configs, sequence, runnerPrefab, font, circleSprite);
            BuilderScenes.BuildMainMenuScene(materials, configs, runnerPrefab, font, circleSprite);
            BuilderScenes.BuildBootstrapScene();
            BuilderScenes.BuildArtPreviewScene(materials, configs, font);

            BuilderScenes.ApplyBuildSettings();
            BuilderProjectSettings.Apply();

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            EditorSceneManager.OpenScene(MainMenuScenePath, OpenSceneMode.Single);
            AssetDatabase.SaveAssets();
        }

        internal static void EnsureFolders()
        {
            BuilderUtil.EnsureFolder(ScenesDir);
            BuilderUtil.EnsureFolder(PrefabsDir);
            BuilderUtil.EnsureFolder(SegmentsDir);
            BuilderUtil.EnsureFolder(ArtDir);
            BuilderUtil.EnsureFolder(UiArtDir);
            BuilderUtil.EnsureFolder(DataDir);
        }

        internal static TMP_FontAsset LoadDefaultFont()
        {
            TMP_FontAsset font = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(DefaultFontPath);
            if (font == null && TMP_Settings.instance != null)
            {
                font = TMP_Settings.defaultFontAsset;
            }

            return font;
        }

        internal static Sprite CreateCircleSprite()
        {
            string path = UiArtDir + "/circle.png";
            if (!File.Exists(path))
            {
                const int size = 128;
                var texture = new Texture2D(size, size, TextureFormat.RGBA32, false);
                var pixels = new Color32[size * size];
                float center = (size - 1) * 0.5f;
                float radius = size * 0.5f - 2f;
                for (int y = 0; y < size; y++)
                {
                    for (int x = 0; x < size; x++)
                    {
                        float dx = x - center;
                        float dy = y - center;
                        float distance = Mathf.Sqrt(dx * dx + dy * dy);
                        float alpha = Mathf.Clamp01(radius - distance + 0.5f);
                        pixels[y * size + x] = new Color32(255, 255, 255, (byte)Mathf.RoundToInt(alpha * 255f));
                    }
                }

                texture.SetPixels32(pixels);
                texture.Apply();
                File.WriteAllBytes(path, texture.EncodeToPNG());
                UnityEngine.Object.DestroyImmediate(texture);
                AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);
            }

            var importer = AssetImporter.GetAtPath(path) as TextureImporter;
            if (importer != null)
            {
                importer.textureType = TextureImporterType.Sprite;
                importer.spriteImportMode = SpriteImportMode.Single;
                importer.alphaIsTransparency = true;
                importer.mipmapEnabled = false;
                importer.filterMode = FilterMode.Bilinear;
                importer.wrapMode = TextureWrapMode.Clamp;
                importer.spritePixelsPerUnit = 100f;

                var settings = new TextureImporterSettings();
                importer.ReadTextureSettings(settings);
                settings.spriteMeshType = SpriteMeshType.FullRect;
                settings.spriteBorder = new Vector4(44f, 44f, 44f, 44f);
                importer.SetTextureSettings(settings);
                importer.SaveAndReimport();
            }

            Sprite sprite = AssetDatabase.LoadAssetAtPath<Sprite>(path);
            if (sprite == null)
            {
                throw new InvalidOperationException("Failed to import generated UI sprite at " + path);
            }

            return sprite;
        }
    }
}
