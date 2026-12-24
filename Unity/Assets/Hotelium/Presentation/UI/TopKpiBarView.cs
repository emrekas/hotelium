using System;
using Hotelium.Application.Common;
using Hotelium.Application.Queries;
using Hotelium.Presentation.Camera;
using Hotelium.Presentation.World;
using Hotelium.Simulation.Clock;
using UnityEngine;
using UnityEngine.UI;

namespace Hotelium.Presentation.UI
{
    /// <summary>
    /// Always-visible top KPI & speed bar plus management tab strip and overdraft banner.
    /// Reads exclusively from <see cref="KpiSummaryDto"/> and <see cref="FloorGridReadModel"/>.
    /// </summary>
    public sealed class TopKpiBarView : MonoBehaviour
    {
        private HoteliumUiRoot _root;

        private Text _hotelNameLabel;
        private Text _hotelMetaLabel;
        private RectTransform _tierBadge;
        private Text _starRepValue;

        private Text _cashValue;
        private RectTransform _overdraftChip;
        private Text _occValue;
        private Text _adrValue;
        private Text _revParValue;
        private Text _profitValue;
        private Text _roomsValue;
        private Text _dayTimeValue;

        private Button _btnPause;
        private Button _btn1x;
        private Button _btn2x;
        private Button _btn4x;

        private Button[] _tabButtons = Array.Empty<Button>();
        private Button _btnAutoPlace;
        private Button _btnExpandGrid;
        private Button _btnOverlay;
        private Button _btnProperties;
        private Button _btnSaves;

        private GameObject _overdraftBanner;
        private Text _overdraftBannerText;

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
            RectTransform mainPanel = UiFactory.CreatePanel("MainRow", barRoot, UiTheme.BgPanelSolid, UiTheme.BorderSubtle, 1f);
            mainPanel.anchorMin = new Vector2(0f, 1f);
            mainPanel.anchorMax = new Vector2(1f, 1f);
            mainPanel.pivot = new Vector2(0.5f, 1f);
            mainPanel.sizeDelta = new Vector2(0f, UiTheme.TopBarMainHeight);
            mainPanel.anchoredPosition = Vector2.zero;

            RectTransform mainFill = UiFactory.GetPanelFill(mainPanel);
            var mainHlg = mainFill.gameObject.AddComponent<HorizontalLayoutGroup>();
            mainHlg.padding = new RectOffset(14, 14, 4, 4);
            mainHlg.spacing = 12f;
            mainHlg.childAlignment = TextAnchor.MiddleLeft;
            mainHlg.childControlWidth = true;
            mainHlg.childControlHeight = true;
            mainHlg.childForceExpandWidth = false;
            mainHlg.childForceExpandHeight = true;

            // Hotel Identity block
            RectTransform idBlock = UiFactory.CreateColumn("HotelIdentity", mainFill, 1f);
            UiFactory.SetLayout(idBlock.gameObject, minWidth: 230f, prefWidth: 265f);

            RectTransform idTopRow = UiFactory.CreateRow("Top", idBlock, 6f);
            _hotelNameLabel = UiFactory.CreateLabel("HotelName", idTopRow, "Hotelium", UiTheme.FontSubtitle, UiTheme.TextPrimary, TextAnchor.MiddleLeft, FontStyle.Bold);
            UiFactory.SetLayout(_hotelNameLabel.gameObject, flexWidth: 1f, prefHeight: 20f);
            _tierBadge = UiFactory.CreateBadge("TierBadge", idTopRow, "T1", UiTheme.AccentSoft, UiTheme.Info, 10, 18f);

            RectTransform idBotRow = UiFactory.CreateRow("Bot", idBlock, 8f);
            _hotelMetaLabel = UiFactory.CreateLabel("Meta", idBotRow, "LocalDemo", UiTheme.FontCaption, UiTheme.TextMuted);
            UiFactory.SetLayout(_hotelMetaLabel.gameObject, flexWidth: 1f, prefHeight: 16f);
            _starRepValue = UiFactory.CreateLabel("StarRep", idBotRow, "\u2605 3.0 (50)", UiTheme.FontCaption, UiTheme.Warning, TextAnchor.MiddleRight, FontStyle.Bold);
            UiFactory.SetLayout(_starRepValue.gameObject, minWidth: 80f, prefHeight: 16f);

            UiFactory.CreateDivider(mainFill, UiTheme.BorderSubtle, 1f, false);

            // KPI Metric Blocks
            _cashValue = CreateKpiMetric(mainFill, "CASH", "\u20AC0", 145f, out RectTransform cashParent);
            _overdraftChip = UiFactory.CreateBadge("OverdraftChip", cashParent, "OVERDRAFT", UiTheme.DangerBg, UiTheme.Danger, 9, 14f);
            _overdraftChip.gameObject.SetActive(false);

            _occValue = CreateKpiMetric(mainFill, "OCCUPANCY", "0.0%", 88f, out _);
            _adrValue = CreateKpiMetric(mainFill, "ADR", "\u20AC0", 80f, out _);
            _revParValue = CreateKpiMetric(mainFill, "REVPAR", "\u20AC0", 80f, out _);
            _profitValue = CreateKpiMetric(mainFill, "TODAY P&L", "\u20AC0", 98f, out _);
            _roomsValue = CreateKpiMetric(mainFill, "ROOMS", "0/0", 72f, out _);
            _dayTimeValue = CreateKpiMetric(mainFill, "DAY / TIME", "D1 07:00", 118f, out _);

            // Spacer
            RectTransform spacer = UiFactory.CreateRect("Spacer", mainFill);
            UiFactory.SetLayout(spacer.gameObject, flexWidth: 1f);

            UiFactory.CreateDivider(mainFill, UiTheme.BorderSubtle, 1f, false);

            // Speed controls
            RectTransform speedRow = UiFactory.CreateRow("SpeedControls", mainFill, 4f, TextAnchor.MiddleRight);
            UiFactory.SetLayout(speedRow.gameObject, minWidth: 238f, prefWidth: 238f);

            _btnPause = UiFactory.CreateButton("SpeedPause", speedRow, "Pause", UiTheme.BtnNeutral, UiTheme.TextPrimary, () => SetSpeed(SimulationSpeed.Paused), 11, 58f, 30f);
            _btn1x = UiFactory.CreateButton("Speed1x", speedRow, "1x", UiTheme.BtnNeutral, UiTheme.TextPrimary, () => SetSpeed(SimulationSpeed.Normal1x), 11, 46f, 30f);
            _btn2x = UiFactory.CreateButton("Speed2x", speedRow, "2x", UiTheme.BtnNeutral, UiTheme.TextPrimary, () => SetSpeed(SimulationSpeed.Fast2x), 11, 46f, 30f);
            _btn4x = UiFactory.CreateButton("Speed4x", speedRow, "4x", UiTheme.BtnNeutral, UiTheme.TextPrimary, () => SetSpeed(SimulationSpeed.VeryFast4x), 11, 46f, 30f);

            // Sub toolbar row (34px)
            RectTransform subPanel = UiFactory.CreatePanel("SubRow", barRoot, UiTheme.BgPanelHeader, UiTheme.BorderSubtle, 1f);
            subPanel.anchorMin = new Vector2(0f, 1f);
            subPanel.anchorMax = new Vector2(1f, 1f);
            subPanel.pivot = new Vector2(0.5f, 1f);
            subPanel.sizeDelta = new Vector2(0f, UiTheme.TopBarSubHeight);
            subPanel.anchoredPosition = new Vector2(0f, -UiTheme.TopBarMainHeight + 1f);

            RectTransform subFill = UiFactory.GetPanelFill(subPanel);
            var subHlg = subFill.gameObject.AddComponent<HorizontalLayoutGroup>();
            subHlg.padding = new RectOffset(14, 14, 3, 3);
            subHlg.spacing = 6f;
            subHlg.childAlignment = TextAnchor.MiddleLeft;
            subHlg.childControlWidth = true;
            subHlg.childControlHeight = true;
            subHlg.childForceExpandWidth = false;
            subHlg.childForceExpandHeight = true;

            // Drawer tabs (F1-F6)
            var tabDefs = new[]
            {
                new { Tab = ManagementTab.Finance, Label = "Finance [F1]" },
                new { Tab = ManagementTab.Market, Label = "Market [F2]" },
                new { Tab = ManagementTab.Loans, Label = "Loans [F3]" },
                new { Tab = ManagementTab.Staff, Label = "Staff [F4]" },
                new { Tab = ManagementTab.Reviews, Label = "Reviews [F5]" },
                new { Tab = ManagementTab.Progression, Label = "Tiers [F6]" }
            };

            _tabButtons = new Button[tabDefs.Length];
            for (int i = 0; i < tabDefs.Length; i++)
            {
                ManagementTab tab = tabDefs[i].Tab;
                _tabButtons[i] = UiFactory.CreateButton(
                    "Tab_" + tab,
                    subFill,
                    tabDefs[i].Label,
                    UiTheme.BtnNeutral,
                    UiTheme.TextSecondary,
                    () => _root.ToggleManagementTab(tab),
                    11,
                    98f,
                    26f);
            }

            RectTransform subSpacer = UiFactory.CreateRect("Spacer", subFill);
            UiFactory.SetLayout(subSpacer.gameObject, flexWidth: 1f);

            // Quick utility buttons
            _btnAutoPlace = UiFactory.CreateButton("AutoPlace", subFill, "Auto-Place", UiTheme.AccentSoft, UiTheme.TextPrimary, OnAutoPlaceClicked, 11, 88f, 26f, UiTheme.BorderAccent);
            _btnExpandGrid = UiFactory.CreateButton("ExpandGrid", subFill, "Expand Grid", UiTheme.BtnNeutral, UiTheme.TextPrimary, OnExpandGridClicked, 11, 116f, 26f);
            _btnOverlay = UiFactory.CreateButton("OverlayCycle", subFill, "Overlay: None", UiTheme.BtnNeutral, UiTheme.TextPrimary, OnCycleOverlayClicked, 11, 132f, 26f);

            UiFactory.CreateDivider(subFill, UiTheme.BorderSubtle, 1f, false);

            UiFactory.CreateButton("CamQ", subFill, "Q", UiTheme.BtnNeutral, UiTheme.TextSecondary, () => RotateCamera(-1), 11, 28f, 26f);
            UiFactory.CreateButton("CamE", subFill, "E", UiTheme.BtnNeutral, UiTheme.TextSecondary, () => RotateCamera(1), 11, 28f, 26f);
            UiFactory.CreateButton("CamReset", subFill, "Cam", UiTheme.BtnNeutral, UiTheme.TextSecondary, OnResetCameraClicked, 11, 46f, 26f);

            UiFactory.CreateDivider(subFill, UiTheme.BorderSubtle, 1f, false);

            _btnProperties = UiFactory.CreateButton("Properties", subFill, "Properties", UiTheme.BtnNeutral, UiTheme.TextPrimary, () => _root.OpenPropertyBrowser(), 11, 82f, 26f);
            _btnSaves = UiFactory.CreateButton("Saves", subFill, "Saves", UiTheme.BtnNeutral, UiTheme.TextPrimary, () => _root.OpenSaveLoadModal(), 11, 64f, 26f);

            // Slim Overdraft Warning Banner just below sub row
            RectTransform bannerPanel = UiFactory.CreatePanel("OverdraftBanner", barRoot, UiTheme.DangerBg, UiTheme.Danger, 1f);
            bannerPanel.anchorMin = new Vector2(0f, 1f);
            bannerPanel.anchorMax = new Vector2(1f, 1f);
            bannerPanel.pivot = new Vector2(0.5f, 1f);
            bannerPanel.sizeDelta = new Vector2(0f, UiTheme.OverdraftBannerHeight);
            bannerPanel.anchoredPosition = new Vector2(0f, -UiTheme.TopBarTotalHeight - 2f);
            _overdraftBanner = bannerPanel.gameObject;

            RectTransform bannerFill = UiFactory.GetPanelFill(bannerPanel);
            _overdraftBannerText = UiFactory.CreateLabel("Text", bannerFill, string.Empty, UiTheme.FontSmall, UiTheme.Warning, TextAnchor.MiddleCenter, FontStyle.Bold);
            UiFactory.Stretch(_overdraftBannerText.rectTransform, 12f, 0f, 12f, 0f);
            _overdraftBanner.SetActive(false);
        }

        private Text CreateKpiMetric(Transform parent, string label, string initialValue, float width, out RectTransform container)
        {
            container = UiFactory.CreateColumn("Kpi_" + label, parent, 0f);
            UiFactory.SetLayout(container.gameObject, minWidth: width, prefWidth: width);

            Text header = UiFactory.CreateLabel("Label", container, label, UiTheme.FontKpiLabel, UiTheme.TextMuted, TextAnchor.MiddleLeft, FontStyle.Bold);
            UiFactory.SetLayout(header.gameObject, prefHeight: 13f);

            Text value = UiFactory.CreateLabel("Value", container, initialValue, UiTheme.FontKpiValue, UiTheme.TextPrimary, TextAnchor.MiddleLeft, FontStyle.Bold);
            UiFactory.SetLayout(value.gameObject, prefHeight: 20f);
            return value;
        }

        public void Refresh(IGameApplicationService game, ManagementTab activeTab, OverlayMode overlayMode)
        {
            UpdateOverlayButton(overlayMode);
            UpdateTabHighlights(activeTab);

            if (game == null || !game.HasActiveGame)
            {
                _hotelNameLabel.text = "No Active Property";
                _hotelMetaLabel.text = "Open Properties to start";
                _cashValue.text = "\u2014";
                _occValue.text = "\u2014";
                _adrValue.text = "\u2014";
                _revParValue.text = "\u2014";
                _profitValue.text = "\u2014";
                _roomsValue.text = "\u2014";
                _dayTimeValue.text = "\u2014";
                _overdraftBanner.SetActive(false);
                _overdraftChip.gameObject.SetActive(false);
                _btnAutoPlace.interactable = false;
                _btnExpandGrid.interactable = false;
                return;
            }

            KpiSummaryDto kpi = game.GetKpiSummary();
            FloorGridReadModel grid = game.GetGridView();
            string sym = UiTheme.GetCurrencySymbol(kpi.CurrencyCode);

            _hotelNameLabel.text = string.IsNullOrEmpty(kpi.HotelName) ? kpi.ExternalCode : kpi.HotelName;
            _hotelMetaLabel.text = (string.IsNullOrEmpty(kpi.City) ? game.ActiveProviderName : (kpi.City + " \u00B7 " + game.ActiveProviderName));
            UiFactory.SetBadgeText(_tierBadge, UiTheme.FormatTierShort(kpi.CurrentTier), UiTheme.AccentSoft, UiTheme.Info);
            _starRepValue.text = UiTheme.FormatStars(kpi.StarRating) + " (" + kpi.ReputationScore.ToString("0") + ")";

            bool cashNeg = kpi.CashBalance < 0m || kpi.IsOverdraft;
            _cashValue.text = UiTheme.FormatMoney(kpi.CashBalance, sym);
            _cashValue.color = cashNeg ? UiTheme.Danger : UiTheme.TextPrimary;
            _overdraftChip.gameObject.SetActive(kpi.IsOverdraft);

            _occValue.text = kpi.OccupancyPercent.ToString("0.0") + "%";
            _adrValue.text = UiTheme.FormatMoney(kpi.Adr, sym);
            _revParValue.text = UiTheme.FormatMoney(kpi.RevPar, sym);

            _profitValue.text = UiTheme.FormatMoney(kpi.TodayOperatingProfit, sym, includePlus: true);
            _profitValue.color = kpi.TodayOperatingProfit > 0m
                ? UiTheme.Success
                : (kpi.TodayOperatingProfit < 0m ? UiTheme.Danger : UiTheme.TextPrimary);

            _roomsValue.text = kpi.BookableRoomCount + "/" + kpi.TotalImportedUnits;
            _dayTimeValue.text = "Day " + kpi.DayNumber + " \u00B7 " + kpi.FormattedTime;

            UpdateSpeedButtons(kpi.SimulationSpeed);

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
