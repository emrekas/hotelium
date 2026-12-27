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
        private enum BuildCategory
        {
            Rooms,
            Facilities,
            Amenities,
            Plans
        }

        private HoteliumUiRoot _root;

        // Grounded Command Bar controls
        private Button _btnBuildToggle;
        private Image _buildActiveDot;
        private Button[] _tabButtons;
        private Image[] _tabAlertDots;
        private readonly ManagementTab[] _dockTabs =
        {
            ManagementTab.Finance,
            ManagementTab.Market,
            ManagementTab.Staff,
            ManagementTab.Research,
            ManagementTab.WorldMap,
            ManagementTab.Progression
        };

        // Compact Categorized Build Bar (920 x 114px)
        private GameObject _buildTrayGo;
        private BuildCategory _activeCategory = BuildCategory.Rooms;
        private Button[] _catTabButtons;
        private GameObject[] _catContainers;
        private Text _ghostReadoutLabel;

        // Category tools
        private Button _btnSelect;
        private Button _btnCorridor;
        private Button _btnReception;
        private Button _btnHousekeeping;
        private Button _btnStaffRoom;
        private Button _btnElevator;
        private Button _btnRestaurant;
        private Button _btnSpa;
        private Button _btnDemolish;
        private bool _elevatorUnlocked;
        private bool _restaurantUnlocked;
        private bool _spaUnlocked;
        private string _lastResearchGateSig = string.Empty;

        // Compact top-row actions
        private Button _btnRotate;
        private Button _btnDoor;
        private Button _btnUndo;
        private Button _btnRedo;

        // Inline Plans scroll
        private RectTransform _blueprintsContent;
        private string _lastBlueprintsSig = string.Empty;

        // Dynamic guest room type cards
        private RectTransform _roomTypesContainer;
        private readonly List<RoomTypeButtonEntry> _roomTypeButtons = new List<RoomTypeButtonEntry>();
        private string _lastRoomTypesSignature = string.Empty;

        private bool _buildTrayOpen;

        public event Action<bool> OnBuildTrayChanged;

        public bool IsBuildTrayOpen { get { return _buildTrayOpen; } }
        public bool IsBlueprintsOpen { get { return _buildTrayOpen && _activeCategory == BuildCategory.Plans; } }

        private sealed class RoomTypeButtonEntry
        {
            public RoomTypeId Id;
            public bool IsUnlocked;
            public Button Button;
        }

        public void Initialize(HoteliumUiRoot root, RectTransform parent)
        {
            _root = root;

            BuildCommandBar(parent);
            BuildCategorizedBuildBar(parent);
            SetCategory(BuildCategory.Rooms);
        }

        private void BuildCommandBar(RectTransform parent)
        {
            RectTransform bar = UiFactory.CreatePanel("BottomFloatingDock", parent, UiTheme.BgPanelDark, UiTheme.BorderBrass, 2f, true, 5, true);
            bar.anchorMin = new Vector2(0.5f, 0f);
            bar.anchorMax = new Vector2(0.5f, 0f);
            bar.pivot = new Vector2(0.5f, 0f);
            bar.anchoredPosition = new Vector2(0f, 12f);
            bar.sizeDelta = new Vector2(724f, 66f);

            var barCsf = bar.gameObject.AddComponent<ContentSizeFitter>();
            barCsf.horizontalFit = ContentSizeFitter.FitMode.PreferredSize;
            barCsf.verticalFit = ContentSizeFitter.FitMode.Unconstrained;

            var outerHlg = bar.gameObject.AddComponent<HorizontalLayoutGroup>();
            outerHlg.padding = new RectOffset(2, 2, 2, 2);
            outerHlg.childControlWidth = true;
            outerHlg.childControlHeight = true;
            outerHlg.childForceExpandWidth = false;
            outerHlg.childForceExpandHeight = true;

            RectTransform fill = UiFactory.GetPanelFill(bar);
            var hlg = fill.gameObject.AddComponent<HorizontalLayoutGroup>();
            hlg.padding = new RectOffset(8, 8, 6, 6);
            hlg.spacing = 6f;
            hlg.childAlignment = TextAnchor.MiddleCenter;
            hlg.childControlWidth = true;
            hlg.childControlHeight = true;
            hlg.childForceExpandWidth = false;
            hlg.childForceExpandHeight = true;

            // Prominent Gold BUILD [B] key (112 x 50px)
            _btnBuildToggle = CreateKeycapButton(
                fill,
                "Dock_Build",
                "BUILD",
                "B",
                UiIcons.Building,
                UiTheme.AccentPrimary,
                UiTheme.TextDarkInk,
                UiTheme.AccentGold,
                "Construct rooms, facilities & plans",
                ToggleBuildTray,
                112f,
                50f,
                out _buildActiveDot);

            // Vertical brass divider
            RectTransform vDiv = UiFactory.CreateRect("BrassDivider", fill);
            UiFactory.AddImage(vDiv.gameObject, UiTheme.BorderBrassDim, false);
            UiFactory.SetLayout(vDiv.gameObject, minWidth: 1f, prefWidth: 1f, minHeight: 38f, prefHeight: 38f);

            // 6 Spacious Management Keys (92 x 50px each)
            var labels = new[] { "Finance", "Market", "Staff", "Research", "World", "Goals" };
            var keys = new[] { "F1", "F2", "F4", "F7", "F8", "F6" };
            var tooltips = new[]
            {
                "Income statement, cash flow & daily P&L",
                "Room rates, OTA channels & marketing",
                "Hiring, shifts, breaks & staff policies",
                "Research technologies & switch hotel concepts",
                "Global map, branches & expansion",
                "Hotel tiers, prestige & milestones"
            };
            var icons = new[]
            {
                UiIcons.Chart,
                UiIcons.Megaphone,
                UiIcons.Staff,
                UiIcons.Blueprint,
                UiIcons.Expand,
                UiIcons.Trophy
            };

            _tabButtons = new Button[_dockTabs.Length];
            _tabAlertDots = new Image[_dockTabs.Length];

            for (int i = 0; i < _dockTabs.Length; i++)
            {
                ManagementTab tab = _dockTabs[i];
                _tabButtons[i] = CreateKeycapButton(
                    fill,
                    "Dock_" + tab,
                    labels[i],
                    keys[i],
                    icons[i],
                    UiTheme.BtnNeutral,
                    UiTheme.TextPrimary,
                    UiTheme.BorderBrassDim,
                    tooltips[i],
                    () =>
                    {
                        CloseBuildTray();
                        _root.ToggleManagementTab(tab);
                    },
                    92f,
                    50f,
                    out _tabAlertDots[i]);
            }
        }

        private static Button CreateKeycapButton(
            Transform parent,
            string name,
            string label,
            string hotkey,
            Sprite icon,
            Color bg,
            Color fg,
            Color borderColor,
            string tooltip,
            Action onClick,
            float width,
            float height,
            out Image alertDot)
        {
            RectTransform rt = UiFactory.CreateRect(name, parent);
            UiFactory.SetLayout(rt.gameObject, minWidth: width, prefWidth: width, minHeight: height, prefHeight: height);

            Image borderImg = UiFactory.AddSlicedImage(rt.gameObject, UiSprites.RoundedOutline(4, 1), borderColor, false);

            RectTransform inner = UiFactory.CreateRect("Fill", rt);
            UiFactory.Stretch(inner, 1f, 1f, 1f, 1f);
            Image fillImg = UiFactory.AddSlicedImage(inner.gameObject, UiSprites.RoundedCard(3), bg, true);

            // Top specular highlight for physical keycap feel
            RectTransform sheen = UiFactory.CreateRect("Sheen", inner);
            sheen.anchorMin = new Vector2(0f, 1f);
            sheen.anchorMax = new Vector2(1f, 1f);
            sheen.pivot = new Vector2(0.5f, 1f);
            sheen.offsetMin = new Vector2(2f, -2f);
            sheen.offsetMax = new Vector2(-2f, -1f);
            UiFactory.AddImage(sheen.gameObject, new Color(1f, 1f, 1f, 0.12f), false);

            // Hotkey tag top-right
            if (!string.IsNullOrEmpty(hotkey))
            {
                Text keyLbl = UiFactory.CreateLabel("KeyTag", inner, hotkey, 8, new Color(fg.r, fg.g, fg.b, 0.72f), TextAnchor.UpperRight, FontStyle.Bold);
                keyLbl.rectTransform.anchorMin = new Vector2(0.5f, 0.5f);
                keyLbl.rectTransform.anchorMax = new Vector2(1f, 1f);
                keyLbl.rectTransform.offsetMin = Vector2.zero;
                keyLbl.rectTransform.offsetMax = new Vector2(-5f, -3f);
            }

            // Icon + Label column
            RectTransform content = UiFactory.CreateColumn("Content", inner, 2f, new RectOffset(4, 4, 4, 3));
            UiFactory.Stretch(content);
            var vlg = content.GetComponent<VerticalLayoutGroup>();
            if (vlg != null)
            {
                vlg.childAlignment = TextAnchor.MiddleCenter;
                vlg.childControlWidth = true;
                vlg.childControlHeight = true;
                vlg.childForceExpandWidth = false;
                vlg.childForceExpandHeight = false;
            }

            RectTransform iconRt = UiFactory.CreateRect("Icon", content);
            Image iconImg = UiFactory.AddIconImage(iconRt.gameObject, icon, fg, false);
            UiFactory.SetLayout(iconRt.gameObject, minWidth: 18f, minHeight: 18f, prefWidth: 18f, prefHeight: 18f);

            Text txt = UiFactory.CreateLabel("Label", content, label, 11, fg, TextAnchor.MiddleCenter, FontStyle.Bold);
            txt.verticalOverflow = VerticalWrapMode.Overflow;
            UiFactory.SetLayout(txt.gameObject, minWidth: width - 10f, prefWidth: width - 10f, minHeight: 14f, prefHeight: 14f);

            // Alert dot top-left
            RectTransform dotRt = UiFactory.CreateRect("AlertDot", inner);
            dotRt.anchorMin = new Vector2(0f, 1f);
            dotRt.anchorMax = new Vector2(0f, 1f);
            dotRt.pivot = new Vector2(0f, 1f);
            dotRt.anchoredPosition = new Vector2(4f, -4f);
            dotRt.sizeDelta = new Vector2(7f, 7f);
            alertDot = UiFactory.AddIconImage(dotRt.gameObject, UiSprites.Circle, UiTheme.Danger, false);
            alertDot.gameObject.SetActive(false);

            Button btn = rt.gameObject.AddComponent<Button>();
            btn.targetGraphic = fillImg;
            if (onClick != null) btn.onClick.AddListener(() => onClick());
            btn.gameObject.AddComponent<UiButtonJuice>();

            var colors = btn.colors;
            colors.normalColor = Color.white;
            colors.highlightedColor = new Color(1.08f, 1.08f, 1.08f, 1f);
            colors.pressedColor = new Color(0.88f, 0.88f, 0.88f, 1f);
            colors.disabledColor = new Color(0.55f, 0.55f, 0.55f, 0.65f);
            btn.colors = colors;

            UiTooltipTrigger.Attach(rt.gameObject, label, tooltip, hotkey);
            return btn;
        }

        private static void StyleKeycap(Button btn, Color bg, Color fg, Color border)
        {
            if (btn == null) return;
            Transform borderT = btn.transform;
            Image borderImg = borderT.GetComponent<Image>();
            if (borderImg != null) borderImg.color = border;

            Transform fillT = btn.transform.Find("Fill");
            if (fillT != null)
            {
                Image fillImg = fillT.GetComponent<Image>();
                if (fillImg != null) fillImg.color = bg;

                Transform iconT = fillT.Find("Content/Icon");
                if (iconT != null)
                {
                    Image iconImg = iconT.GetComponent<Image>();
                    if (iconImg != null) iconImg.color = fg;
                }

                Transform lblT = fillT.Find("Content/Label");
                if (lblT != null)
                {
                    Text lbl = lblT.GetComponent<Text>();
                    if (lbl != null) lbl.color = fg;
                }

                Transform keyT = fillT.Find("KeyTag");
                if (keyT != null)
                {
                    Text keyLbl = keyT.GetComponent<Text>();
                    if (keyLbl != null) keyLbl.color = new Color(fg.r, fg.g, fg.b, 0.72f);
                }
            }
        }

        private void BuildCategorizedBuildBar(RectTransform parent)
        {
            RectTransform tray = UiFactory.CreatePanel("FloatingBuildTray", parent, UiTheme.BgPanelSolid, UiTheme.BorderBrass, 2f, true, 5, true);
            tray.anchorMin = new Vector2(0.5f, 0f);
            tray.anchorMax = new Vector2(0.5f, 0f);
            tray.pivot = new Vector2(0.5f, 0f);
            tray.sizeDelta = new Vector2(920f, 114f);
            tray.anchoredPosition = new Vector2(0f, 86f);
            _buildTrayGo = tray.gameObject;

            RectTransform fill = UiFactory.GetPanelFill(tray);
            RectTransform col = UiFactory.CreateColumn("Layout", fill, 0f, new RectOffset(0, 0, 0, 0));
            UiFactory.Stretch(col);

            // Top Row (30px Royal Navy)
            RectTransform topBar = UiFactory.CreateRect("TopBar", col);
            UiFactory.AddImage(topBar.gameObject, UiTheme.BgPanelHeader, false);
            UiFactory.SetLayout(topBar.gameObject, minHeight: 30f, prefHeight: 30f);

            RectTransform topRow = UiFactory.CreateRow("TopRow", topBar, 4f, TextAnchor.MiddleLeft, new RectOffset(8, 6, 3, 3));
            UiFactory.Stretch(topRow);

            // 4 Category Tabs
            string[] catLabels = { "Rooms", "Facilities", "Amenities", "Plans" };
            BuildCategory[] cats = { BuildCategory.Rooms, BuildCategory.Facilities, BuildCategory.Amenities, BuildCategory.Plans };
            _catTabButtons = new Button[cats.Length];
            for (int i = 0; i < cats.Length; i++)
            {
                BuildCategory captured = cats[i];
                _catTabButtons[i] = UiFactory.CreateButton(
                    "Cat_" + captured,
                    topRow,
                    catLabels[i],
                    UiTheme.BtnNeutral,
                    UiTheme.TextSecondary,
                    () => SetCategory(captured),
                    10,
                    78f,
                    22f,
                    UiTheme.BorderSubtle,
                    FontStyle.Bold);
            }

            // Clipped Ghost readout
            RectTransform readoutMask = UiFactory.CreateRect("GhostMask", topRow);
            readoutMask.gameObject.AddComponent<RectMask2D>();
            UiFactory.SetLayout(readoutMask.gameObject, flexWidth: 1f, minWidth: 100f, prefHeight: 20f);
            _ghostReadoutLabel = UiFactory.CreateLabel("GhostReadout", readoutMask, string.Empty, 10, UiTheme.AccentGold, TextAnchor.MiddleRight, FontStyle.Bold);
            _ghostReadoutLabel.horizontalOverflow = HorizontalWrapMode.Wrap;
            _ghostReadoutLabel.verticalOverflow = VerticalWrapMode.Truncate;
            UiFactory.Stretch(_ghostReadoutLabel.rectTransform, 4f, 0f, 4f, 0f);

            // Compact tool buttons
            _btnUndo = UiFactory.CreateButton("Tool_Undo", topRow, string.Empty, UiIcons.Undo, UiTheme.BtnNeutral, UiTheme.TextPrimary, OnUndoClicked, 9, 26f, 22f, UiTheme.BorderSubtle, FontStyle.Bold, 12f);
            UiTooltipTrigger.Attach(_btnUndo.gameObject, "Undo", "Undo last placement", "Ctrl+Z");

            _btnRedo = UiFactory.CreateButton("Tool_Redo", topRow, string.Empty, UiIcons.Redo, UiTheme.BtnNeutral, UiTheme.TextPrimary, OnRedoClicked, 9, 26f, 22f, UiTheme.BorderSubtle, FontStyle.Bold, 12f);
            UiTooltipTrigger.Attach(_btnRedo.gameObject, "Redo", "Redo last undone action", "Ctrl+Y");

            _btnRotate = UiFactory.CreateButton("Tool_Rotate", topRow, "Rot [R]", UiTheme.BtnNeutral, UiTheme.TextPrimary, OnRotateClicked, 9, 54f, 22f, UiTheme.BorderSubtle, FontStyle.Bold);
            UiTooltipTrigger.Attach(_btnRotate.gameObject, "Rotate", "Rotate footprint 90 degrees", "R");

            _btnDoor = UiFactory.CreateButton("Tool_Door", topRow, "Door", UiTheme.BtnNeutral, UiTheme.TextPrimary, OnCycleDoorClicked, 9, 44f, 22f, UiTheme.BorderSubtle, FontStyle.Bold);
            UiTooltipTrigger.Attach(_btnDoor.gameObject, "Cycle Door", "Cycle room entrance side", "Tab");

            _btnDemolish = UiFactory.CreateButton("Tool_Demolish", topRow, "Demol.", UiIcons.Trash, UiTheme.DangerBg, UiTheme.Danger, OnDemolishClicked, 9, 64f, 22f, UiTheme.Danger, FontStyle.Bold, 11f);
            UiTooltipTrigger.Attach(_btnDemolish.gameObject, "Demolish", "Remove room (50% refund)");

            UiFactory.CreateButton("CloseTray", topRow, "X", UiTheme.BtnNeutral, UiTheme.TextSecondary, CloseBuildTray, 10, 24f, 22f, UiTheme.BorderSubtle, FontStyle.Bold);

            // Bottom brass hairline under top row
            RectTransform line = UiFactory.CreateRect("Hairline", col);
            UiFactory.AddImage(line.gameObject, UiTheme.BorderBrassDim, false);
            UiFactory.SetLayout(line.gameObject, minHeight: 1f, prefHeight: 1f);

            // Bottom Row (79px remaining container holding 4 mutually exclusive category panes)
            RectTransform body = UiFactory.CreateRect("CategoryBody", col);
            UiFactory.SetLayout(body.gameObject, flexHeight: 1f, minHeight: 70f, prefHeight: 78f);

            _catContainers = new GameObject[4];

            // 1. Rooms Tab (horizontal scroll of spacious room type cards)
            RectTransform roomsPane = CreateHorizontalScrollPane("RoomsPane", body, out _roomTypesContainer);
            _catContainers[(int)BuildCategory.Rooms] = roomsPane.gameObject;

            // 2. Facilities Tab
            RectTransform facPane = UiFactory.CreateRow("FacilitiesPane", body, 8f, TextAnchor.MiddleLeft, new RectOffset(10, 10, 6, 6));
            UiFactory.Stretch(facPane);
            _btnSelect = UiFactory.CreateButton("Tool_Select", facPane, "Select\n[Esc]", UiIcons.Select, UiTheme.BtnNeutral, UiTheme.TextPrimary, OnSelectClicked, 10, 108f, 56f, UiTheme.BorderBrassDim, FontStyle.Bold, 16f);
            _btnCorridor = UiFactory.CreateButton("Tool_Corridor", facPane, "Corridor\n1\u00D71", UiIcons.Corridor, UiTheme.BtnNeutral, UiTheme.TextPrimary, () => OnPlaceCategoryClicked(RoomCategory.Corridor), 10, 114f, 56f, UiTheme.BorderBrassDim, FontStyle.Bold, 16f);
            _btnReception = UiFactory.CreateButton("Tool_Reception", facPane, "Reception\n3\u00D73", UiIcons.Desk, UiTheme.BtnNeutral, UiTheme.TextPrimary, () => OnPlaceCategoryClicked(RoomCategory.Reception), 10, 122f, 56f, UiTheme.BorderBrassDim, FontStyle.Bold, 16f);
            _btnHousekeeping = UiFactory.CreateButton("Tool_HK", facPane, "HK Room\n2\u00D73", UiIcons.Broom, UiTheme.BtnNeutral, UiTheme.TextPrimary, () => OnPlaceCategoryClicked(RoomCategory.HousekeepingRoom), 10, 114f, 56f, UiTheme.BorderBrassDim, FontStyle.Bold, 16f);
            _btnStaffRoom = UiFactory.CreateButton("Tool_Staff", facPane, "Staff Rm\n3\u00D73", UiIcons.Coffee, UiTheme.BtnNeutral, UiTheme.TextPrimary, () => OnPlaceCategoryClicked(RoomCategory.StaffRoom), 10, 114f, 56f, UiTheme.BorderBrassDim, FontStyle.Bold, 16f);
            _btnElevator = UiFactory.CreateButton("Tool_Elevator", facPane, "Elevator\n[R&D]", UiIcons.ArrowUp, UiTheme.BtnDisabled, UiTheme.TextDisabled, () => OnResearchGatedCategoryClicked(RoomCategory.Elevator, _elevatorUnlocked), 10, 118f, 56f, UiTheme.BorderSubtle, FontStyle.Bold, 15f);
            _catContainers[(int)BuildCategory.Facilities] = facPane.gameObject;

            // 3. Amenities Tab
            RectTransform amenPane = UiFactory.CreateRow("AmenitiesPane", body, 10f, TextAnchor.MiddleLeft, new RectOffset(10, 10, 6, 6));
            UiFactory.Stretch(amenPane);
            _btnRestaurant = UiFactory.CreateButton("Tool_Restaurant", amenPane, "Restaurant\n4\u00D74 [R&D]", UiIcons.Coffee, UiTheme.BtnDisabled, UiTheme.TextDisabled, () => OnResearchGatedCategoryClicked(RoomCategory.Restaurant, _restaurantUnlocked), 10, 150f, 56f, UiTheme.BorderSubtle, FontStyle.Bold, 16f);
            _btnSpa = UiFactory.CreateButton("Tool_Spa", amenPane, "Thermal Spa\n4\u00D74 [R&D]", UiIcons.Star, UiTheme.BtnDisabled, UiTheme.TextDisabled, () => OnResearchGatedCategoryClicked(RoomCategory.Spa, _spaUnlocked), 10, 150f, 56f, UiTheme.BorderSubtle, FontStyle.Bold, 16f);
            Text amenHint = UiFactory.CreateLabel("AmenHint", amenPane, "Daily F&B / Spa revenue & guest satisfaction", 11, UiTheme.TextSecondary, TextAnchor.MiddleLeft, FontStyle.Italic);
            UiFactory.SetLayout(amenHint.gameObject, flexWidth: 1f, prefHeight: 24f);
            _catContainers[(int)BuildCategory.Amenities] = amenPane.gameObject;

            // 4. Plans Tab (inline saved blueprints scroll — no stray floating popup!)
            RectTransform plansPane = CreateHorizontalScrollPane("PlansPane", body, out _blueprintsContent);
            _catContainers[(int)BuildCategory.Plans] = plansPane.gameObject;

            _buildTrayGo.SetActive(false);
        }

        private static RectTransform CreateHorizontalScrollPane(string name, Transform parent, out RectTransform content)
        {
            RectTransform scrollRoot = UiFactory.CreateRect(name, parent);
            UiFactory.Stretch(scrollRoot, 8f, 4f, 8f, 4f);
            var sr = scrollRoot.gameObject.AddComponent<ScrollRect>();
            sr.horizontal = true;
            sr.vertical = false;
            sr.movementType = ScrollRect.MovementType.Clamped;

            RectTransform vp = UiFactory.CreateRect("Viewport", scrollRoot);
            UiFactory.Stretch(vp);
            vp.gameObject.AddComponent<RectMask2D>();
            UiFactory.AddImage(vp.gameObject, new Color(0f, 0f, 0f, 0f), true);

            content = UiFactory.CreateRect("Content", vp);
            content.anchorMin = new Vector2(0f, 0f);
            content.anchorMax = new Vector2(0f, 1f);
            content.pivot = new Vector2(0f, 0.5f);
            content.offsetMin = Vector2.zero;
            content.offsetMax = Vector2.zero;

            var hlg = content.gameObject.AddComponent<HorizontalLayoutGroup>();
            hlg.spacing = 6f;
            hlg.childAlignment = TextAnchor.MiddleLeft;
            hlg.childControlWidth = true;
            hlg.childControlHeight = true;
            hlg.childForceExpandWidth = false;
            hlg.childForceExpandHeight = true;
            hlg.padding = new RectOffset(2, 2, 4, 4);

            var csf = content.gameObject.AddComponent<ContentSizeFitter>();
            csf.horizontalFit = ContentSizeFitter.FitMode.PreferredSize;
            csf.verticalFit = ContentSizeFitter.FitMode.Unconstrained;

            sr.viewport = vp;
            sr.content = content;
            return scrollRoot;
        }

        private void SetCategory(BuildCategory cat)
        {
            _activeCategory = cat;
            if (_catContainers != null)
            {
                for (int i = 0; i < _catContainers.Length; i++)
                {
                    if (_catContainers[i] != null)
                    {
                        _catContainers[i].SetActive(i == (int)cat);
                    }
                }
            }

            if (_catTabButtons != null)
            {
                for (int i = 0; i < _catTabButtons.Length; i++)
                {
                    bool active = i == (int)cat;
                    UiFactory.SetButtonStyle(
                        _catTabButtons[i],
                        active ? UiTheme.AccentPrimary : UiTheme.BtnNeutral,
                        active ? UiTheme.TextDarkInk : UiTheme.TextSecondary,
                        active ? UiTheme.AccentGold : UiTheme.BorderSubtle);
                }
            }

            if (cat == BuildCategory.Plans && _root != null && _root.Game != null && _root.Game.HasActiveGame)
            {
                _lastBlueprintsSig = string.Empty;
                string sym = UiTheme.GetCurrencySymbol(_root.Game.GetKpiSummary().CurrencyCode);
                RebuildBlueprintsIfChanged(_root.Game.GetRoomTemplates(), sym);
            }
        }

        private void Update()
        {
            if (!_root.IsAnyModalOpen() && !SimulationHost.IsTextInputFocused() && Input.GetKeyDown(KeyCode.B))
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
                if (_buildTrayOpen)
                {
                    _buildTrayGo.transform.SetAsLastSibling();
                    if (_activeCategory == BuildCategory.Plans && _root != null && _root.Game != null && _root.Game.HasActiveGame)
                    {
                        _lastBlueprintsSig = string.Empty;
                        string sym = UiTheme.GetCurrencySymbol(_root.Game.GetKpiSummary().CurrencyCode);
                        RebuildBlueprintsIfChanged(_root.Game.GetRoomTemplates(), sym);
                    }
                }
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
            if (_activeCategory == BuildCategory.Plans)
            {
                SetCategory(BuildCategory.Rooms);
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
                if (_buildActiveDot != null) _buildActiveDot.gameObject.SetActive(false);
                return;
            }

            IReadOnlyList<RoomTypeViewDto> types = game.GetRoomTypesView();
            string sym = UiTheme.GetCurrencySymbol(game.GetKpiSummary().CurrencyCode);

            UpdateResearchGatedTools(game.GetResearchView());
            RebuildRoomTypesIfChanged(types, sym);
            UpdateToolHighlights(buildTool);

            bool toolActive = buildTool != null && buildTool.CurrentMode != BuildToolMode.Select;
            if (_buildActiveDot != null)
            {
                _buildActiveDot.color = (buildTool != null && buildTool.CurrentMode == BuildToolMode.Demolish)
                    ? UiTheme.Danger
                    : UiTheme.TextDarkInk;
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
            if (_catTabButtons != null && _catTabButtons.Length > (int)BuildCategory.Plans && _catTabButtons[(int)BuildCategory.Plans] != null)
            {
                UiFactory.SetButtonText(_catTabButtons[(int)BuildCategory.Plans], tmplCount > 0 ? ("Plans (" + tmplCount + ")") : "Plans");
            }

            if (_buildTrayOpen && _activeCategory == BuildCategory.Plans)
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
            StyleKeycap(
                _btnBuildToggle,
                _buildTrayOpen ? UiTheme.AccentGold : UiTheme.AccentPrimary,
                UiTheme.TextDarkInk,
                _buildTrayOpen ? UiTheme.TextPrimary : UiTheme.AccentGold);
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
                StyleKeycap(
                    _tabButtons[i],
                    active ? UiTheme.AccentPrimary : UiTheme.BtnNeutral,
                    active ? UiTheme.TextDarkInk : UiTheme.TextPrimary,
                    active ? UiTheme.AccentGold : UiTheme.BorderBrassDim);

                if (i < _tabAlertDots.Length && _tabAlertDots[i] != null)
                {
                    bool showDot = false;
                    Color dotCol = UiTheme.Danger;
                    switch (_dockTabs[i])
                    {
                        case ManagementTab.Finance: showDot = overdraft; dotCol = UiTheme.Danger; break;
                        case ManagementTab.Market: showDot = turnedAway; dotCol = UiTheme.Warning; break;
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
                        .Append('|').Append(t.MinBuildCost.ToString("0"))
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
                string sizeStr = rt.MinWidth + "\u00D7" + rt.MinHeight;
                string line2 = rt.IsUnlocked
                    ? sizeStr + " \u00B7 " + UiTheme.FormatMoney(rt.MinBuildCost, sym) + " \u00B7 " + rt.PlacedUnitCount + "/" + rt.TotalUnits
                    : "LOCKED (" + UiTheme.FormatTierShort(rt.UnlockTier) + ")";

                RoomTypeId capturedId = rt.Id;
                Button btn = UiFactory.CreateButton(
                    "RoomType_" + rt.Code,
                    _roomTypesContainer,
                    rt.Name + "\n" + line2,
                    UiIcons.Bed,
                    rt.IsUnlocked ? UiTheme.BtnNeutral : UiTheme.BtnDisabled,
                    rt.IsUnlocked ? UiTheme.TextPrimary : UiTheme.TextDisabled,
                    () => OnPlaceRoomTypeClicked(capturedId),
                    10,
                    168f,
                    58f,
                    rt.IsUnlocked ? UiTheme.BorderBrassDim : UiTheme.BorderSubtle,
                    FontStyle.Bold,
                    15f);

                btn.interactable = rt.IsUnlocked;
                UiTooltipTrigger.Attach(
                    btn.gameObject,
                    rt.Name,
                    "Size: " + sizeStr + " | Min Cost: " + UiTheme.FormatMoney(rt.MinBuildCost, sym) + "\nBase Rate: " + UiTheme.FormatMoney(rt.BaseNightlyPrice, sym) + "/n");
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
            if (_elevatorUnlocked) StyleTool(_btnElevator, mode == BuildToolMode.PlaceRoom && cat == RoomCategory.Elevator, false);
            if (_restaurantUnlocked) StyleTool(_btnRestaurant, mode == BuildToolMode.PlaceRoom && cat == RoomCategory.Restaurant, false);
            if (_spaUnlocked) StyleTool(_btnSpa, mode == BuildToolMode.PlaceRoom && cat == RoomCategory.Spa, false);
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
                UiFactory.SetButtonStyle(btn, UiTheme.AccentPrimary, UiTheme.TextDarkInk, UiTheme.AccentGold);
            }
            else
            {
                UiFactory.SetButtonStyle(btn, UiTheme.BtnNeutral, UiTheme.TextPrimary, UiTheme.BorderBrassDim);
            }
        }

        private void OnSelectClicked()
        {
            if (_root.BuildTool != null) _root.BuildTool.SetSelectMode();
            UpdateToolHighlights(_root.BuildTool);
        }

        private void OnPlaceCategoryClicked(RoomCategory category)
        {
            if (_root.BuildTool != null) _root.BuildTool.SetPlaceRoomMode(category);
            UpdateToolHighlights(_root.BuildTool);
        }

        private void OnResearchGatedCategoryClicked(RoomCategory category, bool unlocked)
        {
            if (!unlocked)
            {
                _root.OpenResearchTab();
                return;
            }

            OnPlaceCategoryClicked(category);
        }

        private void UpdateResearchGatedTools(ResearchViewDto research)
        {
            string elevName = "Structural Core II";
            string restName = "Bistro Kitchen Standards";
            string spaName = "Thermal Spa Engineering";
            bool elevDone = false;
            bool restDone = false;
            bool spaDone = false;

            if (research != null && research.Nodes != null)
            {
                for (int i = 0; i < research.Nodes.Count; i++)
                {
                    ResearchNodeDto n = research.Nodes[i];
                    if (string.Equals(n.Id, "arch_floor_2", System.StringComparison.OrdinalIgnoreCase))
                    {
                        elevDone = n.IsCompleted;
                        if (!string.IsNullOrEmpty(n.Name)) elevName = n.Name;
                    }
                    else if (string.Equals(n.Id, "amenity_restaurant", System.StringComparison.OrdinalIgnoreCase))
                    {
                        restDone = n.IsCompleted;
                        if (!string.IsNullOrEmpty(n.Name)) restName = n.Name;
                    }
                    else if (string.Equals(n.Id, "amenity_spa", System.StringComparison.OrdinalIgnoreCase))
                    {
                        spaDone = n.IsCompleted;
                        if (!string.IsNullOrEmpty(n.Name)) spaName = n.Name;
                    }
                }
            }

            _elevatorUnlocked = elevDone;
            _restaurantUnlocked = restDone;
            _spaUnlocked = spaDone;

            string sig = (elevDone ? "1" : "0") + (restDone ? "1" : "0") + (spaDone ? "1" : "0");
            if (sig == _lastResearchGateSig) return;
            _lastResearchGateSig = sig;

            ApplyResearchGateVisual(_btnElevator, "Elevator", "2\u00D72", elevDone, elevName);
            ApplyResearchGateVisual(_btnRestaurant, "Restaurant", "4\u00D74", restDone, restName);
            ApplyResearchGateVisual(_btnSpa, "Thermal Spa", "4\u00D74", spaDone, spaName);
        }

        private static void ApplyResearchGateVisual(Button btn, string label, string sizeHint, bool unlocked, string requiredNodeName)
        {
            if (btn == null) return;
            if (unlocked)
            {
                UiFactory.SetButtonText(btn, label + "\n" + sizeHint);
                UiFactory.SetButtonStyle(btn, UiTheme.BtnNeutral, UiTheme.TextPrimary, UiTheme.BorderBrassDim);
                UiTooltipTrigger.Attach(btn.gameObject, label, "Place " + label + " (" + sizeHint + ")");
            }
            else
            {
                UiFactory.SetButtonText(btn, label + "\n" + sizeHint + " [R&D]");
                UiFactory.SetButtonStyle(btn, UiTheme.BtnDisabled, UiTheme.TextDisabled, UiTheme.BorderSubtle);
                UiTooltipTrigger.Attach(btn.gameObject, label + " (Locked)", "Requires Research: " + requiredNodeName + "\nClick to open Research.");
            }
        }

        private void OnPlaceRoomTypeClicked(RoomTypeId typeId)
        {
            if (_root.BuildTool != null) _root.BuildTool.SetPlaceRoomMode(RoomCategory.GuestRoom, typeId);
            UpdateToolHighlights(_root.BuildTool);
        }

        private void OnDemolishClicked()
        {
            if (_root.BuildTool != null) _root.BuildTool.SetDemolishMode();
            UpdateToolHighlights(_root.BuildTool);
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
            if (_root.Game == null || !_root.Game.CanUndo) return;
            CommandResult res = _root.Game.UndoBuildAction();
            if (!res.IsSuccess) _root.ShowToast(res.ErrorMessage, ToastSeverity.Error);
            else _root.NotifyStateChanged();
        }

        private void OnRedoClicked()
        {
            if (_root.Game == null || !_root.Game.CanRedo) return;
            CommandResult res = _root.Game.RedoBuildAction();
            if (!res.IsSuccess) _root.ShowToast(res.ErrorMessage, ToastSeverity.Error);
            else _root.NotifyStateChanged();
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
                Text empty = UiFactory.CreateLabel("Empty", _blueprintsContent, "No saved blueprints yet. Select a room and click Save Template.", 11, UiTheme.TextMuted, TextAnchor.MiddleLeft, FontStyle.Italic);
                UiFactory.SetLayout(empty.gameObject, minWidth: 420f, prefWidth: 460f, prefHeight: 50f);
                return;
            }

            for (int i = 0; i < templates.Count; i++)
            {
                RoomBlueprintDto bp = templates[i];
                Guid bpId = bp.Id;
                string bpName = bp.Name;

                RectTransform card = UiFactory.CreateCard("Bp_" + i, _blueprintsContent, UiTheme.BgCard, UiTheme.BorderBrassDim, new RectOffset(8, 8, 5, 5), 3f, horizontal: false);
                UiFactory.SetLayout(card.gameObject, minWidth: 196f, prefWidth: 204f, minHeight: 58f, prefHeight: 58f);

                RectTransform top = UiFactory.CreateRow("Top", card, 4f);
                Text nameLbl = UiFactory.CreateLabel("Name", top, bp.Name, 10, UiTheme.TextPrimary, TextAnchor.MiddleLeft, FontStyle.Bold);
                UiFactory.SetLayout(nameLbl.gameObject, flexWidth: 1f, prefHeight: 16f);
                Text sizeLbl = UiFactory.CreateLabel("Size", top, bp.Width + "\u00D7" + bp.Height, 9, UiTheme.AccentGold, TextAnchor.MiddleRight, FontStyle.Bold);
                UiFactory.SetLayout(sizeLbl.gameObject, minWidth: 28f, prefHeight: 16f);

                RectTransform btnRow = UiFactory.CreateRow("Btns", card, 4f);
                Button placeBtn = UiFactory.CreateButton("Place", btnRow, "Apply (" + UiTheme.FormatMoney(bp.EstimatedCost, sym) + ")", UiTheme.SuccessBtn, UiTheme.TextPrimary, () =>
                {
                    if (_root.BuildTool != null)
                    {
                        _root.BuildTool.SetPlaceBlueprintMode(bpId);
                        _root.ShowToast("Placing blueprint '" + bpName + "' (R rotate, Esc cancel).", ToastSeverity.Info, 3.0f);
                    }
                }, 9, 0f, 22f, UiTheme.Success, FontStyle.Bold);
                UiFactory.SetLayout(placeBtn.gameObject, flexWidth: 1f);

                UiFactory.CreateButton("Del", btnRow, "Del", UiTheme.DangerBg, UiTheme.Danger, () =>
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
                }, 9, 36f, 22f, UiTheme.Danger, FontStyle.Bold);
            }
        }
    }
}