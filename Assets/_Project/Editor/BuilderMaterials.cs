using UnityEditor;
using UnityEngine;

namespace ShiftRun.EditorTools
{
    /// <summary>Self-made placeholder material palette for the Neon District greybox.</summary>
    internal sealed class BuilderMaterials
    {
        public Material TrackConcrete;
        public Material TrackEdge;
        public Material BuildingDark;
        public Material BuildingMid;
        public Material WindowWarm;
        public Material NeonCyan;
        public Material NeonMagenta;
        public Material NeonAmber;
        public Material NeonViolet;
        public Material NeonWhite;
        public Material HazardDark;
        public Material HazardAmber;
        public Material BlockerBody;
        public Material BarrierReality;
        public Material BarrierEcho;
        public Material TrailPlatform;
        public Material PlayerSuit;
        public Material PlayerLimb;
        public Material PlayerAccent;
        public Material PlayerVisor;
        public Material Shard;
        public Material DroneBody;
        public Material RailMetal;
        public Material GateGlow;

        private const string Dir = ProjectBuilder.Root + "/Art/Materials";

        public static BuilderMaterials Create()
        {
            BuilderUtil.EnsureFolder(Dir);
            var palette = new BuilderMaterials
            {
                TrackConcrete = Lit("M_TrackConcrete", new Color(0.075f, 0.085f, 0.11f), 0.05f, 0.62f, Color.black, 0f),
                TrackEdge = Lit("M_TrackEdge", new Color(0.02f, 0.05f, 0.07f), 0f, 0.4f, Hex(0.10f, 0.80f, 1.00f), 2.2f),
                BuildingDark = Lit("M_BuildingDark", new Color(0.04f, 0.045f, 0.07f), 0.2f, 0.35f, Color.black, 0f),
                BuildingMid = Lit("M_BuildingMid", new Color(0.07f, 0.08f, 0.115f), 0.25f, 0.4f, Color.black, 0f),
                WindowWarm = Lit("M_WindowWarm", new Color(0.03f, 0.03f, 0.04f), 0.1f, 0.3f, Hex(1.00f, 0.62f, 0.25f), 1.8f),
                NeonCyan = Lit("M_NeonCyan", new Color(0.01f, 0.03f, 0.04f), 0f, 0.3f, Hex(0.12f, 0.88f, 1.00f), 3.2f),
                NeonMagenta = Lit("M_NeonMagenta", new Color(0.06f, 0.01f, 0.04f), 0f, 0.3f, Hex(1.00f, 0.18f, 0.72f), 2.8f),
                NeonAmber = Lit("M_NeonAmber", new Color(0.07f, 0.03f, 0.01f), 0f, 0.3f, Hex(1.00f, 0.55f, 0.12f), 2.8f),
                NeonViolet = Lit("M_NeonViolet", new Color(0.035f, 0.015f, 0.07f), 0f, 0.3f, Hex(0.52f, 0.25f, 1.00f), 3.2f),
                NeonWhite = Lit("M_NeonWhite", new Color(0.1f, 0.12f, 0.14f), 0f, 0.3f, Hex(0.85f, 0.95f, 1.00f), 2.4f),
                HazardDark = Lit("M_HazardDark", new Color(0.16f, 0.075f, 0.03f), 0.1f, 0.4f, Color.black, 0f),
                HazardAmber = Lit("M_HazardAmber", new Color(0.30f, 0.13f, 0.02f), 0.05f, 0.35f, Hex(1.00f, 0.42f, 0.05f), 2.0f),
                BlockerBody = Lit("M_BlockerBody", new Color(0.11f, 0.10f, 0.14f), 0.35f, 0.45f, Color.black, 0f),
                BarrierReality = Lit("M_BarrierReality", new Color(0.02f, 0.08f, 0.10f), 0.1f, 0.4f, Hex(0.12f, 0.82f, 1.00f), 3.6f),
                BarrierEcho = Lit("M_BarrierEcho", new Color(0.08f, 0.03f, 0.14f), 0.1f, 0.4f, Hex(0.62f, 0.28f, 1.00f), 3.8f),
                TrailPlatform = Lit("M_TrailPlatform", new Color(0.05f, 0.09f, 0.16f), 0.1f, 0.45f, Hex(0.22f, 0.62f, 1.00f), 2.0f),
                PlayerSuit = Lit("M_PlayerSuit", new Color(0.055f, 0.085f, 0.14f), 0.1f, 0.5f, Color.black, 0f),
                PlayerLimb = Lit("M_PlayerLimb", new Color(0.03f, 0.035f, 0.05f), 0.1f, 0.4f, Color.black, 0f),
                PlayerAccent = Lit("M_PlayerAccent", new Color(0.25f, 0.10f, 0.02f), 0.05f, 0.4f, Hex(1.00f, 0.50f, 0.10f), 2.3f),
                PlayerVisor = Lit("M_PlayerVisor", new Color(0.02f, 0.06f, 0.08f), 0.1f, 0.5f, Hex(0.25f, 0.90f, 1.00f), 2.6f),
                Shard = Lit("M_Shard", new Color(0.30f, 0.15f, 0.02f), 0.1f, 0.5f, Hex(1.00f, 0.58f, 0.12f), 3.4f),
                DroneBody = Lit("M_DroneBody", new Color(0.09f, 0.07f, 0.13f), 0.5f, 0.55f, Color.black, 0f),
                RailMetal = Lit("M_RailMetal", new Color(0.12f, 0.11f, 0.10f), 0.7f, 0.65f, Hex(1.00f, 0.5f, 0.1f), 0.6f),
                GateGlow = Lit("M_GateGlow", new Color(0.08f, 0.10f, 0.12f), 0.1f, 0.5f, Hex(0.78f, 0.92f, 1.00f), 3.0f)
            };
            return palette;
        }

        private static Color Hex(float r, float g, float b)
        {
            return new Color(r, g, b, 1f);
        }

        private static Material Lit(string materialName, Color baseColor, float metallic, float smoothness, Color emission, float emissionIntensity)
        {
            Shader shader = Shader.Find("Universal Render Pipeline/Lit");
            if (shader == null)
            {
                // Fallback keeps the builder diagnostic instead of silently producing pink materials.
                shader = Shader.Find("Standard");
            }
            if (shader == null)
            {
                throw new System.InvalidOperationException("URP Lit shader is not available; check the render pipeline package.");
            }

            string path = $"{Dir}/{materialName}.mat";
            Material material = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (material == null)
            {
                material = new Material(shader);
                AssetDatabase.CreateAsset(material, path);
            }
            else if (material.shader != shader)
            {
                material.shader = shader;
            }

            material.name = materialName;
            material.SetColor("_BaseColor", baseColor);
            material.SetFloat("_Metallic", metallic);
            material.SetFloat("_Smoothness", smoothness);
            if (emissionIntensity > 0f)
            {
                material.EnableKeyword("_EMISSION");
                material.SetColor("_EmissionColor", emission * emissionIntensity);
                material.globalIlluminationFlags = MaterialGlobalIlluminationFlags.RealtimeIndirectEmission;
            }
            else
            {
                material.DisableKeyword("_EMISSION");
                material.SetColor("_EmissionColor", Color.black);
                material.globalIlluminationFlags = MaterialGlobalIlluminationFlags.EmissiveIsBlack;
            }

            EditorUtility.SetDirty(material);
            return material;
        }
    }
}
