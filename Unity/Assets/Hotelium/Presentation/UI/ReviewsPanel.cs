using System.Collections.Generic;
using Hotelium.Application.Common;
using Hotelium.Application.Queries;
using UnityEngine;
using UnityEngine.UI;

namespace Hotelium.Presentation.UI
{
    /// <summary>
    /// Guest Reviews feed tab: star rating, reputation score, and templated review cards
    /// with 5-axis satisfaction breakdown bars.
    /// </summary>
    public sealed class ReviewsPanel : MonoBehaviour
    {
        private HoteliumUiRoot _root;
        private Text _ratingLabel;
        private Text _metaLabel;
        private RectTransform _scrollContent;
        private int _lastCount = -1;
        private float _lastRep = -1f;

        public void Initialize(HoteliumUiRoot root, RectTransform parent)
        {
            _root = root;
            UiFactory.Stretch(parent);

            RectTransform col = UiFactory.CreateColumn("ReviewsRoot", parent, 10f, new RectOffset(14, 14, 12, 12));
            UiFactory.Stretch(col);

            RectTransform summaryCard = UiFactory.CreateCard("Summary", col, UiTheme.BgCard, UiTheme.BorderCard, new RectOffset(14, 14, 10, 10), 10f, horizontal: true);
            _ratingLabel = UiFactory.CreateLabel("Rating", summaryCard, "3.0 / 5", 20, UiTheme.Warning, TextAnchor.MiddleLeft, FontStyle.Bold);
            UiFactory.SetLayout(_ratingLabel.gameObject, minWidth: 90f, prefWidth: 96f, prefHeight: 28f);
            _metaLabel = UiFactory.CreateLabel("Meta", summaryCard, "Reputation: 50 / 100  \u00B7  0 reviews", UiTheme.FontSmall, UiTheme.TextSecondary);
            UiFactory.SetLayout(_metaLabel.gameObject, flexWidth: 1f, prefHeight: 24f);

            RectTransform scroll = UiFactory.CreateScrollView("ReviewsScroll", col, out _scrollContent, out _, 6f);
            UiFactory.SetLayout(scroll.gameObject, flexHeight: 1f);
        }

        public void Refresh(IGameApplicationService game, bool force = false)
        {
            if (game == null || !game.HasActiveGame) return;

            ReviewsReadModel rev = game.GetReviewsView(40);
            _ratingLabel.text = UiTheme.FormatStars(rev.StarRating);
            _metaLabel.text = "Reputation: " + rev.ReputationScore.ToString("0.0") + " / 100  \u00B7  " + rev.TotalReviews + " total review(s)";

            int count = rev.Reviews != null ? rev.Reviews.Count : 0;
            if (!force && count == _lastCount && Mathf.Approximately(rev.ReputationScore, _lastRep))
            {
                return;
            }

            _lastCount = count;
            _lastRep = rev.ReputationScore;
            RebuildReviews(rev.Reviews);
        }

        private void RebuildReviews(IReadOnlyList<GuestReviewDto> reviews)
        {
            UiFactory.ClearChildren(_scrollContent);
            if (reviews == null || reviews.Count == 0)
            {
                RectTransform emptyCard = UiFactory.CreateCard("NoReviews", _scrollContent, UiTheme.BgCardAlt, UiTheme.BorderSubtle, new RectOffset(10, 10, 12, 12), 2f);
                Text emptyTxt = UiFactory.CreateLabel("Txt", emptyCard, "No guest reviews yet. Reviews appear when guests check out.", UiTheme.FontSmall, UiTheme.TextMuted, TextAnchor.MiddleCenter, wrap: true);
                UiFactory.SetLayout(emptyTxt.gameObject, prefHeight: 28f);
                return;
            }

            for (int i = reviews.Count - 1; i >= 0; i--)
            {
                GuestReviewDto r = reviews[i];
                Color scoreColor = r.OverallScore >= 75f ? UiTheme.Success : (r.OverallScore >= 50f ? UiTheme.Warning : UiTheme.Danger);
                float stars = 1f + 4f * Mathf.Clamp01(r.OverallScore / 100f);

                RectTransform card = UiFactory.CreateCard(
                    "Rev_" + i,
                    _scrollContent,
                    r.IsCriticReview ? new Color(0.18f, 0.15f, 0.06f, 0.96f) : UiTheme.BgCard,
                    r.IsCriticReview ? UiTheme.AccentGold : UiTheme.BorderSubtle,
                    new RectOffset(10, 10, 8, 8),
                    4f,
                    false,
                    r.IsCriticReview ? UiTheme.AccentGold : (Color?)null);

                RectTransform top = UiFactory.CreateRow("Top", card, 6f);
                Text starsLbl = UiFactory.CreateLabel("Stars", top, UiTheme.FormatStars(stars) + " (" + r.OverallScore.ToString("0") + ")", UiTheme.FontSmall, scoreColor, TextAnchor.MiddleLeft, FontStyle.Bold);
                UiFactory.SetLayout(starsLbl.gameObject, minWidth: 86f, prefWidth: 92f, prefHeight: 18f);

                if (r.IsCriticReview)
                {
                    UiFactory.CreateBadge("Critic", top, "[CRITIC]", new Color(0.32f, 0.23f, 0.04f, 1f), UiTheme.AccentGold, 9, 17f, UiIcons.Star);
                }

                UiFactory.CreateBadge("Seg", top, UiTheme.FormatSegment(r.Segment), UiTheme.AccentSoft, UiTheme.Info, 9, 17f);

                RectTransform sp = UiFactory.CreateRect("Spacer", top);
                UiFactory.SetLayout(sp.gameObject, flexWidth: 1f);

                Text dayLbl = UiFactory.CreateLabel("Day", top, "Day " + r.DayNumber, UiTheme.FontCaption, UiTheme.TextMuted, TextAnchor.MiddleRight);
                UiFactory.SetLayout(dayLbl.gameObject, minWidth: 48f, prefWidth: 50f, prefHeight: 18f);

                Text headline = UiFactory.CreateLabel("Headline", card, r.Headline, UiTheme.FontSmall, UiTheme.TextPrimary, TextAnchor.MiddleLeft, FontStyle.Bold, wrap: true);
                UiFactory.SetLayout(headline.gameObject, minHeight: 18f);

                if (!string.IsNullOrEmpty(r.BodyRendered))
                {
                    Text body = UiFactory.CreateLabel("Body", card, r.BodyRendered, UiTheme.FontCaption, UiTheme.TextSecondary, TextAnchor.UpperLeft, FontStyle.Normal, wrap: true);
                    UiFactory.SetLayout(body.gameObject, minHeight: 18f);
                }

                // Grounded "Why" drivers pill chips
                AppendDriverChips(card, "PosDrivers", r.PositiveDrivers, UiTheme.SuccessBg, UiTheme.Success, "+ ");
                AppendDriverChips(card, "NegDrivers", r.NegativeDrivers, UiTheme.DangerBg, UiTheme.Danger, "- ");

                // Compact 5-axis satisfaction breakdown
                RectTransform bars1 = UiFactory.CreateRow("Scores1", card, 8f);
                AddMiniScore(bars1, "Clean", r.Cleanliness);
                AddMiniScore(bars1, "Qual", r.RoomQuality);
                AddMiniScore(bars1, "Check-in", r.CheckInService);

                RectTransform bars2 = UiFactory.CreateRow("Scores2", card, 8f);
                AddMiniScore(bars2, "Value", r.ValueForMoney);
                AddMiniScore(bars2, "Facil", r.Facilities);
                RectTransform filler = UiFactory.CreateRect("Filler", bars2);
                UiFactory.SetLayout(filler.gameObject, flexWidth: 1f);
            }
        }

        private static void AppendDriverChips(Transform parent, string name, IReadOnlyList<string> drivers, Color bg, Color fg, string prefix)
        {
            if (drivers == null || drivers.Count == 0) return;
            RectTransform row = null;
            int inRow = 0;
            int rowIdx = 0;
            for (int i = 0; i < drivers.Count; i++)
            {
                string d = drivers[i];
                if (string.IsNullOrWhiteSpace(d)) continue;
                if (row == null || inRow >= 3)
                {
                    row = UiFactory.CreateRow(name + "_" + rowIdx, parent, 4f, TextAnchor.MiddleLeft);
                    rowIdx++;
                    inRow = 0;
                }

                string label = d.Length > 28 ? d.Substring(0, 26) + ".." : d;
                UiFactory.CreateBadge("Drv_" + i, row, prefix + label, bg, fg, 9, 17f);
                inRow++;
            }
        }

        private static void AddMiniScore(Transform parent, string label, float score)
        {
            RectTransform grp = UiFactory.CreateRow("S_" + label, parent, 4f);
            UiFactory.SetLayout(grp.gameObject, flexWidth: 1f);

            Text lbl = UiFactory.CreateLabel("L", grp, label, 10, UiTheme.TextMuted);
            UiFactory.SetLayout(lbl.gameObject, minWidth: 44f, prefWidth: 46f, prefHeight: 14f);

            Color c = score >= 75f ? UiTheme.Success : (score >= 50f ? UiTheme.Warning : UiTheme.Danger);
            UiFactory.CreateProgressBar("B", grp, score / 100f, c, 6f);
        }
    }
}
