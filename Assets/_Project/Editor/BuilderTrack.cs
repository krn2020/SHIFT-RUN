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
            draft.RegionBeacon(52f, 64f, m.NeonAmber);
            BuilderPrefabs.CreateDimensionBarrier(g, m, 66f, DimensionId.Reality);

            draft.ShardLine(LaneC, ShardY, 72f, 78f, 2f);

            BuilderPrefabs.CreateLowHurdle(g, m, LaneC, 86f);
            BuilderPrefabs.CreateShard(g, m, LaneC, JumpShardY, 86f);

            BuilderPrefabs.CreateOverheadBeam(g, m, LaneC, 98f);
            BuilderPrefabs.CreateShard(g, m, LaneC, SlideShardY, 99.6f);

            // SHIFT back to Reality: timing arch (z 115..121) followed by the Echo-only barrier.
            BuilderPrefabs.CreateGate(g, m, 118f, 6f);
            draft.RegionBeacon(122f, 134f, m.NeonViolet);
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
            BuilderUtil.CreateSolid(PrimitiveType.Cube, "BalanceBeam", geo, new Vector3(0f, -0.25f, 46f), new Vector3(2.6f, 0.5f, 60f), m.TrackConcrete);
            BuilderUtil.CreateVisual(PrimitiveType.Cube, "BeamEdgeL", geo, new Vector3(-1.31f, 0.03f, 46f), new Vector3(0.06f, 0.06f, 60f), m.NeonAmber);
            BuilderUtil.CreateVisual(PrimitiveType.Cube, "BeamEdgeR", geo, new Vector3(1.31f, 0.03f, 46f), new Vector3(0.06f, 0.06f, 60f), m.NeonAmber);
            for (float z = 20f; z <= 74f; z += 9f)
            {
                BuilderUtil.CreateVisual(PrimitiveType.Cube, "BeamRib", geo, new Vector3(0f, -0.52f, z), new Vector3(2.9f, 0.12f, 0.4f), m.BuildingDark);
            }

            BuilderUtil.CreateVisual(PrimitiveType.Cube, "EntryMarkerL", geo, new Vector3(-3.3f, 0.6f, 16f), new Vector3(0.18f, 1.2f, 0.18f), m.NeonAmber);
            BuilderUtil.CreateVisual(PrimitiveType.Cube, "EntryMarkerR", geo, new Vector3(3.3f, 0.6f, 16f), new Vector3(0.18f, 1.2f, 0.18f), m.NeonAmber);
            BuilderUtil.CreateVisual(PrimitiveType.Cube, "ExitMarkerL", geo, new Vector3(-3.3f, 0.6f, 76f), new Vector3(0.18f, 1.2f, 0.18f), m.NeonCyan);
            BuilderUtil.CreateVisual(PrimitiveType.Cube, "ExitMarkerR", geo, new Vector3(3.3f, 0.6f, 76f), new Vector3(0.18f, 1.2f, 0.18f), m.NeonCyan);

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
                BuilderUtil.CreateSolid(PrimitiveType.Cube, $"Slab_{zStart:0}_{zEnd:0}", Geometry,
                    new Vector3(0f, -0.25f, center), new Vector3(TrackWidth, 0.5f, len), _materials.TrackConcrete);

                BuilderUtil.CreateVisual(PrimitiveType.Cube, "CurbL", Geometry, new Vector3(-4.02f, 0.3f, center), new Vector3(0.5f, 0.8f, len), _materials.BuildingDark);
                BuilderUtil.CreateVisual(PrimitiveType.Cube, "CurbR", Geometry, new Vector3(4.02f, 0.3f, center), new Vector3(0.5f, 0.8f, len), _materials.BuildingDark);
                BuilderUtil.CreateVisual(PrimitiveType.Cube, "CurbGlowL", Geometry, new Vector3(-3.75f, 0.72f, center), new Vector3(0.07f, 0.05f, len), _materials.TrackEdge);
                BuilderUtil.CreateVisual(PrimitiveType.Cube, "CurbGlowR", Geometry, new Vector3(3.75f, 0.72f, center), new Vector3(0.07f, 0.05f, len), _materials.TrackEdge);

                BuilderUtil.CreateVisual(PrimitiveType.Cube, "LaneLineL", Geometry, new Vector3(-1f, 0.015f, center), new Vector3(0.07f, 0.03f, len - 0.4f), _materials.TrackEdge);
                BuilderUtil.CreateVisual(PrimitiveType.Cube, "LaneLineR", Geometry, new Vector3(1f, 0.015f, center), new Vector3(0.07f, 0.03f, len - 0.4f), _materials.TrackEdge);
            }

            public void Backdrop()
            {
                if (_backdropBuilt)
                {
                    return;
                }

                _backdropBuilt = true;
                var rng = new System.Random(_seed);
                for (int side = -1; side <= 1; side += 2)
                {
                    float z = -3f + Next(rng, 0f, 4f);
                    while (z < _length + 6f)
                    {
                        float depth = Next(rng, 8f, 13f);
                        float width = Next(rng, 4.5f, 7.5f);
                        float height = Next(rng, 8f, 24f);
                        float centerZ = z + depth * 0.5f;
                        float innerX = Next(rng, 8.2f, 11.6f);
                        float centerX = side * (innerX + width * 0.5f);
                        Material body = rng.NextDouble() < 0.5 ? _materials.BuildingDark : _materials.BuildingMid;

                        BuilderUtil.CreateVisual(PrimitiveType.Cube, "Tower", BackdropRoot,
                            new Vector3(centerX, height * 0.5f, centerZ), new Vector3(width, height, depth), body);

                        float capHeight = Next(rng, 0.6f, 1.8f);
                        BuilderUtil.CreateVisual(PrimitiveType.Cube, "RoofUnit", BackdropRoot,
                            new Vector3(centerX + side * 0.4f, height + capHeight * 0.5f, centerZ),
                            new Vector3(width * 0.58f, capHeight, depth * 0.58f), _materials.BuildingDark);

                        float faceX = centerX - side * (width * 0.5f + 0.05f);
                        Material windowMaterial = rng.NextDouble() < 0.45
                            ? _materials.WindowWarm
                            : (rng.NextDouble() < 0.5 ? _materials.NeonCyan : _materials.NeonViolet);
                        int columns = 1 + rng.Next(3);
                        for (int c = 0; c < columns; c++)
                        {
                            float columnZ = centerZ + Next(rng, -depth * 0.32f, depth * 0.32f);
                            float columnHeight = height * Next(rng, 0.25f, 0.62f);
                            float columnY = Next(rng, height * 0.25f, height * 0.62f);
                            BuilderUtil.CreateVisual(PrimitiveType.Cube, "WindowBand", BackdropRoot,
                                new Vector3(faceX, columnY, columnZ), new Vector3(0.08f, columnHeight, Next(rng, 0.4f, 0.9f)), windowMaterial);
                        }

                        Material signMaterial = rng.NextDouble() < 0.4
                            ? _materials.NeonMagenta
                            : (rng.NextDouble() < 0.5 ? _materials.NeonCyan : _materials.NeonAmber);
                        BuilderUtil.CreateVisual(PrimitiveType.Cube, "NeonSign", BackdropRoot,
                            new Vector3(faceX - side * 0.06f, height * Next(rng, 0.62f, 0.86f), centerZ + Next(rng, -depth * 0.25f, depth * 0.25f)),
                            new Vector3(0.14f, Next(rng, 2.2f, 4.6f), Next(rng, 0.4f, 0.8f)), signMaterial);

                        z += depth + Next(rng, 1.0f, 3.6f);
                    }
                }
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
                BuilderUtil.CreateVisual(PrimitiveType.Cube, "RegionEdgeL", Geometry, new Vector3(-3.55f, 0.06f, center), new Vector3(0.1f, 0.05f, length), material);
                BuilderUtil.CreateVisual(PrimitiveType.Cube, "RegionEdgeR", Geometry, new Vector3(3.55f, 0.06f, center), new Vector3(0.1f, 0.05f, length), material);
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
