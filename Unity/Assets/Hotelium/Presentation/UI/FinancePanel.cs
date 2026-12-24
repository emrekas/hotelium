using System;
using System.Collections.Generic;
using Hotelium.Application.Common;
using Hotelium.Application.Queries;
using UnityEngine;
using UnityEngine.UI;

namespace Hotelium.Presentation.UI
{
    /// <summary>
    /// Finance & P&L dashboard tab: cash balance, daily/period P&L breakdown,
    /// scrollable Daily Snapshots table, and recent append-only ledger Transactions.
    /// </summary>
    public sealed class FinancePanel : MonoBehaviour
    {
        private HoteliumUiRoot _root;
        private int _rangeDays = 30;

        private Button _btn7d;
        private Button _btn30d;
        private Text _cashLabel;
        private RectTransform _integrityBadge;
        private Text _runwayLabel;
        private Text _overdraftLabel;

        private Text _revVal;
        private Text _opExVal;
        private Text _opProfitVal;
        private Text _capExVal;
        private Text _debtVal;
        private Text _netFlowVal;
        private Text _gopparVal;
        private Text _directPctVal;
        private Text _commissionsVal;
        private Text _ancillaryVal;
        private Text _serviceRecVal;
        private Text _avgMetricsLabel;

        private RectTransform _snapshotsContent;
        private RectTransform _transactionsContent;
        private int _lastSnapshotCount = -1;
        private int _lastTxCount = -1;
        private decimal _lastCash = decimal.MinValue;
        private int _lastRange = -1;

        public void Initialize(HoteliumUiRoot root, RectTransform parent)
        {
            _root = root;
            UiFactory.Stretch(parent);

            var col = UiFactory.CreateColumn("FinanceRoot", parent, 8f, new RectOffset(10, 10, 8, 8));
            UiFactory.Stretch(col);

            // Range header + cash KPI
            RectTransform topCard = UiFactory.CreateCard("SummaryCard", col, UiTheme.BgCard, UiTheme.BorderSubtle, new RectOffset(10, 10, 8, 8), 6f);

            RectTransform titleRow = UiFactory.CreateRow("TitleRow", topCard, 6f);
            Text cashTitle = UiFactory.CreateLabel("CashLbl", titleRow, "CASH BALANCE", UiTheme.FontCaption, UiTheme.TextMuted, TextAnchor.MiddleLeft, FontStyle.Bold);
            UiFactory.SetLayout(cashTitle.gameObject, flexWidth: 1f, prefHeight: 16f);
            _integrityBadge = UiFactory.CreateBadge("IntegrityBadge", titleRow, "LEDGER OK", UiTheme.SuccessBg, UiTheme.Success, 9, 18f);
            _btn7d = UiFactory.CreateButton("Range7d", titleRow, "7d", UiTheme.BtnNeutral, UiTheme.TextSecondary, () => SetRange(7), 10, 40f, 22f);
            _btn30d = UiFactory.CreateButton("Range30d", titleRow, "30d", UiTheme.AccentActive, UiTheme.TextPrimary, () => SetRange(30), 10, 44f, 22f, UiTheme.BorderAccent);

            RectTransform cashRow = UiFactory.CreateRow("CashRow", topCard, 12f);
            _cashLabel = UiFactory.CreateLabel("CashValue", cashRow, "\u20AC0", 22, UiTheme.TextPrimary, TextAnchor.MiddleLeft, FontStyle.Bold);
            UiFactory.SetLayout(_cashLabel.gameObject, flexWidth: 1f, prefHeight: 28f);

            RectTransform metaCol = UiFactory.CreateColumn("Meta", cashRow, 2f);
            UiFactory.SetLayout(metaCol.gameObject, minWidth: 170f, prefWidth: 185f);
            _runwayLabel = UiFactory.CreateLabel("Runway", metaCol, "Runway: \u2014", UiTheme.FontCaption, UiTheme.TextSecondary, TextAnchor.MiddleRight);
            UiFactory.SetLayout(_runwayLabel.gameObject, prefHeight: 15f);
            _overdraftLabel = UiFactory.CreateLabel("Overdraft", metaCol, "Overdraft Limit: \u2014", UiTheme.FontCaption, UiTheme.TextMuted, TextAnchor.MiddleRight);
            UiFactory.SetLayout(_overdraftLabel.gameObject, prefHeight: 15f);

            // P&L Period breakdown grid (2 rows x 3 columns)
            UiFactory.CreateDivider(topCard);
            RectTransform pnlRow1 = UiFactory.CreateRow("PnlRow1", topCard, 8f);
            _revVal = CreateMiniMetric(pnlRow1, "ROOM REVENUE", "\u20AC0");
            _opExVal = CreateMiniMetric(pnlRow1, "OP. EXPENSES", "\u20AC0");
            _opProfitVal = CreateMiniMetric(pnlRow1, "OP. PROFIT", "\u20AC0");

            RectTransform pnlRow2 = UiFactory.CreateRow("PnlRow2", topCard, 8f);
            _capExVal = CreateMiniMetric(pnlRow2, "CAPEX (NET)", "\u20AC0");
            _debtVal = CreateMiniMetric(pnlRow2, "DEBT SERVICE", "\u20AC0");
            _netFlowVal = CreateMiniMetric(pnlRow2, "NET CASH FLOW", "\u20AC0");

            UiFactory.CreateDivider(topCard);
            RectTransform pnlRow3 = UiFactory.CreateRow("PnlRow3", topCard, 6f);
            _gopparVal = CreateMiniMetric(pnlRow3, "GOPPAR", "\u20AC0");
            _directPctVal = CreateMiniMetric(pnlRow3, "DIRECT %", "50%");
            _commissionsVal = CreateMiniMetric(pnlRow3, "COMMISSIONS", "\u20AC0");
            _ancillaryVal = CreateMiniMetric(pnlRow3, "ANCILLARY", "\u20AC0");
            _serviceRecVal = CreateMiniMetric(pnlRow3, "SVC RECOVERY", "\u20AC0");

            _avgMetricsLabel = UiFactory.CreateLabel("AvgMetrics", topCard, "Avg Occ: 0.0%  \u00B7  ADR: \u20AC0  \u00B7  RevPAR: \u20AC0", UiTheme.FontCaption, UiTheme.TextMuted);
            UiFactory.SetLayout(_avgMetricsLabel.gameObject, prefHeight: 16f);

            // Daily Snapshots Table
            Text snapHeader = UiFactory.CreateLabel("SnapHeader", col, "DAILY SNAPSHOTS", UiTheme.FontCaption, UiTheme.TextMuted, TextAnchor.MiddleLeft, FontStyle.Bold);
            UiFactory.SetLayout(snapHeader.gameObject, prefHeight: 16f);

            RectTransform snapColHead = CreateSnapshotRow(col, "Day", "Occ", "ADR", "Rev", "OpEx", "CapEx", "Debt", "Net", UiTheme.BgPanelHeader, UiTheme.TextMuted, true);
            UiFactory.SetLayout(snapColHead.gameObject, prefHeight: 22f);

            RectTransform snapScroll = UiFactory.CreateScrollView("SnapshotsScroll", col, out _snapshotsContent, out _, 2f);
            UiFactory.SetLayout(snapScroll.gameObject, minHeight: 140f, flexHeight: 0.50f);

            // Recent Transactions Ledger
            Text txHeader = UiFactory.CreateLabel("TxHeader", col, "RECENT LEDGER TRANSACTIONS", UiTheme.FontCaption, UiTheme.TextMuted, TextAnchor.MiddleLeft, FontStyle.Bold);
            UiFactory.SetLayout(txHeader.gameObject, prefHeight: 16f);

            RectTransform txScroll = UiFactory.CreateScrollView("TransactionsScroll", col, out _transactionsContent, out _, 2f);
            UiFactory.SetLayout(txScroll.gameObject, minHeight: 140f, flexHeight: 0.50f);
        }

        private static Text CreateMiniMetric(Transform parent, string title, string initialVal)
        {
            RectTransform box = UiFactory.CreateColumn("Metric_" + title, parent, 1f);
            UiFactory.SetLayout(box.gameObject, flexWidth: 1f);

            Text lbl = UiFactory.CreateLabel("Lbl", box, title, 9, UiTheme.TextMuted, TextAnchor.MiddleLeft, FontStyle.Bold);
            UiFactory.SetLayout(lbl.gameObject, prefHeight: 12f);

            Text val = UiFactory.CreateLabel("Val", box, initialVal, UiTheme.FontSubtitle, UiTheme.TextPrimary, TextAnchor.MiddleLeft, FontStyle.Bold);
            UiFactory.SetLayout(val.gameObject, prefHeight: 18f);
            return val;
        }

        private void SetRange(int days)
        {
            if (_rangeDays == days) return;
            _rangeDays = days;
            UiFactory.SetButtonStyle(_btn7d, days == 7 ? UiTheme.AccentActive : UiTheme.BtnNeutral, days == 7 ? UiTheme.TextPrimary : UiTheme.TextSecondary, days == 7 ? UiTheme.BorderAccent : UiTheme.BorderSubtle);
            UiFactory.SetButtonStyle(_btn30d, days == 30 ? UiTheme.AccentActive : UiTheme.BtnNeutral, days == 30 ? UiTheme.TextPrimary : UiTheme.TextSecondary, days == 30 ? UiTheme.BorderAccent : UiTheme.BorderSubtle);
            Refresh(_root.Game, force: true);
        }

        public void Refresh(IGameApplicationService game, bool force = false)
        {
            if (game == null || !game.HasActiveGame)
            {
                return;
            }

            FinanceDashboardReadModel fin = game.GetFinanceView(_rangeDays);
            string sym = UiTheme.GetCurrencySymbol(fin.CurrencyCode);

            _cashLabel.text = UiTheme.FormatMoney(fin.CurrentBalance, sym);
            _cashLabel.color = fin.CurrentBalance < 0m ? UiTheme.Danger : UiTheme.TextPrimary;

            UiFactory.SetBadgeText(
                _integrityBadge,
                fin.LedgerIntegrityValid ? "LEDGER OK" : "INTEGRITY ERR",
                fin.LedgerIntegrityValid ? UiTheme.SuccessBg : UiTheme.DangerBg,
                fin.LedgerIntegrityValid ? UiTheme.Success : UiTheme.Danger);

            _runwayLabel.text = fin.LatestCashRunwayDays >= 999f || float.IsInfinity(fin.LatestCashRunwayDays)
                ? "Runway: Profitable"
                : "Runway: " + fin.LatestCashRunwayDays.ToString("0") + " days";
            _overdraftLabel.text = "Overdraft Limit: " + UiTheme.FormatMoney(fin.OverdraftLimit, sym);

            _revVal.text = UiTheme.FormatMoney(fin.TotalRoomRevenue, sym);
            _revVal.color = UiTheme.Success;

            _opExVal.text = UiTheme.FormatMoney(fin.TotalOperatingExpenses, sym);
            _opExVal.color = fin.TotalOperatingExpenses > 0m ? UiTheme.Warning : UiTheme.TextSecondary;

            _opProfitVal.text = UiTheme.FormatMoney(fin.TotalOperatingProfit, sym, includePlus: true);
            _opProfitVal.color = SignColor(fin.TotalOperatingProfit);

            _capExVal.text = UiTheme.FormatMoney(fin.TotalCapExNet, sym, includePlus: true);
            _capExVal.color = SignColor(fin.TotalCapExNet);

            _debtVal.text = UiTheme.FormatMoney(fin.TotalDebtService, sym);
            _debtVal.color = fin.TotalDebtService > 0m ? UiTheme.Warning : UiTheme.TextSecondary;

            _netFlowVal.text = UiTheme.FormatMoney(fin.TotalNetCashFlow, sym, includePlus: true);
            _netFlowVal.color = SignColor(fin.TotalNetCashFlow);

            _gopparVal.text = UiTheme.FormatMoney(fin.Goppar, sym);
            _gopparVal.color = fin.Goppar > 0m ? UiTheme.AccentGold : (fin.Goppar < 0m ? UiTheme.Danger : UiTheme.TextPrimary);

            _directPctVal.text = fin.DirectSharePct.ToString("0") + "%";
            _directPctVal.color = UiTheme.Info;

            _commissionsVal.text = UiTheme.FormatMoney(fin.TotalChannelCommissions, sym);
            _commissionsVal.color = fin.TotalChannelCommissions > 0m ? UiTheme.Warning : UiTheme.TextSecondary;

            _ancillaryVal.text = UiTheme.FormatMoney(fin.TotalAncillaryRevenue, sym);
            _ancillaryVal.color = fin.TotalAncillaryRevenue > 0m ? UiTheme.Success : UiTheme.TextSecondary;

            _serviceRecVal.text = UiTheme.FormatMoney(fin.TotalServiceRecovery, sym);
            _serviceRecVal.color = fin.TotalServiceRecovery > 0m ? UiTheme.Danger : UiTheme.TextSecondary;

            _avgMetricsLabel.text = "Avg Occ: " + fin.AverageOccupancyPercent.ToString("0.0") + "%  \u00B7  " +
                                    "ADR: " + UiTheme.FormatMoney(fin.AverageAdr, sym) + "  \u00B7  " +
                                    "RevPAR: " + UiTheme.FormatMoney(fin.AverageRevPar, sym) + "  \u00B7  " +
                                    "Avg GOPPAR: " + UiTheme.FormatMoney(fin.AverageGoppar, sym) + "  \u00B7  " + fin.RangeDays + "d";

            int snapCount = fin.DailySnapshots != null ? fin.DailySnapshots.Count : 0;
            int txCount = fin.RecentTransactions != null ? fin.RecentTransactions.Count : 0;
            if (!force && snapCount == _lastSnapshotCount && txCount == _lastTxCount &&
                fin.CurrentBalance == _lastCash && _rangeDays == _lastRange)
            {
                return;
            }

            _lastSnapshotCount = snapCount;
            _lastTxCount = txCount;
            _lastCash = fin.CurrentBalance;
            _lastRange = _rangeDays;

            RebuildSnapshots(fin.DailySnapshots, sym);
            RebuildTransactions(fin.RecentTransactions, sym);
        }

        private void RebuildSnapshots(IReadOnlyList<DailyFinancialSnapshotDto> snapshots, string sym)
        {
            UiFactory.ClearChildren(_snapshotsContent);
            if (snapshots == null || snapshots.Count == 0)
            {
                Text empty = UiFactory.CreateLabel("Empty", _snapshotsContent, "No completed Night Audit days yet.", UiTheme.FontSmall, UiTheme.TextMuted, TextAnchor.MiddleCenter);
                UiFactory.SetLayout(empty.gameObject, prefHeight: 28f);
                return;
            }

            // Show newest days first.
            for (int i = snapshots.Count - 1; i >= 0; i--)
            {
                DailyFinancialSnapshotDto s = snapshots[i];
                Color bg = ((snapshots.Count - 1 - i) % 2 == 0) ? UiTheme.BgCard : UiTheme.BgCardAlt;
                RectTransform row = CreateSnapshotRow(
                    _snapshotsContent,
                    "D" + s.DayNumber,
                    s.OccupancyPercent.ToString("0") + "%",
                    UiTheme.FormatMoney(s.Adr, sym),
                    UiTheme.FormatMoney(s.RoomRevenue, sym),
                    UiTheme.FormatMoney(s.OperatingExpenses, sym),
                    UiTheme.FormatMoney(s.CapExNet, sym),
                    UiTheme.FormatMoney(s.DebtService, sym),
                    UiTheme.FormatMoney(s.NetCashFlow, sym, includePlus: true),
                    bg,
                    UiTheme.TextSecondary,
                    false,
                    s.NetCashFlow >= 0m ? UiTheme.Success : UiTheme.Danger);
                UiFactory.SetLayout(row.gameObject, prefHeight: 22f);
            }
        }

        private void RebuildTransactions(IReadOnlyList<TransactionViewDto> transactions, string sym)
        {
            UiFactory.ClearChildren(_transactionsContent);
            if (transactions == null || transactions.Count == 0)
            {
                Text empty = UiFactory.CreateLabel("Empty", _transactionsContent, "No ledger entries recorded yet.", UiTheme.FontSmall, UiTheme.TextMuted, TextAnchor.MiddleCenter);
                UiFactory.SetLayout(empty.gameObject, prefHeight: 28f);
                return;
            }

            int maxShown = Math.Min(60, transactions.Count);
            for (int i = transactions.Count - 1; i >= transactions.Count - maxShown; i--)
            {
                TransactionViewDto tx = transactions[i];
                Color bg = ((transactions.Count - 1 - i) % 2 == 0) ? UiTheme.BgCard : UiTheme.BgCardAlt;
                RectTransform row = UiFactory.CreatePanel("Tx_" + i, _transactionsContent, bg, null);
                UiFactory.SetLayout(row.gameObject, prefHeight: 24f);

                var hlg = row.gameObject.AddComponent<HorizontalLayoutGroup>();
                hlg.padding = new RectOffset(6, 6, 2, 2);
                hlg.spacing = 6f;
                hlg.childAlignment = TextAnchor.MiddleLeft;
                hlg.childControlWidth = true;
                hlg.childControlHeight = true;
                hlg.childForceExpandWidth = false;

                Text dayLbl = UiFactory.CreateLabel("Day", row, "D" + tx.DayNumber, UiTheme.FontCaption, UiTheme.TextMuted);
                UiFactory.SetLayout(dayLbl.gameObject, minWidth: 34f, prefWidth: 34f);

                Text catLbl = UiFactory.CreateLabel("Cat", row, tx.Category.ToString(), UiTheme.FontCaption, UiTheme.Info);
                UiFactory.SetLayout(catLbl.gameObject, minWidth: 112f, prefWidth: 118f);

                Text descLbl = UiFactory.CreateLabel("Desc", row, tx.Description, UiTheme.FontCaption, UiTheme.TextSecondary);
                UiFactory.SetLayout(descLbl.gameObject, flexWidth: 1f, minWidth: 120f);

                Text amtLbl = UiFactory.CreateLabel(
                    "Amt",
                    row,
                    UiTheme.FormatMoney(tx.SignedAmount, sym, includePlus: true),
                    UiTheme.FontSmall,
                    tx.SignedAmount >= 0m ? UiTheme.Success : UiTheme.Danger,
                    TextAnchor.MiddleRight,
                    FontStyle.Bold);
                UiFactory.SetLayout(amtLbl.gameObject, minWidth: 82f, prefWidth: 86f);
            }
        }

        private static RectTransform CreateSnapshotRow(
            Transform parent,
            string day, string occ, string adr, string rev, string opex, string capex, string debt, string net,
            Color bgColor, Color textColor, bool bold, Color? netColorOverride = null)
        {
            RectTransform row = UiFactory.CreatePanel("SnapRow", parent, bgColor, null);
            var hlg = row.gameObject.AddComponent<HorizontalLayoutGroup>();
            hlg.padding = new RectOffset(6, 6, 1, 1);
            hlg.spacing = 4f;
            hlg.childAlignment = TextAnchor.MiddleLeft;
            hlg.childControlWidth = true;
            hlg.childControlHeight = true;
            hlg.childForceExpandWidth = false;

            FontStyle fs = bold ? FontStyle.Bold : FontStyle.Normal;
            AddCell(row, day, 38f, TextAnchor.MiddleLeft, textColor, fs);
            AddCell(row, occ, 42f, TextAnchor.MiddleRight, textColor, fs);
            AddCell(row, adr, 56f, TextAnchor.MiddleRight, textColor, fs);
            AddCell(row, rev, 66f, TextAnchor.MiddleRight, textColor, fs);
            AddCell(row, opex, 66f, TextAnchor.MiddleRight, textColor, fs);
            AddCell(row, capex, 66f, TextAnchor.MiddleRight, textColor, fs);
            AddCell(row, debt, 62f, TextAnchor.MiddleRight, textColor, fs);
            AddCell(row, net, 76f, TextAnchor.MiddleRight, netColorOverride ?? textColor, FontStyle.Bold, flex: true);
            return row;
        }

        private static void AddCell(Transform parent, string text, float width, TextAnchor align, Color color, FontStyle style, bool flex = false)
        {
            Text lbl = UiFactory.CreateLabel("Cell", parent, text, UiTheme.FontCaption, color, align, style);
            UiFactory.SetLayout(lbl.gameObject, minWidth: width, prefWidth: width, flexWidth: flex ? 1f : -1f);
        }

        private static Color SignColor(decimal value)
        {
            if (value > 0m) return UiTheme.Success;
            if (value < 0m) return UiTheme.Danger;
            return UiTheme.TextPrimary;
        }
    }
}
