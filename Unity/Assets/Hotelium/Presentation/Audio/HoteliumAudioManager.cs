using System;
using System.Collections.Generic;
using Hotelium.Application.Common;
using Hotelium.Domain.Common;
using Hotelium.Domain.Events;
using Hotelium.Presentation.Bootstrap;
using UnityEngine;

namespace Hotelium.Presentation.Audio
{
    /// <summary>
    /// Procedural game audio engine for Hotelium.
    /// Synthesizes all ambient and SFX clips at runtime, applies headless Music/SFX/Mute gain scaling
    /// persisted in PlayerPrefs, and subscribes to domain events for gameplay feedback.
    /// </summary>
    public sealed class HoteliumAudioManager : MonoBehaviour
    {
        private const string PrefMusicVol = "Hotelium.MusicVol";
        private const string PrefSfxVol = "Hotelium.SfxVol";
        private const string PrefMuted = "Hotelium.Muted";

        private const float DefaultMusicVol = 0.45f;
        private const float DefaultSfxVol = 0.75f;
        private const int SfxPoolSize = 12;
        private const float TransactionCooldownSeconds = 0.45f;
        private const float DefaultCueCooldownSeconds = 0.06f;

        private sealed class SfxChannel
        {
            public AudioSource Source;
            public float BaseVolume;
            public float StartedAt;
        }

        public static HoteliumAudioManager Instance { get; private set; }

        public float MusicVolume { get; private set; }
        public float SfxVolume { get; private set; }
        public bool Muted { get; private set; }

        public event Action OnAudioSettingsChanged;

        private readonly Dictionary<string, float> _lastPlayedTime = new Dictionary<string, float>(StringComparer.Ordinal);
        private readonly List<IDisposable> _eventSubscriptions = new List<IDisposable>();
        private readonly List<SfxChannel> _sfxPool = new List<SfxChannel>(SfxPoolSize);

        private Dictionary<string, ProceduralAudioSynth.CueData> _cues;
        private GameObject _channelsRoot;
        private AudioSource _ambientSource;
        private float _ambientBaseVolume = 0.08f;
        private float _lastTransactionTime = -10f;
        private GameBootstrap _boundBootstrap;
        private IGameApplicationService _boundGame;
        private bool _initialized;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void EnsureInstance()
        {
            if (Instance != null || FindAnyObjectByType<HoteliumAudioManager>() != null)
            {
                return;
            }

            GameBootstrap bootstrap = GameBootstrap.Instance != null
                ? GameBootstrap.Instance
                : FindAnyObjectByType<GameBootstrap>();

            GameObject host = bootstrap != null ? bootstrap.gameObject : new GameObject("HoteliumAudio");
            if (bootstrap == null)
            {
                DontDestroyOnLoad(host);
            }

            host.AddComponent<HoteliumAudioManager>();
        }

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(this);
                return;
            }

            Instance = this;
            InitializeAudioEngine();
        }

        private void OnEnable()
        {
            TryBindGameEvents();
        }

        private void Start()
        {
            EnsureAudioListener();
            StartAmbientLoop();
            TryBindGameEvents();
        }

        private void Update()
        {
            if (_boundGame == null)
            {
                TryBindGameEvents();
            }
        }

        private void OnDisable()
        {
            UnbindGameEvents();
        }

        private void OnDestroy()
        {
            UnbindGameEvents();

            if (_cues != null)
            {
                foreach (KeyValuePair<string, ProceduralAudioSynth.CueData> kvp in _cues)
                {
                    if (kvp.Value != null && kvp.Value.Clip != null)
                    {
                        if (UnityEngine.Application.isPlaying)
                        {
                            Destroy(kvp.Value.Clip);
                        }
                        else
                        {
                            DestroyImmediate(kvp.Value.Clip);
                        }
                    }
                }

                _cues.Clear();
            }

            if (_channelsRoot != null)
            {
                if (UnityEngine.Application.isPlaying)
                {
                    Destroy(_channelsRoot);
                }
                else
                {
                    DestroyImmediate(_channelsRoot);
                }

                _channelsRoot = null;
            }

            if (Instance == this)
            {
                Instance = null;
            }
        }

        public void SetMusicVolume(float value)
        {
            float clamped = Mathf.Clamp01(value);
            if (Mathf.Approximately(MusicVolume, clamped))
            {
                return;
            }

            MusicVolume = clamped;
            PlayerPrefs.SetFloat(PrefMusicVol, MusicVolume);
            PlayerPrefs.Save();
            ApplyVolumes();
            NotifySettingsChanged();
        }

        public void SetSfxVolume(float value)
        {
            float clamped = Mathf.Clamp01(value);
            if (Mathf.Approximately(SfxVolume, clamped))
            {
                return;
            }

            SfxVolume = clamped;
            PlayerPrefs.SetFloat(PrefSfxVol, SfxVolume);
            PlayerPrefs.Save();
            ApplyVolumes();
            NotifySettingsChanged();
        }

        public void ToggleMute()
        {
            Muted = !Muted;
            PlayerPrefs.SetInt(PrefMuted, Muted ? 1 : 0);
            PlayerPrefs.Save();
            ApplyVolumes();
            NotifySettingsChanged();
        }

        public void PlayUiClick()
        {
            PlayCue("ui_click", 0.08f);
        }

        public void PlayUiHover()
        {
            PlayCue("ui_hover", 0.04f);
        }

        public void PlayError()
        {
            PlayCue("alert_warn", 0.02f);
        }

        public void PlayCue(string cueKey, float pitchJitter = 0.06f)
        {
            if (string.IsNullOrEmpty(cueKey))
            {
                return;
            }

            if (!_initialized)
            {
                InitializeAudioEngine();
            }

            string resolvedKey = string.Equals(cueKey, "error", StringComparison.Ordinal)
                ? "alert_warn"
                : cueKey;

            if (!_cues.TryGetValue(resolvedKey, out ProceduralAudioSynth.CueData cue) || cue.Clip == null)
            {
                return;
            }

            if (cue.IsLoop)
            {
                if (_ambientSource != null)
                {
                    _ambientSource.clip = cue.Clip;
                    _ambientBaseVolume = cue.BaseVolume;
                    _ambientSource.volume = EffectiveMusicGain();
                    if (!_ambientSource.isPlaying)
                    {
                        _ambientSource.Play();
                    }
                }

                return;
            }

            float now = Time.unscaledTime;
            if (_lastPlayedTime.TryGetValue(resolvedKey, out float prevTime) &&
                (now - prevTime) < DefaultCueCooldownSeconds)
            {
                return;
            }

            _lastPlayedTime[resolvedKey] = now;

            SfxChannel channel = AcquireSfxChannel();
            if (channel == null || channel.Source == null)
            {
                return;
            }

            float jitter = Mathf.Max(0f, pitchJitter);
            channel.BaseVolume = cue.BaseVolume;
            channel.StartedAt = now;
            channel.Source.clip = cue.Clip;
            channel.Source.pitch = jitter > 0f
                ? 1f + UnityEngine.Random.Range(-jitter, jitter)
                : 1f;
            channel.Source.volume = EffectiveSfxGain(cue.BaseVolume);
            channel.Source.Play();
        }

        private void InitializeAudioEngine()
        {
            if (_initialized)
            {
                return;
            }

            _initialized = true;

            MusicVolume = Mathf.Clamp01(PlayerPrefs.GetFloat(PrefMusicVol, DefaultMusicVol));
            SfxVolume = Mathf.Clamp01(PlayerPrefs.GetFloat(PrefSfxVol, DefaultSfxVol));
            Muted = PlayerPrefs.GetInt(PrefMuted, 0) != 0;

            _cues = ProceduralAudioSynth.BuildAllCues();

            _channelsRoot = new GameObject("HoteliumAudioChannels");
            _channelsRoot.transform.SetParent(transform, false);

            _ambientSource = _channelsRoot.AddComponent<AudioSource>();
            _ambientSource.playOnAwake = false;
            _ambientSource.loop = true;
            _ambientSource.spatialBlend = 0f;
            _ambientSource.priority = 64;

            if (_cues.TryGetValue("ambient_lobby_loop", out ProceduralAudioSynth.CueData ambientCue))
            {
                _ambientSource.clip = ambientCue.Clip;
                _ambientBaseVolume = ambientCue.BaseVolume;
            }

            for (int i = 0; i < SfxPoolSize; i++)
            {
                AudioSource src = _channelsRoot.AddComponent<AudioSource>();
                src.playOnAwake = false;
                src.loop = false;
                src.spatialBlend = 0f;
                src.priority = 128;
                _sfxPool.Add(new SfxChannel
                {
                    Source = src,
                    BaseVolume = 1f,
                    StartedAt = -1f
                });
            }

            EnsureAudioListener();
            ApplyVolumes();
        }

        private void StartAmbientLoop()
        {
            if (_ambientSource != null && _ambientSource.clip != null && !_ambientSource.isPlaying)
            {
                _ambientSource.volume = EffectiveMusicGain();
                _ambientSource.Play();
            }
        }

        private void EnsureAudioListener()
        {
            if (FindAnyObjectByType<AudioListener>() != null)
            {
                return;
            }

            UnityEngine.Camera mainCam = UnityEngine.Camera.main;
            GameObject target = mainCam != null ? mainCam.gameObject : gameObject;
            target.AddComponent<AudioListener>();
        }

        private SfxChannel AcquireSfxChannel()
        {
            SfxChannel oldest = null;
            for (int i = 0; i < _sfxPool.Count; i++)
            {
                SfxChannel ch = _sfxPool[i];
                if (!ch.Source.isPlaying)
                {
                    return ch;
                }

                if (oldest == null || ch.StartedAt < oldest.StartedAt)
                {
                    oldest = ch;
                }
            }

            return oldest;
        }

        private float EffectiveMusicGain()
        {
            return Muted ? 0f : _ambientBaseVolume * MusicVolume;
        }

        private float EffectiveSfxGain(float baseVolume)
        {
            return Muted ? 0f : baseVolume * SfxVolume;
        }

        private void ApplyVolumes()
        {
            if (_ambientSource != null)
            {
                _ambientSource.volume = EffectiveMusicGain();
            }

            for (int i = 0; i < _sfxPool.Count; i++)
            {
                SfxChannel ch = _sfxPool[i];
                if (ch.Source != null && ch.Source.isPlaying)
                {
                    ch.Source.volume = EffectiveSfxGain(ch.BaseVolume);
                }
            }
        }

        private void NotifySettingsChanged()
        {
            Action handler = OnAudioSettingsChanged;
            if (handler != null)
            {
                handler();
            }
        }

        private void TryBindGameEvents()
        {
            GameBootstrap bootstrap = GameBootstrap.Instance != null
                ? GameBootstrap.Instance
                : FindAnyObjectByType<GameBootstrap>();

            if (bootstrap == null)
            {
                return;
            }

            if (!ReferenceEquals(_boundBootstrap, bootstrap))
            {
                if (_boundBootstrap != null)
                {
                    _boundBootstrap.OnGameInitialized -= HandleGameInitialized;
                }

                _boundBootstrap = bootstrap;
                _boundBootstrap.OnGameInitialized += HandleGameInitialized;
            }

            BindToGame(bootstrap.Game);
        }

        private void HandleGameInitialized(IGameApplicationService game)
        {
            BindToGame(game);
        }

        private void BindToGame(IGameApplicationService game)
        {
            if (game == null || game.Events == null || ReferenceEquals(game, _boundGame))
            {
                return;
            }

            ClearEventSubscriptions();
            _boundGame = game;

            _eventSubscriptions.Add(game.Events.Subscribe<RoomPlacedEvent>(OnRoomPlaced));
            _eventSubscriptions.Add(game.Events.Subscribe<RoomDemolishedEvent>(OnRoomDemolished));
            _eventSubscriptions.Add(game.Events.Subscribe<FurniturePlacedEvent>(OnFurniturePlaced));
            _eventSubscriptions.Add(game.Events.Subscribe<FurnitureRemovedEvent>(OnFurnitureRemoved));
            _eventSubscriptions.Add(game.Events.Subscribe<GuestCheckedInEvent>(OnGuestCheckedIn));
            _eventSubscriptions.Add(game.Events.Subscribe<GuestCheckedOutEvent>(OnGuestCheckedOut));
            _eventSubscriptions.Add(game.Events.Subscribe<TaskCompletedEvent>(OnTaskCompleted));
            _eventSubscriptions.Add(game.Events.Subscribe<TierUnlockedEvent>(OnTierUnlocked));
            _eventSubscriptions.Add(game.Events.Subscribe<EmployeeLowMoraleWarningEvent>(OnEmployeeLowMorale));
            _eventSubscriptions.Add(game.Events.Subscribe<EmployeeRaiseGivenEvent>(OnEmployeeRaiseGiven));
            _eventSubscriptions.Add(game.Events.Subscribe<TransactionRecordedEvent>(OnTransactionRecorded));
            _eventSubscriptions.Add(game.Events.Subscribe<BankruptcyTriggeredEvent>(OnBankruptcyTriggered));
        }

        private void UnbindGameEvents()
        {
            if (_boundBootstrap != null)
            {
                _boundBootstrap.OnGameInitialized -= HandleGameInitialized;
                _boundBootstrap = null;
            }

            ClearEventSubscriptions();
            _boundGame = null;
        }

        private void ClearEventSubscriptions()
        {
            for (int i = 0; i < _eventSubscriptions.Count; i++)
            {
                _eventSubscriptions[i].Dispose();
            }

            _eventSubscriptions.Clear();
        }

        private void OnRoomPlaced(RoomPlacedEvent evt)
        {
            if (Time.timeSinceLevelLoad < 0.8f)
            {
                return;
            }

            PlayCue("build_place");
        }

        private void OnRoomDemolished(RoomDemolishedEvent evt)
        {
            PlayCue("demolish");
        }

        private void OnFurniturePlaced(FurniturePlacedEvent evt)
        {
            PlayCue("build_place");
        }

        private void OnFurnitureRemoved(FurnitureRemovedEvent evt)
        {
            PlayCue("demolish");
        }

        private void OnGuestCheckedIn(GuestCheckedInEvent evt)
        {
            PlayCue("checkin_bell", 0.04f);
        }

        private void OnGuestCheckedOut(GuestCheckedOutEvent evt)
        {
            PlayCue("guest_review", 0.05f);
        }

        private void OnTaskCompleted(TaskCompletedEvent evt)
        {
            switch (evt.TaskType)
            {
                case OperationalTaskType.Cleaning:
                case OperationalTaskType.Inspection:
                    PlayCue("clean_sparkle");
                    break;

                case OperationalTaskType.MinorRepair:
                case OperationalTaskType.OutOfOrderRepair:
                    PlayCue("repair_wrench");
                    break;
            }
        }

        private void OnTierUnlocked(TierUnlockedEvent evt)
        {
            PlayCue("tier_unlock", 0.02f);
        }

        private void OnEmployeeLowMorale(EmployeeLowMoraleWarningEvent evt)
        {
            PlayCue("alert_warn", 0.02f);
        }

        private void OnEmployeeRaiseGiven(EmployeeRaiseGivenEvent evt)
        {
            PlayCue("clean_sparkle", 0.04f);
        }

        private void OnTransactionRecorded(TransactionRecordedEvent evt)
        {
            if (evt.SignedAmount.IsZero)
            {
                return;
            }

            float now = Time.unscaledTime;
            if ((now - _lastTransactionTime) < TransactionCooldownSeconds)
            {
                return;
            }

            _lastTransactionTime = now;
            PlayCue(evt.SignedAmount.IsPositive ? "cash_in" : "cash_out", 0.04f);
        }

        private void OnBankruptcyTriggered(BankruptcyTriggeredEvent evt)
        {
            PlayCue("alert_warn", 0f);
        }
    }
}
