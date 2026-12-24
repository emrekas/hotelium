using System.Collections.Generic;
using Hotelium.Application.Common;
using Hotelium.Application.Queries;
using Hotelium.Domain.Common;
using UnityEngine;
using UnityEngine.UI;

namespace Hotelium.Presentation.UI
{
    /// <summary>
    /// Progression & Tiers checklist tab displaying Tier 1-3 vertical-slice requirements
    /// and unlock badges (plus post-MVP tier previews if returned by read model).
    /// </summary>
    public sealed class ProgressionPanel : MonoBehaviour
    {
        private HoteliumUiRoot _root;
        private Text _summaryLabel;
        private RectTransform _scrollContent;
        private string _lastSig = string.Empty;

        public void Initialize(HoteliumUiRoot root, RectTransform parent)
        {
            _root = root;
            UiFactory.Stretch(parent);

            RectTransform col = UiFactory.CreateColumn("ProgressionRoot", parent, 8f, new RectOffset(10, 10, 8, 8));
            UiFactory.Stretch(col);

            RectTransform summaryCard = UiFactory.CreateCard("Summary", col, UiTheme.BgCard, UiTheme.BorderSubtle, new RectOffset(10, 10, 8, 8), 8f, horizontal: true, accentStripeColor: UiTheme.AccentGold);
            RectTransform trophyIcon = UiFactory.CreateRect("TrophyIcon", summaryCard);
            UiFactory.AddIconImage(trophyIcon.gameObject, UiIcons.Trophy, UiTheme.AccentGold, false);
            UiFactory.SetLayout(trophyIcon.gameObject, minWidth: 26f, minHeight: 26f, prefWidth: 26f, prefHeight: 26f);
            _summaryLabel = UiFactory.CreateLabel("SummaryLabel", summaryCard, "Current: Tier 1", UiTheme.FontSmall, UiTheme.TextPrimary, TextAnchor.MiddleLeft, FontStyle.Bold, wrap: true);
            UiFactory.SetLayout(_summaryLabel.gameObject, flexWidth: 1f, prefHeight: 34f);

            RectTransform scroll = UiFactory.CreateScrollView("TiersScroll", col, out _scrollContent, out _, 8f);
            UiFactory.SetLayout(scroll.gameObject, flexHeight: 1f);
        }

        public void Refresh(IGameApplicationService game, bool force = false)
        {
            if (game == null || !game.HasActiveGame) return;

            ProgressionReadModel prog = game.GetProgressionView();
            string sym = UiTheme.GetCurrencySymbol(prog.CurrencyCode);

            _summaryLabel.text = "Current: " + UiTheme.FormatTierName(prog.CurrentTier) + "\n" +
                                 "Rooms: " + prog.CurrentBookableRooms +
                                 "  \u00B7  Rep: " + prog.CurrentReputation.ToString("0.0") +
                                 "  \u00B7  Profitable Mo: " + prog.CurrentProfitableMonths +
                                 "  \u00B7  Cash: " + UiTheme.FormatMoney(prog.CurrentCash, sym);

            string sig = prog.CurrentTier + "|" + prog.CurrentBookableRooms + "|" +
                         Mathf.RoundToInt(prog.CurrentReputation) + "|" +
                         prog.CurrentProfitableMonths + "|" +
                         Mathf.RoundToInt((float)prog.CurrentCash / 100f);

            if (!force && sig == _lastSig) return;
            _lastSig = sig;

            RebuildTiers(prog, sym);
        }

        private void RebuildTiers(ProgressionReadModel prog, string sym)
        {
            UiFactory.ClearChildren(_scrollContent);
            IReadOnlyList<ProgressionTierStatusDto> tiers = prog.AllTiers;
            if (tiers == null) return;

            for (int i = 0; i < tiers.Count; i++)
            {
                ProgressionTierStatusDto t = tiers[i];
                bool isCurrent = t.Tier == prog.CurrentTier;
                Color border = isCurrent ? UiTheme.BorderAccent : (t.IsUnlocked ? UiTheme.Success : UiTheme.BorderSubtle);
                Color bg = isCurrent ? UiTheme.InfoBg : UiTheme.BgCard;
                Color stripe = isCurrent ? UiTheme.AccentGold : (t.IsUnlocked ? UiTheme.Success : UiTheme.BorderSubtle);

                RectTransform card = UiFactory.CreateCard("Tier_" + t.Tier, _scrollContent, bg, border, new RectOffset(10, 10, 8, 8), 4f, horizontal: false, accentStripeColor: stripe);

                RectTransform top = UiFactory.CreateRow("Top", card, 6f);
                Text title = UiFactory.CreateLabel("Title", top, UiTheme.FormatTierName(t.Tier), UiTheme.FontSubtitle, t.IsUnlocked ? UiTheme.TextPrimary : UiTheme.TextSecondary, TextAnchor.MiddleLeft, FontStyle.Bold);
                UiFactory.SetLayout(title.gameObject, flexWidth: 1f, prefHeight: 20f);

                if (isCurrent)
                {
                    UiFactory.CreateBadge("Status", top, "CURRENT", UiTheme.AccentActive, UiTheme.TextPrimary, 9, 18f, UiIcons.Trophy);
                }
                else if (t.IsUnlocked)
                {
                    UiFactory.CreateBadge("Status", top, "UNLOCKED", UiTheme.SuccessBg, UiTheme.Success, 9, 18f, UiIcons.Check);
                }
                else
                {
                    UiFactory.CreateBadge("Status", top, "LOCKED", UiTheme.BgInput, UiTheme.TextMuted, 9, 18f);
                }

                // Requirements checklist
                AddRequirementLine(card, "Bookable Rooms", prog.CurrentBookableRooms >= t.MinBookableRooms, prog.CurrentBookableRooms + " / " + t.MinBookableRooms);
                AddRequirementLine(card, "Reputation", prog.CurrentReputation >= t.MinReputation, prog.CurrentReputation.ToString("0.0") + " / " + t.MinReputation.ToString("0"));
                if (t.MinProfitableMonths > 0)
                {
                    AddRequirementLine(card, "Profitable Months", prog.CurrentProfitableMonths >= t.MinProfitableMonths, prog.CurrentProfitableMonths + " / " + t.MinProfitableMonths);
                }

                if (t.MinCash > 0m)
                {
                    AddRequirementLine(card, "Cash Balance", prog.CurrentCash >= t.MinCash, UiTheme.FormatMoney(prog.CurrentCash, sym) + " / " + UiTheme.FormatMoney(t.MinCash, sym));
                }

                UiFactory.CreateDivider(card);
                Text unlocks = UiFactory.CreateLabel("Unlocks", card, "Unlocks: " + GetUnlockSummary(t.Tier), UiTheme.FontCaption, UiTheme.Info, TextAnchor.UpperLeft, FontStyle.Normal, wrap: true);
                UiFactory.SetLayout(unlocks.gameObject, prefHeight: 30f);
            }
        }

        private static void AddRequirementLine(Transform parent, string label, bool met, string progress)
        {
            RectTransform row = UiFactory.CreateRow("Req_" + label, parent, 6f);
            RectTransform iconRt = UiFactory.CreateRect("Chk", row);
            UiFactory.AddIconImage(iconRt.gameObject, met ? UiIcons.Check : UiSprites.CircleOutline, met ? UiTheme.Success : UiTheme.TextMuted, false);
            UiFactory.SetLayout(iconRt.gameObject, minWidth: 14f, minHeight: 14f, prefWidth: 14f, prefHeight: 14f);

            Text lbl = UiFactory.CreateLabel("Lbl", row, label, UiTheme.FontCaption, met ? UiTheme.TextPrimary : UiTheme.TextSecondary);
            UiFactory.SetLayout(lbl.gameObject, flexWidth: 1f, prefHeight: 16f);

            Text val = UiFactory.CreateLabel("Val", row, progress, UiTheme.FontCaption, met ? UiTheme.Success : UiTheme.TextMuted, TextAnchor.MiddleRight);
            UiFactory.SetLayout(val.gameObject, minWidth: 110f, prefWidth: 120f, prefHeight: 16f);
        }

        private static string GetUnlockSummary(ProgressionTier tier)
        {
            switch (tier)
            {
                case ProgressionTier.Tier1Startup:
                    return "Reception, Corridor, Single & Double rooms, Housekeeping, Staff Room, Starter Loan, Local Listings";
                case ProgressionTier.Tier2Boutique:
                    return "Deluxe & Family rooms (if imported), Growth Loan, City Ads";
                case ProgressionTier.Tier3CityHotel:
                    return "Suite blueprint, Travel Campaigns, Floor Grid Expansion (+8x4 tiles)";
                case ProgressionTier.Tier4Upscale:
                    return "Restaurant, Second Floor, Dynamic Auto-Pricing (Post-MVP)";
                case ProgressionTier.Tier5Flagship:
                    return "Multi-property portfolio acquisition (Post-MVP)";
                default:
                    return "—";
            }
        }
    }
}
