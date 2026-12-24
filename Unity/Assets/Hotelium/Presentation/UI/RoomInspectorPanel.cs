using System.Collections.Generic;
using System.Text;
using Hotelium.Application.Commands;
using Hotelium.Application.Common;
using Hotelium.Application.Queries;
using Hotelium.Domain.Common;
using UnityEngine;
using UnityEngine.UI;

namespace Hotelium.Presentation.UI
{
    /// <summary>
    /// Contextual card shown when a placed room is selected.
    /// Displays Room Quality score &amp; tofu-safe 5-block star meter, Cleanliness/Maintenance/Wear bars,
    /// Connectivity, Occupant, Equipment/Decor Shop (Buy / Sell 50%), Emergency Repair, Focus, and Demolish.
    /// </summary>
    public sealed class RoomInspectorPanel : MonoBehaviour
    {
        private HoteliumUiRoot _root;
        private RectTransform _panelRt;
        private GameObject _panelGo;

        private Text _titleLabel;
        private RectTransform _categoryBadge;
        private Text _boundsLabel;
        private RectTransform _connBadge;
        private Text _costLabel;

        private RectTransform _starMeter;
        private Text _qualityScoreText;

        private GameObject _unitSection;
        private Text _roomTypeLabel;
        private Text _cleanText;
        private RectTransform _cleanBar;
        private Text _maintText;
        private RectTransform _maintBar;
        private Text _wearText;
        private RectTransform _wearBar;
        private Text _occupancyLabel;

        private GameObject _shopSection;
        private RectTransform _shopListContent;
        private string _lastShopSig = string.Empty;

        private Button _btnEmergencyRepair;
        private Button _btnDemolish;

        private PlacedRoomId? _currentRoomId;
        private UnitId? _currentUnitId;
        private int _anchorTileX;
        private int _anchorTileY;

        public bool IsOpen { get { return _panelGo != null && _panelGo.activeSelf; } }

        public void Initialize(HoteliumUiRoot root, RectTransform parent)
        {
            _root = root;

            _panelRt = UiFactory.CreatePanel("RoomInspectorPanel", parent, UiTheme.BgPanelSolid, UiTheme.BorderStrong, 1f, true, 10, true);
            _panelRt.anchorMin = new Vector2(0f, 0f);
            _panelRt.anchorMax = new Vector2(0f, 0f);
            _panelRt.pivot = new Vector2(0f, 0f);
            _panelRt.sizeDelta = new Vector2(UiTheme.InspectorWidth, 480f);
            _panelRt.anchoredPosition = new Vector2(12f, UiTheme.BottomTotalHeight + UiTheme.EventTickerExpandedHeight + 16f);
            _panelGo = _panelRt.gameObject;

            RectTransform fill = UiFactory.GetPanelFill(_panelRt);
            var vlg = fill.gameObject.AddComponent<VerticalLayoutGroup>();
            vlg.padding = new RectOffset(10, 10, 8, 8);
            vlg.spacing = 5f;
            vlg.childAlignment = TextAnchor.UpperLeft;
            vlg.childControlWidth = true;
            vlg.childControlHeight = true;
            vlg.childForceExpandWidth = true;
            vlg.childForceExpandHeight = false;

            // Header
            RectTransform headerRow = UiFactory.CreateRow("Header", fill, 5f);
            _titleLabel = UiFactory.CreateLabel("Title", headerRow, "Room", UiTheme.FontSubtitle, UiTheme.TextPrimary, TextAnchor.MiddleLeft, FontStyle.Bold);
            UiFactory.SetLayout(_titleLabel.gameObject, flexWidth: 1f, prefHeight: 22f);
            _categoryBadge = UiFactory.CreateBadge("CatBadge", headerRow, "Guest", UiTheme.AccentSoft, UiTheme.Info, 9, 18f);
            UiFactory.CreateButton("Focus", headerRow, "Focus", UiTheme.BtnNeutral, UiTheme.TextSecondary, OnFocusClicked, 10, 46f, 22f);
            UiFactory.CreateButton("Close", headerRow, "X", UiTheme.BtnNeutral, UiTheme.TextSecondary, OnCloseClicked, 11, 24f, 22f);

            UiFactory.CreateDivider(fill);

            // Quality stars + Connectivity
            RectTransform qualityRow = UiFactory.CreateRow("QualityRow", fill, 6f);
            _starMeter = UiTheme.CreateStarRatingMeter("StarMeter", qualityRow, 3, 5, 11f, 3f);
            _qualityScoreText = UiFactory.CreateLabel("QualScore", qualityRow, "Q 50 (3/5)", UiTheme.FontCaption, UiTheme.Gold, TextAnchor.MiddleLeft, FontStyle.Bold);
            UiFactory.SetLayout(_qualityScoreText.gameObject, flexWidth: 1f, prefHeight: 18f);
            _connBadge = UiFactory.CreateBadge("ConnBadge", qualityRow, "Connected", UiTheme.SuccessBg, UiTheme.Success, 9, 18f);

            RectTransform metaRow = UiFactory.CreateRow("Meta", fill, 6f);
            _boundsLabel = UiFactory.CreateLabel("Bounds", metaRow, "0x0", UiTheme.FontCaption, UiTheme.TextSecondary);
            UiFactory.SetLayout(_boundsLabel.gameObject, flexWidth: 1f, prefHeight: 15f);
            _costLabel = UiFactory.CreateLabel("Costs", metaRow, string.Empty, UiTheme.FontCaption, UiTheme.TextMuted, TextAnchor.MiddleRight);
            UiFactory.SetLayout(_costLabel.gameObject, minWidth: 145f, prefWidth: 165f, prefHeight: 15f);

            // Guest room unit section
            RectTransform unitCol = UiFactory.CreateColumn("UnitSection", fill, 3f);
            _unitSection = unitCol.gameObject;

            UiFactory.CreateDivider(unitCol);

            _roomTypeLabel = UiFactory.CreateLabel("RoomType", unitCol, string.Empty, UiTheme.FontSmall, UiTheme.TextPrimary, TextAnchor.MiddleLeft, FontStyle.Bold);
            UiFactory.SetLayout(_roomTypeLabel.gameObject, prefHeight: 17f);

            _cleanText = CreateMetricBarRow(unitCol, "Clean", UiTheme.Success, out _cleanBar);
            _maintText = CreateMetricBarRow(unitCol, "Maint", UiTheme.Success, out _maintBar);
            _wearText = CreateMetricBarRow(unitCol, "Wear", UiTheme.Success, out _wearBar);

            _occupancyLabel = UiFactory.CreateLabel("Occupancy", unitCol, string.Empty, UiTheme.FontCaption, UiTheme.TextSecondary);
            UiFactory.SetLayout(_occupancyLabel.gameObject, prefHeight: 15f);

            // Equipment / Decor Shop section
            RectTransform shopCol = UiFactory.CreateColumn("ShopSection", fill, 4f);
            UiFactory.SetLayout(shopCol.gameObject, flexHeight: 1f, minHeight: 80f);
            _shopSection = shopCol.gameObject;

            UiFactory.CreateDivider(shopCol);
            Text shopHdr = UiFactory.CreateLabel("ShopHdr", shopCol, "EQUIPMENT & DECOR SHOP", 10, UiTheme.Info, TextAnchor.MiddleLeft, FontStyle.Bold);
            UiFactory.SetLayout(shopHdr.gameObject, prefHeight: 15f);

            RectTransform shopScroll = UiFactory.CreateScrollView("ShopScroll", shopCol, out _shopListContent, out _, 4f, new RectOffset(0, 2, 0, 2), true);
            UiFactory.SetLayout(shopScroll.gameObject, flexHeight: 1f, minHeight: 60f);

            // Bottom Action buttons
            RectTransform actionRow = UiFactory.CreateRow("Actions", fill, 6f);
            _btnEmergencyRepair = UiFactory.CreateButton(
                "EmergencyRepair",
                actionRow,
                "Emergency Repair",
                UiTheme.WarningBtn,
                UiTheme.TextPrimary,
                OnEmergencyRepairClicked,
                11,
                122f,
                28f,
                UiTheme.Warning);

            _btnDemolish = UiFactory.CreateButton(
                "Demolish",
                actionRow,
                "Demolish Room",
                UiTheme.DangerBtn,
                UiTheme.TextPrimary,
                OnDemolishClicked,
                11,
                0f,
                28f,
                UiTheme.Danger);
            UiFactory.SetLayout(_btnDemolish.gameObject, flexWidth: 1f);

            _panelGo.SetActive(false);
        }

        private static Text CreateMetricBarRow(Transform parent, string label, Color color, out RectTransform bar)
        {
            RectTransform row = UiFactory.CreateRow("Row_" + label, parent, 6f);
            Text lbl = UiFactory.CreateLabel("Txt", row, label, UiTheme.FontCaption, UiTheme.TextMuted);
            UiFactory.SetLayout(lbl.gameObject, minWidth: 96f, prefWidth: 100f, prefHeight: 14f);
            bar = UiFactory.CreateProgressBar("Bar", row, 1f, color, 7f);
            return lbl;
        }

        public void SetBottomOffset(float bottomY)
        {
            if (_panelRt != null)
            {
                _panelRt.anchoredPosition = new Vector2(12f, bottomY);
            }
        }

        public void Refresh(IGameApplicationService game, PlacedRoomId? selectedId)
        {
            if (game == null || !game.HasActiveGame || !selectedId.HasValue)
            {
                _currentRoomId = null;
                _currentUnitId = null;
                _lastShopSig = string.Empty;
                _panelGo.SetActive(false);
                return;
            }

            RoomDetailDto detail = game.GetRoomDetails(selectedId.Value);
            if (detail == null || detail.Room == null)
            {
                _currentRoomId = null;
                _currentUnitId = null;
                _lastShopSig = string.Empty;
                _panelGo.SetActive(false);
                return;
            }

            PlacedRoomDto r = detail.Room;
            _currentRoomId = r.Id;
            _currentUnitId = r.LinkedUnitId;
            _anchorTileX = r.WorkAnchorX;
            _anchorTileY = r.WorkAnchorY;
            _panelGo.SetActive(true);

            string sym = UiTheme.GetCurrencySymbol(detail.CurrencyCode);
            _titleLabel.text = string.IsNullOrEmpty(r.Label) ? UiTheme.FormatRoomCategory(r.Category) : r.Label;
            UiFactory.SetBadgeText(_categoryBadge, UiTheme.FormatRoomCategory(r.Category), UiTheme.AccentSoft, UiTheme.Info);

            // Quality rating (tofu-safe 5-pip meter)
            int stars = Mathf.Clamp(r.RoomQualityStars, 1, 5);
            UiTheme.UpdateStarRatingMeter(_starMeter, stars);
            _qualityScoreText.text = "Q " + r.RoomQualityScore.ToString("0") + " (" + stars + "/5)";

            _boundsLabel.text = r.Width + "\u00D7" + r.Height + " @ " + r.X + "," + r.Y;
            if (r.Category == RoomCategory.Corridor)
            {
                UiFactory.SetBadgeText(_connBadge, r.IsConnectedToEntrance ? "Linked" : "Isolated", r.IsConnectedToEntrance ? UiTheme.SuccessBg : UiTheme.DangerBg, r.IsConnectedToEntrance ? UiTheme.Success : UiTheme.Danger);
            }
            else
            {
                UiFactory.SetBadgeText(_connBadge, r.IsConnectedToReception ? "Connected" : "Disconnected", r.IsConnectedToReception ? UiTheme.SuccessBg : UiTheme.DangerBg, r.IsConnectedToReception ? UiTheme.Success : UiTheme.Danger);
            }

            _costLabel.text = "Build " + UiTheme.FormatMoney(r.BuildCostPaid, sym) + " | Ref " + UiTheme.FormatMoney(r.DemolishRefund, sym);

            bool isGuest = r.Category == RoomCategory.GuestRoom;
            _unitSection.SetActive(isGuest);

            bool needsRepair = false;
            if (isGuest)
            {
                string rateText = detail.NightlyRate.HasValue ? (" \u00B7 " + UiTheme.FormatMoney(detail.NightlyRate.Value, sym) + "/n") : string.Empty;
                _roomTypeLabel.text = r.RoomTypeName + rateText + (detail.MaxOccupancy.HasValue ? (" \u00B7 Max " + detail.MaxOccupancy.Value) : string.Empty);

                UnitCondition cond = r.Condition ?? UnitCondition.Clean;
                float cleanVal = cond == UnitCondition.Clean ? 1f : (cond == UnitCondition.CleanToBeInspected ? 0.65f : 0.22f);
                Color cleanCol = cond == UnitCondition.Clean ? UiTheme.Success : (cond == UnitCondition.Dirty ? UiTheme.Warning : UiTheme.Info);
                _cleanText.text = "Clean: " + cond;
                _cleanText.color = cleanCol;
                UiFactory.SetProgressBarValue(_cleanBar, cleanVal, cleanCol);

                MaintenanceState maint = r.Maintenance ?? MaintenanceState.None;
                float maintVal = maint == MaintenanceState.None ? 1f : (maint == MaintenanceState.OutOfService ? 0.55f : 0.12f);
                Color maintCol = maint == MaintenanceState.None ? UiTheme.Success : (maint == MaintenanceState.OutOfService ? UiTheme.Warning : UiTheme.Danger);
                _maintText.text = maint == MaintenanceState.None ? "Maint: Good" : ("Maint: " + maint);
                _maintText.color = maintCol;
                UiFactory.SetProgressBarValue(_maintBar, maintVal, maintCol);
                needsRepair = maint != MaintenanceState.None && r.LinkedUnitId.HasValue;

                float wearNorm = Mathf.Clamp01(r.WearLevel / 100f);
                _wearText.text = "Wear: " + r.WearLevel.ToString("0") + "%";
                Color wearColor = wearNorm < 0.45f ? UiTheme.Success : (wearNorm < 0.75f ? UiTheme.Warning : UiTheme.Danger);
                _wearText.color = wearNorm >= 0.75f ? UiTheme.Danger : UiTheme.TextSecondary;
                UiFactory.SetProgressBarValue(_wearBar, wearNorm, wearColor);

                if (r.IsOccupied)
                {
                    _occupancyLabel.text = "Occupant: " + (string.IsNullOrEmpty(detail.CurrentGuestName) ? "In-House Guest" : detail.CurrentGuestName) + (r.IsBookable ? "" : " (Not Bookable)");
                    _occupancyLabel.color = UiTheme.Info;
                }
                else
                {
                    _occupancyLabel.text = "Vacant" + (r.IsBookable ? " (Bookable)" : " (Not Bookable)");
                    _occupancyLabel.color = r.IsBookable ? UiTheme.Success : UiTheme.Warning;
                }
            }

            // Equipment / Decor Shop
            IReadOnlyList<FurnitureItemDto> catalog = game.GetFurnitureCatalog(r.Category);
            bool hasShop = catalog != null && catalog.Count > 0;
            _shopSection.SetActive(hasShop);
            float targetHeight = hasShop ? (isGuest ? 492f : 390f) : (isGuest ? 268f : 158f);
            _panelRt.sizeDelta = new Vector2(UiTheme.InspectorWidth, targetHeight);

            if (hasShop)
            {
                RefreshFurnitureShopIfChanged(r, catalog, sym);
            }

            _btnEmergencyRepair.gameObject.SetActive(isGuest && needsRepair);
            _btnEmergencyRepair.interactable = needsRepair;

            _btnDemolish.interactable = !r.IsOccupied;
            UiFactory.SetButtonText(_btnDemolish, r.IsOccupied
                ? "Occupied"
                : "Demolish (+" + UiTheme.FormatMoney(r.DemolishRefund, sym) + ")");
        }

        private void RefreshFurnitureShopIfChanged(PlacedRoomDto room, IReadOnlyList<FurnitureItemDto> catalog, string sym)
        {
            var counts = new Dictionary<string, int>(System.StringComparer.OrdinalIgnoreCase);
            if (room.InstalledFurnitureKeys != null)
            {
                for (int i = 0; i < room.InstalledFurnitureKeys.Count; i++)
                {
                    string k = room.InstalledFurnitureKeys[i];
                    if (string.IsNullOrEmpty(k)) continue;
                    counts.TryGetValue(k, out int cur);
                    counts[k] = cur + 1;
                }
            }

            var sb = new StringBuilder();
            sb.Append(room.Id).Append('|').Append(catalog.Count).Append('|');
            if (room.InstalledFurnitureKeys != null)
            {
                for (int i = 0; i < room.InstalledFurnitureKeys.Count; i++)
                {
                    sb.Append(room.InstalledFurnitureKeys[i]).Append(',');
                }
            }

            string sig = sb.ToString();
            if (sig == _lastShopSig) return;
            _lastShopSig = sig;

            UiFactory.ClearChildren(_shopListContent);
            for (int i = 0; i < catalog.Count; i++)
            {
                FurnitureItemDto item = catalog[i];
                counts.TryGetValue(item.Key, out int installed);
                int max = Mathf.Max(1, item.MaxPerRoom);
                decimal sellRefund = decimal.Round(item.CostEur * 0.50m, 0);

                RectTransform card = UiFactory.CreateCard("Furn_" + i, _shopListContent, UiTheme.BgCard, installed > 0 ? UiTheme.BorderAccent : UiTheme.BorderSubtle, new RectOffset(7, 7, 5, 5), 3f);

                RectTransform top = UiFactory.CreateRow("Top", card, 4f);
                Text name = UiFactory.CreateLabel("Name", top, item.DisplayName, 11, UiTheme.TextPrimary, TextAnchor.MiddleLeft, FontStyle.Bold);
                UiFactory.SetLayout(name.gameObject, flexWidth: 1f, prefHeight: 15f);
                UiFactory.CreateBadge("Count", top, installed + "/" + max, installed >= max ? UiTheme.SuccessBg : UiTheme.BgInput, installed >= max ? UiTheme.Success : UiTheme.TextSecondary, 9, 15f);

                Text bonuses = UiFactory.CreateLabel("Bonuses", card, UiTheme.FormatFurnitureBonusSummary(item), 10, UiTheme.Info);
                UiFactory.SetLayout(bonuses.gameObject, prefHeight: 13f);

                RectTransform btnRow = UiFactory.CreateRow("Btns", card, 5f);
                string key = item.Key;
                string itemName = item.DisplayName;
                Button buyBtn = UiFactory.CreateButton(
                    "Buy",
                    btnRow,
                    "Buy " + UiTheme.FormatMoney(item.CostEur, sym),
                    installed < max ? UiTheme.SuccessBtn : UiTheme.BtnDisabled,
                    installed < max ? UiTheme.TextPrimary : UiTheme.TextDisabled,
                    () => OnBuyFurnitureClicked(key, itemName),
                    10,
                    0f,
                    22f,
                    installed < max ? UiTheme.Success : UiTheme.BorderSubtle);
                UiFactory.SetLayout(buyBtn.gameObject, flexWidth: 1f);
                buyBtn.interactable = installed < max;

                Button sellBtn = UiFactory.CreateButton(
                    "Sell",
                    btnRow,
                    "Sell +" + UiTheme.FormatMoney(sellRefund, sym),
                    installed > 0 ? UiTheme.DangerBg : UiTheme.BtnDisabled,
                    installed > 0 ? UiTheme.Danger : UiTheme.TextDisabled,
                    () => OnSellFurnitureClicked(key, itemName),
                    10,
                    88f,
                    22f,
                    installed > 0 ? UiTheme.Danger : UiTheme.BorderSubtle);
                sellBtn.interactable = installed > 0;
            }
        }

        private void OnBuyFurnitureClicked(string itemKey, string displayName)
        {
            if (!_currentRoomId.HasValue || _root.Game == null) return;
            CommandResult res = _root.Game.PlaceFurniture(_currentRoomId.Value, itemKey);
            if (!res.IsSuccess)
            {
                _root.ShowToast(res.ErrorMessage, ToastSeverity.Error);
            }
            else
            {
                _root.ShowToast("Installed " + displayName + "!", ToastSeverity.Success);
                _root.NotifyStateChanged();
            }
        }

        private void OnSellFurnitureClicked(string itemKey, string displayName)
        {
            if (!_currentRoomId.HasValue || _root.Game == null) return;
            CommandResult<decimal> res = _root.Game.RemoveFurniture(_currentRoomId.Value, itemKey);
            if (!res.IsSuccess)
            {
                _root.ShowToast(res.ErrorMessage, ToastSeverity.Error);
            }
            else
            {
                string sym = UiTheme.GetCurrencySymbol(_root.Game.GetKpiSummary().CurrencyCode);
                _root.ShowToast("Sold " + displayName + " (+" + UiTheme.FormatMoney(res.Value, sym) + ").", ToastSeverity.Info);
                _root.NotifyStateChanged();
            }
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

        private void OnFocusClicked()
        {
            _root.FocusTile(_anchorTileX, _anchorTileY);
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
