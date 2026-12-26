using System;
using System.Collections.Generic;
using Hotelium.Application.Common;
using Hotelium.Application.Queries;
using UnityEngine;
using UnityEngine.UI;

namespace Hotelium.Presentation.UI
{
    /// <summary>
    /// Executive Finance &amp; P&amp;L dashboard (Big Ambitions x Mad Games Tycoon 2):
    /// Cash balance + Ledger status, 7d/14d/30d switcher, procedural anti-aliased
    /// Revenue vs Expenses vs Net Profit area/line chart, Occupancy % bar sparkline,
    /// elevated KPI breakdown cards, Daily Snapshots table, and recent Transactions ledger.
    /// </summary>
    public sealed class FinancePanel : MonoBehaviour
    {
        private HoteliumUiRoot _root;
        private int _rangeDays = 14;

        private Button _btn7d;
        private Button _btn14d;
        private Button _btn30d;

        private Text _cashLabel;
        private RectTransform _integrityBadge;
        private Text _runwayLabel;
        private Text _overdraftLabel;

        // Procedural charts
        private RawImage _finChartImage;
        private Texture2D _finChartTex;
        private Text _finChartTitle;
        private Text _finYMaxLabel;
        private Text _finYMidLabel;
        private Text _finYMinLabel;
        private Text _finXStartLabel;
        private Text _finXEndLabel;
        private Text _finEmptyHint;

        private RawImage _occChartImage;
        private Texture2D _occChartTex;
        private RectTransform _occAvgBadge;
        private Text _occXStartLabel;
        private Text _occXEndLabel;

        // KPI breakdown values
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
        private Text _projNetVal;
        private Text _rentVal;
        private Text _utilVal;
        private Text _taxVal;
        private Text _interestVal;
        private Text _finesVal;
        private Text _renovVal;
        private GameObject _insolvencyPillGo;
        private Text _insolvencyPillText;

        private RectTransform _snapshotsContent;
        private RectTransform _transactionsContent;
        private int _lastSnapshotCount = -1;
        private int _lastTxCount = -1;
        private decimal _lastCash = decimal.MinValue;
        private int _lastRange = -1;
        private decimal _lastTodayProfit = decimal.MinValue;

        public void Initialize(HoteliumUiRoot root, RectTransform parent)
        {
            _root = root;
            UiFactory.Stretch(parent);

            var rootCol = UiFactory.CreateColumn("FinanceRoot", parent, 10f, new RectOffset(14, 14, 12, 12));
            UiFactory.Stretch(rootCol);

            // Sticky Cash Header Card
            RectTransform cashCard = UiFactory.CreateCard("CashHeader", rootCol, UiTheme.BgCard, UiTheme.BorderCard, new RectOffset(14, 14, 10, 10), 6f);

            RectTransform titleRow = UiFactory.CreateRow("TitleRow", cashCard, 6f);
            Text cashTitle = UiFactory.CreateLabel("CashLbl", titleRow, "EXECUTIVE CASH BALANCE", UiTheme.FontKpiLabel, UiTheme.TextMuted, TextAnchor.MiddleLeft, FontStyle.Bold);
            UiFactory.SetLayout(cashTitle.gameObject, flexWidth: 1f, prefHeight: 16f);
            _integrityBadge = UiFactory.CreateBadge("IntegrityBadge", titleRow, "LEDGER OK", UiTheme.SuccessBg, UiTheme.Success, 9, 18f);
            RectTransform insolvBadge = UiFactory.CreateBadge("InsolvBadge", titleRow, "INSOLV 0d", UiTheme.DangerBg, UiTheme.Danger, 9, 18f);
            _insolvencyPillGo = insolvBadge.gameObject;
            _insolvencyPillText = insolvBadge.GetComponentInChildren<Text>();
            _insolvencyPillGo.SetActive(false);

            // Compact range selector capsule (7d / 14d / 30d) — sized cleanly so pills never clip past drawer edge
            RectTransform rangeCapsule = UiFactory.CreateRect("RangeCapsule", titleRow);
            UiFactory.AddSlicedImage(rangeCapsule.gameObject, UiSprites.Pill(6), UiTheme.BgInput, false);
            UiFactory.SetLayout(rangeCapsule.gameObject, minWidth: 128f, prefWidth: 128f, flexWidth: 0f, minHeight: 24f, prefHeight: 24f);
            var rangeHlg = rangeCapsule.gameObject.AddComponent<HorizontalLayoutGroup>();
            rangeHlg.padding = new RectOffset(3, 3, 2, 2);
            rangeHlg.spacing = 2f;
            rangeHlg.childControlWidth = true;
            rangeHlg.childControlHeight = true;
            rangeHlg.childForceExpandWidth = true;
            rangeHlg.childForceExpandHeight = true;

            _btn7d = UiFactory.CreateButton("Range7d", rangeCapsule, "7d", Color.clear, UiTheme.TextSecondary, () => SetRange(7), 10, 0f, 20f, Color.clear);
            UiFactory.SetLayout(_btn7d.gameObject, minWidth: 0f, flexWidth: 1f);
            _btn14d = UiFactory.CreateButton("Range14d", rangeCapsule, "14d", UiTheme.AccentPrimary, UiTheme.TextPrimary, () => SetRange(14), 10, 0f, 20f, UiTheme.AccentPrimary);
            UiFactory.SetLayout(_btn14d.gameObject, minWidth: 0f, flexWidth: 1f);
            _btn30d = UiFactory.CreateButton("Range30d", rangeCapsule, "30d", Color.clear, UiTheme.TextSecondary, () => SetRange(30), 10, 0f, 20f, Color.clear);
            UiFactory.SetLayout(_btn30d.gameObject, minWidth: 0f, flexWidth: 1f);

            RectTransform cashRow = UiFactory.CreateRow("CashRow", cashCard, 12f);
            _cashLabel = UiFactory.CreateLabel("CashValue", cashRow, "\u20AC0", 24, UiTheme.TextPrimary, TextAnchor.MiddleLeft, FontStyle.Bold);
            UiFactory.SetLayout(_cashLabel.gameObject, flexWidth: 1f, prefHeight: 30f);

            RectTransform metaCol = UiFactory.CreateColumn("Meta", cashRow, 2f);
            UiFactory.SetLayout(metaCol.gameObject, minWidth: 170f, prefWidth: 190f);
            _runwayLabel = UiFactory.CreateLabel("Runway", metaCol, "Runway: \u2014", UiTheme.FontCaption, UiTheme.TextSecondary, TextAnchor.MiddleRight);
            UiFactory.SetLayout(_runwayLabel.gameObject, prefHeight: 15f);
            _overdraftLabel = UiFactory.CreateLabel("Overdraft", metaCol, "Overdraft Limit: \u2014", UiTheme.FontCaption, UiTheme.TextMuted, TextAnchor.MiddleRight);
            UiFactory.SetLayout(_overdraftLabel.gameObject, prefHeight: 15f);

            // Scrollable Executive Body (Charts + KPI Cards + Snapshots + Ledger)
            RectTransform bodyScroll = UiFactory.CreateScrollView("FinanceScroll", rootCol, out RectTransform body, out _, 10f, new RectOffset(0, 4, 0, 8), true);
            UiFactory.SetLayout(bodyScroll.gameObject, flexHeight: 1f);

            // --- CHART 1: Revenue vs Expenses vs Net Profit Multi-Line/Area Chart ---
            RectTransform lineCard = UiFactory.CreateCard("FinancialLineChart", body, UiTheme.BgCard, UiTheme.BorderCard, new RectOffset(12, 12, 10, 10), 6f);

            RectTransform chartHdr = UiFactory.CreateRow("Header", lineCard, 8f);
            _finChartTitle = UiFactory.CreateLabel("Title", chartHdr, "14-DAY REVENUE VS EXPENSES VS NET PROFIT", UiTheme.FontKpiLabel, UiTheme.TextMuted, TextAnchor.MiddleLeft, FontStyle.Bold);
            UiFactory.SetLayout(_finChartTitle.gameObject, flexWidth: 1f, prefHeight: 16f);
            AddLegendDot(chartHdr, "Rev", UiTheme.Success);
            AddLegendDot(chartHdr, "Exp", UiTheme.Danger);
            AddLegendDot(chartHdr, "Net", UiTheme.AccentPrimary);

            RectTransform plotRow = UiFactory.CreateRow("PlotRow", lineCard, 6f, TextAnchor.MiddleLeft);
            UiFactory.SetLayout(plotRow.gameObject, prefHeight: 136f);

            RectTransform yAxisCol = UiFactory.CreateColumn("YAxis", plotRow, 0f);
            UiFactory.SetLayout(yAxisCol.gameObject, minWidth: 54f, prefWidth: 54f, flexWidth: 0f, prefHeight: 136f);
            _finYMaxLabel = UiFactory.CreateLabel("YMax", yAxisCol, "\u20AC0", 9, UiTheme.TextMuted, TextAnchor.UpperRight);
            UiFactory.SetLayout(_finYMaxLabel.gameObject, prefHeight: 18f);
            RectTransform ySp1 = UiFactory.CreateRect("Sp1", yAxisCol);
            UiFactory.SetLayout(ySp1.gameObject, flexHeight: 1f);
            _finYMidLabel = UiFactory.CreateLabel("YMid", yAxisCol, "\u20AC0", 9, UiTheme.TextMuted, TextAnchor.MiddleRight);
            UiFactory.SetLayout(_finYMidLabel.gameObject, prefHeight: 18f);
            RectTransform ySp2 = UiFactory.CreateRect("Sp2", yAxisCol);
            UiFactory.SetLayout(ySp2.gameObject, flexHeight: 1f);
            _finYMinLabel = UiFactory.CreateLabel("YMin", yAxisCol, "\u20AC0", 9, UiTheme.TextMuted, TextAnchor.LowerRight);
            UiFactory.SetLayout(_finYMinLabel.gameObject, prefHeight: 18f);

            RectTransform chartFrame = UiFactory.CreatePanel("PlotFrame", plotRow, UiTheme.BgInput, UiTheme.BorderSubtle, 1f, false, 6, false);
            UiFactory.SetLayout(chartFrame.gameObject, flexWidth: 1f, prefHeight: 136f);
            RectTransform chartFill = UiFactory.GetPanelFill(chartFrame);
            RectTransform rawRt = UiFactory.CreateRect("ChartRaw", chartFill);
            UiFactory.Stretch(rawRt, 1f, 1f, 1f, 1f);
            _finChartImage = rawRt.gameObject.AddComponent<RawImage>();
            _finChartImage.raycastTarget = false;

            _finEmptyHint = UiFactory.CreateLabel("EmptyHint", chartFill, "Advance past midnight for trend data", UiTheme.FontCaption, UiTheme.TextMuted, TextAnchor.MiddleCenter);
            UiFactory.Stretch(_finEmptyHint.rectTransform);

            RectTransform xAxisRow = UiFactory.CreateRow("XAxis", lineCard, 0f, TextAnchor.MiddleLeft, new RectOffset(60, 0, 0, 0));
            _finXStartLabel = UiFactory.CreateLabel("XStart", xAxisRow, "D1", 9, UiTheme.TextMuted, TextAnchor.MiddleLeft);
            UiFactory.SetLayout(_finXStartLabel.gameObject, flexWidth: 1f, prefHeight: 12f);
            _finXEndLabel = UiFactory.CreateLabel("XEnd", xAxisRow, "D14", 9, UiTheme.TextMuted, TextAnchor.MiddleRight);
            UiFactory.SetLayout(_finXEndLabel.gameObject, flexWidth: 1f, prefHeight: 12f);

            // --- CHART 2: Occupancy % Vertical Bar Sparkline ---
            RectTransform occCard = UiFactory.CreateCard("OccupancyChart", body, UiTheme.BgCard, UiTheme.BorderCard, new RectOffset(12, 12, 10, 10), 6f);

            RectTransform occHdr = UiFactory.CreateRow("Header", occCard, 8f);
            Text occTitle = UiFactory.CreateLabel("Title", occHdr, "OCCUPANCY % TREND", UiTheme.FontKpiLabel, UiTheme.TextMuted, TextAnchor.MiddleLeft, FontStyle.Bold);
            UiFactory.SetLayout(occTitle.gameObject, flexWidth: 1f, prefHeight: 18f);
            _occAvgBadge = UiFactory.CreateBadge("AvgOccBadge", occHdr, "Avg 0%", UiTheme.InfoBg, UiTheme.Info, 9, 17f);

            RectTransform occPlotRow = UiFactory.CreateRow("OccPlotRow", occCard, 6f, TextAnchor.MiddleLeft);
            UiFactory.SetLayout(occPlotRow.gameObject, prefHeight: 68f);

            RectTransform occYCol = UiFactory.CreateColumn("OccY", occPlotRow, 0f);
            UiFactory.SetLayout(occYCol.gameObject, minWidth: 42f, prefWidth: 42f, flexWidth: 0f, prefHeight: 68f);
            Text occTopLbl = UiFactory.CreateLabel("Top", occYCol, "100%", 9, UiTheme.TextMuted, TextAnchor.UpperRight);
            UiFactory.SetLayout(occTopLbl.gameObject, prefHeight: 14f);
            RectTransform occYSp = UiFactory.CreateRect("Sp", occYCol);
            UiFactory.SetLayout(occYSp.gameObject, flexHeight: 1f);
            Text occBotLbl = UiFactory.CreateLabel("Bot", occYCol, "0%", 9, UiTheme.TextMuted, TextAnchor.LowerRight);
            UiFactory.SetLayout(occBotLbl.gameObject, prefHeight: 14f);

            RectTransform occFrame = UiFactory.CreatePanel("OccFrame", occPlotRow, UiTheme.BgInput, UiTheme.BorderSubtle, 1f, false, 6, false);
            UiFactory.SetLayout(occFrame.gameObject, flexWidth: 1f, prefHeight: 68f);
            RectTransform occRawRt = UiFactory.CreateRect("OccRaw", UiFactory.GetPanelFill(occFrame));
            UiFactory.Stretch(occRawRt, 1f, 1f, 1f, 1f);
            _occChartImage = occRawRt.gameObject.AddComponent<RawImage>();
            _occChartImage.raycastTarget = false;

            RectTransform occXRow = UiFactory.CreateRow("OccX", occCard, 0f, TextAnchor.MiddleLeft, new RectOffset(48, 0, 0, 0));
            _occXStartLabel = UiFactory.CreateLabel("XStart", occXRow, string.Empty, 9, UiTheme.TextMuted, TextAnchor.MiddleLeft);
            UiFactory.SetLayout(_occXStartLabel.gameObject, flexWidth: 1f, prefHeight: 12f);
            _occXEndLabel = UiFactory.CreateLabel("XEnd", occXRow, string.Empty, 9, UiTheme.TextMuted, TextAnchor.MiddleRight);
            UiFactory.SetLayout(_occXEndLabel.gameObject, flexWidth: 1f, prefHeight: 12f);

            // --- KPI Cards Grid (2 rows x 3 cards) ---
            RectTransform kpiRow1 = UiFactory.CreateRow("KpiRow1", body, 8f);
            _revVal = CreateKpiTile(kpiRow1, "ROOM REVENUE", "\u20AC0", UiTheme.Success);
            _opExVal = CreateKpiTile(kpiRow1, "OP. EXPENSES", "\u20AC0", UiTheme.Warning);
            _opProfitVal = CreateKpiTile(kpiRow1, "OP. PROFIT", "\u20AC0", UiTheme.TextPrimary);

            RectTransform kpiRow2 = UiFactory.CreateRow("KpiRow2", body, 8f);
            _capExVal = CreateKpiTile(kpiRow2, "CAPEX (NET)", "\u20AC0", UiTheme.TextPrimary);
            _debtVal = CreateKpiTile(kpiRow2, "DEBT SERVICE", "\u20AC0", UiTheme.Warning);
            _netFlowVal = CreateKpiTile(kpiRow2, "NET CASH FLOW", "\u20AC0", UiTheme.TextPrimary);

            // Compact Ratios Strip
            RectTransform ratiosCard = UiFactory.CreateCard("RatiosCard", body, UiTheme.BgCardAlt, UiTheme.BorderSubtle, new RectOffset(12, 12, 8, 8), 6f);
            RectTransform rRow = UiFactory.CreateRow("Ratios", ratiosCard, 8f);
            _gopparVal = CreateMiniMetric(rRow, "GOPPAR", "\u20AC0");
            _directPctVal = CreateMiniMetric(rRow, "DIRECT %", "50%");
            _commissionsVal = CreateMiniMetric(rRow, "COMMISSIONS", "\u20AC0");
            _ancillaryVal = CreateMiniMetric(rRow, "ANCILLARY", "\u20AC0");
            _serviceRecVal = CreateMiniMetric(rRow, "SVC RECOVERY", "\u20AC0");

            _avgMetricsLabel = UiFactory.CreateLabel("AvgMetrics", ratiosCard, "Avg Occ: 0.0%  \u00B7  ADR: \u20AC0  \u00B7  RevPAR: \u20AC0", UiTheme.FontCaption, UiTheme.TextMuted);
            UiFactory.SetLayout(_avgMetricsLabel.gameObject, prefHeight: 16f);

            // Daily Fixed Costs, Accruals & Projected Cash Flow Card
            RectTransform fixedCard = UiFactory.CreateCard("FixedCostsCard", body, UiTheme.BgCard, UiTheme.BorderCard, new RectOffset(12, 12, 9, 9), 5f);
            RectTransform fxHdrRow = UiFactory.CreateRow("FxHdrRow", fixedCard, 6f);
            Text fxHdr = UiFactory.CreateLabel("FxHdr", fxHdrRow, "DAILY FIXED COSTS & PROJECTED CASH FLOW", 9, UiTheme.TextMuted, TextAnchor.MiddleLeft, FontStyle.Bold);
            UiFactory.SetLayout(fxHdr.gameObject, flexWidth: 1f, prefHeight: 14f);
            _projNetVal = UiFactory.CreateLabel("ProjNet", fxHdrRow, "Proj. Net: \u20AC0/d", 11, UiTheme.TextPrimary, TextAnchor.MiddleRight, FontStyle.Bold);
            UiFactory.SetLayout(_projNetVal.gameObject, minWidth: 140f, prefWidth: 160f, prefHeight: 14f);

            RectTransform fxRow = UiFactory.CreateRow("FxRow", fixedCard, 8f);
            _rentVal = CreateMiniMetric(fxRow, "RENT/LEASE", "\u20AC0");
            _utilVal = CreateMiniMetric(fxRow, "UTILITIES", "\u20AC0");
            _taxVal = CreateMiniMetric(fxRow, "PROP. TAX", "\u20AC0");
            _interestVal = CreateMiniMetric(fxRow, "INTEREST", "\u20AC0");
            _finesVal = CreateMiniMetric(fxRow, "FINES", "\u20AC0");
            _renovVal = CreateMiniMetric(fxRow, "RENOV. CAPEX", "\u20AC0");

            // --- Daily Snapshots Table ---
            Text snapHeader = UiFactory.CreateLabel("SnapHeader", body, "DAILY SNAPSHOTS", UiTheme.FontKpiLabel, UiTheme.TextMuted, TextAnchor.MiddleLeft, FontStyle.Bold);
            UiFactory.SetLayout(snapHeader.gameObject, prefHeight: 16f);

            RectTransform snapCard = UiFactory.CreateCard("SnapCard", body, UiTheme.BgCardAlt, UiTheme.BorderCard, new RectOffset(6, 6, 6, 6), 2f);
            RectTransform snapColHead = CreateSnapshotRow(snapCard, "Day", "Occ", "ADR", "Rev", "OpEx", "CapEx", "Debt", "Net", UiTheme.BgPanelHeader, UiTheme.TextMuted, true);
            UiFactory.SetLayout(snapColHead.gameObject, prefHeight: 22f);
            _snapshotsContent = UiFactory.CreateColumn("SnapshotsList", snapCard, 2f);

            // --- Recent Ledger Transactions ---
            Text txHeader = UiFactory.CreateLabel("TxHeader", body, "RECENT LEDGER TRANSACTIONS", UiTheme.FontKpiLabel, UiTheme.TextMuted, TextAnchor.MiddleLeft, FontStyle.Bold);
            UiFactory.SetLayout(txHeader.gameObject, prefHeight: 16f);

            _transactionsContent = UiFactory.CreateColumn("TransactionsList", body, 2f);
        }

        private void OnDestroy()
        {
            if (_finChartTex != null)
            {
                Destroy(_finChartTex);
                _finChartTex = null;
            }

            if (_occChartTex != null)
            {
                Destroy(_occChartTex);
                _occChartTex = null;
            }
        }

        private static void AddLegendDot(Transform parent, string label, Color color)
        {
            RectTransform grp = UiFactory.CreateRow("Leg_" + label, parent, 4f, TextAnchor.MiddleCenter);
            RectTransform dot = UiFactory.CreateRect("Dot", grp);
            UiFactory.AddIconImage(dot.gameObject, UiSprites.Circle, color, false);
            UiFactory.SetLayout(dot.gameObject, minWidth: 8f, minHeight: 8f, prefWidth: 8f, prefHeight: 8f);
            Text txt = UiFactory.CreateLabel("Txt", grp, label, 10, UiTheme.TextSecondary, TextAnchor.MiddleLeft, FontStyle.Bold);
            UiFactory.SetLayout(txt.gameObject, prefHeight: 14f);
        }

        private static Text CreateKpiTile(Transform parent, string title, string initialVal, Color valueColor)
        {
            RectTransform card = UiFactory.CreateCard("Kpi_" + title, parent, UiTheme.BgCard, UiTheme.BorderCard, new RectOffset(12, 12, 9, 9), 2f);
            UiFactory.SetLayout(UiFactory.GetCardRoot(card).gameObject, flexWidth: 1f);

            Text lbl = UiFactory.CreateLabel("Lbl", card, title, 9, UiTheme.TextMuted, TextAnchor.MiddleLeft, FontStyle.Bold);
            UiFactory.SetLayout(lbl.gameObject, prefHeight: 12f);

            Text val = UiFactory.CreateLabel("Val", card, initialVal, UiTheme.FontSubtitle, valueColor, TextAnchor.MiddleLeft, FontStyle.Bold);
            UiFactory.SetLayout(val.gameObject, prefHeight: 25f);
            return val;
        }

        private static Text CreateMiniMetric(Transform parent, string title, string initialVal)
        {
            RectTransform box = UiFactory.CreateColumn("Metric_" + title, parent, 1f);
            UiFactory.SetLayout(box.gameObject, flexWidth: 1f);

            Text lbl = UiFactory.CreateLabel("Lbl", box, title, 9, UiTheme.TextMuted, TextAnchor.MiddleLeft, FontStyle.Bold);
            UiFactory.SetLayout(lbl.gameObject, prefHeight: 12f);

            Text val = UiFactory.CreateLabel("Val", box, initialVal, 13, UiTheme.TextPrimary, TextAnchor.MiddleLeft, FontStyle.Bold);
            UiFactory.SetLayout(val.gameObject, prefHeight: 18f);
            return val;
        }

        private void SetRange(int days)
        {
            if (_rangeDays == days) return;
            _rangeDays = days;
            StyleRangeButton(_btn7d, days == 7);
            StyleRangeButton(_btn14d, days == 14);
            StyleRangeButton(_btn30d, days == 30);
            Refresh(_root.Game, force: true);
        }

        private static void StyleRangeButton(Button btn, bool active)
        {
            if (btn == null) return;
            UiFactory.SetButtonStyle(
                btn,
                active ? UiTheme.AccentActive : Color.clear,
                active ? UiTheme.TextPrimary : UiTheme.TextSecondary,
                active ? UiTheme.BorderAccent : Color.clear);
        }

        public void Refresh(IGameApplicationService game, bool force = false)
        {
            if (game == null || !game.HasActiveGame) return;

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
                                    "Avg GOPPAR: " + UiTheme.FormatMoney(fin.AverageGoppar, sym);

            _projNetVal.text = "Proj. Net: " + UiTheme.FormatMoney(fin.ProjectedDailyNetCashFlow, sym, includePlus: true) + "/d";
            _projNetVal.color = SignColor(fin.ProjectedDailyNetCashFlow);
            _rentVal.text = UiTheme.FormatMoney(fin.DailyRentAmount, sym);
            _utilVal.text = UiTheme.FormatMoney(fin.DailyUtilitiesAmount, sym);
            _taxVal.text = UiTheme.FormatMoney(fin.DailyPropertyTaxAccrual, sym);
            _interestVal.text = UiTheme.FormatMoney(fin.DailyInterestAmount, sym);
            _interestVal.color = fin.DailyInterestAmount > 0m ? UiTheme.Warning : UiTheme.TextPrimary;
            _finesVal.text = UiTheme.FormatMoney(fin.DailyInspectionFinesAmount, sym);
            _finesVal.color = fin.DailyInspectionFinesAmount > 0m ? UiTheme.Danger : UiTheme.TextPrimary;
            _renovVal.text = UiTheme.FormatMoney(fin.TotalRenovationSpend, sym);
            _renovVal.color = fin.TotalRenovationSpend > 0m ? UiTheme.Info : UiTheme.TextPrimary;

            if (_insolvencyPillGo != null)
            {
                _insolvencyPillGo.SetActive(fin.InsolvencyWarningActive);
                if (fin.InsolvencyWarningActive && _insolvencyPillText != null)
                {
                    _insolvencyPillText.text = "INSOLV " + fin.InsolvencyDaysRemaining + "d";
                }
            }

            int snapCount = fin.DailySnapshots != null ? fin.DailySnapshots.Count : 0;
            int txCount = fin.RecentTransactions != null ? fin.RecentTransactions.Count : 0;
            decimal todayProfit = game.GetKpiSummary().TodayOperatingProfit;

            if (!force && snapCount == _lastSnapshotCount && txCount == _lastTxCount &&
                fin.CurrentBalance == _lastCash && _rangeDays == _lastRange && todayProfit == _lastTodayProfit)
            {
                return;
            }

            _lastSnapshotCount = snapCount;
            _lastTxCount = txCount;
            _lastCash = fin.CurrentBalance;
            _lastRange = _rangeDays;
            _lastTodayProfit = todayProfit;

            RenderCharts(fin.DailySnapshots, sym);
            RebuildSnapshots(fin.DailySnapshots, sym);
            RebuildTransactions(fin.RecentTransactions, sym);
        }

        private void RenderCharts(IReadOnlyList<DailyFinancialSnapshotDto> snapshots, string sym)
        {
            _finChartTitle.text = _rangeDays + "-DAY REVENUE VS EXPENSES VS NET PROFIT";

            _finChartTex = UiChartBuilder.EnsureTexture(_finChartTex, 480, 134, "Hotelium_FinLineChart");
            ChartBounds bounds = UiChartBuilder.RenderFinancialLineChart(_finChartTex, snapshots, _rangeDays);
            _finChartImage.texture = _finChartTex;

            bool hasData = bounds.PointCount > 0;
            _finEmptyHint.gameObject.SetActive(!hasData);

            float mid = (bounds.MinValue + bounds.MaxValue) * 0.5f;
            _finYMaxLabel.text = FormatCompactMoney(bounds.MaxValue, sym);
            _finYMidLabel.text = FormatCompactMoney(mid, sym);
            _finYMinLabel.text = FormatCompactMoney(bounds.MinValue, sym);
            _finXStartLabel.text = hasData ? ("Day " + bounds.FirstDay) : string.Empty;
            _finXEndLabel.text = hasData ? ("Day " + bounds.LastDay) : string.Empty;

            _occChartTex = UiChartBuilder.EnsureTexture(_occChartTex, 480, 66, "Hotelium_OccBarChart");
            float avgOcc = UiChartBuilder.RenderOccupancyBarChart(_occChartTex, snapshots, _rangeDays);
            _occChartImage.texture = _occChartTex;

            Color occCol = avgOcc >= 70f ? UiTheme.Success : (avgOcc >= 40f ? UiTheme.Info : UiTheme.Warning);
            Color occBg = avgOcc >= 70f ? UiTheme.SuccessBg : (avgOcc >= 40f ? UiTheme.InfoBg : UiTheme.WarningBg);
            UiFactory.SetBadgeText(_occAvgBadge, "Avg " + avgOcc.ToString("0.0") + "%", occBg, occCol);

            _occXStartLabel.text = hasData ? ("Day " + bounds.FirstDay) : string.Empty;
            _occXEndLabel.text = hasData ? ("Day " + bounds.LastDay) : string.Empty;
        }

        private static string FormatCompactMoney(float value, string sym)
        {
            float abs = Mathf.Abs(value);
            string sign = value < -0.5f ? "-" : string.Empty;
            if (abs >= 1000000f) return sign + sym + (abs / 1000000f).ToString("0.0") + "M";
            if (abs >= 1000f) return sign + sym + (abs / 1000f).ToString("0.0") + "k";
            return sign + sym + abs.ToString("0");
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

            int maxShown = Math.Min(14, snapshots.Count);
            for (int i = snapshots.Count - 1; i >= snapshots.Count - maxShown; i--)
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
                UiFactory.SetLayout(row.gameObject, prefHeight: 24f);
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

            int maxShown = Math.Min(40, transactions.Count);
            for (int i = transactions.Count - 1; i >= transactions.Count - maxShown; i--)
            {
                TransactionViewDto tx = transactions[i];
                Color bg = ((transactions.Count - 1 - i) % 2 == 0) ? UiTheme.BgCard : UiTheme.BgCardAlt;
                RectTransform row = UiFactory.CreatePanel("Tx_" + i, _transactionsContent, bg, null, 0f, false, 6, false);
                UiFactory.SetLayout(row.gameObject, prefHeight: 26f);

                var hlg = row.gameObject.AddComponent<HorizontalLayoutGroup>();
                hlg.padding = new RectOffset(8, 8, 2, 2);
                hlg.spacing = 6f;
                hlg.childAlignment = TextAnchor.MiddleLeft;
                hlg.childControlWidth = true;
                hlg.childControlHeight = true;
                hlg.childForceExpandWidth = false;

                Text dayLbl = UiFactory.CreateLabel("Day", row, "D" + tx.DayNumber, UiTheme.FontCaption, UiTheme.TextMuted);
                UiFactory.SetLayout(dayLbl.gameObject, minWidth: 34f, prefWidth: 36f);

                Text catLbl = UiFactory.CreateLabel("Cat", row, tx.Category.ToString(), UiTheme.FontCaption, UiTheme.Info);
                UiFactory.SetLayout(catLbl.gameObject, minWidth: 112f, prefWidth: 120f);

                Text descLbl = UiFactory.CreateLabel("Desc", row, tx.Description, UiTheme.FontCaption, UiTheme.TextSecondary);
                UiFactory.SetLayout(descLbl.gameObject, flexWidth: 1f, minWidth: 100f);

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
            RectTransform row = UiFactory.CreatePanel("SnapRow", parent, bgColor, null, 0f, false, 4, false);
            var hlg = row.gameObject.AddComponent<HorizontalLayoutGroup>();
            hlg.padding = new RectOffset(6, 6, 1, 1);
            hlg.spacing = 4f;
            hlg.childAlignment = TextAnchor.MiddleLeft;
            hlg.childControlWidth = true;
            hlg.childControlHeight = true;
            hlg.childForceExpandWidth = false;

            FontStyle fs = bold ? FontStyle.Bold : FontStyle.Normal;
            AddCell(row, day, 36f, TextAnchor.MiddleLeft, textColor, fs);
            AddCell(row, occ, 40f, TextAnchor.MiddleRight, textColor, fs);
            AddCell(row, adr, 54f, TextAnchor.MiddleRight, textColor, fs);
            AddCell(row, rev, 64f, TextAnchor.MiddleRight, textColor, fs);
            AddCell(row, opex, 64f, TextAnchor.MiddleRight, textColor, fs);
            AddCell(row, capex, 62f, TextAnchor.MiddleRight, textColor, fs);
            AddCell(row, debt, 58f, TextAnchor.MiddleRight, textColor, fs);
            AddCell(row, net, 72f, TextAnchor.MiddleRight, netColorOverride ?? textColor, FontStyle.Bold, flex: true);
            return row;
        }

        private static void AddCell(Transform parent, string text, float width, TextAnchor align, Color color, FontStyle style, bool flex = false)
        {
            Text lbl = UiFactory.CreateLabel("Cell", parent, text, 10, color, align, style);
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
