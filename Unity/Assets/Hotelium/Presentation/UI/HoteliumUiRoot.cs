using System;
using System.Collections.Generic;
using Hotelium.Application.Abstractions;
using Hotelium.Application.Common;
using Hotelium.Application.Events;
using Hotelium.Application.Queries;
using Hotelium.Domain.Building;
using Hotelium.Domain.Common;
using Hotelium.Domain.Events;
using Hotelium.Presentation.Bootstrap;
using Hotelium.Presentation.Build;
using Hotelium.Presentation.Camera;
using Hotelium.Presentation.World;
using UnityEngine;
using UnityEngine.UI;

namespace Hotelium.Presentation.UI
{
    public enum ManagementTab
    {
        None = 0,
        Finance = 1,
        Market = 2,
        Loans = 3,
        Staff = 4,
        Reviews = 5,
        Progression = 6
    }

    public enum ToastSeverity
    {
        Info = 0,
        Success = 1,
        Warning = 2,
        Error = 3
    }

    /// <summary>
    /// Master runtime-built uGUI canvas controller for Hotelium (Big Ambitions dark-slate style).
    /// Zero prefabs required; strictly reads DTOs from <see cref="IGameApplicationService"/> and
    /// refreshes on <see cref="SimulationHost.OnStateDirty"/> in LateUpdate.
    /// </summary>
    [DefaultExecutionOrder(20)]
    public sealed class HoteliumUiRoot : MonoBehaviour
    {
        [SerializeField] private GameBootstrap _bootstrap;
        [SerializeField] private SimulationHost _simulationHost;
        [SerializeField] private BuildToolController _buildTool;
        [SerializeField] private OverlayController _overlayController;
        [SerializeField] private IsometricCameraController _cameraController;

        private Canvas _canvas;
        private RectTransform _canvasRoot;

        private TopKpiBarView _topBar;
        private BottomBuildBarView _bottomBar;
        private RoomInspectorPanel _roomInspector;

        private GameObject _drawerGo;
        private Text _drawerTitle;
        private RectTransform _drawerTabPanes;
        private ManagementTab _activeTab = ManagementTab.None;

        private FinancePanel _financePanel;
        private MarketPanel _marketPanel;
        private LoansPanel _loansPanel;
        private StaffPanel _staffPanel;
        private ReviewsPanel _reviewsPanel;
        private ProgressionPanel _progressionPanel;

        private PropertyBrowserModal _propertyBrowserModal;
        private SaveLoadModal _saveLoadModal;
        private GameOverModal _gameOverModal;

        private RectTransform _toastContainer;
        private readonly List<ToastEntry> _toasts = new List<ToastEntry>();
        private readonly List<IDisposable> _eventSubscriptions = new List<IDisposable>();
        private IGameApplicationService _boundGame;
        private SaveRecoveryInfoDto _autoOpenedRecoveryRef;
        private bool _uiBuilt;

        private sealed class ToastEntry
        {
            public GameObject Go;
            public float ExpireTime;
        }

        public GameBootstrap Bootstrap { get { return _bootstrap; } }
        public SimulationHost SimulationHost { get { return _simulationHost; } }
        public BuildToolController BuildTool { get { return _buildTool; } }
        public OverlayController OverlayController { get { return _overlayController; } }
        public IsometricCameraController CameraController { get { return _cameraController; } }
        public IGameApplicationService Game { get { return _bootstrap != null ? _bootstrap.Game : null; } }

        private void Awake()
        {
            ResolveDependencies();
            BuildCanvasIfNeeded();
        }

        private void OnEnable()
        {
            if (_bootstrap != null) _bootstrap.OnGameInitialized += HandleGameInitialized;
            if (_simulationHost != null)
            {
                _simulationHost.OnStateDirty += RefreshAll;
                _simulationHost.OnEscapePressed += HandleEscapePressed;
            }

            if (_buildTool != null)
            {
                _buildTool.OnRoomSelected += HandleRoomSelected;
                _buildTool.OnModeChanged += HandleBuildModeChanged;
                _buildTool.OnCommandFeedback += HandleBuildCommandFeedback;
                _buildTool.OnGhostUpdated += HandleGhostUpdated;
            }

            if (_overlayController != null)
            {
                _overlayController.OnOverlayChanged += HandleOverlayChanged;
            }

            TryBindGameEvents();
        }

        private void OnDisable()
        {
            if (_bootstrap != null) _bootstrap.OnGameInitialized -= HandleGameInitialized;
            if (_simulationHost != null)
            {
                _simulationHost.OnStateDirty -= RefreshAll;
                _simulationHost.OnEscapePressed -= HandleEscapePressed;
            }

            if (_buildTool != null)
            {
                _buildTool.OnRoomSelected -= HandleRoomSelected;
                _buildTool.OnModeChanged -= HandleBuildModeChanged;
                _buildTool.OnCommandFeedback -= HandleBuildCommandFeedback;
                _buildTool.OnGhostUpdated -= HandleGhostUpdated;
            }

            if (_overlayController != null)
            {
                _overlayController.OnOverlayChanged -= HandleOverlayChanged;
            }

            UnbindGameEvents();
        }

        private void Start()
        {
            TryBindGameEvents();
            RefreshAll();
        }

        private void Update()
        {
            if (_boundGame == null)
            {
                TryBindGameEvents();
            }

            TickToasts();

            if (!SimulationHost.IsTextInputFocused())
            {
                if (Input.GetKeyDown(KeyCode.F1)) ToggleManagementTab(ManagementTab.Finance);
                else if (Input.GetKeyDown(KeyCode.F2)) ToggleManagementTab(ManagementTab.Market);
                else if (Input.GetKeyDown(KeyCode.F3)) ToggleManagementTab(ManagementTab.Loans);
                else if (Input.GetKeyDown(KeyCode.F4)) ToggleManagementTab(ManagementTab.Staff);
                else if (Input.GetKeyDown(KeyCode.F5)) ToggleManagementTab(ManagementTab.Reviews);
                else if (Input.GetKeyDown(KeyCode.F6)) ToggleManagementTab(ManagementTab.Progression);
            }
        }

        private void ResolveDependencies()
        {
            if (_bootstrap == null) _bootstrap = GetComponent<GameBootstrap>() ?? FindAnyObjectByType<GameBootstrap>();
            if (_simulationHost == null) _simulationHost = GetComponent<SimulationHost>() ?? FindAnyObjectByType<SimulationHost>();
            if (_buildTool == null) _buildTool = GetComponent<BuildToolController>() ?? FindAnyObjectByType<BuildToolController>();
            if (_overlayController == null) _overlayController = GetComponent<OverlayController>() ?? FindAnyObjectByType<OverlayController>();
            if (_cameraController == null) _cameraController = FindAnyObjectByType<IsometricCameraController>();
        }

        private void BuildCanvasIfNeeded()
        {
            if (_uiBuilt) return;
            _uiBuilt = true;

            var canvasGo = new GameObject("HoteliumUiCanvas");
            canvasGo.transform.SetParent(transform, false);

            _canvas = canvasGo.AddComponent<Canvas>();
            _canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            _canvas.sortingOrder = 10;

            var scaler = canvasGo.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            scaler.matchWidthOrHeight = 0.5f;

            canvasGo.AddComponent<GraphicRaycaster>();
            _canvasRoot = canvasGo.GetComponent<RectTransform>();

            // Persistent HUD layers
            _topBar = gameObject.AddComponent<TopKpiBarView>();
            _topBar.Initialize(this, _canvasRoot);

            _bottomBar = gameObject.AddComponent<BottomBuildBarView>();
            _bottomBar.Initialize(this, _canvasRoot);

            _roomInspector = gameObject.AddComponent<RoomInspectorPanel>();
            _roomInspector.Initialize(this, _canvasRoot);

            BuildManagementDrawer(_canvasRoot);

            // Toast stack anchored top-right below top bar (left of drawer if drawer open)
            _toastContainer = UiFactory.CreateRect("ToastContainer", _canvasRoot);
            _toastContainer.anchorMin = new Vector2(1f, 1f);
            _toastContainer.anchorMax = new Vector2(1f, 1f);
            _toastContainer.pivot = new Vector2(1f, 1f);
            _toastContainer.sizeDelta = new Vector2(360f, 320f);
            _toastContainer.anchoredPosition = new Vector2(-14f, -(UiTheme.TopBarTotalHeight + UiTheme.OverdraftBannerHeight + 10f));
            var toastVlg = _toastContainer.gameObject.AddComponent<VerticalLayoutGroup>();
            toastVlg.spacing = 6f;
            toastVlg.childAlignment = TextAnchor.UpperRight;
            toastVlg.childControlWidth = true;
            toastVlg.childControlHeight = true;
            toastVlg.childForceExpandWidth = true;
            toastVlg.childForceExpandHeight = false;

            // Modal overlays (drawn above HUD & drawer)
            _propertyBrowserModal = gameObject.AddComponent<PropertyBrowserModal>();
            _propertyBrowserModal.Initialize(this, _canvasRoot);

            _saveLoadModal = gameObject.AddComponent<SaveLoadModal>();
            _saveLoadModal.Initialize(this, _canvasRoot);

            _gameOverModal = gameObject.AddComponent<GameOverModal>();
            _gameOverModal.Initialize(this, _canvasRoot);
        }

        private void BuildManagementDrawer(RectTransform parent)
        {
            RectTransform drawer = UiFactory.CreatePanel("ManagementDrawer", parent, UiTheme.BgPanelDark, UiTheme.BorderStrong, 1f);
            drawer.anchorMin = new Vector2(1f, 0f);
            drawer.anchorMax = new Vector2(1f, 1f);
            drawer.pivot = new Vector2(1f, 0.5f);
            drawer.offsetMin = new Vector2(-UiTheme.DrawerWidth, UiTheme.BottomTotalHeight + 4f);
            drawer.offsetMax = new Vector2(0f, -UiTheme.TopBarTotalHeight - 2f);
            _drawerGo = drawer.gameObject;

            RectTransform fill = UiFactory.GetPanelFill(drawer);

            // Header bar (38px)
            RectTransform header = UiFactory.CreatePanel("Header", fill, UiTheme.BgPanelHeader, UiTheme.BorderSubtle, 1f);
            header.anchorMin = new Vector2(0f, 1f);
            header.anchorMax = new Vector2(1f, 1f);
            header.pivot = new Vector2(0.5f, 1f);
            header.sizeDelta = new Vector2(0f, 38f);
            header.anchoredPosition = Vector2.zero;

            RectTransform hFill = UiFactory.GetPanelFill(header);
            var hlg = hFill.gameObject.AddComponent<HorizontalLayoutGroup>();
            hlg.padding = new RectOffset(12, 8, 4, 4);
            hlg.spacing = 8f;
            hlg.childAlignment = TextAnchor.MiddleLeft;
            hlg.childControlWidth = true;
            hlg.childControlHeight = true;
            hlg.childForceExpandWidth = false;

            _drawerTitle = UiFactory.CreateLabel("Title", hFill, "FINANCE", UiTheme.FontSubtitle, UiTheme.TextPrimary, TextAnchor.MiddleLeft, FontStyle.Bold);
            UiFactory.SetLayout(_drawerTitle.gameObject, flexWidth: 1f);
            UiFactory.CreateButton("CloseDrawer", hFill, "X", UiTheme.BtnNeutral, UiTheme.TextSecondary, CloseDrawer, 11, 28f, 26f);

            // Tab body container
            _drawerTabPanes = UiFactory.CreateRect("TabPanes", fill);
            UiFactory.Stretch(_drawerTabPanes, 0f, 0f, 0f, 38f);

            RectTransform finPane = UiFactory.CreateRect("FinancePane", _drawerTabPanes);
            _financePanel = gameObject.AddComponent<FinancePanel>();
            _financePanel.Initialize(this, finPane);

            RectTransform mktPane = UiFactory.CreateRect("MarketPane", _drawerTabPanes);
            _marketPanel = gameObject.AddComponent<MarketPanel>();
            _marketPanel.Initialize(this, mktPane);

            RectTransform loanPane = UiFactory.CreateRect("LoansPane", _drawerTabPanes);
            _loansPanel = gameObject.AddComponent<LoansPanel>();
            _loansPanel.Initialize(this, loanPane);

            RectTransform staffPane = UiFactory.CreateRect("StaffPane", _drawerTabPanes);
            _staffPanel = gameObject.AddComponent<StaffPanel>();
            _staffPanel.Initialize(this, staffPane);

            RectTransform revPane = UiFactory.CreateRect("ReviewsPane", _drawerTabPanes);
            _reviewsPanel = gameObject.AddComponent<ReviewsPanel>();
            _reviewsPanel.Initialize(this, revPane);

            RectTransform progPane = UiFactory.CreateRect("ProgressionPane", _drawerTabPanes);
            _progressionPanel = gameObject.AddComponent<ProgressionPanel>();
            _progressionPanel.Initialize(this, progPane);

            _drawerGo.SetActive(false);
        }

        public void ToggleManagementTab(ManagementTab tab)
        {
            if (_activeTab == tab)
            {
                CloseDrawer();
                return;
            }

            _activeTab = tab;
            _drawerGo.SetActive(true);
            UpdateToastOffset();

            _financePanelPaneActive(ManagementTab.Finance);
            _marketPanelPaneActive(ManagementTab.Market);
            _loansPanelPaneActive(ManagementTab.Loans);
            _staffPanelPaneActive(ManagementTab.Staff);
            _reviewsPanelPaneActive(ManagementTab.Reviews);
            _progressionPanelPaneActive(ManagementTab.Progression);

            switch (tab)
            {
                case ManagementTab.Finance:
                    _drawerTitle.text = "FINANCE & P&L";
                    _financePanel.Refresh(Game, force: true);
                    break;
                case ManagementTab.Market:
                    _drawerTitle.text = "MARKET & PRICING";
                    _marketPanel.Refresh(Game, force: true);
                    break;
                case ManagementTab.Loans:
                    _drawerTitle.text = "LOANS & CREDIT";
                    _loansPanel.Refresh(Game, force: true);
                    break;
                case ManagementTab.Staff:
                    _drawerTitle.text = "STAFF & CANDIDATES";
                    _staffPanel.Refresh(Game, force: true);
                    break;
                case ManagementTab.Reviews:
                    _drawerTitle.text = "GUEST REVIEWS";
                    _reviewsPanel.Refresh(Game, force: true);
                    break;
                case ManagementTab.Progression:
                    _drawerTitle.text = "PROGRESSION & TIERS";
                    _progressionPanel.Refresh(Game, force: true);
                    break;
            }

            _topBar.Refresh(Game, _activeTab, CurrentOverlayMode());
        }

        public void CloseDrawer()
        {
            _activeTab = ManagementTab.None;
            if (_drawerGo != null)
            {
                _drawerGo.SetActive(false);
            }

            UpdateToastOffset();
            _topBar.Refresh(Game, _activeTab, CurrentOverlayMode());
        }

        public void OpenPropertyBrowser()
        {
            if (_saveLoadModal != null && _saveLoadModal.IsOpen) _saveLoadModal.Close();
            _propertyBrowserModal.Open();
        }

        public void OpenSaveLoadModal()
        {
            if (_propertyBrowserModal != null && _propertyBrowserModal.IsOpen) _propertyBrowserModal.Close();
            _saveLoadModal.Open();
        }

        public void CycleOverlayMode()
        {
            if (_overlayController == null) return;
            OverlayMode next = (OverlayMode)(((int)_overlayController.CurrentMode + 1) % 5);
            _overlayController.SetMode(next);
            _topBar.Refresh(Game, _activeTab, next);
        }

        public void NotifyStateChanged()
        {
            if (_simulationHost != null)
            {
                _simulationHost.MarkDirty();
            }

            RefreshAll();
        }

        public void RefreshAll()
        {
            if (!_uiBuilt) return;
            IGameApplicationService game = Game;

            _topBar.Refresh(game, _activeTab, CurrentOverlayMode());
            _bottomBar.Refresh(game, _buildTool);
            _roomInspector.Refresh(game, _buildTool != null ? _buildTool.SelectedRoomId : null);

            if (_activeTab != ManagementTab.None && _drawerGo.activeSelf)
            {
                switch (_activeTab)
                {
                    case ManagementTab.Finance: _financePanel.Refresh(game); break;
                    case ManagementTab.Market: _marketPanel.Refresh(game); break;
                    case ManagementTab.Loans: _loansPanel.Refresh(game); break;
                    case ManagementTab.Staff: _staffPanel.Refresh(game); break;
                    case ManagementTab.Reviews: _reviewsPanel.Refresh(game); break;
                    case ManagementTab.Progression: _progressionPanel.Refresh(game); break;
                }
            }

            bool otherModalOpen = (_saveLoadModal != null && _saveLoadModal.IsOpen) ||
                                  (_propertyBrowserModal != null && _propertyBrowserModal.IsOpen);
            if (!otherModalOpen)
            {
                _gameOverModal.Refresh(game);
            }

            if (game != null && game.LastLoadFailure != null)
            {
                if (!ReferenceEquals(game.LastLoadFailure, _autoOpenedRecoveryRef))
                {
                    _autoOpenedRecoveryRef = game.LastLoadFailure;
                    if (!_saveLoadModal.IsOpen)
                    {
                        _saveLoadModal.Open();
                    }
                }
            }
            else
            {
                _autoOpenedRecoveryRef = null;
            }
        }

        public void ShowToast(string message, ToastSeverity severity = ToastSeverity.Info, float durationSeconds = 4.2f)
        {
            if (string.IsNullOrWhiteSpace(message) || _toastContainer == null) return;

            // Keep toast stack compact (max 5 visible).
            while (_toasts.Count >= 5)
            {
                ToastEntry oldest = _toasts[0];
                _toasts.RemoveAt(0);
                if (oldest.Go != null) Destroy(oldest.Go);
            }

            Color bg;
            Color border;
            Color textColor;
            switch (severity)
            {
                case ToastSeverity.Success:
                    bg = UiTheme.SuccessBg; border = UiTheme.Success; textColor = UiTheme.TextPrimary; break;
                case ToastSeverity.Warning:
                    bg = UiTheme.WarningBg; border = UiTheme.Warning; textColor = UiTheme.Warning; break;
                case ToastSeverity.Error:
                    bg = UiTheme.DangerBg; border = UiTheme.Danger; textColor = UiTheme.TextPrimary; break;
                default:
                    bg = UiTheme.InfoBg; border = UiTheme.BorderAccent; textColor = UiTheme.TextPrimary; break;
            }

            RectTransform card = UiFactory.CreateCard("Toast", _toastContainer, bg, border, new RectOffset(10, 10, 7, 7), 2f);
            Text lbl = UiFactory.CreateLabel("Msg", card, message, UiTheme.FontSmall, textColor, TextAnchor.MiddleLeft, FontStyle.Bold, wrap: true);
            UiFactory.SetLayout(lbl.gameObject, minHeight: 20f);

            _toasts.Add(new ToastEntry
            {
                Go = UiFactory.GetCardRoot(card).gameObject,
                ExpireTime = Time.unscaledTime + durationSeconds
            });
        }

        private void TickToasts()
        {
            if (_toasts.Count == 0) return;
            float now = Time.unscaledTime;
            for (int i = _toasts.Count - 1; i >= 0; i--)
            {
                if (now >= _toasts[i].ExpireTime)
                {
                    GameObject go = _toasts[i].Go;
                    _toasts.RemoveAt(i);
                    if (go != null) Destroy(go);
                }
            }
        }

        private void UpdateToastOffset()
        {
            if (_toastContainer == null) return;
            float rightOffset = (_drawerGo != null && _drawerGo.activeSelf) ? -(UiTheme.DrawerWidth + 14f) : -14f;
            _toastContainer.anchoredPosition = new Vector2(rightOffset, -(UiTheme.TopBarTotalHeight + UiTheme.OverdraftBannerHeight + 10f));
        }

        private void HandleEscapePressed()
        {
            if (_saveLoadModal != null && _saveLoadModal.IsOpen)
            {
                _saveLoadModal.Close();
                return;
            }

            if (_propertyBrowserModal != null && _propertyBrowserModal.IsOpen)
            {
                _propertyBrowserModal.Close();
                return;
            }

            if (_activeTab != ManagementTab.None)
            {
                CloseDrawer();
            }
        }

        private void HandleGameInitialized(IGameApplicationService game)
        {
            TryBindGameEvents();
            RefreshAll();
        }

        private void HandleRoomSelected(PlacedRoomId? id)
        {
            _roomInspector.Refresh(Game, id);
        }

        private void HandleBuildModeChanged(BuildToolMode mode)
        {
            _bottomBar.Refresh(Game, _buildTool);
        }

        private void HandleBuildCommandFeedback(CommandResult result)
        {
            if (result == null) return;
            if (!result.IsSuccess)
            {
                ShowToast(result.ErrorMessage, ToastSeverity.Error);
            }
            else
            {
                NotifyStateChanged();
            }
        }

        private void HandleGhostUpdated(RoomRect? rect, decimal cost, bool isValid, string status)
        {
            _bottomBar.UpdateGhostReadout(rect, cost, isValid, status);
        }

        private void HandleOverlayChanged(OverlayMode mode)
        {
            _topBar.Refresh(Game, _activeTab, mode);
        }

        private OverlayMode CurrentOverlayMode()
        {
            return _overlayController != null ? _overlayController.CurrentMode : OverlayMode.None;
        }

        private void _financePanelPaneActive(ManagementTab target) { SetPaneActive(_financePanel, _activeTab == target); }
        private void _marketPanelPaneActive(ManagementTab target) { SetPaneActive(_marketPanel, _activeTab == target); }
        private void _loansPanelPaneActive(ManagementTab target) { SetPaneActive(_loansPanel, _activeTab == target); }
        private void _staffPanelPaneActive(ManagementTab target) { SetPaneActive(_staffPanel, _activeTab == target); }
        private void _reviewsPanelPaneActive(ManagementTab target) { SetPaneActive(_reviewsPanel, _activeTab == target); }
        private void _progressionPanelPaneActive(ManagementTab target) { SetPaneActive(_progressionPanel, _activeTab == target); }

        private void SetPaneActive(Component panel, bool active)
        {
            if (panel == null || _drawerTabPanes == null) return;
            string name = panel.GetType().Name.Replace("Panel", "Pane");
            Transform child = _drawerTabPanes.Find(name);
            if (child != null) child.gameObject.SetActive(active);
        }

        private void TryBindGameEvents()
        {
            IGameApplicationService game = Game;
            if (game == null || ReferenceEquals(game, _boundGame)) return;

            UnbindGameEvents();
            _boundGame = game;

            IGameEventBus bus = game.Events;
            _eventSubscriptions.Add(bus.Subscribe<TierUnlockedEvent>(e =>
                ShowToast("Tier Unlocked: " + UiTheme.FormatTierName(e.NewTier) + "!", ToastSeverity.Success, 6f)));

            _eventSubscriptions.Add(bus.Subscribe<EmployeeLowMoraleWarningEvent>(e =>
                ShowToast("Low Morale: " + e.DisplayName + " (Day " + e.ConsecutiveDays + ")!", ToastSeverity.Warning, 5.5f)));

            _eventSubscriptions.Add(bus.Subscribe<EmployeeResignedEvent>(e =>
                ShowToast(e.DisplayName + " resigned due to low morale!", ToastSeverity.Error, 6f)));

            _eventSubscriptions.Add(bus.Subscribe<OverdraftWarningChangedEvent>(e =>
            {
                if (e.IsInOverdraft)
                    ShowToast("Overdraft Warning: Day " + e.ConsecutiveDays + " below zero!", ToastSeverity.Warning, 5f);
                else
                    ShowToast("Cash balance recovered above zero.", ToastSeverity.Success, 4f);
            }));

            _eventSubscriptions.Add(bus.Subscribe<BankruptcyTriggeredEvent>(e =>
                ShowToast("Bankruptcy triggered: " + e.Reason, ToastSeverity.Error, 8f)));

            _eventSubscriptions.Add(bus.Subscribe<SaveFailedNotification>(e =>
                ShowToast("Save failed (" + e.SlotId + "): " + e.ErrorMessage, ToastSeverity.Error, 6f)));

            _eventSubscriptions.Add(bus.Subscribe<GameSavedEvent>(e =>
            {
                if (e.SlotId != null && !e.SlotId.StartsWith("auto", StringComparison.OrdinalIgnoreCase))
                {
                    ShowToast("Saved '" + e.DisplayName + "' (Day " + e.DayNumber + ").", ToastSeverity.Success, 3.2f);
                }
            }));

            _eventSubscriptions.Add(bus.Subscribe<GameLoadedEvent>(e =>
                ShowToast("Loaded '" + e.SlotId + "' (Day " + e.DayNumber + ").", ToastSeverity.Success, 3.5f)));
        }

        private void UnbindGameEvents()
        {
            for (int i = 0; i < _eventSubscriptions.Count; i++)
            {
                _eventSubscriptions[i].Dispose();
            }

            _eventSubscriptions.Clear();
            _boundGame = null;
        }
    }
}
