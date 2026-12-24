using ShiftRun.Core;
using UnityEngine;
using UnityEngine.Rendering;

namespace ShiftRun.Dimensions
{
    /// <summary>Blends ambient light, fog, camera background and key light between Reality and Echo themes.</summary>
    [DisallowMultipleComponent]
    public sealed class WorldThemeController : MonoBehaviour
    {
        [SerializeField] private DimensionController dimensionController;
        [SerializeField] private DimensionConfig dimensionConfig;
        [SerializeField] private Camera targetCamera;
        [SerializeField] private Light keyLight;

        private WorldTheme _current;
        private WorldTheme _from;
        private WorldTheme _to;
        private float _transitionT = 1f;
        private float _duration = 0.35f;

        private void Start()
        {
            if (dimensionController == null || dimensionConfig == null)
            {
                return;
            }

            _current = _from = _to = dimensionConfig.GetTheme(dimensionController.CurrentDimension);
            _transitionT = 1f;
            Apply(_current);
            dimensionController.DimensionChanged += HandleDimensionChanged;
        }

        private void OnDestroy()
        {
            if (dimensionController != null)
            {
                dimensionController.DimensionChanged -= HandleDimensionChanged;
            }
        }

        private void HandleDimensionChanged(DimensionId previous, DimensionId current)
        {
            if (dimensionConfig == null)
            {
                return;
            }

            _from = _current;
            _to = dimensionConfig.GetTheme(current);
            _duration = Mathf.Max(0.0001f, dimensionConfig.TransitionDuration);
            _transitionT = 0f;
        }

        private void Update()
        {
            if (_transitionT >= 1f)
            {
                return;
            }

            _transitionT = Mathf.Min(1f, _transitionT + Time.unscaledDeltaTime / _duration);
            float t = _transitionT * _transitionT * (3f - 2f * _transitionT);
            _current = new WorldTheme
            {
                ambient = Color.Lerp(_from.ambient, _to.ambient, t),
                fog = Color.Lerp(_from.fog, _to.fog, t),
                background = Color.Lerp(_from.background, _to.background, t),
                keyLight = Color.Lerp(_from.keyLight, _to.keyLight, t),
                keyLightIntensity = Mathf.Lerp(_from.keyLightIntensity, _to.keyLightIntensity, t)
            };
            Apply(_current);
        }

        private void Apply(WorldTheme theme)
        {
            RenderSettings.ambientMode = AmbientMode.Flat;
            RenderSettings.ambientLight = theme.ambient;
            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.ExponentialSquared;
            RenderSettings.fogColor = theme.fog;

            if (targetCamera != null)
            {
                targetCamera.backgroundColor = theme.background;
            }

            if (keyLight != null)
            {
                keyLight.color = theme.keyLight;
                keyLight.intensity = theme.keyLightIntensity;
            }
        }
    }
}
