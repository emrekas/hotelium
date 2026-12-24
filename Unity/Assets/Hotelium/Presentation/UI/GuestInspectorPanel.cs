using System.Collections.Generic;
using Hotelium.Application.Common;
using Hotelium.Application.Queries;
using Hotelium.Domain.Common;
using UnityEngine;
using UnityEngine.UI;

namespace Hotelium.Presentation.UI
{
    /// <summary>
    /// Clickable Guest Inspector Card shown when a guest pawn is selected via <see cref="Build.BuildToolController.OnGuestSelected"/>.
    /// Shows display name, segment badge, party size, visual state, mood bar, room #, stay nights, nightly rate, and Focus Room.
    /// </summary>
    public sealed class GuestInspectorPanel : MonoBehaviour
    {
        private HoteliumUiRoot _root;
        private RectTransform _panelRt;
        private GameObject _panelGo;

        private Text _nameLabel;
        private RectTransform _segmentBadge;
        private RectTransform _stateBadge;
        private Text _partyLabel;
        private Text _moodText;
        private RectTransform _moodBar;
        private Text _roomLabel;
        private Text _stayLabel;
        private Button _btnFocusRoom;

        private ReservationId? _currentReservationId;
        private PlacedRoomId? _assignedRoomId;
        private int _fallbackTileX;
        private int _fallbackTileY;

        public bool IsOpen { get { return _panelGo != null && _panelGo.activeSelf; } }

        public void Initialize(HoteliumUiRoot root, RectTransform parent)
        {
            _root = root;

            _panelRt = UiFactory.CreatePanel("GuestInspectorPanel", parent, UiTheme.BgPanelSolid, UiTheme.BorderAccent, 1f, true, 10, true);
            _panelRt.anchorMin = new Vector2(0f, 0f);
            _panelRt.anchorMax = new Vector2(0f, 0f);
            _panelRt.pivot = new Vector2(0f, 0f);
            _panelRt.sizeDelta = new Vector2(UiTheme.InspectorWidth, 250f);
            _panelRt.anchoredPosition = new Vector2(12f, UiTheme.BottomTotalHeight + UiTheme.EventTickerExpandedHeight + 16f);
            _panelGo = _panelRt.gameObject;

            RectTransform fill = UiFactory.GetPanelFill(_panelRt);
            var vlg = fill.gameObject.AddComponent<VerticalLayoutGroup>();
            vlg.padding = new RectOffset(10, 10, 8, 10);
            vlg.spacing = 6f;
            vlg.childAlignment = TextAnchor.UpperLeft;
            vlg.childControlWidth = true;
            vlg.childControlHeight = true;
            vlg.childForceExpandWidth = true;
            vlg.childForceExpandHeight = false;

            // Header
            RectTransform header = UiFactory.CreateRow("Header", fill, 6f);
            _nameLabel = UiFactory.CreateLabel("Name", header, "Guest", UiTheme.FontSubtitle, UiTheme.TextPrimary, TextAnchor.MiddleLeft, FontStyle.Bold);
            UiFactory.SetLayout(_nameLabel.gameObject, flexWidth: 1f, prefHeight: 22f);
            _segmentBadge = UiFactory.CreateBadge("SegmentBadge", header, "Tourist", UiTheme.PurpleBg, UiTheme.Purple, 9, 18f);
            UiFactory.CreateButton("Close", header, "X", UiTheme.BtnNeutral, UiTheme.TextSecondary, OnCloseClicked, 11, 24f, 22f);

            RectTransform stateRow = UiFactory.CreateRow("StateRow", fill, 6f);
            _stateBadge = UiFactory.CreateBadge("StateBadge", stateRow, "Arriving", UiTheme.InfoBg, UiTheme.Info, 9, 18f);
            _partyLabel = UiFactory.CreateLabel("Party", stateRow, "Party: 1", UiTheme.FontCaption, UiTheme.TextSecondary, TextAnchor.MiddleRight);
            UiFactory.SetLayout(_partyLabel.gameObject, flexWidth: 1f, prefHeight: 18f);

            UiFactory.CreateDivider(fill);

            // Mood score bar
            RectTransform moodRow = UiFactory.CreateRow("MoodRow", fill, 6f);
            _moodText = UiFactory.CreateLabel("MoodTxt", moodRow, "Mood 75", UiTheme.FontCaption, UiTheme.TextSecondary);
            UiFactory.SetLayout(_moodText.gameObject, minWidth: 74f, prefWidth: 78f, prefHeight: 16f);
            _moodBar = UiFactory.CreateProgressBar("MoodBar", moodRow, 0.75f, UiTheme.Success, 8f);

            RectTransform detailsCard = UiFactory.CreateCard("Details", fill, UiTheme.BgCard, UiTheme.BorderSubtle, new RectOffset(8, 8, 6, 6), 4f);
            _roomLabel = UiFactory.CreateLabel("Room", detailsCard, "Room: Unassigned", UiTheme.FontSmall, UiTheme.TextPrimary, TextAnchor.MiddleLeft, FontStyle.Bold);
            UiFactory.SetLayout(_roomLabel.gameObject, prefHeight: 18f);
            _stayLabel = UiFactory.CreateLabel("Stay", detailsCard, string.Empty, UiTheme.FontCaption, UiTheme.TextSecondary);
            UiFactory.SetLayout(_stayLabel.gameObject, prefHeight: 16f);

            RectTransform spacer = UiFactory.CreateRect("Spacer", fill);
            UiFactory.SetLayout(spacer.gameObject, flexHeight: 1f);

            _btnFocusRoom = UiFactory.CreateButton("FocusRoom", fill, "Focus Room", UiTheme.AccentActive, UiTheme.TextPrimary, OnFocusRoomClicked, 12, 0f, 30f, UiTheme.BorderAccent);

            _panelGo.SetActive(false);
        }

        public void SetBottomOffset(float bottomY)
        {
            if (_panelRt != null)
            {
                _panelRt.anchoredPosition = new Vector2(12f, bottomY);
            }
        }

        public void Refresh(IGameApplicationService game, ReservationId? reservationId)
        {
            if (game == null || !game.HasActiveGame || !reservationId.HasValue)
            {
                _currentReservationId = null;
                _assignedRoomId = null;
                _panelGo.SetActive(false);
                return;
            }

            GuestProxyDto guest = FindGuest(game.GetGuestAgentsView(), reservationId.Value);
            if (guest == null)
            {
                _currentReservationId = null;
                _assignedRoomId = null;
                _panelGo.SetActive(false);
                return;
            }

            _currentReservationId = guest.ReservationId;
            _assignedRoomId = guest.AssignedPlacedRoomId;
            _fallbackTileX = guest.TargetTileX;
            _fallbackTileY = guest.TargetTileY;
            _panelGo.SetActive(true);

            string sym = UiTheme.GetCurrencySymbol(game.GetKpiSummary().CurrencyCode);
            _nameLabel.text = string.IsNullOrEmpty(guest.DisplayName) ? "Guest" : guest.DisplayName;
            UiFactory.SetBadgeText(_segmentBadge, UiTheme.FormatSegment(guest.Segment), UiTheme.PurpleBg, UiTheme.Purple);

            bool activeInHotel = guest.VisualState == GuestVisualState.InRoomResting || guest.VisualState == GuestVisualState.InRoomActive;
            UiFactory.SetBadgeText(
                _stateBadge,
                UiTheme.FormatGuestState(guest.VisualState),
                activeInHotel ? UiTheme.SuccessBg : UiTheme.InfoBg,
                activeInHotel ? UiTheme.Success : UiTheme.Info);

            _partyLabel.text = "Party: " + guest.PartySize + (guest.PartySize == 1 ? " guest" : " guests");

            float mood = Mathf.Clamp(guest.MoodScore, 0f, 100f);
            Color moodCol = mood >= 70f ? UiTheme.Success : (mood >= 40f ? UiTheme.Warning : UiTheme.Danger);
            _moodText.text = "Mood " + mood.ToString("0");
            _moodText.color = moodCol;
            UiFactory.SetProgressBarValue(_moodBar, mood / 100f, moodCol);

            _roomLabel.text = string.IsNullOrEmpty(guest.AssignedUnitNumber)
                ? "Room: Unassigned"
                : ("Room #" + guest.AssignedUnitNumber);

            string nightsWord = guest.StayNights == 1 ? "night" : "nights";
            _stayLabel.text = guest.StayNights + " " + nightsWord + "  |  " + UiTheme.FormatMoney(guest.NightlyRate, sym) + "/night";
            UiFactory.SetButtonText(_btnFocusRoom, guest.AssignedPlacedRoomId.HasValue ? "Focus Room" : "Focus Guest");
        }

        private static GuestProxyDto FindGuest(IReadOnlyList<GuestProxyDto> guests, ReservationId id)
        {
            if (guests == null) return null;
            for (int i = 0; i < guests.Count; i++)
            {
                if (guests[i].ReservationId == id) return guests[i];
            }

            return null;
        }

        private void OnFocusRoomClicked()
        {
            IGameApplicationService game = _root.Game;
            if (game != null && game.HasActiveGame && _assignedRoomId.HasValue)
            {
                FloorGridReadModel grid = game.GetGridView();
                if (grid != null && grid.Rooms != null)
                {
                    for (int i = 0; i < grid.Rooms.Count; i++)
                    {
                        if (grid.Rooms[i].Id == _assignedRoomId.Value)
                        {
                            _root.FocusTile(grid.Rooms[i].WorkAnchorX, grid.Rooms[i].WorkAnchorY);
                            return;
                        }
                    }
                }
            }

            _root.FocusTile(_fallbackTileX, _fallbackTileY);
        }

        private void OnCloseClicked()
        {
            _root.ClearGuestSelection();
        }
    }
}
