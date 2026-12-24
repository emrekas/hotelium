using System;
using System.Collections.Generic;
using Hotelium.Application.Common;
using Hotelium.Application.Events;
using Hotelium.Application.Queries;
using Hotelium.Domain.Common;
using Hotelium.Domain.Events;
using Hotelium.Presentation.Bootstrap;
using Hotelium.Simulation.Clock;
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
        private const int MaxConcurrentPerCue = 2;
        private const float TransactionCooldownSeconds = 0.45f;
        private const float DefaultCueCooldownSeconds = 0.06f;
        private const float Fast2xCooldownScale = 1.6f;
        private const float VeryFast4xCooldownScale = 2.4f;
        private const float ComboWindowSeconds = 1.8f;
        private const float ComboPitchStep = 0.04f;
        private const float ComboPitchMaxOffset = 0.24f;
        private const int MaxComboSteps = 6;
        private const float DuckMinGain = 0.40f;
        private const float DuckAttackSeconds = 0.06f;
        private const float DuckHoldSeconds = 1.20f;
        private const float DuckReleaseSeconds = 0.35f;

        private sealed class SfxChannel
        {
            public AudioSource Source;
            public string CueKey;
            public int Priority;
            public bool DuckExempt;
            public float BaseVolume;
            public float StartedAt;
        }

        private sealed class ComboState
        {
            public int Step;
            public float LastTriggeredAt;
        }

        public static HoteliumAudioManager Instance { get; private set; }

        public float MusicVolume { get; private set; }
        public float SfxVolume { get; private set; }
        public bool Muted { get; private set; }

        public event Action OnAudioSettingsChanged;

        private readonly Dictionary<string, float> _lastPlayedTime = new Dictionary<string, float>(StringComparer.Ordinal);
        private readonly Dictionary<string, ComboState> _comboStates = new Dictionary<string, ComboState>(StringComparer.Ordinal);
        private readonly List<IDisposable> _eventSubscriptions = new List<IDisposable>();
        private readonly List<SfxChannel> _sfxPool = new List<SfxChannel>(SfxPoolSize);

        private Dictionary<string, ProceduralAudioSynth.CueData> _cues;
        private GameObject _channelsRoot;
        private AudioSource _ambientSource;
        private float _ambientBaseVolume = 0.08f;
        private float _lastTransactionTime = -10f;
        private SimulationSpeed _currentSpeed = SimulationSpeed.Normal1x;
        private float _duckFactor = 1f;
        private float _duckHoldUntil = -10f;
        private bool _isDucking;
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

            if (_isDucking)
            {
                UpdateDucking();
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

        public void PlayUndoTick()
        {
            PlayCue("undo_tick", 0.04f);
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
                    _ambientSource.volume = EffectiveMusicGain() * _duckFactor;
                    if (!_ambientSource.isPlaying)
                    {
                        _ambientSource.Play();
                    }
                }

                return;
            }

            float now = Time.unscaledTime;
            float cooldown = DefaultCueCooldownSeconds * GetCueCooldownScale(resolvedKey, cue.Priority);
            if (_lastPlayedTime.TryGetValue(resolvedKey, out float prevTime) &&
                (now - prevTime) < cooldown)
            {
                return;
            }

            SfxChannel channel = AcquireSfxChannel(resolvedKey, cue.Priority);
            if (channel == null || channel.Source == null)
            {
                return;
            }

            _lastPlayedTime[resolvedKey] = now;

            if (IsDuckTriggerCue(resolvedKey))
            {
                TriggerDucking(now);
            }

            bool duckExempt = cue.Priority >= ProceduralAudioSynth.PriorityAlert;
            float comboOffset = ComputeComboPitchOffset(resolvedKey, now);
            float jitter = Mathf.Max(0f, pitchJitter);
            if (comboOffset > 0f)
            {
                jitter = Mathf.Min(jitter, 0.015f);
            }

            float pitchDelta = jitter > 0f
                ? UnityEngine.Random.Range(-jitter, jitter)
                : 0f;

            channel.CueKey = resolvedKey;
            channel.Priority = cue.Priority;
            channel.DuckExempt = duckExempt;
            channel.BaseVolume = cue.BaseVolume;
            channel.StartedAt = now;
            channel.Source.clip = cue.Clip;
            channel.Source.priority = Mathf.Clamp(128 - cue.Priority * 16, 48, 128);
            channel.Source.pitch = Mathf.Clamp(1f + comboOffset + pitchDelta, 0.5f, 2f);
            channel.Source.volume = EffectiveSfxGain(cue.BaseVolume) * (duckExempt ? 1f : _duckFactor);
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

        private SfxChannel AcquireSfxChannel(string cueKey, int incomingPriority)
        {
            int activeSameCue = 0;
            SfxChannel oldestSameCue = null;
            SfxChannel firstIdle = null;
            SfxChannel lowestPriorityActive = null;

            for (int i = 0; i < _sfxPool.Count; i++)
            {
                SfxChannel ch = _sfxPool[i];
                if (ch.Source == null)
                {
                    continue;
                }

                if (!ch.Source.isPlaying)
                {
                    if (firstIdle == null)
                    {
                        firstIdle = ch;
                    }

                    continue;
                }

                if (string.Equals(ch.CueKey, cueKey, StringComparison.Ordinal))
                {
                    activeSameCue++;
                    if (oldestSameCue == null || ch.StartedAt < oldestSameCue.StartedAt)
                    {
                        oldestSameCue = ch;
                    }
                }

                if (lowestPriorityActive == null ||
                    ch.Priority < lowestPriorityActive.Priority ||
                    (ch.Priority == lowestPriorityActive.Priority && ch.StartedAt < lowestPriorityActive.StartedAt))
                {
                    lowestPriorityActive = ch;
                }
            }

            if (activeSameCue >= MaxConcurrentPerCue && oldestSameCue != null)
            {
                oldestSameCue.Source.Stop();
                return oldestSameCue;
            }

            if (firstIdle != null)
            {
                return firstIdle;
            }

            if (lowestPriorityActive != null && lowestPriorityActive.Priority <= incomingPriority)
            {
                lowestPriorityActive.Source.Stop();
                return lowestPriorityActive;
            }

            return null;
        }

        private float GetSpeedCooldownScale()
        {
            switch (_currentSpeed)
            {
                case SimulationSpeed.Fast2x:
                    return Fast2xCooldownScale;
                case SimulationSpeed.VeryFast4x:
                    return VeryFast4xCooldownScale;
                default:
                    return 1f;
            }
        }

        private float GetCueCooldownScale(string cueKey, int priority)
        {
            if (IsUiCue(cueKey) || priority >= ProceduralAudioSynth.PriorityFanfare)
            {
                return 1f;
            }

            return GetSpeedCooldownScale();
        }

        private static bool IsUiCue(string cueKey)
        {
            return string.Equals(cueKey, "ui_click", StringComparison.Ordinal) ||
                   string.Equals(cueKey, "ui_hover", StringComparison.Ordinal) ||
                   string.Equals(cueKey, "undo_tick", StringComparison.Ordinal);
        }

        private static bool IsComboCue(string cueKey)
        {
            return string.Equals(cueKey, "build_place", StringComparison.Ordinal) ||
                   string.Equals(cueKey, "cash_in", StringComparison.Ordinal) ||
                   string.Equals(cueKey, "clean_sparkle", StringComparison.Ordinal);
        }

        private static bool IsDuckTriggerCue(string cueKey)
        {
            return string.Equals(cueKey, "tier_unlock", StringComparison.Ordinal) ||
                   string.Equals(cueKey, "critic_reveal", StringComparison.Ordinal);
        }

        private float ComputeComboPitchOffset(string cueKey, float now)
        {
            if (!IsComboCue(cueKey))
            {
                return 0f;
            }

            if (!_comboStates.TryGetValue(cueKey, out ComboState state))
            {
                state = new ComboState
                {
                    Step = 0,
                    LastTriggeredAt = now
                };
                _comboStates[cueKey] = state;
                return 0f;
            }

            if ((now - state.LastTriggeredAt) > ComboWindowSeconds)
            {
                state.Step = 0;
            }
            else
            {
                state.Step = Mathf.Min(state.Step + 1, MaxComboSteps);
            }

            state.LastTriggeredAt = now;
            return Mathf.Min(state.Step * ComboPitchStep, ComboPitchMaxOffset);
        }

        private void TriggerDucking(float now)
        {
            float targetEnd = now + DuckHoldSeconds;
            if (targetEnd > _duckHoldUntil)
            {
                _duckHoldUntil = targetEnd;
            }

            _isDucking = true;
        }

        private void UpdateDucking()
        {
            float now = Time.unscaledTime;
            float dt = Time.unscaledDeltaTime;

            if (now < _duckHoldUntil)
            {
                float attackRate = (1f - DuckMinGain) / DuckAttackSeconds;
                _duckFactor = Mathf.MoveTowards(_duckFactor, DuckMinGain, attackRate * dt);
            }
            else
            {
                float releaseRate = (1f - DuckMinGain) / DuckReleaseSeconds;
                _duckFactor = Mathf.MoveTowards(_duckFactor, 1f, releaseRate * dt);
                if (Mathf.Approximately(_duckFactor, 1f))
                {
                    _duckFactor = 1f;
                    _isDucking = false;
                }
            }

            ApplyVolumes();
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
                _ambientSource.volume = EffectiveMusicGain() * _duckFactor;
            }

            for (int i = 0; i < _sfxPool.Count; i++)
            {
                SfxChannel ch = _sfxPool[i];
                if (ch.Source != null && ch.Source.isPlaying)
                {
                    float duck = ch.DuckExempt ? 1f : _duckFactor;
                    ch.Source.volume = EffectiveSfxGain(ch.BaseVolume) * duck;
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
            RefreshSpeedFromBoundGame();

            AddSubscription(game.Events.Subscribe<SimulationSpeedChangedEvent>(OnSimulationSpeedChanged));
            AddSubscription(game.Events.Subscribe<GameStartedEvent>(_ => RefreshSpeedFromBoundGame()));
            AddSubscription(game.Events.Subscribe<GameLoadedEvent>(_ => RefreshSpeedFromBoundGame()));
            AddSubscription(game.Events.Subscribe<RoomPlacedEvent>(OnRoomPlaced));
            AddSubscription(game.Events.Subscribe<RoomDemolishedEvent>(OnRoomDemolished));
            AddSubscription(game.Events.Subscribe<FurniturePlacedEvent>(OnFurniturePlaced));
            AddSubscription(game.Events.Subscribe<FurnitureRemovedEvent>(OnFurnitureRemoved));
            AddSubscription(game.Events.Subscribe<GuestCheckedInEvent>(OnGuestCheckedIn));
            AddSubscription(game.Events.Subscribe<GuestCheckedOutEvent>(OnGuestCheckedOut));
            AddSubscription(game.Events.Subscribe<TaskCompletedEvent>(OnTaskCompleted));
            AddSubscription(game.Events.Subscribe<TierUnlockedEvent>(OnTierUnlocked));
            AddSubscription(game.Events.Subscribe<CriticRevealedEvent>(OnCriticRevealed));
            AddSubscription(game.Events.Subscribe<IncidentSpawnedEvent>(OnIncidentSpawned));
            AddSubscription(game.Events.Subscribe<IncidentResolvedEvent>(OnIncidentResolved));
            AddSubscription(game.Events.Subscribe<IncidentEscalatedEvent>(OnIncidentEscalated));
            AddSubscription(game.Events.Subscribe<RoomTemplateSavedEvent>(OnRoomTemplateSaved));
            AddSubscription(game.Events.Subscribe<EmployeeLowMoraleWarningEvent>(OnEmployeeLowMorale));
            AddSubscription(game.Events.Subscribe<EmployeeRaiseGivenEvent>(OnEmployeeRaiseGiven));
            AddSubscription(game.Events.Subscribe<TransactionRecordedEvent>(OnTransactionRecorded));
            AddSubscription(game.Events.Subscribe<BankruptcyTriggeredEvent>(OnBankruptcyTriggered));
        }

        private void AddSubscription(IDisposable subscription)
        {
            if (subscription != null)
            {
                _eventSubscriptions.Add(subscription);
            }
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
            _currentSpeed = SimulationSpeed.Normal1x;
        }

        private void ClearEventSubscriptions()
        {
            for (int i = 0; i < _eventSubscriptions.Count; i++)
            {
                if (_eventSubscriptions[i] != null)
                {
                    _eventSubscriptions[i].Dispose();
                }
            }

            _eventSubscriptions.Clear();
        }

        private void RefreshSpeedFromBoundGame()
        {
            if (_boundGame == null || !_boundGame.HasActiveGame)
            {
                _currentSpeed = SimulationSpeed.Normal1x;
                return;
            }

            KpiSummaryDto kpi = _boundGame.GetKpiSummary();
            _currentSpeed = kpi != null ? kpi.SimulationSpeed : SimulationSpeed.Normal1x;
        }

        private void OnSimulationSpeedChanged(SimulationSpeedChangedEvent evt)
        {
            if (evt == null)
            {
                return;
            }

            _currentSpeed = evt.NewSpeed;
        }

        private void OnRoomPlaced(RoomPlacedEvent evt)
        {
            if (evt == null || Time.timeSinceLevelLoad < 0.8f)
            {
                return;
            }

            PlayCue("build_place");
        }

        private void OnRoomDemolished(RoomDemolishedEvent evt)
        {
            if (evt == null)
            {
                return;
            }

            PlayCue("demolish");
        }

        private void OnFurniturePlaced(FurniturePlacedEvent evt)
        {
            if (evt == null)
            {
                return;
            }

            PlayCue("build_place");
        }

        private void OnFurnitureRemoved(FurnitureRemovedEvent evt)
        {
            if (evt == null)
            {
                return;
            }

            PlayCue("demolish");
        }

        private void OnGuestCheckedIn(GuestCheckedInEvent evt)
        {
            if (evt == null)
            {
                return;
            }

            PlayCue("checkin_bell", 0.04f);
        }

        private void OnGuestCheckedOut(GuestCheckedOutEvent evt)
        {
            if (evt == null)
            {
                return;
            }

            PlayCue("guest_review", 0.05f);
        }

        private void OnTaskCompleted(TaskCompletedEvent evt)
        {
            if (evt == null)
            {
                return;
            }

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
            if (evt == null)
            {
                return;
            }

            PlayCue("tier_unlock", 0.02f);
        }

        private void OnCriticRevealed(CriticRevealedEvent evt)
        {
            if (evt == null)
            {
                return;
            }

            PlayCue("critic_reveal", 0.02f);
        }

        private void OnIncidentSpawned(IncidentSpawnedEvent evt)
        {
            if (evt == null)
            {
                return;
            }

            PlayCue("incident_alert", 0.03f);
        }

        private void OnIncidentResolved(IncidentResolvedEvent evt)
        {
            if (evt == null)
            {
                return;
            }

            PlayCue("incident_resolved", 0.04f);
        }

        private void OnIncidentEscalated(IncidentEscalatedEvent evt)
        {
            if (evt == null)
            {
                return;
            }

            PlayCue("alert_warn", 0.02f);
        }

        private void OnRoomTemplateSaved(RoomTemplateSavedEvent evt)
        {
            if (evt == null)
            {
                return;
            }

            PlayCue("clean_sparkle", 0.04f);
        }

        private void OnEmployeeLowMorale(EmployeeLowMoraleWarningEvent evt)
        {
            if (evt == null)
            {
                return;
            }

            PlayCue("alert_warn", 0.02f);
        }

        private void OnEmployeeRaiseGiven(EmployeeRaiseGivenEvent evt)
        {
            if (evt == null)
            {
                return;
            }

            PlayCue("clean_sparkle", 0.04f);
        }

        private void OnTransactionRecorded(TransactionRecordedEvent evt)
        {
            if (evt == null || evt.SignedAmount.IsZero)
            {
                return;
            }

            float now = Time.unscaledTime;
            float cooldown = TransactionCooldownSeconds * GetSpeedCooldownScale();
            if ((now - _lastTransactionTime) < cooldown)
            {
                return;
            }

            _lastTransactionTime = now;
            PlayCue(evt.SignedAmount.IsPositive ? "cash_in" : "cash_out", 0.04f);
        }

        private void OnBankruptcyTriggered(BankruptcyTriggeredEvent evt)
        {
            if (evt == null)
            {
                return;
            }

            PlayCue("alert_warn", 0f);
        }
    }
}
