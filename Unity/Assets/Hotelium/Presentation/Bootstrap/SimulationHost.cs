using System;
using System.Collections.Generic;
using Hotelium.Application.Common;
using Hotelium.Application.Events;
using Hotelium.Application.Queries;
using Hotelium.Domain.Common;
using Hotelium.Presentation.Build;
using Hotelium.Presentation.World;
using Hotelium.Simulation.Clock;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Hotelium.Presentation.Bootstrap
{
    /// <summary>
    /// Drives the pure .NET simulation clock from Unity's Update loop and coalesces
    /// domain/application events into a single per-frame <see cref="OnStateDirty"/> signal in LateUpdate.
    /// </summary>
    [DefaultExecutionOrder(-50)]
    public sealed class SimulationHost : MonoBehaviour
    {
        [SerializeField] private GameBootstrap _bootstrap;
        [SerializeField] private OverlayController _overlayController;
        [SerializeField] private BuildToolController _buildToolController;
        [SerializeField] private HotelWorldView _worldView;
        [SerializeField] private bool _allowHotkeys = true;

        private readonly List<IDisposable> _subscriptions = new List<IDisposable>();
        private IGameApplicationService _boundGame;
        private bool _isDirty = true;

        public GameBootstrap Bootstrap
        {
            get { return _bootstrap; }
        }

        public IGameApplicationService Game
        {
            get { return _bootstrap != null ? _bootstrap.Game : null; }
        }

        public bool AllowHotkeys
        {
            get { return _allowHotkeys; }
            set { _allowHotkeys = value; }
        }

        public bool IsGameplayBlocked { get; private set; }

        public void SetGameplayBlocked(bool blocked)
        {
            IsGameplayBlocked = blocked;
        }

        /// <summary>
        /// Coalesced once-per-frame notification raised in LateUpdate when simulation state changed.
        /// UI panels and world views should subscribe here to avoid redundant rebuilds.
        /// </summary>
        public event Action OnStateDirty;

        /// <summary>
        /// Raised when the player presses Escape (and hotkeys are enabled / no text field is focused).
        /// </summary>
        public event Action OnEscapePressed;

        /// <summary>
        /// Raised when the simulation returns <see cref="TickResultDto.RequiresAutoPause"/>.
        /// SimulationHost pauses speed before raising this event.
        /// </summary>
        public event Action<TickResultDto> OnAutoPauseTriggered;

        private void Awake()
        {
            if (_bootstrap == null)
            {
                _bootstrap = GetComponent<GameBootstrap>();
                if (_bootstrap == null)
                {
                    _bootstrap = FindAnyObjectByType<GameBootstrap>();
                }
            }
        }

        private void OnEnable()
        {
            TryBindEvents();
            if (_bootstrap != null)
            {
                _bootstrap.OnGameInitialized += HandleGameInitialized;
            }
        }

        private void OnDisable()
        {
            if (_bootstrap != null)
            {
                _bootstrap.OnGameInitialized -= HandleGameInitialized;
            }

            UnbindEvents();
        }

        private void Update()
        {
            if (_boundGame == null)
            {
                TryBindEvents();
            }

            IGameApplicationService game = Game;
            if (game == null)
            {
                return;
            }

            if (_allowHotkeys && !IsTextInputFocused())
            {
                if (Input.GetKeyDown(KeyCode.Escape))
                {
                    Action escapeHandler = OnEscapePressed;
                    if (escapeHandler != null)
                    {
                        escapeHandler();
                    }
                }

                if (!IsGameplayBlocked)
                {
                    HandleHotkeys(game);
                }
            }

            if (IsGameplayBlocked)
            {
                return;
            }

            if (game.HasActiveGame)
            {
                TickResultDto result = game.Advance(Time.deltaTime);
                if (result.RequiresAutoPause && !result.StoppedDueToBankruptcy)
                {
                    game.SetSpeed(SimulationSpeed.Paused);
                    _isDirty = true;
                    Action<TickResultDto> pauseHandler = OnAutoPauseTriggered;
                    if (pauseHandler != null)
                    {
                        pauseHandler(result);
                    }
                }
                else if (result.TicksExecuted > 0 || result.EventsPublished > 0 || result.StoppedDueToBankruptcy)
                {
                    _isDirty = true;
                }
            }
        }

        private void LateUpdate()
        {
            if (!_isDirty)
            {
                return;
            }

            _isDirty = false;
            Action handler = OnStateDirty;
            if (handler != null)
            {
                handler();
            }
        }

        public void MarkDirty()
        {
            _isDirty = true;
        }

        public static bool IsTextInputFocused()
        {
            EventSystem current = EventSystem.current;
            if (current == null || current.currentSelectedGameObject == null)
            {
                return false;
            }

            GameObject selected = current.currentSelectedGameObject;
            if (selected.GetComponent<InputField>() != null)
            {
                return true;
            }

            if (selected.GetComponent<TMP_InputField>() != null)
            {
                return true;
            }

            return false;
        }

        private void HandleHotkeys(IGameApplicationService game)
        {
            if (!game.HasActiveGame)
            {
                return;
            }

            bool ctrlHeld = Input.GetKey(KeyCode.LeftControl) ||
                            Input.GetKey(KeyCode.RightControl) ||
                            Input.GetKey(KeyCode.LeftCommand) ||
                            Input.GetKey(KeyCode.RightCommand);
            if (ctrlHeld)
            {
                if (Input.GetKeyDown(KeyCode.Z))
                {
                    EnsureSceneControllers();
                    if (_buildToolController != null)
                    {
                        _buildToolController.UndoBuild();
                    }

                    return;
                }

                if (Input.GetKeyDown(KeyCode.Y))
                {
                    EnsureSceneControllers();
                    if (_buildToolController != null)
                    {
                        _buildToolController.RedoBuild();
                    }

                    return;
                }
            }

            if (Input.GetKeyDown(KeyCode.Space))
            {
                game.TogglePause();
                _isDirty = true;
            }
            else if (Input.GetKeyDown(KeyCode.Alpha1) || Input.GetKeyDown(KeyCode.Keypad1))
            {
                game.SetSpeed(SimulationSpeed.Normal1x);
                _isDirty = true;
            }
            else if (Input.GetKeyDown(KeyCode.Alpha2) || Input.GetKeyDown(KeyCode.Keypad2))
            {
                game.SetSpeed(SimulationSpeed.Fast2x);
                _isDirty = true;
            }
            else if (Input.GetKeyDown(KeyCode.Alpha3) || Input.GetKeyDown(KeyCode.Keypad3))
            {
                game.SetSpeed(SimulationSpeed.VeryFast4x);
                _isDirty = true;
            }
            else if (Input.GetKeyDown(KeyCode.Alpha0) || Input.GetKeyDown(KeyCode.Keypad0))
            {
                EnsureSceneControllers();
                if (_overlayController != null)
                {
                    _overlayController.ToggleWalls();
                }
            }
            else if (Input.GetKeyDown(KeyCode.Alpha6) || Input.GetKeyDown(KeyCode.Keypad6))
            {
                EnsureSceneControllers();
                if (_overlayController != null)
                {
                    _overlayController.ToggleLabels();
                }
            }
            else if (Input.GetKeyDown(KeyCode.Alpha7) || Input.GetKeyDown(KeyCode.Keypad7))
            {
                ToggleOverlayMode(OverlayMode.Quality);
            }
            else if (Input.GetKeyDown(KeyCode.Alpha8) || Input.GetKeyDown(KeyCode.Keypad8))
            {
                ToggleOverlayMode(OverlayMode.RoomCondition);
            }
            else if (Input.GetKeyDown(KeyCode.Alpha9) || Input.GetKeyDown(KeyCode.Keypad9))
            {
                ToggleOverlayMode(OverlayMode.Connectivity);
            }
            else if (Input.GetKeyDown(KeyCode.N))
            {
                game.AdvanceDays(1);
                _isDirty = true;
            }
            else if (Input.GetKeyDown(KeyCode.PageUp) || Input.GetKeyDown(KeyCode.RightBracket))
            {
                EnsureSceneControllers();
                if (_worldView != null)
                {
                    _worldView.SetActiveFloor(_worldView.ActiveFloorIndex + 1);
                }
            }
            else if (Input.GetKeyDown(KeyCode.PageDown) || Input.GetKeyDown(KeyCode.LeftBracket))
            {
                EnsureSceneControllers();
                if (_worldView != null)
                {
                    _worldView.SetActiveFloor(_worldView.ActiveFloorIndex - 1);
                }
            }
        }

        private void ToggleOverlayMode(OverlayMode target)
        {
            EnsureSceneControllers();
            if (_overlayController == null)
            {
                return;
            }

            OverlayMode next = _overlayController.CurrentMode == target ? OverlayMode.None : target;
            _overlayController.SetMode(next);
        }

        private void EnsureSceneControllers()
        {
            if (_overlayController == null)
            {
                _overlayController = GetComponent<OverlayController>();
                if (_overlayController == null)
                {
                    _overlayController = FindAnyObjectByType<OverlayController>();
                }
            }

            if (_buildToolController == null)
            {
                _buildToolController = GetComponent<BuildToolController>();
                if (_buildToolController == null)
                {
                    _buildToolController = FindAnyObjectByType<BuildToolController>();
                }
            }

            if (_worldView == null)
            {
                _worldView = GetComponent<HotelWorldView>();
                if (_worldView == null)
                {
                    _worldView = FindAnyObjectByType<HotelWorldView>();
                }
            }
        }

        private void HandleGameInitialized(IGameApplicationService game)
        {
            TryBindEvents();
            _isDirty = true;
        }

        private void TryBindEvents()
        {
            IGameApplicationService game = Game;
            if (game == null || ReferenceEquals(game, _boundGame))
            {
                return;
            }

            UnbindEvents();
            _boundGame = game;

            _subscriptions.Add(game.Events.Subscribe<IDomainEvent>(_ => _isDirty = true));
            _subscriptions.Add(game.Events.Subscribe<GameStartedEvent>(_ => _isDirty = true));
            _subscriptions.Add(game.Events.Subscribe<GameLoadedEvent>(_ => _isDirty = true));
            _subscriptions.Add(game.Events.Subscribe<GameSavedEvent>(_ => _isDirty = true));
            _subscriptions.Add(game.Events.Subscribe<SaveFailedNotification>(_ => _isDirty = true));
            _subscriptions.Add(game.Events.Subscribe<SimulationSpeedChangedEvent>(_ => _isDirty = true));
            _subscriptions.Add(game.Events.Subscribe<PropertyCachedEvent>(_ => _isDirty = true));
            _subscriptions.Add(game.Events.Subscribe<AutoPlaceCompletedEvent>(_ => _isDirty = true));
            _subscriptions.Add(game.Events.Subscribe<RoomPriceChangedEvent>(_ => _isDirty = true));
            _subscriptions.Add(game.Events.Subscribe<MarketingCampaignChangedEvent>(_ => _isDirty = true));
            _subscriptions.Add(game.Events.Subscribe<CandidatePoolRefreshedEvent>(_ => _isDirty = true));
            _isDirty = true;
        }

        private void UnbindEvents()
        {
            for (int i = 0; i < _subscriptions.Count; i++)
            {
                _subscriptions[i].Dispose();
            }

            _subscriptions.Clear();
            _boundGame = null;
        }
    }
}
