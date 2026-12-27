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
        private const float MaxPanelHeight = 500f;

        private HoteliumUiRoot _root;
        private RectTransform _panelRt;
        private GameObject _panelGo;

        private Text _titleLabel;
        private RectTransform _categoryBadge;
        private Text _boundsLabel;
        private RectTransform _connBadge;
        private Text _costLabel;

        private GameObject _incidentCardGo;
        private Text _incidentTitleLabel;
        private Text _incidentBodyLabel;
        private Button _btnCompensate;
        private System.Guid? _activeIncidentId;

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
        private RectTransform _renovBoostBadge;
        private Text _occupancyLabel;

        private GameObject _shopSection;
        private RectTransform _shopListContent;
        private string _lastShopSig = string.Empty;

        private InputField _templateNameInput;
        private Button _btnSaveTemplate;
        private Button _btnCloneRoom;

        private Button _btnRenovate;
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

            _panelRt = UiFactory.CreatePanel("RoomInspectorPanel", parent, UiTheme.BgPanelSolid, UiTheme.BorderBrass, 2f, true, 5, true);
            _panelRt.anchorMin = new Vector2(0f, 0f);
            _panelRt.anchorMax = new Vector2(0f, 0f);
            _panelRt.pivot = new Vector2(0f, 0f);
            _panelRt.sizeDelta = new Vector2(UiTheme.InspectorWidth, MaxPanelHeight);
            _panelRt.anchoredPosition = new Vector2(16f, 12f + UiTheme.EventTickerExpandedHeight + 8f);
            _panelGo = _panelRt.gameObject;

            RectTransform fill = UiFactory.GetPanelFill(_panelRt);
            var vlg = fill.gameObject.AddComponent<VerticalLayoutGroup>();
            vlg.padding = new RectOffset(10, 10, 8, 10);
            vlg.spacing = 4f;
            vlg.childAlignment = TextAnchor.UpperLeft;
            vlg.childControlWidth = true;
            vlg.childControlHeight = true;
            vlg.childForceExpandWidth = true;
            vlg.childForceExpandHeight = false;

            // Header
            RectTransform headerRow = UiFactory.CreateRow("Header", fill, 6f);
            _titleLabel = UiFactory.CreateLabel("Title", headerRow, "Room", 16, UiTheme.TextPrimary, TextAnchor.MiddleLeft, FontStyle.Bold);
            UiFactory.SetLayout(_titleLabel.gameObject, flexWidth: 1f, prefHeight: 24f);
            _categoryBadge = UiFactory.CreateBadge("CatBadge", headerRow, "Guest", UiTheme.AccentSoft, UiTheme.AccentGold, 10, 19f);
            UiFactory.CreateButton("Focus", headerRow, "Focus", UiTheme.BtnNeutral, UiTheme.TextSecondary, OnFocusClicked, 10, 48f, 24f);
            UiFactory.CreateButton("Close", headerRow, "X", UiTheme.BtnNeutral, UiTheme.TextSecondary, OnCloseClicked, 11, 24f, 24f);

            UiFactory.CreateDivider(fill);

            // Scrollable middle body so capped 500px height never overflows or overlaps MentorMissionCard
            RectTransform bodyScroll = UiFactory.CreateScrollView("BodyScroll", fill, out RectTransform bodyContent, out _, 4f, new RectOffset(0, 2, 0, 2), true);
            UiFactory.SetLayout(bodyScroll.gameObject, flexHeight: 1f, minHeight: 80f);

            // Urgent Incident Resolve Card (only shown when room has active incident)
            RectTransform incCard = UiFactory.CreateCard("IncidentCard", bodyContent, UiTheme.DangerBg, UiTheme.Danger, new RectOffset(8, 8, 6, 6), 4f, false, UiTheme.Danger);
            _incidentCardGo = UiFactory.GetCardRoot(incCard).gameObject;
            RectTransform incTop = UiFactory.CreateRow("IncTop", incCard, 5f);
            RectTransform incIcon = UiFactory.CreateRect("Icon", incTop);
            UiFactory.AddIconImage(incIcon.gameObject, UiIcons.AlertBell, UiTheme.Danger, false);
            UiFactory.SetLayout(incIcon.gameObject, minWidth: 13f, minHeight: 13f, prefWidth: 13f, prefHeight: 13f);
            _incidentTitleLabel = UiFactory.CreateLabel("IncTitle", incTop, "INCIDENT", 10, UiTheme.Danger, TextAnchor.MiddleLeft, FontStyle.Bold);
            UiFactory.SetLayout(_incidentTitleLabel.gameObject, flexWidth: 1f, prefHeight: 15f);

            _incidentBodyLabel = UiFactory.CreateLabel("IncBody", incCard, string.Empty, 10, UiTheme.TextPrimary, TextAnchor.MiddleLeft, FontStyle.Normal, wrap: true);
            UiFactory.SetLayout(_incidentBodyLabel.gameObject, minHeight: 24f);

            RectTransform incBtns = UiFactory.CreateRow("IncBtns", incCard, 4f);
            _btnCompensate = UiFactory.CreateButton("Comp80", incBtns, "Comp 80%\n(+recovery)", UiTheme.SuccessBtn, UiTheme.TextPrimary, () => OnResolveIncidentClicked(IncidentResponse.Compensate80Pct), 10, 0f, 30f, UiTheme.Success);
            UiFactory.SetLayout(_btnCompensate.gameObject, flexWidth: 1.35f);
            Button btnFix = UiFactory.CreateButton("QuickRepair", incBtns, "Quick\nRepair", UiTheme.WarningBtn, UiTheme.TextPrimary, () => OnResolveIncidentClicked(IncidentResponse.QuickRepair), 10, 0f, 30f, UiTheme.Warning);
            UiFactory.SetLayout(btnFix.gameObject, flexWidth: 0.9f);
            Button btnApol = UiFactory.CreateButton("Apologize", incBtns, "Apologize", UiTheme.BtnNeutral, UiTheme.TextSecondary, () => OnResolveIncidentClicked(IncidentResponse.ApologizeOnly), 10, 0f, 30f);
            UiFactory.SetLayout(btnApol.gameObject, flexWidth: 0.85f);
            _incidentCardGo.SetActive(false);

            // Quality rating + Connectivity
            RectTransform qualityRow = UiFactory.CreateRow("QualityRow", bodyContent, 6f);
            _starMeter = UiTheme.CreateStarRatingMeter("StarMeter", qualityRow, 3, 5, 11f, 3f);
            _qualityScoreText = UiFactory.CreateLabel("QualScore", qualityRow, "Q 50 (3/5)", UiTheme.FontCaption, UiTheme.Gold, TextAnchor.MiddleLeft, FontStyle.Bold);
            UiFactory.SetLayout(_qualityScoreText.gameObject, flexWidth: 1f, prefHeight: 18f);
            _connBadge = UiFactory.CreateBadge("ConnBadge", qualityRow, "Connected", UiTheme.SuccessBg, UiTheme.Success, 10, 18f);

            RectTransform metaRow = UiFactory.CreateRow("Meta", bodyContent, 6f);
            _boundsLabel = UiFactory.CreateLabel("Bounds", metaRow, "0x0", UiTheme.FontCaption, UiTheme.TextSecondary);
            UiFactory.SetLayout(_boundsLabel.gameObject, flexWidth: 1f, prefHeight: 15f);
            _costLabel = UiFactory.CreateLabel("Costs", metaRow, string.Empty, UiTheme.FontCaption, UiTheme.TextMuted, TextAnchor.MiddleRight);
            UiFactory.SetLayout(_costLabel.gameObject, minWidth: 145f, prefWidth: 165f, prefHeight: 15f);

            // Guest room unit section
            RectTransform unitCol = UiFactory.CreateColumn("UnitSection", bodyContent, 3f);
            _unitSection = unitCol.gameObject;

            UiFactory.CreateDivider(unitCol);

            _roomTypeLabel = UiFactory.CreateLabel("RoomType", unitCol, string.Empty, UiTheme.FontSmall, UiTheme.TextPrimary, TextAnchor.MiddleLeft, FontStyle.Bold);
            UiFactory.SetLayout(_roomTypeLabel.gameObject, prefHeight: 17f);

            _cleanText = CreateMetricBarRow(unitCol, "Clean", UiTheme.Success, out _cleanBar);
            _maintText = CreateMetricBarRow(unitCol, "Maint", UiTheme.Success, out _maintBar);
            _wearText = CreateMetricBarRow(unitCol, "Condition", UiTheme.Success, out _wearBar);

            RectTransform occRow = UiFactory.CreateRow("OccRow", unitCol, 6f);
            _occupancyLabel = UiFactory.CreateLabel("Occupancy", occRow, string.Empty, UiTheme.FontCaption, UiTheme.TextSecondary);
            UiFactory.SetLayout(_occupancyLabel.gameObject, flexWidth: 1f, prefHeight: 16f);
            _renovBoostBadge = UiFactory.CreateBadge("RenovBoost", occRow, "Renovated Boost", UiTheme.SuccessBg, UiTheme.Success, 10, 16f);
            _renovBoostBadge.gameObject.SetActive(false);

            // Equipment / Decor Shop section (flows inside single outer BodyScroll, zero nested ScrollRects)
            RectTransform shopCol = UiFactory.CreateColumn("ShopSection", bodyContent, 4f);
            _shopSection = shopCol.gameObject;

            UiFactory.CreateDivider(shopCol);
            Text shopHdr = UiFactory.CreateLabel("ShopHdr", shopCol, "EQUIPMENT & DECOR SHOP", 10, UiTheme.AccentGold, TextAnchor.MiddleLeft, FontStyle.Bold);
            UiFactory.SetLayout(shopHdr.gameObject, prefHeight: 15f);

            _shopListContent = UiFactory.CreateColumn("ShopList", shopCol, 4f, new RectOffset(0, 2, 2, 4));

            // Save Blueprint Template row (pinned at bottom)
            RectTransform tmplRow = UiFactory.CreateRow("SaveTemplateRow", fill, 5f);
            UiFactory.SetLayout(tmplRow.gameObject, minHeight: 28f, prefHeight: 28f);
            _templateNameInput = UiFactory.CreateInputField("TmplName", tmplRow, "Template name...", string.Empty, InputField.ContentType.Standard, 26f, 11);
            UiFactory.SetLayout(_templateNameInput.gameObject, flexWidth: 1f);
            _btnSaveTemplate = UiFactory.CreateButton("SaveTemplate", tmplRow, "Save BP", UiIcons.Blueprint, UiTheme.AccentSoft, UiTheme.TextPrimary, OnSaveTemplateClicked, 10, 78f, 26f, UiTheme.BorderBrass, FontStyle.Bold, 11f);
            _btnCloneRoom = UiFactory.CreateButton("CloneRoom", tmplRow, "Clone", UiIcons.Blueprint, UiTheme.AccentSoft, UiTheme.TextPrimary, OnCloneRoomClicked, 10, 62f, 26f, UiTheme.BorderBrass, FontStyle.Bold, 11f);

            // Bottom Action buttons (pinned at bottom)
            RectTransform actionRow = UiFactory.CreateRow("Actions", fill, 5f);
            UiFactory.SetLayout(actionRow.gameObject, minHeight: 30f, prefHeight: 30f);
            _btnRenovate = UiFactory.CreateButton(
                "Renovate",
                actionRow,
                "Renovate",
                UiTheme.AccentSoft,
                UiTheme.TextPrimary,
                OnRenovateClicked,
                10,
                108f,
                28f,
                UiTheme.BorderAccent);

            _btnEmergencyRepair = UiFactory.CreateButton(
                "EmergencyRepair",
                actionRow,
                "Repair",
                UiTheme.WarningBtn,
                UiTheme.TextPrimary,
                OnEmergencyRepairClicked,
                10,
                72f,
                28f,
                UiTheme.Warning);

            _btnDemolish = UiFactory.CreateButton(
                "Demolish",
                actionRow,
                "Demolish",
                UiTheme.DangerBtn,
                UiTheme.TextPrimary,
                OnDemolishClicked,
                10,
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
                _panelRt.anchoredPosition = new Vector2(16f, bottomY);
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

            // Active incident card lookup
            HotelIncidentDto roomIncident = FindIncidentForRoom(game, r);
            if (roomIncident != null)
            {
                _activeIncidentId = roomIncident.Id;
                _incidentCardGo.SetActive(true);
                _incidentTitleLabel.text = "URGENT: " + UiTheme.FormatIncidentType(roomIncident.Type).ToUpperInvariant() + " (" + Mathf.Max(0, roomIncident.MinutesRemaining) + "m left)";
                _incidentBodyLabel.text = string.IsNullOrEmpty(roomIncident.Summary) ? "Resolve before escalation damages reputation." : roomIncident.Summary;
                UiFactory.SetButtonText(_btnCompensate, "Comp 80% " + UiTheme.FormatMoney(roomIncident.SuggestedCompensation, sym) + "\n(+svc recovery)");
            }
            else
            {
                _activeIncidentId = null;
                _incidentCardGo.SetActive(false);
            }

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

                float condScore = Mathf.Clamp(r.ConditionScore, 0f, 100f);
                _wearText.text = "Cond: " + condScore.ToString("0") + "%";
                Color condColor = condScore >= 70f ? UiTheme.Success : (condScore >= 40f ? UiTheme.Warning : UiTheme.Danger);
                _wearText.color = condColor;
                UiFactory.SetProgressBarValue(_wearBar, condScore / 100f, condColor);
                if (_renovBoostBadge != null) _renovBoostBadge.gameObject.SetActive(r.IsRenovationBoostActive);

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
            float incidentExtra = roomIncident != null ? 92f : 0f;
            float targetHeight = (hasShop ? (isGuest ? 524f : 422f) : (isGuest ? 300f : 192f)) + incidentExtra;
            targetHeight = Mathf.Min(targetHeight, MaxPanelHeight);
            _panelRt.sizeDelta = new Vector2(UiTheme.InspectorWidth, targetHeight);

            if (hasShop)
            {
                RefreshFurnitureShopIfChanged(r, catalog, sym);
            }

            if (_btnRenovate != null)
            {
                bool showRenov = isGuest && r.RenovationQuote > 0m;
                _btnRenovate.gameObject.SetActive(isGuest);
                _btnRenovate.interactable = showRenov && r.ConditionScore < 99.5f;
                UiFactory.SetButtonText(_btnRenovate, showRenov
                    ? ("Renov " + UiTheme.FormatMoney(r.RenovationQuote, sym))
                    : "Renovate");
            }

            _btnEmergencyRepair.gameObject.SetActive(isGuest && needsRepair);
            _btnEmergencyRepair.interactable = needsRepair;

            if (_btnCloneRoom != null)
            {
                bool canClone = r.Category != RoomCategory.Corridor;
                _btnCloneRoom.gameObject.SetActive(canClone);
                _btnCloneRoom.interactable = canClone;
            }

            _btnDemolish.interactable = !r.IsOccupied;
            UiFactory.SetButtonText(_btnDemolish, r.IsOccupied
                ? "Occupied"
                : "Demolish +" + UiTheme.FormatMoney(r.DemolishRefund, sym));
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

                RectTransform card = UiFactory.CreateCard("Furn_" + i, _shopListContent, UiTheme.BgCard, installed > 0 ? UiTheme.BorderAccent : UiTheme.BorderBrassDim, new RectOffset(7, 7, 5, 5), 3f);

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

        private void OnRenovateClicked()
        {
            if (!_currentRoomId.HasValue || _root.Game == null) return;
            CommandResult<decimal> res = _root.Game.RenovateRoom(_currentRoomId.Value);
            if (!res.IsSuccess)
            {
                _root.ShowToast(res.ErrorMessage, ToastSeverity.Error);
            }
            else
            {
                string sym = UiTheme.GetCurrencySymbol(_root.Game.GetKpiSummary().CurrencyCode);
                _root.ShowToast("Room renovated (-" + UiTheme.FormatMoney(res.Value, sym) + ").", ToastSeverity.Success);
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
            if (_root != null)
            {
                _root.ClearRoomInspectorOverride();
            }

            if (_root.BuildTool != null)
            {
                _root.BuildTool.ClearSelection();
            }

            _panelGo.SetActive(false);
        }

        private void OnResolveIncidentClicked(IncidentResponse response)
        {
            if (!_activeIncidentId.HasValue || _root == null) return;
            _root.ResolveIncidentFromUi(_activeIncidentId.Value, response);
        }

        private void OnSaveTemplateClicked()
        {
            if (!_currentRoomId.HasValue || _root == null || _root.Game == null) return;
            string tmplName = _templateNameInput != null ? _templateNameInput.text : string.Empty;
            if (string.IsNullOrWhiteSpace(tmplName))
            {
                tmplName = _titleLabel != null && !string.IsNullOrWhiteSpace(_titleLabel.text)
                    ? _titleLabel.text + " Tmpl"
                    : "Blueprint";
            }

            CommandResult<RoomBlueprintDto> res = _root.Game.SaveRoomTemplate(_currentRoomId.Value, tmplName.Trim());
            if (!res.IsSuccess)
            {
                _root.ShowToast(res.ErrorMessage, ToastSeverity.Error);
            }
            else
            {
                if (_templateNameInput != null) _templateNameInput.SetTextWithoutNotify(string.Empty);
                _root.ShowToast("Saved blueprint '" + res.Value.Name + "'!", ToastSeverity.Success);
                _root.NotifyStateChanged();
            }
        }

        private void OnCloneRoomClicked()
        {
            if (!_currentRoomId.HasValue || _root == null || _root.Game == null || _root.BuildTool == null) return;
            RoomDetailDto detail = _root.Game.GetRoomDetails(_currentRoomId.Value);
            if (detail == null || detail.Room == null || detail.Room.Category == RoomCategory.Corridor)
            {
                return;
            }

            _root.BuildTool.SetCloneRoomMode(detail.Room);
            _root.ShowToast("Clone mode: click to place (R rotate, Tab door, Esc cancel)", ToastSeverity.Info);
        }

        private static HotelIncidentDto FindIncidentForRoom(IGameApplicationService game, PlacedRoomDto room)
        {
            if (game == null || room == null) return null;
            IReadOnlyList<HotelIncidentDto> incidents = game.GetActiveIncidents();
            if (incidents == null || incidents.Count == 0) return null;

            for (int i = 0; i < incidents.Count; i++)
            {
                HotelIncidentDto inc = incidents[i];
                if (inc.TargetPlacedRoomId.HasValue && inc.TargetPlacedRoomId.Value == room.Id)
                {
                    return inc;
                }

                if (room.LinkedUnitId.HasValue && inc.TargetUnitId.HasValue && inc.TargetUnitId.Value == room.LinkedUnitId.Value)
                {
                    return inc;
                }
            }

            return null;
        }
    }
}
