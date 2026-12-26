using System.Collections.Generic;
using ShiftRun.Art;
using ShiftRun.Collectibles;
using ShiftRun.Core;
using ShiftRun.Dimensions;
using ShiftRun.Obstacles;
using ShiftRun.Player;
using ShiftRun.Track;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;

namespace ShiftRun.EditorTools
{
    /// <summary>
    /// Builds the runner prefab and reusable world pieces (obstacles, shards, gates, anchors).
    /// All obstacle roots keep their gameplay names/positions/colliders; the art layer only adds
    /// child visuals, telegraph markers and presentation components.
    /// </summary>
    internal static class BuilderPrefabs
    {
        public const string RunnerPrefabPath = ProjectBuilder.PrefabsDir + "/Runner.prefab";

        private static readonly Color WarmTelegraphIdle = new Color(0.95f, 0.73f, 0.29f, 1f);
        private static readonly Color WarmTelegraphAlert = new Color(0.95f, 0.42f, 0.2f, 1f);
        private static readonly Color DangerTelegraphAlert = new Color(0.85f, 0.29f, 0.27f, 1f);

        // ------------------------------------------------------------------ runner

        public static GameObject BuildRunnerPrefab(BuilderMaterials m, RunnerConfig runnerConfig)
        {
            var root = new GameObject("Runner");
            var controller = root.AddComponent<CharacterController>();
            controller.radius = runnerConfig.BodyRadius;
            controller.height = runnerConfig.StandingHeight;
            controller.center = new Vector3(0f, runnerConfig.StandingHeight * 0.5f, 0f);
            controller.stepOffset = 0.25f;
            controller.skinWidth = 0.03f;
            controller.slopeLimit = 45f;

            var runner = root.AddComponent<RunnerController>();
            BuilderUtil.Set(runner, "config", runnerConfig);

            Transform visualRoot = CreateRunnerVisual(root.transform, m);

            Transform body = BuilderUtil.FindDeep(visualRoot, "Body");
            Transform armL = BuilderUtil.FindDeep(visualRoot, "ArmL");
            Transform armR = BuilderUtil.FindDeep(visualRoot, "ArmR");
            Transform legL = BuilderUtil.FindDeep(visualRoot, "LegL");
            Transform legR = BuilderUtil.FindDeep(visualRoot, "LegR");
            Transform scarf = BuilderUtil.FindDeep(visualRoot, "ScarfPivot");

            var visual = root.AddComponent<RunnerVisualController>();
            BuilderUtil.Set(visual, "runner", runner);
            BuilderUtil.Set(visual, "visualRoot", visualRoot);
            BuilderUtil.Set(visual, "leanAngle", 16f);
            BuilderUtil.Set(visual, "slidePitch", 16f);
            BuilderUtil.Set(visual, "response", 14f);
            BuilderUtil.Set(visual, "bodyRoot", body);
            BuilderUtil.Set(visual, "armLeftPivot", armL);
            BuilderUtil.Set(visual, "armRightPivot", armR);
            BuilderUtil.Set(visual, "legLeftPivot", legL);
            BuilderUtil.Set(visual, "legRightPivot", legR);
            BuilderUtil.Set(visual, "scarf", scarf);
            BuilderUtil.Set(visual, "strideSpeed", 10.5f);
            BuilderUtil.Set(visual, "swingAngle", 32f);
            BuilderUtil.Set(visual, "bobAmplitude", 0.045f);
            BuilderUtil.Set(visual, "scarfSway", 16f);

            var accent = root.AddComponent<RunnerShiftAccent>();
            BuilderUtil.Set(accent, "artConfig", m.Art);
            BuilderUtil.Set(accent, "signRenderer", BuilderUtil.FindRenderer(visualRoot, "ShiftSign"));
            BuilderUtil.Set(accent, "visorRenderer", BuilderUtil.FindRenderer(visualRoot, "Visor"));
            var accentList = new List<Object>();
            string[] accentNames =
            {
                "ChestStripe", "BeltGlow", "ScarfTip", "ArmGlowL", "ArmGlowR", "LegGlowL", "LegGlowR",
                "SoleL", "SoleR", "ThrusterGlowL", "ThrusterGlowR", "ShoulderGlowL", "ShoulderGlowR", "ShiftSignFrame"
            };
            for (int i = 0; i < accentNames.Length; i++)
            {
                Renderer renderer = BuilderUtil.FindRenderer(visualRoot, accentNames[i]);
                if (renderer != null)
                {
                    accentList.Add(renderer);
                }
            }

            BuilderUtil.SetArray(accent, "accentRenderers", accentList);
            BuilderUtil.Set(accent, "rejectFlashDuration", 0.3f);
            BuilderUtil.Set(accent, "blendSharpness", 9f);

            GameObject prefab = PrefabUtility.SaveAsPrefabAsset(root, RunnerPrefabPath);
            Object.DestroyImmediate(root);
            if (prefab == null)
            {
                throw new System.InvalidOperationException("Failed to save Runner.prefab");
            }

            return prefab;
        }

        /// <summary>
        /// Creates the stylised courier silhouette: layered suit with warm jacket panels, armored pads,
        /// flowing scarf, glowing visor and a SHIFT backpack with twin thrusters. Limb pivots are
        /// separate transforms so <see cref="RunnerVisualController"/> can animate the stride.
        /// Returns the visual root transform.
        /// </summary>
        public static Transform CreateRunnerVisual(Transform parent, BuilderMaterials m)
        {
            Transform visualRoot = BuilderUtil.CreateChild("VisualRoot", parent).transform;
            Transform body = BuilderUtil.CreateChild("Body", visualRoot).transform;

            // Hips, belt, torso.
            BuilderUtil.CreateVisual(PrimitiveType.Cube, "Hips", body, new Vector3(0f, 0.88f, 0f), new Vector3(0.44f, 0.2f, 0.3f), m.PlayerSuit, null, true);
            BuilderUtil.CreateVisual(PrimitiveType.Cube, "Belt", body, new Vector3(0f, 0.96f, 0f), new Vector3(0.48f, 0.08f, 0.34f), m.PlayerArmor, null, true);
            BuilderUtil.CreateVisual(PrimitiveType.Cube, "BeltGlow", body, new Vector3(0f, 0.96f, 0.175f), new Vector3(0.16f, 0.07f, 0.03f), m.PlayerAccent);
            BuilderUtil.CreateVisual(PrimitiveType.Capsule, "Torso", body, new Vector3(0f, 1.14f, 0f), new Vector3(0.62f, 0.33f, 0.44f), m.PlayerSuit, null, true);
            BuilderUtil.CreateVisual(PrimitiveType.Cube, "ChestPlate", body, new Vector3(0f, 1.24f, 0.17f), new Vector3(0.44f, 0.28f, 0.12f), m.PlayerArmor, null, true);
            BuilderUtil.CreateVisual(PrimitiveType.Cube, "ChestStripe", body, new Vector3(0f, 1.23f, 0.24f), new Vector3(0.3f, 0.07f, 0.03f), m.PlayerAccent);
            BuilderUtil.CreateVisual(PrimitiveType.Cube, "JacketL", body, new Vector3(-0.25f, 1.06f, 0.04f), new Vector3(0.09f, 0.36f, 0.36f), m.PlayerFabric, null, true);
            BuilderUtil.CreateVisual(PrimitiveType.Cube, "JacketR", body, new Vector3(0.25f, 1.06f, 0.04f), new Vector3(0.09f, 0.36f, 0.36f), m.PlayerFabric, null, true);
            BuilderUtil.CreateVisual(PrimitiveType.Cube, "Collar", body, new Vector3(0f, 1.44f, -0.02f), new Vector3(0.44f, 0.13f, 0.38f), m.PlayerFabric, null, true);

            // Head, hood, luminous visor and breather.
            BuilderUtil.CreateVisual(PrimitiveType.Sphere, "Head", body, new Vector3(0f, 1.67f, 0.02f), new Vector3(0.35f, 0.37f, 0.35f), m.PlayerLimb, null, true);
            BuilderUtil.CreateVisual(PrimitiveType.Cube, "Hood", body, new Vector3(0f, 1.82f, -0.06f), new Vector3(0.38f, 0.16f, 0.36f), m.PlayerSuit, Quaternion.Euler(-8f, 0f, 0f), true);
            BuilderUtil.CreateVisual(PrimitiveType.Cube, "Visor", body, new Vector3(0f, 1.68f, 0.175f), new Vector3(0.3f, 0.09f, 0.08f), m.PlayerVisor);
            BuilderUtil.CreateVisual(PrimitiveType.Cube, "Breather", body, new Vector3(0f, 1.58f, 0.14f), new Vector3(0.24f, 0.1f, 0.12f), m.PlayerArmor);

            // Scarf pivot with trailing ribbons.
            Transform scarf = BuilderUtil.CreateChild("ScarfPivot", body, new Vector3(0.17f, 1.43f, -0.14f)).transform;
            BuilderUtil.CreateVisual(PrimitiveType.Cube, "ScarfTailA", scarf, new Vector3(0f, -0.1f, -0.24f), new Vector3(0.17f, 0.09f, 0.56f), m.PlayerFabric, Quaternion.Euler(-32f, 10f, 0f));
            BuilderUtil.CreateVisual(PrimitiveType.Cube, "ScarfTailB", scarf, new Vector3(0.02f, -0.2f, -0.58f), new Vector3(0.13f, 0.07f, 0.42f), m.PlayerFabric, Quaternion.Euler(-28f, 12f, 0f));
            BuilderUtil.CreateVisual(PrimitiveType.Cube, "ScarfTip", scarf, new Vector3(0.03f, -0.26f, -0.82f), new Vector3(0.1f, 0.06f, 0.24f), m.PlayerAccent, Quaternion.Euler(-26f, 12f, 0f));

            // Shoulder armor pads with accent strip.
            BuilderUtil.CreateVisual(PrimitiveType.Cube, "ShoulderPadL", body, new Vector3(-0.36f, 1.34f, 0.02f), new Vector3(0.2f, 0.13f, 0.28f), m.PlayerArmor, Quaternion.Euler(0f, 0f, 12f), true);
            BuilderUtil.CreateVisual(PrimitiveType.Cube, "ShoulderPadR", body, new Vector3(0.36f, 1.34f, 0.02f), new Vector3(0.2f, 0.13f, 0.28f), m.PlayerArmor, Quaternion.Euler(0f, 0f, -12f), true);
            BuilderUtil.CreateVisual(PrimitiveType.Cube, "ShoulderGlowL", body, new Vector3(-0.37f, 1.4f, 0.02f), new Vector3(0.05f, 0.03f, 0.24f), m.PlayerAccent, Quaternion.Euler(0f, 0f, 12f));
            BuilderUtil.CreateVisual(PrimitiveType.Cube, "ShoulderGlowR", body, new Vector3(0.37f, 1.4f, 0.02f), new Vector3(0.05f, 0.03f, 0.24f), m.PlayerAccent, Quaternion.Euler(0f, 0f, -12f));

            // SHIFT backpack module with the readable glowing sign on the back.
            BuilderUtil.CreateVisual(PrimitiveType.Cube, "ShiftModule", body, new Vector3(0f, 1.16f, -0.28f), new Vector3(0.42f, 0.48f, 0.2f), m.PlayerArmor, null, true);
            BuilderUtil.CreateVisual(PrimitiveType.Cube, "ShiftModuleInset", body, new Vector3(0f, 1.16f, -0.385f), new Vector3(0.3f, 0.36f, 0.03f), m.PlayerLimb);
            BuilderUtil.CreateVisual(PrimitiveType.Cube, "ShiftSign", body, new Vector3(0f, 1.2f, -0.405f), new Vector3(0.2f, 0.2f, 0.035f), m.PlayerVisor, Quaternion.Euler(0f, 0f, 45f));
            BuilderUtil.CreateVisual(PrimitiveType.Cube, "ShiftSignFrame", body, new Vector3(0f, 1.2f, -0.4f), new Vector3(0.27f, 0.05f, 0.03f), m.PlayerAccent);
            BuilderUtil.CreateVisual(PrimitiveType.Cube, "ShiftSignFrameV", body, new Vector3(0f, 1.2f, -0.4f), new Vector3(0.05f, 0.27f, 0.03f), m.PlayerAccent);
            BuilderUtil.CreateVisual(PrimitiveType.Cube, "ThrusterL", body, new Vector3(-0.13f, 0.9f, -0.29f), new Vector3(0.12f, 0.16f, 0.13f), m.PlayerArmor);
            BuilderUtil.CreateVisual(PrimitiveType.Cube, "ThrusterR", body, new Vector3(0.13f, 0.9f, -0.29f), new Vector3(0.12f, 0.16f, 0.13f), m.PlayerArmor);
            BuilderUtil.CreateVisual(PrimitiveType.Cube, "ThrusterGlowL", body, new Vector3(-0.13f, 0.8f, -0.3f), new Vector3(0.1f, 0.06f, 0.11f), m.PlayerAccent);
            BuilderUtil.CreateVisual(PrimitiveType.Cube, "ThrusterGlowR", body, new Vector3(0.13f, 0.8f, -0.3f), new Vector3(0.1f, 0.06f, 0.11f), m.PlayerAccent);

            // Arms (pivots at the shoulders).
            CreateRunnerArm(visualRoot, m, "ArmL", -0.4f);
            CreateRunnerArm(visualRoot, m, "ArmR", 0.4f);

            // Legs (pivots at the hips).
            CreateRunnerLeg(visualRoot, m, "LegL", -0.16f);
            CreateRunnerLeg(visualRoot, m, "LegR", 0.16f);

            return visualRoot;
        }

        private static void CreateRunnerArm(Transform visualRoot, BuilderMaterials m, string pivotName, float x)
        {
            Transform pivot = BuilderUtil.CreateChild(pivotName, visualRoot, new Vector3(x, 1.3f, 0.02f)).transform;
            BuilderUtil.CreateVisual(PrimitiveType.Capsule, "UpperArm", pivot, new Vector3(0f, -0.2f, 0f), new Vector3(0.15f, 0.25f, 0.17f), m.PlayerSuit, null, true);
            BuilderUtil.CreateVisual(PrimitiveType.Cube, "ForearmGuard", pivot, new Vector3(0f, -0.39f, 0.01f), new Vector3(0.17f, 0.17f, 0.19f), m.PlayerArmor);
            BuilderUtil.CreateVisual(PrimitiveType.Cube, "Glove", pivot, new Vector3(0f, -0.53f, 0.02f), new Vector3(0.15f, 0.14f, 0.17f), m.PlayerLimb);
            BuilderUtil.CreateVisual(PrimitiveType.Cube, "ArmGlow" + (x < 0f ? "L" : "R"), pivot, new Vector3(0f, -0.28f, -0.095f), new Vector3(0.07f, 0.22f, 0.025f), m.PlayerAccent);
        }

        private static void CreateRunnerLeg(Transform visualRoot, BuilderMaterials m, string pivotName, float x)
        {
            Transform pivot = BuilderUtil.CreateChild(pivotName, visualRoot, new Vector3(x, 0.88f, 0f)).transform;
            BuilderUtil.CreateVisual(PrimitiveType.Capsule, "Thigh", pivot, new Vector3(0f, -0.22f, 0f), new Vector3(0.2f, 0.26f, 0.22f), m.PlayerSuit, null, true);
            BuilderUtil.CreateVisual(PrimitiveType.Cube, "KneeGuard", pivot, new Vector3(0f, -0.43f, 0.075f), new Vector3(0.17f, 0.13f, 0.12f), m.PlayerArmor);
            BuilderUtil.CreateVisual(PrimitiveType.Capsule, "Shin", pivot, new Vector3(0f, -0.58f, 0f), new Vector3(0.165f, 0.23f, 0.185f), m.PlayerLimb, null, true);
            BuilderUtil.CreateVisual(PrimitiveType.Cube, "LegGlow" + (x < 0f ? "L" : "R"), pivot, new Vector3(0f, -0.3f, -0.105f), new Vector3(0.08f, 0.28f, 0.025f), m.PlayerAccent);
            BuilderUtil.CreateVisual(PrimitiveType.Cube, "Shoe" + (x < 0f ? "L" : "R"), pivot, new Vector3(0f, -0.78f, 0.09f), new Vector3(0.22f, 0.13f, 0.42f), m.PlayerSuit, null, true);
            BuilderUtil.CreateVisual(PrimitiveType.Cube, "Sole" + (x < 0f ? "L" : "R"), pivot, new Vector3(0f, -0.845f, 0.09f), new Vector3(0.24f, 0.045f, 0.44f), m.PlayerAccent);
        }

        // ------------------------------------------------------------------ obstacle helpers

        private static GameObject CreateObstacleRoot(string obstacleName, Transform parent, Vector3 localPosition, Vector3 triggerCenter, Vector3 triggerSize)
        {
            GameObject root = BuilderUtil.CreateChild(obstacleName, parent, localPosition);
            root.AddComponent<Obstacle>();
            BoxCollider trigger = root.AddComponent<BoxCollider>();
            trigger.isTrigger = true;
            trigger.center = triggerCenter;
            trigger.size = triggerSize;
            return root;
        }

        private static GameObject Part(PrimitiveType type, string childName, Transform parent, Vector3 localPosition, Vector3 localScale, Material material, List<Object> pulse = null, Quaternion? localRotation = null, bool castShadows = false)
        {
            GameObject go = BuilderUtil.CreateVisual(type, childName, parent, localPosition, localScale, material, localRotation, castShadows);
            if (pulse != null && go != null)
            {
                Renderer renderer = go.GetComponent<Renderer>();
                if (renderer != null)
                {
                    pulse.Add(renderer);
                }
            }

            return go;
        }

        /// <summary>Flat forward-pointing chevron made of two beams (apex at +Z).</summary>
        private static void CreateChevron(Transform parent, string name, Vector3 center, float width, float depth, float thickness, Material material, List<Object> pulse)
        {
            Vector3 left = center + new Vector3(-width * 0.5f, 0f, -depth * 0.5f);
            Vector3 right = center + new Vector3(width * 0.5f, 0f, -depth * 0.5f);
            Vector3 apex = center + new Vector3(0f, 0f, depth * 0.5f);
            AddPulseBeam(parent, name + "_L", left, apex, thickness, material, pulse);
            AddPulseBeam(parent, name + "_R", right, apex, thickness, material, pulse);
        }

        private static void AddPulseBeam(Transform parent, string name, Vector3 from, Vector3 to, float thickness, Material material, List<Object> pulse)
        {
            GameObject beam = BuilderUtil.CreateBeam(name, parent, from, to, thickness, material, false, 0.45f);
            if (beam != null && pulse != null)
            {
                Renderer renderer = beam.GetComponent<Renderer>();
                if (renderer != null)
                {
                    pulse.Add(renderer);
                }
            }
        }

        private static void AttachTelegraph(GameObject root, BuilderMaterials m, List<Object> pulseRenderers, Transform pulseRoot, bool danger)
        {
            var telegraph = root.AddComponent<ObstacleTelegraph>();
            BuilderUtil.Set(telegraph, "artConfig", m.Art);
            BuilderUtil.SetArray(telegraph, "pulseRenderers", pulseRenderers);
            if (pulseRoot != null && pulseRoot != root.transform)
            {
                BuilderUtil.Set(telegraph, "pulseRoot", pulseRoot);
            }

            BuilderUtil.Set(telegraph, "idleColor", danger ? m.Art.CollectibleGold : WarmTelegraphIdle);
            BuilderUtil.Set(telegraph, "alertColor", danger ? DangerTelegraphAlert : WarmTelegraphAlert);
            BuilderUtil.Set(telegraph, "maxPulseScale", 0.07f);
        }

        // ------------------------------------------------------------------ obstacles

        /// <summary>Low hurdle: jump over it. Occupies y = 0..0.85. Read: amber, upward chevrons.</summary>
        public static GameObject CreateLowHurdle(Transform parent, BuilderMaterials m, float laneX, float z)
        {
            GameObject root = CreateObstacleRoot("LowHurdle", parent, new Vector3(laneX, 0f, z), new Vector3(0f, 0.425f, 0f), new Vector3(1.5f, 0.85f, 0.45f));
            Transform t = root.transform;
            var pulse = new List<Object>();

            // Floor "jump" chevrons before the hurdle.
            Transform markers = BuilderUtil.CreateChild("TelegraphPulse", t).transform;
            CreateChevron(markers, "JumpMarkA", new Vector3(0f, 0.035f, -1.95f), 0.96f, 0.42f, 0.08f, m.TelegraphWarm, pulse);
            CreateChevron(markers, "JumpMarkB", new Vector3(0f, 0.035f, -1.35f), 0.96f, 0.42f, 0.08f, m.TelegraphWarm, pulse);
            CreateChevron(markers, "JumpMarkC", new Vector3(0f, 0.035f, -0.75f), 0.96f, 0.42f, 0.08f, m.TelegraphWarm, pulse);

            // Upright frame with hazard bars.
            Part(PrimitiveType.Cube, "PostL", t, new Vector3(-0.7f, 0.42f, 0f), new Vector3(0.13f, 0.84f, 0.42f), m.HazardDark, null, null, true);
            Part(PrimitiveType.Cube, "PostR", t, new Vector3(0.7f, 0.42f, 0f), new Vector3(0.13f, 0.84f, 0.42f), m.HazardDark, null, null, true);
            Part(PrimitiveType.Cube, "FootL", t, new Vector3(-0.7f, 0.05f, 0f), new Vector3(0.3f, 0.1f, 0.58f), m.RealitySteel);
            Part(PrimitiveType.Cube, "FootR", t, new Vector3(0.7f, 0.05f, 0f), new Vector3(0.3f, 0.1f, 0.58f), m.RealitySteel);
            Part(PrimitiveType.Cube, "Body", t, new Vector3(0f, 0.36f, 0f), new Vector3(1.3f, 0.5f, 0.24f), m.BlockerBody, null, null, true);
            Part(PrimitiveType.Cube, "TopBar", t, new Vector3(0f, 0.81f, 0f), new Vector3(1.56f, 0.11f, 0.48f), m.HazardDark, null, null, true);
            Part(PrimitiveType.Cube, "LaserBar", t, new Vector3(0f, 0.81f, -0.225f), new Vector3(1.4f, 0.075f, 0.04f), m.HazardAmber, pulse);
            Part(PrimitiveType.Cube, "LaserBarBack", t, new Vector3(0f, 0.81f, 0.225f), new Vector3(1.4f, 0.075f, 0.04f), m.HazardAmber, pulse);

            // Diagonal hazard stripes on the front body.
            for (int i = -1; i <= 1; i++)
            {
                Part(PrimitiveType.Cube, "Stripe" + (i + 1), t, new Vector3(i * 0.4f, 0.37f, -0.135f), new Vector3(0.16f, 0.46f, 0.03f), m.HazardStripe, null, Quaternion.Euler(0f, 0f, -24f));
                Part(PrimitiveType.Cube, "StripeBack" + (i + 1), t, new Vector3(i * 0.4f, 0.37f, 0.135f), new Vector3(0.16f, 0.46f, 0.03f), m.HazardStripe, null, Quaternion.Euler(0f, 0f, 24f));
            }

            // Upward arrow pylons on both posts (shape-coded "jump").
            for (int side = -1; side <= 1; side += 2)
            {
                string tag = side < 0 ? "L" : "R";
                Part(PrimitiveType.Cube, "ArrowShaft" + tag, t, new Vector3(side * 0.7f, 0.92f, 0.02f), new Vector3(0.07f, 0.36f, 0.07f), m.TelegraphWarm, pulse);
                Part(PrimitiveType.Cube, "ArrowHeadA" + tag, t, new Vector3(side * 0.7f - 0.08f, 1.08f, 0.02f), new Vector3(0.07f, 0.24f, 0.07f), m.TelegraphWarm, pulse, Quaternion.Euler(0f, 0f, 38f));
                Part(PrimitiveType.Cube, "ArrowHeadB" + tag, t, new Vector3(side * 0.7f + 0.08f, 1.08f, 0.02f), new Vector3(0.07f, 0.24f, 0.07f), m.TelegraphWarm, pulse, Quaternion.Euler(0f, 0f, -38f));
                Part(PrimitiveType.Cube, "PostCap" + tag, t, new Vector3(side * 0.7f, 1.24f, 0.02f), new Vector3(0.12f, 0.07f, 0.44f), m.HazardDark);
            }

            AttachTelegraph(root, m, pulse, markers, false);
            return root;
        }

        /// <summary>Overhead beam: slide under it. Occupies y = 1.0..2.0. Read: orange, down arrows and floor rails.</summary>
        public static GameObject CreateOverheadBeam(Transform parent, BuilderMaterials m, float laneX, float z)
        {
            GameObject root = CreateObstacleRoot("OverheadBeam", parent, new Vector3(laneX, 0f, z), new Vector3(0f, 1.5f, 0f), new Vector3(1.5f, 1.0f, 0.45f));
            Transform t = root.transform;
            var pulse = new List<Object>();

            // Floor "slide" rails before the beam: two parallel strips, not a chevron (shape-coded).
            Transform markers = BuilderUtil.CreateChild("TelegraphPulse", t).transform;
            Part(PrimitiveType.Cube, "SlideRailL1", markers, new Vector3(-0.46f, 0.035f, -1.85f), new Vector3(0.12f, 0.03f, 0.62f), m.TelegraphWarm, pulse);
            Part(PrimitiveType.Cube, "SlideRailR1", markers, new Vector3(0.46f, 0.035f, -1.85f), new Vector3(0.12f, 0.03f, 0.62f), m.TelegraphWarm, pulse);
            Part(PrimitiveType.Cube, "SlideRailL2", markers, new Vector3(-0.46f, 0.035f, -1.1f), new Vector3(0.12f, 0.03f, 0.62f), m.TelegraphWarm, pulse);
            Part(PrimitiveType.Cube, "SlideRailR2", markers, new Vector3(0.46f, 0.035f, -1.1f), new Vector3(0.12f, 0.03f, 0.62f), m.TelegraphWarm, pulse);
            Part(PrimitiveType.Cube, "SlideStopBar", markers, new Vector3(0f, 0.035f, -0.62f), new Vector3(1.04f, 0.03f, 0.1f), m.TelegraphWarm, pulse);

            // Hanging gantry.
            Part(PrimitiveType.Cube, "Beam", t, new Vector3(0f, 1.52f, 0f), new Vector3(1.5f, 0.84f, 0.42f), m.BlockerBody, null, null, true);
            Part(PrimitiveType.Cube, "BottomBar", t, new Vector3(0f, 1.05f, 0f), new Vector3(1.6f, 0.12f, 0.48f), m.HazardDark, null, null, true);
            Part(PrimitiveType.Cube, "LaserEdgeFront", t, new Vector3(0f, 1.05f, -0.25f), new Vector3(1.46f, 0.07f, 0.04f), m.HazardOrange, pulse);
            Part(PrimitiveType.Cube, "LaserEdgeBack", t, new Vector3(0f, 1.05f, 0.25f), new Vector3(1.46f, 0.07f, 0.04f), m.HazardOrange, pulse);
            Part(PrimitiveType.Cube, "TopFrame", t, new Vector3(0f, 1.98f, 0f), new Vector3(1.6f, 0.1f, 0.5f), m.HazardDark, null, null, true);

            // Warning stripes on the beam face.
            for (int i = -1; i <= 1; i++)
            {
                Part(PrimitiveType.Cube, "Stripe" + (i + 1), t, new Vector3(i * 0.45f, 1.54f, -0.225f), new Vector3(0.18f, 0.62f, 0.04f), m.HazardAmber, null, Quaternion.Euler(0f, 0f, -20f));
                Part(PrimitiveType.Cube, "StripeBack" + (i + 1), t, new Vector3(i * 0.45f, 1.54f, 0.225f), new Vector3(0.18f, 0.62f, 0.04f), m.HazardAmber, null, Quaternion.Euler(0f, 0f, 20f));
            }

            // Down arrows on the front face (shape-coded "slide").
            for (int side = -1; side <= 1; side += 2)
            {
                string tag = side < 0 ? "L" : "R";
                float x = side * 0.32f;
                Part(PrimitiveType.Cube, "DownShaft" + tag, t, new Vector3(x, 1.62f, -0.235f), new Vector3(0.08f, 0.34f, 0.03f), m.HazardOrange, pulse);
                Part(PrimitiveType.Cube, "DownHeadA" + tag, t, new Vector3(x - 0.09f, 1.45f, -0.235f), new Vector3(0.07f, 0.22f, 0.03f), m.HazardOrange, pulse, Quaternion.Euler(0f, 0f, 38f));
                Part(PrimitiveType.Cube, "DownHeadB" + tag, t, new Vector3(x + 0.09f, 1.45f, -0.235f), new Vector3(0.07f, 0.22f, 0.03f), m.HazardOrange, pulse, Quaternion.Euler(0f, 0f, -38f));
            }

            // Suspension cables to the gantry above.
            Part(PrimitiveType.Cube, "SuspensionL", t, new Vector3(-0.62f, 2.9f, 0f), new Vector3(0.07f, 1.8f, 0.07f), m.RealitySteel);
            Part(PrimitiveType.Cube, "SuspensionR", t, new Vector3(0.62f, 2.9f, 0f), new Vector3(0.07f, 1.8f, 0.07f), m.RealitySteel);
            Part(PrimitiveType.Cube, "TopClamp", t, new Vector3(0f, 3.82f, 0f), new Vector3(1.56f, 0.12f, 0.16f), m.RealitySteel);
            Part(PrimitiveType.Cube, "TopClampGlow", t, new Vector3(0f, 3.76f, 0f), new Vector3(1.2f, 0.04f, 0.18f), m.HazardAmber, pulse);

            AttachTelegraph(root, m, pulse, markers, false);
            return root;
        }

        /// <summary>Full blocker: blocks the whole lane. Change lane to pass. Read: red, lateral arrows.</summary>
        public static GameObject CreateFullBlocker(Transform parent, BuilderMaterials m, float laneX, float z)
        {
            GameObject root = CreateObstacleRoot("FullBlocker", parent, new Vector3(laneX, 0f, z), new Vector3(0f, 1.2f, 0f), new Vector3(1.5f, 2.4f, 1.06f));
            Transform t = root.transform;
            var pulse = new List<Object>();

            // Floor "change lane" bars before the blocker (two short side arrows, no jump chevron).
            Transform markers = BuilderUtil.CreateChild("TelegraphPulse", t).transform;
            Part(PrimitiveType.Cube, "LaneBarL", markers, new Vector3(-0.3f, 0.035f, -1.25f), new Vector3(0.52f, 0.03f, 0.12f), m.TelegraphWarm, pulse, Quaternion.Euler(0f, 38f, 0f));
            Part(PrimitiveType.Cube, "LaneBarR", markers, new Vector3(0.3f, 0.035f, -1.25f), new Vector3(0.52f, 0.03f, 0.12f), m.TelegraphWarm, pulse, Quaternion.Euler(0f, -38f, 0f));
            Part(PrimitiveType.Cube, "LaneBarStop", markers, new Vector3(0f, 0.035f, -0.78f), new Vector3(0.9f, 0.03f, 0.14f), m.TelegraphWarm, pulse);

            // Armored barricade mass.
            Part(PrimitiveType.Cube, "Body", t, new Vector3(0f, 1.16f, 0f), new Vector3(1.44f, 1.9f, 1.0f), m.BlockerBody, null, null, true);
            Part(PrimitiveType.Cube, "Crown", t, new Vector3(0f, 2.26f, 0f), new Vector3(1.1f, 0.38f, 0.86f), m.BlockerBody, null, null, true);
            Part(PrimitiveType.Cube, "TopCap", t, new Vector3(0f, 2.47f, 0f), new Vector3(1.24f, 0.1f, 0.94f), m.HazardDark);
            Part(PrimitiveType.Cube, "BaseFrame", t, new Vector3(0f, 0.09f, 0f), new Vector3(1.58f, 0.18f, 1.08f), m.RealitySteel, null, null, true);
            Part(PrimitiveType.Cube, "BaseGlow", t, new Vector3(0f, 0.1f, -0.55f), new Vector3(1.4f, 0.08f, 0.03f), m.HazardRed, pulse);

            // Side energy columns.
            for (int side = -1; side <= 1; side += 2)
            {
                string tag = side < 0 ? "L" : "R";
                Part(PrimitiveType.Cube, "SideColumn" + tag, t, new Vector3(side * 0.73f, 1.2f, 0f), new Vector3(0.1f, 2.1f, 0.72f), m.HazardDark);
                Part(PrimitiveType.Cube, "SideGlow" + tag, t, new Vector3(side * 0.785f, 1.2f, 0f), new Vector3(0.04f, 1.86f, 0.5f), m.HazardRed, pulse);
                Part(PrimitiveType.Cube, "SideCap" + tag, t, new Vector3(side * 0.73f, 2.34f, 0f), new Vector3(0.18f, 0.14f, 0.86f), m.HazardDark);
            }

            // Front warning panel: hazard chevrons + inset.
            Part(PrimitiveType.Cube, "FrontFrame", t, new Vector3(0f, 1.34f, -0.505f), new Vector3(1.02f, 0.96f, 0.03f), m.HazardRed, pulse);
            Part(PrimitiveType.Cube, "FrontInset", t, new Vector3(0f, 1.34f, -0.522f), new Vector3(0.84f, 0.78f, 0.03f), m.BlockerBody);
            Part(PrimitiveType.Cube, "FrontFrameBack", t, new Vector3(0f, 1.34f, 0.505f), new Vector3(1.02f, 0.96f, 0.03f), m.HazardRed, pulse);
            Part(PrimitiveType.Cube, "FrontInsetBack", t, new Vector3(0f, 1.34f, 0.522f), new Vector3(0.84f, 0.78f, 0.03f), m.BlockerBody);
            for (int i = -1; i <= 1; i += 2)
            {
                Part(PrimitiveType.Cube, "HazardSlashA" + i, t, new Vector3(0f, 1.34f, -0.54f), new Vector3(0.1f, 0.78f, 0.03f), m.HazardAmber, null, Quaternion.Euler(0f, 0f, 38f));
                Part(PrimitiveType.Cube, "HazardSlashB" + i, t, new Vector3(0f, 1.34f, -0.54f), new Vector3(0.1f, 0.78f, 0.03f), m.HazardAmber, null, Quaternion.Euler(0f, 0f, -38f));
            }

            // Left/right lane-change arrows above the panel.
            for (int side = -1; side <= 1; side += 2)
            {
                string tag = side < 0 ? "L" : "R";
                float x = side * 0.26f;
                Part(PrimitiveType.Cube, "SideArrowShaft" + tag, t, new Vector3(x, 1.96f, -0.52f), new Vector3(0.26f, 0.07f, 0.03f), m.TelegraphWarm, pulse);
                Part(PrimitiveType.Cube, "SideArrowHeadA" + tag, t, new Vector3(x + side * 0.14f, 2.02f, -0.52f), new Vector3(0.07f, 0.17f, 0.03f), m.TelegraphWarm, pulse, Quaternion.Euler(0f, 0f, side * 42f));
                Part(PrimitiveType.Cube, "SideArrowHeadB" + tag, t, new Vector3(x + side * 0.14f, 1.9f, -0.52f), new Vector3(0.07f, 0.17f, 0.03f), m.TelegraphWarm, pulse, Quaternion.Euler(0f, 0f, -side * 42f));
            }

            // Roof warning beacon.
            Part(PrimitiveType.Cube, "Beacon", t, new Vector3(0f, 2.62f, 0f), new Vector3(0.24f, 0.24f, 0.24f), m.HazardOrange, pulse, Quaternion.Euler(0f, 45f, 0f));
            Part(PrimitiveType.Cube, "BeaconMast", t, new Vector3(0f, 2.52f, 0f), new Vector3(0.07f, 0.14f, 0.07f), m.HazardDark);

            AttachTelegraph(root, m, pulse, markers, false);
            return root;
        }

        /// <summary>Oscillating barrier: slides across the middle lane; move to the side or time it.</summary>
        public static GameObject CreateOscillatingBarrier(Transform parent, BuilderMaterials m, float z, float amplitude, float speed, float phase)
        {
            GameObject root = BuilderUtil.CreateChild("OscillatingBarrier", parent, new Vector3(0f, 0f, z));
            GameObject slider = BuilderUtil.CreateChild("Slider", root.transform, Vector3.zero);
            slider.AddComponent<Obstacle>();
            BoxCollider trigger = slider.AddComponent<BoxCollider>();
            trigger.isTrigger = true;
            trigger.center = new Vector3(0f, 1.2f, 0f);
            trigger.size = new Vector3(1.5f, 2.4f, 1.0f);

            var oscillating = slider.AddComponent<OscillatingObstacle>();
            BuilderUtil.Set(oscillating, "amplitude", amplitude);
            BuilderUtil.Set(oscillating, "speed", speed);
            BuilderUtil.Set(oscillating, "phase", phase);
            BuilderUtil.SetBool(oscillating, "pauseWhenNotRunning", true);

            Transform t = slider.transform;
            var pulse = new List<Object>();

            // Floor sweep markers that travel with the slider.
            Transform markers = BuilderUtil.CreateChild("TelegraphPulse", t).transform;
            for (int side = -1; side <= 1; side += 2)
            {
                string tag = side < 0 ? "L" : "R";
                CreateChevron(markers, "Sweep" + tag, new Vector3(side * 0.42f, 0.035f, -1.25f), 0.56f, 0.3f, 0.07f, m.TelegraphWarm, pulse);
                Part(PrimitiveType.Cube, "SweepTail" + tag, markers, new Vector3(side * 0.42f, 0.035f, -1.72f), new Vector3(0.5f, 0.03f, 0.1f), m.TelegraphWarm, pulse);
            }

            // Floating hunter block.
            Part(PrimitiveType.Cube, "Body", t, new Vector3(0f, 1.22f, 0f), new Vector3(1.38f, 1.9f, 0.86f), m.BlockerBody, null, null, true);
            Part(PrimitiveType.Cube, "BodyUpper", t, new Vector3(0f, 2.2f, 0f), new Vector3(1.08f, 0.34f, 0.72f), m.BlockerBody, null, null, true);
            Part(PrimitiveType.Cube, "BandLow", t, new Vector3(0f, 0.58f, 0f), new Vector3(1.52f, 0.16f, 0.94f), m.HazardAmber, pulse, null, true);
            Part(PrimitiveType.Cube, "BandHigh", t, new Vector3(0f, 1.86f, 0f), new Vector3(1.52f, 0.16f, 0.94f), m.HazardAmber, pulse, null, true);
            Part(PrimitiveType.Cube, "TopCap", t, new Vector3(0f, 2.4f, 0f), new Vector3(1.36f, 0.1f, 0.86f), m.HazardDark);
            Part(PrimitiveType.Cube, "SensorStripFront", t, new Vector3(0f, 1.22f, -0.44f), new Vector3(0.82f, 0.3f, 0.04f), m.HazardRed, pulse);
            Part(PrimitiveType.Cube, "SensorStripBack", t, new Vector3(0f, 1.22f, 0.44f), new Vector3(0.82f, 0.3f, 0.04f), m.HazardRed, pulse);
            Part(PrimitiveType.Cube, "CenterLens", t, new Vector3(0f, 1.22f, -0.465f), new Vector3(0.3f, 0.22f, 0.04f), m.TelegraphWarm, pulse);
            Part(PrimitiveType.Cube, "CenterLensBack", t, new Vector3(0f, 1.22f, 0.465f), new Vector3(0.3f, 0.22f, 0.04f), m.TelegraphWarm, pulse);

            for (int side = -1; side <= 1; side += 2)
            {
                string tag = side < 0 ? "L" : "R";
                Part(PrimitiveType.Cube, "Headlight" + tag, t, new Vector3(side * 0.46f, 1.04f, -0.44f), new Vector3(0.2f, 0.18f, 0.05f), m.HazardOrange, pulse);
                Part(PrimitiveType.Cylinder, "ThrusterPod" + tag, t, new Vector3(side * 0.8f, 1.2f, 0f), new Vector3(0.22f, 0.62f, 0.3f), m.RealitySteel);
                Part(PrimitiveType.Cube, "ThrusterGlow" + tag, t, new Vector3(side * 0.83f, 0.62f, 0f), new Vector3(0.16f, 0.1f, 0.46f), m.HazardAmber, pulse);
                Part(PrimitiveType.Cube, "ThrusterGlowTop" + tag, t, new Vector3(side * 0.83f, 1.78f, 0f), new Vector3(0.16f, 0.1f, 0.46f), m.HazardAmber, pulse);
            }

            for (int i = -1; i <= 1; i += 2)
            {
                Part(PrimitiveType.Cube, "Stripes" + i, t, new Vector3(0f, 1.54f, -0.445f), new Vector3(0.12f, 0.9f, 0.03f), m.HazardStripe, null, Quaternion.Euler(0f, 0f, 32f * i));
                Part(PrimitiveType.Cube, "StripesBack" + i, t, new Vector3(0f, 1.54f, 0.445f), new Vector3(0.12f, 0.9f, 0.03f), m.HazardStripe, null, Quaternion.Euler(0f, 0f, 32f * i));
            }

            AttachTelegraph(slider, m, pulse, markers, false);
            return root;
        }

        /// <summary>Full-width energy barrier that only exists (visually and physically) in one dimension.</summary>
        public static GameObject CreateDimensionBarrier(Transform parent, BuilderMaterials m, float z, DimensionId activeIn)
        {
            bool echo = activeIn == DimensionId.Echo;
            string barrierName = echo ? "EchoBarrier" : "RealityBarrier";
            Material mat = echo ? m.BarrierEcho : m.BarrierReality;
            Material core = echo ? m.BarrierEchoCore : m.BarrierRealityCore;
            Material accent = echo ? m.NeonAmber : m.NeonAmber;

            GameObject root = BuilderUtil.CreateChild(barrierName, parent, new Vector3(0f, 0f, z));
            var dimensionObject = root.AddComponent<DimensionObject>();
            BuilderUtil.Set(dimensionObject, "activeIn", (int)(echo ? DimensionMask.Echo : DimensionMask.Reality));
            root.AddComponent<Obstacle>();
            BoxCollider trigger = root.AddComponent<BoxCollider>();
            trigger.isTrigger = true;
            trigger.center = new Vector3(0f, 1.35f, 0f);
            trigger.size = new Vector3(7.3f, 2.7f, 0.5f);

            Transform t = root.transform;
            var pulse = new List<Object>();

            // Energy field: layered slabs so the front face reads as a translucent veil with a hot core.
            Part(PrimitiveType.Cube, "Field", t, new Vector3(0f, 1.3f, 0f), new Vector3(7.0f, 2.5f, 0.12f), mat);
            Part(PrimitiveType.Cube, "FieldInner", t, new Vector3(0f, 1.3f, 0f), new Vector3(6.3f, 1.9f, 0.2f), mat);
            Part(PrimitiveType.Cube, "CoreBar", t, new Vector3(0f, 1.3f, -0.12f), new Vector3(6.3f, 0.22f, 0.05f), core, pulse);
            Part(PrimitiveType.Cube, "CoreBarBack", t, new Vector3(0f, 1.3f, 0.12f), new Vector3(6.3f, 0.22f, 0.05f), core, pulse);
            Part(PrimitiveType.Cube, "CoreSpine", t, new Vector3(0f, 1.3f, -0.12f), new Vector3(0.24f, 1.95f, 0.05f), core, pulse);

            // Central sigil diamond, rotated 45 degrees around Z and facing the runner.
            Part(PrimitiveType.Cube, "SigilOuter", t, new Vector3(0f, 1.34f, -0.14f), new Vector3(0.78f, 0.78f, 0.06f), mat, pulse, Quaternion.Euler(0f, 0f, 45f));
            Part(PrimitiveType.Cube, "SigilCore", t, new Vector3(0f, 1.34f, -0.17f), new Vector3(0.42f, 0.42f, 0.05f), core, pulse, Quaternion.Euler(0f, 0f, 45f));
            Part(PrimitiveType.Cube, "SigilBack", t, new Vector3(0f, 1.34f, 0.14f), new Vector3(0.78f, 0.78f, 0.06f), mat, pulse, Quaternion.Euler(0f, 0f, 45f));

            // Scan bars and diagonal lattice on both faces.
            for (int i = -1; i <= 1; i += 2)
            {
                Part(PrimitiveType.Cube, "ScanBarA" + i, t, new Vector3(0f, 1.3f + i * 0.62f, -0.13f), new Vector3(5.6f, 0.09f, 0.04f), core, pulse);
                Part(PrimitiveType.Cube, "ScanBarB" + i, t, new Vector3(0f, 1.3f + i * 0.62f, 0.13f), new Vector3(5.6f, 0.09f, 0.04f), core, pulse);
                Part(PrimitiveType.Cube, "LatticeA" + i, t, new Vector3(0f, 1.3f, -0.125f), new Vector3(0.08f, 2.3f, 0.04f), mat, null, Quaternion.Euler(0f, 0f, 52f * i));
                Part(PrimitiveType.Cube, "LatticeB" + i, t, new Vector3(0f, 1.3f, 0.125f), new Vector3(0.08f, 2.3f, 0.04f), mat, null, Quaternion.Euler(0f, 0f, 52f * i));
            }

            for (int i = -2; i <= 2; i++)
            {
                if (i == 0)
                {
                    continue;
                }

                Part(PrimitiveType.Cube, "Grid" + (i + 2), t, new Vector3(i * 1.2f, 1.3f, -0.085f), new Vector3(0.06f, 2.35f, 0.05f), m.HazardDark);
                Part(PrimitiveType.Cube, "GridBack" + (i + 2), t, new Vector3(i * 1.2f, 1.3f, 0.085f), new Vector3(0.06f, 2.35f, 0.05f), m.HazardDark);
            }

            // Frame: rails, pylons, caps, crystals.
            Part(PrimitiveType.Cube, "TopRail", t, new Vector3(0f, 2.7f, 0f), new Vector3(7.5f, 0.18f, 0.46f), m.HazardDark, null, null, true);
            Part(PrimitiveType.Cube, "TopGlow", t, new Vector3(0f, 2.58f, -0.2f), new Vector3(7.2f, 0.06f, 0.04f), core, pulse);
            Part(PrimitiveType.Cube, "TopGlowBack", t, new Vector3(0f, 2.58f, 0.2f), new Vector3(7.2f, 0.06f, 0.04f), core, pulse);
            Part(PrimitiveType.Cube, "BottomRail", t, new Vector3(0f, 0.05f, 0f), new Vector3(7.44f, 0.1f, 0.42f), m.HazardDark);
            Part(PrimitiveType.Cube, "BottomGlow", t, new Vector3(0f, 0.11f, -0.21f), new Vector3(7.0f, 0.04f, 0.03f), accent, pulse);

            for (int side = -1; side <= 1; side += 2)
            {
                string tag = side < 0 ? "L" : "R";
                Part(PrimitiveType.Cube, "Pylon" + tag, t, new Vector3(side * 3.62f, 1.42f, 0f), new Vector3(0.36f, 2.85f, 0.58f), m.HazardDark, null, null, true);
                Part(PrimitiveType.Cube, "PylonCap" + tag, t, new Vector3(side * 3.62f, 2.9f, 0f), new Vector3(0.5f, 0.14f, 0.7f), m.HazardDark);
                Part(PrimitiveType.Cube, "PylonGlow" + tag, t, new Vector3(side * 3.62f, 1.42f, -0.3f), new Vector3(0.12f, 2.4f, 0.04f), core, pulse);
                Part(PrimitiveType.Cube, "PylonGlowBack" + tag, t, new Vector3(side * 3.62f, 1.42f, 0.3f), new Vector3(0.12f, 2.4f, 0.04f), core, pulse);
                Part(PrimitiveType.Cube, "PylonCrystal" + tag, t, new Vector3(side * 3.62f, 3.36f, 0f), new Vector3(0.34f, 0.34f, 0.34f), mat, pulse, Quaternion.Euler(0f, 45f, 45f));
            }

            // Floating rifts above the rail, outside the runner line of sight.
            for (int i = -1; i <= 1; i++)
            {
                Part(PrimitiveType.Cube, "DriftShard" + (i + 1), t, new Vector3(i * 2.3f, 3.15f + Mathf.Abs(i) * 0.15f, 0f), new Vector3(0.2f, 0.2f, 0.2f), mat, pulse, Quaternion.Euler(0f, 45f, 45f));
            }

            AttachTelegraph(root, m, pulse, null, true);
            return root;
        }

        // ------------------------------------------------------------------ collectibles & hazards

        public static GameObject CreateShard(Transform parent, BuilderMaterials m, float x, float y, float z, int value = 1)
        {
            GameObject root = BuilderUtil.CreateChild("EchoShard", parent, new Vector3(x, y, z));
            SphereCollider trigger = root.AddComponent<SphereCollider>();
            trigger.isTrigger = true;
            trigger.radius = 0.72f;

            var collectible = root.AddComponent<Collectible>();
            BuilderUtil.Set(collectible, "value", value);

            GameObject visual = BuilderUtil.CreateChild("Visual", root.transform);
            BuilderUtil.CreateVisual(PrimitiveType.Cube, "Crystal", visual.transform, Vector3.zero, new Vector3(0.32f, 0.32f, 0.32f), m.Shard,
                Quaternion.Euler(0f, 45f, 45f));
            BuilderUtil.CreateVisual(PrimitiveType.Cube, "Core", visual.transform, Vector3.zero, new Vector3(0.09f, 0.52f, 0.09f), m.ShardCore,
                Quaternion.Euler(0f, 45f, 45f));
            BuilderUtil.Set(collectible, "visual", visual.transform);
            return root;
        }

        public static void CreateKillZone(Transform parent, float z, float sizeZ, float y = -3.4f, float width = 40f)
        {
            GameObject root = BuilderUtil.CreateChild("KillZone", parent, new Vector3(0f, y, z));
            BoxCollider trigger = root.AddComponent<BoxCollider>();
            trigger.isTrigger = true;
            trigger.center = Vector3.zero;
            trigger.size = new Vector3(width, 2f, sizeZ);
            root.AddComponent<ShiftRun.Core.KillZone>();
        }

        /// <summary>Perfect Shift timing window arch covering the whole track.</summary>
        public static GameObject CreateGate(Transform parent, BuilderMaterials m, float z, float length, float width = 7.1f)
        {
            GameObject root = BuilderUtil.CreateChild("PerfectShiftGate", parent, new Vector3(0f, 0f, z));
            BoxCollider trigger = root.AddComponent<BoxCollider>();
            trigger.isTrigger = true;
            trigger.center = new Vector3(0f, 1.5f, 0f);
            trigger.size = new Vector3(width, 3f, length);
            root.AddComponent<PerfectShiftGate>();

            Transform t = root.transform;
            float half = width * 0.5f - 0.2f;

            // Twin pylons with layered base, glow strip and crystal finial.
            for (int side = -1; side <= 1; side += 2)
            {
                string tag = side < 0 ? "L" : "R";
                Part(PrimitiveType.Cube, "PylonBase" + tag, t, new Vector3(side * half, 0.3f, 0f), new Vector3(0.42f, 0.6f, 0.56f), m.RealitySteel, null, null, true);
                Part(PrimitiveType.Cube, "Pylon" + tag, t, new Vector3(side * half, 1.72f, 0f), new Vector3(0.24f, 2.5f, 0.4f), m.EchoLilac, null, null, true);
                Part(PrimitiveType.Cube, "PylonGlow" + tag, t, new Vector3(side * (half - 0.125f), 1.72f, 0f), new Vector3(0.05f, 2.3f, 0.2f), m.GateGlow);
                Part(PrimitiveType.Cube, "PylonGlowBack" + tag, t, new Vector3(side * half, 1.72f, 0.2f), new Vector3(0.14f, 2.3f, 0.04f), m.GateCool);
                Part(PrimitiveType.Cube, "Cap" + tag, t, new Vector3(side * half, 3.06f, 0f), new Vector3(0.4f, 0.16f, 0.56f), m.HazardDark);
                Part(PrimitiveType.Cube, "Finial" + tag, t, new Vector3(side * half, 3.36f, 0f), new Vector3(0.22f, 0.22f, 0.22f), m.GateGlow, null, Quaternion.Euler(0f, 45f, 45f));
            }

            // Crown beam with a central marker.
            Part(PrimitiveType.Cube, "TopBeam", t, new Vector3(0f, 3.06f, 0f), new Vector3(width - 0.7f, 0.12f, 0.32f), m.EchoLilac, null, null, true);
            Part(PrimitiveType.Cube, "TopBeamGlow", t, new Vector3(0f, 2.98f, -0.13f), new Vector3(width - 1.0f, 0.045f, 0.05f), m.GateGlow);
            Part(PrimitiveType.Cube, "TopBeamGlowBack", t, new Vector3(0f, 2.98f, 0.13f), new Vector3(width - 1.0f, 0.045f, 0.05f), m.GateCool);
            Part(PrimitiveType.Cube, "Beacon", t, new Vector3(0f, 3.06f, 0f), new Vector3(0.42f, 0.42f, 0.42f), m.GateGlow, null, Quaternion.Euler(0f, 0f, 45f));
            Part(PrimitiveType.Cube, "BeaconCore", t, new Vector3(0f, 3.06f, -0.16f), new Vector3(0.2f, 0.2f, 0.12f), m.ShardCore, null, Quaternion.Euler(0f, 0f, 45f));

            // Hanging crystal tabs above head height (never inside the runner silhouette).
            for (int i = -2; i <= 2; i++)
            {
                if (i == 0)
                {
                    continue;
                }

                float x = i * 1.16f;
                float drop = 0.26f + (Mathf.Abs(i) % 2) * 0.12f;
                Part(PrimitiveType.Cube, "Tab" + (i + 2), t, new Vector3(x, 3.0f - drop * 0.5f, 0f), new Vector3(0.05f, drop, 0.05f), m.GateCool);
                Part(PrimitiveType.Cube, "TabTip" + (i + 2), t, new Vector3(x, 2.98f - drop, 0f), new Vector3(0.14f, 0.14f, 0.14f), m.GateGlow, null, Quaternion.Euler(0f, 45f, 45f));
            }

            // Floor guidance: edges, entry/exit bars, forward chevrons in the middle lane.
            Part(PrimitiveType.Cube, "FloorEdgeL", t, new Vector3(-half + 0.3f, 0.03f, 0f), new Vector3(0.1f, 0.045f, length), m.GateGlow);
            Part(PrimitiveType.Cube, "FloorEdgeR", t, new Vector3(half - 0.3f, 0.03f, 0f), new Vector3(0.1f, 0.045f, length), m.GateGlow);
            Part(PrimitiveType.Cube, "FloorBarA", t, new Vector3(0f, 0.03f, -length * 0.5f + 0.2f), new Vector3(width - 1.2f, 0.045f, 0.12f), m.GateCool);
            Part(PrimitiveType.Cube, "FloorBarB", t, new Vector3(0f, 0.03f, length * 0.5f - 0.2f), new Vector3(width - 1.2f, 0.045f, 0.12f), m.GateCool);
            CreateChevron(t, "GateChevronA", new Vector3(0f, 0.035f, -length * 0.25f), 0.96f, 0.42f, 0.07f, m.GateGlow, null);
            CreateChevron(t, "GateChevronB", new Vector3(0f, 0.035f, length * 0.25f), 0.96f, 0.42f, 0.07f, m.GateGlow, null);
            return root;
        }

        // ------------------------------------------------------------------ echo trail anchor

        /// <summary>
        /// Echo Trail anchor. <paramref name="trailLocalStartZ"/> and <paramref name="trailLength"/> are
        /// relative to the anchor root; hold-zone offsets are relative to the anchor as well.
        /// </summary>
        public static EchoTrailAnchor CreateAnchor(
            Transform parent,
            BuilderMaterials m,
            EchoTrailConfig config,
            float anchorZ,
            float zoneDepth,
            float trailLocalStartZ,
            float trailLength,
            float trailStartOffsetZ,
            float trailEndOffsetZ)
        {
            GameObject root = BuilderUtil.CreateChild("EchoTrailAnchor", parent, new Vector3(0f, 0f, anchorZ));
            float zoneCenterZ = zoneDepth * 0.5f;
            BoxCollider trigger = root.AddComponent<BoxCollider>();
            trigger.isTrigger = true;
            trigger.center = new Vector3(0f, 1.5f, zoneCenterZ);
            trigger.size = new Vector3(7.3f, 3.0f, zoneDepth);

            var anchor = root.AddComponent<EchoTrailAnchor>();
            BuilderUtil.Set(anchor, "config", config);
            BuilderUtil.Set(anchor, "trailStartOffsetZ", trailStartOffsetZ);
            BuilderUtil.Set(anchor, "trailEndOffsetZ", trailEndOffsetZ);

            // Idle marker: amber pad, forward chevrons, beacon pylons and floating cue diamonds.
            GameObject idle = BuilderUtil.CreateChild("AnchorIdleVisual", root.transform);
            Transform idleT = idle.transform;
            BuilderUtil.CreateVisual(PrimitiveType.Cylinder, "Pad", idleT, new Vector3(0f, 0.035f, zoneCenterZ), new Vector3(2.9f, 0.035f, 2.9f), m.GateGlow);
            BuilderUtil.CreateVisual(PrimitiveType.Cylinder, "PadInner", idleT, new Vector3(0f, 0.05f, zoneCenterZ), new Vector3(1.9f, 0.03f, 1.9f), m.TelegraphWarm);
            BuilderUtil.CreateVisual(PrimitiveType.Cube, "PadRingA", idleT, new Vector3(0f, 0.04f, zoneCenterZ + 1.2f), new Vector3(1.7f, 0.03f, 0.12f), m.NeonAmber);
            BuilderUtil.CreateVisual(PrimitiveType.Cube, "PadRingB", idleT, new Vector3(0f, 0.04f, zoneCenterZ - 1.2f), new Vector3(1.7f, 0.03f, 0.12f), m.NeonAmber);
            BuilderUtil.CreateVisual(PrimitiveType.Cube, "PadRingL", idleT, new Vector3(-1.2f, 0.04f, zoneCenterZ), new Vector3(0.12f, 0.03f, 1.7f), m.NeonAmber);
            BuilderUtil.CreateVisual(PrimitiveType.Cube, "PadRingR", idleT, new Vector3(1.2f, 0.04f, zoneCenterZ), new Vector3(0.12f, 0.03f, 1.7f), m.NeonAmber);
            for (int i = 0; i < 3; i++)
            {
                float cz = zoneCenterZ - 1.3f + i * 1.3f;
                CreateChevron(idleT, "IdleChevron" + i, new Vector3(0f, 0.065f, cz), 0.86f, 0.36f, 0.06f, m.NeonAmber, null);
            }

            for (int side = -1; side <= 1; side += 2)
            {
                string tag = side < 0 ? "L" : "R";
                BuilderUtil.CreateVisual(PrimitiveType.Cube, "BeaconBase" + tag, idleT, new Vector3(side * 3.2f, 0.24f, zoneCenterZ), new Vector3(0.34f, 0.48f, 0.34f), m.RealitySteel, null, true);
                BuilderUtil.CreateVisual(PrimitiveType.Cube, "Beacon" + tag, idleT, new Vector3(side * 3.2f, 0.85f, zoneCenterZ), new Vector3(0.16f, 0.82f, 0.16f), m.NeonAmber);
                BuilderUtil.CreateVisual(PrimitiveType.Cube, "BeaconCap" + tag, idleT, new Vector3(side * 3.2f, 1.33f, zoneCenterZ), new Vector3(0.28f, 0.12f, 0.28f), m.RealitySteel);
                BuilderUtil.CreateVisual(PrimitiveType.Cube, "BeaconCue" + tag, idleT, new Vector3(side * 3.2f, 1.85f, zoneCenterZ), new Vector3(0.3f, 0.3f, 0.3f), m.GateGlow, Quaternion.Euler(0f, 45f, 45f));
            }

            // Active arch: cyan/gold pillars, crown, floor rails and crystal crown.
            GameObject active = BuilderUtil.CreateChild("AnchorActiveVisual", root.transform);
            Transform activeT = active.transform;
            for (int side = -1; side <= 1; side += 2)
            {
                string tag = side < 0 ? "L" : "R";
                BuilderUtil.CreateVisual(PrimitiveType.Cube, "PillarBase" + tag, activeT, new Vector3(side * 3.25f, 0.2f, zoneCenterZ), new Vector3(0.44f, 0.4f, 0.44f), m.RealitySteel);
                BuilderUtil.CreateVisual(PrimitiveType.Cube, "Pillar" + tag, activeT, new Vector3(side * 3.25f, 1.7f, zoneCenterZ), new Vector3(0.2f, 3.0f, 0.2f), m.EchoLilac);
                BuilderUtil.CreateVisual(PrimitiveType.Cube, "PillarGlow" + tag, activeT, new Vector3(side * 3.25f, 1.7f, zoneCenterZ - 0.11f), new Vector3(0.08f, 2.8f, 0.04f), m.GateCool);
                BuilderUtil.CreateVisual(PrimitiveType.Cube, "PillarCap" + tag, activeT, new Vector3(side * 3.25f, 3.3f, zoneCenterZ), new Vector3(0.34f, 0.16f, 0.34f), m.RealitySteel);
                BuilderUtil.CreateVisual(PrimitiveType.Cube, "PillarCrystal" + tag, activeT, new Vector3(side * 3.25f, 3.72f, zoneCenterZ), new Vector3(0.3f, 0.3f, 0.3f), m.GateGlow, Quaternion.Euler(0f, 45f, 45f));
            }

            BuilderUtil.CreateVisual(PrimitiveType.Cube, "ArchBeam", activeT, new Vector3(0f, 3.36f, zoneCenterZ), new Vector3(6.72f, 0.16f, 0.3f), m.EchoLilac, null, true);
            BuilderUtil.CreateVisual(PrimitiveType.Cube, "ArchGlow", activeT, new Vector3(0f, 3.27f, zoneCenterZ - 0.14f), new Vector3(6.2f, 0.05f, 0.05f), m.GateCool);
            BuilderUtil.CreateVisual(PrimitiveType.Cube, "ArchCrest", activeT, new Vector3(0f, 3.36f, zoneCenterZ), new Vector3(0.5f, 0.3f, 0.34f), m.GateGlow);
            BuilderUtil.CreateVisual(PrimitiveType.Cube, "ArchCrestCore", activeT, new Vector3(0f, 3.36f, zoneCenterZ - 0.18f), new Vector3(0.24f, 0.24f, 0.1f), m.ShardCore, Quaternion.Euler(0f, 0f, 45f));
            BuilderUtil.CreateVisual(PrimitiveType.Cube, "FloorRailL", activeT, new Vector3(-3.1f, 0.045f, zoneCenterZ), new Vector3(0.12f, 0.05f, zoneDepth - 0.6f), m.GateCool);
            BuilderUtil.CreateVisual(PrimitiveType.Cube, "FloorRailR", activeT, new Vector3(3.1f, 0.045f, zoneCenterZ), new Vector3(0.12f, 0.05f, zoneDepth - 0.6f), m.GateCool);
            BuilderUtil.CreateVisual(PrimitiveType.Cube, "FloorBarIn", activeT, new Vector3(0f, 0.04f, zoneCenterZ - zoneDepth * 0.5f + 0.2f), new Vector3(6.1f, 0.045f, 0.1f), m.GateGlow);
            BuilderUtil.CreateVisual(PrimitiveType.Cube, "FloorBarOut", activeT, new Vector3(0f, 0.04f, zoneCenterZ + zoneDepth * 0.5f - 0.2f), new Vector3(6.1f, 0.045f, 0.1f), m.GateGlow);
            for (int i = -2; i <= 2; i++)
            {
                if (i == 0)
                {
                    continue;
                }

                BuilderUtil.CreateVisual(PrimitiveType.Cube, "ArchTooth" + (i + 2), activeT, new Vector3(i * 1.16f, 3.16f, zoneCenterZ), new Vector3(0.05f, 0.26f, 0.05f), m.GateCool);
            }

            // Temporary trail platforms (inactive until the anchor fires in Echo).
            GameObject trailRoot = BuilderUtil.CreateChild("TrailRoot", root.transform);
            Transform trailT = trailRoot.transform;
            float trailCenterZ = trailLocalStartZ + trailLength * 0.5f;
            float[] lanes = { -2f, 0f, 2f };
            var trailPulse = new List<Object>();
            var warningBeacons = new List<Object>();

            for (int i = 0; i < lanes.Length; i++)
            {
                float lx = lanes[i];
                BuilderUtil.CreateSolid(PrimitiveType.Cube, "TrailSlab_L" + (i + 1), trailT,
                    new Vector3(lx, -0.12f, trailCenterZ), new Vector3(1.72f, 0.24f, trailLength), m.TrailPlatform);
                Part(PrimitiveType.Cube, "SlabEdgeIn" + i, trailT, new Vector3(lx, 0.02f, trailCenterZ), new Vector3(0.08f, 0.045f, trailLength - 0.2f), m.TrailCore, trailPulse);
                Part(PrimitiveType.Cube, "SlabEdgeOut" + i, trailT, new Vector3(lx, -0.13f, trailCenterZ), new Vector3(0.06f, 0.16f, trailLength - 0.2f), m.TrailPlatform, trailPulse);
                Part(PrimitiveType.Cube, "SlabGuide" + i, trailT, new Vector3(lx, 0.018f, trailCenterZ), new Vector3(0.09f, 0.03f, trailLength - 0.5f), m.TrailPlatform, trailPulse);
            }

            for (int k = 0; k <= 4; k++)
            {
                float beamZ = trailLocalStartZ + trailLength * (k / 4f);
                Part(PrimitiveType.Cube, "CrossBeam" + k, trailT, new Vector3(0f, -0.28f, beamZ), new Vector3(7.1f, 0.12f, 0.28f), m.EchoMauve, trailPulse);
                Part(PrimitiveType.Cube, "CrossBeamGlow" + k, trailT, new Vector3(0f, -0.35f, beamZ), new Vector3(6.6f, 0.05f, 0.1f), m.TrailCore, trailPulse);
            }

            Part(PrimitiveType.Cube, "SideGlowL", trailT, new Vector3(-3.44f, 0.06f, trailCenterZ), new Vector3(0.12f, 0.3f, trailLength), m.TrailPlatform, trailPulse);
            Part(PrimitiveType.Cube, "SideGlowR", trailT, new Vector3(3.44f, 0.06f, trailCenterZ), new Vector3(0.12f, 0.3f, trailLength), m.TrailPlatform, trailPulse);
            Part(PrimitiveType.Cube, "SideCoreL", trailT, new Vector3(-3.45f, 0.24f, trailCenterZ), new Vector3(0.07f, 0.05f, trailLength), m.TrailCore, trailPulse);
            Part(PrimitiveType.Cube, "SideCoreR", trailT, new Vector3(3.45f, 0.24f, trailCenterZ), new Vector3(0.07f, 0.05f, trailLength), m.TrailCore, trailPulse);

            // Edge warning beacons (pulsed by EchoTrailVisuals when the trail is about to expire).
            int beaconCount = 6;
            for (int k = 0; k < beaconCount; k++)
            {
                float bz = trailLocalStartZ + (k + 0.5f) * trailLength / beaconCount;
                Part(PrimitiveType.Cube, "EdgeBeaconL" + k, trailT, new Vector3(-3.5f, 0.12f, bz), new Vector3(0.14f, 0.36f, 0.36f), m.TelegraphWarm, warningBeacons);
                Part(PrimitiveType.Cube, "EdgeBeaconR" + k, trailT, new Vector3(3.5f, 0.12f, bz), new Vector3(0.14f, 0.36f, 0.36f), m.TelegraphWarm, warningBeacons);
            }

            for (int lane = 0; lane < lanes.Length; lane++)
            {
                for (int k = 0; k < 5; k++)
                {
                    float chevronZ = trailLocalStartZ + (k + 0.5f) * trailLength / 5f;
                    CreateChevron(trailT, "Chevron_" + lane + "_" + k, new Vector3(lanes[lane], 0.035f, chevronZ), 0.84f, 0.34f, 0.055f, m.TrailCore, trailPulse);
                }
            }

            // World-space energy sparks floating above the active trail (outside trailRoot so blinking never hides them).
            ParticleSystem trailSparks = CreateTrailSparks(root.transform, new Vector3(0f, 1.1f, trailCenterZ), new Vector3(6.4f, 1.4f, trailLength - 0.6f), m.VfxSpark, m.Art.EchoCyan, m.Art.EchoGold);

            var visuals = root.AddComponent<EchoTrailVisuals>();
            BuilderUtil.Set(visuals, "anchor", anchor);
            BuilderUtil.Set(visuals, "config", config);
            BuilderUtil.Set(visuals, "artConfig", m.Art);
            BuilderUtil.SetArray(visuals, "trailPulseRenderers", trailPulse);
            BuilderUtil.SetArray(visuals, "warningBeaconRenderers", warningBeacons);
            BuilderUtil.Set(visuals, "trailSparks", trailSparks);

            BuilderUtil.Set(anchor, "anchorIdleVisual", idle);
            BuilderUtil.Set(anchor, "anchorActiveVisual", active);
            BuilderUtil.Set(anchor, "trailRoot", trailRoot);
            trailRoot.SetActive(false);
            active.SetActive(false);
            return anchor;
        }

        private static ParticleSystem CreateTrailSparks(Transform parent, Vector3 localPosition, Vector3 boxSize, Material material, Color colorA, Color colorB)
        {
            GameObject go = BuilderUtil.CreateChild("TrailSparks", parent, localPosition);
            var ps = go.AddComponent<ParticleSystem>();
            var main = ps.main;
            main.loop = true;
            main.playOnAwake = false;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.startLifetime = new ParticleSystem.MinMaxCurve(0.7f, 1.5f);
            main.startSpeed = new ParticleSystem.MinMaxCurve(0.1f, 0.55f);
            main.startSize = new ParticleSystem.MinMaxCurve(0.05f, 0.13f);
            main.startColor = new ParticleSystem.MinMaxGradient(colorA, colorB);
            main.gravityModifier = -0.04f;
            main.maxParticles = 64;

            var emission = ps.emission;
            emission.enabled = false;
            emission.rateOverTime = 0f;

            var shape = ps.shape;
            shape.enabled = true;
            shape.shapeType = ParticleSystemShapeType.Box;
            shape.scale = boxSize;

            var renderer = go.GetComponent<ParticleSystemRenderer>();
            renderer.sharedMaterial = material;
            renderer.renderMode = ParticleSystemRenderMode.Billboard;
            renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            renderer.receiveShadows = false;
            return ps;
        }

        // ------------------------------------------------------------------ parkour rail

        public static ParkourRailModule CreateRailModule(Transform parent, BuilderMaterials m, float startZ, float length)
        {
            GameObject root = BuilderUtil.CreateChild("ParkourRailModule", parent, new Vector3(0f, 0f, startZ));
            BoxCollider trigger = root.AddComponent<BoxCollider>();
            trigger.isTrigger = true;
            trigger.center = new Vector3(0f, 1.3f, 0f);
            trigger.size = new Vector3(2.0f, 2.6f, 1.0f);

            Transform railStart = BuilderUtil.CreateChild("RailStart", root.transform, new Vector3(0f, 1.1f, 0f)).transform;
            Transform railEnd = BuilderUtil.CreateChild("RailEnd", root.transform, new Vector3(0f, 1.1f, length)).transform;
            var module = root.AddComponent<ParkourRailModule>();
            BuilderUtil.Set(module, "railStart", railStart);
            BuilderUtil.Set(module, "railEnd", railEnd);
            BuilderUtil.Set(module, "railHeight", 1.1f);

            Transform t = root.transform;
            float centerZ = length * 0.5f;
            BuilderUtil.CreateVisual(PrimitiveType.Cube, "Rail", t, new Vector3(0f, 1.01f, centerZ), new Vector3(0.22f, 0.18f, length), m.RailMetal);
            BuilderUtil.CreateVisual(PrimitiveType.Cube, "RailGlow", t, new Vector3(0f, 0.9f, centerZ), new Vector3(0.1f, 0.04f, length), m.RailGlow);
            BuilderUtil.CreateVisual(PrimitiveType.Cube, "RailTopGlow", t, new Vector3(0f, 1.12f, centerZ), new Vector3(0.06f, 0.03f, length - 0.2f), m.RailGlow);
            BuilderUtil.CreateVisual(PrimitiveType.Cube, "RailSpine", t, new Vector3(0f, 0.78f, centerZ), new Vector3(0.36f, 0.12f, length), m.RealitySteel);

            int index = 0;
            for (float z = 0f; z <= length + 0.01f; z += 7f)
            {
                string tag = (index++).ToString();
                BuilderUtil.CreateVisual(PrimitiveType.Cylinder, "PostL" + tag, t, new Vector3(-0.95f, 0.5f, z), new Vector3(0.12f, 0.5f, 0.12f), m.RailMetal);
                BuilderUtil.CreateVisual(PrimitiveType.Cylinder, "PostR" + tag, t, new Vector3(0.95f, 0.5f, z), new Vector3(0.12f, 0.5f, 0.12f), m.RailMetal);
                BuilderUtil.CreateVisual(PrimitiveType.Cube, "PostFootL" + tag, t, new Vector3(-0.95f, 0.05f, z), new Vector3(0.34f, 0.1f, 0.34f), m.RealityDark);
                BuilderUtil.CreateVisual(PrimitiveType.Cube, "PostFootR" + tag, t, new Vector3(0.95f, 0.05f, z), new Vector3(0.34f, 0.1f, 0.34f), m.RealityDark);
                BuilderUtil.CreateVisual(PrimitiveType.Cube, "CrossBar" + tag, t, new Vector3(0f, 0.96f, z), new Vector3(2.0f, 0.08f, 0.1f), m.RailMetal);
                BuilderUtil.CreateVisual(PrimitiveType.Cube, "BraceL" + tag, t, new Vector3(-0.48f, 0.86f, z), new Vector3(0.06f, 0.06f, 0.92f), m.RailMetal, Quaternion.Euler(0f, 34f, 0f));
                BuilderUtil.CreateVisual(PrimitiveType.Cube, "BraceR" + tag, t, new Vector3(0.48f, 0.86f, z), new Vector3(0.06f, 0.06f, 0.92f), m.RailMetal, Quaternion.Euler(0f, -34f, 0f));
                BuilderUtil.CreateVisual(PrimitiveType.Cube, "PostLamp" + tag, t, new Vector3(0f, 0.92f, z + 0.06f), new Vector3(1.7f, 0.035f, 0.05f), m.RailGlow);
            }

            // Entry arch marks where the runner attaches to the rail.
            for (int side = -1; side <= 1; side += 2)
            {
                string tag = side < 0 ? "L" : "R";
                BuilderUtil.CreateVisual(PrimitiveType.Cube, "EntryBase" + tag, t, new Vector3(side * 1.05f, 0.16f, 0f), new Vector3(0.3f, 0.32f, 0.36f), m.RealitySteel);
                BuilderUtil.CreateVisual(PrimitiveType.Cube, "EntryPylon" + tag, t, new Vector3(side * 1.05f, 1.65f, 0f), new Vector3(0.12f, 3.1f, 0.12f), m.GateGlow);
                BuilderUtil.CreateVisual(PrimitiveType.Cube, "EntryPylonBack" + tag, t, new Vector3(side * 1.05f, 1.65f, 0.08f), new Vector3(0.05f, 2.8f, 0.04f), m.GateCool);
            }

            BuilderUtil.CreateVisual(PrimitiveType.Cube, "EntryTop", t, new Vector3(0f, 3.2f, 0f), new Vector3(2.42f, 0.14f, 0.2f), m.EchoLilac);
            BuilderUtil.CreateVisual(PrimitiveType.Cube, "EntryTopGlow", t, new Vector3(0f, 3.11f, 0f), new Vector3(2.2f, 0.05f, 0.08f), m.GateGlow);
            BuilderUtil.CreateVisual(PrimitiveType.Cube, "EntryCrystal", t, new Vector3(0f, 3.48f, 0f), new Vector3(0.28f, 0.28f, 0.28f), m.GateGlow, Quaternion.Euler(0f, 45f, 45f));
            CreateChevron(t, "EntryChevron", new Vector3(0f, 0.04f, -1.6f), 0.9f, 0.4f, 0.06f, m.RailGlow, null);
            return module;
        }

        // ------------------------------------------------------------------ pursuer & finish

        public static PursuerDrone CreatePursuerDrone(Transform parent, BuilderMaterials m)
        {
            GameObject root = BuilderUtil.CreateChild("PursuerDrone", parent);
            var drone = root.AddComponent<PursuerDrone>();
            GameObject visual = BuilderUtil.CreateChild("DroneVisual", root.transform);
            Transform v = visual.transform;
            BuilderUtil.CreateVisual(PrimitiveType.Cube, "Body", v, Vector3.zero, new Vector3(0.75f, 0.3f, 0.95f), m.DroneBody);
            BuilderUtil.CreateVisual(PrimitiveType.Cube, "BodyTop", v, new Vector3(0f, 0.16f, -0.06f), new Vector3(0.48f, 0.12f, 0.62f), m.DroneBody);
            BuilderUtil.CreateVisual(PrimitiveType.Cube, "WingL", v, new Vector3(-0.58f, 0.08f, 0.05f), new Vector3(0.42f, 0.07f, 0.55f), m.DroneBody);
            BuilderUtil.CreateVisual(PrimitiveType.Cube, "WingR", v, new Vector3(0.58f, 0.08f, 0.05f), new Vector3(0.42f, 0.07f, 0.55f), m.DroneBody);
            BuilderUtil.CreateVisual(PrimitiveType.Cylinder, "RotorL", v, new Vector3(-0.62f, 0.2f, 0.05f), new Vector3(0.38f, 0.045f, 0.38f), m.DroneBody);
            BuilderUtil.CreateVisual(PrimitiveType.Cylinder, "RotorR", v, new Vector3(0.62f, 0.2f, 0.05f), new Vector3(0.38f, 0.045f, 0.38f), m.DroneBody);
            BuilderUtil.CreateVisual(PrimitiveType.Cube, "Thruster", v, new Vector3(0f, 0.02f, 0.5f), new Vector3(0.44f, 0.16f, 0.08f), m.DroneGlow);
            BuilderUtil.CreateVisual(PrimitiveType.Cube, "StripL", v, new Vector3(-0.39f, 0f, 0.05f), new Vector3(0.06f, 0.14f, 0.78f), m.DroneGlow);
            BuilderUtil.CreateVisual(PrimitiveType.Cube, "StripR", v, new Vector3(0.39f, 0f, 0.05f), new Vector3(0.06f, 0.14f, 0.78f), m.DroneGlow);
            BuilderUtil.CreateVisual(PrimitiveType.Cube, "Sensor", v, new Vector3(0f, -0.05f, -0.5f), new Vector3(0.3f, 0.12f, 0.06f), m.PlayerVisor);
            BuilderUtil.CreateVisual(PrimitiveType.Cube, "ClawL", v, new Vector3(-0.24f, -0.18f, -0.36f), new Vector3(0.08f, 0.2f, 0.42f), m.DroneGlow, Quaternion.Euler(-18f, 0f, 0f));
            BuilderUtil.CreateVisual(PrimitiveType.Cube, "ClawR", v, new Vector3(0.24f, -0.18f, -0.36f), new Vector3(0.08f, 0.2f, 0.42f), m.DroneGlow, Quaternion.Euler(-18f, 0f, 0f));

            BuilderUtil.Set(drone, "visualRoot", visual.transform);
            BuilderUtil.Set(drone, "followOffset", new Vector3(-1.55f, 1.35f, -3.6f));
            BuilderUtil.Set(drone, "bobAmplitude", 0.12f);
            BuilderUtil.Set(drone, "bobSpeed", 2.6f);
            BuilderUtil.Set(drone, "followSharpness", 6f);
            return drone;
        }

        public static FinishLine CreateFinishLine(Transform parent, BuilderMaterials m, float z)
        {
            GameObject root = BuilderUtil.CreateChild("FinishLine", parent, new Vector3(0f, 0f, z));
            BoxCollider trigger = root.AddComponent<BoxCollider>();
            trigger.isTrigger = true;
            trigger.center = new Vector3(0f, 1.5f, 0f);
            trigger.size = new Vector3(7.4f, 3.0f, 0.8f);
            var finish = root.AddComponent<FinishLine>();

            Transform t = root.transform;
            for (int side = -1; side <= 1; side += 2)
            {
                string tag = side < 0 ? "L" : "R";
                Part(PrimitiveType.Cube, "PylonBase" + tag, t, new Vector3(side * 3.42f, 0.3f, 0f), new Vector3(0.56f, 0.6f, 0.72f), m.RealitySteel, null, null, true);
                Part(PrimitiveType.Cube, "Pylon" + tag, t, new Vector3(side * 3.42f, 2.05f, 0f), new Vector3(0.3f, 3.2f, 0.52f), m.EchoLilac, null, null, true);
                Part(PrimitiveType.Cube, "PylonGlow" + tag, t, new Vector3(side * (3.42f - 0.16f), 2.05f, 0f), new Vector3(0.05f, 3.0f, 0.24f), m.GateGlow);
                Part(PrimitiveType.Cube, "PylonCore" + tag, t, new Vector3(side * 3.42f, 2.05f, -0.27f), new Vector3(0.1f, 2.9f, 0.04f), m.GateCool);
                Part(PrimitiveType.Cube, "PylonCrystal" + tag, t, new Vector3(side * 3.42f, 4.06f, 0f), new Vector3(0.3f, 0.3f, 0.3f), m.GateGlow, null, Quaternion.Euler(0f, 45f, 45f));
            }

            Part(PrimitiveType.Cube, "TopBeam", t, new Vector3(0f, 3.86f, 0f), new Vector3(7.2f, 0.28f, 0.5f), m.EchoLilac, null, null, true);
            Part(PrimitiveType.Cube, "TopBeamGlow", t, new Vector3(0f, 3.86f, -0.27f), new Vector3(6.8f, 0.1f, 0.04f), m.GateGlow);
            Part(PrimitiveType.Cube, "TopBeamGlowBack", t, new Vector3(0f, 3.86f, 0.27f), new Vector3(6.8f, 0.1f, 0.04f), m.GateGlow);
            Part(PrimitiveType.Cube, "Crest", t, new Vector3(0f, 4.14f, 0f), new Vector3(0.5f, 0.5f, 0.5f), m.ShardCore, null, Quaternion.Euler(0f, 0f, 45f));
            Part(PrimitiveType.Cube, "CrestFrame", t, new Vector3(0f, 4.14f, 0f), new Vector3(0.4f, 0.4f, 0.4f), m.GateGlow, null, Quaternion.Euler(0f, 0f, 45f));
            for (int i = -2; i <= 2; i++)
            {
                Part(PrimitiveType.Cube, "TopTab" + (i + 2), t, new Vector3(i * 1.16f, 3.74f, 0f), new Vector3(0.06f, 0.24f + Mathf.Abs(i) * 0.04f, 0.06f), m.GateCool);
            }

            Part(PrimitiveType.Cube, "FloorLineA", t, new Vector3(0f, 0.035f, 0f), new Vector3(6.6f, 0.04f, 0.3f), m.ShardCore);
            Part(PrimitiveType.Cube, "FloorLineB", t, new Vector3(0f, 0.035f, -0.6f), new Vector3(6.6f, 0.035f, 0.12f), m.GateGlow);
            Part(PrimitiveType.Cube, "FloorLineC", t, new Vector3(0f, 0.035f, 0.6f), new Vector3(6.6f, 0.035f, 0.12f), m.GateGlow);
            CreateChevron(t, "FinishChevronA", new Vector3(0f, 0.04f, -1.9f), 1.2f, 0.5f, 0.08f, m.GateGlow, null);
            CreateChevron(t, "FinishChevronB", new Vector3(0f, 0.04f, -2.7f), 1.2f, 0.5f, 0.08f, m.GateCool, null);
            return finish;
        }
    }
}
