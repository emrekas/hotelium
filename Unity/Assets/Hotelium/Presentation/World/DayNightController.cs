using System.Collections.Generic;
using Hotelium.Application.Common;
using Hotelium.Application.Queries;
using Hotelium.Presentation.Bootstrap;
using UnityEngine;

namespace Hotelium.Presentation.World
{
    /// <summary>
    /// Smoothly cycles directional sun, sky background, ambient fill, and warm interior/streetlamp glow
    /// based on <see cref="KpiSummaryDto.MinuteOfDay"/>. Always remains cozy and readable even at night.
    /// </summary>
    public sealed class DayNightController : MonoBehaviour
    {
        private struct Keyframe
        {
            public float Hour;
            public float Pitch;
            public Color SunColor;
            public float SunIntensity;
            public Color AmbientColor;
            public Color SkyColor;
            public float InteriorGlow;
        }

        [SerializeField] private SimulationHost _simulationHost;
        [SerializeField] private Light _sunLight;
        [SerializeField] private UnityEngine.Camera _targetCamera;

        private readonly List<Light> _interiorLights = new List<Light>();
        private readonly List<float> _interiorBaseIntensities = new List<float>();
        private readonly List<Material> _glowMaterials = new List<Material>();
        private readonly List<Color> _glowBaseColors = new List<Color>();

        private Keyframe[] _keyframes;
        private float _lastAppliedHour = 10f;
        private bool _hasAppliedOnce;

        public float CurrentHour { get { return _lastAppliedHour; } }
        public float InteriorGlowFactor { get; private set; }

        private void Awake()
        {
            if (_simulationHost == null) _simulationHost = FindAnyObjectByType<SimulationHost>();
            if (_targetCamera == null) _targetCamera = UnityEngine.Camera.main;
            if (_sunLight == null) _sunLight = FindDirectionalSun();

            _keyframes = new[]
            {
                new Keyframe
                {
                    Hour = 0f,
                    Pitch = 25f,
                    SunColor = RoomPalette.Hex("#2B3A6B"),
                    SunIntensity = 0.28f,
                    AmbientColor = RoomPalette.Hex("#1E2740"),
                    SkyColor = RoomPalette.Hex("#0F1628"),
                    InteriorGlow = 0.85f
                },
                new Keyframe
                {
                    Hour = 6f,
                    Pitch = 22f,
                    SunColor = RoomPalette.Hex("#E8956A"),
                    SunIntensity = 0.55f,
                    AmbientColor = RoomPalette.Hex("#7A6B8A"),
                    SkyColor = RoomPalette.Hex("#D4896B"),
                    InteriorGlow = 0.40f
                },
                new Keyframe
                {
                    Hour = 9f,
                    Pitch = 38f,
                    SunColor = RoomPalette.Hex("#FFF4D6"),
                    SunIntensity = 0.95f,
                    AmbientColor = RoomPalette.Hex("#B8CCE0"),
                    SkyColor = RoomPalette.Hex("#7EC8E3"),
                    InteriorGlow = 0.10f
                },
                new Keyframe
                {
                    Hour = 14f,
                    Pitch = 58f,
                    SunColor = RoomPalette.Hex("#FFFBE8"),
                    SunIntensity = 1.20f,
                    AmbientColor = RoomPalette.Hex("#C8D8EC"),
                    SkyColor = RoomPalette.Hex("#5DADE2"),
                    InteriorGlow = 0.00f
                },
                new Keyframe
                {
                    Hour = 18.5f,
                    Pitch = 24f,
                    SunColor = RoomPalette.Hex("#F07842"),
                    SunIntensity = 0.60f,
                    AmbientColor = RoomPalette.Hex("#9B7B8A"),
                    SkyColor = RoomPalette.Hex("#E8734A"),
                    InteriorGlow = 0.55f
                },
                new Keyframe
                {
                    Hour = 21.5f,
                    Pitch = 20f,
                    SunColor = RoomPalette.Hex("#3D4F8A"),
                    SunIntensity = 0.30f,
                    AmbientColor = RoomPalette.Hex("#283050"),
                    SkyColor = RoomPalette.Hex("#141E38"),
                    InteriorGlow = 0.90f
                }
            };

            // Start immediately with a bright welcoming daytime frame.
            ApplyHour(10.5f, true);
        }

        private void Start()
        {
            SyncFromSimulation(true);
        }

        private void Update()
        {
            SyncFromSimulation(false);
        }

        public void RegisterInteriorLight(Light light, float maxIntensity)
        {
            if (light == null || _interiorLights.Contains(light))
            {
                return;
            }

            _interiorLights.Add(light);
            _interiorBaseIntensities.Add(maxIntensity);
            light.intensity = maxIntensity * InteriorGlowFactor;
            light.enabled = InteriorGlowFactor > 0.02f;
        }

        public void UnregisterInteriorLight(Light light)
        {
            int idx = _interiorLights.IndexOf(light);
            if (idx >= 0)
            {
                _interiorLights.RemoveAt(idx);
                _interiorBaseIntensities.RemoveAt(idx);
            }
        }

        public void RegisterGlowMaterial(Material mat, Color maxEmissionColor)
        {
            if (mat == null || _glowMaterials.Contains(mat))
            {
                return;
            }

            _glowMaterials.Add(mat);
            _glowBaseColors.Add(maxEmissionColor);
            ApplyGlowToMaterial(mat, maxEmissionColor, InteriorGlowFactor);
        }

        public void ClearGlowRegistrations()
        {
            _interiorLights.Clear();
            _interiorBaseIntensities.Clear();
            _glowMaterials.Clear();
            _glowBaseColors.Clear();
        }

        private void SyncFromSimulation(bool force)
        {
            IGameApplicationService game = _simulationHost != null ? _simulationHost.Game : null;
            if (game == null || !game.HasActiveGame)
            {
                return;
            }

            KpiSummaryDto kpi = game.GetKpiSummary();
            float targetHour = Mathf.Repeat(kpi.MinuteOfDay / 60f, 24f);
            if (force || !_hasAppliedOnce)
            {
                ApplyHour(targetHour, true);
                return;
            }

            // Smooth short-arc lerp around midnight so clock jumps feel silky.
            float diff = targetHour - _lastAppliedHour;
            if (diff > 12f) diff -= 24f;
            if (diff < -12f) diff += 24f;

            float nextHour = Mathf.Repeat(_lastAppliedHour + diff * Mathf.Clamp01(Time.deltaTime * 5f), 24f);
            ApplyHour(nextHour, false);
        }

        private void ApplyHour(float hour, bool force)
        {
            hour = Mathf.Repeat(hour, 24f);
            if (!force && _hasAppliedOnce && Mathf.Abs(hour - _lastAppliedHour) < 0.002f)
            {
                return;
            }

            _hasAppliedOnce = true;
            _lastAppliedHour = hour;

            SampleKeyframes(
                hour,
                out float pitch,
                out Color sunColor,
                out float sunIntensity,
                out Color ambColor,
                out Color skyColor,
                out float interiorGlow);

            InteriorGlowFactor = interiorGlow;

            if (_sunLight == null)
            {
                _sunLight = FindDirectionalSun();
            }

            if (_sunLight != null)
            {
                float yaw = Mathf.Lerp(-55f, 35f, Mathf.InverseLerp(5f, 20f, Mathf.Clamp(hour, 5f, 20f)));
                _sunLight.transform.rotation = Quaternion.Euler(pitch, yaw, 0f);
                _sunLight.color = sunColor;
                _sunLight.intensity = sunIntensity;
            }

            RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
            RenderSettings.ambientLight = ambColor;

            if (_targetCamera == null)
            {
                _targetCamera = UnityEngine.Camera.main;
            }

            if (_targetCamera != null)
            {
                _targetCamera.clearFlags = CameraClearFlags.SolidColor;
                _targetCamera.backgroundColor = skyColor;
            }

            // Update warm interior and streetlamp point lights.
            for (int i = _interiorLights.Count - 1; i >= 0; i--)
            {
                Light l = _interiorLights[i];
                if (l == null)
                {
                    _interiorLights.RemoveAt(i);
                    _interiorBaseIntensities.RemoveAt(i);
                    continue;
                }

                float intensity = _interiorBaseIntensities[i] * interiorGlow;
                l.intensity = intensity;
                l.enabled = intensity > 0.03f;
            }

            for (int i = _glowMaterials.Count - 1; i >= 0; i--)
            {
                Material m = _glowMaterials[i];
                if (m == null)
                {
                    _glowMaterials.RemoveAt(i);
                    _glowBaseColors.RemoveAt(i);
                    continue;
                }

                ApplyGlowToMaterial(m, _glowBaseColors[i], interiorGlow);
            }
        }

        private static void ApplyGlowToMaterial(Material mat, Color maxEmission, float glow)
        {
            mat.EnableKeyword("_EMISSION");
            if (mat.HasProperty("_EmissionColor"))
            {
                mat.SetColor("_EmissionColor", maxEmission * glow);
            }

            Color dimBulb = new Color(0.95f, 0.92f, 0.80f, 1f);
            Color litBulb = new Color(1.0f, 0.90f, 0.56f, 1f);
            mat.color = Color.Lerp(dimBulb, litBulb, glow);
        }

        private void SampleKeyframes(
            float hour,
            out float pitch,
            out Color sunColor,
            out float sunIntensity,
            out Color ambColor,
            out Color skyColor,
            out float interiorGlow)
        {
            int count = _keyframes.Length;
            Keyframe a = _keyframes[count - 1];
            Keyframe b = _keyframes[0];
            float span = (24f - a.Hour) + b.Hour;
            float elapsed = hour >= a.Hour ? (hour - a.Hour) : (24f - a.Hour + hour);

            for (int i = 0; i < count - 1; i++)
            {
                if (hour >= _keyframes[i].Hour && hour <= _keyframes[i + 1].Hour)
                {
                    a = _keyframes[i];
                    b = _keyframes[i + 1];
                    span = Mathf.Max(0.001f, b.Hour - a.Hour);
                    elapsed = hour - a.Hour;
                    break;
                }
            }

            float t = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(elapsed / span));
            pitch = Mathf.Lerp(a.Pitch, b.Pitch, t);
            sunColor = Color.Lerp(a.SunColor, b.SunColor, t);
            sunIntensity = Mathf.Lerp(a.SunIntensity, b.SunIntensity, t);
            ambColor = Color.Lerp(a.AmbientColor, b.AmbientColor, t);
            skyColor = Color.Lerp(a.SkyColor, b.SkyColor, t);
            interiorGlow = Mathf.Lerp(a.InteriorGlow, b.InteriorGlow, t);
        }

        private static Light FindDirectionalSun()
        {
            Light[] lights = FindObjectsByType<Light>();
            for (int i = 0; i < lights.Length; i++)
            {
                if (lights[i].type == LightType.Directional)
                {
                    return lights[i];
                }
            }

            return null;
        }
    }
}
