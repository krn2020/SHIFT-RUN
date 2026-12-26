using System;
using System.Collections.Generic;
using ShiftRun.Core;
using ShiftRun.Dimensions;
using ShiftRun.Track;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;

namespace ShiftRun.EditorTools
{
    /// <summary>
    /// Authors the Prototype Run: seven prefab segments with metadata, geometry, hazards,
    /// collectibles, dimension barriers, the parkour rail, the balance beam, two Echo Trail
    /// anchors, the pursuer drone and the finish line. Coordinates are segment-local.
    /// The visual layer adds a layered Reality city (near/mid/far rows) and an Echo-only overlay
    /// (floating isles, arches, ribbons, monoliths, debris) driven by collider-free DimensionObjects.
    /// </summary>
    internal static class BuilderTrack
    {
        public const float LaneL = -2f;
        public const float LaneC = 0f;
        public const float LaneR = 2f;
        public const float TrackWidth = 7.4f;
        public const float ShardY = 1.05f;
        public const float JumpShardY = 2.85f;
        public const float SlideShardY = 0.5f;

        private const string DefinitionsDir = ProjectBuilder.DataDir + "/Track";

        // ------------------------------------------------------------------ public entry points

        public static List<TrackSegment> BuildSegmentPrefabs(BuilderMaterials m, BuilderConfigs configs)
        {
            BuilderUtil.EnsureFolder(DefinitionsDir);
            var segments = new List<TrackSegment>
            {
                BuildRooftop(m),
                BuildFirstShift(m),
                BuildParkourRail(m),
                BuildBalanceBeam(m),
                BuildEchoBridge(m, configs.EchoTrail),
                BuildHunter(m),
                BuildBreach(m, configs.EchoTrail)
            };
            return segments;
        }

        public static TrackSequence CreateSequence(List<TrackSegment> prefabs)
        {
            BuilderUtil.EnsureFolder(DefinitionsDir);
            string path = DefinitionsDir + "/PrototypeRunSequence.asset";
            TrackSequence sequence = AssetDatabase.LoadAssetAtPath<TrackSequence>(path);
            if (sequence == null)
            {
                sequence = ScriptableObject.CreateInstance<TrackSequence>();
                AssetDatabase.CreateAsset(sequence, path);
            }

            var references = new List<Object>();
            for (int i = 0; i < prefabs.Count; i++)
            {
                references.Add(prefabs[i]);
            }

            BuilderUtil.SetArray(sequence, "segments", references);
            EditorUtility.SetDirty(sequence);
            return sequence;
        }

        // ------------------------------------------------------------------ segments

        private static TrackSegment BuildRooftop(BuilderMaterials m)
        {
            var draft = new SegmentDraft(m, "S01_Rooftop", "Rooftop", "Первый участок", 150f,
                "СВАЙПЫ: ПОЛОСЫ · ВВЕРХ — ПРЫЖОК · ВНИЗ — ПОДКАТ",
                allowShift: false, DimensionMask.Both, SegmentTag.Intro, hasParkour: false, hasEchoTrail: false, difficulty: 1, seed: 101);
            draft.Slab(0f, 150f);
            draft.Backdrop();
            Transform g = draft.Gameplay;

            draft.ShardLine(LaneC, ShardY, 12f, 20f, 2f);
            BuilderPrefabs.CreateLowHurdle(g, m, LaneC, 28f);
            BuilderPrefabs.CreateShard(g, m, LaneC, JumpShardY, 28f);

            BuilderPrefabs.CreateLowHurdle(g, m, LaneC, 44f);
            BuilderPrefabs.CreateShard(g, m, LaneC, JumpShardY, 44f);

            BuilderPrefabs.CreateOverheadBeam(g, m, LaneC, 58f);
            BuilderPrefabs.CreateShard(g, m, LaneC, SlideShardY, 59.6f);

            BuilderPrefabs.CreateFullBlocker(g, m, LaneL, 70f);
            draft.ShardLine(LaneC, ShardY, 72f, 76f, 2f);

            BuilderPrefabs.CreateLowHurdle(g, m, LaneC, 88f);
            BuilderPrefabs.CreateShard(g, m, LaneC, JumpShardY, 88f);

            BuilderPrefabs.CreateOverheadBeam(g, m, LaneC, 100f);
            BuilderPrefabs.CreateShard(g, m, LaneC, SlideShardY, 101.6f);

            BuilderPrefabs.CreateFullBlocker(g, m, LaneR, 112f);
            draft.ShardLine(LaneC, ShardY, 114f, 118f, 2f);

            BuilderPrefabs.CreateLowHurdle(g, m, LaneC, 126f);
            BuilderPrefabs.CreateShard(g, m, LaneC, JumpShardY, 126f);

            BuilderPrefabs.CreateOverheadBeam(g, m, LaneC, 136f);
            BuilderPrefabs.CreateShard(g, m, LaneC, SlideShardY, 137.6f);

            draft.ShardLine(LaneC, ShardY, 142f, 148f, 2f);
            return draft.Save();
        }

        private static TrackSegment BuildFirstShift(BuilderMaterials m)
        {
            var draft = new SegmentDraft(m, "S02_FirstShift", "First Shift", "Первый сдвиг", 160f,
                "SHIFT В ЗОНЕ АРКИ: БАРЬЕР ЯВИ ПРОХОДИМ ТОЛЬКО В ЭХО",
                allowShift: true, DimensionMask.Both, SegmentTag.ShiftTutorial, hasParkour: false, hasEchoTrail: false, difficulty: 2, seed: 202);
            draft.Slab(0f, 160f);
            draft.Backdrop();
            Transform g = draft.Gameplay;

            BuilderPrefabs.CreateLowHurdle(g, m, LaneC, 18f);
            BuilderPrefabs.CreateShard(g, m, LaneC, JumpShardY, 18f);

            BuilderPrefabs.CreateOverheadBeam(g, m, LaneC, 28f);
            BuilderPrefabs.CreateShard(g, m, LaneC, SlideShardY, 29.6f);

            BuilderPrefabs.CreateFullBlocker(g, m, LaneL, 38f);
            draft.ShardLine(LaneC, ShardY, 40f, 44f, 2f);

            // First SHIFT timing arch (z 45..51), then the Reality-only barrier.
            BuilderPrefabs.CreateGate(g, m, 48f, 6f);
            draft.RegionBeacon(52f, 64f, m.GateGlow);
            BuilderPrefabs.CreateDimensionBarrier(g, m, 66f, DimensionId.Reality);

            draft.ShardLine(LaneC, ShardY, 72f, 78f, 2f);

            BuilderPrefabs.CreateLowHurdle(g, m, LaneC, 86f);
            BuilderPrefabs.CreateShard(g, m, LaneC, JumpShardY, 86f);

            BuilderPrefabs.CreateOverheadBeam(g, m, LaneC, 98f);
            BuilderPrefabs.CreateShard(g, m, LaneC, SlideShardY, 99.6f);

            // SHIFT back to Reality: timing arch (z 115..121) followed by the Echo-only barrier.
            BuilderPrefabs.CreateGate(g, m, 118f, 6f);
            draft.RegionBeacon(122f, 134f, m.GateCool);
            BuilderPrefabs.CreateDimensionBarrier(g, m, 136f, DimensionId.Echo);

            BuilderPrefabs.CreateLowHurdle(g, m, LaneC, 148f);
            BuilderPrefabs.CreateShard(g, m, LaneC, JumpShardY, 148f);
            draft.ShardLine(LaneC, ShardY, 154f, 158f, 2f);
            return draft.Save();
        }

        private static TrackSegment BuildParkourRail(BuilderMaterials m)
        {
            var draft = new SegmentDraft(m, "S03_ParkourRail", "Parkour Rail", "Паркур по рельсу", 140f,
                "ПАРКУР: ВЪЕЗД НА РЕЛЬС ПО ЦЕНТРАЛЬНОЙ ПОЛОСЕ",
                allowShift: false, DimensionMask.Both, SegmentTag.Parkour, hasParkour: true, hasEchoTrail: false, difficulty: 3, seed: 303);
            draft.Slab(0f, 140f);
            draft.Backdrop();
            Transform g = draft.Gameplay;

            BuilderPrefabs.CreateLowHurdle(g, m, LaneC, 18f);
            BuilderPrefabs.CreateShard(g, m, LaneC, JumpShardY, 18f);

            // Rail attaches the runner at z = 34 and carries it to z = 98 at height 1.1.
            BuilderPrefabs.CreateRailModule(g, m, 34f, 64f);
            for (float z = 38f; z <= 94.01f; z += 4f)
            {
                BuilderPrefabs.CreateShard(g, m, LaneC, 2.15f, z);
            }

            // Hazards underneath the rail for the ground route in the side lanes.
            BuilderPrefabs.CreateFullBlocker(g, m, LaneL, 44f);
            BuilderPrefabs.CreateOverheadBeam(g, m, LaneR, 52f);
            BuilderPrefabs.CreateLowHurdle(g, m, LaneL, 60f);
            BuilderPrefabs.CreateFullBlocker(g, m, LaneR, 68f);
            BuilderPrefabs.CreateLowHurdle(g, m, LaneR, 76f);
            BuilderPrefabs.CreateOverheadBeam(g, m, LaneL, 84f);
            BuilderPrefabs.CreateFullBlocker(g, m, LaneL, 92f);

            BuilderPrefabs.CreateLowHurdle(g, m, LaneC, 110f);
            BuilderPrefabs.CreateShard(g, m, LaneC, JumpShardY, 110f);

            BuilderPrefabs.CreateOverheadBeam(g, m, LaneC, 122f);
            BuilderPrefabs.CreateShard(g, m, LaneC, SlideShardY, 123.6f);

            BuilderPrefabs.CreateFullBlocker(g, m, LaneR, 132f);
            draft.ShardLine(LaneC, ShardY, 134f, 138f, 2f);
            return draft.Save();
        }

        private static TrackSegment BuildBalanceBeam(BuilderMaterials m)
        {
            var draft = new SegmentDraft(m, "S04_BalanceBeam", "Balance Beam", "Баланс-брус (PRO)", 90f,
                "БАЛАНС: НАКЛОНЯЙ УСТРОЙСТВО ИЛИ ДЕРЖИ КНОПКИ < >",
                allowShift: false, DimensionMask.Both, SegmentTag.Balance, hasParkour: false, hasEchoTrail: false, difficulty: 3, seed: 404);
            draft.Slab(0f, 16f);
            draft.Slab(76f, 90f);
            draft.Backdrop();

            Transform geo = draft.Geometry;
            // Narrow 2.6-wide beam between z = 16 and z = 76; everything beside it is open air.
            BuilderUtil.CreateSolid(PrimitiveType.Cube, "BalanceBeam", geo, new Vector3(0f, -0.25f, 46f), new Vector3(2.6f, 0.5f, 60f), m.RealityConcrete);
            Visual("BeamDeck", geo, new Vector3(0f, 0.012f, 46f), new Vector3(2.2f, 0.024f, 59.6f), m.RealityWet);
            Visual("BeamEdgeL", geo, new Vector3(-1.31f, 0.03f, 46f), new Vector3(0.07f, 0.06f, 60f), m.NeonAmber);
            Visual("BeamEdgeR", geo, new Vector3(1.31f, 0.03f, 46f), new Vector3(0.07f, 0.06f, 60f), m.NeonAmber);
            Visual("BeamEdgeCoreL", geo, new Vector3(-1.31f, 0.07f, 46f), new Vector3(0.03f, 0.03f, 60f), m.TelegraphWarm);
            Visual("BeamEdgeCoreR", geo, new Vector3(1.31f, 0.07f, 46f), new Vector3(0.03f, 0.03f, 60f), m.TelegraphWarm);
            Visual("BeamCenterGuide", geo, new Vector3(0f, 0.03f, 46f), new Vector3(0.09f, 0.03f, 58.6f), m.RealityLine);
            Visual("BeamSpineGlow", geo, new Vector3(0f, -0.52f, 46f), new Vector3(0.18f, 0.07f, 58.4f), m.GateCool);

            int ribIndex = 0;
            for (float z = 20f; z <= 74f; z += 9f)
            {
                Visual("BeamRib" + ribIndex, geo, new Vector3(0f, -0.5f, z), new Vector3(2.9f, 0.12f, 0.42f), m.RealityDark);
                Visual("BeamRibGlow" + ribIndex, geo, new Vector3(0f, -0.43f, z), new Vector3(2.3f, 0.04f, 0.12f), m.RealityLine);
                Visual("BeamRibDrop" + ribIndex, geo, new Vector3(0f, -0.78f, z), new Vector3(0.5f, 0.5f, 0.3f), m.RealityDark);
                ribIndex++;
            }

            // Side truss rails framing the beam without touching the walkable top.
            for (int side = -1; side <= 1; side += 2)
            {
                string tag = side < 0 ? "L" : "R";
                Visual("BeamTrussTop" + tag, geo, new Vector3(side * 1.55f, -0.3f, 46f), new Vector3(0.08f, 0.08f, 60f), m.RealitySteel);
                Visual("BeamTrussDrop" + tag, geo, new Vector3(side * 1.55f, -0.8f, 46f), new Vector3(0.08f, 0.08f, 60f), m.RealitySteel);
                for (float z = 19f; z <= 73f; z += 9f)
                {
                    Visual("BeamTrussStrut" + tag, geo, new Vector3(side * 1.42f, -0.56f, z), new Vector3(0.06f, 0.62f, 0.06f), m.RealitySteel, Quaternion.Euler(0f, 0f, side * 18f));
                }
            }

            // Approach lane guides on the entry slab (z 10.5..16): show the narrowing route before the trigger.
            Visual("ApproachRailL", geo, new Vector3(-1.3f, 0.04f, 13f), new Vector3(0.12f, 0.04f, 5.6f), m.NeonAmber);
            Visual("ApproachRailR", geo, new Vector3(1.3f, 0.04f, 13f), new Vector3(0.12f, 0.04f, 5.6f), m.NeonAmber);
            Visual("ApproachFunnelL", geo, new Vector3(-2.08f, 0.04f, 11.2f), new Vector3(0.12f, 0.04f, 3.0f), m.TelegraphWarm, Quaternion.Euler(0f, -24f, 0f));
            Visual("ApproachFunnelR", geo, new Vector3(2.08f, 0.04f, 11.2f), new Vector3(0.12f, 0.04f, 3.0f), m.TelegraphWarm, Quaternion.Euler(0f, 24f, 0f));
            FloorChevron(geo, "ApproachChevronA", new Vector3(0f, 0.045f, 12.2f), 0.9f, 0.4f, 0.07f, m.NeonAmber);
            FloorChevron(geo, "ApproachChevronB", new Vector3(0f, 0.045f, 14.2f), 0.9f, 0.4f, 0.07f, m.NeonAmber);

            // Entry (amber) and exit (teal) marker pylons outside the walkable beam.
            for (int side = -1; side <= 1; side += 2)
            {
                string tag = side < 0 ? "L" : "R";
                Visual("EntryMarkerBase" + tag, geo, new Vector3(side * 3.3f, 0.2f, 16f), new Vector3(0.36f, 0.4f, 0.36f), m.RealitySteel);
                Visual("EntryMarker" + tag, geo, new Vector3(side * 3.3f, 0.78f, 16f), new Vector3(0.15f, 0.8f, 0.15f), m.NeonAmber);
                Visual("EntryMarkerCue" + tag, geo, new Vector3(side * 3.3f, 1.36f, 16f), new Vector3(0.28f, 0.28f, 0.28f), m.GateGlow, Quaternion.Euler(0f, 45f, 45f));
                CreateChevron(geo, "EntryMarkerArrow" + tag, new Vector3(side * 3.3f, 0.04f, 14.9f), 0.6f, 0.34f, 0.06f, m.NeonAmber);
                Visual("ExitMarkerBase" + tag, geo, new Vector3(side * 3.3f, 0.2f, 76f), new Vector3(0.36f, 0.4f, 0.36f), m.RealitySteel);
                Visual("ExitMarker" + tag, geo, new Vector3(side * 3.3f, 0.78f, 76f), new Vector3(0.15f, 0.8f, 0.15f), m.NeonTeal);
                Visual("ExitMarkerCue" + tag, geo, new Vector3(side * 3.3f, 1.36f, 76f), new Vector3(0.28f, 0.28f, 0.28f), m.GateCool, Quaternion.Euler(0f, 45f, 45f));
                CreateChevron(geo, "ExitMarkerArrow" + tag, new Vector3(side * 3.3f, 0.04f, 77.2f), 0.6f, 0.34f, 0.06f, m.NeonTeal);
            }

            // Balance module: trigger covers the whole track at z = 15..16 and snaps the runner onto the beam.
            Transform g = draft.Gameplay;
            GameObject moduleRoot = BuilderUtil.CreateChild("BalanceBeamModule", g, new Vector3(0f, 0f, 15.5f));
            BoxCollider trigger = moduleRoot.AddComponent<BoxCollider>();
            trigger.isTrigger = true;
            trigger.center = new Vector3(0f, 1.5f, 0f);
            trigger.size = new Vector3(7.4f, 3f, 1f);
            Transform beamEnd = BuilderUtil.CreateChild("BeamEnd", moduleRoot.transform, new Vector3(0f, 0f, 56.5f)).transform;
            var module = moduleRoot.AddComponent<BalanceBeamModule>();
            BuilderUtil.Set(module, "beamEnd", beamEnd);
            BuilderUtil.Set(module, "centerX", 0f);
            BuilderUtil.Set(module, "maxOffset", 1.3f);
            BuilderUtil.Set(module, "driftSpeed", 1.4f);
            BuilderUtil.Set(module, "driftFrequency", 1f);
            BuilderUtil.Set(module, "driftPhase", Mathf.PI);
            BuilderUtil.Set(module, "correctionSpeed", 1.8f);

            BuilderPrefabs.CreateKillZone(g, 46f, 66f, -3.4f, 30f);

            for (float z = 22f; z <= 70.01f; z += 6f)
            {
                BuilderPrefabs.CreateShard(g, m, LaneC, ShardY, z);
            }

            return draft.Save();
        }

        private static TrackSegment BuildEchoBridge(BuilderMaterials m, EchoTrailConfig echoTrailConfig)
        {
            var draft = new SegmentDraft(m, "S05_EchoBridge", "Echo Bridge", "Эхо-мост", 150f,
                "ЭХО-СЛЕД: SHIFT В ЗОНЕ ЯКОРЯ СОЗДАЁТ МОСТ ЧЕРЕЗ РАЗЛОМ",
                allowShift: true, DimensionMask.Both, SegmentTag.EchoTrail, hasParkour: false, hasEchoTrail: true, difficulty: 3, seed: 505);
            draft.Slab(0f, 44f);
            draft.Slab(64f, 150f);
            draft.Backdrop();
            draft.GapWarning(44f, 64f);
            draft.EchoChasm(44f, 64f);
            Transform g = draft.Gameplay;

            BuilderPrefabs.CreateLowHurdle(g, m, LaneC, 12f);
            draft.ShardLine(LaneC, ShardY, 6f, 10f, 2f);
            BuilderPrefabs.CreateShard(g, m, LaneC, JumpShardY, 12f);

            BuilderPrefabs.CreateOverheadBeam(g, m, LaneC, 20f);

            // Anchor zone z = 24..32, timing gate z = 26..30, trail slabs z = 44..64, hold zone z = 40..68.
            BuilderPrefabs.CreateAnchor(g, m, echoTrailConfig, 24f, 8f, 20f, 20f, 16f, 44f);
            BuilderPrefabs.CreateGate(g, m, 28f, 4f);
            BuilderPrefabs.CreateKillZone(g, 54f, 24f, -3.4f, 30f);
            draft.ShardLine(LaneC, ShardY, 45f, 63f, 2f);

            BuilderPrefabs.CreateLowHurdle(g, m, LaneC, 74f);
            BuilderPrefabs.CreateShard(g, m, LaneC, JumpShardY, 74f);

            BuilderPrefabs.CreateOverheadBeam(g, m, LaneC, 86f);
            BuilderPrefabs.CreateShard(g, m, LaneC, SlideShardY, 87.6f);

            BuilderPrefabs.CreateFullBlocker(g, m, LaneL, 98f);
            BuilderPrefabs.CreateFullBlocker(g, m, LaneR, 98f);
            draft.ShardLine(LaneC, ShardY, 96f, 100f, 2f);

            BuilderPrefabs.CreateLowHurdle(g, m, LaneC, 112f);
            BuilderPrefabs.CreateShard(g, m, LaneC, JumpShardY, 112f);

            BuilderPrefabs.CreateOverheadBeam(g, m, LaneC, 124f);
            BuilderPrefabs.CreateShard(g, m, LaneC, SlideShardY, 125.6f);

            BuilderPrefabs.CreateFullBlocker(g, m, LaneR, 134f);
            draft.ShardLine(LaneC, ShardY, 138f, 146f, 2f);
            return draft.Save();
        }

        private static TrackSegment BuildHunter(BuilderMaterials m)
        {
            var draft = new SegmentDraft(m, "S06_Hunter", "Hunter", "Охота", 140f,
                "ПРЕСЛЕДОВАТЕЛЬ: ДЕРЖИ ТЕМП И НЕ СБИВАЙСЯ С РИТМА",
                allowShift: false, DimensionMask.Both, SegmentTag.Pursuer, hasParkour: false, hasEchoTrail: false, difficulty: 4, seed: 606);
            draft.Slab(0f, 140f);
            draft.Backdrop();
            Transform g = draft.Gameplay;

            BuilderPrefabs.CreatePursuerDrone(g, m);

            BuilderPrefabs.CreateLowHurdle(g, m, LaneC, 12f);
            BuilderPrefabs.CreateShard(g, m, LaneC, JumpShardY, 12f);

            BuilderPrefabs.CreateFullBlocker(g, m, LaneL, 20f);

            BuilderPrefabs.CreateOverheadBeam(g, m, LaneC, 28f);
            BuilderPrefabs.CreateShard(g, m, LaneC, SlideShardY, 29.6f);

            BuilderPrefabs.CreateFullBlocker(g, m, LaneR, 36f);

            BuilderPrefabs.CreateLowHurdle(g, m, LaneL, 44f);
            BuilderPrefabs.CreateOverheadBeam(g, m, LaneR, 44f);
            BuilderPrefabs.CreateShard(g, m, LaneC, ShardY, 44f);

            BuilderPrefabs.CreateOscillatingBarrier(g, m, 52f, 0.8f, 1.6f, 0f);

            BuilderPrefabs.CreateFullBlocker(g, m, LaneC, 60f);
            BuilderPrefabs.CreateLowHurdle(g, m, LaneL, 60f);

            BuilderPrefabs.CreateOverheadBeam(g, m, LaneC, 68f);
            BuilderPrefabs.CreateShard(g, m, LaneC, SlideShardY, 69.6f);

            BuilderPrefabs.CreateFullBlocker(g, m, LaneL, 76f);
            BuilderPrefabs.CreateFullBlocker(g, m, LaneR, 76f);
            draft.ShardLine(LaneC, ShardY, 74f, 78f, 2f);

            BuilderPrefabs.CreateLowHurdle(g, m, LaneC, 84f);
            BuilderPrefabs.CreateShard(g, m, LaneC, JumpShardY, 84f);

            BuilderPrefabs.CreateOverheadBeam(g, m, LaneC, 92f);
            BuilderPrefabs.CreateShard(g, m, LaneC, SlideShardY, 93.6f);

            BuilderPrefabs.CreateOscillatingBarrier(g, m, 100f, 0.8f, 1.9f, 1.2f);

            BuilderPrefabs.CreateLowHurdle(g, m, LaneC, 108f);
            BuilderPrefabs.CreateShard(g, m, LaneC, JumpShardY, 108f);

            BuilderPrefabs.CreateFullBlocker(g, m, LaneR, 116f);

            BuilderPrefabs.CreateOverheadBeam(g, m, LaneC, 124f);
            BuilderPrefabs.CreateShard(g, m, LaneC, SlideShardY, 125.6f);

            BuilderPrefabs.CreateLowHurdle(g, m, LaneC, 132f);
            BuilderPrefabs.CreateShard(g, m, LaneC, JumpShardY, 132f);
            return draft.Save();
        }

        private static TrackSegment BuildBreach(BuilderMaterials m, EchoTrailConfig echoTrailConfig)
        {
            var draft = new SegmentDraft(m, "S07_TheBreach", "The Breach", "Разлом", 170f,
                "ФИНАЛЬНЫЙ РЫВОК: ИСПОЛЬЗУЙ ВСЁ, ЧЕМУ НАУЧИЛСЯ",
                allowShift: true, DimensionMask.Both, SegmentTag.Final | SegmentTag.EchoTrail, hasParkour: false, hasEchoTrail: true, difficulty: 5, seed: 707);
            draft.Slab(0f, 90f);
            draft.Slab(102f, 170f);
            draft.Backdrop();
            draft.GapWarning(90f, 102f);
            draft.EchoChasm(90f, 102f);
            draft.EchoShrine(163f);
            Transform g = draft.Gameplay;

            BuilderPrefabs.CreateLowHurdle(g, m, LaneC, 10f);
            BuilderPrefabs.CreateShard(g, m, LaneC, JumpShardY, 10f);

            BuilderPrefabs.CreateOverheadBeam(g, m, LaneC, 18f);
            BuilderPrefabs.CreateShard(g, m, LaneC, SlideShardY, 19.6f);

            BuilderPrefabs.CreateFullBlocker(g, m, LaneL, 26f);
            BuilderPrefabs.CreateFullBlocker(g, m, LaneR, 26f);

            // Shift 1: Reality -> Echo at gate z = 26..30, pass the Reality barrier at z = 38.
            BuilderPrefabs.CreateGate(g, m, 28f, 4f);
            BuilderPrefabs.CreateDimensionBarrier(g, m, 38f, DimensionId.Reality);

            BuilderPrefabs.CreateLowHurdle(g, m, LaneC, 48f);
            BuilderPrefabs.CreateShard(g, m, LaneC, JumpShardY, 48f);

            // Shift 2: Echo -> Reality at gate z = 52..56, pass the Echo barrier at z = 64.
            BuilderPrefabs.CreateGate(g, m, 54f, 4f);
            BuilderPrefabs.CreateDimensionBarrier(g, m, 64f, DimensionId.Echo);

            BuilderPrefabs.CreateOverheadBeam(g, m, LaneC, 70f);
            BuilderPrefabs.CreateShard(g, m, LaneC, SlideShardY, 71.6f);

            // Shift 3: Reality -> Echo at the anchor (zone z = 74..82, gate z = 76..80).
            // Trail slabs z = 90..102 across the second gap; hold zone z = 86..108.
            BuilderPrefabs.CreateAnchor(g, m, echoTrailConfig, 74f, 8f, 16f, 12f, 12f, 34f);
            BuilderPrefabs.CreateGate(g, m, 78f, 4f);
            BuilderPrefabs.CreateKillZone(g, 96f, 18f, -3.4f, 30f);
            draft.ShardLine(LaneC, ShardY, 91f, 101f, 2f);

            BuilderPrefabs.CreateLowHurdle(g, m, LaneC, 112f);
            BuilderPrefabs.CreateShard(g, m, LaneC, JumpShardY, 112f);

            BuilderPrefabs.CreateFullBlocker(g, m, LaneL, 120f);

            BuilderPrefabs.CreateOverheadBeam(g, m, LaneC, 128f);
            BuilderPrefabs.CreateShard(g, m, LaneC, SlideShardY, 129.6f);

            BuilderPrefabs.CreateFullBlocker(g, m, LaneR, 136f);

            BuilderPrefabs.CreateLowHurdle(g, m, LaneC, 144f);
            BuilderPrefabs.CreateShard(g, m, LaneC, JumpShardY, 144f);

            BuilderPrefabs.CreateOverheadBeam(g, m, LaneC, 154f);
            BuilderPrefabs.CreateShard(g, m, LaneC, SlideShardY, 155.6f);

            draft.ShardLine(LaneC, ShardY, 158f, 160f, 2f);
            BuilderPrefabs.CreateFinishLine(g, m, 163f);
            return draft.Save();
        }

        // ------------------------------------------------------------------ shared visual helpers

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

        private static void FloorChevron(Transform parent, string name, Vector3 center, float width, float depth, float thickness, Material material)
        {
            Vector3 apex = center + new Vector3(0f, 0f, depth * 0.5f);
            BuilderUtil.CreateBeam(name + "_L", parent, center + new Vector3(-width * 0.5f, 0f, -depth * 0.5f), apex, thickness, material, false, 0.45f);
            BuilderUtil.CreateBeam(name + "_R", parent, center + new Vector3(width * 0.5f, 0f, -depth * 0.5f), apex, thickness, material, false, 0.45f);
        }

        private static Material Pick(System.Random rng, params Material[] options)
        {
            return options[rng.Next(options.Length)];
        }

        // ------------------------------------------------------------------ draft helper

        private sealed class SegmentDraft
        {
            private readonly BuilderMaterials _materials;
            private readonly string _id;
            private readonly string _displayName;
            private readonly string _hint;
            private readonly float _length;
            private readonly bool _allowShift;
            private readonly DimensionMask _allowed;
            private readonly SegmentTag _tags;
            private readonly bool _hasParkour;
            private readonly bool _hasEchoTrail;
            private readonly int _difficulty;
            private readonly int _seed;

            public readonly GameObject Root;
            public readonly Transform Geometry;
            public readonly Transform Gameplay;
            public readonly Transform BackdropRoot;
            private SegmentDefinition _definition;
            private bool _backdropBuilt;

            public SegmentDraft(BuilderMaterials materials, string id, string displayName, string hint, float length,
                string tutorialHint, bool allowShift, DimensionMask allowed, SegmentTag tags, bool hasParkour, bool hasEchoTrail, int difficulty, int seed)
            {
                _materials = materials;
                _id = id;
                _displayName = displayName;
                _hint = hint;
                _length = length;
                _allowShift = allowShift;
                _allowed = allowed;
                _tags = tags;
                _hasParkour = hasParkour;
                _hasEchoTrail = hasEchoTrail;
                _difficulty = difficulty;
                _seed = seed;

                Root = new GameObject("Segment_" + id);
                Geometry = BuilderUtil.CreateChild("Geometry", Root.transform).transform;
                Gameplay = BuilderUtil.CreateChild("Gameplay", Root.transform).transform;
                BackdropRoot = BuilderUtil.CreateChild("Backdrop", Root.transform).transform;
                _hintText = tutorialHint;
            }

            private readonly string _hintText;

            public void Slab(float zStart, float zEnd)
            {
                if (zEnd - zStart < 0.01f)
                {
                    return;
                }

                float len = zEnd - zStart;
                float center = (zStart + zEnd) * 0.5f;
                string tag = $"{zStart:0}_{zEnd:0}";

                // The single solid slab keeps its collider untouched.
                BuilderUtil.CreateSolid(PrimitiveType.Cube, $"Slab_{tag}", Geometry,
                    new Vector3(0f, -0.25f, center), new Vector3(TrackWidth, 0.5f, len), _materials.RealityConcrete);

                // Layered deck plates and lane seams (visual only, ~1 cm above the collider top).
                Visual("DeckPlateL" + tag, Geometry, new Vector3(-2f, 0.006f, center), new Vector3(1.9f, 0.02f, len - 0.2f), _materials.RealityMid);
                Visual("DeckPlateC" + tag, Geometry, new Vector3(0f, 0.006f, center), new Vector3(1.9f, 0.02f, len - 0.2f), _materials.RealityWet);
                Visual("DeckPlateR" + tag, Geometry, new Vector3(2f, 0.006f, center), new Vector3(1.9f, 0.02f, len - 0.2f), _materials.RealityMid);

                int panelIndex = 0;
                for (float seamZ = zStart + 5f; seamZ < zEnd - 1f; seamZ += 8f)
                {
                    Visual("DeckPanelSeam" + tag + panelIndex, Geometry, new Vector3(0f, 0.019f, seamZ),
                        new Vector3(7.0f, 0.018f, 0.035f), _materials.RealitySteel);
                    panelIndex++;
                }
                Visual("LaneLineL" + tag, Geometry, new Vector3(-1f, 0.02f, center), new Vector3(0.07f, 0.03f, len - 0.4f), _materials.RealityLine);
                Visual("LaneLineR" + tag, Geometry, new Vector3(1f, 0.02f, center), new Vector3(0.07f, 0.03f, len - 0.4f), _materials.RealityLine);
                Visual("DeckInlayL" + tag, Geometry, new Vector3(-3.08f, 0.018f, center), new Vector3(0.1f, 0.025f, len - 0.5f), _materials.RealitySteel);
                Visual("DeckInlayR" + tag, Geometry, new Vector3(3.08f, 0.018f, center), new Vector3(0.1f, 0.025f, len - 0.5f), _materials.RealitySteel);

                // Forward speed chevrons in the middle lane every 14 m.
                float firstChevron = Mathf.Ceil((zStart + 6f) / 14f) * 14f;
                int chevronIndex = 0;
                for (float z = firstChevron; z < zEnd - 2.5f; z += 14f)
                {
                    FloorChevron(Geometry, "DeckChevron" + tag + "_" + chevronIndex, new Vector3(0f, 0.032f, z), 0.84f, 0.36f, 0.06f, _materials.RealityLine);
                    chevronIndex++;
                }

                // Curbs with steel caps, continuous edge glow and amber studs.
                Visual("CurbL" + tag, Geometry, new Vector3(-4.02f, 0.3f, center), new Vector3(0.5f, 0.8f, len), _materials.RealityDark);
                Visual("CurbR" + tag, Geometry, new Vector3(4.02f, 0.3f, center), new Vector3(0.5f, 0.8f, len), _materials.RealityDark);
                Visual("CurbCapL" + tag, Geometry, new Vector3(-4.02f, 0.74f, center), new Vector3(0.62f, 0.09f, len), _materials.RealitySteel);
                Visual("CurbCapR" + tag, Geometry, new Vector3(4.02f, 0.74f, center), new Vector3(0.62f, 0.09f, len), _materials.RealitySteel);
                Visual("CurbGlowL" + tag, Geometry, new Vector3(-3.74f, 0.71f, center), new Vector3(0.06f, 0.06f, len), _materials.RealityLine);
                Visual("CurbGlowR" + tag, Geometry, new Vector3(3.74f, 0.71f, center), new Vector3(0.06f, 0.06f, len), _materials.RealityLine);

                float firstStud = Mathf.Ceil((zStart + 4f) / 10f) * 10f;
                int studIndex = 0;
                for (float z = firstStud; z < zEnd - 1.2f; z += 10f)
                {
                    Visual("CurbStudL" + tag + "_" + studIndex, Geometry, new Vector3(-3.73f, 0.26f, z), new Vector3(0.09f, 0.3f, 0.5f), _materials.NeonAmber);
                    Visual("CurbStudR" + tag + "_" + studIndex, Geometry, new Vector3(3.73f, 0.26f, z), new Vector3(0.09f, 0.3f, 0.5f), _materials.NeonAmber);
                    studIndex++;
                }

                // Under-deck structure: girders, ribs and utility pipes.
                Visual("GirderL" + tag, Geometry, new Vector3(-3.3f, -0.72f, center), new Vector3(0.45f, 0.45f, len), _materials.RealityDark);
                Visual("GirderR" + tag, Geometry, new Vector3(3.3f, -0.72f, center), new Vector3(0.45f, 0.45f, len), _materials.RealityDark);
                float firstRib = Mathf.Ceil((zStart + 2f) / 9f) * 9f;
                int ribIndex = 0;
                for (float z = firstRib; z < zEnd - 1f; z += 9f)
                {
                    Visual("DeckRib" + tag + "_" + ribIndex, Geometry, new Vector3(0f, -0.62f, z), new Vector3(7.9f, 0.3f, 0.42f), _materials.RealityDark);
                    ribIndex++;
                }

                Visual("UtilityPipeL" + tag, Geometry, new Vector3(-4.4f, 0.42f, center), new Vector3(0.16f, 0.16f, len), _materials.RealitySteel);
                Visual("UtilityPipeR" + tag, Geometry, new Vector3(4.4f, 0.42f, center), new Vector3(0.16f, 0.16f, len), _materials.RealitySteel);
                Visual("UtilityCableL" + tag, Geometry, new Vector3(-4.42f, 0.2f, center), new Vector3(0.07f, 0.07f, len), _materials.NeonTeal);
                Visual("UtilityCableR" + tag, Geometry, new Vector3(4.42f, 0.2f, center), new Vector3(0.07f, 0.07f, len), _materials.NeonTeal);
            }

            public void Backdrop()
            {
                if (_backdropBuilt)
                {
                    return;
                }

                _backdropBuilt = true;
                var rng = new System.Random(_seed);
                BuildRealityCity(rng);
                BuildStreetFurniture(rng);
                BuildEchoLayer(rng);
            }

            // ---------------------------------------------------------- Reality city

            private void BuildRealityCity(System.Random rng)
            {
                // LEFT side: dense industrial Reality city. The RIGHT side is reserved for Echo scenery.
                Transform root = BackdropRoot;
                const int side = -1;

                float z = -4f + Next(rng, 0f, 4f);
                while (z < _length + 4f)
                {
                    float depth = Next(rng, 7f, 11f);
                    float width = Next(rng, 4.2f, 6.6f);
                    float height = Next(rng, 7f, 16f);
                    float innerX = Next(rng, 7.8f, 9.4f);
                    BuildNearTower(root, rng, side, innerX, width, depth, height, z);
                    z += depth + Next(rng, 2.2f, 4.6f);
                }

                z = -8f + Next(rng, 0f, 6f);
                while (z < _length + 6f)
                {
                    float depth = Next(rng, 10f, 14f);
                    float width = Next(rng, 6f, 9.5f);
                    float height = Next(rng, 16f, 30f);
                    float innerX = Next(rng, 14f, 18f);
                    BuildMidTower(root, rng, side, innerX, width, depth, height, z);
                    z += depth + Next(rng, 6f, 11f);
                }

                z = -10f + Next(rng, 0f, 8f);
                while (z < _length + 8f)
                {
                    float depth = Next(rng, 12f, 18f);
                    float width = Next(rng, 9f, 14f);
                    float height = Next(rng, 26f, 46f);
                    float innerX = Next(rng, 24f, 32f);
                    BuildFarTower(root, rng, side, innerX, width, depth, height, z);
                    z += depth + Next(rng, 14f, 24f);
                }

                int skylineCount = Mathf.CeilToInt(_length / 52f) + 1;
                for (int i = 0; i < skylineCount; i++)
                {
                    float sz = -6f + (i + 0.5f) * (_length + 12f) / skylineCount + Next(rng, -4f, 4f);
                    float height = Next(rng, 34f, 58f);
                    float sx = -Next(rng, 42f, 56f);
                    Visual("SkylineSlab", root, new Vector3(sx, height * 0.5f - 8f, sz),
                        new Vector3(Next(rng, 10f, 16f), height, Next(rng, 12f, 20f)), _materials.RealityDark);
                    Visual("SkylineCrown", root, new Vector3(sx, height - 8f, sz),
                        new Vector3(0.5f, Next(rng, 2f, 5f), 0.5f), _materials.RealitySteel);
                }

                BuildMetroLineAndTrain(root);
            }

            private void BuildMetroLineAndTrain(Transform parent)
            {
                // Parallel elevated metro line stays outside the three-lane gameplay corridor.
                const float trainX = -7.65f;
                const float railOffset = 0.82f;

                for (float z = 0f; z < _length; z += 3f)
                {
                    Visual("MetroSleeper", parent, new Vector3(trainX, -0.12f, z),
                        new Vector3(2.55f, 0.18f, 0.48f), _materials.RealityDark);
                }

                for (int side = -1; side <= 1; side += 2)
                {
                    float railX = trainX + side * railOffset;
                    Visual("MetroRail", parent, new Vector3(railX, 0.12f, _length * 0.5f),
                        new Vector3(0.16f, 0.22f, _length), _materials.RealitySteel);
                    Visual("MetroRailInner", parent, new Vector3(railX, 0.25f, _length * 0.5f),
                        new Vector3(0.06f, 0.05f, _length), _materials.RealityConcrete);
                }

                float trainZ = Mathf.Clamp(_length * 0.34f, 18f, _length - 12f);
                Transform train = BuilderUtil.CreateChild("MetroTrain", parent, new Vector3(trainX, 0f, trainZ)).transform;
                Visual("TrainUndercarriage", train, new Vector3(0f, 0.5f, 0f),
                    new Vector3(2.25f, 0.55f, 14.2f), _materials.RealityDark, null, true);
                Visual("TrainBody", train, new Vector3(0f, 1.72f, 0f),
                    new Vector3(2.48f, 2.35f, 15f), _materials.RealityMid, null, true);
                Visual("TrainRoof", train, new Vector3(0f, 2.95f, 0f),
                    new Vector3(2.28f, 0.24f, 14.6f), _materials.RealitySteel);
                Visual("TrainLowerBelt", train, new Vector3(0f, 0.84f, 0f),
                    new Vector3(2.52f, 0.2f, 14.6f), _materials.RealityDark);
                Visual("TrainSideStripe", train, new Vector3(1.252f, 1.03f, 0f),
                    new Vector3(0.035f, 0.11f, 14.2f), _materials.NeonAmber);
                Visual("TrainSideStripeBack", train, new Vector3(-1.252f, 1.03f, 0f),
                    new Vector3(0.035f, 0.11f, 14.2f), _materials.NeonAmber);

                for (int i = 0; i < 6; i++)
                {
                    float wz = -5.6f + i * 2.24f;
                    Visual("TrainSideWindow", train, new Vector3(1.253f, 2.02f, wz),
                        new Vector3(0.035f, 0.78f, 1.58f), i % 3 == 0 ? _materials.WindowWarm : _materials.WindowCool);
                    Visual("TrainWindowFrameTop", train, new Vector3(1.278f, 2.48f, wz),
                        new Vector3(0.045f, 0.08f, 1.72f), _materials.RealityDark);
                    Visual("TrainWindowFrameBottom", train, new Vector3(1.278f, 1.56f, wz),
                        new Vector3(0.045f, 0.08f, 1.72f), _materials.RealityDark);
                    Visual("TrainWindowFrameFront", train, new Vector3(1.278f, 2.02f, wz - 0.82f),
                        new Vector3(0.045f, 0.9f, 0.08f), _materials.RealityDark);
                    Visual("TrainWindowFrameRear", train, new Vector3(1.278f, 2.02f, wz + 0.82f),
                        new Vector3(0.045f, 0.9f, 0.08f), _materials.RealityDark);
                    Visual("TrainDoor", train, new Vector3(1.26f, 1.78f, wz + 0.82f),
                        new Vector3(0.04f, 1.48f, 0.12f), _materials.RealitySteel);
                }

                Visual("TrainRearPanel", train, new Vector3(0f, 1.82f, -7.53f),
                    new Vector3(1.72f, 1.5f, 0.06f), _materials.RealitySteel);
                Visual("TrainRearGlass", train, new Vector3(0f, 2.18f, -7.57f),
                    new Vector3(1.24f, 0.72f, 0.04f), _materials.WindowCool);
                // Forward cab face, windshield and paired headlamps make the metro read as a vehicle.
                Visual("TrainFrontFace", train, new Vector3(0f, 1.78f, 7.54f),
                    new Vector3(2.34f, 1.72f, 0.12f), _materials.RealityMid);
                Visual("TrainFrontWindshield", train, new Vector3(0f, 2.34f, 7.62f),
                    new Vector3(1.78f, 0.78f, 0.045f), _materials.WindowCool);
                Visual("TrainFrontWindshieldFrame", train, new Vector3(0f, 2.78f, 7.65f),
                    new Vector3(1.94f, 0.09f, 0.06f), _materials.RealitySteel);
                Visual("TrainFrontLowerPanel", train, new Vector3(0f, 1.30f, 7.63f),
                    new Vector3(1.98f, 0.42f, 0.08f), _materials.RealityDark);
                for (int lampSide = -1; lampSide <= 1; lampSide += 2)
                {
                    Visual("TrainHeadlamp", train, new Vector3(lampSide * 0.88f, 1.18f, 7.66f),
                        new Vector3(0.30f, 0.24f, 0.08f), _materials.WindowWarm);
                    Visual("TrainMarkerLamp", train, new Vector3(lampSide * 1.02f, 2.92f, 7.63f),
                        new Vector3(0.12f, 0.12f, 0.06f), _materials.NeonCoral);
                }
                for (int side = -1; side <= 1; side += 2)
                {
                    Visual("TrainRearLamp", train, new Vector3(side * 0.88f, 1.03f, -7.58f),
                        new Vector3(0.2f, 0.28f, 0.05f), _materials.NeonCoral);
                    Visual("TrainWheel", train, new Vector3(side * 0.9f, 0.48f, -4.6f),
                        new Vector3(0.48f, 0.48f, 0.25f), _materials.RealityDark);
                    Visual("TrainWheelFront", train, new Vector3(side * 0.9f, 0.48f, 4.6f),
                        new Vector3(0.48f, 0.48f, 0.25f), _materials.RealityDark);
                }

                // A large unbranded billboard creates a memorable Reality landmark.
                float signZ = Mathf.Clamp(_length * 0.58f, 30f, _length - 10f);
                Visual("CityBillboardFrame", parent, new Vector3(-6.05f, 8.4f, signZ),
                    new Vector3(0.42f, 7.8f, 10.5f), _materials.RealityDark, null, true);
                Visual("CityBillboardFace", parent, new Vector3(-5.81f, 8.4f, signZ),
                    new Vector3(0.08f, 7.15f, 9.8f), _materials.NeonCoral);
                Visual("CityBillboardInset", parent, new Vector3(-5.74f, 8.4f, signZ),
                    new Vector3(0.04f, 6.5f, 9.1f), _materials.RealityDark);
                Visual("CityBillboardMarkA", parent, new Vector3(-5.70f, 7.3f, signZ - 2.2f),
                    new Vector3(0.05f, 0.22f, 3.8f), _materials.NeonAmber);
                Visual("CityBillboardMarkB", parent, new Vector3(-5.70f, 6.8f, signZ - 2.2f),
                    new Vector3(0.05f, 0.12f, 2.4f), _materials.NeonTeal);
            }

            private void BuildNearTower(Transform root, System.Random rng, int side, float innerX, float width, float depth, float height, float zStart)
            {
                float centerZ = zStart + depth * 0.5f;
                float centerX = side * (innerX + width * 0.5f);
                float baseY = -7f;
                Material body = Pick(rng, _materials.RealityDark, _materials.RealityConcrete, _materials.RealityMid, _materials.RealityDark);
                Visual("Tower", root, new Vector3(centerX, (baseY + height) * 0.5f, centerZ), new Vector3(width, height - baseY, depth), body);
                Visual("TowerParapet", root, new Vector3(centerX, height + 0.24f, centerZ), new Vector3(width + 0.3f, 0.48f, depth + 0.3f), _materials.RealitySteel);

                float capHeight = Next(rng, 0.8f, 1.8f);
                Visual("TowerRoofUnit", root, new Vector3(centerX + side * 0.5f, height + 0.48f + capHeight * 0.5f, centerZ + Next(rng, -1.2f, 1.2f)),
                    new Vector3(width * 0.5f, capHeight, depth * 0.5f), _materials.RealityDark);

                float antennaHeight = Next(rng, 2f, 4.5f);
                float antennaZ = centerZ + Next(rng, -depth * 0.22f, depth * 0.22f);
                Visual("TowerAntenna", root, new Vector3(centerX, height + 0.48f + capHeight + antennaHeight * 0.5f, antennaZ), new Vector3(0.12f, antennaHeight, 0.12f), _materials.RealitySteel);
                Visual("TowerAntennaLamp", root, new Vector3(centerX, height + 0.48f + capHeight + antennaHeight + 0.1f, antennaZ), new Vector3(0.22f, 0.22f, 0.22f), _materials.NeonCoral);

                float faceX = centerX - side * (width * 0.5f + 0.06f);

                // Horizontal window bands (warm/cool mix).
                int strips = 1 + rng.Next(2);
                for (int i = 0; i < strips; i++)
                {
                    Material windows = rng.NextDouble() < 0.5 ? _materials.WindowWarm : _materials.WindowCool;
                    float stripY = height * Next(rng, 0.28f, 0.84f);
                    float stripZ = centerZ + Next(rng, -depth * 0.26f, depth * 0.26f);
                    Visual("WindowBand", root, new Vector3(faceX, stripY, stripZ),
                        new Vector3(0.08f, Next(rng, 0.34f, 0.58f), Next(rng, depth * 0.34f, depth * 0.66f)), windows);
                    Visual("WindowFrame", root, new Vector3(faceX - side * 0.035f, stripY - 0.32f, stripZ),
                        new Vector3(0.16f, 0.07f, depth * 0.72f), _materials.RealitySteel);
                }

                // Three readable window bays and metal mullions add scale without a dense light grid.
                float facadeWidth = Mathf.Max(1.8f, width * 0.62f);
                float bayWidth = facadeWidth / 3f;
                for (int floor = 0; floor < 3; floor++)
                {
                    float bayY = Mathf.Clamp(height * (0.34f + floor * 0.17f), 2.2f, height - 1.1f);
                    for (int bay = 0; bay < 3; bay++)
                    {
                        float bayZ = centerZ - facadeWidth * 0.5f + bayWidth * (bay + 0.5f);
                        Material bayGlass = ((bay + floor + rng.Next(0, 3)) % 4 == 0)
                            ? _materials.WindowWarm : _materials.WindowCool;
                        Visual("FacadeWindowBay", root, new Vector3(faceX - side * 0.045f, bayY, bayZ),
                            new Vector3(0.055f, 0.72f, bayWidth * 0.72f), bayGlass);
                        Visual("FacadeWindowSill", root, new Vector3(faceX - side * 0.075f, bayY - 0.4f, bayZ),
                            new Vector3(0.10f, 0.07f, bayWidth * 0.78f), _materials.RealitySteel);
                    }
                }
                Visual("FacadeCornerRib", root,
                    new Vector3(faceX - side * 0.08f, height * 0.52f, centerZ - facadeWidth * 0.58f),
                    new Vector3(0.12f, height * 0.72f, 0.16f), _materials.RealitySteel);

                // Vertical neon fin near a tower corner.
                Material neon = Pick(rng, _materials.NeonTeal, _materials.NeonAmber, _materials.NeonTeal, _materials.NeonCoral);
                float finZ = centerZ + (rng.NextDouble() < 0.5 ? -1f : 1f) * depth * Next(rng, 0.3f, 0.42f);
                Visual("NeonFin", root, new Vector3(faceX - side * 0.03f, height * Next(rng, 0.56f, 0.78f), finZ),
                    new Vector3(0.12f, Next(rng, 2.4f, 5.6f), 0.16f), neon);

                // Illuminated sign panel on the facade.
                if (rng.NextDouble() < 0.6)
                {
                    Material signMat = Pick(rng, _materials.NeonAmber, _materials.NeonTeal, _materials.NeonCoral);
                    float signY = height * Next(rng, 0.42f, 0.66f);
                    float signZ = centerZ + Next(rng, -depth * 0.24f, depth * 0.24f);
                    float signH = Next(rng, 1.4f, 2.6f);
                    Visual("SignFrame", root, new Vector3(faceX - side * 0.05f, signY, signZ), new Vector3(0.16f, signH + 0.22f, 1.1f), _materials.RealityDark);
                    Visual("SignGlowA", root, new Vector3(faceX - side * 0.14f, signY + signH * 0.2f, signZ), new Vector3(0.06f, 0.16f, 0.78f), signMat);
                    Visual("SignGlowB", root, new Vector3(faceX - side * 0.14f, signY - signH * 0.22f, signZ), new Vector3(0.06f, 0.13f, 0.5f), signMat);
                }

                // Service ledge.
                float ledgeY = height * Next(rng, 0.24f, 0.42f);
                Visual("Ledge", root, new Vector3(centerX - side * (width * 0.5f + 0.2f), ledgeY, centerZ), new Vector3(0.4f, 0.16f, depth * 0.84f), _materials.RealitySteel);
            }

            private void BuildMidTower(Transform root, System.Random rng, int side, float innerX, float width, float depth, float height, float zStart)
            {
                float centerZ = zStart + depth * 0.5f;
                float centerX = side * (innerX + width * 0.5f);
                float baseY = -8f;
                Material body = Pick(rng, _materials.RealityDark, _materials.RealityMid, _materials.RealityDark);
                Visual("MidTower", root, new Vector3(centerX, (baseY + height) * 0.5f, centerZ), new Vector3(width, height - baseY, depth), body);
                Visual("MidTowerCap", root, new Vector3(centerX, height + 0.35f, centerZ), new Vector3(width * 0.72f, 0.7f, depth * 0.72f), _materials.RealityDark);
                Visual("MidTowerSpire", root, new Vector3(centerX, height + 3f, centerZ), new Vector3(0.2f, 5.2f, 0.2f), _materials.RealitySteel);
                Visual("MidTowerLamp", root, new Vector3(centerX, height + 5.7f, centerZ), new Vector3(0.34f, 0.34f, 0.34f), Pick(rng, _materials.NeonCoral, _materials.NeonTeal));

                float faceX = centerX - side * (width * 0.5f + 0.07f);
                Material windows = rng.NextDouble() < 0.45 ? _materials.WindowWarm : _materials.WindowCool;
                float bandY = height * Next(rng, 0.55f, 0.8f);
                Visual("MidWindowBand", root, new Vector3(faceX, bandY, centerZ), new Vector3(0.1f, Next(rng, 0.6f, 1.2f), depth * 0.6f), windows);
                Material neon = Pick(rng, _materials.NeonTeal, _materials.NeonAmber, _materials.NeonCoral);
                Visual("MidNeonSpine", root, new Vector3(faceX - side * 0.05f, height * 0.5f + 1f, centerZ), new Vector3(0.16f, height * Next(rng, 0.4f, 0.66f), 0.26f), neon);
            }

            private void BuildFarTower(Transform root, System.Random rng, int side, float innerX, float width, float depth, float height, float zStart)
            {
                float centerZ = zStart + depth * 0.5f;
                float centerX = side * (innerX + width * 0.5f);
                float baseY = -10f;
                Visual("FarTower", root, new Vector3(centerX, (baseY + height) * 0.5f, centerZ), new Vector3(width, height - baseY, depth), _materials.RealityDark);
                Visual("FarTowerCrown", root, new Vector3(centerX, height + 1.6f, centerZ), new Vector3(width * 0.4f, 3.2f, depth * 0.4f), _materials.RealityMid);
                Visual("FarTowerGlow", root, new Vector3(centerX - side * (width * 0.5f + 0.08f), height * 0.62f, centerZ),
                    new Vector3(0.12f, Next(rng, 4f, 9f), 0.34f), Pick(rng, _materials.WindowWarm, _materials.NeonTeal, _materials.WindowCool));
            }

            // ---------------------------------------------------------- street furniture

            private void BuildStreetFurniture(System.Random rng)
            {
                // Lamps and service lines are confined to the Reality side.
                const int side = -1;
                float spacing = Mathf.Max(16f, _length / 7f);
                int lampIndex = 0;
                for (float z = 6f; z < _length - 3f; z += spacing)
                {
                    string tag = "L" + (lampIndex++);
                    Visual("LampPost" + tag, BackdropRoot, new Vector3(side * 4.55f, 2.1f, z), new Vector3(0.13f, 2.8f, 0.13f), _materials.RealitySteel);
                    Visual("LampArm" + tag, BackdropRoot, new Vector3(side * 4.15f, 3.48f, z), new Vector3(0.86f, 0.08f, 0.1f), _materials.RealitySteel);
                    Visual("LampHead" + tag, BackdropRoot, new Vector3(side * 3.86f, 3.42f, z), new Vector3(0.44f, 0.07f, 0.2f), _materials.NeonAmber);
                }

                // Utility wires stay above the left metro line and do not cross the runner's sightline.
                int cableCount = Mathf.Max(2, Mathf.RoundToInt(_length / 70f) + 1);
                for (int i = 0; i < cableCount; i++)
                {
                    float cz = 18f + i * (_length - 26f) / Mathf.Max(1, cableCount - 1);
                    float high = Next(rng, 9.2f, 12f);
                    float sag = Next(rng, 0.8f, 1.3f);
                    Vector3 a = new Vector3(-18f, high, cz);
                    Vector3 b = new Vector3(-11.5f, high - sag, cz + Next(rng, -1.2f, 1.2f));
                    Vector3 c = new Vector3(-5.3f, high, cz);
                    BuilderUtil.CreateBeam("MetroCableA" + i, BackdropRoot, a, b, 0.055f, _materials.RealityDark, false, 0.3f);
                    BuilderUtil.CreateBeam("MetroCableB" + i, BackdropRoot, b, c, 0.055f, _materials.RealityDark, false, 0.3f);
                    Visual("MetroCableLamp" + i, BackdropRoot, b, new Vector3(0.18f, 0.26f, 0.18f), _materials.NeonAmber);
                }

                // A city service bridge is kept inside the left skyline, not stretched across gameplay.
                float bridgeZ = _length * 0.72f;
                Visual("CityServiceBridge", BackdropRoot, new Vector3(-12f, 12.2f, bridgeZ),
                    new Vector3(15f, 0.62f, 2.2f), _materials.RealityMid);
                Visual("CityServiceBridgeDeck", BackdropRoot, new Vector3(-12f, 12.58f, bridgeZ),
                    new Vector3(14.6f, 0.12f, 1.9f), _materials.RealityDark);
                Visual("CityServiceBridgeWindow", BackdropRoot, new Vector3(-4.52f, 12.62f, bridgeZ),
                    new Vector3(0.06f, 0.28f, 10.8f), _materials.WindowWarm);
            }

            // ---------------------------------------------------------- Echo layer

            private Transform CreateDimensionGroup(string groupName, DimensionMask activeIn)
            {
                GameObject group = BuilderUtil.CreateChild(groupName, BackdropRoot);
                var dimension = group.AddComponent<DimensionObject>();
                BuilderUtil.Set(dimension, "activeIn", (int)activeIn);
                return group.transform;
            }

            private void BuildEchoLayer(System.Random rng)
            {
                // Persistent split-world scenery: Reality city left, Echo citadel and floating route right.
                // Actual gameplay gates, barriers and Echo Trail retain their own dimension masks.
                BuildRealityAds(rng);
                var rngEcho = new System.Random(_seed * 31 + 7);

                Transform isles = CreateDimensionGroup("EchoIsles", DimensionMask.Both);
                AddEchoIsles(isles, rngEcho);

                Transform portals = CreateDimensionGroup("EchoPortals", DimensionMask.Both);
                AddEchoPortal(portals, 9.2f, _length * 0.28f, 3.0f, "Near");
                AddEchoPortal(portals, 11.0f, _length * 0.76f, 2.3f, "Far");

                Transform citadel = CreateDimensionGroup("EchoCitadel", DimensionMask.Both);
                AddEchoCastle(citadel, _length * 0.57f);

                Transform steppingRoute = CreateDimensionGroup("EchoSteppingRoute", DimensionMask.Both);
                AddEchoSteppingRoute(steppingRoute);

                Transform rift = CreateDimensionGroup("RiftSeam", DimensionMask.Both);
                AddRiftSeam(rift);

                Transform ribbons = CreateDimensionGroup("EchoRibbons", DimensionMask.Both);
                AddEchoRibbons(ribbons, rngEcho);

                Transform monoliths = CreateDimensionGroup("EchoMonoliths", DimensionMask.Both);
                AddEchoMonoliths(monoliths, rngEcho);

                Transform debris = CreateDimensionGroup("EchoDebris", DimensionMask.Both);
                AddEchoDebris(debris, rngEcho);
            }

            private void BuildRealityAds(System.Random rng)
            {
                Transform ads = CreateDimensionGroup("RealityAds", DimensionMask.Reality);
                int count = Mathf.Max(2, Mathf.RoundToInt(_length / 52f) + 1);
                for (int i = 0; i < count; i++)
                {
                    const int side = -1;
                    float z = 16f + i * (_length - 30f) / Mathf.Max(1, count - 1);
                    float poleX = side * 4.72f;
                    Material neon = Pick(rng, _materials.NeonAmber, _materials.NeonTeal, _materials.NeonCoral);
                    Visual("AdPole", ads, new Vector3(poleX, 2.6f, z), new Vector3(0.14f, 3.4f, 0.14f), _materials.RealitySteel);
                    Visual("AdBracket", ads, new Vector3(poleX + side * 0.38f, 4.25f, z), new Vector3(0.86f, 0.1f, 0.1f), _materials.RealitySteel);
                    Visual("AdFrame", ads, new Vector3(poleX + side * 0.62f, 3.72f, z), new Vector3(0.12f, 1.46f, 1.9f), _materials.RealityDark);
                    Visual("AdGlowA", ads, new Vector3(poleX + side * 0.52f, 3.96f, z), new Vector3(0.05f, 0.22f, 1.44f), neon);
                    Visual("AdGlowB", ads, new Vector3(poleX + side * 0.52f, 3.56f, z), new Vector3(0.05f, 0.16f, 0.9f), neon);
                    Visual("AdGlyph", ads, new Vector3(poleX + side * 0.52f, 3.36f, z - 0.35f), new Vector3(0.05f, 0.14f, 0.34f), _materials.ShardCore);
                }
            }

            private void AddEchoIsles(Transform parent, System.Random rng)
            {
                // Floating stone shelves are kept on the RIGHT side, leaving the gameplay corridor clear.
                const int side = 1;
                float z = 8f + Next(rng, 0f, 8f);
                int index = 0;
                while (z < _length - 8f)
                {
                    float width = Next(rng, 5f, 8.5f);
                    float depth = Next(rng, 4.6f, 7.4f);
                    float x = Next(rng, 9.0f, 13.0f);
                    float y = Next(rng, 3.2f, 7.2f);
                    float cz = z + depth * 0.5f;
                    string tag = "R" + index;
                    Visual("IsleSlab" + tag, parent, new Vector3(x, y, cz), new Vector3(width, 0.62f, depth), _materials.EchoStone);
                    Visual("IsleTop" + tag, parent, new Vector3(x, y + 0.36f, cz), new Vector3(width * 0.82f, 0.14f, depth * 0.8f), _materials.EchoMauve);
                    Visual("IsleUnderA" + tag, parent, new Vector3(x, y - 0.86f, cz), new Vector3(width * 0.72f, 1.1f, depth * 0.7f), _materials.EchoMauve);
                    Visual("IsleUnderB" + tag, parent, new Vector3(x, y - 2.05f, cz), new Vector3(width * 0.42f, 1.3f, depth * 0.42f), _materials.EchoStone);
                    Visual("IsleRim" + tag, parent, new Vector3(x - side * (width * 0.5f - 0.06f), y + 0.08f, cz),
                        new Vector3(0.08f, 0.16f, depth * 0.86f), _materials.EchoCyan);
                    Visual("IsleFrontRim" + tag, parent, new Vector3(x, y + 0.08f, cz - depth * 0.5f + 0.06f),
                        new Vector3(width * 0.82f, 0.12f, 0.08f), _materials.EchoCyan);
                    Visual("IsleRune" + tag, parent, new Vector3(x - side * (width * 0.5f + 0.03f), y - 0.2f, cz),
                        new Vector3(0.06f, 0.38f, depth * 0.42f), _materials.EchoGold);

                    float crystalX = x - side * width * 0.24f;
                    float crystalH = Next(rng, 1.8f, 3.8f);
                    float lean = Next(rng, -9f, 9f);
                    Material crystal = rng.NextDouble() < 0.55 ? _materials.EchoLilac : _materials.EchoCyan;
                    Visual("IsleCrystal" + tag, parent, new Vector3(crystalX, y + 0.5f + crystalH * 0.5f, cz + Next(rng, -1f, 1f)),
                        new Vector3(Next(rng, 0.42f, 0.7f), crystalH, Next(rng, 0.42f, 0.7f)), crystal,
                        Quaternion.Euler(Next(rng, -8f, 8f), Next(rng, 0f, 90f), lean));
                    z += depth + Next(rng, 18f, 25f);
                    index++;
                }
            }

            private void AddEchoPortal(Transform parent, float centerX, float centerZ, float radius, string tag)
            {
                float centerY = 6.3f;
                const int segments = 28;
                for (int i = 0; i < segments; i++)
                {
                    float a0 = (i / (float)segments) * Mathf.PI * 2f;
                    float a1 = ((i + 1) / (float)segments) * Mathf.PI * 2f;
                    Vector3 p0 = new Vector3(centerX + Mathf.Cos(a0) * radius, centerY + Mathf.Sin(a0) * radius, centerZ);
                    Vector3 p1 = new Vector3(centerX + Mathf.Cos(a1) * radius, centerY + Mathf.Sin(a1) * radius, centerZ);
                    Material segmentMaterial = i % 4 == 0 ? _materials.EchoGold : _materials.EchoCyan;
                    BuilderUtil.CreateBeam("PortalRim" + tag + i, parent, p0, p1, i % 4 == 0 ? 0.16f : 0.1f, segmentMaterial, false, 0.55f);
                }

                float innerRadius = radius * 0.78f;
                for (int i = 0; i < segments; i++)
                {
                    float a0 = (i / (float)segments) * Mathf.PI * 2f;
                    float a1 = ((i + 1) / (float)segments) * Mathf.PI * 2f;
                    Vector3 p0 = new Vector3(centerX + Mathf.Cos(a0) * innerRadius, centerY + Mathf.Sin(a0) * innerRadius, centerZ - 0.08f);
                    Vector3 p1 = new Vector3(centerX + Mathf.Cos(a1) * innerRadius, centerY + Mathf.Sin(a1) * innerRadius, centerZ - 0.08f);
                    BuilderUtil.CreateBeam("PortalInner" + tag + i, parent, p0, p1, 0.045f, _materials.EchoLilac, false, 0.35f);
                }

                BuilderUtil.CreateVisual(PrimitiveType.Cylinder, "PortalVoid" + tag, parent,
                    new Vector3(centerX, centerY, centerZ + 0.06f),
                    new Vector3(radius * 1.52f, 0.08f, radius * 1.52f),
                    _materials.RiftDeep, Quaternion.Euler(90f, 0f, 0f));
                Visual("PortalKeystone" + tag, parent, new Vector3(centerX, centerY + radius + 0.42f, centerZ - 0.12f),
                    new Vector3(0.38f, 0.76f, 0.38f), _materials.EchoGold, Quaternion.Euler(0f, 45f, 45f));
            }

            private void AddEchoCastle(Transform parent, float centerZ)
            {
                // Distinct gothic citadel on a floating island: broad base, central keep, four towers and spires.
                const float x = 12.2f;
                const float baseY = 5.1f;
                Visual("CitadelIslandBase", parent, new Vector3(x, baseY, centerZ), new Vector3(13.5f, 0.9f, 10.5f), _materials.EchoStone);
                Visual("CitadelIslandUpper", parent, new Vector3(x, baseY + 0.53f, centerZ), new Vector3(11.7f, 0.2f, 9.2f), _materials.EchoMauve);
                Visual("CitadelUndersideA", parent, new Vector3(x, baseY - 1.2f, centerZ), new Vector3(10.2f, 2.0f, 8.2f), _materials.EchoMauve);
                Visual("CitadelUndersideB", parent, new Vector3(x, baseY - 2.7f, centerZ), new Vector3(6.5f, 1.4f, 5.8f), _materials.EchoStone);

                Visual("CitadelKeep", parent, new Vector3(x, 8.15f, centerZ), new Vector3(4.4f, 5.8f, 4.4f), _materials.EchoStone, null, true);
                Visual("CitadelKeepUpper", parent, new Vector3(x, 11.12f, centerZ), new Vector3(3.1f, 0.55f, 3.2f), _materials.EchoMauve);
                Visual("CitadelKeepCrown", parent, new Vector3(x, 12.05f, centerZ), new Vector3(2.2f, 1.5f, 2.2f), _materials.EchoLilac);
                Visual("CitadelKeepWindow", parent, new Vector3(x, 8.7f, centerZ - 2.23f), new Vector3(0.72f, 1.55f, 0.05f), _materials.EchoGold);
                Visual("CitadelKeepDoor", parent, new Vector3(x, 6.45f, centerZ - 2.23f), new Vector3(1.05f, 1.9f, 0.05f), _materials.RiftDeep);

                for (int side = -1; side <= 1; side += 2)
                {
                    for (int fore = -1; fore <= 1; fore += 2)
                    {
                        float tx = x + side * 4.45f;
                        float tz = centerZ + fore * 3.0f;
                        Visual("CitadelTowerBase", parent, new Vector3(tx, 6.1f, tz), new Vector3(1.75f, 1.1f, 1.75f), _materials.EchoMauve);
                        Visual("CitadelTowerShaft", parent, new Vector3(tx, 8.2f, tz), new Vector3(1.08f, 3.6f, 1.08f), _materials.EchoStone);
                        Visual("CitadelTowerBand", parent, new Vector3(tx, 9.95f, tz), new Vector3(1.35f, 0.22f, 1.35f), _materials.EchoGold);
                        // Tiered cylinder spire: Unity's PrimitiveType has no Cone primitive.
                        BuilderUtil.CreateVisual(PrimitiveType.Cylinder, "CitadelTowerSpireLower", parent,
                            new Vector3(tx, 10.76f, tz), new Vector3(0.64f, 0.44f, 0.64f), _materials.EchoLilac);
                        BuilderUtil.CreateVisual(PrimitiveType.Cylinder, "CitadelTowerSpireUpper", parent,
                            new Vector3(tx, 11.52f, tz), new Vector3(0.38f, 0.38f, 0.38f), _materials.EchoStone);
                        BuilderUtil.CreateVisual(PrimitiveType.Sphere, "CitadelTowerSpireTip", parent,
                            new Vector3(tx, 11.94f, tz), new Vector3(0.22f, 0.42f, 0.22f), _materials.EchoGold);
                        Visual("CitadelTowerSlit", parent, new Vector3(tx, 8.3f, tz - 0.56f),
                            new Vector3(0.24f, 0.9f, 0.04f), _materials.EchoGold);
                    }
                }

                for (int i = 0; i < 4; i++)
                {
                    float sx = x + (i - 1.5f) * 2.2f;
                    float sy = 12.2f + (i % 2) * 1.2f;
                    float needleHeight = 3.8f + (i % 2);
                    BuilderUtil.CreateVisual(PrimitiveType.Cylinder, "CitadelNeedleBase" + i, parent,
                        new Vector3(sx, sy - needleHeight * 0.18f, centerZ + 0.2f),
                        new Vector3(0.24f, needleHeight * 0.32f, 0.24f), _materials.EchoGold);
                    BuilderUtil.CreateVisual(PrimitiveType.Cylinder, "CitadelNeedleTip" + i, parent,
                        new Vector3(sx, sy + needleHeight * 0.22f, centerZ + 0.2f),
                        new Vector3(0.13f, needleHeight * 0.18f, 0.13f), _materials.EchoLilac);
                }

                Visual("CitadelFrontWall", parent, new Vector3(x, 6.5f, centerZ - 4.4f), new Vector3(9.8f, 1.9f, 0.7f), _materials.EchoMauve);
                for (int i = -4; i <= 4; i++)
                {
                    Visual("CitadelMerlon", parent, new Vector3(x + i * 1.08f, 7.52f, centerZ - 4.4f),
                        new Vector3(0.42f, 0.48f, 0.5f), _materials.EchoStone);
                }
            }

            private void AddEchoSteppingRoute(Transform parent)
            {
                // Scenic route only: gameplay Echo Trail remains authored in S05/S07 with its own colliders.
                for (int i = 0; i < 7; i++)
                {
                    float x = 6.4f + (i % 2 == 0 ? 0.25f : 1.2f);
                    float y = 1.9f + (i % 3) * 0.48f;
                    float z = 10f + i * Mathf.Max(8.0f, (_length - 20f) / 7f);
                    float yaw = (i % 2 == 0 ? -8f : 8f);
                    Visual("EchoStepUnderside" + i, parent, new Vector3(x, y - 0.4f, z),
                        new Vector3(3.25f, 0.65f, 4.1f), _materials.EchoStone, Quaternion.Euler(0f, yaw, 0f));
                    Visual("EchoStepTop" + i, parent, new Vector3(x, y, z),
                        new Vector3(3.0f, 0.18f, 3.85f), _materials.EchoCyan, Quaternion.Euler(0f, yaw, 0f));
                    Visual("EchoStepFront" + i, parent, new Vector3(x, y + 0.1f, z - 1.9f),
                        new Vector3(2.65f, 0.1f, 0.08f), _materials.EchoGold);
                    Visual("EchoStepBeacon" + i, parent, new Vector3(x + 1.18f, y + 0.38f, z),
                        new Vector3(0.18f, 0.46f, 0.18f), _materials.EchoGold, Quaternion.Euler(0f, 45f, 45f));
                }
            }

            private void AddRiftSeam(Transform parent)
            {
                // Broken vertical seam marks the border of the two realities beyond the outer curb.
                int count = Mathf.Max(4, Mathf.RoundToInt(_length / 17f));
                Vector3 previous = new Vector3(4.9f, 0.8f, 0f);
                for (int i = 0; i < count; i++)
                {
                    float z = (i + 0.5f) * _length / count;
                    Vector3 next = new Vector3(5.35f + Mathf.Sin(i * 1.7f) * 0.35f,
                        8.4f + Mathf.Sin(i * 0.9f) * 1.8f, z);
                    BuilderUtil.CreateBeam("RiftSeamOuter" + i, parent, previous, next, 0.13f, _materials.EchoCyan, false, 0.45f);
                    BuilderUtil.CreateBeam("RiftSeamCore" + i, parent, previous + new Vector3(-0.04f, 0.02f, 0f),
                        next + new Vector3(-0.04f, 0.02f, 0f), 0.045f, _materials.EchoGold, false, 0.25f);
                    if (i % 2 == 0)
                    {
                        Visual("RiftShard" + i, parent, next + new Vector3(0.35f, 0.7f, 0.8f),
                            new Vector3(0.35f, 1.1f, 0.35f), _materials.EchoLilac, Quaternion.Euler(0f, 45f, 14f));
                    }
                    previous = next;
                }
            }

            private void AddEchoArch(Transform parent, float z, int index)
            {
                string tag = index.ToString();
                const float pylonX = 6.4f;
                const float topY = 7.4f;
                for (int side = -1; side <= 1; side += 2)
                {
                    string st = side < 0 ? "L" : "R";
                    Visual("ArchBase" + st + tag, parent, new Vector3(side * pylonX, 0.45f, z), new Vector3(1.25f, 0.9f, 1.25f), _materials.EchoMauve);
                    Visual("ArchShaft" + st + tag, parent, new Vector3(side * pylonX, topY * 0.5f + 0.2f, z), new Vector3(0.56f, topY - 0.6f, 0.56f), _materials.EchoStone);
                    Visual("ArchShaftGlow" + st + tag, parent, new Vector3(side * (pylonX - 0.3f), topY * 0.5f + 0.2f, z), new Vector3(0.07f, topY - 1.3f, 0.14f), _materials.EchoCyan);
                    Visual("ArchShaftGold" + st + tag, parent, new Vector3(side * pylonX, topY * 0.42f, z - 0.3f), new Vector3(0.16f, 0.5f, 0.06f), _materials.EchoGold);
                    Visual("ArchCap" + st + tag, parent, new Vector3(side * pylonX, topY + 0.15f, z), new Vector3(0.86f, 0.26f, 0.86f), _materials.EchoLilac);
                    Visual("ArchCrystal" + st + tag, parent, new Vector3(side * pylonX, topY + 0.85f, z), new Vector3(0.46f, 0.72f, 0.46f), _materials.EchoCyan, Quaternion.Euler(0f, 45f, 45f));
                    Visual("ArchSpur" + st + tag, parent, new Vector3(side * (pylonX - 0.95f), topY - 0.15f, z), new Vector3(1.6f, 0.2f, 0.34f), _materials.EchoStone, Quaternion.Euler(0f, 0f, side * 18f));
                }

                Visual("ArchBeam" + tag, parent, new Vector3(0f, topY + 0.2f, z), new Vector3(pylonX * 2f + 0.6f, 0.46f, 0.6f), _materials.EchoStone);
                Visual("ArchBeamGlow" + tag, parent, new Vector3(0f, topY - 0.06f, z), new Vector3(pylonX * 2f - 1.2f, 0.08f, 0.14f), _materials.EchoCyan);
                Visual("ArchHangCrystal" + tag, parent, new Vector3(0f, topY - 0.62f, z), new Vector3(0.46f, 0.46f, 0.46f), _materials.EchoGold, Quaternion.Euler(0f, 45f, 45f));
                Visual("ArchHangRod" + tag, parent, new Vector3(0f, topY - 0.2f, z), new Vector3(0.08f, 0.42f, 0.08f), _materials.EchoLilac);
                Visual("ArchHangWingA" + tag, parent, new Vector3(-2.1f, topY - 0.42f, z), new Vector3(0.26f, 0.72f, 0.26f), _materials.EchoLilac, Quaternion.Euler(0f, 0f, 28f));
                Visual("ArchHangWingB" + tag, parent, new Vector3(2.1f, topY - 0.42f, z), new Vector3(0.26f, 0.72f, 0.26f), _materials.EchoLilac, Quaternion.Euler(0f, 0f, -28f));
            }

            private void AddEchoRibbons(Transform parent, System.Random rng)
            {
                // Energy filaments stay above the Echo-side skyline, not across the runner's road.
                int segments = 4;
                float segLength = _length / segments;
                for (int i = 0; i < segments; i++)
                {
                    string tag = "R" + i;
                    float z0 = i * segLength + 4f;
                    float z1 = (i + 1) * segLength - 4f;
                    float x = Next(rng, 9.8f, 12.2f);
                    float y0 = Next(rng, 7.2f, 9.6f);
                    float y1 = Next(rng, 7.2f, 9.6f);
                    Material ribbon = i % 2 == 0 ? _materials.EchoCyan : _materials.EchoGold;
                    BuilderUtil.CreateBeam("EchoRibbon" + tag, parent,
                        new Vector3(x, y0, z0), new Vector3(x + Next(rng, -0.8f, 0.8f), y1, z1),
                        0.075f, ribbon, false, 0.45f);
                    Visual("RibbonNode" + tag, parent, new Vector3(x, y0, z0),
                        new Vector3(0.26f, 0.26f, 0.26f), _materials.EchoGold, Quaternion.Euler(0f, 45f, 45f));
                }
            }

            private void AddEchoMonoliths(Transform parent, System.Random rng)
            {
                float z = 24f + Next(rng, 0f, 14f);
                int index = 0;
                while (z < _length - 12f)
                {
                    string tag = "R" + index;
                    float x = Next(rng, 16.5f, 20.5f);
                    float height = Next(rng, 7f, 12f);
                    float tilt = Next(rng, -6f, 6f);
                    Visual("Monolith" + tag, parent, new Vector3(x, height * 0.5f + 1f, z),
                        new Vector3(1.15f, height, 1.15f), _materials.EchoStone,
                        Quaternion.Euler(0f, Next(rng, -20f, 20f), tilt));
                    Visual("MonolithRune" + tag, parent, new Vector3(x - 0.62f, height * 0.55f + 1f, z),
                        new Vector3(0.1f, height * 0.6f, 0.28f), _materials.EchoCyan, Quaternion.Euler(0f, 0f, tilt));
                    Visual("MonolithCap" + tag, parent, new Vector3(x, height + 1.5f, z),
                        new Vector3(0.7f, 0.5f, 0.7f), _materials.EchoLilac, Quaternion.Euler(0f, 45f, 45f));
                    z += Next(rng, 38f, 54f);
                    index++;
                }
            }

            private void AddEchoDebris(Transform parent, System.Random rng)
            {
                // Sparse crystal fragments; keep the open portal and citadel silhouettes readable.
                int count = Mathf.Max(3, Mathf.RoundToInt(_length / 36f));
                for (int i = 0; i < count; i++)
                {
                    float x = Next(rng, 7.2f, 13.5f);
                    float y = Next(rng, 3.4f, 8.5f);
                    float z = 4f + (i + Next(rng, 0.4f, 0.9f)) * (_length - 8f) / count;
                    float size = Next(rng, 0.24f, 0.48f);
                    Material mat = i % 3 == 0 ? _materials.EchoGold : _materials.EchoLilac;
                    Visual("DebrisR" + i, parent, new Vector3(x, y, z), new Vector3(size, size, size), mat,
                        Quaternion.Euler(Next(rng, 0f, 90f), Next(rng, 0f, 90f), 45f));
                }
            }

            // ---------------------------------------------------------- authored features

            /// <summary>Hazard stop bars at both lips of an open gap (visual only).</summary>
            public void GapWarning(float gapStart, float gapEnd)
            {
                Transform geo = Geometry;
                Visual("GapWarningBefore", geo, new Vector3(0f, 0.031f, gapStart - 0.28f), new Vector3(7.0f, 0.035f, 0.34f), _materials.HazardAmber);
                Visual("GapWarningAfter", geo, new Vector3(0f, 0.031f, gapEnd + 0.28f), new Vector3(7.0f, 0.035f, 0.34f), _materials.HazardAmber);
                for (int lane = -2; lane <= 2; lane += 2)
                {
                    float lx = lane * 1f;
                    Visual("GapStopA" + lane, geo, new Vector3(lx, 0.033f, gapStart - 0.72f), new Vector3(1.1f, 0.035f, 0.16f), _materials.HazardOrange);
                    Visual("GapStopB" + lane, geo, new Vector3(lx, 0.033f, gapEnd + 0.72f), new Vector3(1.1f, 0.035f, 0.16f), _materials.HazardOrange);
                }
            }

            /// <summary>Echo-only light columns and floating crystals rising out of the abyss beside a gap.</summary>
            public void EchoChasm(float gapStart, float gapEnd)
            {
                Transform group = CreateDimensionGroup("EchoChasm", DimensionMask.Echo);
                var rng = new System.Random(_seed * 17 + 3);
                float centerZ = (gapStart + gapEnd) * 0.5f;
                float span = gapEnd - gapStart;
                for (int side = -1; side <= 1; side += 2)
                {
                    for (int i = 0; i < 3; i++)
                    {
                        string tag = (side < 0 ? "L" : "R") + i;
                        float x = side * Next(rng, 7.8f, 11.5f);
                        float z = centerZ + (i - 1) * span * 0.28f + Next(rng, -1.2f, 1.2f);
                        float top = Next(rng, 0.2f, 1.6f);
                        float bottom = -9f;
                        float h = top - bottom;
                        Visual("ChasmColumn" + tag, group, new Vector3(x, top - h * 0.5f, z), new Vector3(0.42f, h, 0.42f), _materials.EchoCyan);
                        Visual("ChasmShard" + tag, group, new Vector3(x - side * 0.5f, top + 0.8f, z), new Vector3(0.5f, 1.3f, 0.5f), _materials.EchoLilac, Quaternion.Euler(Next(rng, -16f, 16f), Next(rng, 0f, 90f), Next(rng, -16f, 16f)));
                        Visual("ChasmShardTip" + tag, group, new Vector3(x - side * 0.5f, top + 1.65f, z), new Vector3(0.24f, 0.24f, 0.24f), _materials.EchoGold, Quaternion.Euler(0f, 45f, 45f));
                    }
                }

                // Floating stepping stones far below the trail line (never on the running level).
                for (int i = 0; i < 4; i++)
                {
                    float x = (i % 2 == 0 ? -1 : 1) * Next(rng, 5.2f, 8.5f);
                    float z = gapStart + (i + 0.5f) * span / 4f;
                    Visual("ChasmStone" + i, group, new Vector3(x, Next(rng, -5.5f, -3.2f), z), new Vector3(Next(rng, 2f, 3.4f), 0.4f, Next(rng, 1.8f, 3f)), _materials.EchoMauve, Quaternion.Euler(0f, Next(rng, -20f, 20f), 4f));
                }
            }

            /// <summary>Echo-only ceremonial pylons flanking the finish line.</summary>
            public void EchoShrine(float z)
            {
                Transform group = CreateDimensionGroup("EchoShrine", DimensionMask.Echo);
                for (int side = -1; side <= 1; side += 2)
                {
                    string tag = side < 0 ? "L" : "R";
                    float x = side * 5.9f;
                    Visual("ShrineBase" + tag, group, new Vector3(x, 0.55f, z), new Vector3(1.5f, 1.1f, 1.6f), _materials.EchoMauve);
                    Visual("ShrineShaft" + tag, group, new Vector3(x, 3.6f, z), new Vector3(0.7f, 5.4f, 0.7f), _materials.EchoStone);
                    Visual("ShrineGlow" + tag, group, new Vector3(x - side * 0.37f, 3.6f, z), new Vector3(0.08f, 4.8f, 0.2f), _materials.EchoGold);
                    Visual("ShrineGlowBack" + tag, group, new Vector3(x, 3.6f, z + 0.37f), new Vector3(0.2f, 4.8f, 0.08f), _materials.EchoCyan);
                    Visual("ShrineCap" + tag, group, new Vector3(x, 6.5f, z), new Vector3(1.25f, 0.36f, 1.25f), _materials.EchoLilac);
                    Visual("ShrineCrystal" + tag, group, new Vector3(x, 7.3f, z), new Vector3(0.62f, 1.0f, 0.62f), _materials.EchoGold, Quaternion.Euler(0f, 45f, 45f));
                    Visual("ShrineWingA" + tag, group, new Vector3(x - side * 0.95f, 5.8f, z), new Vector3(1.5f, 0.22f, 0.4f), _materials.EchoLilac, Quaternion.Euler(0f, 0f, -side * 24f));
                    Visual("ShrineWingB" + tag, group, new Vector3(x - side * 0.8f, 4.9f, z), new Vector3(1.1f, 0.18f, 0.34f), _materials.EchoCyan, Quaternion.Euler(0f, 0f, -side * 16f));
                }

                Visual("ShrineBanner", group, new Vector3(0f, 0.04f, z - 0.9f), new Vector3(9.2f, 0.04f, 0.22f), _materials.EchoGold);
                Visual("ShrineBannerBack", group, new Vector3(0f, 0.04f, z + 0.9f), new Vector3(9.2f, 0.04f, 0.22f), _materials.EchoGold);
            }

            public void ShardLine(float x, float y, float zStart, float zEnd, float step)
            {
                for (float z = zStart; z <= zEnd + 0.001f; z += step)
                {
                    BuilderPrefabs.CreateShard(Gameplay, _materials, x, y, z);
                }
            }

            /// <summary>Non-colliding side beacons that underline a "SHIFT now" region between two z positions.</summary>
            public void RegionBeacon(float zStart, float zEnd, Material material)
            {
                float length = Mathf.Max(0.5f, zEnd - zStart);
                float center = (zStart + zEnd) * 0.5f;
                Transform geo = Geometry;
                Visual("RegionEdgeL", geo, new Vector3(-3.55f, 0.06f, center), new Vector3(0.1f, 0.05f, length), material);
                Visual("RegionEdgeR", geo, new Vector3(3.55f, 0.06f, center), new Vector3(0.1f, 0.05f, length), material);
                Visual("RegionEdgeCoreL", geo, new Vector3(-3.55f, 0.09f, center), new Vector3(0.035f, 0.03f, length - 0.2f), _materials.ShardCore);
                Visual("RegionEdgeCoreR", geo, new Vector3(3.55f, 0.09f, center), new Vector3(0.035f, 0.03f, length - 0.2f), _materials.ShardCore);

                // Forward chevrons along both edges.
                int steps = Mathf.Max(1, Mathf.FloorToInt(length / 3f));
                for (int i = 0; i < steps; i++)
                {
                    float z = zStart + (i + 0.5f) * length / steps;
                    CreateChevron(geo, "RegionArrowL" + i, new Vector3(-3.55f, 0.045f, z), 0.44f, 0.3f, 0.055f, material);
                    CreateChevron(geo, "RegionArrowR" + i, new Vector3(3.55f, 0.045f, z), 0.44f, 0.3f, 0.055f, material);
                }

                // Start/end pylons outside the curbs with tall signal beacons.
                for (int end = 0; end <= 1; end++)
                {
                    float pz = end == 0 ? zStart : zEnd;
                    for (int side = -1; side <= 1; side += 2)
                    {
                        string tag = (end == 0 ? "In" : "Out") + (side < 0 ? "L" : "R");
                        float px = side * 4.42f;
                        Visual("RegionPylonBase" + tag, geo, new Vector3(px, 0.42f, pz), new Vector3(0.34f, 0.64f, 0.34f), _materials.RealitySteel);
                        Visual("RegionPylon" + tag, geo, new Vector3(px, 1.72f, pz), new Vector3(0.15f, 2.0f, 0.15f), material);
                        Visual("RegionPylonCore" + tag, geo, new Vector3(px - side * 0.085f, 1.72f, pz), new Vector3(0.04f, 1.7f, 0.06f), _materials.ShardCore);
                        Visual("RegionPylonCap" + tag, geo, new Vector3(px, 2.78f, pz), new Vector3(0.3f, 0.12f, 0.3f), _materials.RealitySteel);
                        Visual("RegionPylonCrystal" + tag, geo, new Vector3(px, 3.12f, pz), new Vector3(0.3f, 0.3f, 0.3f), material, Quaternion.Euler(0f, 45f, 45f));
                    }
                }
            }

            public TrackSegment Save()
            {
                string definitionPath = $"{DefinitionsDir}/Segment_{_id}.asset";
                _definition = AssetDatabase.LoadAssetAtPath<SegmentDefinition>(definitionPath);
                if (_definition == null)
                {
                    _definition = ScriptableObject.CreateInstance<SegmentDefinition>();
                    AssetDatabase.CreateAsset(_definition, definitionPath);
                }

                BuilderUtil.Set(_definition, "segmentId", _id);
                BuilderUtil.Set(_definition, "displayName", _displayName);
                BuilderUtil.Set(_definition, "hint", _hintText);
                BuilderUtil.Set(_definition, "length", _length);
                BuilderUtil.Set(_definition, "entryType", (int)TrackConnectionType.Straight);
                BuilderUtil.Set(_definition, "exitType", (int)TrackConnectionType.Straight);
                BuilderUtil.Set(_definition, "allowedDimensions", (int)_allowed);
                BuilderUtil.SetBool(_definition, "allowShift", _allowShift);
                BuilderUtil.Set(_definition, "tags", (int)_tags);
                BuilderUtil.SetBool(_definition, "hasParkourModule", _hasParkour);
                BuilderUtil.SetBool(_definition, "hasEchoTrail", _hasEchoTrail);
                BuilderUtil.Set(_definition, "difficulty", _difficulty);
                EditorUtility.SetDirty(_definition);

                var errors = new List<string>();
                _definition.Validate(errors);
                if (errors.Count > 0)
                {
                    throw new InvalidOperationException($"Segment '{_id}' definition is invalid: {string.Join("; ", errors)}");
                }

                var trackSegment = Root.AddComponent<TrackSegment>();
                BuilderUtil.Set(trackSegment, "definition", _definition);

                string prefabPath = $"{ProjectBuilder.SegmentsDir}/Segment_{_id}.prefab";
                GameObject prefab = PrefabUtility.SaveAsPrefabAsset(Root, prefabPath);
                Object.DestroyImmediate(Root);
                if (prefab == null)
                {
                    throw new InvalidOperationException("Failed to save segment prefab " + prefabPath);
                }

                TrackSegment component = prefab.GetComponent<TrackSegment>();
                if (component == null)
                {
                    throw new InvalidOperationException("Segment prefab has no TrackSegment: " + prefabPath);
                }

                return component;
            }

            private static float Next(System.Random rng, float min, float max)
            {
                return min + (float)rng.NextDouble() * (max - min);
            }
        }
    }
}
