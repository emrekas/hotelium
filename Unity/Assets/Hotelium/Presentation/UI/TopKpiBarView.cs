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
    /// Always-visible top KPI &amp; speed bar plus management tab strip, audio settings popover,
    /// and overdraft banner. Features rounded 9-slice styling, flat procedural icons,
    /// active-tab underline indicators, animated cash counter, floating cash delta popups,
    /// and alert badge dots (overdraft / low morale / broken room / turnaways).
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

        private Text _hotelNameLabel;
        private Text _hotelMetaLabel;
        private RectTransform _tierBadge;
        private Text _starRepValue;

        private RectTransform _cashContainer;
        private Text _cashValue;
        private RectTransform _overdraftChip;
        private Text _guestsValue;
        private Text _staffValue;
        private RectTransform _prestigeBadge;
        private RectTransform _weatherChip;
        private Text _occValue;
        private Text _adrValue;
        private Text _revParValue;
        private Text _profitValue;
        private Image _profitArrowImg;
        private Text _roomsValue;
        private Text _dayTimeValue;

        private Button _btnPause;
        private Button _btn1x;
        private Button _btn2x;
        private Button _btn4x;

        private Button[] _tabButtons = Array.Empty<Button>();
        private Image[] _tabUnderlines = Array.Empty<Image>();
        private Image[] _tabAlertDots = Array.Empty<Image>();
        private Image _overlayAlertDot;
        private Button _btnIncidents;
        private Button _btnNightReport;
        private Button _btnAutoPlace;
        private Button _btnExpandGrid;
        private Button _btnOverlay;
        private Button _btnWalls;
        private Button _btnLabels;
        private Button _btnProperties;
        private Button _btnSaves;
        private Button _btnCredits;
        private bool _wallsVisible = true;
        private bool _labelsVisible = true;

        // Audio popover state
        private Button _btnAudio;
        private RectTransform _audioPopoverRt;
        private Button _btnMuteToggle;
        private Slider _musicSlider;
        private Slider _sfxSlider;
        private Text _musicValueLabel;
        private Text _sfxValueLabel;
        private HoteliumAudioManager _subscribedAudio;

        private GameObject _overdraftBanner;
        private Text _overdraftBannerText;

        // Animated cash counter & floating delta state
        private bool _hasCashBaseline;
        private string _lastHotelKey = string.Empty;
        private string _currencySymbol = "\u20AC";
        private decimal _targetCash;
        private double _displayedCash;
        private bool _cashNegative;
        private readonly List<FloatingDelta> _floatingDeltas = new List<FloatingDelta>();

        public bool IsOverdraftBannerVisible { get { return _overdraftBanner != null && _overdraftBanner.activeSelf; } }

        public void Initialize(HoteliumUiRoot root, RectTransform parent)
        {
            _root = root;

            RectTransform barRoot = UiFactory.CreateRect("TopKpiBar", parent);
            barRoot.anchorMin = new Vector2(0f, 1f);
            barRoot.anchorMax = new Vector2(1f, 1f);
            barRoot.pivot = new Vector2(0.5f, 1f);
            barRoot.sizeDelta = new Vector2(0f, UiTheme.TopBarTotalHeight);
            barRoot.anchoredPosition = Vector2.zero;

            // Main KPI Row (top 52px)
            RectTransform mainPanel = UiFactory.CreatePanel("MainRow", barRoot, UiTheme.BgPanelSolid, UiTheme.BorderSubtle, 1f, true, 4, false);
            mainPanel.anchorMin = new Vector2(0f, 1f);
            mainPanel.anchorMax = new Vector2(1f, 1f);
            mainPanel.pivot = new Vector2(0.5f, 1f);
            mainPanel.sizeDelta = new Vector2(0f, UiTheme.TopBarMainHeight);
            mainPanel.anchoredPosition = Vector2.zero;

            RectTransform mainFill = UiFactory.GetPanelFill(mainPanel);
            var mainHlg = mainFill.gameObject.AddComponent<HorizontalLayoutGroup>();
            mainHlg.padding = new RectOffset(12, 12, 4, 4);
            mainHlg.spacing = 8f;
            mainHlg.childAlignment = TextAnchor.MiddleLeft;
            mainHlg.childControlWidth = true;
            mainHlg.childControlHeight = true;
            mainHlg.childForceExpandWidth = false;
            mainHlg.childForceExpandHeight = true;

            // Hotel Identity block
            RectTransform idBlock = UiFactory.CreateColumn("HotelIdentity", mainFill, 2f);
            UiFactory.SetLayout(idBlock.gameObject, minWidth: 196f, prefWidth: 212f);

            RectTransform idTopRow = UiFactory.CreateRow("Top", idBlock, 5f);
            _hotelNameLabel = UiFactory.CreateLabel("HotelName", idTopRow, "Hotelium", UiTheme.FontSubtitle, UiTheme.TextPrimary, TextAnchor.MiddleLeft, FontStyle.Bold);
            UiFactory.SetLayout(_hotelNameLabel.gameObject, flexWidth: 1f, prefHeight: 22f);
            _tierBadge = UiFactory.CreateBadge("TierBadge", idTopRow, "T1", UiTheme.AccentSoft, UiTheme.Info, 10, 19f, UiIcons.Trophy);

            RectTransform idBotRow = UiFactory.CreateRow("Bot", idBlock, 4f);
            _hotelMetaLabel = UiFactory.CreateLabel("Meta", idBotRow, "LocalDemo", UiTheme.FontCaption, UiTheme.TextMuted);
            UiFactory.SetLayout(_hotelMetaLabel.gameObject, flexWidth: 1f, prefHeight: 16f);

            RectTransform starIcon = UiFactory.CreateRect("StarIcon", idBotRow);
            UiFactory.AddIconImage(starIcon.gameObject, UiIcons.Star, UiTheme.AccentGold, false);
            UiFactory.SetLayout(starIcon.gameObject, minWidth: 12f, minHeight: 12f, prefWidth: 12f, prefHeight: 12f);

            _starRepValue = UiFactory.CreateLabel("StarRep", idBotRow, "3.0/5 (50)", UiTheme.FontCaption, UiTheme.AccentGold, TextAnchor.MiddleRight, FontStyle.Bold);
            UiFactory.AddTextShadow(_starRepValue, 0.40f);
            UiFactory.SetLayout(_starRepValue.gameObject, minWidth: 66f, prefHeight: 16f);

            UiFactory.CreateDivider(mainFill, UiTheme.BorderSubtle, 1f, false);

            // KPI Metric Blocks with crisp procedural icons
            _cashValue = CreateKpiMetric(mainFill, "CASH", "\u20AC0", 160f, out _cashContainer, UiIcons.Cash, UiTheme.AccentGold);
            _overdraftChip = UiFactory.CreateBadge("OverdraftChip", _cashContainer, "OD!", UiTheme.DangerBg, UiTheme.Danger, 8, 13f);
            var odLe = _overdraftChip.GetComponent<LayoutElement>();
            if (odLe == null) odLe = _overdraftChip.gameObject.AddComponent<LayoutElement>();
            odLe.ignoreLayout = true;
            _overdraftChip.anchorMin = new Vector2(1f, 1f);
            _overdraftChip.anchorMax = new Vector2(1f, 1f);
            _overdraftChip.pivot = new Vector2(1f, 1f);
            _overdraftChip.sizeDelta = new Vector2(30f, 13f);
            _overdraftChip.anchoredPosition = new Vector2(-2f, -2f);
            _overdraftChip.gameObject.SetActive(false);

            // Live Guests & Staff icon pill badges
            RectTransform liveCountCol = UiFactory.CreateColumn("LiveCounts", mainFill, 3f);
            UiFactory.SetLayout(liveCountCol.gameObject, minWidth: 88f, prefWidth: 92f);
            RectTransform guestBadge = UiFactory.CreateBadge("GuestBadge", liveCountCol, "0 guests", UiTheme.PurpleBg, UiTheme.Purple, 10, 20f, UiIcons.Guest);
            _guestsValue = guestBadge.GetComponentInChildren<Text>();
            RectTransform staffBadge = UiFactory.CreateBadge("StaffBadge", liveCountCol, "0 staff", UiTheme.InfoBg, UiTheme.Info, 10, 20f, UiIcons.Staff);
            _staffValue = staffBadge.GetComponentInChildren<Text>();

            // Prestige Points & Weather/Weekend/Event chips
            RectTransform ppWeatherCol = UiFactory.CreateColumn("ContextChips", mainFill, 3f);
            UiFactory.SetLayout(ppWeatherCol.gameObject, minWidth: 118f, prefWidth: 130f);
            _prestigeBadge = UiFactory.CreateBadge("PrestigeBadge", ppWeatherCol, "0 PP", new Color(0.22f, 0.17f, 0.05f, 0.96f), UiTheme.AccentGold, 10, 20f, UiIcons.Star);
            _weatherChip = UiFactory.CreateBadge("WeatherChip", ppWeatherCol, "SUN", UiTheme.BgCard, UiTheme.TextSecondary, 10, 20f, UiIcons.WeatherSun);

            _occValue = CreateKpiMetric(mainFill, "OCCUPANCY", "0.0%", 102f, out _, UiIcons.Bed, UiTheme.Info);
            _adrValue = CreateKpiMetric(mainFill, "ADR", "\u20AC0", 66f, out _);
            _revParValue = CreateKpiMetric(mainFill, "REVPAR", "\u20AC0", 68f, out _);

            // Today P&L with shape/icon redundancy (triangle arrow up/down)
            RectTransform profitContainer = UiFactory.CreateColumn("Kpi_PL", mainFill, 0f);
            UiFactory.SetLayout(profitContainer.gameObject, minWidth: 108f, prefWidth: 114f);
            Text profitHdr = UiFactory.CreateLabel("Label", profitContainer, "TODAY P&L", UiTheme.FontKpiLabel, UiTheme.TextMuted, TextAnchor.MiddleLeft, FontStyle.Bold);
            UiFactory.SetLayout(profitHdr.gameObject, prefHeight: 14f);
            RectTransform profitRow = UiFactory.CreateRow("ValueRow", profitContainer, 4f, TextAnchor.MiddleLeft);
            RectTransform pArrowRt = UiFactory.CreateRect("Arrow", profitRow);
            _profitArrowImg = UiFactory.AddIconImage(pArrowRt.gameObject, UiIcons.ArrowUp, UiTheme.Success, false);
            UiFactory.SetLayout(pArrowRt.gameObject, minWidth: 11f, minHeight: 11f, prefWidth: 11f, prefHeight: 11f);
            pArrowRt.gameObject.SetActive(false);
            _profitValue = UiFactory.CreateLabel("Value", profitRow, "\u20AC0", UiTheme.FontKpiValue, UiTheme.TextPrimary, TextAnchor.MiddleLeft, FontStyle.Bold);
            UiFactory.AddTextShadow(_profitValue, 0.45f);
            UiFactory.SetLayout(_profitValue.gameObject, flexWidth: 1f, prefHeight: 22f);

            _roomsValue = CreateKpiMetric(mainFill, "ROOMS", "0/0", 88f, out _, UiIcons.Building, UiTheme.TextSecondary);
            _dayTimeValue = CreateKpiMetric(mainFill, "DAY / TIME", "D1 07:00", 142f, out _, UiIcons.Clock, UiTheme.TextSecondary);

            // Spacer
            RectTransform spacer = UiFactory.CreateRect("Spacer", mainFill);
            UiFactory.SetLayout(spacer.gameObject, flexWidth: 1f);

            UiFactory.CreateDivider(mainFill, UiTheme.BorderSubtle, 1f, false);

            // Speed controls (40px crisp height) with Play / Pause / FF icons
            RectTransform speedRow = UiFactory.CreateRow("SpeedControls", mainFill, 4f, TextAnchor.MiddleRight);
            UiFactory.SetLayout(speedRow.gameObject, minWidth: 244f, prefWidth: 244f);

            _btnPause = UiFactory.CreateButton("SpeedPause", speedRow, "Pause", UiIcons.Pause, UiTheme.BtnNeutral, UiTheme.TextPrimary, () => SetSpeed(SimulationSpeed.Paused), 11, 74f, 40f, null, FontStyle.Bold, 12f);
            _btn1x = UiFactory.CreateButton("Speed1x", speedRow, "1x", UiIcons.Play, UiTheme.BtnNeutral, UiTheme.TextPrimary, () => SetSpeed(SimulationSpeed.Normal1x), 11, 52f, 40f, null, FontStyle.Bold, 11f);
            _btn2x = UiFactory.CreateButton("Speed2x", speedRow, "2x", UiIcons.FastForward, UiTheme.BtnNeutral, UiTheme.TextPrimary, () => SetSpeed(SimulationSpeed.Fast2x), 11, 54f, 40f, null, FontStyle.Bold, 13f);
            _btn4x = UiFactory.CreateButton("Speed4x", speedRow, "4x", UiIcons.FastForward, UiTheme.BtnNeutral, UiTheme.TextPrimary, () => SetSpeed(SimulationSpeed.VeryFast4x), 11, 52f, 40f, null, FontStyle.Bold, 13f);

            // Sub toolbar row (40px)
            RectTransform subPanel = UiFactory.CreatePanel("SubRow", barRoot, UiTheme.BgPanelHeader, UiTheme.BorderSubtle, 1f, true, 4, false);
            subPanel.anchorMin = new Vector2(0f, 1f);
            subPanel.anchorMax = new Vector2(1f, 1f);
            subPanel.pivot = new Vector2(0.5f, 1f);
            subPanel.sizeDelta = new Vector2(0f, UiTheme.TopBarSubHeight);
            subPanel.anchoredPosition = new Vector2(0f, -UiTheme.TopBarMainHeight + 1f);

            RectTransform subFill = UiFactory.GetPanelFill(subPanel);
            var subHlg = subFill.gameObject.AddComponent<HorizontalLayoutGroup>();
            subHlg.padding = new RectOffset(12, 12, 2, 2);
            subHlg.spacing = 4f;
            subHlg.childAlignment = TextAnchor.MiddleLeft;
            subHlg.childControlWidth = true;
            subHlg.childControlHeight = true;
            subHlg.childForceExpandWidth = false;
            subHlg.childForceExpandHeight = true;

            // Drawer tabs (F1-F6) with procedural icons, active underline, and alert dots
            var tabDefs = new[]
            {
                new { Tab = ManagementTab.Finance, Label = "Finance [F1]", Icon = UiIcons.Chart },
                new { Tab = ManagementTab.Market, Label = "Market [F2]", Icon = UiIcons.Megaphone },
                new { Tab = ManagementTab.Loans, Label = "Loans [F3]", Icon = UiIcons.Bank },
                new { Tab = ManagementTab.Staff, Label = "Staff [F4]", Icon = UiIcons.Staff },
                new { Tab = ManagementTab.Reviews, Label = "Reviews [F5]", Icon = UiIcons.Reviews },
                new { Tab = ManagementTab.Progression, Label = "Tiers [F6]", Icon = UiIcons.Trophy }
            };

            _tabButtons = new Button[tabDefs.Length];
            _tabUnderlines = new Image[tabDefs.Length];
            _tabAlertDots = new Image[tabDefs.Length];
            for (int i = 0; i < tabDefs.Length; i++)
            {
                ManagementTab tab = tabDefs[i].Tab;
                Button btn = UiFactory.CreateButton(
                    "Tab_" + tab,
                    subFill,
                    tabDefs[i].Label,
                    tabDefs[i].Icon,
                    UiTheme.BtnNeutral,
                    UiTheme.TextSecondary,
                    () => _root.ToggleManagementTab(tab),
                    11,
                    108f,
                    36f,
                    null,
                    FontStyle.Bold,
                    12f);
                _tabButtons[i] = btn;
                _tabUnderlines[i] = CreateActiveUnderline(btn.transform, UiTheme.AccentGold);
                _tabAlertDots[i] = CreateAlertDot(btn.transform, UiTheme.Danger);
            }

            RectTransform subSpacer = UiFactory.CreateRect("Spacer", subFill);
            UiFactory.SetLayout(subSpacer.gameObject, flexWidth: 1f);

            // Incident alert button + Night Report digest button
            _btnIncidents = UiFactory.CreateButton("IncidentAlert", subFill, "Inc: 0", UiIcons.AlertBell, UiTheme.BtnNeutral, UiTheme.TextSecondary, OnIncidentButtonClicked, 11, 78f, 36f, null, FontStyle.Bold, 13f);
            _btnNightReport = UiFactory.CreateButton("NightReport", subFill, "Report", UiIcons.Report, UiTheme.BtnNeutral, UiTheme.TextPrimary, () => _root.OpenNightReportModal(), 11, 78f, 36f, null, FontStyle.Bold, 13f);

            UiFactory.CreateDivider(subFill, UiTheme.BorderSubtle, 1f, false);

            // Quick utility buttons with icons
            _btnAutoPlace = UiFactory.CreateButton("AutoPlace", subFill, "Auto-Place", UiIcons.AutoPlace, UiTheme.AccentSoft, UiTheme.TextPrimary, OnAutoPlaceClicked, 11, 98f, 36f, UiTheme.BorderAccent, FontStyle.Bold, 12f);
            _btnExpandGrid = UiFactory.CreateButton("ExpandGrid", subFill, "Expand", UiIcons.Expand, UiTheme.BtnNeutral, UiTheme.TextPrimary, OnExpandGridClicked, 11, 122f, 36f, null, FontStyle.Bold, 12f);
            _btnOverlay = UiFactory.CreateButton("OverlayCycle", subFill, "Overlay: None", UiIcons.Eye, UiTheme.BtnNeutral, UiTheme.TextPrimary, OnCycleOverlayClicked, 11, 128f, 36f, null, FontStyle.Bold, 13f);
            _overlayAlertDot = CreateAlertDot(_btnOverlay.transform, UiTheme.Danger);
            _btnWalls = UiFactory.CreateButton("ToggleWalls", subFill, "W[0]", UiIcons.Walls, UiTheme.AccentSoft, UiTheme.Info, OnToggleWallsClicked, 10, 62f, 36f, UiTheme.BorderAccent, FontStyle.Bold, 12f);
            _btnLabels = UiFactory.CreateButton("ToggleLabels", subFill, "L[6]", UiIcons.Labels, UiTheme.AccentSoft, UiTheme.Info, OnToggleLabelsClicked, 10, 60f, 36f, UiTheme.BorderAccent, FontStyle.Bold, 12f);

            UiFactory.CreateDivider(subFill, UiTheme.BorderSubtle, 1f, false);

            UiFactory.CreateButton("CamQ", subFill, "Q", UiTheme.BtnNeutral, UiTheme.TextSecondary, () => RotateCamera(-1), 11, 30f, 36f);
            UiFactory.CreateButton("CamE", subFill, "E", UiTheme.BtnNeutral, UiTheme.TextSecondary, () => RotateCamera(1), 11, 30f, 36f);
            UiFactory.CreateButton("CamReset", subFill, "Cam", UiTheme.BtnNeutral, UiTheme.TextSecondary, OnResetCameraClicked, 11, 44f, 36f);

            UiFactory.CreateDivider(subFill, UiTheme.BorderSubtle, 1f, false);

            _btnProperties = UiFactory.CreateButton("Properties", subFill, "Props", UiIcons.Building, UiTheme.BtnNeutral, UiTheme.TextPrimary, () => _root.OpenPropertyBrowser(), 11, 74f, 36f, null, FontStyle.Bold, 12f);
            _btnSaves = UiFactory.CreateButton("Saves", subFill, "Saves", UiIcons.Save, UiTheme.BtnNeutral, UiTheme.TextPrimary, () => _root.OpenSaveLoadModal(), 11, 72f, 36f, null, FontStyle.Bold, 12f);
            _btnCredits = UiFactory.CreateButton("Credits", subFill, string.Empty, UiIcons.InfoCircle, UiTheme.BtnNeutral, UiTheme.Info, () => _root.OpenCreditsModal(), 11, 36f, 36f, null, FontStyle.Bold, 15f);
            _btnAudio = UiFactory.CreateButton("AudioToggle", subFill, string.Empty, UiIcons.SoundOn, UiTheme.BtnNeutral, UiTheme.TextPrimary, ToggleAudioPopover, 11, 36f, 36f, null, FontStyle.Bold, 15f);

            // Slim Overdraft Warning Banner just below sub row
            RectTransform bannerPanel = UiFactory.CreatePanel("OverdraftBanner", barRoot, UiTheme.DangerBg, UiTheme.Danger, 1f, true, 6, true);
            bannerPanel.anchorMin = new Vector2(0f, 1f);
            bannerPanel.anchorMax = new Vector2(1f, 1f);
            bannerPanel.pivot = new Vector2(0.5f, 1f);
            bannerPanel.sizeDelta = new Vector2(0f, UiTheme.OverdraftBannerHeight);
            bannerPanel.anchoredPosition = new Vector2(0f, -UiTheme.TopBarTotalHeight - 2f);
            _overdraftBanner = bannerPanel.gameObject;

            RectTransform bannerFill = UiFactory.GetPanelFill(bannerPanel);
            RectTransform bannerRow = UiFactory.CreateRow("Row", bannerFill, 6f, TextAnchor.MiddleCenter, new RectOffset(12, 12, 0, 0));
            UiFactory.Stretch(bannerRow);

            RectTransform warnIcon = UiFactory.CreateRect("WarnIcon", bannerRow);
            UiFactory.AddIconImage(warnIcon.gameObject, UiIcons.Warning, UiTheme.Warning, false);
            UiFactory.SetLayout(warnIcon.gameObject, minWidth: 14f, minHeight: 14f, prefWidth: 14f, prefHeight: 14f);

            _overdraftBannerText = UiFactory.CreateLabel("Text", bannerRow, string.Empty, UiTheme.FontSmall, UiTheme.Warning, TextAnchor.MiddleCenter, FontStyle.Bold);
            UiFactory.AddTextShadow(_overdraftBannerText, 0.45f);
            _overdraftBanner.SetActive(false);

            BuildAudioPopover(parent);
            SyncAudioUi();
        }

        private void BuildAudioPopover(RectTransform canvasParent)
        {
            _audioPopoverRt = UiFactory.CreatePanel("AudioPopover", canvasParent, UiTheme.BgPanelSolid, UiTheme.BorderStrong, 1f, true, 10, true);
            _audioPopoverRt.anchorMin = new Vector2(1f, 1f);
            _audioPopoverRt.anchorMax = new Vector2(1f, 1f);
            _audioPopoverRt.pivot = new Vector2(1f, 1f);
            _audioPopoverRt.sizeDelta = new Vector2(256f, 148f);
            _audioPopoverRt.anchoredPosition = new Vector2(-14f, -(UiTheme.TopBarTotalHeight + 6f));

            RectTransform fill = UiFactory.GetPanelFill(_audioPopoverRt);
            RectTransform col = UiFactory.CreateColumn("Layout", fill, 8f, new RectOffset(12, 12, 10, 12));
            UiFactory.Stretch(col);

            // Header row
            RectTransform header = UiFactory.CreateRow("Header", col, 6f);
            Text title = UiFactory.CreateLabel("Title", header, "AUDIO SETTINGS", 11, UiTheme.AccentGold, TextAnchor.MiddleLeft, FontStyle.Bold);
            UiFactory.AddTextShadow(title, 0.40f);
            UiFactory.SetLayout(title.gameObject, flexWidth: 1f, prefHeight: 20f);
            UiFactory.CreateButton("Close", header, "X", UiTheme.BtnNeutral, UiTheme.TextSecondary, CloseAudioPopover, 10, 24f, 22f);

            UiFactory.CreateDivider(col, UiTheme.BorderSubtle);

            // Music slider row
            RectTransform musicRow = UiFactory.CreateRow("MusicRow", col, 8f);
            Text musicLbl = UiFactory.CreateLabel("Lbl", musicRow, "Music", UiTheme.FontCaption, UiTheme.TextSecondary, TextAnchor.MiddleLeft, FontStyle.Bold);
            UiFactory.SetLayout(musicLbl.gameObject, minWidth: 42f, prefWidth: 42f, prefHeight: 20f);
            _musicSlider = UiFactory.CreateSlider("MusicSlider", musicRow, 0f, 1f, 0.7f, OnMusicSliderChanged, false, 20f);
            _musicValueLabel = UiFactory.CreateLabel("Val", musicRow, "70%", UiTheme.FontCaption, UiTheme.TextPrimary, TextAnchor.MiddleRight, FontStyle.Bold);
            UiFactory.SetLayout(_musicValueLabel.gameObject, minWidth: 36f, prefWidth: 36f, prefHeight: 20f);

            // SFX slider row
            RectTransform sfxRow = UiFactory.CreateRow("SfxRow", col, 8f);
            Text sfxLbl = UiFactory.CreateLabel("Lbl", sfxRow, "SFX", UiTheme.FontCaption, UiTheme.TextSecondary, TextAnchor.MiddleLeft, FontStyle.Bold);
            UiFactory.SetLayout(sfxLbl.gameObject, minWidth: 42f, prefWidth: 42f, prefHeight: 20f);
            _sfxSlider = UiFactory.CreateSlider("SfxSlider", sfxRow, 0f, 1f, 0.8f, OnSfxSliderChanged, false, 20f);
            _sfxValueLabel = UiFactory.CreateLabel("Val", sfxRow, "80%", UiTheme.FontCaption, UiTheme.TextPrimary, TextAnchor.MiddleRight, FontStyle.Bold);
            UiFactory.SetLayout(_sfxValueLabel.gameObject, minWidth: 36f, prefWidth: 36f, prefHeight: 20f);

            // Mute toggle button
            _btnMuteToggle = UiFactory.CreateButton("MuteToggle", col, "Mute Audio", UiIcons.SoundOn, UiTheme.BtnNeutral, UiTheme.TextPrimary, OnMuteToggleClicked, 11, 0f, 26f, null, FontStyle.Bold, 14f);

            _audioPopoverRt.gameObject.SetActive(false);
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

        private void ToggleAudioPopover()
        {
            if (_audioPopoverRt == null) return;
            bool next = !_audioPopoverRt.gameObject.activeSelf;
            _audioPopoverRt.gameObject.SetActive(next);
            if (next)
            {
                EnsureAudioSubscription();
                SyncAudioUi();
                UpdateAudioPopoverPosition();
                _audioPopoverRt.SetAsLastSibling();
            }
        }

        private void CloseAudioPopover()
        {
            if (_audioPopoverRt != null)
            {
                _audioPopoverRt.gameObject.SetActive(false);
            }
        }

        private void UpdateAudioPopoverPosition()
        {
            if (_audioPopoverRt == null) return;
            float extraTop = IsOverdraftBannerVisible ? (UiTheme.OverdraftBannerHeight + 4f) : 0f;
            _audioPopoverRt.anchoredPosition = new Vector2(-14f, -(UiTheme.TopBarTotalHeight + extraTop + 6f));
        }

        private void OnMusicSliderChanged(float value)
        {
            HoteliumAudioManager mgr = HoteliumAudioManager.Instance;
            if (mgr != null)
            {
                mgr.SetMusicVolume(value);
            }

            if (_musicValueLabel != null)
            {
                _musicValueLabel.text = Mathf.RoundToInt(value * 100f) + "%";
            }
        }

        private void OnSfxSliderChanged(float value)
        {
            HoteliumAudioManager mgr = HoteliumAudioManager.Instance;
            if (mgr != null)
            {
                mgr.SetSfxVolume(value);
            }

            if (_sfxValueLabel != null)
            {
                _sfxValueLabel.text = Mathf.RoundToInt(value * 100f) + "%";
            }
        }

        private void OnMuteToggleClicked()
        {
            HoteliumAudioManager mgr = HoteliumAudioManager.Instance;
            if (mgr != null)
            {
                mgr.ToggleMute();
            }

            SyncAudioUi();
        }

        private void SyncAudioUi()
        {
            HoteliumAudioManager mgr = HoteliumAudioManager.Instance;
            bool muted = mgr != null && mgr.Muted;
            float music = mgr != null ? mgr.MusicVolume : 0.7f;
            float sfx = mgr != null ? mgr.SfxVolume : 0.8f;

            if (_btnAudio != null)
            {
                UiFactory.SetButtonStyle(
                    _btnAudio,
                    muted ? UiTheme.DangerBg : UiTheme.BtnNeutral,
                    muted ? UiTheme.Danger : UiTheme.Info,
                    muted ? UiTheme.Danger : UiTheme.BorderSubtle);
                UiFactory.SetButtonIcon(_btnAudio, muted ? UiIcons.SoundOff : UiIcons.SoundOn, muted ? UiTheme.Danger : UiTheme.Info);
            }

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
                    muted ? "Unmute Audio" : "Mute Audio");
                UiFactory.SetButtonIcon(_btnMuteToggle, muted ? UiIcons.SoundOff : UiIcons.SoundOn, muted ? UiTheme.TextPrimary : UiTheme.TextSecondary);
            }
        }

        private static Image CreateActiveUnderline(Transform parent, Color color)
        {
            RectTransform bar = UiFactory.CreateRect("ActiveUnderline", parent);
            bar.anchorMin = new Vector2(0f, 0f);
            bar.anchorMax = new Vector2(1f, 0f);
            bar.pivot = new Vector2(0.5f, 0f);
            bar.offsetMin = new Vector2(6f, 1f);
            bar.offsetMax = new Vector2(-6f, 4f);
            Image img = UiFactory.AddSlicedImage(bar.gameObject, UiSprites.AccentStripe(2), color, false);
            var le = bar.gameObject.AddComponent<LayoutElement>();
            le.ignoreLayout = true;
            bar.gameObject.SetActive(false);
            return img;
        }

        private static Image CreateAlertDot(Transform parent, Color color)
        {
            RectTransform dot = UiFactory.CreateRect("AlertDot", parent);
            dot.anchorMin = new Vector2(1f, 1f);
            dot.anchorMax = new Vector2(1f, 1f);
            dot.pivot = new Vector2(1f, 1f);
            dot.sizeDelta = new Vector2(9f, 9f);
            dot.anchoredPosition = new Vector2(-2f, -2f);
            Image img = UiFactory.AddIconImage(dot.gameObject, UiSprites.Circle, color, false);
            var le = dot.gameObject.AddComponent<LayoutElement>();
            le.ignoreLayout = true;
            dot.gameObject.SetActive(false);
            return img;
        }

        private Text CreateKpiMetric(
            Transform parent,
            string label,
            string initialValue,
            float width,
            out RectTransform container,
            Sprite icon = null,
            Color? iconColor = null)
        {
            container = UiFactory.CreateRow("Kpi_" + label, parent, 6f, TextAnchor.MiddleLeft);
            UiFactory.SetLayout(container.gameObject, minWidth: width, prefWidth: width);

            if (icon != null)
            {
                RectTransform iconBg = UiFactory.CreateRect("IconChip", container);
                UiFactory.AddSlicedImage(iconBg.gameObject, UiSprites.RoundedCard(6), UiTheme.BgCard, false);
                UiFactory.SetLayout(iconBg.gameObject, minWidth: 26f, minHeight: 26f, prefWidth: 26f, prefHeight: 26f);

                RectTransform iconRt = UiFactory.CreateRect("Icon", iconBg);
                UiFactory.Stretch(iconRt, 5f, 5f, 5f, 5f);
                UiFactory.AddIconImage(iconRt.gameObject, icon, iconColor ?? UiTheme.TextSecondary, false);
            }

            RectTransform stack = UiFactory.CreateColumn("Stack", container, 0f);
            UiFactory.SetLayout(stack.gameObject, flexWidth: 1f);

            Text header = UiFactory.CreateLabel("Label", stack, label, UiTheme.FontKpiLabel, UiTheme.TextMuted, TextAnchor.MiddleLeft, FontStyle.Bold);
            UiFactory.SetLayout(header.gameObject, prefHeight: 13f);

            Text value = UiFactory.CreateLabel("Value", stack, initialValue, UiTheme.FontKpiValue, UiTheme.TextPrimary, TextAnchor.MiddleLeft, FontStyle.Bold);
            UiFactory.AddTextShadow(value, 0.45f);
            UiFactory.SetLayout(value.gameObject, prefHeight: 20f);
            return value;
        }

        private void Update()
        {
            // Smooth cash counter interpolation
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

            // Animate floating cash delta popups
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
            UpdateOverlayButton(overlayMode);
            UpdateTabHighlights(activeTab);

            if (game == null || !game.HasActiveGame)
            {
                _hotelNameLabel.text = "No Active Property";
                _hotelMetaLabel.text = "Open Properties to start";
                _cashValue.text = "\u2014";
                _guestsValue.text = "0 guests";
                _staffValue.text = "0 staff";
                UiFactory.SetBadgeText(_prestigeBadge, "0 PP", new Color(0.22f, 0.17f, 0.05f, 0.96f), UiTheme.AccentGold);
                UiFactory.SetBadgeText(_weatherChip, "SUN", UiTheme.BgCard, UiTheme.TextSecondary);
                _occValue.text = "\u2014";
                _adrValue.text = "\u2014";
                _revParValue.text = "\u2014";
                _profitValue.text = "\u2014";
                if (_profitArrowImg != null) _profitArrowImg.gameObject.SetActive(false);
                _roomsValue.text = "\u2014";
                _dayTimeValue.text = "\u2014";
                _overdraftBanner.SetActive(false);
                _overdraftChip.gameObject.SetActive(false);
                _btnAutoPlace.interactable = false;
                _btnExpandGrid.interactable = false;
                _btnNightReport.interactable = false;
                UiFactory.SetButtonStyle(_btnIncidents, UiTheme.BtnNeutral, UiTheme.TextSecondary, UiTheme.BorderSubtle, "Inc: 0");
                _hasCashBaseline = false;
                ClearAlertDots();
                UpdateAudioPopoverPosition();
                return;
            }

            KpiSummaryDto kpi = game.GetKpiSummary();
            FloorGridReadModel grid = game.GetGridView();
            IReadOnlyList<GuestProxyDto> guests = game.GetGuestAgentsView();
            IReadOnlyList<AgentProxyDto> agents = game.GetAgentsView();
            string sym = UiTheme.GetCurrencySymbol(kpi.CurrencyCode);
            _currencySymbol = sym;

            _hotelNameLabel.text = string.IsNullOrEmpty(kpi.HotelName) ? kpi.ExternalCode : kpi.HotelName;
            _hotelMetaLabel.text = string.IsNullOrEmpty(kpi.City) ? game.ActiveProviderName : (kpi.City + " \u00B7 " + game.ActiveProviderName);
            UiFactory.SetBadgeText(_tierBadge, UiTheme.FormatTierShort(kpi.CurrentTier), UiTheme.AccentSoft, UiTheme.AccentGold);
            _starRepValue.text = kpi.StarRating.ToString("0.0") + "/5 (" + kpi.ReputationScore.ToString("0") + ")";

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

            _cashNegative = kpi.CashBalance < 0m || kpi.IsOverdraft;
            _cashValue.color = _cashNegative ? UiTheme.Danger : UiTheme.TextPrimary;
            _overdraftChip.gameObject.SetActive(kpi.IsOverdraft);

            // Live guests & staff badges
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

            _guestsValue.text = activeGuests + (activeGuests == 1 ? " guest" : " guests");
            _staffValue.text = kpi.StaffCount + " staff";

            // Prestige Points & Weather / Weekend / Event chip
            UiFactory.SetBadgeText(_prestigeBadge, kpi.PrestigePoints + " PP", new Color(0.22f, 0.17f, 0.05f, 0.96f), UiTheme.AccentGold);
            string weatherText = UiTheme.FormatWeatherShort(kpi.TodayWeather);
            if (kpi.IsWeekend) weatherText += " WKND";
            if (!string.IsNullOrEmpty(kpi.ActiveCalendarEvent))
            {
                string shortEv = kpi.ActiveCalendarEvent.Length > 7 ? kpi.ActiveCalendarEvent.Substring(0, 7) : kpi.ActiveCalendarEvent;
                weatherText += " " + shortEv;
            }
            bool stormy = kpi.TodayWeather == WeatherCondition.Stormy || kpi.TodayWeather == WeatherCondition.Rainy;
            Color wBg = !string.IsNullOrEmpty(kpi.ActiveCalendarEvent)
                ? UiTheme.PurpleBg
                : (kpi.IsWeekend ? UiTheme.SuccessBg : (stormy ? UiTheme.InfoBg : UiTheme.BgCard));
            Color wFg = !string.IsNullOrEmpty(kpi.ActiveCalendarEvent)
                ? UiTheme.Purple
                : (kpi.IsWeekend ? UiTheme.Success : (stormy ? UiTheme.Info : UiTheme.AccentGold));
            UiFactory.SetBadgeText(_weatherChip, weatherText, wBg, wFg);
            Transform wIconTf = _weatherChip.Find("Icon");
            if (wIconTf != null)
            {
                Image wIcon = wIconTf.GetComponent<Image>();
                if (wIcon != null) wIcon.sprite = UiTheme.GetWeatherIcon(kpi.TodayWeather);
            }

            _occValue.text = kpi.OccupancyPercent.ToString("0.0") + "%";
            _adrValue.text = UiTheme.FormatMoney(kpi.Adr, sym);
            _revParValue.text = UiTheme.FormatMoney(kpi.RevPar, sym);

            _profitValue.text = UiTheme.FormatMoney(kpi.TodayOperatingProfit, sym, includePlus: true);
            Color profitColor = kpi.TodayOperatingProfit > 0m
                ? UiTheme.Success
                : (kpi.TodayOperatingProfit < 0m ? UiTheme.Danger : UiTheme.TextPrimary);
            _profitValue.color = profitColor;
            if (_profitArrowImg != null)
            {
                _profitArrowImg.gameObject.SetActive(kpi.TodayOperatingProfit != 0m);
                _profitArrowImg.sprite = kpi.TodayOperatingProfit > 0m ? UiIcons.ArrowUp : UiIcons.ArrowDown;
                _profitArrowImg.color = profitColor;
            }

            // Incidents alert button (glows coral when active)
            int incCount = kpi.ActiveIncidentCount;
            if (incCount > 0)
            {
                UiFactory.SetButtonStyle(_btnIncidents, UiTheme.DangerBtn, UiTheme.TextPrimary, UiTheme.Danger, "Inc: " + incCount + "!");
                UiFactory.SetButtonIcon(_btnIncidents, UiIcons.AlertBell, UiTheme.TextPrimary);
            }
            else
            {
                UiFactory.SetButtonStyle(_btnIncidents, UiTheme.BtnNeutral, UiTheme.TextSecondary, UiTheme.BorderSubtle, "Inc: 0");
                UiFactory.SetButtonIcon(_btnIncidents, UiIcons.AlertBell, UiTheme.TextSecondary);
            }

            _btnNightReport.interactable = true;

            _roomsValue.text = kpi.BookableRoomCount + "/" + kpi.TotalImportedUnits;
            _dayTimeValue.text = "Day " + kpi.DayNumber + " \u00B7 " + kpi.FormattedTime;

            UpdateSpeedButtons(kpi.SimulationSpeed);
            UpdateAlertDots(kpi, grid, agents);

            _btnAutoPlace.interactable = !kpi.IsBankrupt;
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

            if (kpi.IsOverdraft && !kpi.IsBankrupt)
            {
                _overdraftBanner.SetActive(true);
                _overdraftBannerText.text = "OVERDRAFT WARNING (" + UiTheme.FormatMoney(kpi.CashBalance, sym) + ") \u2014 " +
                                            kpi.OverdraftDaysRemaining + " day(s) before bankruptcy. Check Loans [F3], Pricing [F2], or Staff [F4].";
            }
            else
            {
                _overdraftBanner.SetActive(false);
            }

            UpdateAudioPopoverPosition();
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

            RectTransform row = UiFactory.CreateRow("CashDelta", _cashContainer, 4f, TextAnchor.MiddleRight);
            var le = row.gameObject.AddComponent<LayoutElement>();
            le.ignoreLayout = true;

            row.anchorMin = new Vector2(1f, 0f);
            row.anchorMax = new Vector2(1f, 0f);
            row.pivot = new Vector2(1f, 1f);
            row.sizeDelta = new Vector2(132f, 18f);
            float stagger = _floatingDeltas.Count * 15f;
            float startY = -4f - stagger;
            row.anchoredPosition = new Vector2(0f, startY);

            RectTransform arrowRt = UiFactory.CreateRect("Arrow", row);
            Image arrowImg = UiFactory.AddIconImage(arrowRt.gameObject, delta > 0m ? UiIcons.ArrowUp : UiIcons.ArrowDown, col, false);
            UiFactory.SetLayout(arrowRt.gameObject, minWidth: 10f, minHeight: 10f, prefWidth: 10f, prefHeight: 10f);

            Text lbl = UiFactory.CreateLabel("Txt", row, text, 13, col, TextAnchor.MiddleRight, FontStyle.Bold);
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

        private void UpdateAlertDots(KpiSummaryDto kpi, FloorGridReadModel grid, IReadOnlyList<AgentProxyDto> agents)
        {
            bool lowMorale = false;
            if (agents != null)
            {
                for (int i = 0; i < agents.Count; i++)
                {
                    if (agents[i].LowMoraleWarning || (agents[i].State != EmployeeState.Resigned && agents[i].Morale < 30f))
                    {
                        lowMorale = true;
                        break;
                    }
                }
            }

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

            SetDot(0, kpi.IsOverdraft, UiTheme.Danger);                                          // Finance
            SetDot(1, kpi.TurnedAwayToday > 0, UiTheme.Warning);                                 // Market
            SetDot(2, kpi.IsOverdraft, UiTheme.Warning);                                         // Loans
            SetDot(3, lowMorale || brokenRoom, lowMorale ? UiTheme.Danger : UiTheme.Warning);    // Staff
            SetDot(4, false, UiTheme.Info);                                                      // Reviews
            SetDot(5, false, UiTheme.Purple);                                                    // Progression

            if (_overlayAlertDot != null)
            {
                _overlayAlertDot.color = UiTheme.Danger;
                _overlayAlertDot.gameObject.SetActive(brokenRoom);
            }
        }

        private void ClearAlertDots()
        {
            for (int i = 0; i < _tabAlertDots.Length; i++)
            {
                if (_tabAlertDots[i] != null) _tabAlertDots[i].gameObject.SetActive(false);
            }

            if (_overlayAlertDot != null) _overlayAlertDot.gameObject.SetActive(false);
        }

        private void SetDot(int index, bool visible, Color color)
        {
            if (index < 0 || index >= _tabAlertDots.Length || _tabAlertDots[index] == null) return;
            _tabAlertDots[index].color = color;
            _tabAlertDots[index].gameObject.SetActive(visible);
        }

        private void UpdateSpeedButtons(SimulationSpeed active)
        {
            HighlightSpeed(_btnPause, active == SimulationSpeed.Paused, UiTheme.WarningBtn, UiTheme.Warning);
            HighlightSpeed(_btn1x, active == SimulationSpeed.Normal1x, UiTheme.AccentActive, UiTheme.BorderAccent);
            HighlightSpeed(_btn2x, active == SimulationSpeed.Fast2x, UiTheme.AccentActive, UiTheme.BorderAccent);
            HighlightSpeed(_btn4x, active == SimulationSpeed.VeryFast4x, UiTheme.AccentActive, UiTheme.BorderAccent);
        }

        private static void HighlightSpeed(Button btn, bool active, Color activeBg, Color activeBorder)
        {
            if (active)
            {
                UiFactory.SetButtonStyle(btn, activeBg, UiTheme.TextPrimary, activeBorder);
            }
            else
            {
                UiFactory.SetButtonStyle(btn, UiTheme.BtnNeutral, UiTheme.TextSecondary, UiTheme.BorderSubtle);
            }
        }

        private void UpdateTabHighlights(ManagementTab activeTab)
        {
            ManagementTab[] tabs =
            {
                ManagementTab.Finance,
                ManagementTab.Market,
                ManagementTab.Loans,
                ManagementTab.Staff,
                ManagementTab.Reviews,
                ManagementTab.Progression
            };

            for (int i = 0; i < _tabButtons.Length && i < tabs.Length; i++)
            {
                bool active = activeTab == tabs[i];
                UiFactory.SetButtonStyle(
                    _tabButtons[i],
                    active ? UiTheme.AccentActive : UiTheme.BtnNeutral,
                    active ? UiTheme.TextPrimary : UiTheme.TextSecondary,
                    active ? UiTheme.BorderAccent : UiTheme.BorderSubtle);
                if (i < _tabUnderlines.Length && _tabUnderlines[i] != null)
                {
                    _tabUnderlines[i].gameObject.SetActive(active);
                }
            }
        }

        private void UpdateOverlayButton(OverlayMode mode)
        {
            string label;
            switch (mode)
            {
                case OverlayMode.Connectivity: label = "Overlay: Conn"; break;
                case OverlayMode.RoomCondition: label = "Overlay: Cond"; break;
                case OverlayMode.Occupancy: label = "Overlay: Occ"; break;
                case OverlayMode.Maintenance: label = "Overlay: Maint"; break;
                case OverlayMode.Quality: label = "Overlay: Qual"; break;
                default: label = "Overlay: None"; break;
            }

            bool active = mode != OverlayMode.None;
            UiFactory.SetButtonStyle(
                _btnOverlay,
                active ? UiTheme.AccentSoft : UiTheme.BtnNeutral,
                active ? UiTheme.Info : UiTheme.TextPrimary,
                active ? UiTheme.BorderAccent : UiTheme.BorderSubtle,
                label);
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

        private void OnCycleOverlayClicked()
        {
            _root.CycleOverlayMode();
        }

        private void OnIncidentButtonClicked()
        {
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

        private void RotateCamera(int dir)
        {
            IsometricCameraController cam = _root.CameraController;
            if (cam != null)
            {
                cam.SnapRotate45(dir);
            }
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
