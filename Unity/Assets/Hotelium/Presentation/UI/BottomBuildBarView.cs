using System.Collections.Generic;
using Hotelium.Application.Common;
using Hotelium.Application.Queries;
using Hotelium.Domain.Building;
using Hotelium.Domain.Common;
using Hotelium.Presentation.Build;
using UnityEngine;
using UnityEngine.UI;

namespace Hotelium.Presentation.UI
{
    /// <summary>
    /// Bottom dock housing Select, operational room blueprints, dynamic Guest RoomType buttons
    /// (with base rates & lock badges), Demolish, Rotate/Door controls, and live ghost readout.
    /// </summary>
    public sealed class BottomBuildBarView : MonoBehaviour
    {
        private HoteliumUiRoot _root;
        private Text _ghostReadoutLabel;

        private Button _btnSelect;
        private Button _btnCorridor;
        private Button _btnReception;
        private Button _btnHousekeeping;
        private Button _btnStaffRoom;
        private Button _btnDemolish;
        private Button _btnRotate;
        private Button _btnDoor;

        private Transform _roomTypesContainer;
        private readonly List<RoomTypeButtonEntry> _roomTypeButtons = new List<RoomTypeButtonEntry>();
        private string _lastRoomTypesSignature = string.Empty;

        private sealed class RoomTypeButtonEntry
        {
            public RoomTypeId Id;
            public bool IsUnlocked;
            public Button Button;
        }

        public void Initialize(HoteliumUiRoot root, RectTransform parent)
        {
            _root = root;

            RectTransform dockRoot = UiFactory.CreateRect("BottomBuildBar", parent);
            dockRoot.anchorMin = new Vector2(0f, 0f);
            dockRoot.anchorMax = new Vector2(1f, 0f);
            dockRoot.pivot = new Vector2(0.5f, 0f);
            dockRoot.sizeDelta = new Vector2(0f, UiTheme.BottomTotalHeight);
            dockRoot.anchoredPosition = Vector2.zero;

            // Live hint & ghost status strip above dock
            RectTransform hintPanel = UiFactory.CreatePanel("HintStrip", dockRoot, UiTheme.BgOverlayStrip, UiTheme.BorderSubtle, 1f, true, 4, false);
            hintPanel.anchorMin = new Vector2(0f, 1f);
            hintPanel.anchorMax = new Vector2(1f, 1f);
            hintPanel.pivot = new Vector2(0.5f, 1f);
            hintPanel.sizeDelta = new Vector2(0f, UiTheme.BottomHintHeight);
            hintPanel.anchoredPosition = Vector2.zero;

            RectTransform hintFill = UiFactory.GetPanelFill(hintPanel);
            var hintHlg = hintFill.gameObject.AddComponent<HorizontalLayoutGroup>();
            hintHlg.padding = new RectOffset(14, 14, 0, 0);
            hintHlg.spacing = 12f;
            hintHlg.childAlignment = TextAnchor.MiddleLeft;
            hintHlg.childControlWidth = true;
            hintHlg.childControlHeight = true;
            hintHlg.childForceExpandWidth = false;
            hintHlg.childForceExpandHeight = true;

            Text hintText = UiFactory.CreateLabel(
                "ControlsHint",
                hintFill,
                "LMB: Select / Drag Build  \u00B7  RMB / MMB: Pan  \u00B7  Q/E: Rotate Cam  \u00B7  R: Rotate Room  \u00B7  Tab: Door Side  \u00B7  Space: Pause",
                UiTheme.FontCaption,
                UiTheme.TextMuted);
            UiFactory.SetLayout(hintText.gameObject, flexWidth: 1f);

            _ghostReadoutLabel = UiFactory.CreateLabel(
                "GhostReadout",
                hintFill,
                string.Empty,
                UiTheme.FontSmall,
                UiTheme.Info,
                TextAnchor.MiddleRight,
                FontStyle.Bold);
            UiFactory.SetLayout(_ghostReadoutLabel.gameObject, minWidth: 320f, prefWidth: 460f);

            // Main build bar (bottom 70px)
            RectTransform mainPanel = UiFactory.CreatePanel("BuildButtons", dockRoot, UiTheme.BgPanelSolid, UiTheme.BorderSubtle, 1f, true, 4, false);
            mainPanel.anchorMin = new Vector2(0f, 0f);
            mainPanel.anchorMax = new Vector2(1f, 0f);
            mainPanel.pivot = new Vector2(0.5f, 0f);
            mainPanel.sizeDelta = new Vector2(0f, UiTheme.BottomBarHeight);
            mainPanel.anchoredPosition = Vector2.zero;

            RectTransform mainFill = UiFactory.GetPanelFill(mainPanel);
            var hlg = mainFill.gameObject.AddComponent<HorizontalLayoutGroup>();
            hlg.padding = new RectOffset(10, 10, 6, 6);
            hlg.spacing = 6f;
            hlg.childAlignment = TextAnchor.MiddleLeft;
            hlg.childControlWidth = true;
            hlg.childControlHeight = true;
            hlg.childForceExpandWidth = false;
            hlg.childForceExpandHeight = true;

            // Core tools with crisp flat procedural icons
            _btnSelect = UiFactory.CreateButton("Tool_Select", mainFill, "Select\n[Esc]", UiIcons.Select, UiTheme.BtnNeutral, UiTheme.TextPrimary, OnSelectClicked, 10, 74f, 56f, null, FontStyle.Bold, 17f);
            _btnCorridor = UiFactory.CreateButton("Tool_Corridor", mainFill, "Corridor\n1\u00D71", UiIcons.Corridor, UiTheme.BtnNeutral, UiTheme.TextPrimary, () => OnPlaceCategoryClicked(RoomCategory.Corridor), 10, 82f, 56f, null, FontStyle.Bold, 17f);
            _btnReception = UiFactory.CreateButton("Tool_Reception", mainFill, "Reception\n3\u00D73", UiIcons.Desk, UiTheme.BtnNeutral, UiTheme.TextPrimary, () => OnPlaceCategoryClicked(RoomCategory.Reception), 10, 88f, 56f, null, FontStyle.Bold, 17f);
            _btnHousekeeping = UiFactory.CreateButton("Tool_HK", mainFill, "Housekeep\n2\u00D73", UiIcons.Broom, UiTheme.BtnNeutral, UiTheme.TextPrimary, () => OnPlaceCategoryClicked(RoomCategory.HousekeepingRoom), 10, 90f, 56f, null, FontStyle.Bold, 17f);
            _btnStaffRoom = UiFactory.CreateButton("Tool_Staff", mainFill, "Staff Rm\n3\u00D73", UiIcons.Coffee, UiTheme.BtnNeutral, UiTheme.TextPrimary, () => OnPlaceCategoryClicked(RoomCategory.StaffRoom), 10, 84f, 56f, null, FontStyle.Bold, 17f);

            UiFactory.CreateDivider(mainFill, UiTheme.BorderStrong, 1f, false);

            // Dynamic scrollable horizontal guest room types container
            RectTransform rtScrollRoot = UiFactory.CreateRect("RoomTypesScroll", mainFill);
            UiFactory.SetLayout(rtScrollRoot.gameObject, flexWidth: 1f, minWidth: 260f, prefHeight: 54f);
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
            rtHlg.spacing = 6f;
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

            UiFactory.CreateDivider(mainFill, UiTheme.BorderStrong, 1f, false);

            // Right utility actions
            _btnRotate = UiFactory.CreateButton("Tool_Rotate", mainFill, "Rotate\n[R]", UiIcons.Rotate, UiTheme.BtnNeutral, UiTheme.TextSecondary, OnRotateClicked, 10, 68f, 56f, null, FontStyle.Bold, 17f);
            _btnDoor = UiFactory.CreateButton("Tool_Door", mainFill, "Door\n[Tab]", UiIcons.Door, UiTheme.BtnNeutral, UiTheme.TextSecondary, OnCycleDoorClicked, 10, 66f, 56f, null, FontStyle.Bold, 17f);
            _btnDemolish = UiFactory.CreateButton("Tool_Demolish", mainFill, "Demolish\n50% Ref.", UiIcons.Trash, UiTheme.DangerBg, UiTheme.Danger, OnDemolishClicked, 10, 86f, 56f, UiTheme.Danger, FontStyle.Bold, 17f);
        }

        public void Refresh(IGameApplicationService game, BuildToolController buildTool)
        {
            if (game == null || !game.HasActiveGame)
            {
                if (_roomTypeButtons.Count > 0)
                {
                    UiFactory.ClearChildren(_roomTypesContainer);
                    _roomTypeButtons.Clear();
                    _lastRoomTypesSignature = string.Empty;
                }

                return;
            }

            IReadOnlyList<RoomTypeViewDto> types = game.GetRoomTypesView();
            string sym = UiTheme.GetCurrencySymbol(game.GetKpiSummary().CurrencyCode);

            RebuildRoomTypesIfChanged(types, sym);
            UpdateToolHighlights(buildTool);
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
            if (sig == _lastRoomTypesSignature)
            {
                return;
            }

            _lastRoomTypesSignature = sig;
            UiFactory.ClearChildren(_roomTypesContainer);
            _roomTypeButtons.Clear();

            if (types == null) return;
            for (int i = 0; i < types.Count; i++)
            {
                RoomTypeViewDto rt = types[i];
                string shortName = rt.Name.Length > 14 ? rt.Name.Substring(0, 14) : rt.Name;
                string line2 = rt.IsUnlocked
                    ? UiTheme.FormatMoney(rt.BaseNightlyPrice, sym) + "/n \u00B7 " + rt.PlacedUnitCount + "/" + rt.TotalUnits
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
                    130f,
                    56f,
                    UiTheme.BorderSubtle,
                    FontStyle.Bold,
                    17f);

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
            if (_root.BuildTool != null)
            {
                _root.BuildTool.RotateOrientation();
            }
        }

        private void OnCycleDoorClicked()
        {
            if (_root.BuildTool != null)
            {
                _root.BuildTool.CycleDoorSide();
            }
        }
    }
}
