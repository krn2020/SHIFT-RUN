using UnityEditor;
using UnityEditor.Build;
using UnityEngine;

namespace ShiftRun.EditorTools
{
    /// <summary>Applies the Android portrait / ARM64 project profile and Input System setting.</summary>
    internal static class BuilderProjectSettings
    {
        public const string PackageName = "com.shiftrun.prototype";

        public static void Apply()
        {
            PlayerSettings.companyName = "ShiftRunPrototype";
            PlayerSettings.productName = "SHIFT RUN";
            PlayerSettings.bundleVersion = "0.1.0";
            PlayerSettings.colorSpace = ColorSpace.Linear;

            // Portrait-only mobile layout.
            PlayerSettings.defaultInterfaceOrientation = UIOrientation.Portrait;

            // Android: ARM64 + IL2CPP (recommended for release-like test builds).
            PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.Android, PackageName);
            PlayerSettings.Android.bundleVersionCode = 1;
            PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
            PlayerSettings.SetScriptingBackend(NamedBuildTarget.Android, ScriptingImplementation.IL2CPP);

            EnsureInputSystemOnly();
            AssetDatabase.SaveAssets();
        }

        /// <summary>Uses only the new Input System (value 1). Value 2 (Both) is left untouched if already configured.</summary>
        private static void EnsureInputSystemOnly()
        {
            Object[] assets = AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/ProjectSettings.asset");
            if (assets == null || assets.Length == 0 || assets[0] == null)
            {
                Debug.LogWarning("[ProjectBuilder] ProjectSettings.asset was not found; set Active Input Handling manually.");
                return;
            }

            var so = new SerializedObject(assets[0]);
            SerializedProperty prop = so.FindProperty("activeInputHandler");
            if (prop == null)
            {
                Debug.LogWarning("[ProjectBuilder] activeInputHandler property was not found; set Active Input Handling manually.");
                return;
            }

            if (prop.intValue == 0)
            {
                prop.intValue = 1;
                so.ApplyModifiedPropertiesWithoutUndo();
                Debug.Log("[ProjectBuilder] Active Input Handling switched to Input System only.");
            }
        }
    }
}
