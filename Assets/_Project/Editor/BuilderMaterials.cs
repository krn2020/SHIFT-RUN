using ShiftRun.Art;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

namespace ShiftRun.EditorTools
{
    /// <summary>
    /// Authoritative Neon District material palette, generated from <see cref="ArtConfig"/>.
    /// Reality: damp graphite/steel with warm amber signals and restrained teal.
    /// Echo: violet/mauve stone with electric cyan and pale gold energy.
    /// Hazards and collectibles keep a dedicated high-contrast accent set.
    /// </summary>
    internal sealed class BuilderMaterials
    {
        public ArtConfig Art;

        // Reality city
        public Material RealityConcrete;
        public Material RealitySteel;
        public Material RealityDark;
        public Material RealityMid;
        public Material RealityLight;
        public Material RealityWet;
        public Material RealityLine;
        public Material WindowWarm;
        public Material WindowCool;
        public Material NeonTeal;
        public Material NeonAmber;
        public Material NeonCoral;

        // Echo layer
        public Material EchoStone;
        public Material EchoMauve;
        public Material EchoLilac;
        public Material EchoCyan;
        public Material EchoGold;
        public Material EchoViolet;

        // Hazards
        public Material HazardDark;
        public Material HazardOrange;
        public Material HazardAmber;
        public Material HazardRed;
        public Material BlockerBody;
        public Material HazardStripe;

        // Dimension gates & temporary routes
        public Material BarrierReality;
        public Material BarrierRealityCore;
        public Material BarrierEcho;
        public Material BarrierEchoCore;
        public Material GhostFrame;
        public Material TrailPlatform;
        public Material TrailCore;
        public Material TelegraphWarm;
        public Material TelegraphCool;
        public Material GateGlow;
        public Material GateCool;
        public Material RiftDeep;

        // Props & runner
        public Material Shard;
        public Material ShardCore;
        public Material PlayerSuit;
        public Material PlayerFabric;
        public Material PlayerLimb;
        public Material PlayerArmor;
        public Material PlayerAccent;
        public Material PlayerVisor;
        public Material DroneBody;
        public Material DroneGlow;
        public Material RailMetal;
        public Material RailGlow;

        // Transparent VFX
        public Material VfxRing;
        public Material VfxCurtain;
        public Material VfxSpark;

        private const string Dir = ProjectBuilder.Root + "/Art/Materials";

        public static BuilderMaterials Create(ArtConfig art)
        {
            BuilderUtil.EnsureFolder(Dir);
            Color realityDeep = art.RealityDeep;
            Color realitySlate = art.RealitySlate;
            Color realityStone = art.RealityStone;
            Color realityAmber = art.RealityAmber;
            Color realityTeal = art.RealityTeal;
            Color echoVoid = art.EchoVoid;
            Color echoMauve = art.EchoMauve;
            Color echoLilac = art.EchoLilac;
            Color echoCyan = art.EchoCyan;
            Color echoGold = art.EchoGold;
            Color hazardOrange = art.HazardOrange;
            Color hazardAmber = art.HazardAmber;
            Color hazardRed = art.HazardRed;
            Color gold = art.CollectibleGold;

            var m = new BuilderMaterials { Art = art };

            // ------------------------------------------------ Reality
            m.RealityConcrete = Lit("M_RealityConcrete", Color.Lerp(realityDeep, realitySlate, 0.72f), 0.08f, 0.58f, Color.black, 0f);
            m.RealitySteel = Lit("M_RealitySteel", Color.Lerp(realitySlate, realityStone, 0.35f), 0.55f, 0.6f, Color.black, 0f);
            m.RealityDark = Lit("M_RealityDark", Color.Lerp(realityDeep, Color.black, 0.12f), 0.2f, 0.42f, Color.black, 0f);
            m.RealityMid = Lit("M_RealityMid", Color.Lerp(realityDeep, realitySlate, 0.65f), 0.28f, 0.48f, Color.black, 0f);
            m.RealityLight = Lit("M_RealityLight", Color.Lerp(realitySlate, realityStone, 0.55f), 0.2f, 0.52f, Color.black, 0f);
            m.RealityWet = Lit("M_RealityWet", Color.Lerp(realitySlate, realityStone, 0.24f), 0.42f, 0.82f, Color.black, 0f);
            m.RealityLine = Lit("M_RealityLine", Color.Lerp(realitySlate, realityAmber, 0.24f), 0.12f, 0.62f, Color.Lerp(realityAmber, realityTeal, 0.22f), 0.32f);
            m.WindowWarm = Lit("M_WindowWarm", realityDeep * 0.6f, 0.05f, 0.4f, realityAmber, 1.15f);
            m.WindowCool = Lit("M_WindowCool", realityDeep * 0.6f, 0.05f, 0.45f, realityTeal, 1f);
            m.NeonTeal = Lit("M_NeonTeal", Color.Lerp(realityDeep, realityTeal, 0.25f) * 0.7f, 0.05f, 0.4f, realityTeal, 0.95f);
            m.NeonAmber = Lit("M_NeonAmber", Color.Lerp(realityDeep, realityAmber, 0.25f) * 0.7f, 0.05f, 0.4f, realityAmber, 1.05f);
            m.NeonCoral = Lit("M_NeonCoral", Color.Lerp(realityDeep, hazardOrange, 0.25f) * 0.7f, 0.05f, 0.4f, hazardOrange, 1.35f);

            // ------------------------------------------------ Echo
            m.EchoStone = Lit("M_EchoStone", Color.Lerp(echoVoid, echoMauve, 0.4f), 0.15f, 0.5f, Color.black, 0f);
            m.EchoMauve = Lit("M_EchoMauve", Color.Lerp(echoMauve, echoLilac, 0.25f), 0.25f, 0.55f, Color.black, 0f);
            m.EchoLilac = Lit("M_EchoLilac", echoLilac, 0.45f, 0.62f, echoLilac, 0.18f);
            m.EchoCyan = Lit("M_EchoCyan", Color.Lerp(echoVoid, echoCyan, 0.3f) * 0.7f, 0.05f, 0.45f, echoCyan, 1.12f);
            m.EchoGold = Lit("M_EchoGold", Color.Lerp(echoVoid, echoGold, 0.3f) * 0.7f, 0.05f, 0.45f, echoGold, 0.95f);
            m.EchoViolet = Lit("M_EchoViolet", Color.Lerp(echoVoid, echoLilac, 0.18f) * 0.7f, 0.05f, 0.4f, Color.Lerp(echoLilac, echoCyan, 0.15f), 1.4f);

            // ------------------------------------------------ Hazards
            m.HazardDark = Lit("M_HazardDark", new Color(0.15f, 0.125f, 0.125f, 1f), 0.35f, 0.45f, Color.black, 0f);
            m.HazardOrange = Lit("M_HazardOrange", Color.Lerp(hazardOrange, Color.black, 0.6f), 0.1f, 0.42f, hazardOrange, 1.12f);
            m.HazardAmber = Lit("M_HazardAmber", Color.Lerp(hazardAmber, Color.black, 0.6f), 0.1f, 0.42f, hazardAmber, 1.12f);
            m.HazardRed = Lit("M_HazardRed", Color.Lerp(hazardRed, Color.black, 0.6f), 0.1f, 0.42f, hazardRed, 1.05f);
            m.BlockerBody = Lit("M_BlockerBody", new Color(0.21f, 0.22f, 0.25f, 1f), 0.5f, 0.5f, Color.black, 0f);
            m.HazardStripe = Lit("M_HazardStripe", Color.Lerp(hazardAmber, Color.black, 0.35f), 0.12f, 0.36f, hazardAmber, 0.65f);

            // ------------------------------------------------ Dimension gates & routes
            m.BarrierReality = Lit("M_BarrierReality", Color.Lerp(realityDeep, realityTeal, 0.3f) * 0.8f, 0.1f, 0.42f, realityTeal, 0.55f);
            m.BarrierRealityCore = Lit("M_BarrierRealityCore", Color.Lerp(realityDeep, hazardAmber, 0.3f) * 0.8f, 0.05f, 0.4f, hazardAmber, 1.05f);
            m.BarrierEcho = Lit("M_BarrierEcho", Color.Lerp(echoVoid, echoLilac, 0.35f) * 0.8f, 0.1f, 0.45f, Color.Lerp(echoLilac, echoCyan, 0.22f), 0.55f);
            m.BarrierEchoCore = Lit("M_BarrierEchoCore", Color.Lerp(echoVoid, echoCyan, 0.3f) * 0.8f, 0.05f, 0.42f, echoCyan, 0.9f);
            m.GhostFrame = Lit("M_GhostFrame", Color.Lerp(realityDeep, echoVoid, 0.55f), 0.2f, 0.4f, echoLilac, 0.6f);
            m.TrailPlatform = Lit("M_TrailPlatform", Color.Lerp(realityDeep, echoCyan, 0.25f) * 0.75f, 0.15f, 0.55f, echoCyan, 0.85f);
            m.TrailCore = Lit("M_TrailCore", Color.Lerp(echoVoid, echoGold, 0.25f) * 0.75f, 0.1f, 0.5f, echoGold, 0.9f);
            m.TelegraphWarm = Lit("M_TelegraphWarm", Color.Lerp(hazardAmber, Color.black, 0.6f), 0.05f, 0.38f, hazardAmber, 0.9f);
            m.TelegraphCool = Lit("M_TelegraphCool", Color.Lerp(echoCyan, Color.black, 0.6f), 0.05f, 0.38f, echoCyan, 0.9f);
            m.GateGlow = Lit("M_GateGlow", Color.Lerp(echoVoid, echoGold, 0.25f) * 0.75f, 0.08f, 0.45f, echoGold, 0.9f);
            m.GateCool = Lit("M_GateCool", Color.Lerp(echoVoid, echoCyan, 0.28f) * 0.75f, 0.08f, 0.45f, echoCyan, 1.0f);
            m.RiftDeep = Lit("M_RiftDeep", Color.Lerp(echoVoid, Color.black, 0.2f), 0.05f, 0.35f, Color.Lerp(echoMauve, echoCyan, 0.3f), 0.7f);

            // ------------------------------------------------ Props & runner
            m.Shard = Lit("M_Shard", Color.Lerp(gold, Color.black, 0.45f), 0.2f, 0.74f, gold, 1.2f);
            m.ShardCore = Lit("M_ShardCore", Color.Lerp(gold, Color.white, 0.45f), 0.05f, 0.82f, Color.Lerp(gold, Color.white, 0.45f), 1.55f);
            m.PlayerSuit = Lit("M_PlayerSuit", Color.Lerp(art.PlayerSuit, realitySlate, 0.25f), 0.05f, 0.36f, Color.black, 0f);
            m.PlayerFabric = Lit("M_PlayerFabric", art.PlayerFabric, 0.0f, 0.3f, art.PlayerFabric, 0.5f);
            m.PlayerLimb = Lit("M_PlayerLimb", new Color(0.09f, 0.115f, 0.14f, 1f), 0.1f, 0.42f, Color.black, 0f);
            m.PlayerArmor = Lit("M_PlayerArmor", Color.Lerp(realitySlate, realityStone, 0.3f), 0.6f, 0.6f, Color.black, 0f);
            m.PlayerAccent = Lit("M_PlayerAccent", Color.Lerp(art.PlayerFabric, Color.black, 0.55f), 0.05f, 0.42f, art.PlayerFabric, 1.3f);
            m.PlayerVisor = Lit("M_PlayerVisor", Color.Lerp(art.PlayerGlow, Color.black, 0.65f), 0.1f, 0.55f, art.PlayerGlow, 1.4f);
            m.DroneBody = Lit("M_DroneBody", Color.Lerp(realitySlate, echoVoid, 0.4f) * 0.85f, 0.55f, 0.6f, Color.black, 0f);
            m.DroneGlow = Lit("M_DroneGlow", Color.Lerp(hazardOrange, Color.black, 0.55f), 0.05f, 0.45f, hazardOrange, 1.4f);
            m.RailMetal = Lit("M_RailMetal", Color.Lerp(realityStone, realitySlate, 0.25f), 0.8f, 0.7f, Color.black, 0f);
            m.RailGlow = Lit("M_RailGlow", Color.Lerp(hazardAmber, Color.black, 0.6f), 0.05f, 0.45f, hazardAmber, 1.35f);

            // ------------------------------------------------ Transparent VFX
            // Sprites/Default multiplies _Color by LineRenderer vertex colors (URP/Unlit ignores them).
            m.VfxRing = Sprite("M_VfxRing");
            m.VfxCurtain = Unlit("M_VfxCurtain", Color.white, additive: true, source: "Universal Render Pipeline/Unlit");
            m.VfxSpark = Unlit("M_VfxSpark", Color.white, additive: true, source: "Universal Render Pipeline/Particles/Unlit");

            DeleteLegacyMaterials();
            return m;
        }

        private static void DeleteLegacyMaterials()
        {
            string[] legacy = { "M_TrackConcrete", "M_TrackEdge", "M_BuildingDark", "M_BuildingMid", "M_NeonMagenta", "M_NeonViolet", "M_NeonWhite" };
            for (int i = 0; i < legacy.Length; i++)
            {
                string path = $"{Dir}/{legacy[i]}.mat";
                if (AssetDatabase.LoadAssetAtPath<Material>(path) != null)
                {
                    AssetDatabase.DeleteAsset(path);
                }
            }
        }

        private static Material Sprite(string materialName)
        {
            Shader shader = Shader.Find("Sprites/Default");
            if (shader == null)
            {
                throw new System.InvalidOperationException("Sprites/Default shader is not available for line VFX.");
            }

            Material material = LoadOrCreate(materialName, shader);
            material.SetColor("_Color", Color.white);
            material.SetFloat("_EnableExternalAlpha", 0f);
            EditorUtility.SetDirty(material);
            return material;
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

            Material material = LoadOrCreate(materialName, shader);
            material.SetColor("_BaseColor", baseColor);
            material.SetFloat("_Metallic", metallic);
            material.SetFloat("_Smoothness", smoothness);
            if (emissionIntensity > 0f)
            {
                // Unity 6 URP keys the _EMISSION shader keyword off RealtimeDirectEmission
                // (MaterialPostprocessor validates the keyword on GPU import); Indirect-only flags strip it.
                Color hdr = new Color(emission.r, emission.g, emission.b, 1f) * emissionIntensity;
                material.SetColor("_EmissionColor", hdr);
                material.globalIlluminationFlags = MaterialGlobalIlluminationFlags.RealtimeDirectEmission
                    | MaterialGlobalIlluminationFlags.RealtimeIndirectEmission;
                material.EnableKeyword("_EMISSION");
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

        private static Material Unlit(string materialName, Color baseColor, bool additive, string source)
        {
            Shader shader = Shader.Find(source);
            if (shader == null)
            {
                shader = Shader.Find("Universal Render Pipeline/Unlit");
            }
            if (shader == null)
            {
                throw new System.InvalidOperationException("URP Unlit shader is not available; check the render pipeline package.");
            }

            Material material = LoadOrCreate(materialName, shader);
            Color color = baseColor;
            material.SetColor("_BaseColor", color);
            material.SetFloat("_Surface", 1f);
            material.SetFloat("_Blend", 0f);
            material.SetFloat("_SrcBlend", (float)BlendMode.SrcAlpha);
            material.SetFloat("_DstBlend", additive ? (float)BlendMode.One : (float)BlendMode.OneMinusSrcAlpha);
            material.SetFloat("_SrcBlendAlpha", (float)BlendMode.One);
            material.SetFloat("_DstBlendAlpha", additive ? (float)BlendMode.One : (float)BlendMode.OneMinusSrcAlpha);
            material.SetFloat("_ZWrite", 0f);
            material.SetFloat("_Cull", (float)CullMode.Off);
            material.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
            material.DisableKeyword("_ALPHATEST_ON");
            material.SetOverrideTag("RenderType", "Transparent");
            material.renderQueue = (int)RenderQueue.Transparent;
            material.globalIlluminationFlags = MaterialGlobalIlluminationFlags.EmissiveIsBlack;
            EditorUtility.SetDirty(material);
            return material;
        }

        private static Material LoadOrCreate(string materialName, Shader shader)
        {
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
            return material;
        }
    }
}
