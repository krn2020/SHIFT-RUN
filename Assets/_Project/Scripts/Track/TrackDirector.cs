using System;
using System.Collections.Generic;
using ShiftRun.Player;
using UnityEngine;

namespace ShiftRun.Track
{
    /// <summary>
    /// Instantiates the authored segment sequence end-to-end at scene start, tracks which segment
    /// the runner is currently in and raises <see cref="SegmentEntered"/>.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class TrackDirector : MonoBehaviour
    {
        public static TrackDirector Instance { get; private set; }

        [SerializeField] private TrackSequence sequence;
        [SerializeField] private Transform trackRoot;
        [SerializeField] private RunnerController runner;

        private readonly List<TrackSegment> _spawned = new List<TrackSegment>(8);
        private float _totalLength;
        private int _currentIndex = -1;

        public IReadOnlyList<TrackSegment> Segments => _spawned;
        public float TotalLength => _totalLength;
        public float PlayerZ { get; private set; }
        public int CurrentSegmentIndex => _currentIndex;
        public TrackSegment CurrentSegment =>
            _currentIndex >= 0 && _currentIndex < _spawned.Count ? _spawned[_currentIndex] : null;

        public event Action<TrackSegment, int> SegmentEntered;

        private void Awake()
        {
            Instance = this;
            BuildTrack();
        }

        private void Start()
        {
            if (runner != null)
            {
                PlayerZ = runner.transform.position.z;
            }

            _currentIndex = ResolveIndex(PlayerZ);
            if (CurrentSegment != null)
            {
                SegmentEntered?.Invoke(CurrentSegment, _currentIndex);
            }
        }

        private void OnDestroy()
        {
            if (Instance == this)
            {
                Instance = null;
            }
        }

        private void Update()
        {
            if (runner == null || _spawned.Count == 0)
            {
                return;
            }

            PlayerZ = runner.transform.position.z;
            int index = ResolveIndex(PlayerZ);
            if (index == _currentIndex)
            {
                return;
            }

            _currentIndex = index;
            SegmentEntered?.Invoke(CurrentSegment, _currentIndex);
        }

        public void BuildTrack()
        {
            _spawned.Clear();
            _totalLength = 0f;
            _currentIndex = -1;

            if (sequence == null)
            {
                Debug.LogError($"[TrackDirector] '{name}' has no TrackSequence assigned.", this);
                return;
            }

            Transform parent = trackRoot != null ? trackRoot : transform;
            float cursorZ = 0f;
            IReadOnlyList<TrackSegment> prefabs = sequence.Segments;
            for (int i = 0; i < prefabs.Count; i++)
            {
                TrackSegment prefab = prefabs[i];
                if (prefab == null)
                {
                    continue;
                }

                TrackSegment instance = Instantiate(prefab, parent);
                instance.name = $"{prefab.name}_{i:00}";
                instance.transform.localPosition = new Vector3(0f, 0f, cursorZ);
                instance.transform.localRotation = Quaternion.identity;
                _spawned.Add(instance);
                cursorZ += Mathf.Max(0f, instance.Length);
            }

            _totalLength = cursorZ;
            if (_spawned.Count == 0)
            {
                Debug.LogError("[TrackDirector] TrackSequence produced no segments.", this);
            }
        }

        private int ResolveIndex(float z)
        {
            float cursor = 0f;
            for (int i = 0; i < _spawned.Count; i++)
            {
                float length = Mathf.Max(0f, _spawned[i].Length);
                if (z < cursor + length)
                {
                    return i;
                }

                cursor += length;
            }

            return _spawned.Count - 1;
        }
    }
}
