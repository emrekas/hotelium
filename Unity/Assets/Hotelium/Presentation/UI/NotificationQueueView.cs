using System;
using System.Collections.Generic;
using Hotelium.Application.Common;
using Hotelium.Application.Queries;
using Hotelium.Domain.Common;
using UnityEngine;
using UnityEngine.UI;

namespace Hotelium.Presentation.UI
{
    public enum NotificationKind
    {
        General = 0,
        IncidentSpawned = 1,
        CriticRevealed = 2,
        NightReport = 3,
        LowMorale = 4,
        TierUnlocked = 5,
        BankruptcyWarning = 6,
        CriticalAlert = 7
    }

    public sealed class NotificationItem
    {
        public string Key = string.Empty;
        public NotificationKind Kind = NotificationKind.General;
        public ToastSeverity Severity = ToastSeverity.Info;
        public string Title = string.Empty;
        public string Body = string.Empty;
        public float ExpireTime = -1f; // < 0 means persistent until dismissed/resolved
        public bool Expanded;
        public Guid? IncidentId;
        public PlacedRoomId? TargetRoomId;
        public int? TargetTileX;
        public int? TargetTileY;
        public int? DayNumber;
        public decimal SuggestedCompensation;
        public Action PrimaryAction;
        public string PrimaryActionLabel = string.Empty;
    }

    /// <summary>
    /// Sleek stacked notification queue anchored top-right (max 4 visible).
    /// Replaces spammy routine modals with actionable alerts offering 1-click camera jump,
    /// inline Incident resolve actions, Night Report digest access, and dismiss (X).
    /// </summary>
    public sealed class NotificationQueueView : MonoBehaviour
    {
        private const int MaxVisible = 4;

        private HoteliumUiRoot _root;
        private RectTransform _containerRt;
        private readonly List<NotificationItem> _items = new List<NotificationItem>();
        private readonly HashSet<Guid> _dismissedIncidentIds = new HashSet<Guid>();
        private bool _dirty;
        private float _nextRebuildAllowedTime;
        private int _seqCounter;

        public int Count { get { return _items.Count; } }

        public void Initialize(HoteliumUiRoot root, RectTransform parent)
        {
            _root = root;

            _containerRt = UiFactory.CreateRect("NotificationQueue", parent);
            _containerRt.anchorMin = new Vector2(1f, 1f);
            _containerRt.anchorMax = new Vector2(1f, 1f);
            _containerRt.pivot = new Vector2(1f, 1f);
            _containerRt.sizeDelta = new Vector2(360f, 440f);
            _containerRt.anchoredPosition = new Vector2(-(UiTheme.LiveSidebarWidth + 24f), -(UiTheme.TopBarTotalHeight + 10f));

            var vlg = _containerRt.gameObject.AddComponent<VerticalLayoutGroup>();
            vlg.spacing = 6f;
            vlg.childAlignment = TextAnchor.UpperRight;
            vlg.childControlWidth = true;
            vlg.childControlHeight = true;
            vlg.childForceExpandWidth = true;
            vlg.childForceExpandHeight = false;
        }

        public void UpdatePosition(bool drawerOpen, bool sidebarExpanded, bool overdraftVisible, float drawerWidth = 0f)
        {
            if (_containerRt == null) return;
            float extraTop = overdraftVisible ? (UiTheme.OverdraftBannerHeight + 4f) : 0f;
            float rightOffset;
            float topY = -(UiTheme.TopBarTotalHeight + extraTop + 10f);

            if (drawerOpen)
            {
                float effectiveDrawerW = drawerWidth > 0f ? drawerWidth : UiTheme.DrawerWidth;
                rightOffset = -(effectiveDrawerW + 24f);
            }
            else if (sidebarExpanded)
            {
                rightOffset = -(UiTheme.LiveSidebarWidth + 24f);
            }
            else
            {
                rightOffset = -14f;
                topY -= 36f;
            }

            _containerRt.anchoredPosition = new Vector2(rightOffset, topY);
        }

        public void Push(NotificationItem item)
        {
            if (item == null || _containerRt == null) return;

            if (!string.IsNullOrEmpty(item.Key))
            {
                for (int i = _items.Count - 1; i >= 0; i--)
                {
                    if (_items[i].Key == item.Key)
                    {
                        _items.RemoveAt(i);
                    }
                }
            }
            else
            {
                _seqCounter++;
                item.Key = "n_" + _seqCounter;
            }

            // Insert high-urgency incidents & critical auto-pause alerts at top; newer items above older ones.
            if (item.Kind == NotificationKind.IncidentSpawned ||
                item.Kind == NotificationKind.BankruptcyWarning ||
                item.Kind == NotificationKind.CriticalAlert)
            {
                _items.Insert(0, item);
            }
            else
            {
                int insertAt = 0;
                while (insertAt < _items.Count &&
                       (_items[insertAt].Kind == NotificationKind.IncidentSpawned ||
                        _items[insertAt].Kind == NotificationKind.CriticalAlert))
                {
                    insertAt++;
                }

                _items.Insert(insertAt, item);
            }

            TrimToMaxVisible();
            _dirty = true;
        }

        public void PushGeneralToast(string message, ToastSeverity severity = ToastSeverity.Info, float durationSeconds = 4.2f)
        {
            if (string.IsNullOrWhiteSpace(message)) return;
            string title;
            switch (severity)
            {
                case ToastSeverity.Success: title = "DONE"; break;
                case ToastSeverity.Warning: title = "ALERT"; break;
                case ToastSeverity.Error: title = "ERROR"; break;
                default: title = "INFO"; break;
            }

            Push(new NotificationItem
            {
                Kind = NotificationKind.General,
                Severity = severity,
                Title = title,
                Body = message,
                ExpireTime = Time.unscaledTime + Mathf.Max(2.0f, durationSeconds)
            });
        }

        public void PushCriticalAlert(string title, string message, Action onAction = null, string actionLabel = "")
        {
            if (string.IsNullOrWhiteSpace(message)) return;
            _seqCounter++;
            Push(new NotificationItem
            {
                Key = "crit_" + _seqCounter + "_" + message.GetHashCode(),
                Kind = NotificationKind.CriticalAlert,
                Severity = ToastSeverity.Error,
                Title = string.IsNullOrEmpty(title) ? "PAUSED \u00B7 CRITICAL ALERT" : title,
                Body = message,
                ExpireTime = -1f,
                PrimaryAction = onAction,
                PrimaryActionLabel = actionLabel
            });
        }

        public void RemoveByIncidentId(Guid incidentId)
        {
            bool removed = false;
            for (int i = _items.Count - 1; i >= 0; i--)
            {
                if (_items[i].IncidentId.HasValue && _items[i].IncidentId.Value == incidentId)
                {
                    _items.RemoveAt(i);
                    removed = true;
                }
            }

            if (removed) _dirty = true;
        }

        public void ExpandIncident(Guid incidentId)
        {
            bool found = false;
            for (int i = 0; i < _items.Count; i++)
            {
                if (_items[i].IncidentId.HasValue && _items[i].IncidentId.Value == incidentId)
                {
                    _items[i].Expanded = true;
                    found = true;
                }
            }

            if (found) _dirty = true;
        }

        public void SyncActiveIncidents(IGameApplicationService game)
        {
            if (game == null || !game.HasActiveGame)
            {
                if (_items.Count > 0)
                {
                    _items.Clear();
                    _dirty = true;
                }

                return;
            }

            IReadOnlyList<HotelIncidentDto> active = game.GetActiveIncidents();
            var activeIds = new HashSet<Guid>();
            if (active != null)
            {
                for (int i = 0; i < active.Count; i++)
                {
                    activeIds.Add(active[i].Id);
                }
            }

            // Remove stale incident cards that have resolved or escalated.
            for (int i = _items.Count - 1; i >= 0; i--)
            {
                NotificationItem item = _items[i];
                if (item.Kind == NotificationKind.IncidentSpawned && item.IncidentId.HasValue)
                {
                    if (!activeIds.Contains(item.IncidentId.Value))
                    {
                        _items.RemoveAt(i);
                        _dirty = true;
                    }
                }
            }

            // Seed missing active incidents (e.g., after save load) and refresh countdown text.
            if (active != null)
            {
                for (int i = 0; i < active.Count; i++)
                {
                    HotelIncidentDto dto = active[i];
                    NotificationItem existing = FindByIncidentId(dto.Id);
                    string nextBody = BuildIncidentBody(dto);
                    if (existing != null)
                    {
                        if (existing.Body != nextBody || existing.SuggestedCompensation != dto.SuggestedCompensation)
                        {
                            existing.Body = nextBody;
                            existing.SuggestedCompensation = dto.SuggestedCompensation;
                            existing.TargetRoomId = dto.TargetPlacedRoomId;
                            _dirty = true;
                        }
                    }
                    else if (!_dismissedIncidentIds.Contains(dto.Id))
                    {
                        int? tx = null;
                        int? ty = null;
                        if (dto.TargetPlacedRoomId.HasValue)
                        {
                            RoomDetailDto detail = game.GetRoomDetails(dto.TargetPlacedRoomId.Value);
                            if (detail != null && detail.Room != null)
                            {
                                tx = detail.Room.WorkAnchorX;
                                ty = detail.Room.WorkAnchorY;
                            }
                        }

                        Push(new NotificationItem
                        {
                            Key = "inc_" + dto.Id,
                            Kind = NotificationKind.IncidentSpawned,
                            Severity = ToastSeverity.Error,
                            Title = "INCIDENT: " + UiTheme.FormatIncidentType(dto.Type).ToUpperInvariant(),
                            Body = nextBody,
                            ExpireTime = -1f,
                            IncidentId = dto.Id,
                            TargetRoomId = dto.TargetPlacedRoomId,
                            TargetTileX = tx,
                            TargetTileY = ty,
                            SuggestedCompensation = dto.SuggestedCompensation
                        });
                    }
                }
            }
        }

        public void ClearAll()
        {
            _items.Clear();
            _dismissedIncidentIds.Clear();
            _dirty = true;
        }

        private void Update()
        {
            float now = Time.unscaledTime;
            for (int i = _items.Count - 1; i >= 0; i--)
            {
                NotificationItem item = _items[i];
                if (item.ExpireTime > 0f && now >= item.ExpireTime)
                {
                    _items.RemoveAt(i);
                    _dirty = true;
                }
            }

            if (_dirty && now >= _nextRebuildAllowedTime)
            {
                _dirty = false;
                _nextRebuildAllowedTime = now + 0.08f;
                Rebuild();
            }
        }

        private void TrimToMaxVisible()
        {
            while (_items.Count > MaxVisible)
            {
                // Prefer dropping oldest non-incident card first.
                int dropIndex = -1;
                for (int i = _items.Count - 1; i >= 0; i--)
                {
                    if (_items[i].Kind != NotificationKind.IncidentSpawned)
                    {
                        dropIndex = i;
                        break;
                    }
                }

                if (dropIndex < 0)
                {
                    dropIndex = _items.Count - 1;
                }

                _items.RemoveAt(dropIndex);
            }
        }

        private NotificationItem FindByIncidentId(Guid incidentId)
        {
            for (int i = 0; i < _items.Count; i++)
            {
                if (_items[i].IncidentId.HasValue && _items[i].IncidentId.Value == incidentId)
                {
                    return _items[i];
                }
            }

            return null;
        }

        private void Rebuild()
        {
            if (_containerRt == null) return;
            UiFactory.ClearChildren(_containerRt);

            for (int i = 0; i < _items.Count; i++)
            {
                BuildCard(_items[i]);
            }
        }

        private void BuildCard(NotificationItem item)
        {
            Color bg;
            Color accent;
            Sprite icon;
            ResolveVisualStyle(item, out bg, out accent, out icon);

            RectTransform card = UiFactory.CreateCard("Notif_" + item.Key, _containerRt, bg, accent, new RectOffset(12, 10, 9, 9), 5f, false, accent);

            // Header row: icon + title + Jump/Action + Dismiss (X)
            RectTransform top = UiFactory.CreateRow("Top", card, 5f, TextAnchor.MiddleLeft);

            RectTransform iconRt = UiFactory.CreateRect("Icon", top);
            UiFactory.AddIconImage(iconRt.gameObject, icon, accent, false);
            UiFactory.SetLayout(iconRt.gameObject, minWidth: 13f, minHeight: 13f, prefWidth: 13f, prefHeight: 13f);

            Text titleLbl = UiFactory.CreateLabel("Title", top, item.Title, 11, accent, TextAnchor.MiddleLeft, FontStyle.Bold);
            UiFactory.SetLayout(titleLbl.gameObject, flexWidth: 1f, prefHeight: 16f);

            string capturedKey = item.Key;
            if (item.Kind == NotificationKind.IncidentSpawned && item.IncidentId.HasValue)
            {
                Guid incId = item.IncidentId.Value;
                Button resToggle = UiFactory.CreateButton(
                    "ToggleResolve",
                    top,
                    item.Expanded ? "Hide" : "Resolve",
                    item.Expanded ? UiTheme.BtnNeutral : UiTheme.DangerBtn,
                    UiTheme.TextPrimary,
                    () =>
                    {
                        item.Expanded = !item.Expanded;
                        _dirty = true;
                        if (item.Expanded && _root != null)
                        {
                            _root.FocusIncidentTarget(incId, item.TargetRoomId, item.TargetTileX, item.TargetTileY);
                        }
                    },
                    10,
                    58f,
                    22f,
                    UiTheme.Danger);
                UiFactory.SetLayout(resToggle.gameObject, minWidth: 58f, prefWidth: 58f, prefHeight: 22f);
            }

            if (item.TargetTileX.HasValue && item.TargetTileY.HasValue)
            {
                int tx = item.TargetTileX.Value;
                int ty = item.TargetTileY.Value;
                PlacedRoomId? rId = item.TargetRoomId;
                UiFactory.CreateButton(
                    "Jump",
                    top,
                    "Jump",
                    UiTheme.AccentSoft,
                    UiTheme.TextPrimary,
                    () =>
                    {
                        if (_root != null)
                        {
                            _root.FocusTile(tx, ty);
                            if (rId.HasValue)
                            {
                                _root.InspectRoomById(rId.Value);
                            }
                        }
                    },
                    10,
                    44f,
                    22f,
                    UiTheme.BorderAccent);
            }
            else if (item.PrimaryAction != null && !string.IsNullOrEmpty(item.PrimaryActionLabel))
            {
                Action act = item.PrimaryAction;
                UiFactory.CreateButton(
                    "Action",
                    top,
                    item.PrimaryActionLabel,
                    UiTheme.AccentSoft,
                    UiTheme.TextPrimary,
                    () =>
                    {
                        act();
                        if (item.Kind != NotificationKind.IncidentSpawned)
                        {
                            Dismiss(capturedKey);
                        }
                    },
                    10,
                    56f,
                    22f,
                    UiTheme.BorderAccent);
            }

            UiFactory.CreateButton("Dismiss", top, "X", UiTheme.BtnNeutral, UiTheme.TextSecondary, () => Dismiss(capturedKey), 10, 22f, 22f);

            // Body text (clicking body on incident toggles inline resolve & jumps)
            Text bodyLbl = UiFactory.CreateLabel("Body", card, item.Body, UiTheme.FontCaption, UiTheme.TextPrimary, TextAnchor.MiddleLeft, FontStyle.Normal, wrap: true);
            var bodyLe = bodyLbl.gameObject.AddComponent<LayoutElement>();
            bodyLe.minHeight = 16f;

            if (item.Kind == NotificationKind.IncidentSpawned && item.IncidentId.HasValue)
            {
                Guid incId = item.IncidentId.Value;
                RectTransform cardRoot = UiFactory.GetCardRoot(card);
                if (cardRoot != null)
                {
                    var cardBtn = cardRoot.gameObject.AddComponent<Button>();
                    cardBtn.transition = Selectable.Transition.None;
                    cardBtn.onClick.AddListener(() =>
                    {
                        item.Expanded = true;
                        _dirty = true;
                        if (_root != null)
                        {
                            _root.FocusIncidentTarget(incId, item.TargetRoomId, item.TargetTileX, item.TargetTileY);
                        }
                    });
                }

                if (item.Expanded)
                {
                    string sym = _root != null && _root.Game != null && _root.Game.HasActiveGame
                        ? UiTheme.GetCurrencySymbol(_root.Game.GetKpiSummary().CurrencyCode)
                        : "\u20AC";
                    RectTransform actRow = UiFactory.CreateRow("ResolveRow", card, 4f);
                    UiFactory.CreateButton(
                        "Comp80",
                        actRow,
                        "Comp 80% (" + UiTheme.FormatMoney(item.SuggestedCompensation, sym) + ")",
                        UiTheme.SuccessBtn,
                        UiTheme.TextPrimary,
                        () => Resolve(incId, IncidentResponse.Compensate80Pct),
                        9,
                        0f,
                        24f,
                        UiTheme.Success);
                    UiFactory.SetLayout(actRow.GetChild(actRow.childCount - 1).gameObject, flexWidth: 1.4f);

                    UiFactory.CreateButton(
                        "Repair",
                        actRow,
                        "Repair",
                        UiTheme.WarningBtn,
                        UiTheme.TextPrimary,
                        () => Resolve(incId, IncidentResponse.QuickRepair),
                        9,
                        0f,
                        24f,
                        UiTheme.Warning);
                    UiFactory.SetLayout(actRow.GetChild(actRow.childCount - 1).gameObject, flexWidth: 0.8f);

                    UiFactory.CreateButton(
                        "Apologize",
                        actRow,
                        "Apologize",
                        UiTheme.BtnNeutral,
                        UiTheme.TextSecondary,
                        () => Resolve(incId, IncidentResponse.ApologizeOnly),
                        9,
                        0f,
                        24f);
                    UiFactory.SetLayout(actRow.GetChild(actRow.childCount - 1).gameObject, flexWidth: 0.9f);
                }
            }
        }

        private void Resolve(Guid incidentId, IncidentResponse response)
        {
            if (_root != null)
            {
                _root.ResolveIncidentFromUi(incidentId, response);
            }
        }

        private void Dismiss(string key)
        {
            for (int i = _items.Count - 1; i >= 0; i--)
            {
                if (_items[i].Key == key)
                {
                    if (_items[i].IncidentId.HasValue)
                    {
                        _dismissedIncidentIds.Add(_items[i].IncidentId.Value);
                    }

                    _items.RemoveAt(i);
                    _dirty = true;
                    break;
                }
            }
        }

        private static string BuildIncidentBody(HotelIncidentDto dto)
        {
            string roomPart = string.IsNullOrEmpty(dto.UnitNumber) ? "Hotel" : ("Rm " + dto.UnitNumber);
            string summary = string.IsNullOrEmpty(dto.Summary) ? UiTheme.FormatIncidentType(dto.Type) : dto.Summary;
            return roomPart + " - " + summary + " (" + Mathf.Max(0, dto.MinutesRemaining) + "m left)";
        }

        private static void ResolveVisualStyle(NotificationItem item, out Color bg, out Color accent, out Sprite icon)
        {
            switch (item.Kind)
            {
                case NotificationKind.IncidentSpawned:
                    bg = UiTheme.DangerBg; accent = UiTheme.Danger; icon = UiIcons.AlertBell; return;
                case NotificationKind.CriticRevealed:
                    bg = new Color(0.22f, 0.17f, 0.05f, 0.97f); accent = UiTheme.AccentGold; icon = UiIcons.Star; return;
                case NotificationKind.NightReport:
                    bg = UiTheme.InfoBg; accent = UiTheme.Info; icon = UiIcons.Report; return;
                case NotificationKind.LowMorale:
                    bg = UiTheme.WarningBg; accent = UiTheme.Warning; icon = UiIcons.Staff; return;
                case NotificationKind.TierUnlocked:
                    bg = UiTheme.PurpleBg; accent = UiTheme.Purple; icon = UiIcons.Trophy; return;
                case NotificationKind.BankruptcyWarning:
                    bg = UiTheme.DangerBg; accent = UiTheme.Danger; icon = UiIcons.Warning; return;
                case NotificationKind.CriticalAlert:
                    bg = UiTheme.DangerBg; accent = UiTheme.Warning; icon = UiIcons.AlertBell; return;
                default:
                    switch (item.Severity)
                    {
                        case ToastSeverity.Success: bg = UiTheme.SuccessBg; accent = UiTheme.Success; icon = UiIcons.Check; return;
                        case ToastSeverity.Warning: bg = UiTheme.WarningBg; accent = UiTheme.Warning; icon = UiIcons.Warning; return;
                        case ToastSeverity.Error: bg = UiTheme.DangerBg; accent = UiTheme.Danger; icon = UiIcons.Warning; return;
                        default: bg = UiTheme.InfoBg; accent = UiTheme.BorderAccent; icon = UiIcons.InfoCircle; return;
                    }
            }
        }
    }
}
