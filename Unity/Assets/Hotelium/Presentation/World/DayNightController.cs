using System.Collections.Generic;
using Hotelium.Application.Common;
using Hotelium.Application.Queries;
using Hotelium.Domain.Common;
using Hotelium.Presentation.Bootstrap;
using UnityEngine;
using UnityEngine.Rendering;

namespace Hotelium.Presentation.World
{
    /// <summary>
    /// Smoothly cycles directional sun, trilight sky/equator/ground ambient bounce, atmospheric horizon fog,
    /// skybox tint, and warm interior/window/streetlamp glow based on <see cref="KpiSummaryDto.MinuteOfDay"/>.
    /// Always remains charming, warm, and readable even at dusk and night.
    /// </summary>
    public sealed class DayNightController : MonoBehaviour
    {
        private struct Keyframe
        {
            public float Hour;
            public float Pitch;
            public Color SunColor;
            public float SunIntensity;
            public Color AmbientSky;
            public Color AmbientEquator;
            public Color AmbientGround;
            public Color SkyZenith;
            public Color SkyHorizon;
            public float InteriorGlow;
        }

        private struct GlowEntry
        {
            public Material Material;
            public Color MaxEmission;
            public Color DimColor;
            public Color LitColor;
        }

        [SerializeField] private SimulationHost _simulationHost;
        [SerializeField] private Light _sunLight;
        [SerializeField] private UnityEngine.Camera _targetCamera;

        private readonly List<Light> _interiorLights = new List<Light>();
        private readonly List<float> _interiorBaseIntensities = new List<float>();
        private readonly List<GlowEntry> _glowEntries = new List<GlowEntry>();

        private WeatherFxController _weatherFx;
        private Keyframe[] _keyframes;
        private Material _runtimeSkybox;
        private float _lastAppliedHour = 14.5f;
        private float? _hourOverride;
        private bool _hasAppliedOnce;

        public float CurrentHour { get { return _lastAppliedHour; } }
        public float InteriorGlowFactor { get; private set; }
        public WeatherFxController WeatherFx { get { return _weatherFx; } }

        private void Awake()
        {
            if (_simulationHost == null) _simulationHost = FindAnyObjectByType<SimulationHost>();
            if (_targetCamera == null) _targetCamera = UnityEngine.Camera.main;
            if (_sunLight == null) _sunLight = FindDirectionalSun();

            EnsureWeatherFx();
            EnsureKeyframes();
            // Start immediately with a bright welcoming golden afternoon frame.
            ApplyHour(14.5f, true);
        }

        private void EnsureWeatherFx()
        {
            if (_weatherFx != null)
            {
                return;
            }

            _weatherFx = GetComponent<WeatherFxController>();
            if (_weatherFx == null)
            {
                _weatherFx = gameObject.AddComponent<WeatherFxController>();
            }

            _weatherFx.Bind(_simulationHost);
        }

        private void Start()
        {
            if (_simulationHost == null) _simulationHost = FindAnyObjectByType<SimulationHost>();
            if (_weatherFx != null) _weatherFx.Bind(_simulationHost);
            SyncFromSimulation(true);
        }

        private void Update()
        {
            SyncFromSimulation(false);
        }

        private void OnDestroy()
        {
            if (_runtimeSkybox != null)
            {
                Destroy(_runtimeSkybox);
                _runtimeSkybox = null;
            }
        }

        public void SetHourOverride(float? hour)
        {
            _hourOverride = hour;
            if (hour.HasValue)
            {
                ForceApplyHour(hour.Value);
            }
        }

        public void ForceApplyHour(float hour)
        {
            EnsureKeyframes();
            if (_targetCamera == null) _targetCamera = UnityEngine.Camera.main;
            if (_sunLight == null) _sunLight = FindDirectionalSun();
            ApplyHour(hour, true);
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
            RegisterGlowMaterial(
                mat,
                maxEmissionColor,
                new Color(0.95f, 0.92f, 0.80f, 1f),
                new Color(1.0f, 0.90f, 0.56f, 1f));
        }

        public void RegisterGlowMaterial(Material mat, Color maxEmissionColor, Color dimBaseColor, Color litBaseColor)
        {
            if (mat == null)
            {
                return;
            }

            for (int i = 0; i < _glowEntries.Count; i++)
            {
                if (_glowEntries[i].Material == mat)
                {
                    return;
                }
            }

            _glowEntries.Add(new GlowEntry
            {
                Material = mat,
                MaxEmission = maxEmissionColor,
                DimColor = dimBaseColor,
                LitColor = litBaseColor
            });

            ApplyGlowToEntry(_glowEntries[_glowEntries.Count - 1], InteriorGlowFactor);
        }

        public void UnregisterGlowMaterial(Material mat)
        {
            if (mat == null)
            {
                return;
            }

            for (int i = _glowEntries.Count - 1; i >= 0; i--)
            {
                if (_glowEntries[i].Material == mat)
                {
                    _glowEntries.RemoveAt(i);
                }
            }
        }

        public void ClearGlowRegistrations()
        {
            _interiorLights.Clear();
            _interiorBaseIntensities.Clear();
            _glowEntries.Clear();
        }

        private void EnsureKeyframes()
        {
            if (_keyframes != null)
            {
                return;
            }

            _keyframes = new[]
            {
                new Keyframe
                {
                    Hour = 0f,
                    Pitch = 25f,
                    SunColor = RoomPalette.Hex("#4A629E"),
                    SunIntensity = 0.34f,
                    AmbientSky = RoomPalette.Hex("#2F426B"),
                    AmbientEquator = RoomPalette.Hex("#2E3852"),
                    AmbientGround = RoomPalette.Hex("#1E1C22"),
                    SkyZenith = RoomPalette.Hex("#13203A"),
                    SkyHorizon = RoomPalette.Hex("#253658"),
                    InteriorGlow = 0.92f
                },
                new Keyframe
                {
                    Hour = 6f,
                    Pitch = 22f,
                    SunColor = RoomPalette.Hex("#F2A072"),
                    SunIntensity = 0.72f,
                    AmbientSky = RoomPalette.Hex("#88A9CF"),
                    AmbientEquator = RoomPalette.Hex("#DFBA9E"),
                    AmbientGround = RoomPalette.Hex("#4B403A"),
                    SkyZenith = RoomPalette.Hex("#6BA0CE"),
                    SkyHorizon = RoomPalette.Hex("#F2C6A0"),
                    InteriorGlow = 0.42f
                },
                new Keyframe
                {
                    Hour = 9.5f,
                    Pitch = 36f,
                    SunColor = RoomPalette.Hex("#FFF2DC"),
                    SunIntensity = 1.15f,
                    AmbientSky = RoomPalette.CoolAmbientSkyColor,
                    AmbientEquator = RoomPalette.WarmEquatorColor,
                    AmbientGround = RoomPalette.GroundBounceColor,
                    SkyZenith = RoomPalette.SkyZenithColor,
                    SkyHorizon = RoomPalette.SkyHorizonColor,
                    InteriorGlow = 0.10f
                },
                new Keyframe
                {
                    Hour = 14.5f,
                    Pitch = 40f,
                    SunColor = RoomPalette.SunDayColor,
                    SunIntensity = 1.25f,
                    AmbientSky = RoomPalette.CoolAmbientSkyColor,
                    AmbientEquator = RoomPalette.WarmEquatorColor,
                    AmbientGround = RoomPalette.GroundBounceColor,
                    SkyZenith = RoomPalette.SkyZenithColor,
                    SkyHorizon = RoomPalette.SkyHorizonColor,
                    InteriorGlow = 0.04f
                },
                new Keyframe
                {
                    Hour = 18.75f,
                    Pitch = 22f,
                    SunColor = RoomPalette.Hex("#FFAC6E"),
                    SunIntensity = 0.86f,
                    AmbientSky = RoomPalette.Hex("#6C82AE"),
                    AmbientEquator = RoomPalette.Hex("#B89882"),
                    AmbientGround = RoomPalette.Hex("#3E3632"),
                    SkyZenith = RoomPalette.Hex("#43659A"),
                    SkyHorizon = RoomPalette.Hex("#E8A478"),
                    InteriorGlow = 0.72f
                },
                new Keyframe
                {
                    Hour = 19.5f,
                    Pitch = 19f,
                    SunColor = RoomPalette.Hex("#F09A6A"),
                    SunIntensity = 0.62f,
                    AmbientSky = RoomPalette.Hex("#465D90"),
                    AmbientEquator = RoomPalette.Hex("#646575"),
                    AmbientGround = RoomPalette.Hex("#2C282C"),
                    SkyZenith = RoomPalette.Hex("#253B6B"),
                    SkyHorizon = RoomPalette.Hex("#9A7B78"),
                    InteriorGlow = 0.96f
                },
                new Keyframe
                {
                    Hour = 21.5f,
                    Pitch = 22f,
                    SunColor = RoomPalette.Hex("#4E659E"),
                    SunIntensity = 0.36f,
                    AmbientSky = RoomPalette.Hex("#334670"),
                    AmbientEquator = RoomPalette.Hex("#343E58"),
                    AmbientGround = RoomPalette.Hex("#201D24"),
                    SkyZenith = RoomPalette.Hex("#162340"),
                    SkyHorizon = RoomPalette.Hex("#2A3B60"),
                    InteriorGlow = 0.95f
                }
            };
        }

        private void SyncFromSimulation(bool force)
        {
            bool weatherDirty = _weatherFx != null && _weatherFx.IsTransitioning;
            if (_hourOverride.HasValue)
            {
                if (force || weatherDirty) ApplyHour(_hourOverride.Value, true);
                return;
            }

            IGameApplicationService game = _simulationHost != null ? _simulationHost.Game : null;
            if (game == null || !game.HasActiveGame)
            {
                return;
            }

            KpiSummaryDto kpi = game.GetKpiSummary();
            float weatherNudge = 0f;
            switch (kpi.TodayWeather)
            {
                case WeatherCondition.Stormy:
                    weatherNudge = -1.2f;
                    break;
                case WeatherCondition.Rainy:
                    weatherNudge = -0.8f;
                    break;
                case WeatherCondition.Cloudy:
                    weatherNudge = -0.3f;
                    break;
            }

            // Hold calm architectural daylight around solar noon (no 0..24h strobing at day-by-day speed).
            float targetHour = 12.5f + weatherNudge;
            if (force || !_hasAppliedOnce)
            {
                ApplyHour(targetHour, true);
                return;
            }

            float nextHour = Mathf.Lerp(_lastAppliedHour, targetHour, Mathf.Clamp01(Time.unscaledDeltaTime * 2.5f));
            ApplyHour(nextHour, weatherDirty);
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
                out Color ambSky,
                out Color ambEquator,
                out Color ambGround,
                out Color skyZenith,
                out Color skyHorizon,
                out float interiorGlow);

            if (_weatherFx != null && _weatherFx.SkyBlendAmount > 0.001f)
            {
                float wb = _weatherFx.SkyBlendAmount;
                Color oc = _weatherFx.SkyOvercastColor;
                sunIntensity *= _weatherFx.SunIntensityMultiplier;
                sunColor *= _weatherFx.SunTint;
                ambSky = Color.Lerp(ambSky, oc, wb * 0.65f);
                ambEquator = Color.Lerp(ambEquator, oc, wb * 0.45f);
                skyZenith = Color.Lerp(skyZenith, oc * 0.85f, wb);
                skyHorizon = Color.Lerp(skyHorizon, oc, wb);
                interiorGlow = Mathf.Clamp01(interiorGlow + wb * 0.24f);
            }

            InteriorGlowFactor = interiorGlow;

            if (_sunLight == null)
            {
                _sunLight = FindDirectionalSun();
            }

            if (_sunLight != null)
            {
                float yaw = Mathf.Lerp(-52f, 38f, Mathf.InverseLerp(5f, 20f, Mathf.Clamp(hour, 5f, 20f)));
                _sunLight.transform.rotation = Quaternion.Euler(pitch, yaw, 0f);
                _sunLight.color = sunColor;
                _sunLight.intensity = sunIntensity;
            }

            // Trilight ambient bounce keeps shadow sides cool & alive instead of flat dead gray.
            RenderSettings.ambientMode = AmbientMode.Trilight;
            RenderSettings.ambientSkyColor = ambSky;
            RenderSettings.ambientEquatorColor = ambEquator;
            RenderSettings.ambientGroundColor = ambGround;

            // Subtle atmospheric horizon fog tinted softly from sky horizon.
            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.Linear;
            RenderSettings.fogStartDistance = 42f;
            RenderSettings.fogEndDistance = 128f;
            RenderSettings.fogColor = Color.Lerp(skyHorizon, ambEquator, 0.25f);

            UpdateSkyboxTint(skyZenith, skyHorizon, interiorGlow);

            if (_targetCamera == null)
            {
                _targetCamera = UnityEngine.Camera.main;
            }

            if (_targetCamera != null)
            {
                _targetCamera.clearFlags = RenderSettings.skybox != null
                    ? CameraClearFlags.Skybox
                    : CameraClearFlags.SolidColor;
                _targetCamera.backgroundColor = skyZenith;
            }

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

            for (int i = _glowEntries.Count - 1; i >= 0; i--)
            {
                GlowEntry entry = _glowEntries[i];
                if (entry.Material == null)
                {
                    _glowEntries.RemoveAt(i);
                    continue;
                }

                ApplyGlowToEntry(entry, interiorGlow);
            }
        }

        private void UpdateSkyboxTint(Color skyZenith, Color skyHorizon, float interiorGlow)
        {
            Material sky = RenderSettings.skybox;
            if (sky == null)
            {
                return;
            }

            if (UnityEngine.Application.isPlaying && _runtimeSkybox == null)
            {
                _runtimeSkybox = new Material(sky) { name = sky.name + "_Runtime" };
                RenderSettings.skybox = _runtimeSkybox;
                sky = _runtimeSkybox;
            }

            if (sky.HasProperty("_SkyTint"))
            {
                sky.SetColor("_SkyTint", skyZenith);
            }

            if (sky.HasProperty("_HorizonColor"))
            {
                sky.SetColor("_HorizonColor", skyHorizon);
            }

            if (sky.HasProperty("_GroundColor"))
            {
                Color ground = Color.Lerp(RoomPalette.GrassColor, RoomPalette.GroundBounceColor, interiorGlow * 0.72f);
                sky.SetColor("_GroundColor", ground);
            }

            if (sky.HasProperty("_Exposure"))
            {
                sky.SetFloat("_Exposure", Mathf.Lerp(1.18f, 0.58f, interiorGlow));
            }
        }

        private static void ApplyGlowToEntry(GlowEntry entry, float glow)
        {
            RoomPalette.ApplyEmission(entry.Material, entry.MaxEmission * glow);
            RoomPalette.SetDynamicColor(entry.Material, Color.Lerp(entry.DimColor, entry.LitColor, glow));
        }

        private void SampleKeyframes(
            float hour,
            out float pitch,
            out Color sunColor,
            out float sunIntensity,
            out Color ambSky,
            out Color ambEquator,
            out Color ambGround,
            out Color skyZenith,
            out Color skyHorizon,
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
            ambSky = Color.Lerp(a.AmbientSky, b.AmbientSky, t);
            ambEquator = Color.Lerp(a.AmbientEquator, b.AmbientEquator, t);
            ambGround = Color.Lerp(a.AmbientGround, b.AmbientGround, t);
            skyZenith = Color.Lerp(a.SkyZenith, b.SkyZenith, t);
            skyHorizon = Color.Lerp(a.SkyHorizon, b.SkyHorizon, t);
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
