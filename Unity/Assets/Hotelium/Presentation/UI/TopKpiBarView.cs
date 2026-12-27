using System;
using System.Collections.Generic;
using Hotelium.Application.Common;
using Hotelium.Application.Queries;
using Hotelium.Domain.Common;
using Hotelium.Presentation.Audio;
using Hotelium.Presentation.Camera;
using Hotelium.Presentation.World;
using Hotelium.Simulation.Clock;
using UnityEngine;
using UnityEngine.UI;

namespace Hotelium.Presentation.UI
{
    /// <summary>
    /// Single sleek 56px floating top bar (Big Ambitions x Mad Games Tycoon 2):
    /// Left: Hotel Name + Star pill + Tier + Weather/Event chip.
    /// Center: 5 crisp KPI cards (Cash + P&amp;L arrow, Occupancy %, ADR / RevPAR, Prestige PP, Guests / Staff).
    /// Right: Day/Clock, compact Speed pills, Incident alert chip, Night Report icon, and Quick Tools popover.
    /// Leaves &gt;85% of the screen open for the 3D hotel viewport.
    /// </summary>
    public sealed class TopKpiBarView : MonoBehaviour
    {
        private sealed class FloatingDelta
        {
            public Text Label;
            public Image Arrow;
            public RectTransform Rt;
            public float Elapsed;
            public float Duration;
            public float StartY;
            public Color BaseColor;
        }

        private const float ConsoleTopMargin = 12f;
        private const float ConsoleSideMargin = 16f;
        private const float ConsoleHeight = 78f;
        private const float RibbonY = -(ConsoleTopMargin + ConsoleHeight + 6f); // -96f
        private const float PopoverBaseY = -(ConsoleTopMargin + ConsoleHeight + 8f); // -98f

        private HoteliumUiRoot _root;

        // Top-Left Console: Hotel Crest & Treasury Ledger
        private Text _hotelNameLabel;
        private Text _starValueLabel;
        private Button _btnWorldMap;
        private RectTransform _cashContainer;
        private Text _cashValue;
        private Image _profitArrowImg;
        private Text _profitDeltaText;
        private Text _occValue;
        private Image _occFillBar;
        private RectTransform _occPillRt;
        private Text _revParValue;
        private RectTransform _revParPillRt;
        private Text _guestsStaffValue;
        private RectTransform _guestsPillRt;

        // Top-Left Slim R&D Ribbon
        private Button _btnResearch;
        private Text _researchLabel;
        private Image _researchFillBar;

        // Top-Right Console: Cream Flip-Calendar + Brass Speed + 2x2 Action Keys
        private Text _calTopLabel;
        private Text _calDayLabel;
        private Text _calBottomLabel;
        private Image _dayCycleBar;

        private Button _btnPause;
        private Button _btn1x;
        private Button _btn2x;
        private Button _btn4x;
        private Button _btnNextDay;

        private Button _btnIncidents;
        private Image _incidentDot;
        private Button _btnNightReport;
        private Button _btnTools;
        private Button _btnMenu;

        // Top-Right Decision Alert Banner
        private Button _btnDecisions;
        private Text _decisionLabel;
        private Image _decisionBorderImg;
        private Image _decisionBgImg;
        private bool _decisionPulsing;

        // Top-Center Overdraft / Insolvency Banner
        private GameObject _overdraftBanner;
        private Image _overdraftBannerBorder;
        private Text _overdraftBannerText;
        private bool _insolvencyPulsing;

        // Quick Tools Popover & Overlay Legend Pill
        private RectTransform _toolsPopoverRt;
        private RectTransform _overlayLegendRt;
        private Text _overlayLegendTitle;
        private Image[] _overlayLegendSwatches;
        private Text[] _overlayLegendLabels;
        private Button _btnAutoPlace;
        private Button _btnExpandGrid;
        private Button _btnWalls;
        private Button _btnLabels;
        private Button[] _overlayButtons;
        private readonly OverlayMode[] _overlayModes =
        {
            OverlayMode.None,
            OverlayMode.Quality,
            OverlayMode.RoomCondition,
            OverlayMode.Occupancy,
            OverlayMode.Connectivity,
            OverlayMode.Maintenance
        };
        private Button _btnMuteToggle;
        private Slider _musicSlider;
        private Slider _sfxSlider;
        private Text _musicValueLabel;
        private Text _sfxValueLabel;
        private bool _wallsVisible = true;
        private bool _labelsVisible = true;
        private HoteliumAudioManager _subscribedAudio;

        // Cash ticker & floating delta state
        private bool _hasCashBaseline;
        private string _lastHotelKey = string.Empty;
        private string _currencySymbol = "\u20AC";
        private decimal _targetCash;
        private double _displayedCash;
        private bool _cashNegative;
        private readonly List<FloatingDelta> _floatingDeltas = new List<FloatingDelta>();

        private static readonly string[] Weekdays = { "MON", "TUE", "WED", "THU", "FRI", "SAT", "SUN" };
        private static readonly string[] MonthAbbrs = { "JAN", "FEB", "MAR", "APR", "MAY", "JUN", "JUL", "AUG", "SEP", "OCT", "NOV", "DEC" };
        private static readonly int[] DaysInMonths = { 31, 28, 31, 30, 31, 30, 31, 31, 30, 31, 30, 31 };

        public event Action OnResearchClicked;
        public event Action OnWorldMapClicked;
        public event Action OnDecisionsClicked;

        public bool IsOverdraftBannerVisible { get { return _overdraftBanner != null && _overdraftBanner.activeSelf; } }
        public bool IsToolsOpen { get { return _toolsPopoverRt != null && _toolsPopoverRt.gameObject.activeSelf; } }

        public void Initialize(HoteliumUiRoot root, RectTransform parent)
        {
            _root = root;

            BuildTopLeftConsole(parent);
            BuildResearchRibbon(parent);
            BuildTopRightConsole(parent);
            BuildDecisionBanner(parent);
            BuildOverdraftBanner(parent);
            BuildToolsPopover(parent);
        }

        private void BuildTopLeftConsole(RectTransform parent)
        {
            RectTransform console = UiFactory.CreatePanel("TopLeftConsole", parent, UiTheme.BgPanelDark, UiTheme.BorderBrass, 2f, true, 5, true);
            console.anchorMin = new Vector2(0f, 1f);
            console.anchorMax = new Vector2(0f, 1f);
            console.pivot = new Vector2(0f, 1f);
            console.anchoredPosition = new Vector2(ConsoleSideMargin, -ConsoleTopMargin);
            console.sizeDelta = new Vector2(508f, ConsoleHeight);

            RectTransform fill = UiFactory.GetPanelFill(console);
            RectTransform rootCol = UiFactory.CreateColumn("Layout", fill, 0f, new RectOffset(0, 0, 0, 0));
            UiFactory.Stretch(rootCol);

            // Header Strip (26px Royal Navy)
            RectTransform header = UiFactory.CreateRect("HeaderStrip", rootCol);
            UiFactory.AddImage(header.gameObject, UiTheme.BgPanelHeader, false);
            UiFactory.SetLayout(header.gameObject, minHeight: 26f, prefHeight: 26f);

            RectTransform hRow = UiFactory.CreateRow("HeaderRow", header, 8f, TextAnchor.MiddleLeft, new RectOffset(10, 8, 2, 2));
            UiFactory.Stretch(hRow);

            // Hotel name inside RectMask2D at 240px so long names never bleed
            RectTransform nameMask = UiFactory.CreateRect("NameMask", hRow);
            nameMask.gameObject.AddComponent<RectMask2D>();
            UiFactory.SetLayout(nameMask.gameObject, minWidth: 240f, prefWidth: 240f, minHeight: 20f, prefHeight: 20f);
            _hotelNameLabel = UiFactory.CreateLabel("HotelName", nameMask, "Hotelium", 13, UiTheme.TextPrimary, TextAnchor.MiddleLeft, FontStyle.Bold);
            _hotelNameLabel.horizontalOverflow = HorizontalWrapMode.Wrap;
            _hotelNameLabel.verticalOverflow = VerticalWrapMode.Truncate;
            UiFactory.Stretch(_hotelNameLabel.rectTransform);

            // Star Badge (sprite icon — zero Unicode stars!)
            RectTransform starRow = UiFactory.CreateRow("StarBadge", hRow, 3f, TextAnchor.MiddleCenter);
            UiFactory.SetLayout(starRow.gameObject, minWidth: 52f, prefWidth: 56f, prefHeight: 18f);
            RectTransform starIconRt = UiFactory.CreateRect("Icon", starRow);
            UiFactory.AddIconImage(starIconRt.gameObject, UiIcons.Star, UiTheme.AccentGold, false);
            UiFactory.SetLayout(starIconRt.gameObject, minWidth: 13f, minHeight: 13f, prefWidth: 13f, prefHeight: 13f);
            _starValueLabel = UiFactory.CreateLabel("Val", starRow, "3.0", 11, UiTheme.AccentGold, TextAnchor.MiddleLeft, FontStyle.Bold);
            UiFactory.SetLayout(_starValueLabel.gameObject, prefWidth: 32f, prefHeight: 18f);

            // Spacer
            RectTransform flexSpacer = UiFactory.CreateRect("Spacer", hRow);
            UiFactory.SetLayout(flexSpacer.gameObject, flexWidth: 1f);

            // Clickable Country / World Chip
            _btnWorldMap = UiFactory.CreateButton(
                "WorldMapChip",
                hRow,
                "DE \u00B7 Munich",
                UiTheme.BgPanelDark,
                UiTheme.AccentGold,
                OnWorldMapButtonClicked,
                9,
                148f,
                20f,
                UiTheme.BorderBrassDim,
                FontStyle.Bold);
            UiTooltipTrigger.Attach(_btnWorldMap.gameObject, "World & Concept", "Open World Map to inspect countries, concepts & owned hotels", "F8");

            // 1px bottom BorderBrassDim hairline
            RectTransform hairline = UiFactory.CreateRect("HeaderHairline", rootCol);
            UiFactory.AddImage(hairline.gameObject, UiTheme.BorderBrassDim, false);
            UiFactory.SetLayout(hairline.gameObject, minHeight: 1f, prefHeight: 1f);

            // Body Row (47px) — 4 spacious columns each with RectMask2D
            RectTransform bodyRow = UiFactory.CreateRow("BodyRow", rootCol, 6f, TextAnchor.MiddleLeft, new RectOffset(6, 6, 2, 2));
            UiFactory.SetLayout(bodyRow.gameObject, flexHeight: 1f, minHeight: 47f, prefHeight: 47f);

            // Col 1: Treasury Cash (186px)
            _cashContainer = CreateMaskedColumn(bodyRow, "CashCol", 186f, 42f);
            var cashCol = _cashContainer.gameObject.AddComponent<VerticalLayoutGroup>();
            cashCol.spacing = 1f;
            cashCol.childAlignment = TextAnchor.MiddleLeft;
            cashCol.childControlWidth = true;
            cashCol.childControlHeight = true;
            cashCol.childForceExpandWidth = true;
            cashCol.childForceExpandHeight = false;
            cashCol.padding = new RectOffset(4, 2, 1, 1);

            _cashValue = UiFactory.CreateLabel("CashVal", _cashContainer, "\u20AC60,000", 20, UiTheme.TextPrimary, TextAnchor.MiddleLeft, FontStyle.Bold);
            _cashValue.verticalOverflow = VerticalWrapMode.Overflow;
            UiFactory.SetLayout(_cashValue.gameObject, minHeight: 24f, prefHeight: 24f);

            RectTransform deltaRow = UiFactory.CreateRow("DeltaRow", _cashContainer, 3f, TextAnchor.MiddleLeft);
            UiFactory.SetLayout(deltaRow.gameObject, minHeight: 14f, prefHeight: 14f);
            RectTransform arrowRt = UiFactory.CreateRect("Arrow", deltaRow);
            _profitArrowImg = UiFactory.AddIconImage(arrowRt.gameObject, UiIcons.ArrowUp, UiTheme.Success, false);
            UiFactory.SetLayout(arrowRt.gameObject, minWidth: 9f, minHeight: 9f, prefWidth: 9f, prefHeight: 9f);
            _profitDeltaText = UiFactory.CreateLabel("ProfitDelta", deltaRow, "+\u20AC0/d", 10, UiTheme.Success, TextAnchor.MiddleLeft, FontStyle.Bold);
            UiFactory.SetLayout(_profitDeltaText.gameObject, flexWidth: 1f, prefHeight: 14f);

            UiTooltipTrigger.Attach(_cashContainer.gameObject, "Treasury Cash", "Available funds & projected daily net cash flow", "F1");

            // Vertical brass divider
            RectTransform vDiv = UiFactory.CreateRect("CashDivider", bodyRow);
            UiFactory.AddImage(vDiv.gameObject, UiTheme.BorderBrassDim, false);
            UiFactory.SetLayout(vDiv.gameObject, minWidth: 1f, prefWidth: 1f, minHeight: 34f, prefHeight: 34f);

            // Col 2: OCCUPANCY (82px)
            _occPillRt = CreateMaskedColumn(bodyRow, "OccCol", 82f, 42f);
            BuildMetricColumn(_occPillRt, "OCCUPANCY", "0%", out _occValue, withBar: true, out _occFillBar);
            UiTooltipTrigger.Attach(_occPillRt.gameObject, "Occupancy", "Share of bookable guest rooms occupied tonight", "F2");

            // Col 3: REVPAR (90px)
            _revParPillRt = CreateMaskedColumn(bodyRow, "RevParCol", 90f, 42f);
            BuildMetricColumn(_revParPillRt, "REVPAR", "\u20AC0", out _revParValue, withBar: false, out _);
            UiTooltipTrigger.Attach(_revParPillRt.gameObject, "RevPAR", "Revenue per available room", "F1");

            // Col 4: GUESTS / STAFF (108px)
            _guestsPillRt = CreateMaskedColumn(bodyRow, "GuestsCol", 108f, 42f);
            BuildMetricColumn(_guestsPillRt, "GUESTS / STAFF", "0 / 0", out _guestsStaffValue, withBar: false, out _);
            UiTooltipTrigger.Attach(_guestsPillRt.gameObject, "Guests / Staff", "Active guests and employees", "F4");
        }

        private void BuildResearchRibbon(RectTransform parent)
        {
            RectTransform ribbon = UiFactory.CreatePanel("ResearchRibbon", parent, UiTheme.BgPanelHeader, UiTheme.BorderBrassDim, 1f, true, 4, true);
            ribbon.anchorMin = new Vector2(0f, 1f);
            ribbon.anchorMax = new Vector2(0f, 1f);
            ribbon.pivot = new Vector2(0f, 1f);
            ribbon.anchoredPosition = new Vector2(ConsoleSideMargin, RibbonY);
            ribbon.sizeDelta = new Vector2(292f, 28f);

            RectTransform fill = UiFactory.GetPanelFill(ribbon);
            Image bgImg = fill.GetComponent<Image>();
            _btnResearch = ribbon.gameObject.AddComponent<Button>();
            _btnResearch.targetGraphic = bgImg;
            _btnResearch.onClick.AddListener(OnResearchButtonClicked);
            _btnResearch.gameObject.AddComponent<UiButtonJuice>();

            RectTransform mask = UiFactory.CreateRect("TextMask", fill);
            mask.gameObject.AddComponent<RectMask2D>();
            UiFactory.Stretch(mask, 10f, 4f, 10f, 3f);

            _researchLabel = UiFactory.CreateLabel("ResearchText", mask, "R&D: Select Project", 10, UiTheme.TextPrimary, TextAnchor.MiddleLeft, FontStyle.Bold);
            _researchLabel.horizontalOverflow = HorizontalWrapMode.Wrap;
            _researchLabel.verticalOverflow = VerticalWrapMode.Truncate;
            UiFactory.Stretch(_researchLabel.rectTransform);

            // Slim bottom gold progress fill
            RectTransform barTrack = UiFactory.CreateRect("ProgressTrack", fill);
            barTrack.anchorMin = new Vector2(0f, 0f);
            barTrack.anchorMax = new Vector2(1f, 0f);
            barTrack.pivot = new Vector2(0.5f, 0f);
            barTrack.offsetMin = Vector2.zero;
            barTrack.offsetMax = new Vector2(0f, 3f);
            UiFactory.AddImage(barTrack.gameObject, UiTheme.BgTrack, false);

            RectTransform barFill = UiFactory.CreateRect("ProgressFill", barTrack);
            barFill.anchorMin = new Vector2(0f, 0f);
            barFill.anchorMax = new Vector2(0f, 1f);
            barFill.offsetMin = Vector2.zero;
            barFill.offsetMax = Vector2.zero;
            _researchFillBar = UiFactory.AddImage(barFill.gameObject, UiTheme.AccentGold, false);

            UiTooltipTrigger.Attach(ribbon.gameObject, "Research & Development", "Click to open R&D tree and unlock floors, amenities & upgrades", "F7");
        }

        private void BuildTopRightConsole(RectTransform parent)
        {
            RectTransform console = UiFactory.CreatePanel("TopRightConsole", parent, UiTheme.BgPanelDark, UiTheme.BorderBrass, 2f, true, 5, true);
            console.anchorMin = new Vector2(1f, 1f);
            console.anchorMax = new Vector2(1f, 1f);
            console.pivot = new Vector2(1f, 1f);
            console.anchoredPosition = new Vector2(-ConsoleSideMargin, -ConsoleTopMargin);
            console.sizeDelta = new Vector2(452f, ConsoleHeight);

            RectTransform fill = UiFactory.GetPanelFill(console);
            RectTransform row = UiFactory.CreateRow("Row", fill, 5f, TextAnchor.MiddleCenter, new RectOffset(6, 6, 5, 5));
            UiFactory.Stretch(row);

            // 1. Cream Parchment Flip-Calendar Card (136 x 64px)
            RectTransform calPanel = UiFactory.CreatePanel("FlipCalendar", row, UiTheme.BgLedgerCream, UiTheme.BorderBrass, 1f, false, 3, false);
            UiFactory.SetLayout(calPanel.gameObject, minWidth: 136f, prefWidth: 136f, minHeight: 64f, prefHeight: 64f);
            RectTransform calFill = UiFactory.GetPanelFill(calPanel);
            calFill.gameObject.AddComponent<RectMask2D>();

            // Top Royal Navy mini-band (15px)
            RectTransform calTop = UiFactory.CreateRect("TopBand", calFill);
            calTop.anchorMin = new Vector2(0f, 1f);
            calTop.anchorMax = new Vector2(1f, 1f);
            calTop.pivot = new Vector2(0.5f, 1f);
            calTop.offsetMin = new Vector2(0f, -15f);
            calTop.offsetMax = Vector2.zero;
            UiFactory.AddImage(calTop.gameObject, UiTheme.BgPanelHeader, false);
            _calTopLabel = UiFactory.CreateLabel("CalTop", calTop, "Y1 \u00B7 WINTER", 9, UiTheme.TextPrimary, TextAnchor.MiddleCenter, FontStyle.Bold);
            UiFactory.Stretch(_calTopLabel.rectTransform);

            // Center DAY label (17pt Bold, TextDarkInk)
            _calDayLabel = UiFactory.CreateLabel("CalDay", calFill, "DAY 1", 17, UiTheme.TextDarkInk, TextAnchor.MiddleCenter, FontStyle.Bold);
            _calDayLabel.rectTransform.anchorMin = new Vector2(0f, 0f);
            _calDayLabel.rectTransform.anchorMax = new Vector2(1f, 1f);
            _calDayLabel.rectTransform.offsetMin = new Vector2(2f, 16f);
            _calDayLabel.rectTransform.offsetMax = new Vector2(-2f, -15f);

            // Bottom weekday / date (10pt Bold, TextDarkInk)
            _calBottomLabel = UiFactory.CreateLabel("CalBot", calFill, "MON \u00B7 JAN 1", 10, UiTheme.TextDarkInk, TextAnchor.MiddleCenter, FontStyle.Bold);
            _calBottomLabel.rectTransform.anchorMin = new Vector2(0f, 0f);
            _calBottomLabel.rectTransform.anchorMax = new Vector2(1f, 0f);
            _calBottomLabel.rectTransform.pivot = new Vector2(0.5f, 0f);
            _calBottomLabel.rectTransform.offsetMin = new Vector2(2f, 3f);
            _calBottomLabel.rectTransform.offsetMax = new Vector2(-2f, 17f);

            // 3px gold day-cycle progress bar along bottom edge
            RectTransform cycleTrack = UiFactory.CreateRect("DayCycleTrack", calFill);
            cycleTrack.anchorMin = new Vector2(0f, 0f);
            cycleTrack.anchorMax = new Vector2(1f, 0f);
            cycleTrack.pivot = new Vector2(0.5f, 0f);
            cycleTrack.offsetMin = Vector2.zero;
            cycleTrack.offsetMax = new Vector2(0f, 3f);
            UiFactory.AddImage(cycleTrack.gameObject, new Color(0f, 0f, 0f, 0.16f), false);

            RectTransform cycleFill = UiFactory.CreateRect("DayCycleFill", cycleTrack);
            cycleFill.anchorMin = new Vector2(0f, 0f);
            cycleFill.anchorMax = new Vector2(0.5f, 1f);
            cycleFill.offsetMin = Vector2.zero;
            cycleFill.offsetMax = Vector2.zero;
            _dayCycleBar = UiFactory.AddImage(cycleFill.gameObject, UiTheme.AccentGold, false);

            // 2. Tactile Brass Speed Keys (198px wide row: 34+34+36+36+42 = 182 + 4*3 = 194 <= 198)
            RectTransform speedRow = UiFactory.CreateRow("SpeedKeys", row, 3f, TextAnchor.MiddleCenter);
            UiFactory.SetLayout(speedRow.gameObject, minWidth: 198f, prefWidth: 198f, minHeight: 44f, prefHeight: 44f);

            _btnPause = UiFactory.CreateButton("SpeedPause", speedRow, string.Empty, UiIcons.Pause, UiTheme.BtnNeutral, UiTheme.TextPrimary, () => SetSpeed(SimulationSpeed.Paused), 10, 34f, 40f, UiTheme.BorderBrassDim, FontStyle.Bold, 13f);
            UiTooltipTrigger.Attach(_btnPause.gameObject, "Pause", "Freeze simulation time", "Space");

            _btn1x = UiFactory.CreateButton("Speed1x", speedRow, "1x", UiTheme.BtnNeutral, UiTheme.TextPrimary, () => SetSpeed(SimulationSpeed.Normal1x), 11, 34f, 40f, UiTheme.BorderBrassDim, FontStyle.Bold);
            UiTooltipTrigger.Attach(_btn1x.gameObject, "Normal Speed", "Standard day pace", "1");

            _btn2x = UiFactory.CreateButton("Speed2x", speedRow, "2x", UiTheme.BtnNeutral, UiTheme.TextPrimary, () => SetSpeed(SimulationSpeed.Fast2x), 11, 36f, 40f, UiTheme.BorderBrassDim, FontStyle.Bold);
            UiTooltipTrigger.Attach(_btn2x.gameObject, "Fast Speed", "2x simulation speed", "2");

            _btn4x = UiFactory.CreateButton("Speed4x", speedRow, "4x", UiTheme.BtnNeutral, UiTheme.TextPrimary, () => SetSpeed(SimulationSpeed.VeryFast4x), 11, 36f, 40f, UiTheme.BorderBrassDim, FontStyle.Bold);
            UiTooltipTrigger.Attach(_btn4x.gameObject, "Very Fast Speed", "4x simulation speed", "3");

            _btnNextDay = UiFactory.CreateButton("NextDayBtn", speedRow, "+1D", UiTheme.BgPanelHeader, UiTheme.AccentGold, OnNextDayClicked, 10, 42f, 40f, UiTheme.BorderBrassDim, FontStyle.Bold);
            UiTooltipTrigger.Attach(_btnNextDay.gameObject, "Advance 1 Day", "Skip directly to tomorrow's summary");

            // 3. Compact Action Keys (92px wide, clean 2x2 grid of 42x28px buttons)
            RectTransform actionGrid = UiFactory.CreateColumn("ActionKeys", row, 4f, new RectOffset(2, 2, 2, 2));
            UiFactory.SetLayout(actionGrid.gameObject, minWidth: 92f, prefWidth: 92f, minHeight: 64f, prefHeight: 64f);

            RectTransform topActionRow = UiFactory.CreateRow("TopActions", actionGrid, 4f, TextAnchor.MiddleCenter);
            UiFactory.SetLayout(topActionRow.gameObject, minHeight: 28f, prefHeight: 28f);
            RectTransform botActionRow = UiFactory.CreateRow("BotActions", actionGrid, 4f, TextAnchor.MiddleCenter);
            UiFactory.SetLayout(botActionRow.gameObject, minHeight: 28f, prefHeight: 28f);

            _btnIncidents = UiFactory.CreateButton("IncidentBtn", topActionRow, string.Empty, UiIcons.AlertBell, UiTheme.BtnNeutral, UiTheme.TextMuted, OnIncidentButtonClicked, 10, 42f, 28f, UiTheme.BorderBrassDim, FontStyle.Bold, 14f);
            _incidentDot = CreateAlertDot(_btnIncidents.transform, UiTheme.Danger);
            _incidentDot.gameObject.SetActive(false);
            UiTooltipTrigger.Attach(_btnIncidents.gameObject, "Alerts & Incidents", "Jump to active hotel incident");

            _btnNightReport = UiFactory.CreateButton("NightReportBtn", topActionRow, string.Empty, UiIcons.Report, UiTheme.BtnNeutral, UiTheme.AccentGold, () =>
            {
                CloseToolsPopover();
                _root.OpenNightReportModal();
            }, 10, 42f, 28f, UiTheme.BorderBrassDim, FontStyle.Bold, 14f);
            UiTooltipTrigger.Attach(_btnNightReport.gameObject, "Night Ledger", "Open daily financial & operations report");

            _btnTools = UiFactory.CreateButton("QuickToolsBtn", botActionRow, string.Empty, UiIcons.Wrench, UiTheme.BtnNeutral, UiTheme.TextPrimary, ToggleToolsPopover, 10, 42f, 28f, UiTheme.BorderBrassDim, FontStyle.Bold, 14f);
            UiTooltipTrigger.Attach(_btnTools.gameObject, "Quick Tools", "Grid tools, overlays, camera & audio controls");

            _btnMenu = UiFactory.CreateButton("PauseMenuBtn", botActionRow, string.Empty, UiIcons.Settings, UiTheme.BtnNeutral, UiTheme.TextPrimary, () =>
            {
                CloseToolsPopover();
                _root.OpenPauseMenu();
            }, 10, 42f, 28f, UiTheme.BorderBrassDim, FontStyle.Bold, 14f);
            UiTooltipTrigger.Attach(_btnMenu.gameObject, "System Menu", "Pause, save, settings & quit", "Esc");
        }

        private void BuildDecisionBanner(RectTransform parent)
        {
            RectTransform panel = UiFactory.CreatePanel("DecisionBanner", parent, UiTheme.BgPanelHeader, UiTheme.BorderBrass, 1.5f, true, 4, true);
            panel.anchorMin = new Vector2(1f, 1f);
            panel.anchorMax = new Vector2(1f, 1f);
            panel.pivot = new Vector2(1f, 1f);
            panel.anchoredPosition = new Vector2(-ConsoleSideMargin, RibbonY);
            panel.sizeDelta = new Vector2(292f, 30f);

            _decisionBorderImg = panel.GetComponent<Image>();
            RectTransform fill = UiFactory.GetPanelFill(panel);
            _decisionBgImg = fill.GetComponent<Image>();

            _btnDecisions = panel.gameObject.AddComponent<Button>();
            _btnDecisions.targetGraphic = _decisionBgImg;
            _btnDecisions.onClick.AddListener(OnDecisionsButtonClicked);
            _btnDecisions.gameObject.AddComponent<UiButtonJuice>();

            _decisionLabel = UiFactory.CreateLabel("Text", fill, "DECISION (1) \u2014 REVIEW", 10, UiTheme.AccentGold, TextAnchor.MiddleCenter, FontStyle.Bold);
            UiFactory.Stretch(_decisionLabel.rectTransform, 8f, 0f, 8f, 0f);
            UiTooltipTrigger.Attach(panel.gameObject, "Executive Decision", "Pending strategic choice awaiting your review");

            panel.gameObject.SetActive(false);
        }

        private void BuildOverdraftBanner(RectTransform parent)
        {
            RectTransform banner = UiFactory.CreatePanel("OverdraftBanner", parent, UiTheme.DangerBg, UiTheme.Danger, 1.5f, true, 4, false);
            banner.anchorMin = new Vector2(0.5f, 1f);
            banner.anchorMax = new Vector2(0.5f, 1f);
            banner.pivot = new Vector2(0.5f, 1f);
            banner.anchoredPosition = new Vector2(0f, -16f);
            banner.sizeDelta = new Vector2(420f, 34f);

            _overdraftBanner = banner.gameObject;
            _overdraftBannerBorder = banner.GetComponent<Image>();

            RectTransform bannerFill = UiFactory.GetPanelFill(banner);
            RectTransform bannerRow = UiFactory.CreateRow("Row", bannerFill, 8f, TextAnchor.MiddleCenter, new RectOffset(12, 12, 2, 2));
            UiFactory.Stretch(bannerRow);

            RectTransform warnIcon = UiFactory.CreateRect("WarnIcon", bannerRow);
            UiFactory.AddIconImage(warnIcon.gameObject, UiIcons.Warning, UiTheme.Warning, false);
            UiFactory.SetLayout(warnIcon.gameObject, minWidth: 14f, minHeight: 14f, prefWidth: 14f, prefHeight: 14f);

            _overdraftBannerText = UiFactory.CreateLabel("Text", bannerRow, string.Empty, 11, UiTheme.Warning, TextAnchor.MiddleCenter, FontStyle.Bold);
            UiFactory.SetLayout(_overdraftBannerText.gameObject, flexWidth: 1f, prefHeight: 22f);

            _overdraftBanner.SetActive(false);
        }

        private static RectTransform CreateMaskedColumn(RectTransform parent, string name, float width, float height)
        {
            RectTransform rt = UiFactory.CreateRect(name, parent);
            rt.gameObject.AddComponent<RectMask2D>();
            UiFactory.SetLayout(rt.gameObject, minWidth: width, prefWidth: width, minHeight: height, prefHeight: height);
            return rt;
        }

        private static void BuildMetricColumn(RectTransform colRt, string caption, string initialValue, out Text valueLabel, bool withBar, out Image fillBar)
        {
            var vlg = colRt.gameObject.AddComponent<VerticalLayoutGroup>();
            vlg.spacing = 1f;
            vlg.childAlignment = TextAnchor.MiddleLeft;
            vlg.childControlWidth = true;
            vlg.childControlHeight = true;
            vlg.childForceExpandWidth = true;
            vlg.childForceExpandHeight = false;
            vlg.padding = new RectOffset(4, 2, 1, 1);

            Text cap = UiFactory.CreateLabel("Cap", colRt, caption, 9, UiTheme.TextMuted, TextAnchor.MiddleLeft, FontStyle.Bold);
            UiFactory.SetLayout(cap.gameObject, minHeight: 12f, prefHeight: 12f);

            valueLabel = UiFactory.CreateLabel("Val", colRt, initialValue, 14, UiTheme.TextPrimary, TextAnchor.MiddleLeft, FontStyle.Bold);
            UiFactory.SetLayout(valueLabel.gameObject, minHeight: 18f, prefHeight: 18f);

            if (withBar)
            {
                RectTransform track = UiFactory.CreateRect("BarTrack", colRt);
                UiFactory.AddImage(track.gameObject, UiTheme.BgTrack, false);
                UiFactory.SetLayout(track.gameObject, minHeight: 3f, prefHeight: 3f);

                RectTransform fill = UiFactory.CreateRect("BarFill", track);
                fill.anchorMin = new Vector2(0f, 0f);
                fill.anchorMax = new Vector2(0f, 1f);
                fill.offsetMin = Vector2.zero;
                fill.offsetMax = Vector2.zero;
                fillBar = UiFactory.AddImage(fill.gameObject, UiTheme.Info, false);
            }
            else
            {
                fillBar = null;
            }
        }

        private void BuildToolsPopover(RectTransform canvasParent)
        {
            _toolsPopoverRt = UiFactory.CreatePanel("QuickToolsPopover", canvasParent, UiTheme.BgPanelSolid, UiTheme.BorderBrass, 1.5f, true, 5, true);
            _toolsPopoverRt.anchorMin = new Vector2(1f, 1f);
            _toolsPopoverRt.anchorMax = new Vector2(1f, 1f);
            _toolsPopoverRt.pivot = new Vector2(1f, 1f);
            _toolsPopoverRt.sizeDelta = new Vector2(310f, 456f);
            _toolsPopoverRt.anchoredPosition = new Vector2(-ConsoleSideMargin, PopoverBaseY);

            RectTransform fill = UiFactory.GetPanelFill(_toolsPopoverRt);
            RectTransform col = UiFactory.CreateColumn("Layout", fill, 7f, new RectOffset(12, 12, 10, 12));
            UiFactory.Stretch(col);

            RectTransform hdr = UiFactory.CreateRow("Header", col, 6f);
            Text title = UiFactory.CreateLabel("Title", hdr, "QUICK TOOLS", 11, UiTheme.AccentGold, TextAnchor.MiddleLeft, FontStyle.Bold);
            UiFactory.SetLayout(title.gameObject, flexWidth: 1f, prefHeight: 20f);
            UiFactory.CreateButton("Close", hdr, "X", UiTheme.BtnNeutral, UiTheme.TextSecondary, CloseToolsPopover, 10, 24f, 22f);

            UiFactory.CreateDivider(col, UiTheme.BorderBrassDim);

            AddPopoverSectionLabel(col, "LAYOUT & GRID");
            RectTransform layoutRow = UiFactory.CreateRow("LayoutRow", col, 6f);
            _btnAutoPlace = UiFactory.CreateButton("AutoPlace", layoutRow, "Auto-Place", UiIcons.AutoPlace, UiTheme.BgPanelHeader, UiTheme.TextPrimary, OnAutoPlaceClicked, 11, 0f, 32f, UiTheme.BorderBrassDim, FontStyle.Bold, 13f);
            UiFactory.SetLayout(_btnAutoPlace.gameObject, flexWidth: 1f);
            _btnExpandGrid = UiFactory.CreateButton("ExpandGrid", layoutRow, "Expand", UiIcons.Expand, UiTheme.BtnNeutral, UiTheme.TextPrimary, OnExpandGridClicked, 11, 0f, 32f, UiTheme.BorderSubtle, FontStyle.Bold, 13f);
            UiFactory.SetLayout(_btnExpandGrid.gameObject, flexWidth: 1.15f);

            AddPopoverSectionLabel(col, "DISPLAY");
            RectTransform visRow = UiFactory.CreateRow("VisRow", col, 6f);
            _btnWalls = UiFactory.CreateButton("ToggleWalls", visRow, "Walls [0]", UiIcons.Walls, UiTheme.BgPanelHeader, UiTheme.AccentGold, OnToggleWallsClicked, 11, 0f, 30f, UiTheme.BorderBrassDim, FontStyle.Bold, 13f);
            UiFactory.SetLayout(_btnWalls.gameObject, flexWidth: 1f);
            _btnLabels = UiFactory.CreateButton("ToggleLabels", visRow, "Labels [6]", UiIcons.Labels, UiTheme.BgPanelHeader, UiTheme.AccentGold, OnToggleLabelsClicked, 11, 0f, 30f, UiTheme.BorderBrassDim, FontStyle.Bold, 13f);
            UiFactory.SetLayout(_btnLabels.gameObject, flexWidth: 1f);

            AddPopoverSectionLabel(col, "DATA OVERLAYS");
            string[] overlayLabels = { "None", "Quality", "Clean", "Occup.", "Connect", "Maint" };
            _overlayButtons = new Button[_overlayModes.Length];

            RectTransform ovRow1 = UiFactory.CreateRow("OvRow1", col, 5f);
            RectTransform ovRow2 = UiFactory.CreateRow("OvRow2", col, 5f);
            for (int i = 0; i < _overlayModes.Length; i++)
            {
                OverlayMode captured = _overlayModes[i];
                RectTransform row = i < 3 ? ovRow1 : ovRow2;
                Button btn = UiFactory.CreateButton("Ov_" + captured, row, overlayLabels[i], UiTheme.BtnNeutral, UiTheme.TextSecondary, () => SetOverlayMode(captured), 10, 0f, 28f, UiTheme.BorderSubtle);
                UiFactory.SetLayout(btn.gameObject, flexWidth: 1f);
                _overlayButtons[i] = btn;
            }

            AddPopoverSectionLabel(col, "CAMERA");
            RectTransform camRow = UiFactory.CreateRow("CamRow", col, 5f);
            Button btnQ = UiFactory.CreateButton("CamQ", camRow, "Q  -45\u00B0", UiTheme.BtnNeutral, UiTheme.TextSecondary, () => RotateCamera(-1), 10, 0f, 28f);
            UiFactory.SetLayout(btnQ.gameObject, flexWidth: 1f);
            Button btnE = UiFactory.CreateButton("CamE", camRow, "E  +45\u00B0", UiTheme.BtnNeutral, UiTheme.TextSecondary, () => RotateCamera(1), 10, 0f, 28f);
            UiFactory.SetLayout(btnE.gameObject, flexWidth: 1f);
            Button btnReset = UiFactory.CreateButton("CamReset", camRow, "Reset", UiTheme.BtnNeutral, UiTheme.TextPrimary, OnResetCameraClicked, 10, 0f, 28f);
            UiFactory.SetLayout(btnReset.gameObject, flexWidth: 1f);

            UiFactory.CreateDivider(col, UiTheme.BorderSubtle);

            AddPopoverSectionLabel(col, "SYSTEM");
            RectTransform sysRow = UiFactory.CreateRow("SysRow", col, 5f);
            Button btnProps = UiFactory.CreateButton("Properties", sysRow, "Properties", UiIcons.Building, UiTheme.BtnNeutral, UiTheme.TextPrimary, () =>
            {
                CloseToolsPopover();
                _root.OpenPropertyBrowser();
            }, 10, 0f, 32f, UiTheme.BorderSubtle, FontStyle.Bold, 12f);
            UiFactory.SetLayout(btnProps.gameObject, flexWidth: 1.15f);

            Button btnSaves = UiFactory.CreateButton("Saves", sysRow, "Saves", UiIcons.Save, UiTheme.BtnNeutral, UiTheme.TextPrimary, () =>
            {
                CloseToolsPopover();
                _root.OpenSaveLoadModal();
            }, 10, 0f, 32f, UiTheme.BorderSubtle, FontStyle.Bold, 12f);
            UiFactory.SetLayout(btnSaves.gameObject, flexWidth: 0.9f);

            Button btnCredits = UiFactory.CreateButton("Credits", sysRow, "Credits", UiIcons.InfoCircle, UiTheme.BtnNeutral, UiTheme.Info, () =>
            {
                CloseToolsPopover();
                _root.OpenCreditsModal();
            }, 10, 0f, 32f, UiTheme.BorderSubtle, FontStyle.Bold, 12f);
            UiFactory.SetLayout(btnCredits.gameObject, flexWidth: 0.95f);

            UiFactory.CreateDivider(col, UiTheme.BorderSubtle);

            RectTransform audioHdr = UiFactory.CreateRow("AudioHdr", col, 6f);
            Text audioLbl = UiFactory.CreateLabel("Lbl", audioHdr, "AUDIO", 10, UiTheme.TextMuted, TextAnchor.MiddleLeft, FontStyle.Bold);
            UiFactory.SetLayout(audioLbl.gameObject, flexWidth: 1f, prefHeight: 20f);
            _btnMuteToggle = UiFactory.CreateButton("MuteToggle", audioHdr, "Mute", UiIcons.SoundOn, UiTheme.BtnNeutral, UiTheme.TextPrimary, OnMuteToggleClicked, 10, 78f, 22f, UiTheme.BorderSubtle, FontStyle.Bold, 12f);

            RectTransform musicRow = UiFactory.CreateRow("MusicRow", col, 8f);
            Text musicLbl = UiFactory.CreateLabel("Lbl", musicRow, "Music", UiTheme.FontCaption, UiTheme.TextSecondary, TextAnchor.MiddleLeft);
            UiFactory.SetLayout(musicLbl.gameObject, minWidth: 40f, prefWidth: 42f, prefHeight: 18f);
            _musicSlider = UiFactory.CreateSlider("MusicSlider", musicRow, 0f, 1f, 0.7f, OnMusicSliderChanged, false, 18f);
            _musicValueLabel = UiFactory.CreateLabel("Val", musicRow, "70%", UiTheme.FontCaption, UiTheme.TextPrimary, TextAnchor.MiddleRight, FontStyle.Bold);
            UiFactory.SetLayout(_musicValueLabel.gameObject, minWidth: 34f, prefWidth: 36f, prefHeight: 18f);

            RectTransform sfxRow = UiFactory.CreateRow("SfxRow", col, 8f);
            Text sfxLbl = UiFactory.CreateLabel("Lbl", sfxRow, "SFX", UiTheme.FontCaption, UiTheme.TextSecondary, TextAnchor.MiddleLeft);
            UiFactory.SetLayout(sfxLbl.gameObject, minWidth: 40f, prefWidth: 42f, prefHeight: 18f);
            _sfxSlider = UiFactory.CreateSlider("SfxSlider", sfxRow, 0f, 1f, 0.8f, OnSfxSliderChanged, false, 18f);
            _sfxValueLabel = UiFactory.CreateLabel("Val", sfxRow, "80%", UiTheme.FontCaption, UiTheme.TextPrimary, TextAnchor.MiddleRight, FontStyle.Bold);
            UiFactory.SetLayout(_sfxValueLabel.gameObject, minWidth: 34f, prefWidth: 36f, prefHeight: 18f);

            _toolsPopoverRt.gameObject.SetActive(false);

            BuildOverlayLegendPill(canvasParent);
        }

        private void BuildOverlayLegendPill(RectTransform canvasParent)
        {
            _overlayLegendRt = UiFactory.CreatePanel("OverlayLegendPill", canvasParent, UiTheme.BgPanelSolid, UiTheme.BorderBrassDim, 1f, true, 4, false);
            _overlayLegendRt.anchorMin = new Vector2(1f, 1f);
            _overlayLegendRt.anchorMax = new Vector2(1f, 1f);
            _overlayLegendRt.pivot = new Vector2(1f, 1f);
            _overlayLegendRt.sizeDelta = new Vector2(310f, 30f);
            _overlayLegendRt.anchoredPosition = new Vector2(-ConsoleSideMargin, PopoverBaseY);

            RectTransform fill = UiFactory.GetPanelFill(_overlayLegendRt);
            RectTransform row = UiFactory.CreateRow("LegendRow", fill, 6f, TextAnchor.MiddleLeft, new RectOffset(10, 6, 4, 4));
            UiFactory.Stretch(row);

            _overlayLegendTitle = UiFactory.CreateLabel("Title", row, "OVERLAY", 9, UiTheme.AccentGold, TextAnchor.MiddleLeft, FontStyle.Bold);
            _overlayLegendTitle.verticalOverflow = VerticalWrapMode.Overflow;
            UiFactory.SetLayout(_overlayLegendTitle.gameObject, minWidth: 60f, prefWidth: 64f, prefHeight: 20f);

            _overlayLegendSwatches = new Image[3];
            _overlayLegendLabels = new Text[3];
            for (int i = 0; i < 3; i++)
            {
                RectTransform swRt = UiFactory.CreateRect("Swatch" + i, row);
                Image swImg = swRt.gameObject.AddComponent<Image>();
                swImg.color = Color.white;
                UiFactory.SetLayout(swRt.gameObject, minWidth: 10f, minHeight: 10f, prefWidth: 10f, prefHeight: 10f);
                _overlayLegendSwatches[i] = swImg;

                Text swLbl = UiFactory.CreateLabel("Label" + i, row, string.Empty, 9, UiTheme.TextPrimary, TextAnchor.MiddleLeft, FontStyle.Normal);
                swLbl.verticalOverflow = VerticalWrapMode.Overflow;
                UiFactory.SetLayout(swLbl.gameObject, flexWidth: 1f, prefHeight: 20f);
                _overlayLegendLabels[i] = swLbl;
            }

            UiFactory.CreateButton("ClearOverlay", row, "X", UiTheme.BtnNeutral, UiTheme.TextSecondary, () => SetOverlayMode(OverlayMode.None), 9, 20f, 20f);
            _overlayLegendRt.gameObject.SetActive(false);
        }

        private static void AddPopoverSectionLabel(Transform parent, string text)
        {
            Text lbl = UiFactory.CreateLabel("Sec_" + text, parent, text, 9, UiTheme.TextMuted, TextAnchor.MiddleLeft, FontStyle.Bold);
            UiFactory.SetLayout(lbl.gameObject, prefHeight: 13f);
        }

        private static Image CreateAlertDot(Transform parent, Color color)
        {
            RectTransform rt = UiFactory.CreateRect("AlertDot", parent);
            rt.anchorMin = new Vector2(1f, 1f);
            rt.anchorMax = new Vector2(1f, 1f);
            rt.pivot = new Vector2(1f, 1f);
            rt.anchoredPosition = new Vector2(-3f, -3f);
            rt.sizeDelta = new Vector2(8f, 8f);
            Image img = UiFactory.AddIconImage(rt.gameObject, UiSprites.Circle, color, false);
            return img;
        }

        public void CloseToolsPopover()
        {
            if (_toolsPopoverRt != null && _toolsPopoverRt.gameObject.activeSelf)
            {
                _toolsPopoverRt.gameObject.SetActive(false);
                if (_root != null) _root.HandleToolsPopoverChanged();
            }
        }

        private void ToggleToolsPopover()
        {
            if (_toolsPopoverRt == null) return;
            bool next = !_toolsPopoverRt.gameObject.activeSelf;
            _toolsPopoverRt.gameObject.SetActive(next);
            if (next)
            {
                EnsureAudioSubscription();
                SyncAudioUi();
                UpdateToolsPopoverPosition();
                _toolsPopoverRt.SetAsLastSibling();
            }

            if (_root != null) _root.HandleToolsPopoverChanged();
        }

        private void UpdateToolsPopoverPosition()
        {
            float decisionOffset = (_btnDecisions != null && _btnDecisions.gameObject.activeSelf) ? 36f : 0f;
            float baseTop = PopoverBaseY - decisionOffset;
            if (_overlayLegendRt != null)
            {
                _overlayLegendRt.anchoredPosition = new Vector2(-ConsoleSideMargin, baseTop);
            }

            if (_toolsPopoverRt != null)
            {
                float legendOffset = (_overlayLegendRt != null && _overlayLegendRt.gameObject.activeSelf) ? 36f : 0f;
                _toolsPopoverRt.anchoredPosition = new Vector2(-ConsoleSideMargin, baseTop - legendOffset);
            }
        }

        private void OnEnable()
        {
            EnsureAudioSubscription();
        }

        private void OnDisable()
        {
            UnsubscribeAudio();
        }

        private void EnsureAudioSubscription()
        {
            HoteliumAudioManager mgr = HoteliumAudioManager.Instance;
            if (ReferenceEquals(mgr, _subscribedAudio)) return;
            UnsubscribeAudio();
            if (mgr != null)
            {
                _subscribedAudio = mgr;
                _subscribedAudio.OnAudioSettingsChanged += SyncAudioUi;
            }
        }

        private void UnsubscribeAudio()
        {
            if (_subscribedAudio != null)
            {
                _subscribedAudio.OnAudioSettingsChanged -= SyncAudioUi;
                _subscribedAudio = null;
            }
        }

        private void Update()
        {
            if (_hasCashBaseline && _cashValue != null)
            {
                double target = (double)_targetCash;
                double diff = target - _displayedCash;
                if (Math.Abs(diff) < 0.45)
                {
                    _displayedCash = target;
                }
                else
                {
                    double step = 1.0 - Math.Exp(-10.0 * Time.unscaledDeltaTime);
                    _displayedCash += diff * step;
                }

                decimal rounded = (decimal)Math.Round(_displayedCash);
                _cashValue.text = UiTheme.FormatMoney(rounded, _currencySymbol);
                _cashValue.color = (_cashNegative || rounded < 0m) ? UiTheme.Danger : UiTheme.TextPrimary;
            }

            if (_insolvencyPulsing && _overdraftBannerBorder != null)
            {
                float pulse = 0.55f + 0.45f * Mathf.Sin(Time.unscaledTime * 6.5f);
                _overdraftBannerBorder.color = Color.Lerp(UiTheme.Warning, UiTheme.Danger, pulse);
            }

            if (_decisionPulsing && _btnDecisions != null && _btnDecisions.gameObject.activeSelf && _decisionBorderImg != null)
            {
                float pulse = 0.5f + 0.5f * Mathf.Sin(Time.unscaledTime * 4.0f);
                _decisionBorderImg.color = Color.Lerp(UiTheme.BorderBrassDim, UiTheme.AccentGold, pulse);
            }

            for (int i = _floatingDeltas.Count - 1; i >= 0; i--)
            {
                FloatingDelta d = _floatingDeltas[i];
                d.Elapsed += Time.unscaledDeltaTime;
                float t = Mathf.Clamp01(d.Elapsed / d.Duration);
                d.Rt.anchoredPosition = new Vector2(d.Rt.anchoredPosition.x, d.StartY - Mathf.Lerp(0f, 18f, t));
                Color c = d.BaseColor;
                c.a = t < 0.65f ? 1f : Mathf.Lerp(1f, 0f, (t - 0.65f) / 0.35f);
                d.Label.color = c;
                if (d.Arrow != null) d.Arrow.color = c;

                if (d.Elapsed >= d.Duration)
                {
                    Destroy(d.Rt.gameObject);
                    _floatingDeltas.RemoveAt(i);
                }
            }
        }

        public void Refresh(IGameApplicationService game, ManagementTab activeTab, OverlayMode overlayMode)
        {
            if (game == null || !game.HasActiveGame)
            {
                _hotelNameLabel.text = "No Active Property";
                _starValueLabel.text = "0.0";
                _cashValue.text = "\u2014";
                _cashValue.color = UiTheme.TextPrimary;
                _profitDeltaText.text = string.Empty;
                _occValue.text = "0%";
                if (_occFillBar != null) _occFillBar.rectTransform.anchorMax = new Vector2(0f, 1f);
                _revParValue.text = "\u2014";
                _guestsStaffValue.text = "0 / 0";
                _calTopLabel.text = "Y- \u00B7 -";
                _calDayLabel.text = "DAY -";
                _calBottomLabel.text = "---";
                if (_btnWorldMap != null) UiFactory.SetButtonStyle(_btnWorldMap, UiTheme.BgPanelDark, UiTheme.TextMuted, UiTheme.BorderSubtle, "--");
                if (_researchLabel != null) _researchLabel.text = "R&D: Select Project";
                if (_researchFillBar != null) _researchFillBar.rectTransform.anchorMax = new Vector2(0f, 1f);
                if (_btnDecisions != null) _btnDecisions.gameObject.SetActive(false);
                if (_overdraftBanner != null) _overdraftBanner.SetActive(false);
                if (_incidentDot != null) _incidentDot.gameObject.SetActive(false);
                _decisionPulsing = false;
                _insolvencyPulsing = false;
                _hasCashBaseline = false;
                UpdateSpeedButtons(SimulationSpeed.Paused);
                UpdateOverlayButtons(OverlayMode.None);
                return;
            }

            KpiSummaryDto kpi = game.GetKpiSummary();
            IReadOnlyList<GuestProxyDto> guests = game.GetGuestAgentsView();
            string sym = kpi.CurrencySymbol;
            _currencySymbol = sym;

            // Hotel Name & Star Rating
            _hotelNameLabel.text = string.IsNullOrEmpty(kpi.HotelName) ? kpi.ExternalCode : kpi.HotelName;
            _starValueLabel.text = kpi.StarRating.ToString("0.0");

            // Country / World Chip
            if (_btnWorldMap != null)
            {
                string code = string.IsNullOrEmpty(kpi.ActiveCountryCode) ? "DE" : kpi.ActiveCountryCode;
                string city = string.IsNullOrEmpty(kpi.ActiveCityName) ? kpi.City : kpi.ActiveCityName;
                string chipText = string.IsNullOrEmpty(city) ? code : (code + " \u00B7 " + city);
                if (chipText.Length > 18) chipText = chipText.Substring(0, 18);
                UiFactory.SetButtonStyle(_btnWorldMap, UiTheme.BgPanelDark, UiTheme.AccentGold, UiTheme.BorderBrassDim, chipText);
                string countryFull = string.IsNullOrEmpty(kpi.ActiveCountryName) ? code : kpi.ActiveCountryName;
                string conceptFull = string.IsNullOrEmpty(kpi.ActiveConceptName) ? "Standard" : kpi.ActiveConceptName;
                UiTooltipTrigger.Attach(
                    _btnWorldMap.gameObject,
                    countryFull + (string.IsNullOrEmpty(city) ? string.Empty : " \u00B7 " + city),
                    "Concept: " + conceptFull + "\nOwned Hotels: " + kpi.OwnedHotelsCount,
                    "F8");
            }

            // Cash baseline & floating delta
            string hotelKey = kpi.ExternalCode ?? kpi.HotelName ?? string.Empty;
            if (!_hasCashBaseline || hotelKey != _lastHotelKey)
            {
                _lastHotelKey = hotelKey;
                _hasCashBaseline = true;
                _targetCash = kpi.CashBalance;
                _displayedCash = (double)kpi.CashBalance;
                _cashValue.text = UiTheme.FormatMoney(kpi.CashBalance, sym);
            }
            else
            {
                decimal delta = kpi.CashBalance - _targetCash;
                if (Math.Abs(delta) >= 1m)
                {
                    SpawnFloatingCashDelta(delta, sym);
                }
                _targetCash = kpi.CashBalance;
            }

            bool insolvActive = kpi.InsolvencyWarningActive || kpi.IsOverdraft || kpi.CashBalance < 0m;
            _cashNegative = insolvActive;
            _cashValue.color = insolvActive ? UiTheme.Danger : UiTheme.TextPrimary;

            decimal dailyNet = kpi.ProjectedDailyNetCashFlow != 0m ? kpi.ProjectedDailyNetCashFlow : kpi.TodayOperatingProfit;
            Color profitColor = dailyNet > 0m ? UiTheme.Success : (dailyNet < 0m ? UiTheme.Danger : UiTheme.TextMuted);
            _profitDeltaText.text = UiTheme.FormatMoney(dailyNet, sym, includePlus: true) + "/d";
            _profitDeltaText.color = profitColor;
            if (_profitArrowImg != null)
            {
                _profitArrowImg.sprite = dailyNet >= 0m ? UiIcons.ArrowUp : UiIcons.ArrowDown;
                _profitArrowImg.color = profitColor;
                _profitArrowImg.gameObject.SetActive(dailyNet != 0m);
            }

            // Occupancy + slim fill bar
            float occPct = Mathf.Clamp(kpi.OccupancyPercent, 0f, 100f);
            _occValue.text = occPct.ToString("0") + "%";
            if (_occFillBar != null)
            {
                _occFillBar.rectTransform.anchorMax = new Vector2(occPct / 100f, 1f);
                _occFillBar.color = occPct >= 75f ? UiTheme.Success : (occPct >= 40f ? UiTheme.AccentGold : UiTheme.Danger);
            }

            // RevPAR (+ ADR & Prestige in tooltip)
            _revParValue.text = UiTheme.FormatMoney(kpi.RevPar, sym);
            if (_revParPillRt != null)
            {
                UiTooltipTrigger.Attach(
                    _revParPillRt.gameObject,
                    "RevPAR & Pricing",
                    "ADR: " + UiTheme.FormatMoney(kpi.Adr, sym) + "\nRevPAR: " + UiTheme.FormatMoney(kpi.RevPar, sym) + "\nPrestige: " + kpi.PrestigePoints + " PP",
                    "F1");
            }

            // Guests / Staff (+ Weather & Macro in tooltip)
            int activeGuests = 0;
            if (guests != null)
            {
                for (int i = 0; i < guests.Count; i++)
                {
                    if (guests[i].VisualState != GuestVisualState.Departed)
                    {
                        activeGuests++;
                    }
                }
            }
            _guestsStaffValue.text = activeGuests + " / " + kpi.StaffCount;
            if (_guestsPillRt != null)
            {
                string weatherText = UiTheme.FormatWeatherShort(kpi.TodayWeather);
                string macroText = UiTheme.FormatEconomicPhaseShort(kpi.EconomicPhase);
                string eventText = string.IsNullOrEmpty(kpi.ActiveCalendarEvent) ? "None" : kpi.ActiveCalendarEvent;
                UiTooltipTrigger.Attach(
                    _guestsPillRt.gameObject,
                    "Guests / Staff",
                    "Weather: " + weatherText + "\nEconomy: " + macroText + " (x" + kpi.MacroDemandMultiplier.ToString("0.00") + ")\nEvent: " + eventText,
                    "F4");
            }

            // Flip-Calendar Math
            int dayZero = Math.Max(0, kpi.DayNumber - 1);
            int year = (dayZero / 365) + 1;
            int dayOfYear = dayZero % 365;
            string weekday = Weekdays[dayZero % 7];
            int monthIdx = 0;
            int rem = dayOfYear;
            while (monthIdx < 11 && rem >= DaysInMonths[monthIdx])
            {
                rem -= DaysInMonths[monthIdx];
                monthIdx++;
            }
            int dayOfMonth = rem + 1;
            string monthAbbr = MonthAbbrs[monthIdx];
            string season = (monthIdx == 11 || monthIdx <= 1) ? "WINTER"
                : (monthIdx <= 4 ? "SPRING"
                : (monthIdx <= 7 ? "SUMMER" : "AUTUMN"));

            _calTopLabel.text = "Y" + year + " \u00B7 " + season;
            _calDayLabel.text = "DAY " + kpi.DayNumber;
            _calBottomLabel.text = weekday + " \u00B7 " + monthAbbr + " " + dayOfMonth;
            if (_dayCycleBar != null)
            {
                float dayFrac = Mathf.Clamp01(kpi.MinuteOfDay / 1440f);
                _dayCycleBar.rectTransform.anchorMax = new Vector2(dayFrac, 1f);
            }

            // Slim R&D Ribbon
            bool hasResearch = !string.IsNullOrEmpty(kpi.ActiveResearchName) && kpi.ActiveResearchRequiredDays > 0;
            if (_researchLabel != null)
            {
                if (hasResearch)
                {
                    _researchLabel.text = "R&D: " + kpi.ActiveResearchName + " (" + kpi.ActiveResearchProgressDays + "/" + kpi.ActiveResearchRequiredDays + "d)";
                    _researchLabel.color = UiTheme.AccentGold;
                }
                else
                {
                    _researchLabel.text = "R&D: Select Project";
                    _researchLabel.color = UiTheme.TextSecondary;
                }
            }
            if (_researchFillBar != null)
            {
                float frac = hasResearch
                    ? Mathf.Clamp01((float)kpi.ActiveResearchProgressDays / kpi.ActiveResearchRequiredDays)
                    : 0f;
                _researchFillBar.rectTransform.anchorMax = new Vector2(frac, 1f);
            }

            // Top-Right Decision Banner
            int decCount = kpi.PendingDecisionsCount;
            _decisionPulsing = decCount > 0;
            if (_btnDecisions != null)
            {
                _btnDecisions.gameObject.SetActive(decCount > 0);
                if (decCount > 0 && _decisionLabel != null)
                {
                    _decisionLabel.text = "DECISION (" + decCount + ") \u2014 REVIEW";
                }
            }

            // Alerts dot
            if (_incidentDot != null)
            {
                bool hasIncidents = kpi.ActiveIncidentCount > 0;
                _incidentDot.gameObject.SetActive(hasIncidents);
                UiFactory.SetButtonIcon(_btnIncidents, UiIcons.AlertBell, hasIncidents ? UiTheme.TextPrimary : UiTheme.TextMuted);
            }

            // Overdraft Banner
            _insolvencyPulsing = insolvActive;
            if (_overdraftBanner != null)
            {
                _overdraftBanner.SetActive(insolvActive);
                if (insolvActive && _overdraftBannerText != null)
                {
                    int daysLeft = kpi.InsolvencyWarningActive ? kpi.InsolvencyDaysRemaining : kpi.OverdraftDaysRemaining;
                    string head = kpi.InsolvencyWarningActive ? "INSOLVENCY" : "OVERDRAFT";
                    string rateTxt = kpi.OverdraftInterestRateDaily > 0m
                        ? (" \u00B7 " + (kpi.OverdraftInterestRateDaily * 100m).ToString("0.0") + "%/d")
                        : string.Empty;
                    _overdraftBannerText.text = head + ": " + daysLeft + "d left (" + UiTheme.FormatMoney(kpi.CashBalance, sym) + rateTxt + ")";
                }
            }

            UpdateSpeedButtons(kpi.SimulationSpeed);
            UpdateOverlayButtons(overlayMode);
            UpdateToolsPopoverPosition();
        }

        private void SpawnFloatingCashDelta(decimal delta, string sym)
        {
            if (_cashContainer == null) return;
            while (_floatingDeltas.Count >= 3)
            {
                FloatingDelta old = _floatingDeltas[0];
                _floatingDeltas.RemoveAt(0);
                if (old.Rt != null) Destroy(old.Rt.gameObject);
            }

            Color col = delta > 0m ? UiTheme.Success : UiTheme.Danger;
            string text = UiTheme.FormatMoney(delta, sym, includePlus: true);

            RectTransform row = UiFactory.CreateRow("CashDelta", _cashContainer, 3f, TextAnchor.MiddleRight);
            var le = row.gameObject.AddComponent<LayoutElement>();
            le.ignoreLayout = true;

            row.anchorMin = new Vector2(1f, 0f);
            row.anchorMax = new Vector2(1f, 0f);
            row.pivot = new Vector2(1f, 1f);
            row.sizeDelta = new Vector2(120f, 18f);
            float startY = 18f + (_floatingDeltas.Count * 14f);
            row.anchoredPosition = new Vector2(0f, startY);

            RectTransform arrowRt = UiFactory.CreateRect("Arrow", row);
            Image arrowImg = UiFactory.AddIconImage(arrowRt.gameObject, delta > 0m ? UiIcons.ArrowUp : UiIcons.ArrowDown, col, false);
            UiFactory.SetLayout(arrowRt.gameObject, minWidth: 9f, minHeight: 9f, prefWidth: 9f, prefHeight: 9f);

            Text lbl = UiFactory.CreateLabel("Txt", row, text, 11, col, TextAnchor.MiddleRight, FontStyle.Bold);
            UiFactory.AddTextShadow(lbl, 0.45f);
            UiFactory.SetLayout(lbl.gameObject, prefHeight: 16f);

            _floatingDeltas.Add(new FloatingDelta
            {
                Label = lbl,
                Arrow = arrowImg,
                Rt = row,
                Elapsed = 0f,
                Duration = 1.6f,
                StartY = startY,
                BaseColor = col
            });
        }

        private void UpdateSpeedButtons(SimulationSpeed active)
        {
            HighlightSpeed(_btnPause, active == SimulationSpeed.Paused, UiTheme.DangerBtn, UiTheme.Danger, UiTheme.TextPrimary);
            HighlightSpeed(_btn1x, active == SimulationSpeed.Normal1x, UiTheme.AccentPrimary, UiTheme.AccentGold, UiTheme.TextDarkInk);
            HighlightSpeed(_btn2x, active == SimulationSpeed.Fast2x, UiTheme.AccentPrimary, UiTheme.AccentGold, UiTheme.TextDarkInk);
            HighlightSpeed(_btn4x, active == SimulationSpeed.VeryFast4x, UiTheme.AccentPrimary, UiTheme.AccentGold, UiTheme.TextDarkInk);
        }

        private static void HighlightSpeed(Button btn, bool active, Color activeBg, Color activeBorder, Color activeText)
        {
            if (btn == null) return;
            if (active)
            {
                UiFactory.SetButtonStyle(btn, activeBg, activeText, activeBorder);
            }
            else
            {
                UiFactory.SetButtonStyle(btn, UiTheme.BtnNeutral, UiTheme.TextSecondary, UiTheme.BorderBrassDim);
            }
        }

        private void UpdateOverlayButtons(OverlayMode mode)
        {
            if (_overlayButtons != null)
            {
                for (int i = 0; i < _overlayButtons.Length && i < _overlayModes.Length; i++)
                {
                    bool active = _overlayModes[i] == mode;
                    UiFactory.SetButtonStyle(
                        _overlayButtons[i],
                        active ? UiTheme.AccentPrimary : UiTheme.BtnNeutral,
                        active ? UiTheme.TextDarkInk : UiTheme.TextSecondary,
                        active ? UiTheme.AccentGold : UiTheme.BorderSubtle);
                }
            }

            if (_btnTools != null)
            {
                bool hasOverlay = mode != OverlayMode.None;
                UiFactory.SetButtonStyle(
                    _btnTools,
                    hasOverlay ? UiTheme.AccentPrimary : UiTheme.BtnNeutral,
                    hasOverlay ? UiTheme.TextDarkInk : UiTheme.TextPrimary,
                    hasOverlay ? UiTheme.AccentGold : UiTheme.BorderBrassDim);
            }

            if (_overlayLegendRt != null)
            {
                OverlayLegendInfo legend = _root != null && _root.OverlayController != null
                    ? _root.OverlayController.GetLegend(mode)
                    : null;
                bool showLegend = legend != null;
                _overlayLegendRt.gameObject.SetActive(showLegend);
                if (showLegend)
                {
                    if (_overlayLegendTitle != null) _overlayLegendTitle.text = legend.Title;
                    if (_overlayLegendSwatches != null && _overlayLegendSwatches.Length >= 3)
                    {
                        _overlayLegendSwatches[0].color = legend.LowColor;
                        _overlayLegendSwatches[1].color = legend.MidColor;
                        _overlayLegendSwatches[2].color = legend.HighColor;
                    }
                    if (_overlayLegendLabels != null && _overlayLegendLabels.Length >= 3)
                    {
                        _overlayLegendLabels[0].text = legend.LowLabel;
                        _overlayLegendLabels[1].text = legend.MidLabel;
                        _overlayLegendLabels[2].text = legend.HighLabel;
                    }
                }

                UpdateToolsPopoverPosition();
            }
        }

        private void SyncAudioUi()
        {
            HoteliumAudioManager mgr = HoteliumAudioManager.Instance;
            bool muted = mgr != null && mgr.Muted;
            float music = mgr != null ? mgr.MusicVolume : 0.7f;
            float sfx = mgr != null ? mgr.SfxVolume : 0.8f;

            if (_musicSlider != null) _musicSlider.SetValueWithoutNotify(music);
            if (_sfxSlider != null) _sfxSlider.SetValueWithoutNotify(sfx);
            if (_musicValueLabel != null) _musicValueLabel.text = Mathf.RoundToInt(music * 100f) + "%";
            if (_sfxValueLabel != null) _sfxValueLabel.text = Mathf.RoundToInt(sfx * 100f) + "%";

            if (_btnMuteToggle != null)
            {
                UiFactory.SetButtonStyle(
                    _btnMuteToggle,
                    muted ? UiTheme.DangerBtn : UiTheme.BtnNeutral,
                    muted ? UiTheme.TextPrimary : UiTheme.TextSecondary,
                    muted ? UiTheme.Danger : UiTheme.BorderSubtle,
                    muted ? "Unmute" : "Mute");
                UiFactory.SetButtonIcon(_btnMuteToggle, muted ? UiIcons.SoundOff : UiIcons.SoundOn, muted ? UiTheme.TextPrimary : UiTheme.TextSecondary);
            }
        }

        private void SetSpeed(SimulationSpeed speed)
        {
            IGameApplicationService game = _root.Game;
            if (game == null || !game.HasActiveGame) return;
            CommandResult res = game.SetSpeed(speed);
            if (!res.IsSuccess)
            {
                _root.ShowToast(res.ErrorMessage, ToastSeverity.Error);
            }
            else
            {
                _root.NotifyStateChanged();
            }
        }

        private void SetOverlayMode(OverlayMode mode)
        {
            if (_root.OverlayController != null)
            {
                _root.OverlayController.SetMode(mode);
            }

            UpdateOverlayButtons(mode);
        }

        private void OnAutoPlaceClicked()
        {
            IGameApplicationService game = _root.Game;
            if (game == null || !game.HasActiveGame) return;
            CommandResult<AutoPlaceResultDto> res = game.AutoPlaceImportedRooms(chargeCost: true);
            if (!res.IsSuccess)
            {
                _root.ShowToast(res.ErrorMessage, ToastSeverity.Error);
            }
            else
            {
                AutoPlaceResultDto d = res.Value;
                _root.ShowToast(
                    "Auto-placed " + d.PlacedRoomsCount + " rooms (" + d.PlacedGuestRoomsCount + " guest, " + d.SkippedGuestRoomsCount + " skipped).",
                    d.SkippedGuestRoomsCount > 0 ? ToastSeverity.Warning : ToastSeverity.Success);
                _root.NotifyStateChanged();
            }
        }

        private void OnExpandGridClicked()
        {
            IGameApplicationService game = _root.Game;
            if (game == null || !game.HasActiveGame) return;
            CommandResult res = game.ExpandGrid();
            if (!res.IsSuccess)
            {
                _root.ShowToast(res.ErrorMessage, ToastSeverity.Error);
            }
            else
            {
                _root.ShowToast("Floor grid expanded!", ToastSeverity.Success);
                _root.NotifyStateChanged();
            }
        }

        private void OnNextDayClicked()
        {
            IGameApplicationService game = _root != null ? _root.Game : null;
            if (game == null || !game.HasActiveGame) return;
            game.AdvanceDays(1);
            if (HoteliumAudioManager.Instance != null)
            {
                HoteliumAudioManager.Instance.PlayUiClick();
            }

            if (_root.SimulationHost != null)
            {
                _root.SimulationHost.MarkDirty();
            }
            _root.NotifyStateChanged();
        }

        private void OnWorldMapButtonClicked()
        {
            CloseToolsPopover();
            if (HoteliumAudioManager.Instance != null)
            {
                HoteliumAudioManager.Instance.PlayUiClick();
            }

            Action handler = OnWorldMapClicked;
            if (handler != null) handler();
        }

        private void OnResearchButtonClicked()
        {
            CloseToolsPopover();
            if (HoteliumAudioManager.Instance != null)
            {
                HoteliumAudioManager.Instance.PlayUiClick();
            }

            Action handler = OnResearchClicked;
            if (handler != null) handler();
        }

        private void OnDecisionsButtonClicked()
        {
            CloseToolsPopover();
            if (HoteliumAudioManager.Instance != null)
            {
                HoteliumAudioManager.Instance.PlayUiClick();
            }

            Action handler = OnDecisionsClicked;
            if (handler != null) handler();
        }

        private void OnIncidentButtonClicked()
        {
            CloseToolsPopover();
            _root.FocusFirstActiveIncident();
        }

        private void OnToggleWallsClicked()
        {
            _wallsVisible = !_wallsVisible;
            if (_root.OverlayController != null)
            {
                _root.OverlayController.SetWallsHidden(!_wallsVisible);
            }

            if (_btnWalls != null)
            {
                UiFactory.SetButtonStyle(
                    _btnWalls,
                    _wallsVisible ? UiTheme.BgPanelHeader : UiTheme.BtnNeutral,
                    _wallsVisible ? UiTheme.AccentGold : UiTheme.TextMuted,
                    _wallsVisible ? UiTheme.BorderBrassDim : UiTheme.BorderSubtle);
            }
        }

        private void OnToggleLabelsClicked()
        {
            _labelsVisible = !_labelsVisible;
            if (_root.OverlayController != null)
            {
                _root.OverlayController.SetLabelsVisible(_labelsVisible);
            }

            if (_btnLabels != null)
            {
                UiFactory.SetButtonStyle(
                    _btnLabels,
                    _labelsVisible ? UiTheme.BgPanelHeader : UiTheme.BtnNeutral,
                    _labelsVisible ? UiTheme.AccentGold : UiTheme.TextMuted,
                    _labelsVisible ? UiTheme.BorderBrassDim : UiTheme.BorderSubtle);
            }
        }

        private void OnMusicSliderChanged(float value)
        {
            HoteliumAudioManager mgr = HoteliumAudioManager.Instance;
            if (mgr != null) mgr.SetMusicVolume(value);
            if (_musicValueLabel != null) _musicValueLabel.text = Mathf.RoundToInt(value * 100f) + "%";
        }

        private void OnSfxSliderChanged(float value)
        {
            HoteliumAudioManager mgr = HoteliumAudioManager.Instance;
            if (mgr != null) mgr.SetSfxVolume(value);
            if (_sfxValueLabel != null) _sfxValueLabel.text = Mathf.RoundToInt(value * 100f) + "%";
        }

        private void OnMuteToggleClicked()
        {
            HoteliumAudioManager mgr = HoteliumAudioManager.Instance;
            if (mgr != null) mgr.ToggleMute();
            SyncAudioUi();
        }

        private void RotateCamera(int dir)
        {
            IsometricCameraController cam = _root.CameraController;
            if (cam != null) cam.SnapRotate45(dir);
        }

        private void OnResetCameraClicked()
        {
            IsometricCameraController cam = _root.CameraController;
            IGameApplicationService game = _root.Game;
            if (cam == null) return;
            if (game != null && game.HasActiveGame)
            {
                FloorGridReadModel grid = game.GetGridView();
                if (grid != null)
                {
                    cam.FrameGrid(grid.Width, grid.Height, 1f, onlyIfFirstTime: false);
                    return;
                }
            }

            cam.FrameGrid(20, 16, 1f, onlyIfFirstTime: false);
        }
    }
}