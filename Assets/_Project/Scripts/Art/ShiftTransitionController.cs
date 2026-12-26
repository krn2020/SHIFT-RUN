using ShiftRun.Core;
using ShiftRun.Dimensions;
using ShiftRun.Player;
using UnityEngine;

namespace ShiftRun.Art
{
    /// <summary>
    /// World-space SHIFT transition spectacle: twin expanding rings around the runner, energy
    /// curtains at the track edges (never covering the central route), a short flash light and a
    /// small pooled particle burst. Scales particle counts/rings with the active quality tier.
    /// Subscribes to DimensionController events; no map/UI overrides.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class ShiftTransitionController : MonoBehaviour
    {
        private static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");

        [SerializeField] private DimensionController dimensionController;
        [SerializeField] private RunnerController runner;
        [SerializeField] private ArtConfig artConfig;

        [Header("Rings")]
        [SerializeField] private LineRenderer ringPrimary;
        [SerializeField] private LineRenderer ringSecondary;

        [Header("Follow rig (track edges)")]
        [SerializeField] private Transform followRig;
        [SerializeField] private Transform curtainLeft;
        [SerializeField] private Transform curtainRight;
        [SerializeField] private Renderer[] curtainRenderers;
        [SerializeField] private ParticleSystem sparks;
        [SerializeField] private Light flashLight;

        [Header("Curtain placement")]
        [Tooltip("Curtain center X. Kept outside the track edge (x = 4.2..7.0 with the 2.8 width) so lanes stay readable.")]
        [SerializeField] private float curtainSideX = 5.6f;
        [SerializeField] private float curtainWidth = 2.8f;
        [SerializeField] private float curtainForwardZ = 3.6f;
        [SerializeField] private float curtainBaseY = 1.9f;

        private MaterialPropertyBlock _block;
        private RingState _ringA;
        private RingState _ringB;
        private float _curtainTime = -1f;
        private float _flashTime = -1f;
        private float _curtainDuration = 0.45f;
        private bool _subscribed;

        private struct RingState
        {
            public float Time;
            public float Duration;
            public float Delay;
            public float StartRadius;
            public float EndRadius;
            public Color Color;
            public bool Active;
        }

        private void Awake()
        {
            _block = new MaterialPropertyBlock();
            PrepareRings();
            SetCurtainsVisible(false);
            if (ringPrimary != null)
            {
                ringPrimary.enabled = false;
            }

            if (ringSecondary != null)
            {
                ringSecondary.enabled = false;
            }

            if (flashLight != null)
            {
                flashLight.enabled = false;
                flashLight.intensity = 0f;
            }
        }

        private void Start()
        {
            if (dimensionController == null)
            {
                dimensionController = DimensionController.Instance;
            }

            if (runner == null)
            {
                runner = RunnerController.Instance;
            }

            if (dimensionController != null)
            {
                dimensionController.DimensionChanged += HandleDimensionChanged;
                _subscribed = true;
            }
        }

        private void OnDestroy()
        {
            if (_subscribed && dimensionController != null)
            {
                dimensionController.DimensionChanged -= HandleDimensionChanged;
            }
        }

        private void PrepareRings()
        {
            PrepareRing(ringPrimary);
            PrepareRing(ringSecondary);
        }

        private static void PrepareRing(LineRenderer ring)
        {
            if (ring == null)
            {
                return;
            }

            const int segments = 40;
            ring.loop = true;
            ring.useWorldSpace = true;
            ring.positionCount = segments;
            ring.widthMultiplier = 0.11f;
            ring.numCornerVertices = 2;
            ring.numCapVertices = 2;
            ring.textureMode = LineTextureMode.Stretch;
            ring.alignment = LineAlignment.View;
            ring.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            ring.receiveShadows = false;
            ring.startColor = Color.white;
            ring.endColor = Color.white;
        }

        private void HandleDimensionChanged(DimensionId previous, DimensionId current)
        {
            if (artConfig == null || runner == null || !runner.IsAlive)
            {
                return;
            }

            bool perfect = dimensionController != null && dimensionController.LastShiftWasPerfect;
            Color ringColor = ResolveTransitionColor(current, perfect);
            float duration = Mathf.Max(0.05f, artConfig.ShiftFlashDuration);
            float boost = perfect ? artConfig.PerfectShiftRingBoost : 1f;
            QualityTier tier = ResolveQualityTier();

            Vector3 origin = new Vector3(runner.transform.position.x, runner.transform.position.y + 1.1f, runner.transform.position.z + 0.2f);

            _ringA = new RingState
            {
                Active = true,
                Time = 0f,
                Delay = 0f,
                Duration = duration,
                StartRadius = artConfig.ShiftRingStartRadius,
                EndRadius = artConfig.ShiftRingEndRadius * boost,
                Color = ringColor
            };

            _ringB = new RingState
            {
                Active = tier != QualityTier.Low,
                Time = 0f,
                Delay = artConfig.ShiftSecondRingDelay,
                Duration = duration * 0.85f,
                StartRadius = artConfig.ShiftRingStartRadius * 0.65f,
                EndRadius = artConfig.ShiftRingEndRadius * 0.82f * boost,
                Color = perfect ? artConfig.CollectibleGold : Color.Lerp(ringColor, Color.white, 0.35f)
            };

            PlaceRing(ringPrimary, origin, _ringA);
            PlaceRing(ringSecondary, origin, _ringB);

            _curtainTime = 0f;
            _curtainDuration = duration;
            _curtainColor = ringColor;
            _curtainIntensity = perfect ? 1.35f : 1f;

            _flashTime = 0f;
            _flashColor = perfect ? artConfig.CollectibleGold : ringColor;
            if (flashLight != null)
            {
                flashLight.transform.position = origin + new Vector3(0f, 0.6f, -1.4f);
                flashLight.enabled = true;
                flashLight.color = _flashColor;
                flashLight.intensity = artConfig.ShiftFlashLightIntensity * (perfect ? 1.3f : 1f);
            }

            EmitSparks(origin, ringColor, perfect, tier);
        }

        private Color _curtainColor;
        private float _curtainIntensity = 1f;
        private Color _flashColor;

        private Color ResolveTransitionColor(DimensionId target, bool perfect)
        {
            if (perfect)
            {
                return artConfig.CollectibleGold;
            }

            return target == DimensionId.Echo ? artConfig.EchoCyan : artConfig.RealityAmber;
        }

        private static QualityTier ResolveQualityTier()
        {
            if (GameServices.Instance != null && GameServices.Instance.Quality != null && GameServices.Instance.Quality.HasApplied)
            {
                return GameServices.Instance.Quality.AppliedTier;
            }

            return QualityTier.High;
        }

        private void EmitSparks(Vector3 origin, Color color, bool perfect, QualityTier tier)
        {
            if (sparks == null || artConfig == null)
            {
                return;
            }

            int count = artConfig.GetParticleCount(tier);
            if (perfect)
            {
                count = Mathf.RoundToInt(count * 1.35f);
            }

            if (count <= 0)
            {
                return;
            }

            sparks.transform.position = origin;
            var main = sparks.main;
            main.startColor = new ParticleSystem.MinMaxGradient(color, Color.Lerp(color, Color.white, 0.6f));
            sparks.Emit(count);
        }

        private void Update()
        {
            if (artConfig == null)
            {
                return;
            }

            float dt = Time.unscaledDeltaTime;

            // Ring centers are captured at trigger time, so only the curtain rig follows the runner.
            if (_curtainTime >= 0f && runner != null)
            {
                FollowRunner(runner.transform.position);
            }

            UpdateRing(ref _ringA, ringPrimary, dt);
            UpdateRing(ref _ringB, ringSecondary, dt);
            UpdateCurtains(dt);
            UpdateFlash(dt);
        }

        private void FollowRunner(Vector3 runnerPos)
        {
            if (followRig == null)
            {
                return;
            }

            // The runner moves forward every frame; curtains ride at the track edges around the runner.
            float targetZ = runnerPos.z;
            Vector3 pos = followRig.position;
            pos.x = 0f;
            pos.y = 0f;
            pos.z = targetZ + curtainForwardZ;
            followRig.position = pos;
        }

        private bool UpdateRing(ref RingState state, LineRenderer ring, float dt)
        {
            if (!state.Active || ring == null)
            {
                return false;
            }

            state.Time += dt;
            float local = state.Time - state.Delay;
            if (local < 0f)
            {
                ring.enabled = false;
                return true;
            }

            float t = Mathf.Clamp01(local / Mathf.Max(0.01f, state.Duration));
            float eased = 1f - (1f - t) * (1f - t);
            float radius = Mathf.Lerp(state.StartRadius, state.EndRadius, eased);
            float alpha = (1f - t) * (1f - t);

            ring.enabled = true;
            Vector3 center = ring.transform.position;
            // Ring center is stored once at trigger time on the transform itself and never moves.
            float ellipseY = 0.82f;
            for (int i = 0; i < ring.positionCount; i++)
            {
                float angle = (i / (float)ring.positionCount) * Mathf.PI * 2f;
                ring.SetPosition(i, new Vector3(center.x + Mathf.Cos(angle) * radius, center.y + Mathf.Sin(angle) * radius * ellipseY, center.z));
            }

            Color color = state.Color * Mathf.Lerp(1.6f, 2.8f, CircleBloom(t));
            color.a = alpha;
            // LineRenderer colors multiply the Sprites/Default material on the ring.
            ring.startColor = color;
            ring.endColor = color;

            if (t >= 1f)
            {
                state.Active = false;
                ring.enabled = false;
            }

            return true;
        }

        private static float CircleBloom(float t)
        {
            return Mathf.Sin(t * Mathf.PI);
        }

        private void PlaceRing(LineRenderer ring, Vector3 origin, RingState state)
        {
            if (ring == null)
            {
                return;
            }

            ring.transform.position = origin;
        }

        private bool UpdateCurtains(float dt)
        {
            if (_curtainTime < 0f)
            {
                return false;
            }

            _curtainTime += dt;
            float t = Mathf.Clamp01(_curtainTime / Mathf.Max(0.01f, _curtainDuration));
            float alpha = Mathf.Sin(t * Mathf.PI);
            float height = Mathf.Max(0.01f, artConfig.ShiftCurtainHeight * Mathf.Lerp(0.35f, 1f, Mathf.Sin(t * Mathf.PI)));

            SetCurtainVisible(true, alpha, height);

            if (t >= 1f)
            {
                _curtainTime = -1f;
                SetCurtainsVisible(false);
                return false;
            }

            return true;
        }

        private void SetCurtainsVisible(bool visible)
        {
            if (!visible)
            {
                SetCurtainVisible(false, 0f, 0f);
            }
        }

        private void SetCurtainVisible(bool visible, float alpha, float height)
        {
            if (curtainLeft != null)
            {
                curtainLeft.gameObject.SetActive(visible);
                if (visible)
                {
                    curtainLeft.localPosition = new Vector3(-curtainSideX, curtainBaseY, 0f);
                    curtainLeft.localScale = new Vector3(curtainWidth, height, 0.02f);
                }
            }

            if (curtainRight != null)
            {
                curtainRight.gameObject.SetActive(visible);
                if (visible)
                {
                    curtainRight.localPosition = new Vector3(curtainSideX, curtainBaseY, 0f);
                    curtainRight.localScale = new Vector3(curtainWidth, height, 0.02f);
                }
            }

            if (!visible || curtainRenderers == null)
            {
                return;
            }

            Color baseColor = _curtainColor * Mathf.Lerp(1.2f, 2.2f, alpha);
            baseColor.a = alpha * 0.55f * _curtainIntensity;
            for (int i = 0; i < curtainRenderers.Length; i++)
            {
                ApplyRendererColor(curtainRenderers[i], baseColor);
            }
        }

        private bool UpdateFlash(float dt)
        {
            if (_flashTime < 0f || flashLight == null)
            {
                return false;
            }

            _flashTime += dt;
            float t = Mathf.Clamp01(_flashTime / Mathf.Max(0.01f, artConfig.ShiftFlashDuration));
            float intensity = Mathf.Sin(t * Mathf.PI) * artConfig.ShiftFlashLightIntensity;
            flashLight.intensity = intensity;
            if (t >= 1f)
            {
                _flashTime = -1f;
                flashLight.intensity = 0f;
                flashLight.enabled = false;
                return false;
            }

            return true;
        }

        private void ApplyRendererColor(Renderer renderer, Color color)
        {
            if (renderer == null)
            {
                return;
            }

            if (_block == null)
            {
                _block = new MaterialPropertyBlock();
            }

            _block.Clear();
            _block.SetColor(BaseColorId, color);
            renderer.SetPropertyBlock(_block);
        }
    }
}
