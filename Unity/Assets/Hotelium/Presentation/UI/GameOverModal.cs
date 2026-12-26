using Hotelium.Application.Common;
using Hotelium.Application.Queries;
using Hotelium.Domain.Common;
using UnityEngine;
using UnityEngine.UI;

namespace Hotelium.Presentation.UI
{
    /// <summary>
    /// Bankruptcy Game Over modal displaying failure cause and run stats with
    /// Restart Property, Load Save, and Switch Property actions.
    /// </summary>
    public sealed class GameOverModal : MonoBehaviour
    {
        private HoteliumUiRoot _root;
        private GameObject _backdropGo;

        private Text _reasonLabel;
        private RectTransform _difficultyBadge;
        private Text _statsLabel;

        public bool IsOpen { get { return _backdropGo != null && _backdropGo.activeSelf; } }

        public void Initialize(HoteliumUiRoot root, RectTransform parent)
        {
            _root = root;

            RectTransform backdrop = UiFactory.CreateModalBackdrop("GameOverBackdrop", parent);
            _backdropGo = backdrop.gameObject;

            RectTransform modal = UiFactory.CreatePanel("GameOverModal", backdrop, UiTheme.BgPanelSolid, UiTheme.Danger, 2f, true, 12, true);
            modal.anchorMin = new Vector2(0.5f, 0.5f);
            modal.anchorMax = new Vector2(0.5f, 0.5f);
            modal.pivot = new Vector2(0.5f, 0.5f);
            modal.sizeDelta = new Vector2(620f, 410f);

            RectTransform fill = UiFactory.GetPanelFill(modal);
            RectTransform col = UiFactory.CreateColumn("Layout", fill, 14f, new RectOffset(26, 26, 22, 22));
            UiFactory.Stretch(col);

            Text title = UiFactory.CreateLabel("Title", col, "BANKRUPTCY \u2014 GAME OVER", UiTheme.FontTitle, UiTheme.Danger, TextAnchor.MiddleCenter, FontStyle.Bold);
            UiFactory.SetLayout(title.gameObject, prefHeight: 34f);

            RectTransform badgeRow = UiFactory.CreateRow("BadgeRow", col, 6f, TextAnchor.MiddleCenter);
            _difficultyBadge = UiFactory.CreateBadge("DiffBadge", badgeRow, "NORMAL", UiTheme.InfoBg, UiTheme.Info, 10, 20f);

            UiFactory.CreateDivider(col, UiTheme.Danger);

            _reasonLabel = UiFactory.CreateLabel("Reason", col, string.Empty, 15, UiTheme.Warning, TextAnchor.MiddleCenter, FontStyle.Bold, wrap: true);
            UiFactory.SetLayout(_reasonLabel.gameObject, prefHeight: 44f);

            RectTransform statsCard = UiFactory.CreateCard("StatsCard", col, UiTheme.BgCard, UiTheme.BorderSubtle, new RectOffset(14, 14, 10, 10), 4f);
            _statsLabel = UiFactory.CreateLabel("Stats", statsCard, string.Empty, UiTheme.FontBody, UiTheme.TextPrimary, TextAnchor.MiddleCenter, wrap: true);
            UiFactory.SetLayout(_statsLabel.gameObject, prefHeight: 112f);

            RectTransform sp = UiFactory.CreateRect("Spacer", col);
            UiFactory.SetLayout(sp.gameObject, flexHeight: 1f);

            RectTransform btnRow = UiFactory.CreateRow("Actions", col, 8f, TextAnchor.MiddleCenter);
            Button btnRestart = UiFactory.CreateButton("Restart", btnRow, "Restart Property", UiTheme.SuccessBtn, UiTheme.TextPrimary, OnRestartClicked, 12, 145f, 36f, UiTheme.Success);
            UiFactory.SetLayout(btnRestart.gameObject, flexWidth: 1f);
            Button btnLoad = UiFactory.CreateButton("LoadSave", btnRow, "Load Save", UiTheme.AccentActive, UiTheme.TextPrimary, OnLoadSaveClicked, 12, 115f, 36f, UiTheme.BorderAccent);
            UiFactory.SetLayout(btnLoad.gameObject, flexWidth: 1f);
            Button btnSwitch = UiFactory.CreateButton("SwitchProp", btnRow, "Switch Property", UiTheme.BtnNeutral, UiTheme.TextPrimary, OnSwitchPropertyClicked, 12, 135f, 36f);
            UiFactory.SetLayout(btnSwitch.gameObject, flexWidth: 1f);
            Button btnMainMenu = UiFactory.CreateButton("MainMenu", btnRow, "Main Menu", UiTheme.WarningBtn, UiTheme.TextPrimary, OnMainMenuClicked, 12, 115f, 36f, UiTheme.Warning);
            UiFactory.SetLayout(btnMainMenu.gameObject, flexWidth: 1f);

            _backdropGo.SetActive(false);
        }

        public void Refresh(IGameApplicationService game)
        {
            if (game == null || !game.HasActiveGame)
            {
                _backdropGo.SetActive(false);
                return;
            }

            GameOverSummaryDto summary = game.GetBankruptcySummary();
            if (summary == null)
            {
                _backdropGo.SetActive(false);
                return;
            }

            _backdropGo.SetActive(true);
            _backdropGo.transform.SetAsLastSibling();
            KpiSummaryDto kpi = game.GetKpiSummary();
            DifficultyPreset diff = kpi != null ? kpi.Difficulty : DifficultyPreset.Normal;
            if (_difficultyBadge != null)
            {
                UiFactory.SetBadgeText(
                    _difficultyBadge,
                    UiTheme.FormatDifficulty(diff).ToUpperInvariant() + " DIFFICULTY",
                    UiTheme.GetDifficultyBgColor(diff),
                    UiTheme.GetDifficultyColor(diff));
            }

            string sym = UiTheme.GetCurrencySymbol(summary.CurrencyCode);
            if (!string.IsNullOrEmpty(summary.ReasonText))
            {
                _reasonLabel.text = summary.ReasonText;
            }
            else if (summary.Reason == BankruptcyReason.InsolvencyCountdownExpired)
            {
                _reasonLabel.text = "Insolvency countdown expired \u2014 cash remained negative beyond the recovery window.";
            }
            else
            {
                _reasonLabel.text = summary.Reason.ToString();
            }

            _statsLabel.text =
                "Days Survived: " + summary.DaysSurvived + "\n" +
                "Final Cash: " + UiTheme.FormatMoney(summary.FinalCash, sym) + "\n" +
                "Peak Bookable Rooms: " + summary.PeakBookableRooms + "\n" +
                "Peak Reputation: " + summary.PeakReputation.ToString("0.0") + " / 100\n" +
                "Peak RevPAR: " + UiTheme.FormatMoney(summary.PeakRevPar, sym) + "\n" +
                "Total Guest Reviews: " + summary.TotalReviews;
        }

        private void OnRestartClicked()
        {
            IGameApplicationService game = _root.Game;
            if (game == null) return;
            CommandResult res = game.RestartProperty();
            if (!res.IsSuccess)
            {
                _root.ShowToast(res.ErrorMessage, ToastSeverity.Error);
            }
            else
            {
                _backdropGo.SetActive(false);
                _root.ShowToast("Property restarted.", ToastSeverity.Success);
                _root.NotifyStateChanged();
            }
        }

        private void OnLoadSaveClicked()
        {
            _backdropGo.SetActive(false);
            _root.OpenSaveLoadModal();
        }

        private void OnSwitchPropertyClicked()
        {
            _backdropGo.SetActive(false);
            _root.OpenPropertyBrowser();
        }

        private void OnMainMenuClicked()
        {
            _backdropGo.SetActive(false);
            _root.ReturnToMainMenu();
        }
    }
}
