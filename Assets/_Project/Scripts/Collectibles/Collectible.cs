using ShiftRun.Core;
using ShiftRun.Player;
using UnityEngine;

namespace ShiftRun.Collectibles
{
    /// <summary>Echo Shard pickup: grants score once, plays a small effect and hides itself.</summary>
    [DisallowMultipleComponent]
    public sealed class Collectible : MonoBehaviour
    {
        [SerializeField] private int value = 1;
        [SerializeField] private Transform visual;
        [SerializeField] private float spinSpeed = 140f;
        [SerializeField] private float bobAmplitude = 0.12f;
        [SerializeField] private float bobSpeed = 3f;

        private bool _collected;
        private Vector3 _visualBaseLocalPosition;
        private bool _visualCached;

        public int Value => value;
        public bool IsCollected => _collected;

        private void Awake()
        {
            if (visual != null)
            {
                _visualBaseLocalPosition = visual.localPosition;
                _visualCached = true;
            }
        }

        private void Update()
        {
            if (visual == null || _collected)
            {
                return;
            }

            visual.Rotate(0f, spinSpeed * Time.deltaTime, 0f, Space.World);
            if (_visualCached && bobAmplitude > 0f)
            {
                Vector3 position = _visualBaseLocalPosition;
                position.y += Mathf.Sin(Time.time * bobSpeed) * bobAmplitude;
                visual.localPosition = position;
            }
        }

        private void OnTriggerEnter(Collider other)
        {
            if (_collected)
            {
                return;
            }

            if (other.GetComponent<RunnerController>() == null)
            {
                return;
            }

            _collected = true;
            GameEvents.RaiseCollectibleCollected(value);
            if (GameServices.Instance != null)
            {
                GameServices.Instance.Audio.PlaySfx(SfxId.Collect);
            }

            gameObject.SetActive(false);
        }
    }
}
