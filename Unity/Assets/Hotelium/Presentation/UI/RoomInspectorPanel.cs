using Hotelium.Application.Commands;
using Hotelium.Application.Common;
using Hotelium.Application.Queries;
using Hotelium.Domain.Common;
using UnityEngine;
using UnityEngine.UI;

namespace Hotelium.Presentation.UI
{
    /// <summary>
    /// Contextual card shown when a placed room is selected via <see cref="Build.BuildToolController"/>.
    /// Displays connectivity, unit cleanliness/maintenance/occupancy, Emergency Repair, and Demolish controls.
    /// </summary>
    public sealed class RoomInspectorPanel : MonoBehaviour
    {
        private HoteliumUiRoot _root;
        private GameObject _panelGo;

        private Text _titleLabel;
        private RectTransform _categoryBadge;
        private Text _boundsLabel;
        private RectTransform _connBadge;
        private Text _costLabel;

        private GameObject _unitSection;
        private Text _roomTypeLabel;
        private Text _conditionLabel;
        private Text _maintenanceLabel;
        private RectTransform _wearBar;
        private Text _wearText;
        private Text _occupancyLabel;
        private Text _tagsLabel;

        private Button _btnEmergencyRepair;
        private Button _btnDemolish;

        private PlacedRoomId? _currentRoomId;
        private UnitId? _currentUnitId;

        public void Initialize(HoteliumUiRoot root, RectTransform parent)
        {
            _root = root;

            RectTransform panel = UiFactory.CreatePanel("RoomInspectorPanel", parent, UiTheme.BgPanelSolid, UiTheme.BorderStrong, 1f);
            panel.anchorMin = new Vector2(0f, 0f);
            panel.anchorMax = new Vector2(0f, 0f);
            panel.pivot = new Vector2(0f, 0f);
            panel.sizeDelta = new Vector2(UiTheme.InspectorWidth, 310f);
            panel.anchoredPosition = new Vector2(12f, UiTheme.BottomTotalHeight + 12f);
            _panelGo = panel.gameObject;

            RectTransform fill = UiFactory.GetPanelFill(panel);
            var vlg = fill.gameObject.AddComponent<VerticalLayoutGroup>();
            vlg.padding = new RectOffset(10, 10, 8, 10);
            vlg.spacing = 6f;
            vlg.childAlignment = TextAnchor.UpperLeft;
            vlg.childControlWidth = true;
            vlg.childControlHeight = true;
            vlg.childForceExpandWidth = true;
            vlg.childForceExpandHeight = false;

            // Header
            RectTransform headerRow = UiFactory.CreateRow("Header", fill, 6f);
            _titleLabel = UiFactory.CreateLabel("Title", headerRow, "Room", UiTheme.FontSubtitle, UiTheme.TextPrimary, TextAnchor.MiddleLeft, FontStyle.Bold);
            UiFactory.SetLayout(_titleLabel.gameObject, flexWidth: 1f, prefHeight: 24f);
            _categoryBadge = UiFactory.CreateBadge("CatBadge", headerRow, "Guest", UiTheme.AccentSoft, UiTheme.Info, 10, 20f);
            UiFactory.CreateButton("Close", headerRow, "X", UiTheme.BtnNeutral, UiTheme.TextSecondary, OnCloseClicked, 11, 26f, 24f);

            UiFactory.CreateDivider(fill);

            // Common info
            RectTransform metaRow = UiFactory.CreateRow("Meta", fill, 6f);
            _boundsLabel = UiFactory.CreateLabel("Bounds", metaRow, "0x0", UiTheme.FontSmall, UiTheme.TextSecondary);
            UiFactory.SetLayout(_boundsLabel.gameObject, flexWidth: 1f, prefHeight: 20f);
            _connBadge = UiFactory.CreateBadge("ConnBadge", metaRow, "Connected", UiTheme.SuccessBg, UiTheme.Success, 10, 20f);

            _costLabel = UiFactory.CreateLabel("Costs", fill, string.Empty, UiTheme.FontCaption, UiTheme.TextMuted);
            UiFactory.SetLayout(_costLabel.gameObject, prefHeight: 16f);

            // Guest room unit section
            RectTransform unitCol = UiFactory.CreateColumn("UnitSection", fill, 4f);
            _unitSection = unitCol.gameObject;

            UiFactory.CreateDivider(unitCol);

            _roomTypeLabel = UiFactory.CreateLabel("RoomType", unitCol, string.Empty, UiTheme.FontSmall, UiTheme.TextPrimary, TextAnchor.MiddleLeft, FontStyle.Bold);
            UiFactory.SetLayout(_roomTypeLabel.gameObject, prefHeight: 18f);

            _conditionLabel = UiFactory.CreateLabel("Condition", unitCol, string.Empty, UiTheme.FontSmall, UiTheme.TextSecondary);
            UiFactory.SetLayout(_conditionLabel.gameObject, prefHeight: 18f);

            _maintenanceLabel = UiFactory.CreateLabel("Maintenance", unitCol, string.Empty, UiTheme.FontSmall, UiTheme.TextSecondary);
            UiFactory.SetLayout(_maintenanceLabel.gameObject, prefHeight: 18f);

            RectTransform wearRow = UiFactory.CreateRow("WearRow", unitCol, 6f);
            _wearText = UiFactory.CreateLabel("WearText", wearRow, "Wear 0%", UiTheme.FontCaption, UiTheme.TextMuted);
            UiFactory.SetLayout(_wearText.gameObject, minWidth: 68f, prefHeight: 16f);
            _wearBar = UiFactory.CreateProgressBar("WearBar", wearRow, 0f, UiTheme.Success, 8f);

            _occupancyLabel = UiFactory.CreateLabel("Occupancy", unitCol, string.Empty, UiTheme.FontSmall, UiTheme.TextSecondary);
            UiFactory.SetLayout(_occupancyLabel.gameObject, prefHeight: 18f);

            _tagsLabel = UiFactory.CreateLabel("Tags", unitCol, string.Empty, UiTheme.FontCaption, UiTheme.TextMuted, TextAnchor.UpperLeft, FontStyle.Normal, wrap: true);
            UiFactory.SetLayout(_tagsLabel.gameObject, prefHeight: 28f);

            RectTransform spacer = UiFactory.CreateRect("Spacer", fill);
            UiFactory.SetLayout(spacer.gameObject, flexHeight: 1f);

            // Action buttons
            _btnEmergencyRepair = UiFactory.CreateButton(
                "EmergencyRepair",
                fill,
                "Emergency Repair",
                UiTheme.WarningBtn,
                UiTheme.TextPrimary,
                OnEmergencyRepairClicked,
                12,
                0f,
                30f,
                UiTheme.Warning);

            _btnDemolish = UiFactory.CreateButton(
                "Demolish",
                fill,
                "Demolish Room",
                UiTheme.DangerBtn,
                UiTheme.TextPrimary,
                OnDemolishClicked,
                12,
                0f,
                30f,
                UiTheme.Danger);

            _panelGo.SetActive(false);
        }

        public void Refresh(IGameApplicationService game, PlacedRoomId? selectedId)
        {
            if (game == null || !game.HasActiveGame || !selectedId.HasValue)
            {
                _currentRoomId = null;
                _currentUnitId = null;
                _panelGo.SetActive(false);
                return;
            }

            RoomDetailDto detail = game.GetRoomDetails(selectedId.Value);
            if (detail == null || detail.Room == null)
            {
                _currentRoomId = null;
                _currentUnitId = null;
                _panelGo.SetActive(false);
                return;
            }

            PlacedRoomDto r = detail.Room;
            _currentRoomId = r.Id;
            _currentUnitId = r.LinkedUnitId;
            _panelGo.SetActive(true);

            string sym = UiTheme.GetCurrencySymbol(detail.CurrencyCode);
            _titleLabel.text = string.IsNullOrEmpty(r.Label) ? UiTheme.FormatRoomCategory(r.Category) : r.Label;
            UiFactory.SetBadgeText(_categoryBadge, UiTheme.FormatRoomCategory(r.Category), UiTheme.AccentSoft, UiTheme.Info);

            _boundsLabel.text = r.Width + "\u00D7" + r.Height + " (" + (r.Width * r.Height) + " tiles) @ " + r.X + "," + r.Y;
            if (r.Category == RoomCategory.Corridor)
            {
                UiFactory.SetBadgeText(_connBadge, r.IsConnectedToEntrance ? "Linked" : "Isolated", r.IsConnectedToEntrance ? UiTheme.SuccessBg : UiTheme.DangerBg, r.IsConnectedToEntrance ? UiTheme.Success : UiTheme.Danger);
            }
            else
            {
                UiFactory.SetBadgeText(_connBadge, r.IsConnectedToReception ? "Connected" : "Disconnected!", r.IsConnectedToReception ? UiTheme.SuccessBg : UiTheme.DangerBg, r.IsConnectedToReception ? UiTheme.Success : UiTheme.Danger);
            }

            _costLabel.text = "Build: " + UiTheme.FormatMoney(r.BuildCostPaid, sym) + "  \u00B7  Refund: " + UiTheme.FormatMoney(r.DemolishRefund, sym);

            bool isGuest = r.Category == RoomCategory.GuestRoom;
            _unitSection.SetActive(isGuest);

            bool needsRepair = false;
            if (isGuest)
            {
                string rateText = detail.NightlyRate.HasValue ? (" \u00B7 " + UiTheme.FormatMoney(detail.NightlyRate.Value, sym) + "/n") : string.Empty;
                _roomTypeLabel.text = r.RoomTypeName + rateText + (detail.MaxOccupancy.HasValue ? (" \u00B7 Max " + detail.MaxOccupancy.Value) : string.Empty);

                UnitCondition cond = r.Condition ?? UnitCondition.Clean;
                _conditionLabel.text = "Condition: " + cond;
                _conditionLabel.color = cond == UnitCondition.Clean
                    ? UiTheme.Success
                    : (cond == UnitCondition.Dirty ? UiTheme.Warning : UiTheme.Info);

                MaintenanceState maint = r.Maintenance ?? MaintenanceState.None;
                _maintenanceLabel.text = "Maintenance: " + maint + (r.IsBookable ? " (Bookable)" : " (Not Bookable)");
                _maintenanceLabel.color = maint == MaintenanceState.None ? UiTheme.TextSecondary : UiTheme.Danger;
                needsRepair = maint != MaintenanceState.None && r.LinkedUnitId.HasValue;

                float wearNorm = Mathf.Clamp01(r.WearLevel / 100f);
                _wearText.text = "Wear " + r.WearLevel.ToString("0") + "%";
                Color wearColor = wearNorm < 0.45f ? UiTheme.Success : (wearNorm < 0.75f ? UiTheme.Warning : UiTheme.Danger);
                UiFactory.SetProgressBarValue(_wearBar, wearNorm, wearColor);

                if (r.IsOccupied)
                {
                    _occupancyLabel.text = "Occupied: " + (string.IsNullOrEmpty(detail.CurrentGuestName) ? "In-House Guest" : detail.CurrentGuestName);
                    _occupancyLabel.color = UiTheme.Info;
                }
                else
                {
                    _occupancyLabel.text = "Vacant";
                    _occupancyLabel.color = UiTheme.TextMuted;
                }

                _tagsLabel.text = detail.AttributeTags != null && detail.AttributeTags.Count > 0
                    ? "Tags: " + string.Join(", ", detail.AttributeTags)
                    : "Tags: None";
            }

            _btnEmergencyRepair.gameObject.SetActive(isGuest && needsRepair);
            _btnEmergencyRepair.interactable = needsRepair;

            _btnDemolish.interactable = !r.IsOccupied;
            UiFactory.SetButtonText(_btnDemolish, r.IsOccupied
                ? "Cannot Demolish (Occupied)"
                : "Demolish (+" + UiTheme.FormatMoney(r.DemolishRefund, sym) + ")");
        }

        private void OnEmergencyRepairClicked()
        {
            if (!_currentUnitId.HasValue || _root.Game == null) return;
            CommandResult res = _root.Game.TriggerEmergencyRepair(_currentUnitId.Value);
            if (!res.IsSuccess)
            {
                _root.ShowToast(res.ErrorMessage, ToastSeverity.Error);
            }
            else
            {
                _root.ShowToast("Emergency repair completed!", ToastSeverity.Success);
                _root.NotifyStateChanged();
            }
        }

        private void OnDemolishClicked()
        {
            if (!_currentRoomId.HasValue || _root.Game == null) return;
            CommandResult<DemolishRoomResultDto> res = _root.Game.DemolishRoom(new DemolishRoomCommand(_currentRoomId.Value));
            if (!res.IsSuccess)
            {
                _root.ShowToast(res.ErrorMessage, ToastSeverity.Error);
            }
            else
            {
                string sym = UiTheme.GetCurrencySymbol(res.Value.CurrencyCode);
                _root.ShowToast("Demolished (+" + UiTheme.FormatMoney(res.Value.RefundAmount, sym) + " refund).", ToastSeverity.Info);
                if (_root.BuildTool != null) _root.BuildTool.ClearSelection();
                _root.NotifyStateChanged();
            }
        }

        private void OnCloseClicked()
        {
            if (_root.BuildTool != null)
            {
                _root.BuildTool.ClearSelection();
            }

            _panelGo.SetActive(false);
        }
    }
}
