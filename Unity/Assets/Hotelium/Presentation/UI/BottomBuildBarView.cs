using System;
using System.Collections.Generic;
using Hotelium.Application.Common;
using Hotelium.Application.Queries;
using Hotelium.Domain.Building;
using Hotelium.Domain.Common;
using Hotelium.Presentation.Bootstrap;
using Hotelium.Presentation.Build;
using UnityEngine;
using UnityEngine.UI;

namespace Hotelium.Presentation.UI
{
    /// <summary>
    /// Sleek centered floating bottom dock (58px tall, 12px margin from bottom) with
    /// icon+label category buttons (Build, Finance [F1], Market [F2], Loans [F3], Staff [F4],
    /// Reviews [F5], Goals [F6]), active gold/blue bottom pill indicators, alert dots,
    /// and a collapsible floating Build Tray directly above the dock.
    /// </summary>
    public sealed class BottomBuildBarView : MonoBehaviour
    {
        private HoteliumUiRoot _root;

        // Floating Dock buttons
        private Button _btnBuildToggle;
        private Image _buildIndicator;
        private Image _buildActiveDot;
        private Button[] _tabButtons = Array.Empty<Button>();
        private Image[] _tabIndicators = Array.Empty<Image>();
        private Image[] _tabAlertDots = Array.Empty<Image>();
        private Color[] _tabAccentColors;
        private Color[] _tabBgColors;
        private readonly ManagementTab[] _dockTabs =
        {
            ManagementTab.Finance,
            ManagementTab.Market,
            ManagementTab.Loans,
            ManagementTab.Staff,
            ManagementTab.Reviews,
            ManagementTab.Progression
        };

        // Collapsible Floating Build Tray
        private GameObject _buildTrayGo;
        private Text _ghostReadoutLabel;
        private Button _btnSelect;
        private Button _btnCorridor;
        private Button _btnReception;
        private Button _btnHousekeeping;
        private Button _btnStaffRoom;
        private Button _btnDemolish;
        private Button _btnRotate;
        private Button _btnDoor;
        private Button _btnUndo;
        private Button _btnRedo;
        private Button _btnBlueprints;

        // Blueprints popup
        private RectTransform _blueprintsPopupRt;
        private RectTransform _blueprintsContent;
        private string _lastBlueprintsSig = string.Empty;

        // Dynamic guest room types
        private Transform _roomTypesContainer;
        private readonly List<RoomTypeButtonEntry> _roomTypeButtons = new List<RoomTypeButtonEntry>();
        private string _lastRoomTypesSignature = string.Empty;

        private bool _buildTrayOpen;

        public event Action<bool> OnBuildTrayChanged;

        public bool IsBuildTrayOpen { get { return _buildTrayOpen; } }
        public bool IsBlueprintsOpen { get { return _blueprintsPopupRt != null && _blueprintsPopupRt.gameObject.activeSelf; } }

        private sealed class RoomTypeButtonEntry
        {
            public RoomTypeId Id;
            public bool IsUnlocked;
            public Button Button;
        }

        public void Initialize(HoteliumUiRoot root, RectTransform parent)
        {
            _root = root;

            BuildFloatingDock(parent);
            BuildFloatingBuildTray(parent);
            BuildBlueprintsPopup(parent);
        }

        private void BuildFloatingDock(RectTransform parent)
        {
            RectTransform dock = UiFactory.CreatePanel("BottomFloatingDock", parent, UiTheme.BgPanelDark, UiTheme.BorderAccent, 1.5f, true, 16, true);
            dock.anchorMin = new Vector2(0.5f, 0f);
            dock.anchorMax = new Vector2(0.5f, 0f);
            dock.pivot = new Vector2(0.5f, 0f);
            dock.anchoredPosition = new Vector2(0f, UiTheme.BottomMargin);
            dock.sizeDelta = new Vector2(680f, UiTheme.BottomDockHeight);

            var dockCsf = dock.gameObject.AddComponent<ContentSizeFitter>();
            dockCsf.horizontalFit = ContentSizeFitter.FitMode.PreferredSize;
            dockCsf.verticalFit = ContentSizeFitter.FitMode.Unconstrained;

            var outerVlg = dock.gameObject.AddComponent<HorizontalLayoutGroup>();
            outerVlg.padding = new RectOffset(2, 2, 2, 2);
            outerVlg.childControlWidth = true;
            outerVlg.childControlHeight = true;
            outerVlg.childForceExpandWidth = false;
            outerVlg.childForceExpandHeight = true;

            RectTransform fill = UiFactory.GetPanelFill(dock);
            var hlg = fill.gameObject.AddComponent<HorizontalLayoutGroup>();
            hlg.padding = new RectOffset(8, 8, 5, 5);
            hlg.spacing = 6f;
            hlg.childAlignment = TextAnchor.MiddleCenter;
            hlg.childControlWidth = true;
            hlg.childControlHeight = true;
            hlg.childForceExpandWidth = false;
            hlg.childForceExpandHeight = true;

            // Subtle gold top trim bar along top edge of dock fill
            RectTransform topTrim = UiFactory.CreateRect("GoldTopTrim", fill);
            var trimLe = topTrim.gameObject.AddComponent<LayoutElement>();
            trimLe.ignoreLayout = true;
            topTrim.anchorMin = new Vector2(0f, 1f);
            topTrim.anchorMax = new Vector2(1f, 1f);
            topTrim.pivot = new Vector2(0.5f, 1f);
            topTrim.offsetMin = new Vector2(14f, -2f);
            topTrim.offsetMax = new Vector2(-14f, 0f);
            UiFactory.AddImage(topTrim.gameObject, new Color(UiTheme.AccentGold.r, UiTheme.AccentGold.g, UiTheme.AccentGold.b, 0.55f), false);

            // Build Drawer Toggle (chunky vertical tile)
            _btnBuildToggle = CreateDockButton(
                fill,
                "Dock_Build",
                "Build",
                "B",
                UiIcons.Building,
                UiTheme.CatBuild,
                UiTheme.CatBuildBg,
                "Construct rooms, corridors & blueprints",
                ToggleBuildTray,
                78f,
                out _buildIndicator,
                out _buildActiveDot);

            UiFactory.CreateDivider(fill, UiTheme.BorderStrong, 1f, false);

            var labels = new[] { "Finance", "Market", "Loans", "Staff", "Reviews", "Goals" };
            var keys = new[] { "F1", "F2", "F3", "F4", "F5", "F6" };
            var tooltips = new[]
            {
                "Income statement, cash flow & daily P&L",
                "Room rates, OTA channels & marketing",
                "Credit lines, debt & repayments",
                "Hiring, shifts, breaks & staff policies",
                "Guest feedback, complaints & ratings",
                "Hotel tiers, prestige & milestones"
            };
            var icons = new[]
            {
                UiIcons.Chart,
                UiIcons.Megaphone,
                UiIcons.Bank,
                UiIcons.Staff,
                UiIcons.Reviews,
                UiIcons.Trophy
            };
            _tabAccentColors = new[]
            {
                UiTheme.CatFinance,
                UiTheme.CatMarket,
                UiTheme.CatLoans,
                UiTheme.CatStaff,
                UiTheme.CatReviews,
                UiTheme.CatGoals
            };
            _tabBgColors = new[]
            {
                UiTheme.CatFinanceBg,
                UiTheme.CatMarketBg,
                UiTheme.CatLoansBg,
                UiTheme.CatStaffBg,
                UiTheme.CatReviewsBg,
                UiTheme.CatGoalsBg
            };

            _tabButtons = new Button[_dockTabs.Length];
            _tabIndicators = new Image[_dockTabs.Length];
            _tabAlertDots = new Image[_dockTabs.Length];

            for (int i = 0; i < _dockTabs.Length; i++)
            {
                ManagementTab tab = _dockTabs[i];
                _tabButtons[i] = CreateDockButton(
                    fill,
                    "Dock_" + tab,
                    labels[i],
                    keys[i],
                    icons[i],
                    _tabAccentColors[i],
                    _tabBgColors[i],
                    tooltips[i],
                    () =>
                    {
                        CloseBuildTray();
                        _root.ToggleManagementTab(tab);
                    },
                    78f,
                    out _tabIndicators[i],
                    out _tabAlertDots[i]);
            }
        }

        private static Button CreateDockButton(
            Transform parent,
            string name,
            string label,
            string keyHint,
            Sprite icon,
            Color categoryColor,
            Color categoryBg,
            string tooltipBody,
            UnityEngine.Events.UnityAction onClick,
            float width,
            out Image bottomPill,
            out Image alertDot)
        {
            RectTransform outer = UiFactory.CreateRect(name, parent);
            Image borderImg = UiFactory.AddSlicedImage(outer.gameObject, UiSprites.RoundedOutline(10, 2), new Color(categoryColor.r, categoryColor.g, categoryColor.b, 0.45f), true);
            UiFactory.SetLayout(outer.gameObject, minWidth: width, prefWidth: width, minHeight: 58f, prefHeight: 58f);

            RectTransform fill = UiFactory.CreateRect("Fill", outer);
            UiFactory.Stretch(fill, 1.5f, 1.5f, 1.5f, 1.5f);
            Image fillImg = UiFactory.AddSlicedImage(fill.gameObject, UiSprites.RoundedButton(9), categoryBg, true);

            Button btn = outer.gameObject.AddComponent<Button>();
            btn.targetGraphic = fillImg;
            btn.transition = Selectable.Transition.ColorTint;
            btn.colors = new ColorBlock
            {
                normalColor = Color.white,
                highlightedColor = new Color(1.18f, 1.18f, 1.18f, 1f),
                pressedColor = new Color(0.84f, 0.84f, 0.84f, 1f),
                selectedColor = Color.white,
                disabledColor = new Color(0.55f, 0.55f, 0.55f, 0.7f),
                colorMultiplier = 1f,
                fadeDuration = 0.08f
            };
            btn.onClick.AddListener(onClick);
            outer.gameObject.AddComponent<UiButtonJuice>();

            // Centered top icon medallion (28x28px rounded squircle)
            RectTransform medallion = UiFactory.CreateRect("Medallion", fill);
            medallion.anchorMin = new Vector2(0.5f, 1f);
            medallion.anchorMax = new Vector2(0.5f, 1f);
            medallion.pivot = new Vector2(0.5f, 1f);
            medallion.sizeDelta = new Vector2(28f, 28f);
            medallion.anchoredPosition = new Vector2(0f, -6f);
            UiFactory.AddSlicedImage(medallion.gameObject, UiSprites.RoundedCard(7), new Color(categoryColor.r, categoryColor.g, categoryColor.b, 0.22f), false);

            RectTransform iconRt = UiFactory.CreateRect("Icon", medallion);
            UiFactory.Stretch(iconRt, 5f, 5f, 5f, 5f);
            UiFactory.AddIconImage(iconRt.gameObject, icon, categoryColor, false);

            // Short crisp label anchored below medallion
            Text lbl = UiFactory.CreateLabel("Label", fill, label, 10, UiTheme.TextPrimary, TextAnchor.MiddleCenter, FontStyle.Bold);
            lbl.verticalOverflow = VerticalWrapMode.Overflow;
            RectTransform lblRt = lbl.rectTransform;
            lblRt.anchorMin = new Vector2(0f, 0f);
            lblRt.anchorMax = new Vector2(1f, 0f);
            lblRt.pivot = new Vector2(0.5f, 0f);
            lblRt.sizeDelta = new Vector2(-4f, 16f);
            lblRt.anchoredPosition = new Vector2(0f, 6f);

            // Mini keycap pill top-left
            if (!string.IsNullOrEmpty(keyHint))
            {
                RectTransform keyCap = UiFactory.CreatePanel("KeyCap", fill, UiTheme.BgPanelSolid, UiTheme.BorderSubtle, 1f, false, 4, false);
                keyCap.anchorMin = new Vector2(0f, 1f);
                keyCap.anchorMax = new Vector2(0f, 1f);
                keyCap.pivot = new Vector2(0f, 1f);
                keyCap.sizeDelta = new Vector2(keyHint.Length > 1 ? 20f : 14f, 13f);
                keyCap.anchoredPosition = new Vector2(3f, -3f);

                Text keyLbl = UiFactory.CreateLabel("KeyHint", UiFactory.GetPanelFill(keyCap), keyHint, 8, UiTheme.TextSecondary, TextAnchor.MiddleCenter, FontStyle.Bold);
                keyLbl.verticalOverflow = VerticalWrapMode.Overflow;
                UiFactory.Stretch(keyLbl.rectTransform);
            }

            // Active gold indicator bar on bottom edge
            RectTransform pill = UiFactory.CreateRect("ActivePill", fill);
            pill.anchorMin = new Vector2(0.5f, 0f);
            pill.anchorMax = new Vector2(0.5f, 0f);
            pill.pivot = new Vector2(0.5f, 0f);
            pill.sizeDelta = new Vector2(42f, 3f);
            pill.anchoredPosition = new Vector2(0f, 2f);
            bottomPill = UiFactory.AddSlicedImage(pill.gameObject, UiSprites.Pill(2), UiTheme.AccentGold, false);
            pill.gameObject.SetActive(false);

            // Alert dot top-right
            RectTransform dot = UiFactory.CreateRect("AlertDot", fill);
            dot.anchorMin = new Vector2(1f, 1f);
            dot.anchorMax = new Vector2(1f, 1f);
            dot.pivot = new Vector2(1f, 1f);
            dot.sizeDelta = new Vector2(9f, 9f);
            dot.anchoredPosition = new Vector2(-4f, -4f);
            alertDot = UiFactory.AddIconImage(dot.gameObject, UiSprites.Circle, UiTheme.Danger, false);
            dot.gameObject.SetActive(false);

            UiTooltipTrigger.Attach(outer.gameObject, label, tooltipBody, keyHint);
            return btn;
        }

        private static void StyleDockTile(Button btn, Color accent, Color idleBg, bool active)
        {
            if (btn == null) return;

            Image borderImg = btn.GetComponent<Image>();
            if (borderImg != null)
            {
                borderImg.color = active ? UiTheme.BorderAccent : new Color(accent.r, accent.g, accent.b, 0.45f);
            }

            Transform fill = btn.transform.Find("Fill");
            if (fill != null)
            {
                Image fillImg = fill.GetComponent<Image>();
                if (fillImg != null)
                {
                    fillImg.color = active ? Color.Lerp(idleBg, accent, 0.42f) : idleBg;
                }

                Transform medallion = fill.Find("Medallion");
                if (medallion != null)
                {
                    Image medBg = medallion.GetComponent<Image>();
                    if (medBg != null)
                    {
                        medBg.color = active
                            ? new Color(accent.r, accent.g, accent.b, 0.50f)
                            : new Color(accent.r, accent.g, accent.b, 0.22f);
                    }

                    Transform iconT = medallion.Find("Icon");
                    if (iconT != null)
                    {
                        Image iconImg = iconT.GetComponent<Image>();
                        if (iconImg != null)
                        {
                            iconImg.color = active ? UiTheme.TextPrimary : accent;
                        }
                    }
                }

                Transform lblT = fill.Find("Label");
                if (lblT != null)
                {
                    Text lbl = lblT.GetComponent<Text>();
                    if (lbl != null)
                    {
                        lbl.color = active ? UiTheme.TextPrimary : new Color(0.92f, 0.92f, 0.90f, 0.95f);
                    }
                }
            }
        }

        private void BuildFloatingBuildTray(RectTransform parent)
        {
            RectTransform tray = UiFactory.CreatePanel("FloatingBuildTray", parent, UiTheme.BgPanelSolid, UiTheme.BorderStrong, 1f, true, 12, true);
            tray.anchorMin = new Vector2(0.5f, 0f);
            tray.anchorMax = new Vector2(0.5f, 0f);
            tray.pivot = new Vector2(0.5f, 0f);
            tray.sizeDelta = new Vector2(1140f, UiTheme.BuildTrayHeight);
            tray.anchoredPosition = new Vector2(0f, UiTheme.BottomMargin + UiTheme.BottomDockHeight + 10f);
            _buildTrayGo = tray.gameObject;

            RectTransform fill = UiFactory.GetPanelFill(tray);
            RectTransform col = UiFactory.CreateColumn("Layout", fill, 4f, new RectOffset(10, 10, 6, 8));
            UiFactory.Stretch(col);

            // Compact top hint + ghost readout bar
            RectTransform topRow = UiFactory.CreateRow("HintRow", col, 10f, TextAnchor.MiddleLeft);
            UiFactory.SetLayout(topRow.gameObject, prefHeight: 20f);

            Text hint = UiFactory.CreateLabel(
                "Hint",
                topRow,
                "BUILD TOOLS  \u00B7  LMB Place / Drag  \u00B7  R Rotate  \u00B7  Tab Door  \u00B7  Esc Close",
                10,
                UiTheme.TextMuted,
                TextAnchor.MiddleLeft,
                FontStyle.Bold);
            UiFactory.SetLayout(hint.gameObject, flexWidth: 1f, prefHeight: 18f);

            _ghostReadoutLabel = UiFactory.CreateLabel(
                "GhostReadout",
                topRow,
                string.Empty,
                11,
                UiTheme.Info,
                TextAnchor.MiddleRight,
                FontStyle.Bold);
            UiFactory.SetLayout(_ghostReadoutLabel.gameObject, minWidth: 260f, prefWidth: 380f, prefHeight: 18f);

            UiFactory.CreateButton("CloseTray", topRow, "X", UiTheme.BtnNeutral, UiTheme.TextSecondary, CloseBuildTray, 10, 24f, 19f);

            UiFactory.CreateDivider(col, UiTheme.BorderSubtle);

            // Tool button row
            RectTransform mainRow = UiFactory.CreateRow("ToolRow", col, 5f, TextAnchor.MiddleLeft);
            UiFactory.SetLayout(mainRow.gameObject, flexHeight: 1f, prefHeight: 56f);

            _btnSelect = UiFactory.CreateButton("Tool_Select", mainRow, "Select\n[Esc]", UiIcons.Select, UiTheme.BtnNeutral, UiTheme.TextPrimary, OnSelectClicked, 10, 68f, 54f, null, FontStyle.Bold, 16f);
            _btnCorridor = UiFactory.CreateButton("Tool_Corridor", mainRow, "Corridor\n1\u00D71", UiIcons.Corridor, UiTheme.BtnNeutral, UiTheme.TextPrimary, () => OnPlaceCategoryClicked(RoomCategory.Corridor), 10, 74f, 54f, null, FontStyle.Bold, 16f);
            _btnReception = UiFactory.CreateButton("Tool_Reception", mainRow, "Reception\n3\u00D73", UiIcons.Desk, UiTheme.BtnNeutral, UiTheme.TextPrimary, () => OnPlaceCategoryClicked(RoomCategory.Reception), 10, 78f, 54f, null, FontStyle.Bold, 16f);
            _btnHousekeeping = UiFactory.CreateButton("Tool_HK", mainRow, "HK\n2\u00D73", UiIcons.Broom, UiTheme.BtnNeutral, UiTheme.TextPrimary, () => OnPlaceCategoryClicked(RoomCategory.HousekeepingRoom), 10, 64f, 54f, null, FontStyle.Bold, 16f);
            _btnStaffRoom = UiFactory.CreateButton("Tool_Staff", mainRow, "Staff Rm\n3\u00D73", UiIcons.Coffee, UiTheme.BtnNeutral, UiTheme.TextPrimary, () => OnPlaceCategoryClicked(RoomCategory.StaffRoom), 10, 74f, 54f, null, FontStyle.Bold, 16f);

            UiFactory.CreateDivider(mainRow, UiTheme.BorderStrong, 1f, false);

            // Scrollable guest room types
            RectTransform rtScrollRoot = UiFactory.CreateRect("RoomTypesScroll", mainRow);
            UiFactory.SetLayout(rtScrollRoot.gameObject, flexWidth: 1f, minWidth: 220f, prefHeight: 54f);
            var sr = rtScrollRoot.gameObject.AddComponent<ScrollRect>();
            sr.horizontal = true;
            sr.vertical = false;
            sr.movementType = ScrollRect.MovementType.Clamped;

            RectTransform vp = UiFactory.CreateRect("Viewport", rtScrollRoot);
            UiFactory.Stretch(vp);
            vp.gameObject.AddComponent<RectMask2D>();
            UiFactory.AddImage(vp.gameObject, new Color(0f, 0f, 0f, 0f), true);

            RectTransform content = UiFactory.CreateRect("Content", vp);
            content.anchorMin = new Vector2(0f, 0f);
            content.anchorMax = new Vector2(0f, 1f);
            content.pivot = new Vector2(0f, 0.5f);
            content.offsetMin = Vector2.zero;
            content.offsetMax = Vector2.zero;

            var rtHlg = content.gameObject.AddComponent<HorizontalLayoutGroup>();
            rtHlg.spacing = 5f;
            rtHlg.childAlignment = TextAnchor.MiddleLeft;
            rtHlg.childControlWidth = true;
            rtHlg.childControlHeight = true;
            rtHlg.childForceExpandWidth = false;
            rtHlg.childForceExpandHeight = true;

            var csf = content.gameObject.AddComponent<ContentSizeFitter>();
            csf.horizontalFit = ContentSizeFitter.FitMode.PreferredSize;
            csf.verticalFit = ContentSizeFitter.FitMode.Unconstrained;

            sr.viewport = vp;
            sr.content = content;
            _roomTypesContainer = content;

            UiFactory.CreateDivider(mainRow, UiTheme.BorderStrong, 1f, false);

            _btnUndo = UiFactory.CreateButton("Tool_Undo", mainRow, "Undo\n[C+Z]", UiIcons.Undo, UiTheme.BtnNeutral, UiTheme.TextSecondary, OnUndoClicked, 10, 56f, 54f, null, FontStyle.Bold, 15f);
            _btnRedo = UiFactory.CreateButton("Tool_Redo", mainRow, "Redo\n[C+Y]", UiIcons.Redo, UiTheme.BtnNeutral, UiTheme.TextSecondary, OnRedoClicked, 10, 56f, 54f, null, FontStyle.Bold, 15f);
            _btnBlueprints = UiFactory.CreateButton("Tool_Blueprints", mainRow, "Plans\n[0]", UiIcons.Blueprint, UiTheme.BtnNeutral, UiTheme.Info, ToggleBlueprintsPopup, 10, 62f, 54f, null, FontStyle.Bold, 15f);
            _btnRotate = UiFactory.CreateButton("Tool_Rotate", mainRow, "Rotate\n[R]", UiIcons.Rotate, UiTheme.BtnNeutral, UiTheme.TextSecondary, OnRotateClicked, 10, 58f, 54f, null, FontStyle.Bold, 15f);
            _btnDoor = UiFactory.CreateButton("Tool_Door", mainRow, "Door\n[Tab]", UiIcons.Door, UiTheme.BtnNeutral, UiTheme.TextSecondary, OnCycleDoorClicked, 10, 56f, 54f, null, FontStyle.Bold, 15f);
            _btnDemolish = UiFactory.CreateButton("Tool_Demolish", mainRow, "Demol.\n50%", UiIcons.Trash, UiTheme.DangerBg, UiTheme.Danger, OnDemolishClicked, 10, 64f, 54f, UiTheme.Danger, FontStyle.Bold, 15f);

            _buildTrayGo.SetActive(false);
        }

        private void BuildBlueprintsPopup(RectTransform canvasParent)
        {
            _blueprintsPopupRt = UiFactory.CreatePanel("BlueprintsPopup", canvasParent, UiTheme.BgPanelSolid, UiTheme.BorderStrong, 1f, true, 12, true);
            _blueprintsPopupRt.anchorMin = new Vector2(0.5f, 0f);
            _blueprintsPopupRt.anchorMax = new Vector2(0.5f, 0f);
            _blueprintsPopupRt.pivot = new Vector2(1f, 0f);
            _blueprintsPopupRt.sizeDelta = new Vector2(340f, 300f);
            _blueprintsPopupRt.anchoredPosition = new Vector2(560f, UiTheme.BottomMargin + UiTheme.BottomDockHeight + UiTheme.BuildTrayHeight + 18f);

            RectTransform fill = UiFactory.GetPanelFill(_blueprintsPopupRt);
            RectTransform col = UiFactory.CreateColumn("Layout", fill, 6f, new RectOffset(12, 12, 10, 12));
            UiFactory.Stretch(col);

            RectTransform hdr = UiFactory.CreateRow("Header", col, 6f);
            Text title = UiFactory.CreateLabel("Title", hdr, "SAVED BLUEPRINTS", 11, UiTheme.AccentGold, TextAnchor.MiddleLeft, FontStyle.Bold);
            UiFactory.SetLayout(title.gameObject, flexWidth: 1f, prefHeight: 20f);
            UiFactory.CreateButton("Close", hdr, "X", UiTheme.BtnNeutral, UiTheme.TextSecondary, CloseBlueprintsPopup, 10, 24f, 22f);

            UiFactory.CreateDivider(col, UiTheme.BorderSubtle);

            RectTransform scroll = UiFactory.CreateScrollView("BlueprintsScroll", col, out _blueprintsContent, out _, 5f);
            UiFactory.SetLayout(scroll.gameObject, flexHeight: 1f);

            _blueprintsPopupRt.gameObject.SetActive(false);
        }

        private void Update()
        {
            if (!SimulationHost.IsTextInputFocused() && Input.GetKeyDown(KeyCode.B))
            {
                ToggleBuildTray();
            }
        }

        public void ToggleBuildTray()
        {
            SetBuildTrayOpen(!_buildTrayOpen);
        }

        public void SetBuildTrayOpen(bool open)
        {
            if (_buildTrayOpen == open) return;
            _buildTrayOpen = open;
            if (_buildTrayGo != null)
            {
                _buildTrayGo.SetActive(_buildTrayOpen);
                if (_buildTrayOpen) _buildTrayGo.transform.SetAsLastSibling();
            }

            if (!_buildTrayOpen)
            {
                CloseBlueprintsPopup();
            }

            UpdateBuildToggleStyle();
            Action<bool> handler = OnBuildTrayChanged;
            if (handler != null) handler(_buildTrayOpen);
        }

        public void CloseBuildTray()
        {
            SetBuildTrayOpen(false);
        }

        public void CloseBlueprintsPopup()
        {
            if (_blueprintsPopupRt != null)
            {
                _blueprintsPopupRt.gameObject.SetActive(false);
            }
        }

        public void Refresh(IGameApplicationService game, BuildToolController buildTool)
        {
            Refresh(game, buildTool, ManagementTab.None);
        }

        public void Refresh(IGameApplicationService game, BuildToolController buildTool, ManagementTab activeTab)
        {
            UpdateDockTabs(activeTab, game);
            UpdateBuildToggleStyle();

            if (game == null || !game.HasActiveGame)
            {
                if (_roomTypeButtons.Count > 0)
                {
                    UiFactory.ClearChildren(_roomTypesContainer);
                    _roomTypeButtons.Clear();
                    _lastRoomTypesSignature = string.Empty;
                }

                if (_btnUndo != null) _btnUndo.interactable = false;
                if (_btnRedo != null) _btnRedo.interactable = false;
                if (_btnBlueprints != null) UiFactory.SetButtonText(_btnBlueprints, "Plans\n[0]");
                if (_buildActiveDot != null) _buildActiveDot.gameObject.SetActive(false);
                return;
            }

            IReadOnlyList<RoomTypeViewDto> types = game.GetRoomTypesView();
            string sym = UiTheme.GetCurrencySymbol(game.GetKpiSummary().CurrencyCode);

            RebuildRoomTypesIfChanged(types, sym);
            UpdateToolHighlights(buildTool);

            bool toolActive = buildTool != null && buildTool.CurrentMode != BuildToolMode.Select;
            if (_buildActiveDot != null)
            {
                _buildActiveDot.color = (buildTool != null && buildTool.CurrentMode == BuildToolMode.Demolish)
                    ? UiTheme.Danger
                    : UiTheme.AccentGold;
                _buildActiveDot.gameObject.SetActive(toolActive);
            }

            if (_btnUndo != null)
            {
                _btnUndo.interactable = game.CanUndo;
                UiFactory.SetButtonStyle(
                    _btnUndo,
                    game.CanUndo ? UiTheme.BtnNeutral : UiTheme.BtnDisabled,
                    game.CanUndo ? UiTheme.TextPrimary : UiTheme.TextDisabled,
                    UiTheme.BorderSubtle);
            }

            if (_btnRedo != null)
            {
                _btnRedo.interactable = game.CanRedo;
                UiFactory.SetButtonStyle(
                    _btnRedo,
                    game.CanRedo ? UiTheme.BtnNeutral : UiTheme.BtnDisabled,
                    game.CanRedo ? UiTheme.TextPrimary : UiTheme.TextDisabled,
                    UiTheme.BorderSubtle);
            }

            IReadOnlyList<RoomBlueprintDto> templates = game.GetRoomTemplates();
            int tmplCount = templates != null ? templates.Count : 0;
            if (_btnBlueprints != null)
            {
                UiFactory.SetButtonText(_btnBlueprints, "Plans\n[" + tmplCount + "]");
            }

            if (IsBlueprintsOpen)
            {
                RebuildBlueprintsIfChanged(templates, sym);
            }
        }

        public void UpdateGhostReadout(RoomRect? rect, decimal cost, bool isValid, string statusMessage)
        {
            if (_ghostReadoutLabel == null) return;
            if (string.IsNullOrEmpty(statusMessage))
            {
                _ghostReadoutLabel.text = string.Empty;
                return;
            }

            _ghostReadoutLabel.text = statusMessage;
            if (statusMessage.StartsWith("Demolish"))
            {
                _ghostReadoutLabel.color = UiTheme.Warning;
            }
            else
            {
                _ghostReadoutLabel.color = isValid ? UiTheme.Success : UiTheme.Danger;
            }
        }

        private void UpdateBuildToggleStyle()
        {
            if (_btnBuildToggle == null) return;
            StyleDockTile(_btnBuildToggle, UiTheme.CatBuild, UiTheme.CatBuildBg, _buildTrayOpen);
            if (_buildIndicator != null) _buildIndicator.gameObject.SetActive(_buildTrayOpen);
        }

        private void UpdateDockTabs(ManagementTab activeTab, IGameApplicationService game)
        {
            bool overdraft = false;
            bool turnedAway = false;
            bool lowMorale = false;
            bool brokenRoom = false;

            if (game != null && game.HasActiveGame)
            {
                KpiSummaryDto kpi = game.GetKpiSummary();
                overdraft = kpi.IsOverdraft;
                turnedAway = kpi.TurnedAwayToday > 0;

                IReadOnlyList<AgentProxyDto> agents = game.GetAgentsView();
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

                FloorGridReadModel grid = game.GetGridView();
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
            }

            for (int i = 0; i < _tabButtons.Length && i < _dockTabs.Length; i++)
            {
                bool active = activeTab == _dockTabs[i];
                Color accent = (_tabAccentColors != null && i < _tabAccentColors.Length) ? _tabAccentColors[i] : UiTheme.Info;
                Color bg = (_tabBgColors != null && i < _tabBgColors.Length) ? _tabBgColors[i] : UiTheme.BtnNeutral;
                StyleDockTile(_tabButtons[i], accent, bg, active);
                if (i < _tabIndicators.Length && _tabIndicators[i] != null)
                {
                    _tabIndicators[i].color = UiTheme.AccentGold;
                    _tabIndicators[i].gameObject.SetActive(active);
                }

                if (i < _tabAlertDots.Length && _tabAlertDots[i] != null)
                {
                    bool showDot = false;
                    Color dotCol = UiTheme.Danger;
                    switch (_dockTabs[i])
                    {
                        case ManagementTab.Finance: showDot = overdraft; dotCol = UiTheme.Danger; break;
                        case ManagementTab.Market: showDot = turnedAway; dotCol = UiTheme.Warning; break;
                        case ManagementTab.Loans: showDot = overdraft; dotCol = UiTheme.Warning; break;
                        case ManagementTab.Staff: showDot = lowMorale || brokenRoom; dotCol = lowMorale ? UiTheme.Danger : UiTheme.Warning; break;
                    }

                    _tabAlertDots[i].color = dotCol;
                    _tabAlertDots[i].gameObject.SetActive(showDot);
                }
            }
        }

        private void RebuildRoomTypesIfChanged(IReadOnlyList<RoomTypeViewDto> types, string sym)
        {
            var sigBuilder = new System.Text.StringBuilder();
            if (types != null)
            {
                for (int i = 0; i < types.Count; i++)
                {
                    RoomTypeViewDto t = types[i];
                    sigBuilder.Append(t.Id.ToString())
                        .Append('|').Append(t.IsUnlocked ? '1' : '0')
                        .Append('|').Append(t.PlacedUnitCount)
                        .Append('/').Append(t.TotalUnits)
                        .Append('|').Append(t.BaseNightlyPrice.ToString("0"))
                        .Append(';');
                }
            }

            string sig = sigBuilder.ToString();
            if (sig == _lastRoomTypesSignature) return;

            _lastRoomTypesSignature = sig;
            UiFactory.ClearChildren(_roomTypesContainer);
            _roomTypeButtons.Clear();

            if (types == null) return;
            for (int i = 0; i < types.Count; i++)
            {
                RoomTypeViewDto rt = types[i];
                string shortName = rt.Name.Length > 13 ? rt.Name.Substring(0, 13) : rt.Name;
                string line2 = rt.IsUnlocked
                    ? UiTheme.FormatMoney(rt.BaseNightlyPrice, sym) + " \u00B7 " + rt.PlacedUnitCount + "/" + rt.TotalUnits
                    : "LOCKED (" + UiTheme.FormatTierShort(rt.UnlockTier) + ")";

                RoomTypeId capturedId = rt.Id;
                Button btn = UiFactory.CreateButton(
                    "RoomType_" + rt.Code,
                    _roomTypesContainer,
                    shortName + "\n" + line2,
                    UiIcons.Bed,
                    rt.IsUnlocked ? UiTheme.BtnNeutral : UiTheme.BtnDisabled,
                    rt.IsUnlocked ? UiTheme.TextPrimary : UiTheme.TextDisabled,
                    () => OnPlaceRoomTypeClicked(capturedId),
                    10,
                    124f,
                    54f,
                    UiTheme.BorderSubtle,
                    FontStyle.Bold,
                    15f);

                btn.interactable = rt.IsUnlocked;
                _roomTypeButtons.Add(new RoomTypeButtonEntry
                {
                    Id = rt.Id,
                    IsUnlocked = rt.IsUnlocked,
                    Button = btn
                });
            }
        }

        private void UpdateToolHighlights(BuildToolController buildTool)
        {
            BuildToolMode mode = buildTool != null ? buildTool.CurrentMode : BuildToolMode.Select;
            RoomCategory cat = buildTool != null ? buildTool.ActiveCategory : RoomCategory.GuestRoom;
            RoomTypeId? activeType = buildTool != null ? buildTool.ActiveRoomTypeId : null;

            StyleTool(_btnSelect, mode == BuildToolMode.Select, false);
            StyleTool(_btnCorridor, mode == BuildToolMode.PlaceRoom && cat == RoomCategory.Corridor, false);
            StyleTool(_btnReception, mode == BuildToolMode.PlaceRoom && cat == RoomCategory.Reception, false);
            StyleTool(_btnHousekeeping, mode == BuildToolMode.PlaceRoom && cat == RoomCategory.HousekeepingRoom, false);
            StyleTool(_btnStaffRoom, mode == BuildToolMode.PlaceRoom && cat == RoomCategory.StaffRoom, false);
            StyleTool(_btnDemolish, mode == BuildToolMode.Demolish, true);

            for (int i = 0; i < _roomTypeButtons.Count; i++)
            {
                RoomTypeButtonEntry entry = _roomTypeButtons[i];
                if (!entry.IsUnlocked) continue;
                bool active = mode == BuildToolMode.PlaceRoom &&
                              cat == RoomCategory.GuestRoom &&
                              activeType.HasValue &&
                              activeType.Value == entry.Id;
                StyleTool(entry.Button, active, false);
            }

            if (mode != BuildToolMode.PlaceRoom && mode != BuildToolMode.Demolish)
            {
                _ghostReadoutLabel.text = string.Empty;
            }
        }

        private static void StyleTool(Button btn, bool active, bool danger)
        {
            if (btn == null) return;
            if (danger)
            {
                UiFactory.SetButtonStyle(
                    btn,
                    active ? UiTheme.DangerBtn : UiTheme.DangerBg,
                    active ? UiTheme.TextPrimary : UiTheme.Danger,
                    UiTheme.Danger);
            }
            else if (active)
            {
                UiFactory.SetButtonStyle(btn, UiTheme.AccentActive, UiTheme.TextPrimary, UiTheme.BorderAccent);
            }
            else
            {
                UiFactory.SetButtonStyle(btn, UiTheme.BtnNeutral, UiTheme.TextPrimary, UiTheme.BorderSubtle);
            }
        }

        private void OnSelectClicked()
        {
            if (_root.BuildTool != null)
            {
                _root.BuildTool.SetSelectMode();
                Refresh(_root.Game, _root.BuildTool);
            }
        }

        private void OnPlaceCategoryClicked(RoomCategory category)
        {
            if (_root.BuildTool != null)
            {
                _root.BuildTool.SetPlaceRoomMode(category);
                Refresh(_root.Game, _root.BuildTool);
            }
        }

        private void OnPlaceRoomTypeClicked(RoomTypeId roomTypeId)
        {
            if (_root.BuildTool != null)
            {
                _root.BuildTool.SetPlaceRoomMode(RoomCategory.GuestRoom, roomTypeId);
                Refresh(_root.Game, _root.BuildTool);
            }
        }

        private void OnDemolishClicked()
        {
            if (_root.BuildTool != null)
            {
                _root.BuildTool.SetDemolishMode();
                Refresh(_root.Game, _root.BuildTool);
            }
        }

        private void OnRotateClicked()
        {
            if (_root.BuildTool != null) _root.BuildTool.RotateOrientation();
        }

        private void OnCycleDoorClicked()
        {
            if (_root.BuildTool != null) _root.BuildTool.CycleDoorSide();
        }

        private void OnUndoClicked()
        {
            if (_root.BuildTool != null)
            {
                _root.BuildTool.UndoBuild();
                _root.NotifyStateChanged();
            }
        }

        private void OnRedoClicked()
        {
            if (_root.BuildTool != null)
            {
                _root.BuildTool.RedoBuild();
                _root.NotifyStateChanged();
            }
        }

        private void ToggleBlueprintsPopup()
        {
            if (_blueprintsPopupRt == null) return;
            bool next = !_blueprintsPopupRt.gameObject.activeSelf;
            _blueprintsPopupRt.gameObject.SetActive(next);
            if (next)
            {
                _blueprintsPopupRt.SetAsLastSibling();
                _lastBlueprintsSig = string.Empty;
                IGameApplicationService game = _root.Game;
                if (game != null && game.HasActiveGame)
                {
                    string sym = UiTheme.GetCurrencySymbol(game.GetKpiSummary().CurrencyCode);
                    RebuildBlueprintsIfChanged(game.GetRoomTemplates(), sym);
                }
            }
        }

        private void RebuildBlueprintsIfChanged(IReadOnlyList<RoomBlueprintDto> templates, string sym)
        {
            var sb = new System.Text.StringBuilder();
            if (templates != null)
            {
                for (int i = 0; i < templates.Count; i++)
                {
                    RoomBlueprintDto t = templates[i];
                    sb.Append(t.Id).Append('|').Append(t.Name).Append('|').Append(t.EstimatedCost.ToString("0")).Append(';');
                }
            }

            string sig = sb.ToString();
            if (sig == _lastBlueprintsSig) return;
            _lastBlueprintsSig = sig;

            UiFactory.ClearChildren(_blueprintsContent);
            if (templates == null || templates.Count == 0)
            {
                Text empty = UiFactory.CreateLabel("Empty", _blueprintsContent, "No blueprints saved yet.\nSelect a room and click Save Template.", UiTheme.FontSmall, UiTheme.TextMuted, TextAnchor.MiddleCenter, wrap: true);
                UiFactory.SetLayout(empty.gameObject, prefHeight: 54f);
                return;
            }

            for (int i = 0; i < templates.Count; i++)
            {
                RoomBlueprintDto bp = templates[i];
                RectTransform card = UiFactory.CreateCard("Bp_" + i, _blueprintsContent, UiTheme.BgCard, UiTheme.BorderCard, new RectOffset(10, 10, 8, 8), 4f);

                RectTransform top = UiFactory.CreateRow("Top", card, 5f);
                Text nameLbl = UiFactory.CreateLabel("Name", top, bp.Name, UiTheme.FontSmall, UiTheme.TextPrimary, TextAnchor.MiddleLeft, FontStyle.Bold);
                UiFactory.SetLayout(nameLbl.gameObject, flexWidth: 1f, prefHeight: 16f);
                UiFactory.CreateBadge("Cat", top, UiTheme.FormatRoomCategory(bp.Category), UiTheme.AccentSoft, UiTheme.Info, 9, 16f);

                int furnCount = bp.InstalledFurnitureKeys != null ? bp.InstalledFurnitureKeys.Count : 0;
                Text meta = UiFactory.CreateLabel("Meta", card, bp.Width + "\u00D7" + bp.Height + "  \u00B7  " + furnCount + " items  \u00B7  Est. " + UiTheme.FormatMoney(bp.EstimatedCost, sym), UiTheme.FontCaption, UiTheme.TextMuted);
                UiFactory.SetLayout(meta.gameObject, prefHeight: 14f);

                Guid bpId = bp.Id;
                string bpName = bp.Name;
                RectTransform btnRow = UiFactory.CreateRow("Btns", card, 5f);
                Button placeBtn = UiFactory.CreateButton("Place", btnRow, "Place", UiTheme.SuccessBtn, UiTheme.TextPrimary, () =>
                {
                    if (_root.BuildTool != null)
                    {
                        _root.BuildTool.SetPlaceBlueprintMode(bpId);
                        CloseBlueprintsPopup();
                        _root.ShowToast("Placing blueprint '" + bpName + "' (R rotate, Esc cancel).", ToastSeverity.Info, 3.0f);
                    }
                }, 10, 0f, 26f, UiTheme.Success);
                UiFactory.SetLayout(placeBtn.gameObject, flexWidth: 1f);

                UiFactory.CreateButton("Del", btnRow, "Delete", UiTheme.DangerBg, UiTheme.Danger, () =>
                {
                    if (_root.Game == null) return;
                    CommandResult res = _root.Game.DeleteRoomTemplate(bpId);
                    if (!res.IsSuccess) _root.ShowToast(res.ErrorMessage, ToastSeverity.Error);
                    else
                    {
                        _root.ShowToast("Deleted blueprint '" + bpName + "'.", ToastSeverity.Info);
                        _lastBlueprintsSig = string.Empty;
                        _root.NotifyStateChanged();
                    }
                }, 10, 62f, 26f, UiTheme.Danger);
            }
        }
    }
}
