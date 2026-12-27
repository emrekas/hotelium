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

        private HoteliumUiRoot _root;

        // Left identity cluster
        private Text _hotelNameLabel;
        private RectTransform _tierBadge;
        private RectTransform _recoveryBadge;
        private RectTransform _starBadge;
        private RectTransform _weatherChip;
        private RectTransform _macroChip;

        // Center 5 KPI pills
        private RectTransform _cashContainer;
        private Text _cashValue;
        private Image _profitArrowImg;
        private Text _profitDeltaText;
        private RectTransform _overdraftChip;
        private Image _cashBorderImg;
        private Image _cashFillImg;
        private Text _occValue;
        private RectTransform _occBar;
        private Text _adrRevParValue;
        private Text _prestigeValue;
        private Text _guestsStaffValue;

        // Right cluster
        private Text _dayLabel;
        private Text _clockValue;
        private RectTransform _dayCycleBar;
        public event Action OnResearchClicked;
        public event Action OnWorldMapClicked;
        public event Action OnDecisionsClicked;

        private static readonly string[] Weekdays = { "Mon", "Tue", "Wed", "Thu", "Fri", "Sat", "Sun" };
        private static readonly string[] MonthAbbrs = { "Jan", "Feb", "Mar", "Apr", "May", "Jun", "Jul", "Aug", "Sep", "Oct", "Nov", "Dec" };
        private static readonly int[] DaysInMonths = { 31, 28, 31, 30, 31, 30, 31, 31, 30, 31, 30, 31 };

        private Button _btnWorldMap;
        private Button _btnResearch;
        private Button _btnDecisions;
        private Image _decisionBgImg;
        private bool _decisionPulsing;

        private Button _btnPause;
        private Button _btn1x;
        private Button _btn2x;
        private Button _btn4x;
        private Button _btnNextDay;
        private Button _btnIncidents;
        private Button _btnNightReport;
        private Button _btnTools;
        private Image _toolsAlertDot;
        private Button _btnMenu;

        // Quick Tools Dropdown Popover
        private RectTransform _toolsPopoverRt;
        private RectTransform _overlayLegendRt;
        private Text _overlayLegendTitle;
        private Image[] _overlayLegendSwatches;
        private Text[] _overlayLegendLabels;
        private Button _btnAutoPlace;
        private Button _btnExpandGrid;
        private Button _btnWalls;
        private Button _btnLabels;
        private Button[] _overlayButtons = Array.Empty<Button>();
        private OverlayMode[] _overlayModes =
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

        // Overdraft / Insolvency warning strip (shown when cash < 0 or InsolvencyWarningActive)
        private GameObject _overdraftBanner;
        private Image _overdraftBannerBorder;
        private Text _overdraftBannerText;
        private bool _insolvencyPulsing;

        // Animated cash counter & floating delta state
        private bool _hasCashBaseline;
        private string _lastHotelKey = string.Empty;
        private string _currencySymbol = "\u20AC";
        private decimal _targetCash;
        private double _displayedCash;
        private bool _cashNegative;
        private readonly List<FloatingDelta> _floatingDeltas = new List<FloatingDelta>();

        public bool IsOverdraftBannerVisible { get { return _overdraftBanner != null && _overdraftBanner.activeSelf; } }
        public bool IsToolsOpen { get { return _toolsPopoverRt != null && _toolsPopoverRt.gameObject.activeSelf; } }

        public void Initialize(HoteliumUiRoot root, RectTransform parent)
        {
            _root = root;

            // Floating 56px champagne-brass trimmed tycoon bar (10px top margin, 12px side margins)
            RectTransform barPanel = UiFactory.CreatePanel(
                "TopKpiBar",
                parent,
                UiTheme.BgPanelDark,
                UiTheme.BorderStrong,
                1f,
                true,
                12,
                true);
            barPanel.anchorMin = new Vector2(0f, 1f);
            barPanel.anchorMax = new Vector2(1f, 1f);
            barPanel.pivot = new Vector2(0.5f, 1f);
            barPanel.offsetMin = new Vector2(12f, -(UiTheme.TopBarMargin + UiTheme.TopBarMainHeight));
            barPanel.offsetMax = new Vector2(-12f, -UiTheme.TopBarMargin);

            RectTransform fill = UiFactory.GetPanelFill(barPanel);

            // Clean frosted glass edge (brass accent stripe removed for Big Ambitions executive styling).
            var hlg = fill.gameObject.AddComponent<HorizontalLayoutGroup>();
            hlg.padding = new RectOffset(10, 8, 6, 6);
            hlg.spacing = 5f;
            hlg.childAlignment = TextAnchor.MiddleLeft;
            hlg.childControlWidth = true;
            hlg.childControlHeight = true;
            hlg.childForceExpandWidth = false;
            hlg.childForceExpandHeight = true;

            // --- LEFT CLUSTER: Identity + Tier tucked beside name + clean Star/Weather/Macro chips ---
            RectTransform idCluster = UiFactory.CreateColumn("IdentityCluster", fill, 3f);
            UiFactory.SetLayout(idCluster.gameObject, minWidth: 194f, prefWidth: 206f);

            RectTransform idTopRow = UiFactory.CreateRow("Top", idCluster, 6f, TextAnchor.MiddleLeft);
            UiFactory.SetLayout(idTopRow.gameObject, minHeight: 20f, prefHeight: 20f);
            _hotelNameLabel = UiFactory.CreateLabel("HotelName", idTopRow, "Hotelium", 14, UiTheme.TextPrimary, TextAnchor.MiddleLeft, FontStyle.Bold);
            _hotelNameLabel.verticalOverflow = VerticalWrapMode.Overflow;
            UiFactory.SetLayout(_hotelNameLabel.gameObject, minHeight: 19f, prefHeight: 19f);
            _tierBadge = UiFactory.CreateBadge("TierBadge", idTopRow, "T1", UiTheme.AccentSoft, UiTheme.Info, 9, 17f);
            _recoveryBadge = UiFactory.CreateBadge("RecoveryBadge", idTopRow, "REC 0d", UiTheme.SuccessBg, UiTheme.Success, 8, 16f);
            _recoveryBadge.gameObject.SetActive(false);
            RectTransform idTopSpacer = UiFactory.CreateRect("Spacer", idTopRow);
            UiFactory.SetLayout(idTopSpacer.gameObject, flexWidth: 1f);

            RectTransform idBotRow = UiFactory.CreateRow("Bot", idCluster, 5f, TextAnchor.MiddleLeft);
            UiFactory.SetLayout(idBotRow.gameObject, minHeight: 18f, prefHeight: 18f);
            _starBadge = UiFactory.CreateBadge("StarBadge", idBotRow, "3.0 / 5", UiTheme.WarningBg, UiTheme.AccentGold, 9, 17f, UiIcons.Star);
            _weatherChip = UiFactory.CreateBadge("WeatherChip", idBotRow, "SUN", UiTheme.BgCard, UiTheme.TextSecondary, 9, 17f, UiIcons.WeatherSun);
            _macroChip = UiFactory.CreateBadge("MacroChip", idBotRow, "NORMAL", UiTheme.BgCard, UiTheme.TextSecondary, 9, 17f);
            RectTransform idBotSpacer = UiFactory.CreateRect("Spacer", idBotRow);
            UiFactory.SetLayout(idBotSpacer.gameObject, flexWidth: 1f);

            // Flexible spacer centers the 5 KPI cards cleanly
            RectTransform leftSpacer = UiFactory.CreateRect("LeftSpacer", fill);
            UiFactory.SetLayout(leftSpacer.gameObject, flexWidth: 1f, minWidth: 8f);

            // --- CENTER CLUSTER: <= 5 crisp KPI pill cards ---
            RectTransform kpiGroup = UiFactory.CreateRow("CenterKpis", fill, 4f, TextAnchor.MiddleCenter);

            // 1. Cash hero medallion (emerald positive / coral overdraft + projected daily net cash flow)
            _cashContainer = CreateKpiPill(kpiGroup, "CashPill", 168f, UiIcons.Cash, UiTheme.Success, out RectTransform cashStack);
            _cashBorderImg = _cashContainer.GetComponent<Image>();
            Transform cashFillT = _cashContainer.Find("Fill");
            if (cashFillT != null) _cashFillImg = cashFillT.GetComponent<Image>();
            if (_cashBorderImg != null) _cashBorderImg.color = new Color(UiTheme.Success.r, UiTheme.Success.g, UiTheme.Success.b, 0.65f);
            if (_cashFillImg != null) _cashFillImg.color = UiTheme.SuccessBg;
            UiTooltipTrigger.Attach(_cashContainer.gameObject, "Cash Balance", "Available funds & projected daily net cash flow", "F1");
            RectTransform cashTop = UiFactory.CreateRow("Top", cashStack, 6f, TextAnchor.MiddleLeft);
            UiFactory.SetLayout(cashTop.gameObject, minHeight: 13f, prefHeight: 13f);
            Text cashMicro = UiFactory.CreateLabel("Lbl", cashTop, "CASH", UiTheme.FontKpiLabel, UiTheme.TextMuted, TextAnchor.MiddleLeft, FontStyle.Bold);
            cashMicro.verticalOverflow = VerticalWrapMode.Overflow;
            UiFactory.SetLayout(cashMicro.gameObject, minHeight: 13f, prefHeight: 13f);
            RectTransform profitRow = UiFactory.CreateRow("ProfitMini", cashTop, 2f, TextAnchor.MiddleRight);
            UiFactory.SetLayout(profitRow.gameObject, flexWidth: 1f, minHeight: 13f, prefHeight: 13f);
            RectTransform pArrowRt = UiFactory.CreateRect("Arrow", profitRow);
            _profitArrowImg = UiFactory.AddIconImage(pArrowRt.gameObject, UiIcons.ArrowUp, UiTheme.Success, false);
            UiFactory.SetLayout(pArrowRt.gameObject, minWidth: 8f, minHeight: 8f, prefWidth: 8f, prefHeight: 8f);
            pArrowRt.gameObject.SetActive(false);
            _profitDeltaText = UiFactory.CreateLabel("ProfitDelta", profitRow, string.Empty, 10, UiTheme.Success, TextAnchor.MiddleRight, FontStyle.Bold);
            _profitDeltaText.verticalOverflow = VerticalWrapMode.Overflow;
            UiFactory.SetLayout(_profitDeltaText.gameObject, minHeight: 13f, prefHeight: 13f);

            _cashValue = UiFactory.CreateLabel("Value", cashStack, "\u20AC0", 16, UiTheme.TextPrimary, TextAnchor.MiddleLeft, FontStyle.Bold);
            _cashValue.verticalOverflow = VerticalWrapMode.Overflow;
            UiFactory.SetLayout(_cashValue.gameObject, minHeight: 22f, prefHeight: 22f);

            _overdraftChip = UiFactory.CreateBadge("OverdraftChip", _cashContainer, "OD!", UiTheme.DangerBg, UiTheme.Danger, 8, 13f);
            var odLe = _overdraftChip.GetComponent<LayoutElement>() ?? _overdraftChip.gameObject.AddComponent<LayoutElement>();
            odLe.ignoreLayout = true;
            _overdraftChip.anchorMin = new Vector2(1f, 1f);
            _overdraftChip.anchorMax = new Vector2(1f, 1f);
            _overdraftChip.pivot = new Vector2(1f, 1f);
            _overdraftChip.sizeDelta = new Vector2(62f, 13f);
            _overdraftChip.anchoredPosition = new Vector2(-4f, -3f);
            _overdraftChip.gameObject.SetActive(false);

            // 2. Occupancy % with mini fill bar
            RectTransform occPill = CreateKpiPill(kpiGroup, "OccPill", 90f, UiIcons.Bed, UiTheme.Info, out RectTransform occStack);
            Text occLbl = UiFactory.CreateLabel("Lbl", occStack, "OCCUPANCY", UiTheme.FontKpiLabel, UiTheme.TextMuted, TextAnchor.MiddleLeft, FontStyle.Bold);
            occLbl.verticalOverflow = VerticalWrapMode.Overflow;
            UiFactory.SetLayout(occLbl.gameObject, minHeight: 11f, prefHeight: 11f);
            _occValue = UiFactory.CreateLabel("Value", occStack, "0.0%", 13, UiTheme.TextPrimary, TextAnchor.MiddleLeft, FontStyle.Bold);
            _occValue.verticalOverflow = VerticalWrapMode.Overflow;
            UiFactory.SetLayout(_occValue.gameObject, minHeight: 17f, prefHeight: 17f);
            _occBar = UiFactory.CreateProgressBar("OccBar", occStack, 0f, UiTheme.Info, 4f);
            UiTooltipTrigger.Attach(occPill.gameObject, "Occupancy", "Share of bookable guest rooms occupied right now");

            // 3. ADR / RevPAR
            _adrRevParValue = CreateStandardKpiPill(kpiGroup, "AdrRevParPill", "ADR / REVPAR", "\u20AC0 / \u20AC0", 116f, UiIcons.Chart, UiTheme.Success);
            UiTooltipTrigger.Attach(_adrRevParValue.transform.parent.parent.parent.gameObject, "ADR / RevPAR", "Average daily rate vs revenue per available room", "F1");

            // 4. Prestige (PP)
            _prestigeValue = CreateStandardKpiPill(kpiGroup, "PrestigePill", "PRESTIGE", "0 PP", 76f, UiIcons.Star, UiTheme.AccentGold);
            UiTooltipTrigger.Attach(_prestigeValue.transform.parent.parent.parent.gameObject, "Prestige Points", "Earned from milestones, reviews & hotel upgrades", "F6");

            // 5. Guests / Staff compact pill
            _guestsStaffValue = CreateStandardKpiPill(kpiGroup, "HeadcountPill", "GUESTS / STAFF", "0 / 0", 86f, UiIcons.Guest, UiTheme.Purple);
            UiTooltipTrigger.Attach(_guestsStaffValue.transform.parent.parent.parent.gameObject, "Guests / Staff", "Current in-house guests vs active employees", "F4");

            RectTransform rightSpacer = UiFactory.CreateRect("RightSpacer", fill);
            UiFactory.SetLayout(rightSpacer.gameObject, flexWidth: 1f, minWidth: 4f);

            // Compact clickable chips: Country/Concept, R&D, Decisions alert
            _btnWorldMap = UiFactory.CreateButton("WorldMapChip", fill, "DE \u00B7 Munich", UiTheme.CatWorldBg, UiTheme.CatWorld, OnWorldMapButtonClicked, 9, 86f, 34f, UiTheme.CatWorld, FontStyle.Bold);
            UiTooltipTrigger.Attach(_btnWorldMap.gameObject, "Empire & Concept", "Open World Map to inspect countries, concepts & hotels");

            _btnResearch = UiFactory.CreateButton("ResearchChip", fill, "R&D Idle", UiTheme.CatResearchBg, UiTheme.CatResearch, OnResearchButtonClicked, 9, 78f, 34f, UiTheme.CatResearch, FontStyle.Bold);
            UiTooltipTrigger.Attach(_btnResearch.gameObject, "Research & Development", "Open R&D tree to unlock floors & technologies");

            _btnDecisions = UiFactory.CreateButton("DecisionChip", fill, "1 Decision", UiTheme.WarningBg, UiTheme.AccentGold, OnDecisionsButtonClicked, 9, 82f, 34f, UiTheme.AccentGold, FontStyle.Bold);
            Transform decFill = _btnDecisions.transform.Find("Fill");
            _decisionBgImg = decFill != null ? decFill.GetComponent<Image>() : _btnDecisions.GetComponent<Image>();
            _btnDecisions.gameObject.SetActive(false);
            UiTooltipTrigger.Attach(_btnDecisions.gameObject, "Executive Decisions", "Pending strategic events awaiting your choice");
            Text wmTxt = _btnWorldMap.GetComponentInChildren<Text>();
            if (wmTxt != null) wmTxt.verticalOverflow = VerticalWrapMode.Overflow;
            Text rdTxt = _btnResearch.GetComponentInChildren<Text>();
            if (rdTxt != null) rdTxt.verticalOverflow = VerticalWrapMode.Overflow;
            Text decTxt = _btnDecisions.GetComponentInChildren<Text>();
            if (decTxt != null) decTxt.verticalOverflow = VerticalWrapMode.Overflow;

            // --- RIGHT CLUSTER: Day-by-Day calendar + Live Day-Cycle Bar + Speed pills + +1d + Actions ---
            RectTransform clockStack = UiFactory.CreateColumn("ClockCluster", fill, 1f);
            UiFactory.SetLayout(clockStack.gameObject, minWidth: 120f, prefWidth: 132f);
            _dayLabel = UiFactory.CreateLabel("Day", clockStack, "Day 1 \u00B7 Mon \u00B7 Jan 1", 9, UiTheme.TextPrimary, TextAnchor.MiddleRight, FontStyle.Bold);
            _dayLabel.verticalOverflow = VerticalWrapMode.Overflow;
            UiFactory.SetLayout(_dayLabel.gameObject, minHeight: 13f, prefHeight: 13f);
            _clockValue = UiFactory.CreateLabel("Time", clockStack, "Y1 \u00B7 Winter", 10, UiTheme.TextSecondary, TextAnchor.MiddleRight, FontStyle.Bold);
            _clockValue.verticalOverflow = VerticalWrapMode.Overflow;
            UiFactory.SetLayout(_clockValue.gameObject, minHeight: 14f, prefHeight: 14f);
            _dayCycleBar = UiFactory.CreateProgressBar("DayCycleBar", clockStack, 0.3f, UiTheme.AccentPrimary, 3f);

            // Compact segmented speed control capsule (Pause, 1x, 2x, 4x, +1d)
            RectTransform speedCapsule = UiFactory.CreatePanel("SpeedCapsule", fill, UiTheme.BgInput, UiTheme.BorderSubtle, 1f, true, 8, false);
            UiFactory.SetLayout(speedCapsule.gameObject, minWidth: 166f, prefWidth: 166f, prefHeight: 38f);
            RectTransform speedFill = UiFactory.GetPanelFill(speedCapsule);
            var speedHlg = speedFill.gameObject.AddComponent<HorizontalLayoutGroup>();
            speedHlg.padding = new RectOffset(2, 2, 2, 2);
            speedHlg.spacing = 2f;
            speedHlg.childAlignment = TextAnchor.MiddleCenter;
            speedHlg.childControlWidth = true;
            speedHlg.childControlHeight = true;
            speedHlg.childForceExpandWidth = false;
            speedHlg.childForceExpandHeight = true;

            _btnPause = UiFactory.CreateButton("SpeedPause", speedFill, string.Empty, UiIcons.Pause, UiTheme.BtnNeutral, UiTheme.TextPrimary, () => SetSpeed(SimulationSpeed.Paused), 10, 28f, 32f, Color.clear, FontStyle.Bold, 12f);
            _btn1x = UiFactory.CreateButton("Speed1x", speedFill, "1\u00D7", UiTheme.BtnNeutral, UiTheme.TextPrimary, () => SetSpeed(SimulationSpeed.Normal1x), 10, 30f, 32f, Color.clear, FontStyle.Bold);
            _btn2x = UiFactory.CreateButton("Speed2x", speedFill, "2\u00D7", UiTheme.BtnNeutral, UiTheme.TextPrimary, () => SetSpeed(SimulationSpeed.Fast2x), 10, 30f, 32f, Color.clear, FontStyle.Bold);
            _btn4x = UiFactory.CreateButton("Speed4x", speedFill, "4\u00D7", UiTheme.BtnNeutral, UiTheme.TextPrimary, () => SetSpeed(SimulationSpeed.VeryFast4x), 10, 30f, 32f, Color.clear, FontStyle.Bold);
            _btnNextDay = UiFactory.CreateButton("NextDayBtn", speedFill, "+1d", UiTheme.AccentSoft, UiTheme.TextPrimary, OnNextDayClicked, 10, 36f, 32f, Color.clear, FontStyle.Bold);
            UiTooltipTrigger.Attach(_btnPause.gameObject, "Pause", "Freeze simulation time while building", "Space");
            UiTooltipTrigger.Attach(_btn1x.gameObject, "Normal Speed", "Run simulation at 1x pace", "1");
            UiTooltipTrigger.Attach(_btn2x.gameObject, "Fast Speed", "Run simulation at 2x pace", "2");
            UiTooltipTrigger.Attach(_btn4x.gameObject, "Turbo Speed", "Run simulation at 4x pace", "3");
            UiTooltipTrigger.Attach(_btnNextDay.gameObject, "Next Day", "Advance simulation immediately by 1 full day", "N");

            // Incident chip (calm when 0, glows coral when > 0)
            _btnIncidents = UiFactory.CreateButton("IncidentChip", fill, "0", UiIcons.AlertBell, UiTheme.BtnNeutral, UiTheme.TextMuted, OnIncidentButtonClicked, 10, 44f, 36f, UiTheme.BorderSubtle, FontStyle.Bold, 12f);
            UiTooltipTrigger.Attach(_btnIncidents.gameObject, "Active Incidents", "Jump to urgent guest or room incidents");

            // Night Report icon button
            _btnNightReport = UiFactory.CreateButton("NightReportBtn", fill, string.Empty, UiIcons.Report, UiTheme.BtnNeutral, UiTheme.Info, () =>
            {
                CloseToolsPopover();
                _root.OpenNightReportModal();
            }, 10, 32f, 36f, UiTheme.BorderSubtle, FontStyle.Bold, 15f);
            UiTooltipTrigger.Attach(_btnNightReport.gameObject, "Night Report", "Open daily P&L, occupancy & audit summary");

            // Quick Tools dropdown button
            _btnTools = UiFactory.CreateButton("QuickToolsBtn", fill, "Tools", UiIcons.Wrench, UiTheme.BtnNeutral, UiTheme.TextPrimary, ToggleToolsPopover, 10, 64f, 36f, UiTheme.BorderSubtle, FontStyle.Bold, 12f);
            _toolsAlertDot = CreateAlertDot(_btnTools.transform, UiTheme.Danger);
            UiTooltipTrigger.Attach(_btnTools.gameObject, "Quick Tools", "Grid expansion, auto-place, overlays, camera & audio");

            // Pause / Settings Menu icon button
            _btnMenu = UiFactory.CreateButton("PauseMenuBtn", fill, string.Empty, UiIcons.Settings, UiTheme.BtnNeutral, UiTheme.TextPrimary, () =>
            {
                CloseToolsPopover();
                _root.OpenPauseMenu();
            }, 10, 32f, 36f, UiTheme.BorderSubtle, FontStyle.Bold, 15f);
            UiTooltipTrigger.Attach(_btnMenu.gameObject, "Menu & Settings", "Pause, save/load, display, audio & controls", "Esc");

            // Slim Overdraft Warning Banner just below floating top bar
            RectTransform bannerPanel = UiFactory.CreatePanel("OverdraftBanner", parent, UiTheme.DangerBg, UiTheme.Danger, 1f, true, 8, true);
            bannerPanel.anchorMin = new Vector2(0.5f, 1f);
            bannerPanel.anchorMax = new Vector2(0.5f, 1f);
            bannerPanel.pivot = new Vector2(0.5f, 1f);
            bannerPanel.sizeDelta = new Vector2(880f, UiTheme.OverdraftBannerHeight);
            bannerPanel.anchoredPosition = new Vector2(0f, -(UiTheme.TopBarTotalHeight + 4f));
            _overdraftBanner = bannerPanel.gameObject;
            _overdraftBannerBorder = bannerPanel.GetComponent<Image>();

            RectTransform bannerFill = UiFactory.GetPanelFill(bannerPanel);
            RectTransform bannerRow = UiFactory.CreateRow("Row", bannerFill, 6f, TextAnchor.MiddleCenter, new RectOffset(12, 12, 0, 0));
            UiFactory.Stretch(bannerRow);

            RectTransform warnIcon = UiFactory.CreateRect("WarnIcon", bannerRow);
            UiFactory.AddIconImage(warnIcon.gameObject, UiIcons.Warning, UiTheme.Warning, false);
            UiFactory.SetLayout(warnIcon.gameObject, minWidth: 14f, minHeight: 14f, prefWidth: 14f, prefHeight: 14f);

            _overdraftBannerText = UiFactory.CreateLabel("Text", bannerRow, string.Empty, UiTheme.FontSmall, UiTheme.Warning, TextAnchor.MiddleCenter, FontStyle.Bold);
            _overdraftBanner.SetActive(false);

            BuildToolsPopover(parent);
            SyncAudioUi();
        }

        private void BuildToolsPopover(RectTransform canvasParent)
        {
            _toolsPopoverRt = UiFactory.CreatePanel("QuickToolsPopover", canvasParent, UiTheme.BgPanelSolid, UiTheme.BorderStrong, 1f, true, 12, true);
            _toolsPopoverRt.anchorMin = new Vector2(1f, 1f);
            _toolsPopoverRt.anchorMax = new Vector2(1f, 1f);
            _toolsPopoverRt.pivot = new Vector2(1f, 1f);
            _toolsPopoverRt.sizeDelta = new Vector2(316f, 456f);
            _toolsPopoverRt.anchoredPosition = new Vector2(-12f, -(UiTheme.TopBarTotalHeight + 6f));

            RectTransform fill = UiFactory.GetPanelFill(_toolsPopoverRt);
            RectTransform col = UiFactory.CreateColumn("Layout", fill, 7f, new RectOffset(12, 12, 10, 12));
            UiFactory.Stretch(col);

            // Header
            RectTransform hdr = UiFactory.CreateRow("Header", col, 6f);
            Text title = UiFactory.CreateLabel("Title", hdr, "QUICK TOOLS", 11, UiTheme.TextPrimary, TextAnchor.MiddleLeft, FontStyle.Bold);
            UiFactory.SetLayout(title.gameObject, flexWidth: 1f, prefHeight: 20f);
            UiFactory.CreateButton("Close", hdr, "X", UiTheme.BtnNeutral, UiTheme.TextSecondary, CloseToolsPopover, 10, 24f, 22f);

            UiFactory.CreateDivider(col, UiTheme.BorderSubtle);

            // Hotel Layout section
            AddPopoverSectionLabel(col, "LAYOUT & GRID");
            RectTransform layoutRow = UiFactory.CreateRow("LayoutRow", col, 6f);
            _btnAutoPlace = UiFactory.CreateButton("AutoPlace", layoutRow, "Auto-Place", UiIcons.AutoPlace, UiTheme.AccentSoft, UiTheme.TextPrimary, OnAutoPlaceClicked, 11, 0f, 32f, UiTheme.BorderAccent, FontStyle.Bold, 13f);
            UiFactory.SetLayout(_btnAutoPlace.gameObject, flexWidth: 1f);
            _btnExpandGrid = UiFactory.CreateButton("ExpandGrid", layoutRow, "Expand", UiIcons.Expand, UiTheme.BtnNeutral, UiTheme.TextPrimary, OnExpandGridClicked, 11, 0f, 32f, UiTheme.BorderSubtle, FontStyle.Bold, 13f);
            UiFactory.SetLayout(_btnExpandGrid.gameObject, flexWidth: 1.15f);

            // Visibility toggles
            AddPopoverSectionLabel(col, "DISPLAY");
            RectTransform visRow = UiFactory.CreateRow("VisRow", col, 6f);
            _btnWalls = UiFactory.CreateButton("ToggleWalls", visRow, "Walls [0]", UiIcons.Walls, UiTheme.AccentSoft, UiTheme.Info, OnToggleWallsClicked, 11, 0f, 30f, UiTheme.BorderAccent, FontStyle.Bold, 13f);
            UiFactory.SetLayout(_btnWalls.gameObject, flexWidth: 1f);
            _btnLabels = UiFactory.CreateButton("ToggleLabels", visRow, "Labels [6]", UiIcons.Labels, UiTheme.AccentSoft, UiTheme.Info, OnToggleLabelsClicked, 11, 0f, 30f, UiTheme.BorderAccent, FontStyle.Bold, 13f);
            UiFactory.SetLayout(_btnLabels.gameObject, flexWidth: 1f);

            // Overlays segmented grid (2 rows x 3 buttons)
            AddPopoverSectionLabel(col, "DATA OVERLAYS");
            string[] overlayLabels = { "None", "Quality", "Dirt/Cond", "Occupancy", "Connect", "Maint" };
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

            // Camera row
            AddPopoverSectionLabel(col, "CAMERA");
            RectTransform camRow = UiFactory.CreateRow("CamRow", col, 5f);
            Button btnQ = UiFactory.CreateButton("CamQ", camRow, "Q  -45\u00B0", UiTheme.BtnNeutral, UiTheme.TextSecondary, () => RotateCamera(-1), 10, 0f, 28f);
            UiFactory.SetLayout(btnQ.gameObject, flexWidth: 1f);
            Button btnE = UiFactory.CreateButton("CamE", camRow, "E  +45\u00B0", UiTheme.BtnNeutral, UiTheme.TextSecondary, () => RotateCamera(1), 10, 0f, 28f);
            UiFactory.SetLayout(btnE.gameObject, flexWidth: 1f);
            Button btnReset = UiFactory.CreateButton("CamReset", camRow, "Reset", UiTheme.BtnNeutral, UiTheme.TextPrimary, OnResetCameraClicked, 10, 0f, 28f);
            UiFactory.SetLayout(btnReset.gameObject, flexWidth: 1f);

            UiFactory.CreateDivider(col, UiTheme.BorderSubtle);

            // System buttons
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

            // Inline Audio Controls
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
            _overlayLegendRt = UiFactory.CreatePanel("OverlayLegendPill", canvasParent, UiTheme.BgPanelSolid, UiTheme.BorderStrong, 1f, true, 10, false);
            _overlayLegendRt.anchorMin = new Vector2(1f, 1f);
            _overlayLegendRt.anchorMax = new Vector2(1f, 1f);
            _overlayLegendRt.pivot = new Vector2(1f, 1f);
            _overlayLegendRt.sizeDelta = new Vector2(316f, 30f);
            _overlayLegendRt.anchoredPosition = new Vector2(-12f, -(UiTheme.TopBarTotalHeight + 8f));

            RectTransform fill = UiFactory.GetPanelFill(_overlayLegendRt);
            RectTransform row = UiFactory.CreateRow("LegendRow", fill, 6f, TextAnchor.MiddleLeft, new RectOffset(10, 6, 4, 4));
            UiFactory.Stretch(row);

            _overlayLegendTitle = UiFactory.CreateLabel("Title", row, "OVERLAY", 9, UiTheme.AccentPrimary, TextAnchor.MiddleLeft, FontStyle.Bold);
            _overlayLegendTitle.verticalOverflow = VerticalWrapMode.Overflow;
            UiFactory.SetLayout(_overlayLegendTitle.gameObject, minWidth: 62f, prefWidth: 68f, prefHeight: 20f);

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

        private static RectTransform CreateKpiPill(Transform parent, string name, float width, Sprite icon, Color iconColor, out RectTransform stack)
        {
            RectTransform outer = UiFactory.CreatePanel(name, parent, new Color(1f, 1f, 1f, 0.03f), null, 0f, false, 8, false);
            UiFactory.SetLayout(outer.gameObject, minWidth: width - 8f, prefWidth: width, prefHeight: 42f);

            var hlg = outer.gameObject.AddComponent<HorizontalLayoutGroup>();
            hlg.padding = new RectOffset(9, 10, 3, 3);
            hlg.spacing = 8f;
            hlg.childAlignment = TextAnchor.MiddleLeft;
            hlg.childControlWidth = true;
            hlg.childControlHeight = true;
            hlg.childForceExpandWidth = false;
            hlg.childForceExpandHeight = false;

            RectTransform iconChip = UiFactory.CreateRect("IconChip", outer);
            UiFactory.AddSlicedImage(iconChip.gameObject, UiSprites.RoundedCard(6), new Color(iconColor.r, iconColor.g, iconColor.b, 0.14f), false);
            UiFactory.SetLayout(iconChip.gameObject, minWidth: 26f, minHeight: 26f, prefWidth: 26f, prefHeight: 26f);

            RectTransform iconRt = UiFactory.CreateRect("Icon", iconChip);
            UiFactory.Stretch(iconRt, 6f, 6f, 6f, 6f);
            UiFactory.AddIconImage(iconRt.gameObject, icon, iconColor, false);

            stack = UiFactory.CreateColumn("Stack", outer, 0f);
            UiFactory.SetLayout(stack.gameObject, flexWidth: 1f, minHeight: 35f, prefHeight: 35f);
            return outer;
        }

        private static Text CreateStandardKpiPill(Transform parent, string name, string microLabel, string initialValue, float width, Sprite icon, Color iconColor)
        {
            CreateKpiPill(parent, name, width, icon, iconColor, out RectTransform stack);
            Text lbl = UiFactory.CreateLabel("Lbl", stack, microLabel, UiTheme.FontKpiLabel, UiTheme.TextMuted, TextAnchor.MiddleLeft, FontStyle.Bold);
            lbl.verticalOverflow = VerticalWrapMode.Overflow;
            UiFactory.SetLayout(lbl.gameObject, minHeight: 13f, prefHeight: 13f);
            Text val = UiFactory.CreateLabel("Value", stack, initialValue, 16, UiTheme.TextPrimary, TextAnchor.MiddleLeft, FontStyle.Bold);
            val.verticalOverflow = VerticalWrapMode.Overflow;
            UiFactory.SetLayout(val.gameObject, minHeight: 22f, prefHeight: 22f);
            return val;
        }

        private static Image CreateAlertDot(Transform parent, Color color)
        {
            RectTransform dot = UiFactory.CreateRect("AlertDot", parent);
            dot.anchorMin = new Vector2(1f, 1f);
            dot.anchorMax = new Vector2(1f, 1f);
            dot.pivot = new Vector2(1f, 1f);
            dot.sizeDelta = new Vector2(8f, 8f);
            dot.anchoredPosition = new Vector2(-3f, -3f);
            Image img = UiFactory.AddIconImage(dot.gameObject, UiSprites.Circle, color, false);
            var le = dot.gameObject.AddComponent<LayoutElement>();
            le.ignoreLayout = true;
            dot.gameObject.SetActive(false);
            return img;
        }

        public void CloseToolsPopover()
        {
            if (_toolsPopoverRt != null)
            {
                _toolsPopoverRt.gameObject.SetActive(false);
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
        }

        private void UpdateToolsPopoverPosition()
        {
            float extraTop = IsOverdraftBannerVisible ? (UiTheme.OverdraftBannerHeight + 6f) : 0f;
            if (_overlayLegendRt != null)
            {
                _overlayLegendRt.anchoredPosition = new Vector2(-12f, -(UiTheme.TopBarTotalHeight + extraTop + 6f));
            }

            if (_toolsPopoverRt != null)
            {
                float legendOffset = (_overlayLegendRt != null && _overlayLegendRt.gameObject.activeSelf) ? 36f : 0f;
                _toolsPopoverRt.anchoredPosition = new Vector2(-12f, -(UiTheme.TopBarTotalHeight + extraTop + legendOffset + 6f));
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

            if (_insolvencyPulsing)
            {
                float pulse = 0.55f + 0.45f * Mathf.Sin(Time.unscaledTime * 6.5f);
                Color alertTint = Color.Lerp(UiTheme.Warning, UiTheme.Danger, pulse);
                if (_overdraftBannerBorder != null) _overdraftBannerBorder.color = alertTint;
                if (_overdraftChip != null && _overdraftChip.gameObject.activeSelf)
                {
                    Image chipImg = _overdraftChip.GetComponent<Image>();
                    if (chipImg != null) chipImg.color = Color.Lerp(UiTheme.DangerBg, UiTheme.DangerBtn, pulse * 0.85f);
                }
            }

            if (_decisionPulsing && _btnDecisions != null && _btnDecisions.gameObject.activeSelf && _decisionBgImg != null)
            {
                float pulse = 0.5f + 0.5f * Mathf.Sin(Time.unscaledTime * 4.0f);
                _decisionBgImg.color = Color.Lerp(UiTheme.WarningBg, new Color(0.45f, 0.30f, 0.08f, 0.95f), pulse * 0.7f);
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
            EnsureAudioSubscription();
            SyncAudioUi();
            UpdateOverlayButtons(overlayMode);

            if (game == null || !game.HasActiveGame)
            {
                _hotelNameLabel.text = "No Active Property";
                UiFactory.SetBadgeText(_tierBadge, "--", UiTheme.BgCard, UiTheme.TextMuted);
                if (_recoveryBadge != null) _recoveryBadge.gameObject.SetActive(false);
                UiFactory.SetBadgeText(_starBadge, "0.0 / 5", UiTheme.BgCard, UiTheme.TextMuted);
                UiFactory.SetBadgeText(_weatherChip, "SUN", UiTheme.BgCard, UiTheme.TextMuted);
                UiFactory.SetBadgeText(_macroChip, "NORMAL", UiTheme.BgCard, UiTheme.TextMuted);
                _cashValue.text = "\u2014";
                _profitDeltaText.text = string.Empty;
                if (_profitArrowImg != null) _profitArrowImg.gameObject.SetActive(false);
                _occValue.text = "\u2014";
                _adrRevParValue.text = "\u2014";
                _prestigeValue.text = "\u2014";
                _guestsStaffValue.text = "0 / 0";
                _dayLabel.text = "Day -";
                _clockValue.text = "Y- \u00B7 -";
                if (_btnWorldMap != null) UiFactory.SetButtonStyle(_btnWorldMap, UiTheme.CatWorldBg, UiTheme.TextMuted, UiTheme.BorderSubtle, "--");
                if (_btnResearch != null) UiFactory.SetButtonStyle(_btnResearch, UiTheme.CatResearchBg, UiTheme.TextMuted, UiTheme.BorderSubtle, "R&D Idle");
                if (_btnDecisions != null) _btnDecisions.gameObject.SetActive(false);
                if (_btnNextDay != null) _btnNextDay.interactable = false;
                _decisionPulsing = false;
                _overdraftBanner.SetActive(false);
                _insolvencyPulsing = false;
                _overdraftChip.gameObject.SetActive(false);
                if (_btnAutoPlace != null) _btnAutoPlace.interactable = false;
                if (_btnExpandGrid != null) _btnExpandGrid.interactable = false;
                if (_btnNightReport != null) _btnNightReport.interactable = false;
                UiFactory.SetButtonStyle(_btnIncidents, UiTheme.BtnNeutral, UiTheme.TextMuted, UiTheme.BorderSubtle, "0");
                if (_toolsAlertDot != null) _toolsAlertDot.gameObject.SetActive(false);
                _hasCashBaseline = false;
                UpdateToolsPopoverPosition();
                return;
            }

            KpiSummaryDto kpi = game.GetKpiSummary();
            FloorGridReadModel grid = game.GetGridView();
            IReadOnlyList<GuestProxyDto> guests = game.GetGuestAgentsView();
            string sym = UiTheme.GetCurrencySymbol(kpi.CurrencyCode);
            _currencySymbol = sym;

            // Left identity cluster
            _hotelNameLabel.text = string.IsNullOrEmpty(kpi.HotelName) ? kpi.ExternalCode : kpi.HotelName;
            UiFactory.SetBadgeText(_tierBadge, UiTheme.FormatTierShort(kpi.CurrentTier), UiTheme.AccentSoft, UiTheme.Info);
            if (_recoveryBadge != null)
            {
                _recoveryBadge.gameObject.SetActive(kpi.CrisisRecoveryActive);
                if (kpi.CrisisRecoveryActive)
                {
                    UiFactory.SetBadgeText(_recoveryBadge, "REC " + kpi.CrisisRecoveryDaysRemaining + "d", UiTheme.SuccessBg, UiTheme.Success);
                }
            }

            UiFactory.SetBadgeText(_starBadge, kpi.StarRating.ToString("0.0") + " / 5", UiTheme.WarningBg, UiTheme.AccentGold);

            if (_macroChip != null)
            {
                string multSuffix = Mathf.Abs(kpi.MacroDemandMultiplier - 1f) >= 0.01f
                    ? (" " + kpi.MacroDemandMultiplier.ToString("0.0") + "\u00D7")
                    : string.Empty;
                UiFactory.SetBadgeText(
                    _macroChip,
                    UiTheme.FormatEconomicPhaseShort(kpi.EconomicPhase) + multSuffix,
                    UiTheme.GetEconomicPhaseBgColor(kpi.EconomicPhase),
                    UiTheme.GetEconomicPhaseColor(kpi.EconomicPhase));
            }

            string weatherText = UiTheme.FormatWeatherShort(kpi.TodayWeather);
            if (kpi.IsWeekend) weatherText += " WKND";

            bool stormy = kpi.TodayWeather == WeatherCondition.Stormy || kpi.TodayWeather == WeatherCondition.Rainy;
            Color wBg = !string.IsNullOrEmpty(kpi.ActiveCalendarEvent)
                ? UiTheme.PurpleBg
                : (kpi.IsWeekend ? UiTheme.SuccessBg : (stormy ? UiTheme.InfoBg : UiTheme.BgCard));
            Color wFg = !string.IsNullOrEmpty(kpi.ActiveCalendarEvent)
                ? UiTheme.Purple
                : (kpi.IsWeekend ? UiTheme.Success : (stormy ? UiTheme.Info : UiTheme.TextSecondary));
            UiFactory.SetBadgeText(_weatherChip, weatherText, wBg, wFg);
            Transform wIconTf = _weatherChip.Find("Icon");
            if (wIconTf != null)
            {
                Image wIcon = wIconTf.GetComponent<Image>();
                if (wIcon != null) wIcon.sprite = UiTheme.GetWeatherIcon(kpi.TodayWeather);
            }

            // Cash animation & floating delta popup
            string hotelKey = (kpi.ExternalCode ?? string.Empty) + "|" + (kpi.HotelName ?? string.Empty);
            if (!_hasCashBaseline || hotelKey != _lastHotelKey)
            {
                _lastHotelKey = hotelKey;
                _hasCashBaseline = true;
                _targetCash = kpi.CashBalance;
                _displayedCash = (double)kpi.CashBalance;
                _cashValue.text = UiTheme.FormatMoney(kpi.CashBalance, sym);
            }
            else if (kpi.CashBalance != _targetCash)
            {
                decimal delta = kpi.CashBalance - _targetCash;
                _targetCash = kpi.CashBalance;
                if (Math.Abs(delta) >= 1m)
                {
                    SpawnFloatingCashDelta(delta, sym);
                }
            }

            bool insolvActive = kpi.InsolvencyWarningActive || kpi.IsOverdraft || kpi.CashBalance < 0m;
            _cashNegative = insolvActive;
            _cashValue.color = _cashNegative ? UiTheme.Danger : UiTheme.TextPrimary;
            if (_cashBorderImg != null)
            {
                _cashBorderImg.color = _cashNegative
                    ? UiTheme.Danger
                    : new Color(UiTheme.Success.r, UiTheme.Success.g, UiTheme.Success.b, 0.65f);
            }
            if (_cashFillImg != null)
            {
                _cashFillImg.color = _cashNegative ? UiTheme.DangerBg : UiTheme.SuccessBg;
            }
            _overdraftChip.gameObject.SetActive(insolvActive && !kpi.IsBankrupt);
            if (insolvActive && !kpi.IsBankrupt)
            {
                int daysLeft = kpi.InsolvencyWarningActive ? kpi.InsolvencyDaysRemaining : kpi.OverdraftDaysRemaining;
                string chipTxt = kpi.InsolvencyWarningActive ? ("INSOLV " + daysLeft + "d") : ("OD " + daysLeft + "d");
                UiFactory.SetBadgeText(_overdraftChip, chipTxt, UiTheme.DangerBg, UiTheme.Danger);
            }

            // Projected Daily Net Cash Flow compact delta inside Cash pill
            decimal dailyNet = kpi.ProjectedDailyNetCashFlow != 0m ? kpi.ProjectedDailyNetCashFlow : kpi.TodayOperatingProfit;
            Color profitColor = dailyNet > 0m
                ? UiTheme.Success
                : (dailyNet < 0m ? UiTheme.Danger : UiTheme.TextMuted);
            _profitDeltaText.text = UiTheme.FormatMoney(dailyNet, sym, includePlus: true) + "/d";
            _profitDeltaText.color = profitColor;
            if (_profitArrowImg != null)
            {
                _profitArrowImg.gameObject.SetActive(dailyNet != 0m);
                _profitArrowImg.sprite = dailyNet > 0m ? UiIcons.ArrowUp : UiIcons.ArrowDown;
                _profitArrowImg.color = profitColor;
            }

            // Remaining 4 KPI pills
            _occValue.text = kpi.OccupancyPercent.ToString("0.0") + "%";
            Color occColor = kpi.OccupancyPercent >= 70f ? UiTheme.Success : (kpi.OccupancyPercent >= 35f ? UiTheme.Info : UiTheme.Warning);
            _occValue.color = occColor;
            if (_occBar != null)
            {
                UiFactory.SetProgressBarValue(_occBar, Mathf.Clamp01(kpi.OccupancyPercent / 100f), occColor);
            }

            _adrRevParValue.text = UiTheme.FormatMoney(kpi.Adr, sym) + " / " + UiTheme.FormatMoney(kpi.RevPar, sym);
            _prestigeValue.text = kpi.PrestigePoints + " PP";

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

            // Day-by-Day Calendar readout (no HH:MM clock)
            int dayZero = Mathf.Max(0, kpi.DayNumber - 1);
            string weekday = Weekdays[dayZero % 7];
            int year = (dayZero / 365) + 1;
            int dayOfYear = dayZero % 365;
            int monthIdx = 0;
            int rem = dayOfYear;
            while (monthIdx < 11 && rem >= DaysInMonths[monthIdx])
            {
                rem -= DaysInMonths[monthIdx];
                monthIdx++;
            }

            int dayOfMonth = rem + 1;
            string monthAbbr = MonthAbbrs[monthIdx];
            string season = (monthIdx == 11 || monthIdx <= 1) ? "Winter"
                : (monthIdx <= 4 ? "Spring" : (monthIdx <= 7 ? "Summer" : "Autumn"));

            _dayLabel.text = "Day " + kpi.DayNumber + " \u00B7 " + weekday + " \u00B7 " + monthAbbr + " " + dayOfMonth;
            _clockValue.text = "Y" + year + " \u00B7 " + season;
            if (_btnNextDay != null) _btnNextDay.interactable = !kpi.IsBankrupt;

            // Country / Concept chip
            if (_btnWorldMap != null)
            {
                string code = string.IsNullOrEmpty(kpi.ActiveCountryCode) ? "DE" : kpi.ActiveCountryCode;
                string city = string.IsNullOrEmpty(kpi.ActiveCityName) ? "City" : kpi.ActiveCityName;
                string chipText = code + " \u00B7 " + city;
                if (chipText.Length > 12) chipText = code + " \u00B7 " + city.Substring(0, 7) + ".";
                UiFactory.SetButtonStyle(_btnWorldMap, UiTheme.CatWorldBg, UiTheme.CatWorld, UiTheme.CatWorld, chipText);
                string countryName = string.IsNullOrEmpty(kpi.ActiveCountryName) ? code : kpi.ActiveCountryName;
                string conceptName = string.IsNullOrEmpty(kpi.ActiveConceptName) ? "Standard" : kpi.ActiveConceptName;
                UiTooltipTrigger.Attach(
                    _btnWorldMap.gameObject,
                    countryName + " \u2014 " + city,
                    conceptName + " (" + kpi.OwnedHotelsCount + (kpi.OwnedHotelsCount == 1 ? " hotel)" : " hotels)"));
            }

            // R&D pill
            if (_btnResearch != null)
            {
                bool hasResearch = !string.IsNullOrEmpty(kpi.ActiveResearchName) && kpi.ActiveResearchRequiredDays > 0;
                if (hasResearch)
                {
                    string rdText = "R&D " + kpi.ActiveResearchProgressDays + "/" + kpi.ActiveResearchRequiredDays + "d";
                    UiFactory.SetButtonStyle(_btnResearch, UiTheme.AccentSoft, UiTheme.CatResearch, UiTheme.CatResearch, rdText);
                    UiTooltipTrigger.Attach(
                        _btnResearch.gameObject,
                        "Research: " + kpi.ActiveResearchName,
                        kpi.ActiveResearchProgressDays + " / " + kpi.ActiveResearchRequiredDays + " days (" + kpi.CompletedResearchCount + "/" + kpi.TotalResearchCount + " done)");
                }
                else
                {
                    UiFactory.SetButtonStyle(_btnResearch, UiTheme.CatResearchBg, UiTheme.TextMuted, UiTheme.BorderSubtle, "R&D Idle");
                    UiTooltipTrigger.Attach(
                        _btnResearch.gameObject,
                        "Research & Development",
                        kpi.CompletedResearchCount + "/" + kpi.TotalResearchCount + " completed \u2014 click to pick a topic");
                }
            }

            // Pending Decisions alert pill (only visible when > 0)
            if (_btnDecisions != null)
            {
                int decCount = kpi.PendingDecisionsCount;
                _decisionPulsing = decCount > 0;
                _btnDecisions.gameObject.SetActive(decCount > 0);
                if (decCount > 0)
                {
                    string decText = decCount == 1 ? "1 Decision" : (decCount + " Decisions");
                    UiFactory.SetButtonStyle(_btnDecisions, UiTheme.WarningBg, UiTheme.AccentGold, UiTheme.AccentGold, decText);
                }
            }

            if (_dayCycleBar != null)
            {
                float dayT = Mathf.Clamp01(kpi.MinuteOfDay / 1440f);
                int hour = Mathf.Clamp(kpi.MinuteOfDay / 60, 0, 23);
                Color phaseColor;
                if (hour >= 5 && hour < 8)
                {
                    phaseColor = new Color(0.98f, 0.72f, 0.30f, 1f); // Dawn amber
                }
                else if (hour >= 8 && hour < 17)
                {
                    phaseColor = UiTheme.AccentPrimary; // Clean focus blue daytime indicator
                }
                else if (hour >= 17 && hour < 20)
                {
                    phaseColor = new Color(0.98f, 0.50f, 0.36f, 1f); // Dusk coral
                }
                else
                {
                    phaseColor = new Color(0.45f, 0.52f, 0.96f, 1f); // Night indigo
                }

                UiFactory.SetProgressBarValue(_dayCycleBar, dayT, phaseColor);
            }

            UpdateSpeedButtons(kpi.SimulationSpeed);

            // Incident chip — quiet when 0, glows coral when > 0
            int incCount = kpi.ActiveIncidentCount;
            if (incCount > 0)
            {
                UiFactory.SetButtonStyle(_btnIncidents, UiTheme.DangerBtn, UiTheme.TextPrimary, UiTheme.Danger, incCount + "!");
                UiFactory.SetButtonIcon(_btnIncidents, UiIcons.AlertBell, UiTheme.TextPrimary);
            }
            else
            {
                UiFactory.SetButtonStyle(_btnIncidents, UiTheme.BtnNeutral, UiTheme.TextMuted, UiTheme.BorderSubtle, "0");
                UiFactory.SetButtonIcon(_btnIncidents, UiIcons.AlertBell, UiTheme.TextMuted);
            }

            _btnNightReport.interactable = true;

            // Quick Tools state & broken-room dot
            bool brokenRoom = false;
            if (grid != null && grid.Rooms != null)
            {
                for (int i = 0; i < grid.Rooms.Count; i++)
                {
                    PlacedRoomDto r = grid.Rooms[i];
                    if (r.Maintenance.HasValue && r.Maintenance.Value != MaintenanceState.None)
                    {
                        brokenRoom = true;
                        break;
                    }
                }
            }

            if (_toolsAlertDot != null)
            {
                _toolsAlertDot.gameObject.SetActive(brokenRoom);
            }

            if (_btnAutoPlace != null) _btnAutoPlace.interactable = !kpi.IsBankrupt;
            if (_btnExpandGrid != null)
            {
                if (grid != null && grid.CanExpand)
                {
                    _btnExpandGrid.interactable = !kpi.IsBankrupt;
                    UiFactory.SetButtonText(_btnExpandGrid, "Expand (" + UiTheme.FormatMoney(grid.ExpandCost, sym) + ")");
                    UiFactory.SetButtonStyle(_btnExpandGrid, UiTheme.AccentSoft, UiTheme.TextPrimary, UiTheme.BorderAccent);
                }
                else
                {
                    _btnExpandGrid.interactable = false;
                    UiFactory.SetButtonText(_btnExpandGrid, "Expand (T3)");
                    UiFactory.SetButtonStyle(_btnExpandGrid, UiTheme.BtnDisabled, UiTheme.TextDisabled, UiTheme.BorderSubtle);
                }
            }

            _insolvencyPulsing = insolvActive && !kpi.IsBankrupt;
            if (_insolvencyPulsing)
            {
                _overdraftBanner.SetActive(true);
                int daysLeft = kpi.InsolvencyWarningActive ? kpi.InsolvencyDaysRemaining : kpi.OverdraftDaysRemaining;
                string head = kpi.InsolvencyWarningActive ? "INSOLVENCY" : "OVERDRAFT";
                string rateTxt = kpi.OverdraftInterestRateDaily > 0m
                    ? (" \u00B7 " + (kpi.OverdraftInterestRateDaily * 100m).ToString("0.0") + "%/d int")
                    : string.Empty;
                _overdraftBannerText.text = head + ": " + daysLeft + "d left (" + UiTheme.FormatMoney(kpi.CashBalance, sym) + rateTxt +
                                            ") \u2014 Check Loans [F3], Pricing [F2], or Renovate/Cut Costs.";
            }
            else
            {
                _overdraftBanner.SetActive(false);
            }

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
            row.sizeDelta = new Vector2(126f, 18f);
            float startY = -5f - (_floatingDeltas.Count * 15f);
            row.anchoredPosition = new Vector2(0f, startY);

            RectTransform arrowRt = UiFactory.CreateRect("Arrow", row);
            Image arrowImg = UiFactory.AddIconImage(arrowRt.gameObject, delta > 0m ? UiIcons.ArrowUp : UiIcons.ArrowDown, col, false);
            UiFactory.SetLayout(arrowRt.gameObject, minWidth: 9f, minHeight: 9f, prefWidth: 9f, prefHeight: 9f);

            Text lbl = UiFactory.CreateLabel("Txt", row, text, 12, col, TextAnchor.MiddleRight, FontStyle.Bold);
            UiFactory.AddTextShadow(lbl, 0.45f);
            UiFactory.SetLayout(lbl.gameObject, prefHeight: 18f);

            _floatingDeltas.Add(new FloatingDelta
            {
                Label = lbl,
                Arrow = arrowImg,
                Rt = row,
                Elapsed = 0f,
                Duration = 1.75f,
                StartY = startY,
                BaseColor = col
            });
        }

        private void UpdateSpeedButtons(SimulationSpeed active)
        {
            HighlightSpeed(_btnPause, active == SimulationSpeed.Paused, UiTheme.DangerBtn, UiTheme.Danger);
            HighlightSpeed(_btn1x, active == SimulationSpeed.Normal1x, UiTheme.AccentPrimary, UiTheme.AccentPrimary);
            HighlightSpeed(_btn2x, active == SimulationSpeed.Fast2x, UiTheme.AccentPrimary, UiTheme.AccentPrimary);
            HighlightSpeed(_btn4x, active == SimulationSpeed.VeryFast4x, UiTheme.AccentPrimary, UiTheme.AccentPrimary);
        }

        private static void HighlightSpeed(Button btn, bool active, Color activeBg, Color activeBorder)
        {
            if (btn == null) return;
            if (active)
            {
                UiFactory.SetButtonStyle(btn, activeBg, UiTheme.TextPrimary, activeBorder);
            }
            else
            {
                UiFactory.SetButtonStyle(btn, Color.clear, UiTheme.TextSecondary, Color.clear);
            }
        }

        private void UpdateOverlayButtons(OverlayMode mode)
        {
            for (int i = 0; i < _overlayButtons.Length && i < _overlayModes.Length; i++)
            {
                bool active = _overlayModes[i] == mode;
                UiFactory.SetButtonStyle(
                    _overlayButtons[i],
                    active ? UiTheme.AccentActive : UiTheme.BtnNeutral,
                    active ? UiTheme.TextPrimary : UiTheme.TextSecondary,
                    active ? UiTheme.BorderAccent : UiTheme.BorderSubtle);
            }

            if (_btnTools != null)
            {
                bool hasOverlay = mode != OverlayMode.None;
                UiFactory.SetButtonStyle(
                    _btnTools,
                    hasOverlay ? UiTheme.AccentActive : UiTheme.AccentSoft,
                    UiTheme.TextPrimary,
                    UiTheme.BorderAccent);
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
            _root.ToggleWallsOverlay();
            UiFactory.SetButtonStyle(
                _btnWalls,
                _wallsVisible ? UiTheme.AccentSoft : UiTheme.BtnNeutral,
                _wallsVisible ? UiTheme.Info : UiTheme.TextMuted,
                _wallsVisible ? UiTheme.BorderAccent : UiTheme.BorderSubtle);
        }

        private void OnToggleLabelsClicked()
        {
            _labelsVisible = !_labelsVisible;
            _root.ToggleLabelsOverlay();
            UiFactory.SetButtonStyle(
                _btnLabels,
                _labelsVisible ? UiTheme.AccentSoft : UiTheme.BtnNeutral,
                _labelsVisible ? UiTheme.Info : UiTheme.TextMuted,
                _labelsVisible ? UiTheme.BorderAccent : UiTheme.BorderSubtle);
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
