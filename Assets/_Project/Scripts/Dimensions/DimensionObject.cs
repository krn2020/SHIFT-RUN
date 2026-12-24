using ShiftRun.Core;
using UnityEngine;

namespace ShiftRun.Dimensions
{
    /// <summary>
    /// Enables/disables renderers, lights and colliders of this object depending on the active
    /// dimension. Registers itself so <see cref="DimensionController"/> can validate safe shifts.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class DimensionObject : MonoBehaviour, IDimensionObject
    {
        [SerializeField] private DimensionMask activeIn = DimensionMask.Reality;

        private Renderer[] _renderers;
        private Collider[] _colliders;
        private BoxCollider[] _boxes;
        private Light[] _lights;
        private bool _cached;
        private bool _appliedOnce;
        private bool _currentlyActive;

        public DimensionMask ActiveIn => activeIn;
        public bool CurrentlyActive => _currentlyActive;

        private void Awake()
        {
            Cache();
        }

        private void OnEnable()
        {
            DimensionObjectRegistry.Register(this);
            DimensionId current = DimensionController.Instance != null
                ? DimensionController.Instance.CurrentDimension
                : DimensionId.Reality;
            _appliedOnce = false;
            ApplyDimension(current);
        }

        private void OnDisable()
        {
            DimensionObjectRegistry.Unregister(this);
        }

        public bool IsActiveIn(DimensionId dimension)
        {
            return activeIn.Contains(dimension);
        }

        public void ApplyDimension(DimensionId activeDimension)
        {
            if (!_cached)
            {
                Cache();
            }

            bool shouldBeActive = activeIn.Contains(activeDimension);
            if (_appliedOnce && shouldBeActive == _currentlyActive)
            {
                return;
            }

            _appliedOnce = true;
            _currentlyActive = shouldBeActive;

            for (int i = 0; i < _renderers.Length; i++)
            {
                if (_renderers[i] != null)
                {
                    _renderers[i].enabled = shouldBeActive;
                }
            }

            for (int i = 0; i < _colliders.Length; i++)
            {
                if (_colliders[i] != null)
                {
                    _colliders[i].enabled = shouldBeActive;
                }
            }

            for (int i = 0; i < _lights.Length; i++)
            {
                if (_lights[i] != null)
                {
                    _lights[i].enabled = shouldBeActive;
                }
            }
        }

        /// <summary>
        /// World-space AABB overlap test used by the safe-shift check. Works even while colliders are
        /// disabled because boxes are computed from cached BoxCollider definitions.
        /// </summary>
        public bool Overlaps(Bounds otherBounds)
        {
            if (!_cached)
            {
                Cache();
            }

            for (int i = 0; i < _boxes.Length; i++)
            {
                BoxCollider box = _boxes[i];
                if (box == null)
                {
                    continue;
                }

                Vector3 lossy = box.transform.lossyScale;
                Vector3 worldCenter = box.transform.TransformPoint(box.center);
                Vector3 worldSize = new Vector3(
                    Mathf.Abs(box.size.x * lossy.x),
                    Mathf.Abs(box.size.y * lossy.y),
                    Mathf.Abs(box.size.z * lossy.z));
                Bounds bounds = new Bounds(worldCenter, worldSize);
                bounds.Expand(-0.08f);
                if (bounds.Intersects(otherBounds))
                {
                    return true;
                }
            }

            return false;
        }

        private void Cache()
        {
            _renderers = GetComponentsInChildren<Renderer>(true);
            _colliders = GetComponentsInChildren<Collider>(true);
            _boxes = GetComponentsInChildren<BoxCollider>(true);
            _lights = GetComponentsInChildren<Light>(true);
            _cached = true;
        }
    }
}
