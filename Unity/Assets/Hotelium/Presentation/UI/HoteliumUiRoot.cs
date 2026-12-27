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
using Hotelium.Simulation.Clock;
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
        Progression = 6,
        Research = 7,
        WorldMap = 8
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
        private RectTransform _gameplayHudRoot;

        private TopKpiBarView _topBar;
        private BottomBuildBarView _bottomBar;
        private EventTickerView _eventTicker;
        private EventBannerView _eventBanner;
        private LiveSidebarView _liveSidebar;
        private WorldLensBarView _worldLensBar;
        private UiTooltipView _tooltipView;
        private MentorMissionCardView _mentorMissionCard;

        private RoomInspectorPanel _roomInspector;
        private EmployeeInspectorPanel _employeeInspector;
        private GuestInspectorPanel _guestInspector;

        private GameObject _drawerGo;
        private Text _drawerTitle;
        private RectTransform _drawerTabPanes;
        private ManagementTab _activeTab = ManagementTab.None;
        private UnityEngine.UI.Button[] _drawerTabButtons;
        private static readonly ManagementTab[] DrawerTabsOrder =
        {
            ManagementTab.Finance,
            ManagementTab.Market,
            ManagementTab.Loans,
            ManagementTab.Staff,
            ManagementTab.Reviews,
            ManagementTab.Progression,
            ManagementTab.Research,
            ManagementTab.WorldMap
        };

        private RectTransform _drawerRt;
        private HotelWorldView _worldView;

        private FinancePanel _financePanel;
        private MarketPanel _marketPanel;
        private LoansPanel _loansPanel;
        private StaffPanel _staffPanel;
        private ReviewsPanel _reviewsPanel;
        private ProgressionPanel _progressionPanel;
        private ResearchPanel _researchPanel;
        private WorldMapPanel _worldMapPanel;

        private PropertyBrowserModal _propertyBrowserModal;
        private SaveLoadModal _saveLoadModal;
        private GameOverModal _gameOverModal;
        private NightReportModal _nightReportModal;
        private ExecutiveDecisionModal _executiveDecisionModal;
        private CreditsModal _creditsModal;
        private MainMenuView _mainMenuView;
        private PauseSettingsModal _pauseSettingsModal;

        private NotificationQueueView _notificationQueue;
        private readonly List<IDisposable> _eventSubscriptions = new List<IDisposable>();
        private IGameApplicationService _boundGame;
        private SaveRecoveryInfoDto _autoOpenedRecoveryRef;
        private bool _uiBuilt;
        private bool _inMainMenu;
        private bool _hasPrePauseSpeed;
        private SimulationSpeed _prePauseSpeed = SimulationSpeed.Normal1x;

        private PlacedRoomId? _overrideRoomId;
        private EmployeeId? _selectedEmployeeId;
        private ReservationId? _selectedGuestId;

        public GameBootstrap Bootstrap { get { return _bootstrap; } }
        public SimulationHost SimulationHost { get { return _simulationHost; } }
        public BuildToolController BuildTool { get { return _buildTool; } }
        public OverlayController OverlayController { get { return _overlayController; } }
        public IsometricCameraController CameraController { get { return _cameraController; } }
        public IGameApplicationService Game { get { return _bootstrap != null ? _bootstrap.Game : null; } }
        public bool IsInMainMenu { get { return _inMainMenu; } }
        public bool IsPauseMenuOpen { get { return _pauseSettingsModal != null && _pauseSettingsModal.IsOpen; } }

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
                _simulationHost.OnAutoPauseTriggered += HandleAutoPauseTriggered;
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
                _simulationHost.OnAutoPauseTriggered -= HandleAutoPauseTriggered;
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
            if (_bootstrap != null && _bootstrap.StartInMainMenu)
            {
                ShowMainMenu(resetDemoWorld: false);
            }
            else
            {
                _inMainMenu = false;
                if (_gameplayHudRoot != null) _gameplayHudRoot.gameObject.SetActive(true);
                if (_mainMenuView != null) _mainMenuView.Hide();
                SyncInputBlocking();
                RefreshAll();
            }
        }

        private void Update()
        {
            if (_boundGame == null)
            {
                TryBindGameEvents();
            }

            SyncInputBlocking();

            if (!_inMainMenu && !IsAnyModalOpen() && !SimulationHost.IsTextInputFocused())
            {
                if (Input.GetKeyDown(KeyCode.F1)) ToggleManagementTab(ManagementTab.Finance);
                else if (Input.GetKeyDown(KeyCode.F2)) ToggleManagementTab(ManagementTab.Market);
                else if (Input.GetKeyDown(KeyCode.F3)) ToggleManagementTab(ManagementTab.Loans);
                else if (Input.GetKeyDown(KeyCode.F4)) ToggleManagementTab(ManagementTab.Staff);
                else if (Input.GetKeyDown(KeyCode.F5)) ToggleManagementTab(ManagementTab.Reviews);
                else if (Input.GetKeyDown(KeyCode.F6)) ToggleManagementTab(ManagementTab.Progression);
                else if (Input.GetKeyDown(KeyCode.F7)) ToggleManagementTab(ManagementTab.Research);
                else if (Input.GetKeyDown(KeyCode.F8)) ToggleManagementTab(ManagementTab.WorldMap);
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

            _gameplayHudRoot = UiFactory.CreateRect("GameplayHudRoot", _canvasRoot);
            UiFactory.Stretch(_gameplayHudRoot);

            // Persistent HUD layers (all grouped under _gameplayHudRoot so Main Menu hides cleanly)
            _topBar = gameObject.AddComponent<TopKpiBarView>();
            _topBar.Initialize(this, _gameplayHudRoot);
            _topBar.OnResearchClicked += OpenResearchTab;
            _topBar.OnWorldMapClicked += OpenWorldMapTab;
            _topBar.OnDecisionsClicked += OpenExecutiveDecisionModal;

            _bottomBar = gameObject.AddComponent<BottomBuildBarView>();
            _bottomBar.Initialize(this, _gameplayHudRoot);
            _bottomBar.OnBuildTrayChanged += open =>
            {
                if (open && _activeTab != ManagementTab.None)
                {
                    CloseDrawer();
                }
            };

            // Live Ticker (bottom-left above build dock)
            _eventTicker = gameObject.AddComponent<EventTickerView>();
            _eventTicker.Initialize(this, _gameplayHudRoot);
            _eventTicker.OnHeightChanged += _ => UpdateOverlayPositions();

            // Live right-side sidebar rail
            _liveSidebar = gameObject.AddComponent<LiveSidebarView>();
            _liveSidebar.Initialize(this, _gameplayHudRoot);
            _liveSidebar.OnLayoutChanged += UpdateOverlayPositions;

            // Bottom-right persistent MGT2 world lens & view toggle pod
            _worldLensBar = gameObject.AddComponent<WorldLensBarView>();
            _worldLensBar.Initialize(this, _gameplayHudRoot);
            _worldLensBar.OnOpenResearchRequested += OpenResearchTab;

            // Contextual bottom-left inspectors (positioned directly above EventTicker)
            _roomInspector = gameObject.AddComponent<RoomInspectorPanel>();
            _roomInspector.Initialize(this, _gameplayHudRoot);

            _employeeInspector = gameObject.AddComponent<EmployeeInspectorPanel>();
            _employeeInspector.Initialize(this, _gameplayHudRoot);

            _guestInspector = gameObject.AddComponent<GuestInspectorPanel>();
            _guestInspector.Initialize(this, _gameplayHudRoot);

            // Management slide-in drawer (right side, hides LiveSidebar while open)
            BuildManagementDrawer(_gameplayHudRoot);

            // Top-center Event / Milestone Banner
            _eventBanner = gameObject.AddComponent<EventBannerView>();
            _eventBanner.Initialize(_gameplayHudRoot);

            // Top-left collapsible Mentor Mission card (Big Ambitions pacing hook)
            _mentorMissionCard = gameObject.AddComponent<MentorMissionCardView>();
            _mentorMissionCard.Initialize(this, _gameplayHudRoot);

            // Actionable Notification Queue anchored top-right below top bar (max 4 visible)
            _notificationQueue = gameObject.AddComponent<NotificationQueueView>();
            _notificationQueue.Initialize(this, _gameplayHudRoot);

            // Main Menu & Modal overlays (drawn directly under _canvasRoot, above HUD & drawer)
            _mainMenuView = gameObject.AddComponent<MainMenuView>();
            _mainMenuView.Initialize(this, _canvasRoot);

            _propertyBrowserModal = gameObject.AddComponent<PropertyBrowserModal>();
            _propertyBrowserModal.Initialize(this, _canvasRoot);

            _saveLoadModal = gameObject.AddComponent<SaveLoadModal>();
            _saveLoadModal.Initialize(this, _canvasRoot);

            _nightReportModal = gameObject.AddComponent<NightReportModal>();
            _nightReportModal.Initialize(this, _canvasRoot);

            _executiveDecisionModal = gameObject.AddComponent<ExecutiveDecisionModal>();
            _executiveDecisionModal.Initialize(this, _canvasRoot);

            _creditsModal = gameObject.AddComponent<CreditsModal>();
            _creditsModal.Initialize(_canvasRoot);

            _pauseSettingsModal = gameObject.AddComponent<PauseSettingsModal>();
            _pauseSettingsModal.Initialize(this, _canvasRoot);

            _gameOverModal = gameObject.AddComponent<GameOverModal>();
            _gameOverModal.Initialize(this, _canvasRoot);

            // Global floating hover tooltip (always drawn above HUD & modals)
            _tooltipView = gameObject.AddComponent<UiTooltipView>();
            _tooltipView.Initialize(_canvasRoot);

            UpdateOverlayPositions();
        }

        private void BuildManagementDrawer(RectTransform parent)
        {
            RectTransform drawer = UiFactory.CreatePanel("ManagementDrawer", parent, UiTheme.BgPanelSolid, UiTheme.BorderBrass, 1.5f, true, 5, true);
            drawer.anchorMin = new Vector2(1f, 0f);
            drawer.anchorMax = new Vector2(1f, 1f);
            drawer.pivot = new Vector2(1f, 0.5f);
            drawer.offsetMin = new Vector2(-(UiTheme.DrawerWidth + 16f), 86f);
            drawer.offsetMax = new Vector2(-16f, -98f);
            _drawerRt = drawer;
            _drawerGo = drawer.gameObject;

            RectTransform fill = UiFactory.GetPanelFill(drawer);

            // Grand Boutique Ledger Header Bar (48px)
            RectTransform header = UiFactory.CreateRect("Header", fill);
            header.anchorMin = new Vector2(0f, 1f);
            header.anchorMax = new Vector2(1f, 1f);
            header.pivot = new Vector2(0.5f, 1f);
            header.sizeDelta = new Vector2(0f, 48f);
            header.anchoredPosition = Vector2.zero;
            UiFactory.AddImage(header.gameObject, UiTheme.BgPanelHeader, true);

            var hlg = header.gameObject.AddComponent<HorizontalLayoutGroup>();
            hlg.padding = new RectOffset(16, 12, 8, 8);
            hlg.spacing = 10f;
            hlg.childAlignment = TextAnchor.MiddleLeft;
            hlg.childControlWidth = true;
            hlg.childControlHeight = true;
            hlg.childForceExpandWidth = false;

            RectTransform brandPill = UiFactory.CreateBadge("HoteliumBrand", header, "HOTELIUM LEDGER", UiTheme.BgPanelDark, UiTheme.AccentGold, 9, 22f);
            UiFactory.SetLayout(brandPill.gameObject, minWidth: 122f, prefWidth: 128f, prefHeight: 22f);

            _drawerTitle = UiFactory.CreateLabel("Title", header, "FINANCE", UiTheme.FontSubtitle, UiTheme.TextPrimary, TextAnchor.MiddleLeft, FontStyle.Bold);
            _drawerTitle.verticalOverflow = VerticalWrapMode.Overflow;
            UiFactory.SetLayout(_drawerTitle.gameObject, flexWidth: 1f, prefHeight: 28f);

            UiFactory.CreateButton("CloseDrawer", header, "\u00D7", UiTheme.BtnNeutral, UiTheme.TextSecondary, CloseDrawer, 16, 30f, 28f, UiTheme.BorderSubtle);

            // Integrated Top Segmented Module Tab Strip (36px)
            RectTransform tabStrip = UiFactory.CreateRect("LedgerTabStrip", fill);
            tabStrip.anchorMin = new Vector2(0f, 1f);
            tabStrip.anchorMax = new Vector2(1f, 1f);
            tabStrip.pivot = new Vector2(0.5f, 1f);
            tabStrip.sizeDelta = new Vector2(0f, 36f);
            tabStrip.anchoredPosition = new Vector2(0f, -48f);
            UiFactory.AddImage(tabStrip.gameObject, UiTheme.BgPanelDark, true);

            var tabHlg = tabStrip.gameObject.AddComponent<HorizontalLayoutGroup>();
            tabHlg.padding = new RectOffset(12, 12, 4, 4);
            tabHlg.spacing = 5f;
            tabHlg.childAlignment = TextAnchor.MiddleLeft;
            tabHlg.childControlWidth = true;
            tabHlg.childControlHeight = true;
            tabHlg.childForceExpandWidth = true;
            tabHlg.childForceExpandHeight = true;

            string[] tabLabels = { "Finance", "Market", "Loans", "Staff", "Reviews", "Goals", "Research", "World" };
            _drawerTabButtons = new UnityEngine.UI.Button[DrawerTabsOrder.Length];
            for (int i = 0; i < DrawerTabsOrder.Length; i++)
            {
                ManagementTab tab = DrawerTabsOrder[i];
                _drawerTabButtons[i] = UiFactory.CreateButton(
                    "Tab_" + tab,
                    tabStrip,
                    tabLabels[i],
                    UiTheme.BtnNeutral,
                    UiTheme.TextSecondary,
                    () => SelectManagementTab(tab),
                    10,
                    0f,
                    26f,
                    UiTheme.BorderSubtle,
                    FontStyle.Bold);
            }

            // Hairline divider separating tab strip from module body
            RectTransform divider = UiFactory.CreateRect("HeaderDivider", fill);
            divider.anchorMin = new Vector2(0f, 1f);
            divider.anchorMax = new Vector2(1f, 1f);
            divider.pivot = new Vector2(0.5f, 1f);
            divider.sizeDelta = new Vector2(0f, 1f);
            divider.anchoredPosition = new Vector2(0f, -84f);
            UiFactory.AddImage(divider.gameObject, UiTheme.BorderBrass, false);

            // Tab body container (shifted cleanly below 48px header + 36px tab strip + 1px divider)
            _drawerTabPanes = UiFactory.CreateRect("TabPanes", fill);
            UiFactory.Stretch(_drawerTabPanes, 0f, 0f, 0f, 85f);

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

            RectTransform resPane = UiFactory.CreateRect("ResearchPane", _drawerTabPanes);
            _researchPanel = gameObject.AddComponent<ResearchPanel>();
            _researchPanel.Initialize(this, resPane);

            RectTransform worldPane = UiFactory.CreateRect("WorldMapPane", _drawerTabPanes);
            _worldMapPanel = gameObject.AddComponent<WorldMapPanel>();
            _worldMapPanel.Initialize(this, worldPane);

            _drawerGo.SetActive(false);
        }

        public void ToggleManagementTab(ManagementTab tab)
        {
            if (_activeTab == tab)
            {
                CloseDrawer();
                return;
            }

            SelectManagementTab(tab);
        }

        public void SelectManagementTab(ManagementTab tab)
        {
            if (tab == ManagementTab.None)
            {
                CloseDrawer();
                return;
            }

            if (_topBar != null) _topBar.CloseToolsPopover();
            if (_bottomBar != null && _bottomBar.IsBuildTrayOpen) _bottomBar.CloseBuildTray();

            _activeTab = tab;
            _drawerGo.SetActive(true);
            if (_liveSidebar != null) _liveSidebar.SetSuppressedByDrawer(true);
            UpdateOverlayPositions();

            SetPaneActive(_financePanel, _activeTab == ManagementTab.Finance);
            SetPaneActive(_marketPanel, _activeTab == ManagementTab.Market);
            SetPaneActive(_loansPanel, _activeTab == ManagementTab.Loans);
            SetPaneActive(_staffPanel, _activeTab == ManagementTab.Staff);
            if (_drawerRt != null)
            {
                float targetWidth = tab == ManagementTab.WorldMap
                    ? 1060f
                    : (tab == ManagementTab.Research ? 780f : UiTheme.DrawerWidth);
                _drawerRt.offsetMin = new Vector2(-(targetWidth + 16f), 86f);
            }

            SetPaneActive(_reviewsPanel, _activeTab == ManagementTab.Reviews);
            SetPaneActive(_progressionPanel, _activeTab == ManagementTab.Progression);
            SetPaneActive(_researchPanel, _activeTab == ManagementTab.Research);
            SetPaneActive(_worldMapPanel, _activeTab == ManagementTab.WorldMap);

            switch (tab)
            {
                case ManagementTab.Finance:
                    _drawerTitle.text = "Finance & P&L";
                    _financePanel.Refresh(Game, force: true);
                    break;
                case ManagementTab.Market:
                    _drawerTitle.text = "Market & Pricing";
                    _marketPanel.Refresh(Game, force: true);
                    break;
                case ManagementTab.Loans:
                    _drawerTitle.text = "Loans & Credit";
                    _loansPanel.Refresh(Game, force: true);
                    break;
                case ManagementTab.Staff:
                    _drawerTitle.text = "Staff & Candidates";
                    _staffPanel.Refresh(Game, force: true);
                    break;
                case ManagementTab.Reviews:
                    _drawerTitle.text = "Guest Reviews";
                    _reviewsPanel.Refresh(Game, force: true);
                    break;
                case ManagementTab.Progression:
                    _drawerTitle.text = "Progression & Tiers";
                    _progressionPanel.Refresh(Game, force: true);
                    break;
                case ManagementTab.Research:
                    _drawerTitle.text = "Research & Concepts";
                    _researchPanel.Refresh(Game, force: true);
                    break;
                case ManagementTab.WorldMap:
                    _drawerTitle.text = "World Map & Empire";
                    _worldMapPanel.Refresh(Game, force: true);
                    break;
            }

            UpdateDrawerTabButtons();
            _topBar.Refresh(Game, _activeTab, CurrentOverlayMode());
            if (_bottomBar != null) _bottomBar.Refresh(Game, _buildTool, _activeTab);
        }

        private void UpdateDrawerTabButtons()
        {
            if (_drawerTabButtons == null) return;
            for (int i = 0; i < DrawerTabsOrder.Length && i < _drawerTabButtons.Length; i++)
            {
                bool active = DrawerTabsOrder[i] == _activeTab;
                UiFactory.SetButtonStyle(
                    _drawerTabButtons[i],
                    active ? UiTheme.AccentPrimary : Color.clear,
                    active ? UiTheme.TextDarkInk : UiTheme.TextSecondary,
                    active ? UiTheme.AccentGold : Color.clear);
            }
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
            if (_bottomBar != null) _bottomBar.Refresh(Game, _buildTool, _activeTab);
        }

        public void OpenEmployeeInspector(EmployeeId employeeId)
        {
            _selectedEmployeeId = employeeId;
            _selectedGuestId = null;
            _overrideRoomId = null;
            if (_guestInspector != null) _guestInspector.Refresh(Game, null);
            if (_roomInspector != null) _roomInspector.Refresh(Game, null);
            if (_employeeInspector != null) _employeeInspector.Refresh(Game, employeeId);
        }

        public void OpenGuestInspector(ReservationId reservationId)
        {
            _selectedGuestId = reservationId;
            _selectedEmployeeId = null;
            _overrideRoomId = null;
            if (_employeeInspector != null) _employeeInspector.Refresh(Game, null);
            if (_roomInspector != null) _roomInspector.Refresh(Game, null);
            if (_guestInspector != null) _guestInspector.Refresh(Game, reservationId);
        }

        public void InspectRoomById(PlacedRoomId roomId)
        {
            _selectedEmployeeId = null;
            _selectedGuestId = null;
            _overrideRoomId = roomId;
            if (_employeeInspector != null) _employeeInspector.Refresh(Game, null);
            if (_guestInspector != null) _guestInspector.Refresh(Game, null);
            if (_roomInspector != null) _roomInspector.Refresh(Game, roomId);
        }

        public void ClearRoomInspectorOverride()
        {
            _overrideRoomId = null;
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
            _overrideRoomId = null;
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

        public void FocusFirstActiveIncident()
        {
            IGameApplicationService game = Game;
            if (game == null || !game.HasActiveGame) return;
            IReadOnlyList<HotelIncidentDto> active = game.GetActiveIncidents();
            if (active == null || active.Count == 0)
            {
                ShowToast("No active incidents right now.", ToastSeverity.Info, 2.5f);
                return;
            }

            HotelIncidentDto first = active[0];
            int? tx = null;
            int? ty = null;
            if (first.TargetPlacedRoomId.HasValue)
            {
                RoomDetailDto detail = game.GetRoomDetails(first.TargetPlacedRoomId.Value);
                if (detail != null && detail.Room != null)
                {
                    tx = detail.Room.WorkAnchorX;
                    ty = detail.Room.WorkAnchorY;
                }
            }

            FocusIncidentTarget(first.Id, first.TargetPlacedRoomId, tx, ty);
            if (_notificationQueue != null)
            {
                _notificationQueue.ExpandIncident(first.Id);
            }
        }

        public void FocusIncidentTarget(Guid incidentId, PlacedRoomId? roomId, int? tileX, int? tileY)
        {
            if (tileX.HasValue && tileY.HasValue)
            {
                FocusTile(tileX.Value, tileY.Value);
            }
            else if (roomId.HasValue && Game != null && Game.HasActiveGame)
            {
                RoomDetailDto detail = Game.GetRoomDetails(roomId.Value);
                if (detail != null && detail.Room != null)
                {
                    FocusTile(detail.Room.WorkAnchorX, detail.Room.WorkAnchorY);
                }
            }

            if (roomId.HasValue)
            {
                InspectRoomById(roomId.Value);
            }
        }

        public void ResolveIncidentFromUi(Guid incidentId, IncidentResponse response)
        {
            IGameApplicationService game = Game;
            if (game == null || !game.HasActiveGame) return;
            CommandResult res = game.ResolveIncident(incidentId, response);
            if (!res.IsSuccess)
            {
                ShowToast(res.ErrorMessage, ToastSeverity.Error);
            }
            else
            {
                if (_notificationQueue != null) _notificationQueue.RemoveByIncidentId(incidentId);
                ShowToast("Incident resolved (" + response + ").", ToastSeverity.Success, 3.2f);
                NotifyStateChanged();
            }
        }

        public void OpenPropertyBrowser()
        {
            if (_pauseSettingsModal != null && _pauseSettingsModal.IsOpen) _pauseSettingsModal.Close(false);
            if (_saveLoadModal != null && _saveLoadModal.IsOpen) _saveLoadModal.Close();
            if (_nightReportModal != null && _nightReportModal.IsOpen) _nightReportModal.Close();
            if (_creditsModal != null && _creditsModal.IsOpen) _creditsModal.Close();
            _propertyBrowserModal.Open();
            SyncInputBlocking();
        }

        public void OpenSaveLoadModal()
        {
            if (_pauseSettingsModal != null && _pauseSettingsModal.IsOpen) _pauseSettingsModal.Close(false);
            if (_propertyBrowserModal != null && _propertyBrowserModal.IsOpen) _propertyBrowserModal.Close();
            if (_nightReportModal != null && _nightReportModal.IsOpen) _nightReportModal.Close();
            if (_creditsModal != null && _creditsModal.IsOpen) _creditsModal.Close();
            _saveLoadModal.Open();
            SyncInputBlocking();
        }

        public void OpenNightReportModal(int? dayNumber = null)
        {
            if (_pauseSettingsModal != null && _pauseSettingsModal.IsOpen) _pauseSettingsModal.Close(false);
            if (_propertyBrowserModal != null && _propertyBrowserModal.IsOpen) _propertyBrowserModal.Close();
            if (_saveLoadModal != null && _saveLoadModal.IsOpen) _saveLoadModal.Close();
            if (_creditsModal != null && _creditsModal.IsOpen) _creditsModal.Close();
            if (_nightReportModal != null) _nightReportModal.Open(dayNumber);
            SyncInputBlocking();
        }

        public void OpenResearchTab()
        {
            if (_inMainMenu) return;
            SelectManagementTab(ManagementTab.Research);
        }

        public void OpenWorldMapTab()
        {
            if (_inMainMenu) return;
            SelectManagementTab(ManagementTab.WorldMap);
        }

        public void OpenExecutiveDecisionModal()
        {
            if (_inMainMenu) return;
            if (_pauseSettingsModal != null && _pauseSettingsModal.IsOpen) _pauseSettingsModal.Close(false);
            if (_propertyBrowserModal != null && _propertyBrowserModal.IsOpen) _propertyBrowserModal.Close();
            if (_saveLoadModal != null && _saveLoadModal.IsOpen) _saveLoadModal.Close();
            if (_nightReportModal != null && _nightReportModal.IsOpen) _nightReportModal.Close();
            if (_creditsModal != null && _creditsModal.IsOpen) _creditsModal.Close();
            if (_executiveDecisionModal != null) _executiveDecisionModal.Open();
            SyncInputBlocking();
        }

        public void ForceRefreshWorldView()
        {
            if (_worldView == null)
            {
                _worldView = FindAnyObjectByType<HotelWorldView>();
            }
            if (_worldView != null)
            {
                _worldView.ForceRefresh();
            }
        }

        public void OpenCreditsModal()
        {
            if (_propertyBrowserModal != null && _propertyBrowserModal.IsOpen) _propertyBrowserModal.Close();
            if (_saveLoadModal != null && _saveLoadModal.IsOpen) _saveLoadModal.Close();
            if (_nightReportModal != null && _nightReportModal.IsOpen) _nightReportModal.Close();
            if (_executiveDecisionModal != null && _executiveDecisionModal.IsOpen) _executiveDecisionModal.Close();
            if (_creditsModal != null) _creditsModal.Open();
            SyncInputBlocking();
        }

        public void ShowMainMenu(bool resetDemoWorld = false)
        {
            _inMainMenu = true;
            _hasPrePauseSpeed = false;

            if (_pauseSettingsModal != null && _pauseSettingsModal.IsOpen) _pauseSettingsModal.Close(false);
            if (_propertyBrowserModal != null && _propertyBrowserModal.IsOpen) _propertyBrowserModal.Close();
            if (_saveLoadModal != null && _saveLoadModal.IsOpen) _saveLoadModal.Close();
            if (_nightReportModal != null && _nightReportModal.IsOpen) _nightReportModal.Close();
            if (_creditsModal != null && _creditsModal.IsOpen) _creditsModal.Close();
            if (_topBar != null && _topBar.IsToolsOpen) _topBar.CloseToolsPopover();
            if (_bottomBar != null)
            {
                _bottomBar.CloseBlueprintsPopup();
                _bottomBar.CloseBuildTray();
            }

            CloseDrawer();
            CloseContextualInspectors();
            if (_buildTool != null) _buildTool.CancelBuildTool();
            if (_notificationQueue != null) _notificationQueue.ClearAll();

            if (resetDemoWorld && _bootstrap != null)
            {
                _bootstrap.SwitchProvider(false);
                _bootstrap.StartLocalDemoGame(
                    _bootstrap.DefaultDemoPropertyId,
                    42UL,
                    PropertyStartMode.AutoPlaceImportedRooms,
                    SimulationSpeed.Paused,
                    _bootstrap.DefaultDifficulty);
            }
            else if (Game != null && Game.HasActiveGame)
            {
                Game.SetSpeed(SimulationSpeed.Paused);
            }

            if (_gameplayHudRoot != null) _gameplayHudRoot.gameObject.SetActive(false);
            if (_gameOverModal != null) _gameOverModal.Refresh(null);
            if (_mainMenuView != null) _mainMenuView.Show();

            SyncInputBlocking();
        }

        public void EnterGameplayFromMenu(bool keepCurrentSpeed = true)
        {
            bool wasInMainMenu = _inMainMenu;
            _inMainMenu = false;
            _hasPrePauseSpeed = false;

            if (_mainMenuView != null) _mainMenuView.Hide();
            if (_pauseSettingsModal != null && _pauseSettingsModal.IsOpen) _pauseSettingsModal.Close(false);
            if (_gameplayHudRoot != null) _gameplayHudRoot.gameObject.SetActive(true);

            if (wasInMainMenu && !keepCurrentSpeed && Game != null && Game.HasActiveGame)
            {
                Game.SetSpeed(SimulationSpeed.Normal1x);
            }

            SyncInputBlocking();
            RefreshAll();
        }

        public void OpenPauseMenu()
        {
            if (_inMainMenu || _pauseSettingsModal == null) return;
            if (_gameOverModal != null && _gameOverModal.IsOpen) return;

            if (_topBar != null && _topBar.IsToolsOpen) _topBar.CloseToolsPopover();
            if (_bottomBar != null && _bottomBar.IsBlueprintsOpen) _bottomBar.CloseBlueprintsPopup();

            if (!_pauseSettingsModal.IsOpen)
            {
                if (Game != null && Game.HasActiveGame)
                {
                    KpiSummaryDto kpi = Game.GetKpiSummary();
                    _prePauseSpeed = kpi != null ? kpi.SimulationSpeed : SimulationSpeed.Normal1x;
                    _hasPrePauseSpeed = true;
                    Game.SetSpeed(SimulationSpeed.Paused);
                }
                else
                {
                    _hasPrePauseSpeed = false;
                }
            }

            _pauseSettingsModal.OpenAsPauseMenu();
            SyncInputBlocking();
        }

        private void ReopenPauseMenu()
        {
            if (_inMainMenu || _pauseSettingsModal == null) return;
            _pauseSettingsModal.OpenAsPauseMenu();
            SyncInputBlocking();
        }

        public void ResumeFromPauseMenu()
        {
            if (_pauseSettingsModal != null)
            {
                _pauseSettingsModal.Close(false);
            }

            if (_hasPrePauseSpeed && Game != null && Game.HasActiveGame)
            {
                Game.SetSpeed(_prePauseSpeed);
            }

            _hasPrePauseSpeed = false;
            SyncInputBlocking();
            RefreshAll();
        }

        public void OpenSettingsFromMainMenu()
        {
            if (_pauseSettingsModal == null) return;
            if (_creditsModal != null && _creditsModal.IsOpen) _creditsModal.Close();
            _pauseSettingsModal.OpenAsSettingsOnly(() => SyncInputBlocking());
            SyncInputBlocking();
        }

        public void OpenNewGameFromMainMenu()
        {
            if (_propertyBrowserModal == null) return;
            if (_creditsModal != null && _creditsModal.IsOpen) _creditsModal.Close();
            _propertyBrowserModal.Open(fromMainMenu: true, onClosedWithoutStart: () =>
            {
                if (_inMainMenu && _mainMenuView != null) _mainMenuView.Show();
                SyncInputBlocking();
            });
            SyncInputBlocking();
        }

        public void OpenLoadGameFromMainMenu()
        {
            if (_saveLoadModal == null) return;
            if (_creditsModal != null && _creditsModal.IsOpen) _creditsModal.Close();
            _saveLoadModal.Open(allowSave: false, onClosedWithoutLoad: () =>
            {
                if (_inMainMenu && _mainMenuView != null) _mainMenuView.Show();
                SyncInputBlocking();
            });
            SyncInputBlocking();
        }

        public void OpenSaveLoadFromPause()
        {
            if (_saveLoadModal == null) return;
            if (_pauseSettingsModal != null && _pauseSettingsModal.IsOpen) _pauseSettingsModal.Close(false);
            _saveLoadModal.Open(allowSave: true, onClosedWithoutLoad: () =>
            {
                if (!_inMainMenu) ReopenPauseMenu();
            });
            SyncInputBlocking();
        }

        public void OpenPropertyBrowserFromPause()
        {
            if (_propertyBrowserModal == null) return;
            if (_pauseSettingsModal != null && _pauseSettingsModal.IsOpen) _pauseSettingsModal.Close(false);
            _propertyBrowserModal.Open(fromMainMenu: false, onClosedWithoutStart: () =>
            {
                if (!_inMainMenu) ReopenPauseMenu();
            });
            SyncInputBlocking();
        }

        public void ReturnToMainMenu()
        {
            ShowMainMenu(resetDemoWorld: true);
        }

        public void QuitGame()
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            UnityEngine.Application.Quit();
#endif
        }

        public bool IsAnyModalOpen()
        {
            return (_propertyBrowserModal != null && _propertyBrowserModal.IsOpen) ||
                   (_saveLoadModal != null && _saveLoadModal.IsOpen) ||
                   (_nightReportModal != null && _nightReportModal.IsOpen) ||
                   (_executiveDecisionModal != null && _executiveDecisionModal.IsOpen) ||
                   (_creditsModal != null && _creditsModal.IsOpen) ||
                   (_pauseSettingsModal != null && _pauseSettingsModal.IsOpen) ||
                   (_gameOverModal != null && _gameOverModal.IsOpen);
        }

        public void SyncInputBlocking()
        {
            bool blocked = _inMainMenu || IsAnyModalOpen();
            if (_simulationHost != null) _simulationHost.SetGameplayBlocked(blocked);
            if (_cameraController != null)
            {
                _cameraController.SetInputBlocked(blocked);
                _cameraController.SetMenuOrbitMode(_inMainMenu);
            }
            if (_buildTool != null) _buildTool.SetInputBlocked(blocked);
        }

        public void CycleOverlayMode()
        {
            if (_overlayController == null) return;
            Array values = Enum.GetValues(typeof(OverlayMode));
            int count = values.Length > 0 ? values.Length : 1;
            OverlayMode next = (OverlayMode)(((int)_overlayController.CurrentMode + 1) % count);
            _overlayController.SetMode(next);
            _topBar.Refresh(Game, _activeTab, next);
        }

        public void ToggleWallsOverlay()
        {
            if (_overlayController != null)
            {
                _overlayController.ToggleWalls();
                if (_worldLensBar != null)
                {
                    _worldLensBar.Refresh(_overlayController.CurrentMode, _overlayController.WallsHidden, _overlayController.LabelsVisible);
                }
            }
        }

        public void ToggleLabelsOverlay()
        {
            if (_overlayController != null)
            {
                _overlayController.ToggleLabels();
                if (_worldLensBar != null)
                {
                    _worldLensBar.Refresh(_overlayController.CurrentMode, _overlayController.WallsHidden, _overlayController.LabelsVisible);
                }
            }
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
            if (_inMainMenu)
            {
                if (_gameOverModal != null) _gameOverModal.Refresh(null);
                if (_mainMenuView != null) _mainMenuView.RefreshContinueSlot();
                return;
            }

            IGameApplicationService game = Game;

            _topBar.Refresh(game, _activeTab, CurrentOverlayMode());
            _bottomBar.Refresh(game, _buildTool, _activeTab);
            _eventTicker.Refresh(game);
            _eventBanner.PollState(game);
            _liveSidebar.Refresh(game);
            if (_worldLensBar != null && _overlayController != null)
            {
                _worldLensBar.Refresh(_overlayController.CurrentMode, _overlayController.WallsHidden, _overlayController.LabelsVisible);
            }
            if (_mentorMissionCard != null) _mentorMissionCard.Refresh(game);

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
                PlacedRoomId? targetRoom = _overrideRoomId.HasValue
                    ? _overrideRoomId
                    : (_buildTool != null ? _buildTool.SelectedRoomId : null);
                _roomInspector.Refresh(game, targetRoom);
            }

            if (_notificationQueue != null)
            {
                _notificationQueue.SyncActiveIncidents(game);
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
                    case ManagementTab.Research: _researchPanel.Refresh(game); break;
                    case ManagementTab.WorldMap: _worldMapPanel.Refresh(game); break;
                }
            }

            UpdateOverlayPositions();

            bool otherModalOpen = (_saveLoadModal != null && _saveLoadModal.IsOpen) ||
                                  (_propertyBrowserModal != null && _propertyBrowserModal.IsOpen) ||
                                  (_nightReportModal != null && _nightReportModal.IsOpen) ||
                                  (_executiveDecisionModal != null && _executiveDecisionModal.IsOpen) ||
                                  (_creditsModal != null && _creditsModal.IsOpen) ||
                                  (_pauseSettingsModal != null && _pauseSettingsModal.IsOpen);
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
            if (_inMainMenu) return;
            if (_notificationQueue != null)
            {
                _notificationQueue.PushGeneralToast(message, severity, durationSeconds);
            }
        }

        private void HandleAutoPauseTriggered(TickResultDto result)
        {
            if (_inMainMenu) return;
            if (_notificationQueue != null)
            {
                if (result != null && result.CriticalAlerts != null && result.CriticalAlerts.Count > 0)
                {
                    int maxAlerts = Math.Min(3, result.CriticalAlerts.Count);
                    for (int i = 0; i < maxAlerts; i++)
                    {
                        string alert = result.CriticalAlerts[i];
                        if (!string.IsNullOrWhiteSpace(alert))
                        {
                            _notificationQueue.PushCriticalAlert("PAUSED \u00B7 CRITICAL ALERT", alert);
                        }
                    }
                }
                else
                {
                    _notificationQueue.PushCriticalAlert("PAUSED \u00B7 CRITICAL ALERT", "Simulation paused for an urgent event.");
                }
            }

            RefreshAll();
        }

        public void HandleToolsPopoverChanged()
        {
            UpdateOverlayPositions();
        }

        private void UpdateOverlayPositions()
        {
            bool overdraftVisible = _topBar != null && _topBar.IsOverdraftBannerVisible;
            bool drawerOpen = _drawerGo != null && _drawerGo.activeSelf;
            bool wideDrawerOpen = drawerOpen && (_activeTab == ManagementTab.Research || _activeTab == ManagementTab.WorldMap);
            bool toolsOpen = _topBar != null && _topBar.IsToolsOpen;

            if (toolsOpen && _liveSidebar != null && _liveSidebar.IsExpanded)
            {
                _liveSidebar.SetExpanded(false);
            }

            if (_worldLensBar != null)
            {
                _worldLensBar.SetElevatorVisible(!drawerOpen);
            }

            if (_eventBanner != null)
            {
                _eventBanner.SetOverdraftVisible(overdraftVisible);
                if (_gameplayHudRoot != null)
                {
                    Transform bannerGo = _gameplayHudRoot.Find("EventBanner");
                    if (bannerGo != null && wideDrawerOpen)
                    {
                        bannerGo.gameObject.SetActive(false);
                    }
                }
            }

            if (_liveSidebar != null) _liveSidebar.SetOverdraftVisible(overdraftVisible);
            if (_mentorMissionCard != null) _mentorMissionCard.SetOverdraftVisible(overdraftVisible);

            // Position bottom-left contextual inspectors directly above EventTickerView
            float tickerH = _eventTicker != null ? _eventTicker.CurrentHeight : UiTheme.EventTickerExpandedHeight;
            float inspectorBottom = 12f + tickerH + 8f;
            if (_roomInspector != null) _roomInspector.SetBottomOffset(inspectorBottom);
            if (_employeeInspector != null) _employeeInspector.SetBottomOffset(inspectorBottom);
            if (_guestInspector != null) _guestInspector.SetBottomOffset(inspectorBottom);

            // Keep NotificationQueue clear of ManagementDrawer / LiveSidebar / collapsed toggle chip
            if (_notificationQueue != null)
            {
                bool sidebarExpanded = _liveSidebar != null && _liveSidebar.IsExpanded;
                float activeDrawerW = drawerOpen && _drawerRt != null ? _drawerRt.sizeDelta.x : UiTheme.DrawerWidth;
                _notificationQueue.UpdatePosition(drawerOpen, sidebarExpanded, overdraftVisible, activeDrawerW);
            }
        }

        private void HandleEscapePressed()
        {
            // 1. Top-most modals first
            if (_creditsModal != null && _creditsModal.IsOpen)
            {
                _creditsModal.Close();
                SyncInputBlocking();
                return;
            }

            if (_nightReportModal != null && _nightReportModal.IsOpen)
            {
                _nightReportModal.Close();
                SyncInputBlocking();
                return;
            }

            if (_executiveDecisionModal != null && _executiveDecisionModal.IsOpen)
            {
                _executiveDecisionModal.Close();
                SyncInputBlocking();
                return;
            }

            if (_saveLoadModal != null && _saveLoadModal.IsOpen)
            {
                _saveLoadModal.Close();
                SyncInputBlocking();
                return;
            }

            if (_propertyBrowserModal != null && _propertyBrowserModal.IsOpen)
            {
                _propertyBrowserModal.Close();
                SyncInputBlocking();
                return;
            }

            if (_pauseSettingsModal != null && _pauseSettingsModal.IsOpen)
            {
                if (_pauseSettingsModal.IsPauseMode)
                {
                    ResumeFromPauseMenu();
                }
                else
                {
                    _pauseSettingsModal.Close();
                    SyncInputBlocking();
                }

                return;
            }

            if (_inMainMenu) return;
            if (_gameOverModal != null && _gameOverModal.IsOpen) return;

            // 2. Popovers and active tools
            if (_topBar != null && _topBar.IsToolsOpen)
            {
                _topBar.CloseToolsPopover();
                return;
            }

            if (_bottomBar != null && _bottomBar.IsBlueprintsOpen)
            {
                _bottomBar.CloseBlueprintsPopup();
                return;
            }

            if (_buildTool != null && _buildTool.TryHandleEscape())
            {
                return;
            }

            if (_bottomBar != null && _bottomBar.IsBuildTrayOpen)
            {
                _bottomBar.CloseBuildTray();
                return;
            }

            if (_activeTab != ManagementTab.None)
            {
                CloseDrawer();
                return;
            }

            // 3. Contextual inspectors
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

            if (_overrideRoomId.HasValue)
            {
                _overrideRoomId = null;
                _roomInspector.Refresh(Game, null);
                return;
            }

            if (_roomInspector != null && _roomInspector.IsOpen && _buildTool != null)
            {
                _buildTool.ClearSelection();
                return;
            }

            // 4. Clean gameplay -> open Pause + Settings menu
            OpenPauseMenu();
        }

        private void HandleGameInitialized(IGameApplicationService game)
        {
            CloseContextualInspectors();
            if (_notificationQueue != null) _notificationQueue.ClearAll();
            TryBindGameEvents();
            if (_inMainMenu)
            {
                if (_mainMenuView != null) _mainMenuView.RefreshContinueSlot();
                SyncInputBlocking();
            }
            else
            {
                RefreshAll();
            }
        }

        private void HandleRoomSelected(PlacedRoomId? id)
        {
            _overrideRoomId = null;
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
            if (_bottomBar != null)
            {
                if (mode != BuildToolMode.Select && !_bottomBar.IsBuildTrayOpen)
                {
                    _bottomBar.SetBuildTrayOpen(true);
                }

                _bottomBar.Refresh(Game, _buildTool, _activeTab);
            }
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
            if (_worldLensBar != null && _overlayController != null)
            {
                _worldLensBar.Refresh(mode, _overlayController.WallsHidden, _overlayController.LabelsVisible);
            }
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
            {
                if (_notificationQueue != null)
                {
                    _notificationQueue.Push(new NotificationItem
                    {
                        Key = "tier_" + (int)e.NewTier,
                        Kind = NotificationKind.TierUnlocked,
                        Severity = ToastSeverity.Success,
                        Title = "TIER UNLOCKED",
                        Body = UiTheme.FormatTierName(e.NewTier) + " is now open!",
                        ExpireTime = Time.unscaledTime + 12f,
                        PrimaryActionLabel = "Tiers",
                        PrimaryAction = () => ToggleManagementTab(ManagementTab.Progression)
                    });
                }
            }));

            _eventSubscriptions.Add(bus.Subscribe<EmployeeLowMoraleWarningEvent>(e =>
            {
                if (_notificationQueue != null)
                {
                    EmployeeId empId = e.EmployeeId;
                    _notificationQueue.Push(new NotificationItem
                    {
                        Key = "morale_" + empId,
                        Kind = NotificationKind.LowMorale,
                        Severity = ToastSeverity.Warning,
                        Title = "LOW MORALE",
                        Body = e.DisplayName + " morale critical (Day " + e.ConsecutiveDays + ").",
                        ExpireTime = Time.unscaledTime + 15f,
                        PrimaryActionLabel = "Inspect",
                        PrimaryAction = () => OpenEmployeeInspector(empId)
                    });
                }
            }));

            _eventSubscriptions.Add(bus.Subscribe<EmployeeResignedEvent>(e =>
                ShowToast(e.DisplayName + " resigned due to low morale!", ToastSeverity.Error, 6f)));

            _eventSubscriptions.Add(bus.Subscribe<OverdraftWarningChangedEvent>(e =>
            {
                if (e.IsInOverdraft)
                {
                    if (_notificationQueue != null)
                    {
                        _notificationQueue.Push(new NotificationItem
                        {
                            Key = "overdraft_warn",
                            Kind = NotificationKind.BankruptcyWarning,
                            Severity = ToastSeverity.Error,
                            Title = "BANKRUPTCY WARNING",
                            Body = "Overdraft Day " + e.ConsecutiveDays + ". Check Loans or cut costs!",
                            ExpireTime = -1f,
                            PrimaryActionLabel = "Loans",
                            PrimaryAction = () => ToggleManagementTab(ManagementTab.Loans)
                        });
                    }
                }
                else
                {
                    ShowToast("Cash balance recovered above zero.", ToastSeverity.Success, 4f);
                }
            }));

            _eventSubscriptions.Add(bus.Subscribe<BankruptcyTriggeredEvent>(e =>
                ShowToast("Bankruptcy triggered: " + e.Reason, ToastSeverity.Error, 8f)));

            _eventSubscriptions.Add(bus.Subscribe<IncidentSpawnedEvent>(e =>
            {
                if (_notificationQueue == null) return;
                PlacedRoomId? roomId = null;
                int? tx = null;
                int? ty = null;
                string roomPart = string.Empty;
                if (e.TargetUnitId.HasValue && _boundGame != null && _boundGame.HasActiveGame)
                {
                    FloorGridReadModel grid = _boundGame.GetGridView();
                    if (grid != null && grid.Rooms != null)
                    {
                        for (int i = 0; i < grid.Rooms.Count; i++)
                        {
                            PlacedRoomDto r = grid.Rooms[i];
                            if (r.LinkedUnitId.HasValue && r.LinkedUnitId.Value == e.TargetUnitId.Value)
                            {
                                roomId = r.Id;
                                tx = r.WorkAnchorX;
                                ty = r.WorkAnchorY;
                                roomPart = string.IsNullOrEmpty(r.Label) ? string.Empty : ("Rm " + r.Label + " - ");
                                break;
                            }
                        }
                    }
                }

                string msg = roomPart + (string.IsNullOrEmpty(e.Summary) ? UiTheme.FormatIncidentType(e.Type) : e.Summary);
                _notificationQueue.Push(new NotificationItem
                {
                    Key = "inc_" + e.IncidentId,
                    Kind = NotificationKind.IncidentSpawned,
                    Severity = ToastSeverity.Error,
                    Title = "INCIDENT: " + UiTheme.FormatIncidentType(e.Type).ToUpperInvariant(),
                    Body = msg,
                    ExpireTime = -1f,
                    IncidentId = e.IncidentId,
                    TargetRoomId = roomId,
                    TargetTileX = tx,
                    TargetTileY = ty,
                    SuggestedCompensation = e.SuggestedCompensation
                });
            }));

            _eventSubscriptions.Add(bus.Subscribe<IncidentResolvedEvent>(e =>
            {
                if (_notificationQueue != null) _notificationQueue.RemoveByIncidentId(e.IncidentId);
            }));

            _eventSubscriptions.Add(bus.Subscribe<IncidentEscalatedEvent>(e =>
            {
                if (_notificationQueue != null) _notificationQueue.RemoveByIncidentId(e.IncidentId);
                ShowToast("Incident escalated: " + UiTheme.FormatIncidentType(e.Type) + "!", ToastSeverity.Error, 6f);
            }));

            _eventSubscriptions.Add(bus.Subscribe<CriticRevealedEvent>(e =>
            {
                if (_notificationQueue != null)
                {
                    _notificationQueue.Push(new NotificationItem
                    {
                        Key = "critic_" + e.ReservationId,
                        Kind = NotificationKind.CriticRevealed,
                        Severity = ToastSeverity.Success,
                        Title = "CRITIC REVEALED",
                        Body = e.GuestName + " scored " + e.SatisfactionScore.ToString("0") + "/100 (+" + e.PrestigePointsAwarded + " PP).",
                        ExpireTime = Time.unscaledTime + 18f,
                        PrimaryActionLabel = "Reviews",
                        PrimaryAction = () => ToggleManagementTab(ManagementTab.Reviews)
                    });
                }
            }));

            _eventSubscriptions.Add(bus.Subscribe<NightAuditCompletedEvent>(e =>
            {
                if (_notificationQueue != null)
                {
                    int day = e.Day.DayNumber;
                    _notificationQueue.Push(new NotificationItem
                    {
                        Key = "night_report_" + day,
                        Kind = NotificationKind.NightReport,
                        Severity = ToastSeverity.Info,
                        Title = "NIGHT REPORT: DAY " + day,
                        Body = "Occ " + e.OccupancyPercent.ToString("0.0") + "% | RevPAR " + e.RevPar.Amount.ToString("0") + ".",
                        ExpireTime = Time.unscaledTime + 25f,
                        DayNumber = day,
                        PrimaryActionLabel = "Digest",
                        PrimaryAction = () => OpenNightReportModal(day)
                    });
                }
            }));

            _eventSubscriptions.Add(bus.Subscribe<RoomTemplateSavedEvent>(e =>
                ShowToast("Blueprint saved: " + e.Name, ToastSeverity.Success, 3.0f)));

            _eventSubscriptions.Add(bus.Subscribe<ActiveHotelSwitchedEvent>(e =>
            {
                ForceRefreshWorldView();
                ShowToast("Entered " + (string.IsNullOrEmpty(e.HotelName) ? e.CountryCode : e.HotelName) + " hotel", ToastSeverity.Success, 3.2f);
            }));

            _eventSubscriptions.Add(bus.Subscribe<ResearchCompletedEvent>(e =>
                ShowToast("Research complete: " + e.NodeName, ToastSeverity.Success, 4.5f)));

            _eventSubscriptions.Add(bus.Subscribe<ExecutiveDecisionSpawnedEvent>(e =>
                ShowToast("Executive decision: " + e.Title, ToastSeverity.Warning, 5.0f)));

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

            _eventSubscriptions.Add(bus.Subscribe<MentorMissionCompletedEvent>(e =>
            {
                if (Hotelium.Presentation.Audio.HoteliumAudioManager.Instance != null)
                {
                    Hotelium.Presentation.Audio.HoteliumAudioManager.Instance.PlayCue("checkin_bell", 0.03f);
                }
                ShowToast("Goal ready to claim: " + e.Title, ToastSeverity.Success, 4.0f);
            }));

            _eventSubscriptions.Add(bus.Subscribe<MentorMissionClaimedEvent>(e =>
            {
                ShowToast("Claimed '" + e.Title + "' (+\u20AC" + e.CashReward.ToString("0") + ", +" + e.PrestigeReward + "P)", ToastSeverity.Success, 4.0f);
                if (_notificationQueue != null)
                {
                    _notificationQueue.Push(new NotificationItem
                    {
                        Key = "mentor_claimed_" + e.MissionId,
                        Kind = NotificationKind.TierUnlocked,
                        Severity = ToastSeverity.Success,
                        Title = "GOAL CLAIMED",
                        Body = e.Title + " (+\u20AC" + e.CashReward.ToString("0") + ", +" + e.PrestigeReward + "P)",
                        ExpireTime = Time.unscaledTime + 12f
                    });
                }
            }));
        }

        public void TriggerMentorActionHint(string actionHint)
        {
            switch (actionHint)
            {
                case "Build":
                    if (_bottomBar != null) _bottomBar.SetBuildTrayOpen(true);
                    break;
                case "Staff":
                    ToggleManagementTab(ManagementTab.Staff);
                    break;
                case "Reviews":
                    ToggleManagementTab(ManagementTab.Reviews);
                    break;
                case "InspectRoom":
                    ShowToast("Click any room on the floor grid to buy equipment or decor.", ToastSeverity.Info, 3.2f);
                    break;
            }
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
