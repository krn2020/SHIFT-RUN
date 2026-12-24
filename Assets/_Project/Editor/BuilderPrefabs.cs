using ShiftRun.Collectibles;
using ShiftRun.Core;
using ShiftRun.Dimensions;
using ShiftRun.Obstacles;
using ShiftRun.Player;
using ShiftRun.Track;
using UnityEditor;
using UnityEngine;

namespace ShiftRun.EditorTools
{
    /// <summary>Builds the runner prefab and reusable world pieces (obstacles, shards, gates, anchors).</summary>
    internal static class BuilderPrefabs
    {
        public const string RunnerPrefabPath = ProjectBuilder.PrefabsDir + "/Runner.prefab";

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

            Transform visualRoot = CreateRunnerVisual(root.transform, m).parent;

            var visual = root.AddComponent<RunnerVisualController>();
            BuilderUtil.Set(visual, "runner", runner);
            BuilderUtil.Set(visual, "visualRoot", visualRoot);
            BuilderUtil.Set(visual, "leanAngle", 16f);
            BuilderUtil.Set(visual, "slidePitch", 16f);
            BuilderUtil.Set(visual, "response", 14f);

            GameObject prefab = PrefabUtility.SaveAsPrefabAsset(root, RunnerPrefabPath);
            Object.DestroyImmediate(root);
            if (prefab == null)
            {
                throw new System.InvalidOperationException("Failed to save Runner.prefab");
            }

            return prefab;
        }

        /// <summary>Creates the stylised Runner01 placeholder body. Returns the visual root transform.</summary>
        public static Transform CreateRunnerVisual(Transform parent, BuilderMaterials m)
        {
            Transform visualRoot = BuilderUtil.CreateChild("VisualRoot", parent).transform;

            // Legs and glowing shoes.
            BuilderUtil.CreateVisual(PrimitiveType.Capsule, "LegL", visualRoot, new Vector3(-0.15f, 0.45f, 0f), new Vector3(0.2f, 0.4f, 0.22f), m.PlayerLimb);
            BuilderUtil.CreateVisual(PrimitiveType.Capsule, "LegR", visualRoot, new Vector3(0.15f, 0.45f, 0f), new Vector3(0.2f, 0.4f, 0.22f), m.PlayerLimb);
            BuilderUtil.CreateVisual(PrimitiveType.Cube, "ShoeL", visualRoot, new Vector3(-0.15f, 0.07f, 0.06f), new Vector3(0.22f, 0.13f, 0.42f), m.PlayerAccent);
            BuilderUtil.CreateVisual(PrimitiveType.Cube, "ShoeR", visualRoot, new Vector3(0.15f, 0.07f, 0.06f), new Vector3(0.22f, 0.13f, 0.42f), m.PlayerAccent);

            // Hips, torso, chest accent.
            BuilderUtil.CreateVisual(PrimitiveType.Cube, "Hips", visualRoot, new Vector3(0f, 0.86f, 0f), new Vector3(0.46f, 0.2f, 0.32f), m.PlayerLimb);
            BuilderUtil.CreateVisual(PrimitiveType.Capsule, "Torso", visualRoot, new Vector3(0f, 1.08f, 0f), new Vector3(0.64f, 0.36f, 0.46f), m.PlayerSuit);
            BuilderUtil.CreateVisual(PrimitiveType.Cube, "ChestStripe", visualRoot, new Vector3(0f, 1.18f, 0.2f), new Vector3(0.4f, 0.1f, 0.07f), m.PlayerAccent);

            // Arms.
            BuilderUtil.CreateVisual(PrimitiveType.Capsule, "ArmL", visualRoot, new Vector3(-0.38f, 1.14f, 0.02f), new Vector3(0.15f, 0.3f, 0.17f), m.PlayerLimb,
                Quaternion.Euler(0f, 0f, 12f));
            BuilderUtil.CreateVisual(PrimitiveType.Capsule, "ArmR", visualRoot, new Vector3(0.38f, 1.14f, 0.02f), new Vector3(0.15f, 0.3f, 0.17f), m.PlayerLimb,
                Quaternion.Euler(0f, 0f, -12f));

            // Head with cyan visor.
            BuilderUtil.CreateVisual(PrimitiveType.Sphere, "Head", visualRoot, new Vector3(0f, 1.66f, 0.02f), new Vector3(0.36f, 0.38f, 0.36f), m.PlayerLimb);
            BuilderUtil.CreateVisual(PrimitiveType.Cube, "Visor", visualRoot, new Vector3(0f, 1.68f, 0.17f), new Vector3(0.3f, 0.09f, 0.08f), m.PlayerVisor);

            // SHIFT backpack module with the readable glowing sign on the back.
            BuilderUtil.CreateVisual(PrimitiveType.Cube, "ShiftModule", visualRoot, new Vector3(0f, 1.14f, -0.28f), new Vector3(0.4f, 0.46f, 0.2f), m.PlayerLimb);
            BuilderUtil.CreateVisual(PrimitiveType.Cube, "ShiftSign", visualRoot, new Vector3(0f, 1.18f, -0.39f), new Vector3(0.26f, 0.26f, 0.04f), m.PlayerVisor);
            BuilderUtil.CreateVisual(PrimitiveType.Cube, "ThrusterL", visualRoot, new Vector3(-0.12f, 0.9f, -0.26f), new Vector3(0.1f, 0.14f, 0.1f), m.PlayerAccent);
            BuilderUtil.CreateVisual(PrimitiveType.Cube, "ThrusterR", visualRoot, new Vector3(0.12f, 0.9f, -0.26f), new Vector3(0.1f, 0.14f, 0.1f), m.PlayerAccent);

            return visualRoot;
        }

        // ------------------------------------------------------------------ obstacles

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

        /// <summary>Low hurdle: jump over it. Occupies y = 0..0.85.</summary>
        public static GameObject CreateLowHurdle(Transform parent, BuilderMaterials m, float laneX, float z)
        {
            GameObject root = CreateObstacleRoot("LowHurdle", parent, new Vector3(laneX, 0f, z), new Vector3(0f, 0.425f, 0f), new Vector3(1.5f, 0.85f, 0.45f));
            BuilderUtil.CreateVisual(PrimitiveType.Cube, "Body", root.transform, new Vector3(0f, 0.38f, 0f), new Vector3(1.3f, 0.56f, 0.26f), m.HazardDark);
            BuilderUtil.CreateVisual(PrimitiveType.Cube, "TopBar", root.transform, new Vector3(0f, 0.82f, 0f), new Vector3(1.56f, 0.12f, 0.48f), m.HazardAmber);
            BuilderUtil.CreateVisual(PrimitiveType.Cube, "PostL", root.transform, new Vector3(-0.66f, 0.42f, 0f), new Vector3(0.1f, 0.84f, 0.44f), m.HazardDark);
            BuilderUtil.CreateVisual(PrimitiveType.Cube, "PostR", root.transform, new Vector3(0.66f, 0.42f, 0f), new Vector3(0.1f, 0.84f, 0.44f), m.HazardDark);
            BuilderUtil.CreateVisual(PrimitiveType.Cube, "GlowStripe", root.transform, new Vector3(0f, 0.55f, -0.15f), new Vector3(0.56f, 0.1f, 0.05f), m.HazardAmber);
            return root;
        }

        /// <summary>Overhead beam: slide under it. Occupies y = 1.0..2.0.</summary>
        public static GameObject CreateOverheadBeam(Transform parent, BuilderMaterials m, float laneX, float z)
        {
            GameObject root = CreateObstacleRoot("OverheadBeam", parent, new Vector3(laneX, 0f, z), new Vector3(0f, 1.5f, 0f), new Vector3(1.5f, 1.0f, 0.45f));
            BuilderUtil.CreateVisual(PrimitiveType.Cube, "Beam", root.transform, new Vector3(0f, 1.5f, 0f), new Vector3(1.5f, 0.86f, 0.42f), m.HazardDark);
            BuilderUtil.CreateVisual(PrimitiveType.Cube, "BottomBar", root.transform, new Vector3(0f, 1.04f, 0f), new Vector3(1.56f, 0.12f, 0.48f), m.HazardAmber);
            BuilderUtil.CreateVisual(PrimitiveType.Cube, "TopFrame", root.transform, new Vector3(0f, 1.96f, 0f), new Vector3(1.56f, 0.1f, 0.48f), m.HazardDark);
            for (int i = -1; i <= 1; i++)
            {
                BuilderUtil.CreateVisual(PrimitiveType.Cube, "Stripe" + (i + 1), root.transform, new Vector3(i * 0.45f, 1.5f, -0.225f), new Vector3(0.16f, 0.7f, 0.05f), m.HazardAmber);
            }

            BuilderUtil.CreateVisual(PrimitiveType.Cube, "SuspensionL", root.transform, new Vector3(-0.66f, 2.8f, 0f), new Vector3(0.06f, 1.6f, 0.06f), m.HazardDark);
            BuilderUtil.CreateVisual(PrimitiveType.Cube, "SuspensionR", root.transform, new Vector3(0.66f, 2.8f, 0f), new Vector3(0.06f, 1.6f, 0.06f), m.HazardDark);
            return root;
        }

        /// <summary>Full blocker: blocks the whole lane. Change lane to pass.</summary>
        public static GameObject CreateFullBlocker(Transform parent, BuilderMaterials m, float laneX, float z)
        {
            GameObject root = CreateObstacleRoot("FullBlocker", parent, new Vector3(laneX, 0f, z), new Vector3(0f, 1.2f, 0f), new Vector3(1.5f, 2.4f, 1.06f));
            BuilderUtil.CreateVisual(PrimitiveType.Cube, "Body", root.transform, new Vector3(0f, 1.2f, 0f), new Vector3(1.46f, 2.3f, 1.02f), m.BlockerBody);
            BuilderUtil.CreateVisual(PrimitiveType.Cube, "TopCap", root.transform, new Vector3(0f, 2.37f, 0f), new Vector3(1.56f, 0.12f, 1.1f), m.HazardAmber);
            BuilderUtil.CreateVisual(PrimitiveType.Cube, "BaseFrame", root.transform, new Vector3(0f, 0.06f, 0f), new Vector3(1.56f, 0.1f, 1.1f), m.HazardDark);
            BuilderUtil.CreateVisual(PrimitiveType.Cube, "SideGlowL", root.transform, new Vector3(-0.74f, 1.2f, 0f), new Vector3(0.06f, 2.1f, 0.66f), m.HazardAmber);
            BuilderUtil.CreateVisual(PrimitiveType.Cube, "SideGlowR", root.transform, new Vector3(0.74f, 1.2f, 0f), new Vector3(0.06f, 2.1f, 0.66f), m.HazardAmber);
            BuilderUtil.CreateVisual(PrimitiveType.Cube, "FrontFrame", root.transform, new Vector3(0f, 1.45f, -0.515f), new Vector3(0.9f, 0.9f, 0.03f), m.HazardAmber);
            BuilderUtil.CreateVisual(PrimitiveType.Cube, "FrontInset", root.transform, new Vector3(0f, 1.45f, -0.53f), new Vector3(0.68f, 0.68f, 0.03f), m.BlockerBody);
            BuilderUtil.CreateVisual(PrimitiveType.Cube, "FrontBar", root.transform, new Vector3(0f, 0.62f, -0.53f), new Vector3(1.0f, 0.14f, 0.04f), m.HazardAmber);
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

            BuilderUtil.CreateVisual(PrimitiveType.Cube, "Body", slider.transform, new Vector3(0f, 1.2f, 0f), new Vector3(1.46f, 2.2f, 0.9f), m.BlockerBody);
            BuilderUtil.CreateVisual(PrimitiveType.Cube, "BandLow", slider.transform, new Vector3(0f, 0.55f, 0f), new Vector3(1.56f, 0.16f, 0.96f), m.HazardAmber);
            BuilderUtil.CreateVisual(PrimitiveType.Cube, "BandHigh", slider.transform, new Vector3(0f, 1.85f, 0f), new Vector3(1.56f, 0.16f, 0.96f), m.HazardAmber);
            BuilderUtil.CreateVisual(PrimitiveType.Cube, "TopCap", slider.transform, new Vector3(0f, 2.34f, 0f), new Vector3(1.56f, 0.1f, 0.96f), m.HazardDark);
            BuilderUtil.CreateVisual(PrimitiveType.Cube, "HeadlightL", slider.transform, new Vector3(-0.42f, 1.05f, -0.46f), new Vector3(0.18f, 0.18f, 0.05f), m.NeonWhite);
            BuilderUtil.CreateVisual(PrimitiveType.Cube, "HeadlightR", slider.transform, new Vector3(0.42f, 1.05f, -0.46f), new Vector3(0.18f, 0.18f, 0.05f), m.NeonWhite);
            return root;
        }

        /// <summary>Full-width energy barrier that only exists (visually and physically) in one dimension.</summary>
        public static GameObject CreateDimensionBarrier(Transform parent, BuilderMaterials m, float z, DimensionId activeIn)
        {
            bool echo = activeIn == DimensionId.Echo;
            string barrierName = echo ? "EchoBarrier" : "RealityBarrier";
            Material mat = echo ? m.BarrierEcho : m.BarrierReality;

            GameObject root = BuilderUtil.CreateChild(barrierName, parent, new Vector3(0f, 0f, z));
            var dimensionObject = root.AddComponent<DimensionObject>();
            BuilderUtil.Set(dimensionObject, "activeIn", (int)(echo ? DimensionMask.Echo : DimensionMask.Reality));
            root.AddComponent<Obstacle>();
            BoxCollider trigger = root.AddComponent<BoxCollider>();
            trigger.isTrigger = true;
            trigger.center = new Vector3(0f, 1.35f, 0f);
            trigger.size = new Vector3(7.3f, 2.7f, 0.5f);

            BuilderUtil.CreateVisual(PrimitiveType.Cube, "Field", root.transform, new Vector3(0f, 1.3f, 0f), new Vector3(7.0f, 2.5f, 0.14f), mat);
            BuilderUtil.CreateVisual(PrimitiveType.Cube, "TopRail", root.transform, new Vector3(0f, 2.68f, 0f), new Vector3(7.5f, 0.18f, 0.46f), m.HazardDark);
            BuilderUtil.CreateVisual(PrimitiveType.Cube, "TopGlow", root.transform, new Vector3(0f, 2.56f, 0f), new Vector3(7.2f, 0.07f, 0.2f), mat);
            BuilderUtil.CreateVisual(PrimitiveType.Cube, "BottomRail", root.transform, new Vector3(0f, 0.04f, 0f), new Vector3(7.4f, 0.08f, 0.4f), m.HazardDark);
            BuilderUtil.CreateVisual(PrimitiveType.Cube, "PylonL", root.transform, new Vector3(-3.62f, 1.42f, 0f), new Vector3(0.36f, 2.85f, 0.58f), m.HazardDark);
            BuilderUtil.CreateVisual(PrimitiveType.Cube, "PylonR", root.transform, new Vector3(3.62f, 1.42f, 0f), new Vector3(0.36f, 2.85f, 0.58f), m.HazardDark);
            BuilderUtil.CreateVisual(PrimitiveType.Cube, "PylonGlowL", root.transform, new Vector3(-3.62f, 1.42f, -0.3f), new Vector3(0.12f, 2.4f, 0.04f), mat);
            BuilderUtil.CreateVisual(PrimitiveType.Cube, "PylonGlowR", root.transform, new Vector3(3.62f, 1.42f, -0.3f), new Vector3(0.12f, 2.4f, 0.04f), mat);
            for (int i = -2; i <= 2; i++)
            {
                BuilderUtil.CreateVisual(PrimitiveType.Cube, "Grid" + (i + 2), root.transform, new Vector3(i * 1.16f, 1.3f, -0.08f), new Vector3(0.08f, 2.5f, 0.05f), m.HazardDark);
            }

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

            GameObject visual = BuilderUtil.CreateVisual(PrimitiveType.Cube, "Visual", root.transform, Vector3.zero, new Vector3(0.34f, 0.34f, 0.34f), m.Shard,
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

            float half = width * 0.5f - 0.2f;
            BuilderUtil.CreateVisual(PrimitiveType.Cube, "PylonL", root.transform, new Vector3(-half, 1.5f, 0f), new Vector3(0.2f, 3.0f, 0.36f), m.GateGlow);
            BuilderUtil.CreateVisual(PrimitiveType.Cube, "PylonR", root.transform, new Vector3(half, 1.5f, 0f), new Vector3(0.2f, 3.0f, 0.36f), m.GateGlow);
            BuilderUtil.CreateVisual(PrimitiveType.Cube, "CapL", root.transform, new Vector3(-half, 3.06f, 0f), new Vector3(0.36f, 0.14f, 0.5f), m.HazardDark);
            BuilderUtil.CreateVisual(PrimitiveType.Cube, "CapR", root.transform, new Vector3(half, 3.06f, 0f), new Vector3(0.36f, 0.14f, 0.5f), m.HazardDark);
            BuilderUtil.CreateVisual(PrimitiveType.Cube, "TopBeam", root.transform, new Vector3(0f, 3.06f, 0f), new Vector3(width - 0.7f, 0.12f, 0.3f), m.GateGlow);
            BuilderUtil.CreateVisual(PrimitiveType.Cube, "Beacon", root.transform, new Vector3(0f, 3.06f, 0f), new Vector3(0.42f, 0.42f, 0.42f), m.GateGlow,
                Quaternion.Euler(0f, 0f, 45f));
            BuilderUtil.CreateVisual(PrimitiveType.Cube, "FloorEdgeL", root.transform, new Vector3(-half + 0.3f, 0.03f, 0f), new Vector3(0.1f, 0.045f, length), m.GateGlow);
            BuilderUtil.CreateVisual(PrimitiveType.Cube, "FloorEdgeR", root.transform, new Vector3(half - 0.3f, 0.03f, 0f), new Vector3(0.1f, 0.045f, length), m.GateGlow);
            BuilderUtil.CreateVisual(PrimitiveType.Cube, "FloorBarA", root.transform, new Vector3(0f, 0.03f, -length * 0.5f + 0.2f), new Vector3(width - 1.2f, 0.045f, 0.12f), m.GateGlow);
            BuilderUtil.CreateVisual(PrimitiveType.Cube, "FloorBarB", root.transform, new Vector3(0f, 0.03f, length * 0.5f - 0.2f), new Vector3(width - 1.2f, 0.045f, 0.12f), m.GateGlow);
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

            // Idle marker.
            GameObject idle = BuilderUtil.CreateChild("AnchorIdleVisual", root.transform);
            BuilderUtil.CreateVisual(PrimitiveType.Cylinder, "Pad", idle.transform, new Vector3(0f, 0.035f, zoneCenterZ), new Vector3(2.8f, 0.035f, 2.8f), m.NeonAmber);
            BuilderUtil.CreateVisual(PrimitiveType.Cube, "BeaconL", idle.transform, new Vector3(-3.2f, 0.6f, zoneCenterZ), new Vector3(0.16f, 1.2f, 0.16f), m.NeonAmber);
            BuilderUtil.CreateVisual(PrimitiveType.Cube, "BeaconR", idle.transform, new Vector3(3.2f, 0.6f, zoneCenterZ), new Vector3(0.16f, 1.2f, 0.16f), m.NeonAmber);
            BuilderUtil.CreateVisual(PrimitiveType.Cube, "ArrowA", idle.transform, new Vector3(0f, 0.075f, zoneCenterZ + 1.25f), new Vector3(1.7f, 0.03f, 0.14f), m.NeonAmber);
            BuilderUtil.CreateVisual(PrimitiveType.Cube, "ArrowB", idle.transform, new Vector3(0f, 0.075f, zoneCenterZ - 1.25f), new Vector3(1.7f, 0.03f, 0.14f), m.NeonAmber);

            // Active arch.
            GameObject active = BuilderUtil.CreateChild("AnchorActiveVisual", root.transform);
            BuilderUtil.CreateVisual(PrimitiveType.Cube, "PillarL", active.transform, new Vector3(-3.25f, 1.7f, zoneCenterZ), new Vector3(0.22f, 3.4f, 0.22f), m.NeonCyan);
            BuilderUtil.CreateVisual(PrimitiveType.Cube, "PillarR", active.transform, new Vector3(3.25f, 1.7f, zoneCenterZ), new Vector3(0.22f, 3.4f, 0.22f), m.NeonCyan);
            BuilderUtil.CreateVisual(PrimitiveType.Cube, "ArchBeam", active.transform, new Vector3(0f, 3.36f, zoneCenterZ), new Vector3(6.72f, 0.16f, 0.3f), m.NeonCyan);
            BuilderUtil.CreateVisual(PrimitiveType.Cube, "FloorRailL", active.transform, new Vector3(-3.1f, 0.045f, zoneCenterZ), new Vector3(0.12f, 0.05f, zoneDepth - 0.6f), m.NeonCyan);
            BuilderUtil.CreateVisual(PrimitiveType.Cube, "FloorRailR", active.transform, new Vector3(3.1f, 0.045f, zoneCenterZ), new Vector3(0.12f, 0.05f, zoneDepth - 0.6f), m.NeonCyan);

            // Temporary trail platforms (inactive until the anchor fires in Echo).
            GameObject trailRoot = BuilderUtil.CreateChild("TrailRoot", root.transform);
            float trailCenterZ = trailLocalStartZ + trailLength * 0.5f;
            float[] lanes = { -2f, 0f, 2f };
            for (int i = 0; i < lanes.Length; i++)
            {
                BuilderUtil.CreateSolid(PrimitiveType.Cube, "TrailSlab_L" + (i + 1), trailRoot.transform,
                    new Vector3(lanes[i], -0.12f, trailCenterZ), new Vector3(1.72f, 0.24f, trailLength), m.TrailPlatform);
            }

            for (int k = 0; k <= 4; k++)
            {
                float beamZ = trailLocalStartZ + trailLength * (k / 4f);
                BuilderUtil.CreateVisual(PrimitiveType.Cube, "CrossBeam" + k, trailRoot.transform,
                    new Vector3(0f, -0.26f, beamZ), new Vector3(7.0f, 0.1f, 0.26f), m.NeonViolet);
            }

            BuilderUtil.CreateVisual(PrimitiveType.Cube, "SideGlowL", trailRoot.transform, new Vector3(-3.38f, 0.05f, trailCenterZ), new Vector3(0.1f, 0.28f, trailLength), m.NeonCyan);
            BuilderUtil.CreateVisual(PrimitiveType.Cube, "SideGlowR", trailRoot.transform, new Vector3(3.38f, 0.05f, trailCenterZ), new Vector3(0.1f, 0.28f, trailLength), m.NeonCyan);

            for (int lane = 0; lane < lanes.Length; lane++)
            {
                for (int k = 0; k < 5; k++)
                {
                    float chevronZ = trailLocalStartZ + (k + 0.5f) * trailLength / 5f;
                    BuilderUtil.CreateVisual(PrimitiveType.Cube, "Chevron_" + lane + "_" + k, trailRoot.transform,
                        new Vector3(lanes[lane], 0.03f, chevronZ), new Vector3(0.86f, 0.03f, 0.16f), m.NeonCyan);
                }
            }

            BuilderUtil.Set(anchor, "anchorIdleVisual", idle);
            BuilderUtil.Set(anchor, "anchorActiveVisual", active);
            BuilderUtil.Set(anchor, "trailRoot", trailRoot);
            trailRoot.SetActive(false);
            active.SetActive(false);
            return anchor;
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

            float centerZ = length * 0.5f;
            BuilderUtil.CreateVisual(PrimitiveType.Cube, "Rail", root.transform, new Vector3(0f, 1.01f, centerZ), new Vector3(0.22f, 0.18f, length), m.RailMetal);
            BuilderUtil.CreateVisual(PrimitiveType.Cube, "RailGlow", root.transform, new Vector3(0f, 0.9f, centerZ), new Vector3(0.1f, 0.04f, length), m.NeonAmber);

            for (float z = 0f; z <= length + 0.01f; z += 7f)
            {
                BuilderUtil.CreateVisual(PrimitiveType.Cylinder, "PostL", root.transform, new Vector3(-0.95f, 0.5f, z), new Vector3(0.1f, 0.5f, 0.1f), m.RailMetal);
                BuilderUtil.CreateVisual(PrimitiveType.Cylinder, "PostR", root.transform, new Vector3(0.95f, 0.5f, z), new Vector3(0.1f, 0.5f, 0.1f), m.RailMetal);
                BuilderUtil.CreateVisual(PrimitiveType.Cube, "CrossBar", root.transform, new Vector3(0f, 0.96f, z), new Vector3(2.0f, 0.08f, 0.1f), m.RailMetal);
            }

            // Entry arch marks where the runner attaches to the rail.
            BuilderUtil.CreateVisual(PrimitiveType.Cube, "EntryPylonL", root.transform, new Vector3(-1.05f, 1.55f, 0f), new Vector3(0.12f, 3.1f, 0.12f), m.NeonAmber);
            BuilderUtil.CreateVisual(PrimitiveType.Cube, "EntryPylonR", root.transform, new Vector3(1.05f, 1.55f, 0f), new Vector3(0.12f, 3.1f, 0.12f), m.NeonAmber);
            BuilderUtil.CreateVisual(PrimitiveType.Cube, "EntryTop", root.transform, new Vector3(0f, 3.08f, 0f), new Vector3(2.3f, 0.12f, 0.14f), m.NeonAmber);
            return module;
        }

        // ------------------------------------------------------------------ pursuer & finish

        public static PursuerDrone CreatePursuerDrone(Transform parent, BuilderMaterials m)
        {
            GameObject root = BuilderUtil.CreateChild("PursuerDrone", parent);
            var drone = root.AddComponent<PursuerDrone>();
            GameObject visual = BuilderUtil.CreateChild("DroneVisual", root.transform);
            BuilderUtil.CreateVisual(PrimitiveType.Cube, "Body", visual.transform, Vector3.zero, new Vector3(0.75f, 0.3f, 0.95f), m.DroneBody);
            BuilderUtil.CreateVisual(PrimitiveType.Cube, "WingL", visual.transform, new Vector3(-0.58f, 0.08f, 0.05f), new Vector3(0.42f, 0.07f, 0.55f), m.DroneBody);
            BuilderUtil.CreateVisual(PrimitiveType.Cube, "WingR", visual.transform, new Vector3(0.58f, 0.08f, 0.05f), new Vector3(0.42f, 0.07f, 0.55f), m.DroneBody);
            BuilderUtil.CreateVisual(PrimitiveType.Cylinder, "RotorL", visual.transform, new Vector3(-0.62f, 0.2f, 0.05f), new Vector3(0.38f, 0.045f, 0.38f), m.DroneBody);
            BuilderUtil.CreateVisual(PrimitiveType.Cylinder, "RotorR", visual.transform, new Vector3(0.62f, 0.2f, 0.05f), new Vector3(0.38f, 0.045f, 0.38f), m.DroneBody);
            BuilderUtil.CreateVisual(PrimitiveType.Cube, "Thruster", visual.transform, new Vector3(0f, 0.02f, 0.5f), new Vector3(0.44f, 0.16f, 0.08f), m.NeonMagenta);
            BuilderUtil.CreateVisual(PrimitiveType.Cube, "StripL", visual.transform, new Vector3(-0.39f, 0f, 0.05f), new Vector3(0.06f, 0.14f, 0.78f), m.NeonMagenta);
            BuilderUtil.CreateVisual(PrimitiveType.Cube, "StripR", visual.transform, new Vector3(0.39f, 0f, 0.05f), new Vector3(0.06f, 0.14f, 0.78f), m.NeonMagenta);
            BuilderUtil.CreateVisual(PrimitiveType.Cube, "Sensor", visual.transform, new Vector3(0f, -0.05f, -0.5f), new Vector3(0.3f, 0.12f, 0.06f), m.PlayerVisor);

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

            BuilderUtil.CreateVisual(PrimitiveType.Cube, "PylonL", root.transform, new Vector3(-3.42f, 1.9f, 0f), new Vector3(0.3f, 3.8f, 0.5f), m.NeonMagenta);
            BuilderUtil.CreateVisual(PrimitiveType.Cube, "PylonR", root.transform, new Vector3(3.42f, 1.9f, 0f), new Vector3(0.3f, 3.8f, 0.5f), m.NeonMagenta);
            BuilderUtil.CreateVisual(PrimitiveType.Cube, "TopBeam", root.transform, new Vector3(0f, 3.86f, 0f), new Vector3(7.2f, 0.28f, 0.5f), m.NeonMagenta);
            BuilderUtil.CreateVisual(PrimitiveType.Cube, "FloorLineA", root.transform, new Vector3(0f, 0.035f, 0f), new Vector3(6.6f, 0.04f, 0.3f), m.NeonWhite);
            BuilderUtil.CreateVisual(PrimitiveType.Cube, "FloorLineB", root.transform, new Vector3(0f, 0.035f, -0.6f), new Vector3(6.6f, 0.035f, 0.12f), m.NeonWhite);
            BuilderUtil.CreateVisual(PrimitiveType.Cube, "FloorLineC", root.transform, new Vector3(0f, 0.035f, 0.6f), new Vector3(6.6f, 0.035f, 0.12f), m.NeonWhite);
            return finish;
        }
    }
}
