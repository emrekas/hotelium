using System;
using System.Collections.Generic;
using Hotelium.Application.Abstractions;
using Hotelium.Application.Common;
using Hotelium.Application.Events;
using Hotelium.Application.Queries;
using Hotelium.Domain.Events;
using UnityEngine;
using UnityEngine.UI;

namespace Hotelium.Presentation.UI
{
    /// <summary>
    /// Top-center celebratory / alert banner that slides and fades in for exciting moments:
    /// new day, tier unlocked, first check-in, high review/checkout, furniture upgrade, low morale/resignation.
    /// </summary>
    public sealed class EventBannerView : MonoBehaviour
    {
        private sealed class BannerItem
        {
            public string Tag;
            public string Title;
            public Color AccentColor;
            public Color BgColor;
            public float Duration;
        }

        private RectTransform _bannerRt;
        private Image _borderImg;
        private Image _fillImg;
        private Image _tagBgImg;
        private Text _tagLabel;
        private Text _titleLabel;
        private CanvasGroup _canvasGroup;

        private readonly Queue<BannerItem> _queue = new Queue<BannerItem>();
        private BannerItem _activeItem;
        private float _activeElapsed;
        private float _baseTopY = -(UiTheme.TopBarTotalHeight + 10f);

        private IGameApplicationService _boundGame;
        private readonly List<IDisposable> _subscriptions = new List<IDisposable>();
        private string _lastHotelKey = string.Empty;
        private int _lastDayNumber = -1;
        private bool _seenFirstCheckIn;

        private const float BannerWidth = 490f;
        private const float BannerHeight = 48f;
        private const float SlideDistance = 22f;

        public void Initialize(RectTransform parent)
        {
            _bannerRt = UiFactory.CreatePanel("EventBanner", parent, UiTheme.BgPanelSolid, UiTheme.BorderAccent, 2f, false, 10, true);
            _bannerRt.anchorMin = new Vector2(0.5f, 1f);
            _bannerRt.anchorMax = new Vector2(0.5f, 1f);
            _bannerRt.pivot = new Vector2(0.5f, 1f);
            _bannerRt.sizeDelta = new Vector2(BannerWidth, BannerHeight);
            _bannerRt.anchoredPosition = new Vector2(0f, _baseTopY + SlideDistance);

            _borderImg = _bannerRt.GetComponent<Image>();
            RectTransform fill = UiFactory.GetPanelFill(_bannerRt);
            _fillImg = fill.GetComponent<Image>();

            _canvasGroup = _bannerRt.gameObject.AddComponent<CanvasGroup>();
            _canvasGroup.alpha = 0f;
            _canvasGroup.blocksRaycasts = false;
            _canvasGroup.interactable = false;

            var hlg = fill.gameObject.AddComponent<HorizontalLayoutGroup>();
            hlg.padding = new RectOffset(10, 14, 6, 6);
            hlg.spacing = 10f;
            hlg.childAlignment = TextAnchor.MiddleLeft;
            hlg.childControlWidth = true;
            hlg.childControlHeight = true;
            hlg.childForceExpandWidth = false;

            RectTransform tagBadge = UiFactory.CreateBadge("Tag", fill, "EVENT", UiTheme.AccentActive, UiTheme.TextPrimary, 10, 24f);
            _tagBgImg = tagBadge.GetComponent<Image>();
            _tagLabel = tagBadge.GetComponentInChildren<Text>();
            UiFactory.SetLayout(tagBadge.gameObject, minWidth: 92f, prefWidth: 96f, prefHeight: 24f);

            _titleLabel = UiFactory.CreateLabel("Title", fill, string.Empty, UiTheme.FontSubtitle, UiTheme.TextPrimary, TextAnchor.MiddleLeft, FontStyle.Bold);
            UiFactory.SetLayout(_titleLabel.gameObject, flexWidth: 1f, prefHeight: 28f);

            _bannerRt.gameObject.SetActive(false);
        }

        private void OnDisable()
        {
            UnbindEvents();
        }

        public void SetOverdraftVisible(bool overdraftVisible)
        {
            float extra = overdraftVisible ? (UiTheme.OverdraftBannerHeight + 4f) : 0f;
            _baseTopY = -(UiTheme.TopBarTotalHeight + extra + 10f);
        }

        public void BindGame(IGameApplicationService game)
        {
            if (ReferenceEquals(game, _boundGame)) return;
            UnbindEvents();
            _boundGame = game;
            _lastHotelKey = string.Empty;
            _lastDayNumber = -1;
            _seenFirstCheckIn = false;
            _queue.Clear();

            if (game == null) return;
            IGameEventBus bus = game.Events;

            _subscriptions.Add(bus.Subscribe<GameStartedEvent>(e =>
            {
                _seenFirstCheckIn = false;
                _lastDayNumber = -1;
                _queue.Clear();
            }));

            _subscriptions.Add(bus.Subscribe<GameLoadedEvent>(e =>
            {
                _seenFirstCheckIn = true;
                _lastDayNumber = e.DayNumber;
                _queue.Clear();
            }));

            _subscriptions.Add(bus.Subscribe<TierUnlockedEvent>(e =>
                Enqueue("TIER UP", "Unlocked " + UiTheme.FormatTierName(e.NewTier) + "!", UiTheme.Purple, UiTheme.PurpleBg, 3.6f)));

            _subscriptions.Add(bus.Subscribe<GuestCheckedInEvent>(e =>
            {
                if (!_seenFirstCheckIn)
                {
                    _seenFirstCheckIn = true;
                    string guest = string.IsNullOrEmpty(e.GuestName) ? "First Guest" : e.GuestName;
                    Enqueue("FIRST CHECK-IN", guest + " checked in!", UiTheme.Success, UiTheme.SuccessBg, 3.4f);
                }
            }));

            _subscriptions.Add(bus.Subscribe<GuestCheckedOutEvent>(e =>
            {
                if (e.SatisfactionScore >= 85f)
                {
                    string guest = string.IsNullOrEmpty(e.GuestName) ? "Guest" : e.GuestName;
                    Enqueue("5-STAR REVIEW", guest + " rated stay " + e.SatisfactionScore.ToString("0") + "/100!", UiTheme.Gold, new Color(0.24f, 0.19f, 0.04f, 0.96f), 3.2f);
                }
            }));

            _subscriptions.Add(bus.Subscribe<FurniturePlacedEvent>(e =>
                Enqueue("UPGRADED", "Installed " + e.DisplayName + "!", UiTheme.Info, UiTheme.InfoBg, 2.8f)));

            _subscriptions.Add(bus.Subscribe<EmployeeLowMoraleWarningEvent>(e =>
                Enqueue("MORALE ALERT", e.DisplayName + " morale critical (Day " + e.ConsecutiveDays + ")!", UiTheme.Warning, UiTheme.WarningBg, 3.2f)));

            _subscriptions.Add(bus.Subscribe<EmployeeResignedEvent>(e =>
                Enqueue("RESIGNED", e.DisplayName + " left the hotel!", UiTheme.Danger, UiTheme.DangerBg, 3.8f)));
        }

        public void PollState(IGameApplicationService game)
        {
            if (game == null || !game.HasActiveGame) return;
            KpiSummaryDto kpi = game.GetKpiSummary();
            string key = (kpi.ExternalCode ?? string.Empty) + "|" + (kpi.HotelName ?? string.Empty);
            if (key != _lastHotelKey)
            {
                _lastHotelKey = key;
                _lastDayNumber = kpi.DayNumber;
                return;
            }

            if (_lastDayNumber > 0 && kpi.DayNumber > _lastDayNumber)
            {
                _lastDayNumber = kpi.DayNumber;
                Enqueue("NEW DAY", "Day " + kpi.DayNumber + "  -  Occ " + kpi.OccupancyPercent.ToString("0") + "%", UiTheme.Info, UiTheme.InfoBg, 2.8f);
            }
            else
            {
                _lastDayNumber = kpi.DayNumber;
            }
        }

        public void Enqueue(string tag, string title, Color accent, Color bg, float duration = 3.0f)
        {
            if (_queue.Count >= 6) return;
            _queue.Enqueue(new BannerItem
            {
                Tag = tag,
                Title = title,
                AccentColor = accent,
                BgColor = bg,
                Duration = duration
            });
        }

        private void Update()
        {
            if (_bannerRt == null) return;

            if (_activeItem == null)
            {
                if (_queue.Count == 0)
                {
                    if (_bannerRt.gameObject.activeSelf)
                    {
                        _bannerRt.gameObject.SetActive(false);
                    }

                    return;
                }

                _activeItem = _queue.Dequeue();
                _activeElapsed = 0f;
                _borderImg.color = _activeItem.AccentColor;
                _fillImg.color = _activeItem.BgColor;
                _tagBgImg.color = _activeItem.AccentColor;
                _tagLabel.color = (_activeItem.AccentColor == UiTheme.Gold || _activeItem.AccentColor == UiTheme.Warning)
                    ? new Color(0.08f, 0.08f, 0.10f, 1f)
                    : UiTheme.TextPrimary;
                _tagLabel.text = _activeItem.Tag;
                _titleLabel.text = _activeItem.Title;
                _bannerRt.gameObject.SetActive(true);
            }

            _activeElapsed += Time.unscaledDeltaTime;
            float dur = Mathf.Max(1.5f, _activeItem.Duration);
            float fadeIn = 0.25f;
            float fadeOut = 0.45f;

            float alpha;
            float slideOffset;
            if (_activeElapsed < fadeIn)
            {
                float t = _activeElapsed / fadeIn;
                alpha = t;
                slideOffset = Mathf.Lerp(SlideDistance, 0f, 1f - (1f - t) * (1f - t));
            }
            else if (_activeElapsed > dur - fadeOut)
            {
                float t = Mathf.Clamp01((dur - _activeElapsed) / fadeOut);
                alpha = t;
                slideOffset = Mathf.Lerp(-8f, 0f, t);
            }
            else
            {
                alpha = 1f;
                slideOffset = 0f;
            }

            _canvasGroup.alpha = alpha;
            _bannerRt.anchoredPosition = new Vector2(0f, _baseTopY + slideOffset);

            if (_activeElapsed >= dur)
            {
                _activeItem = null;
                _canvasGroup.alpha = 0f;
                _bannerRt.gameObject.SetActive(false);
            }
        }

        private void UnbindEvents()
        {
            for (int i = 0; i < _subscriptions.Count; i++)
            {
                _subscriptions[i].Dispose();
            }

            _subscriptions.Clear();
            _boundGame = null;
        }
    }
}
