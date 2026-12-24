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
    /// Master runtime-built uGUI canvas controller for Hotelium (Mad Games Tycoon 2 / Big Ambitions style).
    /// Zero prefabs required; strictly reads DTOs from <see cref="IGameApplicationService"/> and
    /// refreshes on <see cref="SimulationHost.OnStateDirty"/>.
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
        private EventTickerView _eventTicker;
        private EventBannerView _eventBanner;
        private LiveSidebarView _liveSidebar;

        private RoomInspectorPanel _roomInspector;
        private EmployeeInspectorPanel _employeeInspector;
        private GuestInspectorPanel _guestInspector;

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

        private EmployeeId? _selectedEmployeeId;
        private ReservationId? _selectedGuestId;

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
                _buildTool.OnEmployeeSelected += HandleEmployeeSelected;
                _buildTool.OnGuestSelected += HandleGuestSelected;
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
                _buildTool.OnEmployeeSelected -= HandleEmployeeSelected;
                _buildTool.OnGuestSelected -= HandleGuestSelected;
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

            // Live Ticker (bottom-left above build dock)
            _eventTicker = gameObject.AddComponent<EventTickerView>();
            _eventTicker.Initialize(this, _canvasRoot);
            _eventTicker.OnHeightChanged += _ => UpdateOverlayPositions();

            // Live right-side sidebar rail
            _liveSidebar = gameObject.AddComponent<LiveSidebarView>();
            _liveSidebar.Initialize(this, _canvasRoot);
            _liveSidebar.OnLayoutChanged += UpdateOverlayPositions;

            // Contextual bottom-left inspectors (positioned directly above EventTicker)
            _roomInspector = gameObject.AddComponent<RoomInspectorPanel>();
            _roomInspector.Initialize(this, _canvasRoot);

            _employeeInspector = gameObject.AddComponent<EmployeeInspectorPanel>();
            _employeeInspector.Initialize(this, _canvasRoot);

            _guestInspector = gameObject.AddComponent<GuestInspectorPanel>();
            _guestInspector.Initialize(this, _canvasRoot);

            // Management slide-in drawer (right side, hides LiveSidebar while open)
            BuildManagementDrawer(_canvasRoot);

            // Top-center Event / Milestone Banner
            _eventBanner = gameObject.AddComponent<EventBannerView>();
            _eventBanner.Initialize(_canvasRoot);

            // Toast stack anchored top-right below top bar (left of LiveSidebar/Drawer)
            _toastContainer = UiFactory.CreateRect("ToastContainer", _canvasRoot);
            _toastContainer.anchorMin = new Vector2(1f, 1f);
            _toastContainer.anchorMax = new Vector2(1f, 1f);
            _toastContainer.pivot = new Vector2(1f, 1f);
            _toastContainer.sizeDelta = new Vector2(360f, 320f);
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

            UpdateOverlayPositions();
        }

        private void BuildManagementDrawer(RectTransform parent)
        {
            RectTransform drawer = UiFactory.CreatePanel("ManagementDrawer", parent, UiTheme.BgPanelDark, UiTheme.BorderStrong, 1f, true, 10, true);
            drawer.anchorMin = new Vector2(1f, 0f);
            drawer.anchorMax = new Vector2(1f, 1f);
            drawer.pivot = new Vector2(1f, 0.5f);
            drawer.offsetMin = new Vector2(-UiTheme.DrawerWidth, UiTheme.BottomTotalHeight + 4f);
            drawer.offsetMax = new Vector2(0f, -UiTheme.TopBarTotalHeight - 2f);
            _drawerGo = drawer.gameObject;

            RectTransform fill = UiFactory.GetPanelFill(drawer);

            // Header bar (38px)
            RectTransform header = UiFactory.CreatePanel("Header", fill, UiTheme.BgPanelHeader, UiTheme.BorderSubtle, 1f, true, 8, false);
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
            if (_liveSidebar != null) _liveSidebar.SetSuppressedByDrawer(true);
            UpdateOverlayPositions();

            SetPaneActive(_financePanel, _activeTab == ManagementTab.Finance);
            SetPaneActive(_marketPanel, _activeTab == ManagementTab.Market);
            SetPaneActive(_loansPanel, _activeTab == ManagementTab.Loans);
            SetPaneActive(_staffPanel, _activeTab == ManagementTab.Staff);
            SetPaneActive(_reviewsPanel, _activeTab == ManagementTab.Reviews);
            SetPaneActive(_progressionPanel, _activeTab == ManagementTab.Progression);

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

            if (_liveSidebar != null) _liveSidebar.SetSuppressedByDrawer(false);
            UpdateOverlayPositions();
            _topBar.Refresh(Game, _activeTab, CurrentOverlayMode());
        }

        public void OpenEmployeeInspector(EmployeeId employeeId)
        {
            _selectedEmployeeId = employeeId;
            _selectedGuestId = null;
            if (_guestInspector != null) _guestInspector.Refresh(Game, null);
            if (_roomInspector != null) _roomInspector.Refresh(Game, null);
            if (_employeeInspector != null) _employeeInspector.Refresh(Game, employeeId);
        }

        public void OpenGuestInspector(ReservationId reservationId)
        {
            _selectedGuestId = reservationId;
            _selectedEmployeeId = null;
            if (_employeeInspector != null) _employeeInspector.Refresh(Game, null);
            if (_roomInspector != null) _roomInspector.Refresh(Game, null);
            if (_guestInspector != null) _guestInspector.Refresh(Game, reservationId);
        }

        public void ClearEmployeeSelection()
        {
            _selectedEmployeeId = null;
            if (_employeeInspector != null) _employeeInspector.Refresh(Game, null);
        }

        public void ClearGuestSelection()
        {
            _selectedGuestId = null;
            if (_guestInspector != null) _guestInspector.Refresh(Game, null);
        }

        public void CloseContextualInspectors()
        {
            _selectedEmployeeId = null;
            _selectedGuestId = null;
            if (_employeeInspector != null) _employeeInspector.Refresh(Game, null);
            if (_guestInspector != null) _guestInspector.Refresh(Game, null);
            if (_roomInspector != null) _roomInspector.Refresh(Game, null);
        }

        public void FocusTile(int tileX, int tileY)
        {
            if (_cameraController != null)
            {
                _cameraController.FocusTile(tileX, tileY, 1f);
            }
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
            _eventTicker.Refresh(game);
            _eventBanner.PollState(game);
            _liveSidebar.Refresh(game);

            // Refresh only whichever contextual inspector is active (mutually exclusive)
            if (_selectedEmployeeId.HasValue)
            {
                _employeeInspector.Refresh(game, _selectedEmployeeId);
                _guestInspector.Refresh(game, null);
                _roomInspector.Refresh(game, null);
            }
            else if (_selectedGuestId.HasValue)
            {
                _guestInspector.Refresh(game, _selectedGuestId);
                _employeeInspector.Refresh(game, null);
                _roomInspector.Refresh(game, null);
            }
            else
            {
                _employeeInspector.Refresh(game, null);
                _guestInspector.Refresh(game, null);
                _roomInspector.Refresh(game, _buildTool != null ? _buildTool.SelectedRoomId : null);
            }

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

            UpdateOverlayPositions();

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

            RectTransform card = UiFactory.CreateCard("Toast", _toastContainer, bg, border, new RectOffset(10, 10, 7, 7), 2f, false, border);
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

        private void UpdateOverlayPositions()
        {
            bool overdraftVisible = _topBar != null && _topBar.IsOverdraftBannerVisible;
            if (_eventBanner != null) _eventBanner.SetOverdraftVisible(overdraftVisible);
            if (_liveSidebar != null) _liveSidebar.SetOverdraftVisible(overdraftVisible);

            // Position bottom-left contextual inspectors directly above EventTickerView
            float tickerH = _eventTicker != null ? _eventTicker.CurrentHeight : UiTheme.EventTickerExpandedHeight;
            float inspectorBottom = UiTheme.BottomTotalHeight + 8f + tickerH + 8f;
            if (_roomInspector != null) _roomInspector.SetBottomOffset(inspectorBottom);
            if (_employeeInspector != null) _employeeInspector.SetBottomOffset(inspectorBottom);
            if (_guestInspector != null) _guestInspector.SetBottomOffset(inspectorBottom);

            // Keep ToastContainer clear of ManagementDrawer / LiveSidebar / collapsed toggle chip
            if (_toastContainer != null)
            {
                bool drawerOpen = _drawerGo != null && _drawerGo.activeSelf;
                float extraTop = overdraftVisible ? (UiTheme.OverdraftBannerHeight + 4f) : 0f;
                float rightOffset;
                float topY = -(UiTheme.TopBarTotalHeight + extraTop + 10f);

                if (drawerOpen)
                {
                    rightOffset = -(UiTheme.DrawerWidth + 14f);
                }
                else if (_liveSidebar != null && _liveSidebar.IsExpanded)
                {
                    rightOffset = -(UiTheme.LiveSidebarWidth + 16f);
                }
                else
                {
                    rightOffset = -14f;
                    topY -= 32f;
                }

                _toastContainer.anchoredPosition = new Vector2(rightOffset, topY);
            }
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
                return;
            }

            if (_selectedEmployeeId.HasValue)
            {
                ClearEmployeeSelection();
                return;
            }

            if (_selectedGuestId.HasValue)
            {
                ClearGuestSelection();
                return;
            }

            if (_roomInspector != null && _roomInspector.IsOpen && _buildTool != null)
            {
                _buildTool.ClearSelection();
            }
        }

        private void HandleGameInitialized(IGameApplicationService game)
        {
            CloseContextualInspectors();
            TryBindGameEvents();
            RefreshAll();
        }

        private void HandleRoomSelected(PlacedRoomId? id)
        {
            if (id.HasValue)
            {
                _selectedEmployeeId = null;
                _selectedGuestId = null;
                if (_employeeInspector != null) _employeeInspector.Refresh(Game, null);
                if (_guestInspector != null) _guestInspector.Refresh(Game, null);
            }

            _roomInspector.Refresh(Game, id);
        }

        private void HandleEmployeeSelected(EmployeeId? id)
        {
            if (id.HasValue)
            {
                OpenEmployeeInspector(id.Value);
            }
            else
            {
                ClearEmployeeSelection();
            }
        }

        private void HandleGuestSelected(ReservationId? id)
        {
            if (id.HasValue)
            {
                OpenGuestInspector(id.Value);
            }
            else
            {
                ClearGuestSelection();
            }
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

            if (_eventBanner != null)
            {
                _eventBanner.BindGame(game);
            }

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
