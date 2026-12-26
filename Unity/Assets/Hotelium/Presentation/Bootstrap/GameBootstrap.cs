using System;
using System.Collections.Generic;
using System.IO;
using Hotelium.Application.Abstractions;
using Hotelium.Application.Common;
using Hotelium.Application.Services;
using Hotelium.Domain.Common;
using Hotelium.Infrastructure.Apaleo;
using Hotelium.Infrastructure.Persistence;
using Hotelium.Presentation.Audio;
using Hotelium.Presentation.Build;
using Hotelium.Presentation.Camera;
using Hotelium.Presentation.UI;
using Hotelium.Presentation.World;
using Hotelium.Simulation.Clock;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Hotelium.Presentation.Bootstrap
{
    /// <summary>
    /// Single Unity composition root wiring Application + Infrastructure + Simulation libraries.
    /// Contains zero business logic — all gameplay rules live inside <see cref="IGameApplicationService"/>.
    /// </summary>
    [DefaultExecutionOrder(-100)]
    public sealed class GameBootstrap : MonoBehaviour
    {
        [Header("Startup Configuration")]
        [SerializeField] private bool _startInMainMenu = true;
        [SerializeField] private bool _autoStartDemoOnLaunch = true;
        [SerializeField] private bool _useApaleoOnLaunch = false;
        [SerializeField] private string _defaultDemoPropertyId = LocalDemoHotelDataProvider.DemoMunichId;
        [SerializeField] private ulong _defaultSeed = 42UL;
        [SerializeField] private PropertyStartMode _defaultStartMode = PropertyStartMode.EmptyGridWithStarterStub;
        [SerializeField] private DifficultyPreset _defaultDifficulty = DifficultyPreset.Normal;
        [SerializeField] private SimulationSpeed _initialSpeed = SimulationSpeed.Normal1x;
        [SerializeField] private bool _enableAutosave = true;
        [SerializeField] private int _autosaveDayInterval = 1;
        [SerializeField] private bool _enableCommandJournal = true;
        [SerializeField] private bool _dontDestroyOnLoad = true;

        private InProcessGameEventBus _eventBus;
        private LocalDemoHotelDataProvider _localDemoProvider;
        private ApaleoHotelDataProvider _apaleoProvider;
        private EnvironmentAndFileCredentialProvider _credentialProvider;
        private FilePropertySnapshotCache _snapshotCache;
        private JsonSaveRepository _saveRepository;
        private JsonBalanceConfigLoader _configLoader;
        private GameFacade _facade;

        public static GameBootstrap Instance { get; private set; }

        public IGameApplicationService Game { get; private set; }
        public IStoragePaths StoragePaths { get; private set; }
        public ICredentialProvider Credentials { get { return _credentialProvider; } }
        public bool UseApaleoProvider { get; private set; }
        public bool StartInMainMenu { get { return _startInMainMenu; } }
        public bool AutoStartDemoOnLaunch { get { return _autoStartDemoOnLaunch; } }
        public string DefaultDemoPropertyId { get { return _defaultDemoPropertyId; } }
        public PropertyStartMode DefaultStartMode { get { return _defaultStartMode; } }
        public DifficultyPreset DefaultDifficulty { get { return _defaultDifficulty; } }

        public event Action<IGameApplicationService> OnGameInitialized;
        public event Action<bool> OnProviderSwitched;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void EnsureBootstrapped()
        {
            if (FindAnyObjectByType<GameBootstrap>() != null)
            {
                return;
            }

            var root = new GameObject("HoteliumApp");
            root.AddComponent<GameBootstrap>();
            root.AddComponent<SimulationHost>();
            root.AddComponent<OverlayController>();
            root.AddComponent<DayNightController>();
            root.AddComponent<GridRenderer>();
            root.AddComponent<HotelWorldView>();
            root.AddComponent<ExteriorEnvironmentBuilder>();
            root.AddComponent<AgentProxyManager>();
            root.AddComponent<GuestProxyManager>();
            root.AddComponent<TaxiShuttleView>();
            root.AddComponent<WorldFeedbackSystem>();
            root.AddComponent<HoteliumAudioManager>();
            root.AddComponent<BuildToolController>();
            root.AddComponent<HoteliumUiRoot>();

            EnsureDefaultCameraAndLighting();
            EnsureEventSystem();
        }

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            if (_dontDestroyOnLoad)
            {
                DontDestroyOnLoad(gameObject);
            }

            EnsureWaveBComponents();
            InitializeServices();
        }

        public void InitializeIfNeeded()
        {
            if (Instance == null)
            {
                Instance = this;
            }

            if (_facade == null)
            {
                InitializeServices();
            }
        }

        private void EnsureWaveBComponents()
        {
            // Guarantees Wave B presentation components exist even when loading an older Main.unity.
            if (FindAnyObjectByType<DayNightController>() == null) gameObject.AddComponent<DayNightController>();
            if (FindAnyObjectByType<ExteriorEnvironmentBuilder>() == null) gameObject.AddComponent<ExteriorEnvironmentBuilder>();
            if (FindAnyObjectByType<GuestProxyManager>() == null) gameObject.AddComponent<GuestProxyManager>();
            if (FindAnyObjectByType<TaxiShuttleView>() == null) gameObject.AddComponent<TaxiShuttleView>();
            if (FindAnyObjectByType<WorldFeedbackSystem>() == null) gameObject.AddComponent<WorldFeedbackSystem>();
            if (FindAnyObjectByType<HoteliumAudioManager>() == null) gameObject.AddComponent<HoteliumAudioManager>();

            UnityEngine.Camera mainCam = UnityEngine.Camera.main;
            if (mainCam != null)
            {
                mainCam.clearFlags = RenderSettings.skybox != null
                    ? CameraClearFlags.Skybox
                    : CameraClearFlags.SolidColor;
                mainCam.backgroundColor = RoomPalette.SkyDayColor;
            }
        }

        private void Start()
        {
            GameSettingsService.ApplyStartupSettings(
                FindAnyObjectByType<IsometricCameraController>(),
                FindAnyObjectByType<OverlayController>());

            if (_startInMainMenu && Game != null && !Game.HasActiveGame)
            {
                StartLocalDemoGame(
                    _defaultDemoPropertyId,
                    _defaultSeed,
                    PropertyStartMode.AutoPlaceImportedRooms,
                    SimulationSpeed.Paused,
                    _defaultDifficulty);
            }
            else if (_autoStartDemoOnLaunch && Game != null && !Game.HasActiveGame)
            {
                StartLocalDemoGame(_defaultDemoPropertyId, _defaultSeed, _defaultStartMode, _initialSpeed, _defaultDifficulty);
            }
        }

        private void InitializeServices()
        {
            var unityPaths = new UnityStoragePaths();
            unityPaths.EnsureDirectories();
            StoragePaths = unityPaths;

            _eventBus = new InProcessGameEventBus();
            _configLoader = new JsonBalanceConfigLoader(unityPaths);
            _snapshotCache = new FilePropertySnapshotCache(unityPaths);
            _saveRepository = new JsonSaveRepository(unityPaths);
            _saveRepository.CleanupOrphanTempFiles();

            _localDemoProvider = new LocalDemoHotelDataProvider();

            string exeDirCred = Path.Combine(
                Path.GetFullPath(Path.Combine(UnityEngine.Application.dataPath, "..")),
                EnvironmentAndFileCredentialProvider.DefaultLocalFileName);
            var localCredentialPaths = new List<string>
            {
                Path.Combine(unityPaths.DataRoot, EnvironmentAndFileCredentialProvider.DefaultLocalFileName),
                exeDirCred
            };
#if UNITY_EDITOR
            string repoRootCred = Path.GetFullPath(Path.Combine(UnityEngine.Application.dataPath, "..", "..", EnvironmentAndFileCredentialProvider.DefaultLocalFileName));
            localCredentialPaths.Add(repoRootCred);
#endif
            _credentialProvider = new EnvironmentAndFileCredentialProvider(Environment.GetEnvironmentVariable, localCredentialPaths);
            _apaleoProvider = new ApaleoHotelDataProvider(new ApaleoOptions(), _credentialProvider);

            BalanceConfig preloadedConfig = null;
            ConfigLoadResult loadedConfig = _configLoader.Load();
            if (loadedConfig.IsSuccess && loadedConfig.Config != null)
            {
                preloadedConfig = loadedConfig.Config;
                Debug.Log("[Hotelium] Loaded BalanceConfig from: " + loadedConfig.SourcePath);
            }
            else
            {
                preloadedConfig = BalanceConfig.CreateDefault();
                Debug.LogWarning("[Hotelium] BalanceConfig load fallback to defaults (" + loadedConfig.ErrorMessage + ").");
            }

            UseApaleoProvider = _useApaleoOnLaunch;
            IHotelDataProvider initialProvider = UseApaleoProvider
                ? (IHotelDataProvider)_apaleoProvider
                : _localDemoProvider;

            _facade = new GameFacade(
                initialProvider,
                _snapshotCache,
                _saveRepository,
                _configLoader,
                _eventBus,
                preloadedConfig,
                _autosaveDayInterval,
                _enableAutosave,
                _enableCommandJournal);

            Game = _facade;

            Action<IGameApplicationService> handler = OnGameInitialized;
            if (handler != null)
            {
                handler(Game);
            }
        }

        /// <summary>
        /// Switches the active read-only data provider between LocalDemo and Apaleo without restarting the game.
        /// </summary>
        public void SwitchProvider(bool useApaleo)
        {
            if (_facade == null)
            {
                Debug.LogWarning("[Hotelium] SwitchProvider called before GameBootstrap initialized.");
                return;
            }

            UseApaleoProvider = useApaleo;
            IHotelDataProvider provider = useApaleo
                ? (IHotelDataProvider)_apaleoProvider
                : _localDemoProvider;

            _facade.SetDataProvider(provider);
            Debug.Log("[Hotelium] Active data provider switched to: " + provider.ProviderName);

            Action<bool> handler = OnProviderSwitched;
            if (handler != null)
            {
                handler(useApaleo);
            }
        }

        /// <summary>
        /// Stores Apaleo credentials in memory only for the current session (never saved to disk).
        /// </summary>
        public void SetApaleoSessionCredentials(
            string clientId,
            string clientSecret,
            string baseUrl = null,
            string tokenUrl = null)
        {
            if (_credentialProvider == null)
            {
                return;
            }

            _credentialProvider.SetSessionCredentials(new ProviderCredentials(
                clientId,
                clientSecret,
                baseUrl,
                tokenUrl,
                "session-ui"));
        }

        public void ClearApaleoSessionCredentials()
        {
            if (_credentialProvider != null)
            {
                _credentialProvider.ClearSessionCredentials();
            }
        }

        /// <summary>
        /// Starts a local offline demo hotel immediately using <see cref="LocalDemoHotelDataProvider"/>.
        /// </summary>
        public CommandResult StartLocalDemoGame(
            string propertyId = LocalDemoHotelDataProvider.DemoMunichId,
            ulong seed = 42UL,
            PropertyStartMode? startMode = null,
            SimulationSpeed initialSpeed = SimulationSpeed.Normal1x,
            DifficultyPreset? difficulty = null)
        {
            if (_facade == null || _localDemoProvider == null)
            {
                return CommandResult.Fail("NOT_INITIALIZED", "GameBootstrap is not initialized.");
            }

            string targetId = string.IsNullOrWhiteSpace(propertyId)
                ? LocalDemoHotelDataProvider.DemoMunichId
                : propertyId;

            // LocalDemoHotelDataProvider is purely in-memory and returns completed tasks synchronously.
            ProviderResult<PropertySnapshot> snapshotResult = _localDemoProvider
                .GetPropertySnapshotAsync(targetId, new PropertyImportOptions())
                .GetAwaiter()
                .GetResult();

            if (!snapshotResult.IsSuccess || snapshotResult.Value == null)
            {
                string msg = snapshotResult.Message ?? "Failed to load local demo property.";
                Debug.LogError("[Hotelium] " + msg);
                return CommandResult.Fail("DEMO_LOAD_FAILED", msg);
            }

            // Cache snapshot so offline property browser lists it immediately.
            _snapshotCache.SaveAsync(snapshotResult.Value);

            CommandResult startResult = _facade.StartNewGameFromSnapshot(
                snapshotResult.Value,
                seed,
                startMode ?? _defaultStartMode,
                initialSpeed,
                includeStarterTeam: true,
                seedOpeningArrivals: true,
                difficulty: difficulty ?? _defaultDifficulty);

            if (!startResult.IsSuccess)
            {
                Debug.LogError("[Hotelium] Failed to start demo hotel: " + startResult.ErrorMessage);
            }

            return startResult;
        }

        private void OnDestroy()
        {
            if (_facade != null)
            {
                _facade.Dispose();
                _facade = null;
            }

            if (_apaleoProvider != null)
            {
                _apaleoProvider.Dispose();
                _apaleoProvider = null;
            }

            if (Instance == this)
            {
                Instance = null;
            }
        }

        private static void EnsureDefaultCameraAndLighting()
        {
            UnityEngine.Camera mainCam = UnityEngine.Camera.main;
            if (mainCam == null)
            {
                var camGo = new GameObject("Main Camera");
                camGo.tag = "MainCamera";
                mainCam = camGo.AddComponent<UnityEngine.Camera>();
                mainCam.clearFlags = RenderSettings.skybox != null
                    ? CameraClearFlags.Skybox
                    : CameraClearFlags.SolidColor;
                mainCam.backgroundColor = RoomPalette.SkyDayColor;
                mainCam.nearClipPlane = 0.2f;
                mainCam.farClipPlane = 200f;
                mainCam.fieldOfView = 38f;
            }

            if (mainCam.GetComponent<IsometricCameraController>() == null)
            {
                mainCam.gameObject.AddComponent<IsometricCameraController>();
            }

            if (FindAnyObjectByType<Light>() == null)
            {
                var lightGo = new GameObject("Directional Light");
                var light = lightGo.AddComponent<Light>();
                light.type = LightType.Directional;
                light.color = RoomPalette.SunDayColor;
                light.intensity = 1.2f;
                light.shadows = LightShadows.Soft;
                lightGo.transform.rotation = Quaternion.Euler(38f, -35f, 0f);
            }

            RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Trilight;
            RenderSettings.ambientSkyColor = RoomPalette.CoolAmbientSkyColor;
            RenderSettings.ambientEquatorColor = RoomPalette.WarmEquatorColor;
            RenderSettings.ambientGroundColor = RoomPalette.GroundBounceColor;
        }

        private static void EnsureEventSystem()
        {
            if (FindAnyObjectByType<EventSystem>() != null)
            {
                return;
            }

            var esGo = new GameObject("EventSystem");
            esGo.AddComponent<EventSystem>();
            esGo.AddComponent<StandaloneInputModule>();
        }
    }
}
