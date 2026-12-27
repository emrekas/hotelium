using Hotelium.Application.Commands;
using Hotelium.Application.Common;
using Hotelium.Application.Queries;
using Hotelium.Domain.Common;
using Hotelium.Presentation.Audio;
using UnityEngine;
using UnityEngine.UI;

namespace Hotelium.Presentation.UI
{
    /// <summary>
    /// Top-left collapsible Mentor Mission card (Big Ambitions "Uncle Fred" pacing hook).
    /// Displays the active Bronze/Silver/Gold goal, live progress bar, mentor tip,
    /// quick-jump shortcut, and explicit click-to-claim reward button.
    /// </summary>
    public sealed class MentorMissionCardView : MonoBehaviour
    {
        private HoteliumUiRoot _root;
        private RectTransform _cardRt;
        private Image _cardBorderImage;
        private Image _accentStripeImage;
        private VerticalLayoutGroup _fillVlg;
        private GameObject _bodyGo;
        private GameObject _footerGo;
        private Button _collapseBtn;
        private Text _collapseLabel;

        private RectTransform _tierBadge;
        private Text _tierBadgeText;
        private Image _tierBadgeBg;
        private Text _stepLabel;
        private Text _titleLabel;
        private Text _tipLabel;
        private RectTransform _progressBar;
        private Text _progressText;
        private Button _actionBtn;
        private Text _actionBtnText;
        private Button _claimBtn;
        private Text _claimBtnText;

        private bool _collapsed;
        private bool _dismissedAllComplete;
        private string _activeMissionId = string.Empty;
        private string _activeActionHint = "None";

        private static readonly Color BronzeBg = new Color(0.45f, 0.27f, 0.12f, 0.92f);
        private static readonly Color BronzeFg = new Color(0.95f, 0.68f, 0.42f, 1.0f);
        private static readonly Color SilverBg = new Color(0.28f, 0.34f, 0.42f, 0.92f);
        private static readonly Color SilverFg = new Color(0.86f, 0.91f, 0.98f, 1.0f);
        private static readonly Color GoldBg = new Color(0.48f, 0.36f, 0.08f, 0.95f);
        private static readonly Color GoldFg = new Color(0.99f, 0.84f, 0.32f, 1.0f);

        public void Initialize(HoteliumUiRoot root, RectTransform parent)
        {
            _root = root;

            _cardRt = UiFactory.CreatePanel("MentorMissionCard", parent, UiTheme.BgPanelDark, UiTheme.BorderBrassDim, 2f, true, 5, true);
            _cardRt.anchorMin = new Vector2(0f, 1f);
            _cardRt.anchorMax = new Vector2(0f, 1f);
            _cardRt.pivot = new Vector2(0f, 1f);
            _cardRt.sizeDelta = new Vector2(292f, 152f);
            _cardRt.anchoredPosition = new Vector2(16f, -134f);
            _cardBorderImage = _cardRt.GetComponent<Image>();

            var outerVlg = _cardRt.gameObject.AddComponent<VerticalLayoutGroup>();
            outerVlg.padding = new RectOffset(2, 2, 2, 2);
            outerVlg.childControlWidth = true;
            outerVlg.childControlHeight = true;
            outerVlg.childForceExpandWidth = true;
            outerVlg.childForceExpandHeight = false;

            var csf = _cardRt.gameObject.AddComponent<ContentSizeFitter>();
            csf.horizontalFit = ContentSizeFitter.FitMode.Unconstrained;
            csf.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

            RectTransform fill = UiFactory.GetPanelFill(_cardRt);
            RectTransform stripe = UiFactory.AddAccentStripe(fill, UiTheme.AccentPrimary, leftSide: true, thickness: 3f, inset: 6f);
            _accentStripeImage = stripe != null ? stripe.GetComponent<Image>() : null;

            _fillVlg = fill.gameObject.AddComponent<VerticalLayoutGroup>();
            _fillVlg.padding = new RectOffset(14, 10, 8, 9);
            _fillVlg.spacing = 6f;
            _fillVlg.childAlignment = TextAnchor.UpperLeft;
            _fillVlg.childControlWidth = true;
            _fillVlg.childControlHeight = true;
            _fillVlg.childForceExpandWidth = true;
            _fillVlg.childForceExpandHeight = false;

            // Header row
            RectTransform header = UiFactory.CreateRow("Header", fill, 6f);
            UiFactory.SetLayout(header.gameObject, minHeight: 22f, prefHeight: 22f);
            _tierBadge = UiFactory.CreateBadge("TierBadge", header, "BRONZE", BronzeBg, BronzeFg, 10, 18f);
            _tierBadgeBg = _tierBadge.GetComponent<Image>();
            _tierBadgeText = _tierBadge.GetComponentInChildren<Text>();

            _stepLabel = UiFactory.CreateLabel("StepLabel", header, "Goal 1 / 10", 11, UiTheme.TextSecondary, TextAnchor.MiddleLeft, FontStyle.Bold);
            _stepLabel.verticalOverflow = VerticalWrapMode.Overflow;
            UiFactory.SetLayout(_stepLabel.gameObject, flexWidth: 1f, prefHeight: 20f);

            _collapseBtn = UiFactory.CreateButton("CollapseBtn", header, "[-]", UiTheme.BtnNeutral, UiTheme.AccentGold, ToggleCollapsed, 10, 32f, 22f, UiTheme.BorderBrassDim);
            _collapseLabel = _collapseBtn.GetComponentInChildren<Text>();
            if (_collapseLabel != null)
            {
                _collapseLabel.verticalOverflow = VerticalWrapMode.Overflow;
            }

            // Body section (hidden when collapsed)
            RectTransform body = UiFactory.CreateColumn("Body", fill, 5f);
            _bodyGo = body.gameObject;

            _titleLabel = UiFactory.CreateLabel("Title", body, "Build Your First Guest Room", 13, UiTheme.TextPrimary, TextAnchor.UpperLeft, FontStyle.Bold, wrap: true);
            _titleLabel.verticalOverflow = VerticalWrapMode.Overflow;
            UiFactory.SetLayout(_titleLabel.gameObject, minHeight: 18f);

            _tipLabel = UiFactory.CreateLabel("Tip", body, string.Empty, 11, UiTheme.TextSecondary, TextAnchor.UpperLeft, FontStyle.Normal, wrap: true);
            _tipLabel.verticalOverflow = VerticalWrapMode.Overflow;
            UiFactory.SetLayout(_tipLabel.gameObject, minHeight: 26f);

            RectTransform progRow = UiFactory.CreateRow("ProgressRow", body, 8f);
            _progressBar = UiFactory.CreateProgressBar("ProgressBar", progRow, 0f, UiTheme.AccentPrimary, 6f);
            UiFactory.SetLayout(_progressBar.gameObject, flexWidth: 1f, prefHeight: 6f);

            _progressText = UiFactory.CreateLabel("ProgressText", progRow, "0 / 1", 11, UiTheme.TextPrimary, TextAnchor.MiddleRight, FontStyle.Bold);
            _progressText.verticalOverflow = VerticalWrapMode.Overflow;
            UiFactory.SetLayout(_progressText.gameObject, minWidth: 46f, prefWidth: 54f, prefHeight: 16f);

            // Footer actions
            RectTransform footer = UiFactory.CreateRow("Footer", body, 6f);
            _footerGo = footer.gameObject;

            _actionBtn = UiFactory.CreateButton("ActionBtn", footer, "Open Build [B]", UiTheme.AccentPrimary, UiTheme.TextDarkInk, OnActionClicked, 11, 0f, 28f, UiTheme.BorderAccent, FontStyle.Bold);
            UiFactory.SetLayout(_actionBtn.gameObject, flexWidth: 1f);
            _actionBtnText = _actionBtn.GetComponentInChildren<Text>();
            if (_actionBtnText != null)
            {
                _actionBtnText.verticalOverflow = VerticalWrapMode.Overflow;
                Shadow actionShadow = _actionBtnText.GetComponent<Shadow>();
                if (actionShadow != null) actionShadow.enabled = false;
            }

            _claimBtn = UiFactory.CreateButton("ClaimBtn", footer, "CLAIM", UiTheme.SuccessBtn, UiTheme.TextPrimary, OnClaimClicked, 11, 0f, 30f, UiTheme.Success, FontStyle.Bold);
            UiFactory.SetLayout(_claimBtn.gameObject, flexWidth: 1f);
            _claimBtnText = _claimBtn.GetComponentInChildren<Text>();
            if (_claimBtnText != null) _claimBtnText.verticalOverflow = VerticalWrapMode.Overflow;
            _claimBtn.gameObject.SetActive(false);
        }

        public void SetOverdraftVisible(bool overdraftVisible)
        {
            if (_cardRt == null) return;
            float yOffset = 134f + (overdraftVisible ? (UiTheme.OverdraftBannerHeight + 4f) : 0f);
            _cardRt.anchoredPosition = new Vector2(16f, -yOffset);
        }

        public void Refresh(IGameApplicationService game)
        {
            if (_cardRt == null) return;
            if (game == null || !game.HasActiveGame)
            {
                _cardRt.gameObject.SetActive(false);
                return;
            }

            MentorMissionReadModel vm = game.GetMentorMissionView();
            if (vm.TotalCount <= 0)
            {
                _cardRt.gameObject.SetActive(false);
                return;
            }

            if (vm.IsAllComplete)
            {
                if (_dismissedAllComplete)
                {
                    _cardRt.gameObject.SetActive(false);
                    return;
                }

                _cardRt.gameObject.SetActive(true);
                _activeMissionId = string.Empty;
                _activeActionHint = "Dismiss";
                SetCardBorder(UiTheme.Success);
                if (_accentStripeImage != null) _accentStripeImage.color = UiTheme.Success;
                SetTierBadge("DONE", UiTheme.SuccessBg, UiTheme.Success);
                _stepLabel.text = "Goals " + vm.ClaimedCount + " / " + vm.TotalCount;
                _bodyGo.SetActive(!_collapsed);
                _titleLabel.text = "MENTOR GOALS COMPLETE";
                _tipLabel.text = "All starter milestones finished! Keep growing your hotel empire.";
                UiFactory.SetProgressBarValue(_progressBar, 1f, UiTheme.Success);
                _progressText.text = vm.TotalCount + " / " + vm.TotalCount;
                _footerGo.SetActive(true);
                _claimBtn.gameObject.SetActive(false);
                _actionBtn.gameObject.SetActive(true);
                if (_actionBtnText != null) _actionBtnText.text = "Dismiss";
                return;
            }

            _dismissedAllComplete = false;
            _cardRt.gameObject.SetActive(true);
            _activeMissionId = vm.ActiveMissionId;
            _activeActionHint = vm.ActionHint ?? "None";

            int stepNumber = vm.ClaimedCount + 1;
            if (stepNumber > vm.TotalCount) stepNumber = vm.TotalCount;

            ApplyTierStyle(vm.Tier);
            _stepLabel.text = "Goal " + stepNumber + " / " + vm.TotalCount;
            _collapseLabel.text = _collapsed ? "[+]" : "[-]";
            _bodyGo.SetActive(!_collapsed);

            _titleLabel.text = vm.Title;
            _tipLabel.text = vm.MentorTip;

            float norm = vm.TargetValue > 0 ? Mathf.Clamp01((float)vm.CurrentValue / vm.TargetValue) : 0f;
            int shownCurrent = vm.CurrentValue > vm.TargetValue ? vm.TargetValue : vm.CurrentValue;
            UiFactory.SetProgressBarValue(_progressBar, norm, vm.IsReadyToClaim ? UiTheme.Success : UiTheme.AccentPrimary);
            _progressText.text = shownCurrent + " / " + vm.TargetValue;

            if (vm.IsReadyToClaim)
            {
                SetCardBorder(UiTheme.Success);
                if (_accentStripeImage != null) _accentStripeImage.color = UiTheme.Success;
                _footerGo.SetActive(true);
                _actionBtn.gameObject.SetActive(false);
                _claimBtn.gameObject.SetActive(true);
                string sym = UiTheme.GetCurrencySymbol(vm.CurrencyCode);
                if (_claimBtnText != null)
                {
                    _claimBtnText.text = "CLAIM +" + UiTheme.FormatMoney(vm.CashReward, sym) + " (+" + vm.PrestigeReward + "P)";
                }
            }
            else
            {
                SetCardBorder(UiTheme.BorderBrassDim);
                if (_accentStripeImage != null) _accentStripeImage.color = UiTheme.AccentPrimary;
                _claimBtn.gameObject.SetActive(false);

                string actionLabel = GetActionButtonLabel(_activeActionHint);
                bool showAction = !string.IsNullOrEmpty(actionLabel);
                _footerGo.SetActive(showAction);
                _actionBtn.gameObject.SetActive(showAction);
                if (showAction && _actionBtnText != null)
                {
                    _actionBtnText.text = actionLabel;
                }
            }
        }

        private void ToggleCollapsed()
        {
            _collapsed = !_collapsed;
            if (_bodyGo != null) _bodyGo.SetActive(!_collapsed);
            if (_collapseLabel != null) _collapseLabel.text = _collapsed ? "[+]" : "[-]";
            if (_fillVlg != null)
            {
                _fillVlg.padding = _collapsed
                    ? new RectOffset(14, 10, 1, 1)
                    : new RectOffset(14, 10, 8, 9);
            }
        }

        private void OnActionClicked()
        {
            if (_activeActionHint == "Dismiss")
            {
                _dismissedAllComplete = true;
                _cardRt.gameObject.SetActive(false);
                return;
            }

            if (_root == null) return;
            _root.TriggerMentorActionHint(_activeActionHint);
        }

        private void OnClaimClicked()
        {
            if (_root == null || _root.Game == null || string.IsNullOrEmpty(_activeMissionId))
            {
                return;
            }

            CommandResult res = _root.Game.ClaimMentorMissionReward(new ClaimMentorMissionCommand(_activeMissionId));
            if (res.IsSuccess)
            {
                if (HoteliumAudioManager.Instance != null)
                {
                    HoteliumAudioManager.Instance.PlayCue("tier_unlock", 0.02f);
                }

                if (_root.SimulationHost != null)
                {
                    _root.SimulationHost.MarkDirty();
                }

                _root.RefreshAll();
            }
            else
            {
                if (HoteliumAudioManager.Instance != null)
                {
                    HoteliumAudioManager.Instance.PlayError();
                }

                _root.ShowToast(res.ErrorMessage ?? "Cannot claim reward yet.", ToastSeverity.Warning, 3.0f);
            }
        }

        private void SetCardBorder(Color color)
        {
            if (_cardBorderImage != null)
            {
                _cardBorderImage.color = color;
            }
        }

        private void ApplyTierStyle(MentorMissionTier tier)
        {
            switch (tier)
            {
                case MentorMissionTier.Gold:
                    SetTierBadge("GOLD", GoldBg, GoldFg);
                    break;
                case MentorMissionTier.Silver:
                    SetTierBadge("SILVER", SilverBg, SilverFg);
                    break;
                default:
                    SetTierBadge("BRONZE", BronzeBg, BronzeFg);
                    break;
            }
        }

        private void SetTierBadge(string text, Color bg, Color fg)
        {
            if (_tierBadgeBg != null) _tierBadgeBg.color = bg;
            if (_tierBadgeText != null)
            {
                _tierBadgeText.text = text;
                _tierBadgeText.color = fg;
            }
        }

        private static string GetActionButtonLabel(string hint)
        {
            switch (hint)
            {
                case "Build": return "Open Build [B]";
                case "Staff": return "Open Staff [F4]";
                case "Reviews": return "Open Reviews [F5]";
                case "InspectRoom": return "Select a Room";
                default: return string.Empty;
            }
        }
    }
}
