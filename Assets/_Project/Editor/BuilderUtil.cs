using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace ShiftRun.EditorTools
{
    /// <summary>Serialized-field and GameObject helpers shared by the content builder.</summary>
    internal static class BuilderUtil
    {
        public static void Set(UnityEngine.Object target, string field, UnityEngine.Object value)
        {
            SerializedProperty prop = Find(target, field);
            prop.objectReferenceValue = value;
            prop.serializedObject.ApplyModifiedPropertiesWithoutUndo();
        }

        public static void Set(UnityEngine.Object target, string field, float value)
        {
            SerializedProperty prop = Find(target, field);
            prop.floatValue = value;
            prop.serializedObject.ApplyModifiedPropertiesWithoutUndo();
        }

        public static void Set(UnityEngine.Object target, string field, int value)
        {
            SerializedProperty prop = Find(target, field);
            prop.intValue = value;
            prop.serializedObject.ApplyModifiedPropertiesWithoutUndo();
        }

        public static void SetBool(UnityEngine.Object target, string field, bool value)
        {
            SerializedProperty prop = Find(target, field);
            prop.boolValue = value;
            prop.serializedObject.ApplyModifiedPropertiesWithoutUndo();
        }

        public static void Set(UnityEngine.Object target, string field, string value)
        {
            SerializedProperty prop = Find(target, field);
            prop.stringValue = value;
            prop.serializedObject.ApplyModifiedPropertiesWithoutUndo();
        }

        public static void Set(UnityEngine.Object target, string field, Color value)
        {
            SerializedProperty prop = Find(target, field);
            prop.colorValue = value;
            prop.serializedObject.ApplyModifiedPropertiesWithoutUndo();
        }

        public static void Set(UnityEngine.Object target, string field, Vector3 value)
        {
            SerializedProperty prop = Find(target, field);
            prop.vector3Value = value;
            prop.serializedObject.ApplyModifiedPropertiesWithoutUndo();
        }

        public static void SetArray(UnityEngine.Object target, string field, IList<UnityEngine.Object> values)
        {
            SerializedProperty prop = Find(target, field);
            prop.arraySize = values.Count;
            for (int i = 0; i < values.Count; i++)
            {
                prop.GetArrayElementAtIndex(i).objectReferenceValue = values[i];
            }

            prop.serializedObject.ApplyModifiedPropertiesWithoutUndo();
        }

        public static void SetFloatArray(UnityEngine.Object target, string field, float[] values)
        {
            SerializedProperty prop = Find(target, field);
            prop.arraySize = values.Length;
            for (int i = 0; i < values.Length; i++)
            {
                prop.GetArrayElementAtIndex(i).floatValue = values[i];
            }

            prop.serializedObject.ApplyModifiedPropertiesWithoutUndo();
        }

        private static SerializedProperty Find(UnityEngine.Object target, string field)
        {
            if (target == null)
            {
                throw new ArgumentNullException(nameof(target), "Cannot set field '" + field + "' on a null target.");
            }

            var so = new SerializedObject(target);
            SerializedProperty prop = so.FindProperty(field);
            if (prop == null)
            {
                throw new InvalidOperationException(
                    $"[ProjectBuilder] Field '{field}' was not found on {target.GetType().Name} ('{target.name}').");
            }

            return prop;
        }

        public static GameObject CreateChild(string childName, Transform parent, Vector3 localPosition = default)
        {
            var go = new GameObject(childName);
            go.transform.SetParent(parent, false);
            go.transform.localPosition = localPosition;
            return go;
        }

        /// <summary>Creates a primitive visual with its collider removed (never blocks the runner).</summary>
        public static GameObject CreateVisual(PrimitiveType type, string childName, Transform parent, Vector3 localPosition, Vector3 localScale, Material material, Quaternion? localRotation = null)
        {
            GameObject go = GameObject.CreatePrimitive(type);
            go.name = childName;
            Collider collider = go.GetComponent<Collider>();
            if (collider != null)
            {
                UnityEngine.Object.DestroyImmediate(collider);
            }

            go.transform.SetParent(parent, false);
            go.transform.localPosition = localPosition;
            go.transform.localScale = localScale;
            go.transform.localRotation = localRotation ?? Quaternion.identity;
            Renderer renderer = go.GetComponent<Renderer>();
            if (renderer != null && material != null)
            {
                renderer.sharedMaterial = material;
                renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                renderer.receiveShadows = false;
            }

            return go;
        }

        /// <summary>Creates a primitive that keeps its collider (used for physical world geometry).</summary>
        public static GameObject CreateSolid(PrimitiveType type, string childName, Transform parent, Vector3 localPosition, Vector3 localScale, Material material)
        {
            GameObject go = GameObject.CreatePrimitive(type);
            go.name = childName;
            go.transform.SetParent(parent, false);
            go.transform.localPosition = localPosition;
            go.transform.localScale = localScale;
            Renderer renderer = go.GetComponent<Renderer>();
            if (renderer != null && material != null)
            {
                renderer.sharedMaterial = material;
            }

            return go;
        }

        public static BoxCollider AddTrigger(GameObject go, Vector3 center, Vector3 size)
        {
            BoxCollider box = go.AddComponent<BoxCollider>();
            box.isTrigger = true;
            box.center = center;
            box.size = size;
            return box;
        }

        public static void EnsureFolder(string assetPath)
        {
            if (AssetDatabase.IsValidFolder(assetPath))
            {
                return;
            }

            string parent = System.IO.Path.GetDirectoryName(assetPath).Replace('\\', '/');
            string leaf = System.IO.Path.GetFileName(assetPath);
            if (!AssetDatabase.IsValidFolder(parent))
            {
                EnsureFolder(parent);
            }

            AssetDatabase.CreateFolder(parent, leaf);
        }
    }
}
