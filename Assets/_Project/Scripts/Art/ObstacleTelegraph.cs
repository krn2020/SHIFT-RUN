using ShiftRun.Core;
using ShiftRun.Player;
using UnityEngine;

namespace ShiftRun.Art
{
    /// <summary>
    /// Readability telegraph for an obstacle: floor markers and accent lamps stay dim at rest and
    /// ramp up with a pulse once the runner is roughly 1.2–1.6 s away (distance = speed * lead).
    /// Purely visual; no gameplay or collision state is changed. Uses MaterialPropertyBlock only.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class ObstacleTelegraph : MonoBehaviour
    {
        private static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");
        private static readonly int EmissionColorId = Shader.PropertyToID("_EmissionColor");

        [SerializeField] private ArtConfig artConfig;
        [SerializeField] private Renderer[] pulseRenderers;
        [SerializeField] private Transform pulseRoot;
        [SerializeField] private Color idleColor = new Color(0.95f, 0.73f, 0.29f, 1f);
        [SerializeField] private Color alertColor = new Color(0.95f, 0.42f, 0.2f, 1f);
        [SerializeField] private float maxPulseScale = 0.08f;

        private MaterialPropertyBlock _block;
        private Vector3 _pulseBaseScale = Vector3.one;
        private float _level;
        private bool _cachedScale;

        /// <summary>Current alert blend 0..1 (useful for tests/diagnostics).</summary>
        public float AlertLevel => _level;

        /// <summary>
        /// Pure evaluation of the alert blend for a runner approaching from behind.
        /// <paramref name="deltaZ"/> is obstacle Z minus runner Z (positive = ahead).
        /// </summary>
        public static float ComputeAlertLevel(float deltaZ, float speed, ArtConfig config)
        {
            if (config == null)
            {
                return 0f;
            }

            float lead = config.ResolveTelegraphLead();
            float approachDistance = Mathf.Max(0.5f, Mathf.Max(1f, speed) * lead);
            if (deltaZ < -0.5f || deltaZ > approachDistance + 1.5f)
            {
                return 0f;
            }

            float raw = 1f - Mathf.Clamp01((deltaZ - 0.5f) / approachDistance);
            return raw * raw * (3f - 2f * raw);
        }

        private void Awake()
        {
            CachePulseRootScale();
            _block = new MaterialPropertyBlock();
        }

        private void CachePulseRootScale()
        {
            if (_cachedScale || pulseRoot == null)
            {
                return;
            }

            _pulseBaseScale = pulseRoot.localScale;
            _cachedScale = true;
        }

        private void Update()
        {
            if (artConfig == null)
            {
                return;
            }

            float target = 0f;
            RunnerController runner = RunnerController.Instance;
            bool running = runner != null && runner.IsAlive &&
                           (GameFlow.Instance == null || GameFlow.Instance.State == GameState.Running);
            if (running)
            {
                float deltaZ = transform.position.z - runner.transform.position.z;
                target = ComputeAlertLevel(deltaZ, runner.CurrentSpeed, artConfig);
            }

            float dt = Time.deltaTime;
            if (dt > 0f)
            {
                _level = Mathf.MoveTowards(_level, target, dt * 3.5f);
            }

            float pulse = 0.5f + 0.5f * Mathf.Sin(Time.time * artConfig.TelegraphPulseHz * Mathf.PI * 2f);
            float brightness = Mathf.Lerp(artConfig.TelegraphIdleEmission, artConfig.TelegraphAlertEmission, _level);
            brightness += _level * pulse * artConfig.TelegraphAlertEmission * 0.55f;
            Color color = Color.Lerp(idleColor, alertColor, _level);
            Color emission = color * brightness;
            Color baseColor = Color.Lerp(idleColor * 0.22f, alertColor, _level * 0.85f);

            if (_block == null)
            {
                _block = new MaterialPropertyBlock();
            }

            if (pulseRenderers != null)
            {
                for (int i = 0; i < pulseRenderers.Length; i++)
                {
                    Renderer renderer = pulseRenderers[i];
                    if (renderer == null)
                    {
                        continue;
                    }

                    _block.Clear();
                    _block.SetColor(BaseColorId, baseColor);
                    _block.SetColor(EmissionColorId, emission);
                    renderer.SetPropertyBlock(_block);
                }
            }

            if (pulseRoot != null)
            {
                if (!_cachedScale)
                {
                    CachePulseRootScale();
                }

                float scale = 1f + _level * pulse * maxPulseScale;
                pulseRoot.localScale = _pulseBaseScale * scale;
            }
        }
    }
}
