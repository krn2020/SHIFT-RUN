using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace ShiftRun.EditorTools
{
    /// <summary>
    /// Command-line / menu entry point for producing the Android APK from the scenes enabled in Build Settings.
    /// Headless usage: Unity.exe -batchmode -quit -projectPath . -buildTarget Android -executeMethod ShiftRun.EditorTools.BuilderBuild.BuildAndroidApk
    /// </summary>
    public static class BuilderBuild
    {
        public const string OutputDir = "Builds";
        public const string ApkPath = OutputDir + "/ShiftRun-Prototype.apk";

        [MenuItem("SHIFT RUN/4. Build Android APK", priority = 4)]
        public static void BuildAndroidApk()
        {
            BuildSummary result = default;
            try
            {
                Directory.CreateDirectory(OutputDir);
                string[] scenes = EditorBuildSettings.scenes
                    .Where(scene => scene.enabled)
                    .Select(scene => scene.path)
                    .ToArray();
                if (scenes.Length == 0)
                {
                    throw new InvalidOperationException(
                        "No enabled scenes in Build Settings. Run ProjectBuilder.BuildAll first.");
                }

                var options = new BuildPlayerOptions
                {
                    scenes = scenes,
                    locationPathName = ApkPath,
                    target = BuildTarget.Android,
                    options = BuildOptions.None
                };

                BuildReport report = BuildPipeline.BuildPlayer(options);
                result = report.summary;

                if (result.result != BuildResult.Succeeded)
                {
                    string message = "[BuilderBuild] Android build failed: " + result.result +
                                     " errors=" + result.totalErrors +
                                     " warnings=" + result.totalWarnings;
                    Debug.LogError(message);
                    if (Application.isBatchMode)
                    {
                        EditorApplication.Exit(1);
                    }

                    return;
                }

                long sizeBytes = File.Exists(ApkPath) ? new FileInfo(ApkPath).Length : 0L;
                Debug.Log("[BuilderBuild] Android build succeeded: " + ApkPath +
                          " size=" + sizeBytes + " bytes" +
                          " duration=" + result.totalTime.TotalSeconds.ToString("0.0") + "s" +
                          " scenes=" + scenes.Length);
            }
            catch (Exception exception)
            {
                Debug.LogError("[BuilderBuild] Android build threw: " + exception);
                if (Application.isBatchMode)
                {
                    EditorApplication.Exit(1);
                }

                throw;
            }
        }
    }
}
