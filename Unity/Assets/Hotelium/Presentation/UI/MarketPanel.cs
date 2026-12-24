using System;
using System.Collections.Generic;
using Hotelium.Application.Common;
using Hotelium.Application.Queries;
using Hotelium.Domain.Common;
using UnityEngine;
using UnityEngine.UI;

namespace Hotelium.Presentation.UI
{
    /// <summary>
    /// Market & Pricing tab: per-RoomType nightly rate slider/input controls,
    /// marketing campaign tier selector, turned-away stats, and 7 guest segment demand shares.
    /// </summary>
    public sealed class MarketPanel : MonoBehaviour
    {
        private HoteliumUiRoot _root;
        private Text _demandSummaryLabel;
        private RectTransform _scrollContent;

        private readonly Dictionary<RoomTypeId, RateRowWidgets> _rateRows = new Dictionary<RoomTypeId, RateRowWidgets>();
        private readonly Dictionary<MarketingTier, Button> _marketingButtons = new Dictionary<MarketingTier, Button>();
        private readonly Dictionary<GuestSegment, SegmentWidgets> _segmentRows = new Dictionary<GuestSegment, SegmentWidgets>();
        private string _lastStructureSig = string.Empty;

        // Persistent Booking Channel Mix controls
        private Slider _otaSlider;
        private Text _otaMixLabel;
        private Text _feeTradeoffLabel;
        private bool _otaDirtyFromUser;
        private float _pendingOtaShare = 50f;

        // Persistent Forecast Strip
        private RectTransform _forecastBadge;
        private Text _forecastEventsLabel;

        private sealed class RateRowWidgets
        {
            public RoomTypeId Id;
            public Slider Slider;
            public InputField Input;
            public Text BoundsLabel;
            public Text OccLabel;
            public decimal LastAppliedRate;
        }

        private sealed class SegmentWidgets
        {
            public RectTransform Bar;
            public Text ShareLabel;
        }

        public void Initialize(HoteliumUiRoot root, RectTransform parent)
        {
            _root = root;
            UiFactory.Stretch(parent);

            RectTransform col = UiFactory.CreateColumn("MarketRoot", parent, 8f, new RectOffset(10, 10, 8, 8));
            UiFactory.Stretch(col);

            RectTransform summaryCard = UiFactory.CreateCard("Summary", col, UiTheme.BgCard, UiTheme.BorderSubtle, new RectOffset(10, 10, 6, 6), 4f);
            _demandSummaryLabel = UiFactory.CreateLabel("DemandSummary", summaryCard, "Turned Away: 0 today / 0 total", UiTheme.FontSmall, UiTheme.TextPrimary, TextAnchor.MiddleLeft, FontStyle.Bold);
            UiFactory.SetLayout(_demandSummaryLabel.gameObject, prefHeight: 20f);

            // Weather / Weekend / Upcoming Holiday Events strip
            RectTransform forecastCard = UiFactory.CreateCard("ForecastStrip", col, UiTheme.BgCardAlt, UiTheme.BorderSubtle, new RectOffset(10, 10, 6, 6), 3f);
            RectTransform fcTop = UiFactory.CreateRow("FcTop", forecastCard, 6f);
            _forecastBadge = UiFactory.CreateBadge("FcBadge", fcTop, "SUN", UiTheme.BgCard, UiTheme.AccentGold, 10, 19f, UiIcons.WeatherSun);
            _forecastEventsLabel = UiFactory.CreateLabel("FcEvents", fcTop, "No upcoming holiday events", UiTheme.FontCaption, UiTheme.TextSecondary, TextAnchor.MiddleLeft, FontStyle.Normal, wrap: true);
            UiFactory.SetLayout(_forecastEventsLabel.gameObject, flexWidth: 1f, minHeight: 18f);

            // Booking Channel Mix card (Direct vs OTA slider)
            RectTransform channelCard = UiFactory.CreateCard("ChannelMixCard", col, UiTheme.BgCard, UiTheme.BorderSubtle, new RectOffset(10, 10, 6, 6), 4f);
            RectTransform chTop = UiFactory.CreateRow("ChTop", channelCard, 6f);
            Text chHdr = UiFactory.CreateLabel("ChHdr", chTop, "BOOKING CHANNEL MIX", 10, UiTheme.Info, TextAnchor.MiddleLeft, FontStyle.Bold);
            UiFactory.SetLayout(chHdr.gameObject, flexWidth: 1f, prefHeight: 16f);
            _otaMixLabel = UiFactory.CreateLabel("MixVal", chTop, "Direct 50% / OTA 50%", UiTheme.FontCaption, UiTheme.TextPrimary, TextAnchor.MiddleRight, FontStyle.Bold);
            UiFactory.SetLayout(_otaMixLabel.gameObject, minWidth: 150f, prefWidth: 165f, prefHeight: 16f);

            RectTransform chCtrl = UiFactory.CreateRow("ChCtrl", channelCard, 8f);
            Text dirTag = UiFactory.CreateLabel("DirTag", chCtrl, "Direct", 10, UiTheme.Success, TextAnchor.MiddleLeft, FontStyle.Bold);
            UiFactory.SetLayout(dirTag.gameObject, minWidth: 38f, prefWidth: 40f, prefHeight: 20f);
            _otaSlider = UiFactory.CreateSlider("OtaSlider", chCtrl, 0f, 100f, 50f, val =>
            {
                _pendingOtaShare = Mathf.Round(val);
                _otaDirtyFromUser = true;
                int ota = Mathf.RoundToInt(_pendingOtaShare);
                _otaMixLabel.text = "Direct " + (100 - ota) + "% / OTA " + ota + "%";
            }, wholeNumbers: true, height: 22f);
            Text otaTag = UiFactory.CreateLabel("OtaTag", chCtrl, "OTA", 10, UiTheme.Warning, TextAnchor.MiddleRight, FontStyle.Bold);
            UiFactory.SetLayout(otaTag.gameObject, minWidth: 28f, prefWidth: 30f, prefHeight: 20f);
            UiFactory.CreateButton("ApplyOta", chCtrl, "Apply", UiTheme.AccentSoft, UiTheme.TextPrimary, OnApplyOtaClicked, 10, 56f, 24f, UiTheme.BorderAccent);

            _feeTradeoffLabel = UiFactory.CreateLabel("FeeInfo", channelCard, "Direct (6% fee) vs OTA (18% fee)  \u00B7  Demand boost 1.00x", UiTheme.FontCaption, UiTheme.TextMuted);
            UiFactory.SetLayout(_feeTradeoffLabel.gameObject, prefHeight: 15f);

            RectTransform scroll = UiFactory.CreateScrollView("MarketScroll", col, out _scrollContent, out _, 8f);
            UiFactory.SetLayout(scroll.gameObject, flexHeight: 1f);
        }

        public void Refresh(IGameApplicationService game, bool force = false)
        {
            if (game == null || !game.HasActiveGame) return;

            MarketDashboardReadModel market = game.GetMarketView();
            string sym = UiTheme.GetCurrencySymbol(market.CurrencyCode);

            _demandSummaryLabel.text = "Turned Away: " + market.TurnedAwayToday + " today / " + market.TotalTurnedAway + " total" +
                                       "  \u00B7  Marketing: " + UiTheme.FormatMarketingTier(market.ActiveMarketingTier) +
                                       " (" + UiTheme.FormatMoney(market.ActiveMarketingDailyCost, sym) + "/d, " +
                                       market.ActiveMarketingDemandMultiplier.ToString("0.00") + "x)";

            // Update Forecast Strip
            string fcBadgeText = UiTheme.FormatWeatherShort(market.TodayWeather) + (market.IsWeekend ? " WKND" : string.Empty);
            Color fcBg = market.IsWeekend ? UiTheme.SuccessBg : UiTheme.BgCard;
            Color fcFg = market.IsWeekend ? UiTheme.Success : UiTheme.AccentGold;
            UiFactory.SetBadgeText(_forecastBadge, fcBadgeText, fcBg, fcFg);
            Transform fcIconTf = _forecastBadge.Find("Icon");
            if (fcIconTf != null)
            {
                Image fcIcon = fcIconTf.GetComponent<Image>();
                if (fcIcon != null) fcIcon.sprite = UiTheme.GetWeatherIcon(market.TodayWeather);
            }

            var fcText = new System.Text.StringBuilder();
            if (!string.IsNullOrEmpty(market.ActiveCalendarEvent))
            {
                fcText.Append("Now: ").Append(market.ActiveCalendarEvent);
            }
            if (market.UpcomingEvents != null && market.UpcomingEvents.Count > 0)
            {
                int maxEv = Math.Min(3, market.UpcomingEvents.Count);
                for (int i = 0; i < maxEv; i++)
                {
                    CalendarEventViewDto ev = market.UpcomingEvents[i];
                    if (fcText.Length > 0) fcText.Append("  |  ");
                    fcText.Append(ev.Name).Append(" (").Append(ev.DaysUntil <= 0 ? "today" : ("in " + ev.DaysUntil + "d"))
                        .Append(", ").Append(ev.DemandMultiplier.ToString("0.00")).Append("x)");
                }
            }
            _forecastEventsLabel.text = fcText.Length > 0 ? fcText.ToString() : "No upcoming holiday events";

            // Update Booking Channel Mix card
            ChannelMixDto mix = game.GetChannelMix();
            float serverOta = mix != null ? mix.OtaSharePercent : market.OtaSharePercent;
            float directPct = mix != null ? mix.DirectSharePercent : (100f - serverOta);
            float directFee = mix != null ? mix.DirectCommissionPct : 6f;
            float otaFee = mix != null ? mix.OtaCommissionPct : 18f;
            float boost = mix != null ? mix.DemandBoostMultiplier : 1.0f;

            if (force || !_otaDirtyFromUser)
            {
                _pendingOtaShare = serverOta;
                _otaDirtyFromUser = false;
                _otaSlider.SetValueWithoutNotify(serverOta);
                _otaMixLabel.text = "Direct " + Mathf.RoundToInt(directPct) + "% / OTA " + Mathf.RoundToInt(serverOta) + "%";
            }
            _feeTradeoffLabel.text = "Direct (" + directFee.ToString("0") + "% fee) vs OTA (" + otaFee.ToString("0") + "% fee)  \u00B7  Demand boost " + boost.ToString("0.00") + "x";

            string sig = BuildSignature(market);
            if (force || sig != _lastStructureSig)
            {
                _lastStructureSig = sig;
                RebuildContent(market, sym);
                return;
            }

            // Incremental update without destroying active sliders or focused inputs.
            UpdatePricingRows(market.RoomTypePricing, sym);
            UpdateMarketingButtons(market.MarketingOffers, sym);
            UpdateSegmentBars(market.SegmentShares);
        }

        private static string BuildSignature(MarketDashboardReadModel market)
        {
            var sb = new System.Text.StringBuilder();
            if (market.RoomTypePricing != null)
            {
                for (int i = 0; i < market.RoomTypePricing.Count; i++)
                {
                    RoomTypeViewDto rt = market.RoomTypePricing[i];
                    sb.Append(rt.Id).Append(rt.IsUnlocked ? '1' : '0').Append(';');
                }
            }

            sb.Append('|');
            if (market.MarketingOffers != null)
            {
                for (int i = 0; i < market.MarketingOffers.Count; i++)
                {
                    sb.Append((int)market.MarketingOffers[i].Tier).Append(market.MarketingOffers[i].IsUnlocked ? '1' : '0');
                }
            }

            return sb.ToString();
        }

        private void RebuildContent(MarketDashboardReadModel market, string sym)
        {
            UiFactory.ClearChildren(_scrollContent);
            _rateRows.Clear();
            _marketingButtons.Clear();
            _segmentRows.Clear();

            // Section 1: Room Type Pricing
            Text priceHdr = UiFactory.CreateLabel("PriceHdr", _scrollContent, "NIGHTLY RATES BY ROOM TYPE", UiTheme.FontCaption, UiTheme.TextMuted, TextAnchor.MiddleLeft, FontStyle.Bold);
            UiFactory.SetLayout(priceHdr.gameObject, prefHeight: 16f);

            if (market.RoomTypePricing != null)
            {
                for (int i = 0; i < market.RoomTypePricing.Count; i++)
                {
                    RoomTypeViewDto rt = market.RoomTypePricing[i];
                    BuildRateCard(rt, sym);
                }
            }

            // Section 2: Marketing Campaigns
            Text mktHdr = UiFactory.CreateLabel("MktHdr", _scrollContent, "MARKETING CAMPAIGN (ONE ACTIVE)", UiTheme.FontCaption, UiTheme.TextMuted, TextAnchor.MiddleLeft, FontStyle.Bold);
            UiFactory.SetLayout(mktHdr.gameObject, prefHeight: 20f);

            if (market.MarketingOffers != null)
            {
                for (int i = 0; i < market.MarketingOffers.Count; i++)
                {
                    BuildMarketingCard(market.MarketingOffers[i], sym);
                }
            }

            // Section 3: Guest Segment Demand Shares
            Text segHdr = UiFactory.CreateLabel("SegHdr", _scrollContent, "GUEST SEGMENT DEMAND SHARES", UiTheme.FontCaption, UiTheme.TextMuted, TextAnchor.MiddleLeft, FontStyle.Bold);
            UiFactory.SetLayout(segHdr.gameObject, prefHeight: 20f);

            RectTransform segCard = UiFactory.CreateCard("SegmentsCard", _scrollContent, UiTheme.BgCard, UiTheme.BorderSubtle, new RectOffset(10, 10, 8, 8), 5f);
            if (market.SegmentShares != null)
            {
                for (int i = 0; i < market.SegmentShares.Count; i++)
                {
                    SegmentShareDto seg = market.SegmentShares[i];
                    RectTransform row = UiFactory.CreateRow("Seg_" + seg.Segment, segCard, 8f);
                    Text nameLbl = UiFactory.CreateLabel("Name", row, UiTheme.FormatSegment(seg.Segment), UiTheme.FontSmall, UiTheme.TextSecondary);
                    UiFactory.SetLayout(nameLbl.gameObject, minWidth: 105f, prefWidth: 110f, prefHeight: 18f);

                    RectTransform bar = UiFactory.CreateProgressBar("Bar", row, seg.SharePercent / 100f, GetSegmentColor(seg.Segment), 10f);
                    Text pctLbl = UiFactory.CreateLabel("Pct", row, seg.SharePercent.ToString("0.0") + "% (" + seg.GuestCount + ")", UiTheme.FontCaption, UiTheme.TextPrimary, TextAnchor.MiddleRight);
                    UiFactory.SetLayout(pctLbl.gameObject, minWidth: 88f, prefWidth: 92f, prefHeight: 18f);

                    _segmentRows[seg.Segment] = new SegmentWidgets { Bar = bar, ShareLabel = pctLbl };
                }
            }
        }

        private void BuildRateCard(RoomTypeViewDto rt, string sym)
        {
            RectTransform card = UiFactory.CreateCard("Rate_" + rt.Code, _scrollContent, UiTheme.BgCard, rt.IsUnlocked ? UiTheme.BorderSubtle : UiTheme.BorderSubtle, new RectOffset(10, 10, 7, 7), 4f);

            RectTransform topRow = UiFactory.CreateRow("Top", card, 6f);
            Text nameLbl = UiFactory.CreateLabel("Name", topRow, rt.Name + " (" + rt.Code + ")", UiTheme.FontSmall, rt.IsUnlocked ? UiTheme.TextPrimary : UiTheme.TextMuted, TextAnchor.MiddleLeft, FontStyle.Bold);
            UiFactory.SetLayout(nameLbl.gameObject, flexWidth: 1f, prefHeight: 18f);

            if (!rt.IsUnlocked)
            {
                UiFactory.CreateBadge("Lock", topRow, "LOCKED " + UiTheme.FormatTierShort(rt.UnlockTier), UiTheme.BgInput, UiTheme.TextMuted, 9, 17f);
            }

            Text occLbl = UiFactory.CreateLabel("Occ", topRow, FormatRoomTypeOcc(rt), UiTheme.FontCaption, UiTheme.TextSecondary, TextAnchor.MiddleRight);
            UiFactory.SetLayout(occLbl.gameObject, minWidth: 135f, prefWidth: 140f, prefHeight: 18f);

            Text boundsLbl = UiFactory.CreateLabel(
                "Bounds",
                card,
                "Base: " + UiTheme.FormatMoney(rt.BaseNightlyPrice, sym) +
                "  \u00B7  Range: " + UiTheme.FormatMoney(rt.MinAllowedRate, sym) + "\u2013" + UiTheme.FormatMoney(rt.MaxAllowedRate, sym) +
                "  \u00B7  Current: " + UiTheme.FormatMoney(rt.PlayerNightlyRate, sym),
                UiTheme.FontCaption,
                UiTheme.TextMuted);
            UiFactory.SetLayout(boundsLbl.gameObject, prefHeight: 15f);

            RectTransform ctrlRow = UiFactory.CreateRow("Ctrl", card, 8f);
            RoomTypeId id = rt.Id;

            InputField rateInput = UiFactory.CreateInputField("RateInput", ctrlRow, rt.PlayerNightlyRate.ToString("0"), rt.PlayerNightlyRate.ToString("0"), InputField.ContentType.DecimalNumber, 26f, 12);
            UiFactory.SetLayout(rateInput.gameObject, minWidth: 74f, prefWidth: 78f);

            Slider slider = UiFactory.CreateSlider(
                "RateSlider",
                ctrlRow,
                (float)rt.MinAllowedRate,
                (float)rt.MaxAllowedRate,
                (float)rt.PlayerNightlyRate,
                val =>
                {
                    rateInput.SetTextWithoutNotify(Mathf.Round(val).ToString("0"));
                },
                wholeNumbers: true,
                height: 22f);

            Button applyBtn = UiFactory.CreateButton("Apply", ctrlRow, "Set Rate", UiTheme.AccentSoft, UiTheme.TextPrimary, () =>
            {
                if (decimal.TryParse(rateInput.text, out decimal parsed))
                {
                    ApplyRoomRate(id, parsed);
                }
                else
                {
                    ApplyRoomRate(id, (decimal)Mathf.Round(slider.value));
                }
            }, 11, 74f, 26f, UiTheme.BorderAccent);

            slider.interactable = rt.IsUnlocked;
            rateInput.interactable = rt.IsUnlocked;
            applyBtn.interactable = rt.IsUnlocked;

            _rateRows[id] = new RateRowWidgets
            {
                Id = id,
                Slider = slider,
                Input = rateInput,
                BoundsLabel = boundsLbl,
                OccLabel = occLbl,
                LastAppliedRate = rt.PlayerNightlyRate
            };
        }

        private void BuildMarketingCard(MarketingTierOfferDto offer, string sym)
        {
            RectTransform card = UiFactory.CreateCard("Mkt_" + offer.Tier, _scrollContent, offer.IsActive ? UiTheme.InfoBg : UiTheme.BgCard, offer.IsActive ? UiTheme.BorderAccent : UiTheme.BorderSubtle, new RectOffset(10, 10, 6, 6), 8f, horizontal: true);

            RectTransform infoCol = UiFactory.CreateColumn("Info", card, 2f);
            UiFactory.SetLayout(infoCol.gameObject, flexWidth: 1f);

            Text title = UiFactory.CreateLabel("Title", infoCol, UiTheme.FormatMarketingTier(offer.Tier), UiTheme.FontSmall, offer.IsUnlocked ? UiTheme.TextPrimary : UiTheme.TextMuted, TextAnchor.MiddleLeft, FontStyle.Bold);
            UiFactory.SetLayout(title.gameObject, prefHeight: 18f);

            string req = offer.IsUnlocked
                ? (UiTheme.FormatMoney(offer.DailyCost, sym) + "/day  \u00B7  Demand " + offer.DemandMultiplier.ToString("0.00") + "x")
                : ("Requires " + UiTheme.FormatTierShort(offer.RequiredProgressionTier) + " & Rep \u2265 " + offer.MinReputation.ToString("0"));
            Text meta = UiFactory.CreateLabel("Meta", infoCol, req, UiTheme.FontCaption, offer.IsActive ? UiTheme.Info : UiTheme.TextMuted);
            UiFactory.SetLayout(meta.gameObject, prefHeight: 15f);

            MarketingTier tier = offer.Tier;
            Button btn = UiFactory.CreateButton(
                "Btn_" + tier,
                card,
                offer.IsActive ? "Active" : (offer.IsUnlocked ? "Activate" : "Locked"),
                offer.IsActive ? UiTheme.SuccessBtn : (offer.IsUnlocked ? UiTheme.BtnNeutral : UiTheme.BtnDisabled),
                offer.IsActive ? UiTheme.TextPrimary : (offer.IsUnlocked ? UiTheme.TextPrimary : UiTheme.TextDisabled),
                () => ApplyMarketing(tier),
                11,
                84f,
                28f,
                offer.IsActive ? UiTheme.Success : UiTheme.BorderSubtle);
            btn.interactable = offer.IsUnlocked && !offer.IsActive;
            _marketingButtons[tier] = btn;
        }

        private void UpdatePricingRows(IReadOnlyList<RoomTypeViewDto> types, string sym)
        {
            if (types == null) return;
            for (int i = 0; i < types.Count; i++)
            {
                RoomTypeViewDto rt = types[i];
                if (!_rateRows.TryGetValue(rt.Id, out RateRowWidgets w)) continue;

                w.OccLabel.text = FormatRoomTypeOcc(rt);
                w.BoundsLabel.text = "Base: " + UiTheme.FormatMoney(rt.BaseNightlyPrice, sym) +
                                     "  \u00B7  Range: " + UiTheme.FormatMoney(rt.MinAllowedRate, sym) + "\u2013" + UiTheme.FormatMoney(rt.MaxAllowedRate, sym) +
                                     "  \u00B7  Current: " + UiTheme.FormatMoney(rt.PlayerNightlyRate, sym);

                if (rt.PlayerNightlyRate != w.LastAppliedRate && !w.Input.isFocused)
                {
                    w.LastAppliedRate = rt.PlayerNightlyRate;
                    w.Slider.SetValueWithoutNotify((float)rt.PlayerNightlyRate);
                    w.Input.SetTextWithoutNotify(rt.PlayerNightlyRate.ToString("0"));
                }
            }
        }

        private void UpdateMarketingButtons(IReadOnlyList<MarketingTierOfferDto> offers, string sym)
        {
            if (offers == null) return;
            for (int i = 0; i < offers.Count; i++)
            {
                MarketingTierOfferDto o = offers[i];
                if (!_marketingButtons.TryGetValue(o.Tier, out Button btn)) continue;
                btn.interactable = o.IsUnlocked && !o.IsActive;
                UiFactory.SetButtonStyle(
                    btn,
                    o.IsActive ? UiTheme.SuccessBtn : (o.IsUnlocked ? UiTheme.BtnNeutral : UiTheme.BtnDisabled),
                    o.IsActive ? UiTheme.TextPrimary : (o.IsUnlocked ? UiTheme.TextPrimary : UiTheme.TextDisabled),
                    o.IsActive ? UiTheme.Success : UiTheme.BorderSubtle,
                    o.IsActive ? "Active" : (o.IsUnlocked ? "Activate" : "Locked"));
            }
        }

        private void UpdateSegmentBars(IReadOnlyList<SegmentShareDto> shares)
        {
            if (shares == null) return;
            for (int i = 0; i < shares.Count; i++)
            {
                SegmentShareDto s = shares[i];
                if (!_segmentRows.TryGetValue(s.Segment, out SegmentWidgets w)) continue;
                UiFactory.SetProgressBarValue(w.Bar, s.SharePercent / 100f);
                w.ShareLabel.text = s.SharePercent.ToString("0.0") + "% (" + s.GuestCount + ")";
            }
        }

        private void ApplyRoomRate(RoomTypeId roomTypeId, decimal amount)
        {
            IGameApplicationService game = _root.Game;
            if (game == null || !game.HasActiveGame) return;

            CommandResult<decimal> res = game.SetRoomTypeRate(roomTypeId, amount);
            if (!res.IsSuccess)
            {
                _root.ShowToast(res.ErrorMessage, ToastSeverity.Error);
            }
            else
            {
                string sym = UiTheme.GetCurrencySymbol(game.GetKpiSummary().CurrencyCode);
                _root.ShowToast("Rate updated to " + UiTheme.FormatMoney(res.Value, sym) + "/night.", ToastSeverity.Success);
                if (_rateRows.TryGetValue(roomTypeId, out RateRowWidgets w))
                {
                    w.LastAppliedRate = res.Value;
                    w.Slider.SetValueWithoutNotify((float)res.Value);
                    w.Input.SetTextWithoutNotify(res.Value.ToString("0"));
                }

                _root.NotifyStateChanged();
            }
        }

        private void ApplyMarketing(MarketingTier tier)
        {
            IGameApplicationService game = _root.Game;
            if (game == null || !game.HasActiveGame) return;

            CommandResult res = game.SetMarketingTier(tier);
            if (!res.IsSuccess)
            {
                _root.ShowToast(res.ErrorMessage, ToastSeverity.Error);
            }
            else
            {
                _root.ShowToast("Marketing set to " + UiTheme.FormatMarketingTier(tier) + ".", ToastSeverity.Success);
                _root.NotifyStateChanged();
            }
        }

        private void OnApplyOtaClicked()
        {
            IGameApplicationService game = _root.Game;
            if (game == null || !game.HasActiveGame) return;

            CommandResult res = game.SetOtaShare(_pendingOtaShare);
            if (!res.IsSuccess)
            {
                _root.ShowToast(res.ErrorMessage, ToastSeverity.Error);
            }
            else
            {
                _otaDirtyFromUser = false;
                int ota = Mathf.RoundToInt(_pendingOtaShare);
                _root.ShowToast("Channel mix set: Direct " + (100 - ota) + "% / OTA " + ota + "%.", ToastSeverity.Success);
                _root.NotifyStateChanged();
            }
        }

        private static string FormatRoomTypeOcc(RoomTypeViewDto rt)
        {
            return rt.OccupancyPercent.ToString("0") + "% occ \u00B7 " + rt.OccupiedUnitCount + "/" + rt.BookableUnitCount + " bk";
        }

        private static Color GetSegmentColor(GuestSegment seg)
        {
            switch (seg)
            {
                case GuestSegment.Business: return new Color(0.22f, 0.74f, 0.97f, 1f);
                case GuestSegment.Tourist: return new Color(0.20f, 0.83f, 0.60f, 1f);
                case GuestSegment.Family: return new Color(0.96f, 0.62f, 0.04f, 1f);
                case GuestSegment.EventVisitor: return new Color(0.66f, 0.33f, 0.97f, 1f);
                case GuestSegment.Luxury: return new Color(0.98f, 0.80f, 0.08f, 1f);
                case GuestSegment.Budget: return new Color(0.58f, 0.64f, 0.72f, 1f);
                case GuestSegment.LongStay: return new Color(0.96f, 0.45f, 0.71f, 1f);
                default: return UiTheme.AccentPrimary;
            }
        }
    }
}
