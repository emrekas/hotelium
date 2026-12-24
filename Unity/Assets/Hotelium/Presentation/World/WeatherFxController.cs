using Hotelium.Application.Common;
using Hotelium.Application.Queries;
using Hotelium.Domain.Common;
using Hotelium.Presentation.Bootstrap;
using UnityEngine;

namespace Hotelium.Presentation.World
{
    /// <summary>
    /// Reads <see cref="KpiSummaryDto.TodayWeather"/> and drives cozy overcast/rain lighting tints
    /// plus crisp low-poly ParticleSystem rain streaks above the hotel grid. Attached dynamically
    /// by <see cref="DayNightController"/> so zero scene edits are required.
    /// </summary>
    public sealed class WeatherFxController : MonoBehaviour
    {
        private SimulationHost _simulationHost;
        private HotelWorldView _worldView;
        private ParticleSystem _rainSystem;
        private ParticleSystemRenderer _rainRenderer;
        private Material _rainMaterial;

        private WeatherCondition _currentWeather = WeatherCondition.Sunny;
        private float _targetSunMultiplier = 1f;
        private Color _targetSunTint = Color.white;
        private float _targetSkyBlend;
        private Color _targetSkyOvercast = RoomPalette.SkyHorizonColor;
        private float _targetRainRate;
        private float _targetRainSpeed = 20f;
        private float _targetRainLengthScale = 3.2f;
        private float _targetTiltX = 6f;
        private float _targetTiltZ = 4f;

        private float _currentSunMultiplier = 1f;
        private Color _currentSunTint = Color.white;
        private float _currentSkyBlend;
        private Color _currentSkyOvercast = RoomPalette.SkyHorizonColor;
        private float _currentRainRate;
        private float _currentTiltX = 6f;
        private float _currentTiltZ = 4f;

        private int _lastGridW = -1;
        private int _lastGridH = -1;
        private float _lastTileSize = 1f;
        private bool _initialized;

        public WeatherCondition CurrentWeather { get { return _currentWeather; } }
        public float SunIntensityMultiplier { get { return _currentSunMultiplier; } }
        public Color SunTint { get { return _currentSunTint; } }
        public float SkyBlendAmount { get { return _currentSkyBlend; } }
        public Color SkyOvercastColor { get { return _currentSkyOvercast; } }
        public bool IsTransitioning { get; private set; }

        public void Bind(SimulationHost simulationHost, HotelWorldView worldView = null)
        {
            if (_simulationHost != null)
            {
                _simulationHost.OnStateDirty -= HandleStateDirty;
            }

            _simulationHost = simulationHost;
            if (worldView != null)
            {
                _worldView = worldView;
            }
            else if (_worldView == null)
            {
                _worldView = FindAnyObjectByType<HotelWorldView>();
            }

            if (_simulationHost != null && isActiveAndEnabled)
            {
                _simulationHost.OnStateDirty += HandleStateDirty;
            }

            EnsureRainSystem();
            RefreshFromSimulation(true);
        }

        private void Awake()
        {
            if (_simulationHost == null) _simulationHost = FindAnyObjectByType<SimulationHost>();
            if (_worldView == null) _worldView = FindAnyObjectByType<HotelWorldView>();
            EnsureRainSystem();
        }

        private void OnEnable()
        {
            if (_simulationHost != null)
            {
                _simulationHost.OnStateDirty -= HandleStateDirty;
                _simulationHost.OnStateDirty += HandleStateDirty;
            }

            RefreshFromSimulation(true);
        }

        private void OnDisable()
        {
            if (_simulationHost != null)
            {
                _simulationHost.OnStateDirty -= HandleStateDirty;
            }
        }

        private void OnDestroy()
        {
            if (_rainMaterial != null)
            {
                RoomPalette.SafeDestroy(_rainMaterial);
                _rainMaterial = null;
            }
        }

        private void Start()
        {
            RefreshFromSimulation(true);
        }

        private void Update()
        {
            float dt = Time.unscaledDeltaTime;
            float blend = 1f - Mathf.Exp(-2.2f * dt);

            float prevSun = _currentSunMultiplier;
            float prevSky = _currentSkyBlend;

            _currentSunMultiplier = Mathf.Lerp(_currentSunMultiplier, _targetSunMultiplier, blend);
            _currentSunTint = Color.Lerp(_currentSunTint, _targetSunTint, blend);
            _currentSkyBlend = Mathf.Lerp(_currentSkyBlend, _targetSkyBlend, blend);
            _currentSkyOvercast = Color.Lerp(_currentSkyOvercast, _targetSkyOvercast, blend);
            _currentRainRate = Mathf.Lerp(_currentRainRate, _targetRainRate, blend);
            _currentTiltX = Mathf.Lerp(_currentTiltX, _targetTiltX, blend);
            _currentTiltZ = Mathf.Lerp(_currentTiltZ, _targetTiltZ, blend);

            bool settling =
                Mathf.Abs(_currentSunMultiplier - _targetSunMultiplier) > 0.002f ||
                Mathf.Abs(_currentSkyBlend - _targetSkyBlend) > 0.002f ||
                Mathf.Abs(prevSun - _currentSunMultiplier) > 0.0005f ||
                Mathf.Abs(prevSky - _currentSkyBlend) > 0.0005f;

            if (!settling)
            {
                _currentSunMultiplier = _targetSunMultiplier;
                _currentSunTint = _targetSunTint;
                _currentSkyBlend = _targetSkyBlend;
                _currentSkyOvercast = _targetSkyOvercast;
            }

            IsTransitioning = settling;
            UpdateRainEmitter();
        }

        private void HandleStateDirty()
        {
            RefreshFromSimulation(false);
        }

        private void RefreshFromSimulation(bool snap)
        {
            if (_simulationHost == null)
            {
                _simulationHost = FindAnyObjectByType<SimulationHost>();
                if (_simulationHost != null && isActiveAndEnabled)
                {
                    _simulationHost.OnStateDirty -= HandleStateDirty;
                    _simulationHost.OnStateDirty += HandleStateDirty;
                }
            }

            if (_worldView == null)
            {
                _worldView = FindAnyObjectByType<HotelWorldView>();
            }

            IGameApplicationService game = _simulationHost != null ? _simulationHost.Game : null;
            if (game == null || !game.HasActiveGame)
            {
                ApplyWeatherTarget(WeatherCondition.Sunny, snap);
                return;
            }

            KpiSummaryDto kpi = game.GetKpiSummary();
            ApplyWeatherTarget(kpi.TodayWeather, snap || !_initialized);
            _initialized = true;

            FloorGridReadModel grid = _worldView != null ? _worldView.CurrentGrid : game.GetGridView();
            float tileSize = _worldView != null ? _worldView.TileSize : 1f;
            if (grid != null && (grid.Width != _lastGridW || grid.Height != _lastGridH || !Mathf.Approximately(tileSize, _lastTileSize)))
            {
                UpdateRainBounds(grid.Width, grid.Height, tileSize);
            }
        }

        private void ApplyWeatherTarget(WeatherCondition weather, bool snap)
        {
            _currentWeather = weather;

            switch (weather)
            {
                case WeatherCondition.Cloudy:
                    _targetSunMultiplier = 0.78f;
                    _targetSunTint = RoomPalette.Hex("#DCE4EE");
                    _targetSkyBlend = 0.34f;
                    _targetSkyOvercast = RoomPalette.Hex("#A8B8C8");
                    _targetRainRate = 0f;
                    _targetRainSpeed = 19f;
                    _targetRainLengthScale = 3.0f;
                    _targetTiltX = 5f;
                    _targetTiltZ = 3f;
                    break;

                case WeatherCondition.Rainy:
                    _targetSunMultiplier = 0.56f;
                    _targetSunTint = RoomPalette.Hex("#9EB2CC");
                    _targetSkyBlend = 0.58f;
                    _targetSkyOvercast = RoomPalette.Hex("#687C94");
                    _targetRainRate = 190f;
                    _targetRainSpeed = 21f;
                    _targetRainLengthScale = 3.2f;
                    _targetTiltX = 7f;
                    _targetTiltZ = 5f;
                    break;

                case WeatherCondition.Stormy:
                    _targetSunMultiplier = 0.38f;
                    _targetSunTint = RoomPalette.Hex("#7A8FB0");
                    _targetSkyBlend = 0.76f;
                    _targetSkyOvercast = RoomPalette.Hex("#425166");
                    _targetRainRate = 340f;
                    _targetRainSpeed = 25f;
                    _targetRainLengthScale = 4.2f;
                    _targetTiltX = 14f;
                    _targetTiltZ = 10f;
                    break;

                default:
                    _targetSunMultiplier = 1.0f;
                    _targetSunTint = Color.white;
                    _targetSkyBlend = 0f;
                    _targetSkyOvercast = RoomPalette.SkyHorizonColor;
                    _targetRainRate = 0f;
                    _targetRainSpeed = 19f;
                    _targetRainLengthScale = 3.0f;
                    _targetTiltX = 5f;
                    _targetTiltZ = 3f;
                    break;
            }

            if (snap)
            {
                _currentSunMultiplier = _targetSunMultiplier;
                _currentSunTint = _targetSunTint;
                _currentSkyBlend = _targetSkyBlend;
                _currentSkyOvercast = _targetSkyOvercast;
                _currentRainRate = _targetRainRate;
                _currentTiltX = _targetTiltX;
                _currentTiltZ = _targetTiltZ;
                IsTransitioning = true;
            }
            else
            {
                IsTransitioning = true;
            }

            UpdateRainEmitter();
        }

        private void EnsureRainSystem()
        {
            if (_rainSystem != null)
            {
                return;
            }

            var rainGo = new GameObject("WeatherRainParticles");
            rainGo.transform.SetParent(transform, false);
            rainGo.transform.position = new Vector3(10f, 15f, 8f);
            rainGo.transform.rotation = Quaternion.Euler(90f + _currentTiltX, 0f, _currentTiltZ);

            _rainSystem = rainGo.AddComponent<ParticleSystem>();
            _rainSystem.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);

            ParticleSystem.MainModule main = _rainSystem.main;
            main.loop = true;
            main.playOnAwake = false;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.startLifetime = 0.85f;
            main.startSpeed = _targetRainSpeed;
            main.startSize3D = true;
            main.startSizeX = 0.028f;
            main.startSizeY = 0.032f;
            main.startSizeZ = 0.028f;
            main.startColor = Color.white;
            main.gravityModifier = 0f;
            main.maxParticles = 600;

            ParticleSystem.EmissionModule emission = _rainSystem.emission;
            emission.enabled = true;
            emission.rateOverTime = 0f;

            ParticleSystem.ShapeModule shape = _rainSystem.shape;
            shape.enabled = true;
            shape.shapeType = ParticleSystemShapeType.Box;
            shape.scale = new Vector3(32f, 28f, 0.5f);

            _rainMaterial = RoomPalette.CreateUnlitTransparentMaterial("Hotelium_RainStreak");
            RoomPalette.ApplyBaseColor(_rainMaterial, new Color(0.82f, 0.91f, 1.0f, 0.28f));

            _rainRenderer = rainGo.GetComponent<ParticleSystemRenderer>();
            _rainRenderer.renderMode = ParticleSystemRenderMode.Stretch;
            _rainRenderer.lengthScale = _targetRainLengthScale;
            _rainRenderer.velocityScale = 0.022f;
            _rainRenderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            _rainRenderer.receiveShadows = false;
            _rainRenderer.sharedMaterial = _rainMaterial;
        }

        private void UpdateRainBounds(int gridWidth, int gridHeight, float tileSize)
        {
            _lastGridW = gridWidth;
            _lastGridH = gridHeight;
            _lastTileSize = tileSize;

            if (_rainSystem == null)
            {
                return;
            }

            float spanX = Mathf.Max(16f, gridWidth * tileSize + 12f);
            float spanZ = Mathf.Max(16f, gridHeight * tileSize + 12f);
            _rainSystem.transform.position = new Vector3(gridWidth * tileSize * 0.5f, 15f, gridHeight * tileSize * 0.5f);

            ParticleSystem.ShapeModule shape = _rainSystem.shape;
            shape.scale = new Vector3(spanX, spanZ, 0.5f);
        }

        private void UpdateRainEmitter()
        {
            if (_rainSystem == null)
            {
                return;
            }

            _rainSystem.transform.rotation = Quaternion.Euler(90f + _currentTiltX, 0f, _currentTiltZ);

            ParticleSystem.MainModule main = _rainSystem.main;
            main.startSpeed = _targetRainSpeed;

            if (_rainRenderer != null)
            {
                _rainRenderer.lengthScale = _targetRainLengthScale;
            }

            ParticleSystem.EmissionModule emission = _rainSystem.emission;
            float rate = _currentRainRate < 1f ? 0f : _currentRainRate;
            emission.rateOverTime = rate;

            bool wantsRain = rate > 0.5f;
            if (wantsRain && !_rainSystem.isPlaying)
            {
                _rainSystem.Play();
            }
            else if (!wantsRain && _rainSystem.isPlaying && _rainSystem.particleCount == 0)
            {
                _rainSystem.Stop(true, ParticleSystemStopBehavior.StopEmitting);
            }
        }
    }
}
