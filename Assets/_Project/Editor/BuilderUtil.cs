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
        public static GameObject CreateVisual(PrimitiveType type, string childName, Transform parent, Vector3 localPosition, Vector3 localScale, Material material, Quaternion? localRotation = null, bool castShadows = false, bool receiveShadows = false)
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
                renderer.shadowCastingMode = castShadows
                    ? UnityEngine.Rendering.ShadowCastingMode.On
                    : UnityEngine.Rendering.ShadowCastingMode.Off;
                renderer.receiveShadows = receiveShadows;
            }

            return go;
        }

        /// <summary>Creates a box beam stretched between two local points (cables, braces, trusses).</summary>
        public static GameObject CreateBeam(string childName, Transform parent, Vector3 from, Vector3 to, float thickness, Material material, bool castShadows = false, float depthScale = 1f)
        {
            Vector3 delta = to - from;
            float length = delta.magnitude;
            if (length < 0.0001f)
            {
                return null;
            }

            Vector3 direction = delta / length;
            Vector3 up = Mathf.Abs(Vector3.Dot(direction, Vector3.up)) > 0.97f ? Vector3.forward : Vector3.up;
            Quaternion rotation = Quaternion.LookRotation(direction, up);
            Vector3 scale = new Vector3(thickness, thickness * depthScale, length);
            return CreateVisual(PrimitiveType.Cube, childName, parent, (from + to) * 0.5f, scale, material, rotation, castShadows);
        }

        public static Transform FindDeep(Transform root, string childName)
        {
            if (root == null)
            {
                return null;
            }

            Transform[] all = root.GetComponentsInChildren<Transform>(true);
            for (int i = 0; i < all.Length; i++)
            {
                if (all[i].name == childName)
                {
                    return all[i];
                }
            }

            return null;
        }

        public static Renderer FindRenderer(Transform root, string childName)
        {
            Transform found = FindDeep(root, childName);
            return found != null ? found.GetComponent<Renderer>() : null;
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
