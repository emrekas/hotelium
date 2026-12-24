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
    /// Loans & Credit tab: active loans with early repayment controls and eligible loan offers.
    /// </summary>
    public sealed class LoansPanel : MonoBehaviour
    {
        private HoteliumUiRoot _root;
        private Text _summaryLabel;
        private GameObject _covenantBannerGo;
        private Text _covenantLabel;
        private RectTransform _scrollContent;
        private string _lastSig = string.Empty;

        public void Initialize(HoteliumUiRoot root, RectTransform parent)
        {
            _root = root;
            UiFactory.Stretch(parent);

            RectTransform col = UiFactory.CreateColumn("LoansRoot", parent, 10f, new RectOffset(14, 14, 12, 12));
            UiFactory.Stretch(col);

            RectTransform summaryCard = UiFactory.CreateCard("Summary", col, UiTheme.BgCard, UiTheme.BorderCard, new RectOffset(12, 12, 9, 9), 4f);
            _summaryLabel = UiFactory.CreateLabel("SummaryLabel", summaryCard, "Active Loans: 0/2  \u00B7  Total Debt: \u20AC0", UiTheme.FontSmall, UiTheme.TextPrimary, TextAnchor.MiddleLeft, FontStyle.Bold);
            UiFactory.SetLayout(_summaryLabel.gameObject, prefHeight: 20f);

            RectTransform covCard = UiFactory.CreateCard("CovenantWarning", col, UiTheme.WarningBg, UiTheme.Warning, new RectOffset(12, 12, 8, 8), 3f, false, UiTheme.Warning);
            _covenantBannerGo = UiFactory.GetCardRoot(covCard).gameObject;
            _covenantLabel = UiFactory.CreateLabel("CovTxt", covCard, string.Empty, UiTheme.FontCaption, UiTheme.Warning, TextAnchor.MiddleLeft, FontStyle.Bold, wrap: true);
            UiFactory.SetLayout(_covenantLabel.gameObject, minHeight: 18f);
            _covenantBannerGo.SetActive(false);

            RectTransform scroll = UiFactory.CreateScrollView("LoansScroll", col, out _scrollContent, out _, 8f);
            UiFactory.SetLayout(scroll.gameObject, flexHeight: 1f);
        }

        public void Refresh(IGameApplicationService game, bool force = false)
        {
            if (game == null || !game.HasActiveGame) return;

            LoansReadModel loans = game.GetLoansView();
            string sym = UiTheme.GetCurrencySymbol(loans.CurrencyCode);

            _summaryLabel.text = "Active Loans: " + loans.ActiveLoanCount + "/" + loans.MaxConcurrentLoans +
                                 "  \u00B7  Total Remaining Debt: " + UiTheme.FormatMoney(loans.TotalRemainingDebt, sym);

            bool showCovenant = loans.RecentLoansInWindow > 0 || loans.NextLoanCovenantSurchargePct > 0m;
            if (_covenantBannerGo != null)
            {
                _covenantBannerGo.SetActive(showCovenant);
                if (showCovenant)
                {
                    _covenantLabel.text = "90-day borrowing covenant: " + loans.RecentLoansInWindow +
                                          " recent loan(s) in window  \u00B7  Next loan rate surcharge: +" +
                                          loans.NextLoanCovenantSurchargePct.ToString("0.0") + "%";
                }
            }

            var sb = new System.Text.StringBuilder();
            if (loans.Loans != null)
            {
                for (int i = 0; i < loans.Loans.Count; i++)
                {
                    LoanViewDto l = loans.Loans[i];
                    sb.Append(l.Id).Append(':').Append(l.RemainingPrincipal.ToString("0.00")).Append(':').Append(l.IsPaidOff ? '1' : '0').Append(';');
                }
            }

            sb.Append('|');
            if (loans.Offers != null)
            {
                for (int i = 0; i < loans.Offers.Count; i++)
                {
                    LoanOfferDto o = loans.Offers[i];
                    sb.Append((int)o.Tier).Append(o.CanTakeNow ? '1' : '0').Append(o.IsUnlocked ? '1' : '0').Append(o.IsAlreadyActive ? '1' : '0').Append(';');
                }
            }

            string sig = sb.ToString();
            if (!force && sig == _lastSig) return;
            _lastSig = sig;

            Rebuild(loans, sym);
        }

        private void Rebuild(LoansReadModel loans, string sym)
        {
            UiFactory.ClearChildren(_scrollContent);

            Text activeHdr = UiFactory.CreateLabel("ActiveHdr", _scrollContent, "ACTIVE LOANS", UiTheme.FontCaption, UiTheme.TextMuted, TextAnchor.MiddleLeft, FontStyle.Bold);
            UiFactory.SetLayout(activeHdr.gameObject, prefHeight: 16f);

            bool anyActive = false;
            if (loans.Loans != null)
            {
                for (int i = 0; i < loans.Loans.Count; i++)
                {
                    LoanViewDto l = loans.Loans[i];
                    if (l.IsPaidOff) continue;
                    anyActive = true;
                    BuildActiveLoanCard(l, sym);
                }
            }

            if (!anyActive)
            {
                RectTransform emptyCard = UiFactory.CreateCard("NoLoans", _scrollContent, UiTheme.BgCardAlt, UiTheme.BorderSubtle, new RectOffset(10, 10, 10, 10), 2f);
                Text emptyTxt = UiFactory.CreateLabel("Txt", emptyCard, "No active loans. Hotel is debt-free.", UiTheme.FontSmall, UiTheme.TextMuted, TextAnchor.MiddleCenter);
                UiFactory.SetLayout(emptyTxt.gameObject, prefHeight: 20f);
            }

            Text offersHdr = UiFactory.CreateLabel("OffersHdr", _scrollContent, "AVAILABLE LOAN OFFERS", UiTheme.FontCaption, UiTheme.TextMuted, TextAnchor.MiddleLeft, FontStyle.Bold);
            UiFactory.SetLayout(offersHdr.gameObject, prefHeight: 22f);

            if (loans.Offers != null)
            {
                for (int i = 0; i < loans.Offers.Count; i++)
                {
                    BuildOfferCard(loans.Offers[i], sym);
                }
            }
        }

        private void BuildActiveLoanCard(LoanViewDto loan, string sym)
        {
            RectTransform card = UiFactory.CreateCard("Loan_" + loan.Tier, _scrollContent, UiTheme.BgCard, UiTheme.BorderStrong, new RectOffset(10, 10, 8, 8), 5f);

            RectTransform top = UiFactory.CreateRow("Top", card, 6f);
            Text name = UiFactory.CreateLabel("Name", top, UiTheme.FormatLoanTier(loan.Tier), 15, UiTheme.TextPrimary, TextAnchor.MiddleLeft, FontStyle.Bold);
            UiFactory.SetLayout(name.gameObject, flexWidth: 1f, prefHeight: 22f);
            UiFactory.CreateBadge("Term", top, loan.RemainingMonths + "/" + loan.TermMonths + " mo", UiTheme.AccentSoft, UiTheme.Info, 10, 18f);

            Text details = UiFactory.CreateLabel(
                "Details",
                card,
                "Remaining: " + UiTheme.FormatMoney(loan.RemainingPrincipal, sym) + " / " + UiTheme.FormatMoney(loan.OriginalPrincipal, sym) +
                "  \u00B7  Rate: " + (loan.MonthlyInterestRate * 100m).ToString("0.00") + "% / mo",
                UiTheme.FontSmall,
                UiTheme.TextSecondary);
            UiFactory.SetLayout(details.gameObject, prefHeight: 18f);

            decimal nextTotal = loan.ScheduledMonthlyPrincipal + loan.NextMonthlyInterest;
            Text payment = UiFactory.CreateLabel(
                "Payment",
                card,
                "Next Day-30 Payment: " + UiTheme.FormatMoney(nextTotal, sym) +
                " (" + UiTheme.FormatMoney(loan.ScheduledMonthlyPrincipal, sym) + " prin + " + UiTheme.FormatMoney(loan.NextMonthlyInterest, sym) + " int)",
                UiTheme.FontCaption,
                UiTheme.Warning);
            UiFactory.SetLayout(payment.gameObject, prefHeight: 16f);

            float paidRatio = loan.OriginalPrincipal > 0m
                ? (float)((loan.OriginalPrincipal - loan.RemainingPrincipal) / loan.OriginalPrincipal)
                : 0f;
            UiFactory.CreateProgressBar("PaidBar", card, paidRatio, UiTheme.Success, 6f);

            RectTransform repayRow = UiFactory.CreateRow("RepayRow", card, 6f);
            decimal suggested = Math.Min(loan.RemainingPrincipal, Math.Max(1000m, Math.Round(loan.RemainingPrincipal * 0.25m, 0)));
            InputField amtInput = UiFactory.CreateInputField("RepayAmt", repayRow, "Amount", suggested.ToString("0"), InputField.ContentType.DecimalNumber, 28f, 12);
            UiFactory.SetLayout(amtInput.gameObject, flexWidth: 1f, minWidth: 90f);

            LoanId id = loan.Id;
            decimal remaining = loan.RemainingPrincipal;
            UiFactory.CreateButton("RepayBtn", repayRow, "Repay", UiTheme.AccentSoft, UiTheme.TextPrimary, () =>
            {
                if (decimal.TryParse(amtInput.text, out decimal amt) && amt > 0m)
                {
                    DoRepay(id, amt);
                }
                else
                {
                    _root.ShowToast("Enter a valid positive repayment amount.", ToastSeverity.Warning);
                }
            }, 11, 74f, 28f, UiTheme.BorderAccent);

            UiFactory.CreateButton("Pay25", repayRow, "25%", UiTheme.BtnNeutral, UiTheme.TextSecondary, () => DoRepay(id, Math.Round(remaining * 0.25m, 0)), 11, 48f, 28f);
            UiFactory.CreateButton("PayOff", repayRow, "Pay Off", UiTheme.SuccessBtn, UiTheme.TextPrimary, () => DoRepay(id, remaining), 11, 68f, 28f, UiTheme.Success);
        }

        private void BuildOfferCard(LoanOfferDto offer, string sym)
        {
            RectTransform card = UiFactory.CreateCard("Offer_" + offer.Tier, _scrollContent, UiTheme.BgCard, offer.CanTakeNow ? UiTheme.BorderAccent : UiTheme.BorderSubtle, new RectOffset(10, 10, 8, 8), 6f, horizontal: true);

            RectTransform info = UiFactory.CreateColumn("Info", card, 2f);
            UiFactory.SetLayout(info.gameObject, flexWidth: 1f);

            RectTransform titleRow = UiFactory.CreateRow("TitleRow", info, 6f);
            Text title = UiFactory.CreateLabel("Title", titleRow, UiTheme.FormatLoanTier(offer.Tier) + " \u2014 " + UiTheme.FormatMoney(offer.Principal, sym), UiTheme.FontSmall, offer.IsUnlocked ? UiTheme.TextPrimary : UiTheme.TextMuted, TextAnchor.MiddleLeft, FontStyle.Bold);
            UiFactory.SetLayout(title.gameObject, flexWidth: 1f, prefHeight: 18f);
            if (offer.IsAlreadyActive)
            {
                UiFactory.CreateBadge("Active", titleRow, "ACTIVE", UiTheme.InfoBg, UiTheme.Info, 9, 16f);
            }

            Text terms = UiFactory.CreateLabel(
                "Terms",
                info,
                (offer.MonthlyInterestRate * 100m).ToString("0.00") + "% / mo  \u00B7  " + offer.TermMonths + " months",
                UiTheme.FontCaption,
                UiTheme.TextSecondary);
            UiFactory.SetLayout(terms.gameObject, prefHeight: 15f);

            Text criteria = UiFactory.CreateLabel(
                "Criteria",
                info,
                string.IsNullOrEmpty(offer.CriteriaSummary)
                    ? ("Req: " + UiTheme.FormatTierShort(offer.RequiredProgressionTier) + ", Rep \u2265 " + offer.MinReputation.ToString("0") + ", " + offer.MinProfitableMonths + " prof. mo")
                    : offer.CriteriaSummary,
                UiTheme.FontCaption,
                offer.CanTakeNow ? UiTheme.Success : UiTheme.TextMuted,
                wrap: true);
            UiFactory.SetLayout(criteria.gameObject, prefHeight: 18f);

            LoanTier tier = offer.Tier;
            string btnLabel = offer.IsAlreadyActive ? "Active" : (offer.CanTakeNow ? "Take Loan" : (offer.IsUnlocked ? "Limit Full" : "Locked"));
            Button btn = UiFactory.CreateButton(
                "Take_" + tier,
                card,
                btnLabel,
                offer.CanTakeNow ? UiTheme.AccentActive : UiTheme.BtnDisabled,
                offer.CanTakeNow ? UiTheme.TextPrimary : UiTheme.TextDisabled,
                () => DoTakeLoan(tier),
                11,
                92f,
                32f,
                offer.CanTakeNow ? UiTheme.BorderAccent : UiTheme.BorderSubtle);
            btn.interactable = offer.CanTakeNow;
        }

        private void DoTakeLoan(LoanTier tier)
        {
            IGameApplicationService game = _root.Game;
            if (game == null || !game.HasActiveGame) return;
            CommandResult<LoanId> res = game.TakeLoan(tier);
            if (!res.IsSuccess)
            {
                _root.ShowToast(res.ErrorMessage, ToastSeverity.Error);
            }
            else
            {
                _root.ShowToast("Took " + UiTheme.FormatLoanTier(tier) + ".", ToastSeverity.Success);
                _root.NotifyStateChanged();
            }
        }

        private void DoRepay(LoanId loanId, decimal amount)
        {
            IGameApplicationService game = _root.Game;
            if (game == null || !game.HasActiveGame) return;
            CommandResult res = game.RepayLoan(loanId, amount);
            if (!res.IsSuccess)
            {
                _root.ShowToast(res.ErrorMessage, ToastSeverity.Error);
            }
            else
            {
                _root.ShowToast("Loan repayment applied.", ToastSeverity.Success);
                _root.NotifyStateChanged();
            }
        }
    }
}
