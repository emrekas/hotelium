using System;
using System.Collections.Generic;
using Hotelium.Application.Common;
using Hotelium.Application.Queries;
using UnityEngine;
using UnityEngine.UI;

namespace Hotelium.Presentation.UI
{
    /// <summary>
    /// Optional non-blocking Night Report digest modal showing Occ%, ADR, RevPAR, GOPPAR,
    /// Revenue, Expenses, Net Profit, Check-ins/outs, Satisfaction, Critics, Incidents,
    /// Top Positive/Negative review "Why" drivers, and a Suggested Tip, with prev/next day arrows.
    /// </summary>
    public sealed class NightReportModal : MonoBehaviour
    {
        private HoteliumUiRoot _root;
        private GameObject _backdropGo;

        private Button _btnPrev;
        private Button _btnNext;
        private Text _dayTitle;
        private RectTransform _bodyContainer;
        private Text _emptyLabel;

        private readonly List<NightReportDto> _reports = new List<NightReportDto>();
        private int _selectedIndex = -1;

        private Text _occVal;
        private Text _adrVal;
        private Text _revParVal;
        private Text _gopparVal;
        private Text _revenueVal;
        private Text _expensesVal;
        private Image _profitArrowImg;
        private Text _netProfitVal;
        private Text _checkInOutVal;
        private Text _satisfactionVal;
        private Text _criticsVal;
        private Text _incidentsVal;
        private Text _posDriverVal;
        private Text _negDriverVal;
        private Text _tipVal;

        public bool IsOpen { get { return _backdropGo != null && _backdropGo.activeSelf; } }

        public void Initialize(HoteliumUiRoot root, RectTransform parent)
        {
            _root = root;

            RectTransform backdrop = UiFactory.CreateModalBackdrop("NightReportBackdrop", parent);
            _backdropGo = backdrop.gameObject;

            RectTransform modal = UiFactory.CreatePanel("NightReportModal", backdrop, UiTheme.BgPanelSolid, UiTheme.BorderStrong, 1f, true, 12, true);
            modal.anchorMin = new Vector2(0.5f, 0.5f);
            modal.anchorMax = new Vector2(0.5f, 0.5f);
            modal.pivot = new Vector2(0.5f, 0.5f);
            modal.sizeDelta = new Vector2(740f, 560f);

            RectTransform fill = UiFactory.GetPanelFill(modal);
            RectTransform col = UiFactory.CreateColumn("Layout", fill, 10f, new RectOffset(16, 16, 14, 16));
            UiFactory.Stretch(col);

            // Header with prev/next arrows and Close
            RectTransform header = UiFactory.CreateRow("Header", col, 8f);
            RectTransform hIcon = UiFactory.CreateRect("Icon", header);
            UiFactory.AddIconImage(hIcon.gameObject, UiIcons.Report, UiTheme.AccentGold, false);
            UiFactory.SetLayout(hIcon.gameObject, minWidth: 20f, minHeight: 20f, prefWidth: 20f, prefHeight: 20f);

            Text title = UiFactory.CreateLabel("Title", header, "NIGHT REPORT DIGEST", UiTheme.FontTitle, UiTheme.TextPrimary, TextAnchor.MiddleLeft, FontStyle.Bold);
            UiFactory.SetLayout(title.gameObject, flexWidth: 1f, prefHeight: 30f);

            _btnPrev = UiFactory.CreateButton("PrevDay", header, "< Prev", UiTheme.BtnNeutral, UiTheme.TextPrimary, OnPrevClicked, 11, 70f, 36f);
            _dayTitle = UiFactory.CreateLabel("DayTitle", header, "Day -", UiTheme.FontSubtitle, UiTheme.AccentGold, TextAnchor.MiddleCenter, FontStyle.Bold);
            UiFactory.SetLayout(_dayTitle.gameObject, minWidth: 92f, prefWidth: 96f, prefHeight: 30f);
            _btnNext = UiFactory.CreateButton("NextDay", header, "Next >", UiTheme.BtnNeutral, UiTheme.TextPrimary, OnNextClicked, 11, 70f, 36f);

            UiFactory.CreateButton("Close", header, "Close [Esc]", UiTheme.BtnNeutral, UiTheme.TextSecondary, Close, 11, 96f, 36f);

            UiFactory.CreateDivider(col, UiTheme.BorderSubtle);

            _emptyLabel = UiFactory.CreateLabel(
                "Empty",
                col,
                "No completed night audits yet. Advance past midnight to generate your first Night Report Digest.",
                UiTheme.FontBody,
                UiTheme.TextMuted,
                TextAnchor.MiddleCenter,
                wrap: true);
            UiFactory.SetLayout(_emptyLabel.gameObject, flexHeight: 1f, minHeight: 120f);

            // Body container
            _bodyContainer = UiFactory.CreateColumn("Body", col, 10f);
            UiFactory.SetLayout(_bodyContainer.gameObject, flexHeight: 1f);

            // Row 1: Core Rev Metrics
            RectTransform row1 = UiFactory.CreateRow("RevRow", _bodyContainer, 8f);
            _occVal = CreateStatTile(row1, "OCCUPANCY", "0.0%", UiTheme.Info);
            _adrVal = CreateStatTile(row1, "ADR", "\u20AC0", UiTheme.TextPrimary);
            _revParVal = CreateStatTile(row1, "REVPAR", "\u20AC0", UiTheme.TextPrimary);
            _gopparVal = CreateStatTile(row1, "GOPPAR", "\u20AC0", UiTheme.AccentGold);

            // Row 2: Financials
            RectTransform row2 = UiFactory.CreateRow("FinRow", _bodyContainer, 8f);
            _revenueVal = CreateStatTile(row2, "REVENUE", "\u20AC0", UiTheme.Success);
            _expensesVal = CreateStatTile(row2, "EXPENSES", "\u20AC0", UiTheme.Warning);
            _netProfitVal = CreateProfitTile(row2, "NET PROFIT", out _profitArrowImg);

            // Row 3: Operations & Guest Pulse
            RectTransform row3 = UiFactory.CreateRow("OpsRow", _bodyContainer, 8f);
            _checkInOutVal = CreateStatTile(row3, "CHECK-INS / OUTS", "0 / 0", UiTheme.TextPrimary);
            _satisfactionVal = CreateStatTile(row3, "AVG SATISFACTION", "0 / 100", UiTheme.Info);
            _criticsVal = CreateStatTile(row3, "CRITIC VISITS", "0", UiTheme.AccentGold);
            _incidentsVal = CreateStatTile(row3, "INCIDENTS (RES/ESC)", "0 / 0", UiTheme.TextSecondary);

            // Grounded Review "Why" Drivers
            Text drvHdr = UiFactory.CreateLabel("DrvHdr", _bodyContainer, "REVIEW \"WHY\" DRIVERS", UiTheme.FontCaption, UiTheme.TextMuted, TextAnchor.MiddleLeft, FontStyle.Bold);
            UiFactory.SetLayout(drvHdr.gameObject, prefHeight: 16f);

            RectTransform drvRow = UiFactory.CreateRow("Drivers", _bodyContainer, 10f);
            RectTransform posCard = UiFactory.CreateCard("PosCard", drvRow, UiTheme.SuccessBg, UiTheme.Success, new RectOffset(10, 10, 8, 8), 3f, false, UiTheme.Success);
            UiFactory.SetLayout(UiFactory.GetCardRoot(posCard).gameObject, flexWidth: 1f, minHeight: 68f);
            Text posHdr = UiFactory.CreateLabel("PosHdr", posCard, "TOP POSITIVE DRIVER", 10, UiTheme.Success, TextAnchor.MiddleLeft, FontStyle.Bold);
            UiFactory.SetLayout(posHdr.gameObject, prefHeight: 14f);
            _posDriverVal = UiFactory.CreateLabel("PosVal", posCard, "-", UiTheme.FontSmall, UiTheme.TextPrimary, TextAnchor.UpperLeft, FontStyle.Bold, wrap: true);
            UiFactory.SetLayout(_posDriverVal.gameObject, minHeight: 32f);

            RectTransform negCard = UiFactory.CreateCard("NegCard", drvRow, UiTheme.DangerBg, UiTheme.Danger, new RectOffset(10, 10, 8, 8), 3f, false, UiTheme.Danger);
            UiFactory.SetLayout(UiFactory.GetCardRoot(negCard).gameObject, flexWidth: 1f, minHeight: 68f);
            Text negHdr = UiFactory.CreateLabel("NegHdr", negCard, "TOP NEGATIVE DRIVER", 10, UiTheme.Danger, TextAnchor.MiddleLeft, FontStyle.Bold);
            UiFactory.SetLayout(negHdr.gameObject, prefHeight: 14f);
            _negDriverVal = UiFactory.CreateLabel("NegVal", negCard, "-", UiTheme.FontSmall, UiTheme.TextPrimary, TextAnchor.UpperLeft, FontStyle.Bold, wrap: true);
            UiFactory.SetLayout(_negDriverVal.gameObject, minHeight: 32f);

            // Suggested Tip
            RectTransform tipCard = UiFactory.CreateCard("TipCard", _bodyContainer, new Color(0.20f, 0.16f, 0.06f, 0.96f), UiTheme.AccentGold, new RectOffset(12, 12, 10, 10), 4f, false, UiTheme.AccentGold);
            Text tipHdr = UiFactory.CreateLabel("TipHdr", tipCard, "SUGGESTED TIP", 10, UiTheme.AccentGold, TextAnchor.MiddleLeft, FontStyle.Bold);
            UiFactory.SetLayout(tipHdr.gameObject, prefHeight: 15f);
            _tipVal = UiFactory.CreateLabel("TipVal", tipCard, "-", UiTheme.FontBody, UiTheme.TextPrimary, TextAnchor.UpperLeft, FontStyle.Normal, wrap: true);
            UiFactory.SetLayout(_tipVal.gameObject, minHeight: 40f);

            _backdropGo.SetActive(false);
        }

        public void Open(int? dayNumber = null)
        {
            if (_backdropGo == null) return;
            _backdropGo.SetActive(true);
            _backdropGo.transform.SetAsLastSibling();
            LoadReports(dayNumber);
        }

        public void Close()
        {
            if (_backdropGo != null && _backdropGo.activeSelf)
            {
                _backdropGo.SetActive(false);
            }
        }

        private void LoadReports(int? targetDay)
        {
            _reports.Clear();
            IGameApplicationService game = _root != null ? _root.Game : null;
            if (game != null && game.HasActiveGame)
            {
                IReadOnlyList<NightReportDto> fetched = game.GetNightReports(30);
                if (fetched != null)
                {
                    for (int i = 0; i < fetched.Count; i++)
                    {
                        if (fetched[i] != null) _reports.Add(fetched[i]);
                    }
                }
            }

            _reports.Sort((a, b) => a.DayNumber.CompareTo(b.DayNumber));

            if (_reports.Count == 0)
            {
                _selectedIndex = -1;
            }
            else if (targetDay.HasValue)
            {
                int found = -1;
                for (int i = 0; i < _reports.Count; i++)
                {
                    if (_reports[i].DayNumber == targetDay.Value)
                    {
                        found = i;
                        break;
                    }
                }

                _selectedIndex = found >= 0 ? found : (_reports.Count - 1);
            }
            else
            {
                _selectedIndex = _reports.Count - 1;
            }

            RenderCurrent();
        }

        private void RenderCurrent()
        {
            bool hasData = _selectedIndex >= 0 && _selectedIndex < _reports.Count;
            _emptyLabel.gameObject.SetActive(!hasData);
            _bodyContainer.gameObject.SetActive(hasData);

            _btnPrev.interactable = hasData && _selectedIndex > 0;
            _btnNext.interactable = hasData && _selectedIndex < _reports.Count - 1;

            if (!hasData)
            {
                _dayTitle.text = "No Days";
                return;
            }

            NightReportDto r = _reports[_selectedIndex];
            string sym = _root != null && _root.Game != null && _root.Game.HasActiveGame
                ? UiTheme.GetCurrencySymbol(_root.Game.GetKpiSummary().CurrencyCode)
                : "\u20AC";

            _dayTitle.text = "Day " + r.DayNumber;
            _occVal.text = r.OccupancyPercent.ToString("0.0") + "%";
            _adrVal.text = UiTheme.FormatMoney(r.Adr, sym);
            _revParVal.text = UiTheme.FormatMoney(r.RevPar, sym);
            _gopparVal.text = UiTheme.FormatMoney(r.Goppar, sym);

            _revenueVal.text = UiTheme.FormatMoney(r.Revenue, sym);
            _expensesVal.text = UiTheme.FormatMoney(r.Expenses, sym);

            _netProfitVal.text = UiTheme.FormatMoney(r.NetProfit, sym, includePlus: true);
            Color profCol = r.NetProfit > 0m ? UiTheme.Success : (r.NetProfit < 0m ? UiTheme.Danger : UiTheme.TextPrimary);
            _netProfitVal.color = profCol;
            if (_profitArrowImg != null)
            {
                _profitArrowImg.gameObject.SetActive(r.NetProfit != 0m);
                _profitArrowImg.sprite = r.NetProfit > 0m ? UiIcons.ArrowUp : UiIcons.ArrowDown;
                _profitArrowImg.color = profCol;
            }

            _checkInOutVal.text = r.CheckIns + " in / " + r.CheckOuts + " out";
            _satisfactionVal.text = r.AvgSatisfaction.ToString("0.0") + " / 100";
            _satisfactionVal.color = r.AvgSatisfaction >= 75f ? UiTheme.Success : (r.AvgSatisfaction >= 50f ? UiTheme.Warning : UiTheme.Danger);
            _criticsVal.text = r.CriticVisits.ToString();
            _incidentsVal.text = r.IncidentsResolved + " res / " + r.IncidentsEscalated + " esc";
            _incidentsVal.color = r.IncidentsEscalated > 0 ? UiTheme.Danger : UiTheme.Success;

            _posDriverVal.text = string.IsNullOrEmpty(r.TopPositiveDriver) ? "No standout positive driver logged." : r.TopPositiveDriver;
            _negDriverVal.text = string.IsNullOrEmpty(r.TopNegativeDriver) ? "No major complaints logged." : r.TopNegativeDriver;
            _tipVal.text = string.IsNullOrEmpty(r.SuggestedTip) ? "Keep balancing pricing, cleanliness, and staffing shifts." : r.SuggestedTip;
        }

        private void OnPrevClicked()
        {
            if (_selectedIndex > 0)
            {
                _selectedIndex--;
                RenderCurrent();
            }
        }

        private void OnNextClicked()
        {
            if (_selectedIndex < _reports.Count - 1)
            {
                _selectedIndex++;
                RenderCurrent();
            }
        }

        private static Text CreateStatTile(Transform parent, string label, string initialValue, Color valueColor)
        {
            RectTransform card = UiFactory.CreateCard("Tile_" + label, parent, UiTheme.BgCard, UiTheme.BorderSubtle, new RectOffset(10, 10, 8, 8), 3f);
            UiFactory.SetLayout(UiFactory.GetCardRoot(card).gameObject, flexWidth: 1f, minHeight: 56f);

            Text lbl = UiFactory.CreateLabel("Lbl", card, label, 10, UiTheme.TextMuted, TextAnchor.MiddleLeft, FontStyle.Bold);
            UiFactory.SetLayout(lbl.gameObject, prefHeight: 14f);

            Text val = UiFactory.CreateLabel("Val", card, initialValue, UiTheme.FontKpiValue, valueColor, TextAnchor.MiddleLeft, FontStyle.Bold);
            UiFactory.SetLayout(val.gameObject, prefHeight: 24f);
            return val;
        }

        private static Text CreateProfitTile(Transform parent, string label, out Image arrowImg)
        {
            RectTransform card = UiFactory.CreateCard("Tile_" + label, parent, UiTheme.BgCard, UiTheme.BorderSubtle, new RectOffset(10, 10, 8, 8), 3f);
            UiFactory.SetLayout(UiFactory.GetCardRoot(card).gameObject, flexWidth: 1f, minHeight: 56f);

            Text lbl = UiFactory.CreateLabel("Lbl", card, label, 10, UiTheme.TextMuted, TextAnchor.MiddleLeft, FontStyle.Bold);
            UiFactory.SetLayout(lbl.gameObject, prefHeight: 14f);

            RectTransform row = UiFactory.CreateRow("Row", card, 5f, TextAnchor.MiddleLeft);
            RectTransform arrowRt = UiFactory.CreateRect("Arrow", row);
            arrowImg = UiFactory.AddIconImage(arrowRt.gameObject, UiIcons.ArrowUp, UiTheme.Success, false);
            UiFactory.SetLayout(arrowRt.gameObject, minWidth: 12f, minHeight: 12f, prefWidth: 12f, prefHeight: 12f);
            arrowRt.gameObject.SetActive(false);

            Text val = UiFactory.CreateLabel("Val", row, "\u20AC0", UiTheme.FontKpiValue, UiTheme.TextPrimary, TextAnchor.MiddleLeft, FontStyle.Bold);
            UiFactory.SetLayout(val.gameObject, flexWidth: 1f, prefHeight: 24f);
            return val;
        }
    }
}
