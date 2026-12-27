using System.Collections.Generic;
using Hotelium.Application.Common;
using Hotelium.Application.Queries;
using Hotelium.Presentation.Audio;
using UnityEngine;
using UnityEngine.UI;

namespace Hotelium.Presentation.UI
{
    public sealed class ExecutiveDecisionModal : MonoBehaviour
    {
        private static readonly Color32 DecisionGold = new Color32(234, 179, 8, 255);
        private static readonly Color32 DecisionGoldBg = new Color32(66, 52, 14, 235);

        private HoteliumUiRoot _root;
        private GameObject _backdropGo;
        private Text _queueBadgeText;
        private Text _titleText;
        private Text _categoryBadgeText;
        private Text _expiryBadgeText;
        private Text _descriptionText;
        private RectTransform _optionsContainer;

        private string _currentDecisionId;

        public bool IsOpen { get { return _backdropGo != null && _backdropGo.activeSelf; } }

        public void Initialize(HoteliumUiRoot root, RectTransform parent)
        {
            _root = root;

            RectTransform backdrop = UiFactory.CreateModalBackdrop("ExecutiveDecisionBackdrop", parent);
            _backdropGo = backdrop.gameObject;

            RectTransform modal = UiFactory.CreatePanel("ExecutiveDecisionModal", backdrop, UiTheme.BgPanelSolid, DecisionGold, 1.5f, true, 12, true);
            modal.anchorMin = new Vector2(0.5f, 0.5f);
            modal.anchorMax = new Vector2(0.5f, 0.5f);
            modal.pivot = new Vector2(0.5f, 0.5f);
            modal.sizeDelta = new Vector2(620f, 440f);

            RectTransform fill = UiFactory.GetPanelFill(modal);
            RectTransform col = UiFactory.CreateColumn("Layout", fill, 12f, new RectOffset(20, 20, 16, 18));
            UiFactory.Stretch(col);

            // Header row
            RectTransform header = UiFactory.CreateRow("Header", col, 8f);
            RectTransform hIcon = UiFactory.CreateRect("Icon", header);
            UiFactory.AddIconImage(hIcon.gameObject, UiIcons.AlertBell, DecisionGold, false);
            UiFactory.SetLayout(hIcon.gameObject, minWidth: 20f, minHeight: 20f, prefWidth: 20f, prefHeight: 20f);

            Text headerTitle = UiFactory.CreateLabel("HeaderTitle", header, "EXECUTIVE DECISION", UiTheme.FontTitle, UiTheme.TextPrimary, TextAnchor.MiddleLeft, FontStyle.Bold);
            UiFactory.SetLayout(headerTitle.gameObject, flexWidth: 1f, prefHeight: 28f);

            RectTransform qBadge = UiFactory.CreateBadge("QueueBadge", header, "1 pending", DecisionGoldBg, DecisionGold, 9, 20f);
            _queueBadgeText = qBadge.GetComponentInChildren<Text>();

            UiFactory.CreateDivider(col, UiTheme.BorderSubtle);

            // Meta badges row
            RectTransform metaRow = UiFactory.CreateRow("MetaRow", col, 8f);
            RectTransform catBadge = UiFactory.CreateBadge("CatBadge", metaRow, "STRATEGY", UiTheme.InfoBg, UiTheme.Info, 9, 20f);
            _categoryBadgeText = catBadge.GetComponentInChildren<Text>();

            RectTransform expBadge = UiFactory.CreateBadge("ExpBadge", metaRow, "Expires in 3d", UiTheme.DangerBg, UiTheme.Warning, 9, 20f);
            _expiryBadgeText = expBadge.GetComponentInChildren<Text>();

            // Title & Narrative
            _titleText = UiFactory.CreateLabel("DecisionTitle", col, "Decision Title", 17, UiTheme.TextPrimary, TextAnchor.MiddleLeft, FontStyle.Bold, wrap: true);
            UiFactory.SetLayout(_titleText.gameObject, minHeight: 26f);

            RectTransform descCard = UiFactory.CreateCard("DescCard", col, UiTheme.BgCardAlt, UiTheme.BorderCard, new RectOffset(12, 12, 10, 10), 4f, horizontal: false, accentStripeColor: DecisionGold);
            _descriptionText = UiFactory.CreateLabel("Desc", descCard, string.Empty, UiTheme.FontBody, UiTheme.TextSecondary, TextAnchor.UpperLeft, FontStyle.Normal, wrap: true);
            UiFactory.SetLayout(_descriptionText.gameObject, minHeight: 62f);

            // Options list
            _optionsContainer = UiFactory.CreateColumn("Options", col, 8f);
            UiFactory.SetLayout(_optionsContainer.gameObject, flexHeight: 1f);

            // Footer
            RectTransform footer = UiFactory.CreateRow("Footer", col, 8f, TextAnchor.MiddleRight);
            UiFactory.CreateButton("DecideLaterBtn", footer, "Decide Later", UiTheme.BtnNeutral, UiTheme.TextSecondary, Close, 11, 120f, 32f, UiTheme.BorderSubtle, FontStyle.Bold);

            _backdropGo.SetActive(false);
        }

        public void Open()
        {
            if (_backdropGo == null) return;
            _backdropGo.SetActive(true);
            _backdropGo.transform.SetAsLastSibling();
            RenderNextDecision();
        }

        public void Close()
        {
            if (_backdropGo != null && _backdropGo.activeSelf)
            {
                _backdropGo.SetActive(false);
            }
        }

        private void RenderNextDecision()
        {
            IGameApplicationService game = _root.Game;
            if (game == null || !game.HasActiveGame)
            {
                Close();
                return;
            }

            IReadOnlyList<ExecutiveDecisionDto> decisions = game.GetExecutiveDecisionsView();
            if (decisions == null || decisions.Count == 0)
            {
                Close();
                return;
            }

            ExecutiveDecisionDto d = decisions[0];
            _currentDecisionId = d.Id;

            if (_queueBadgeText != null)
            {
                _queueBadgeText.text = decisions.Count == 1 ? "1 pending" : "1 of " + decisions.Count;
            }

            _categoryBadgeText.text = string.IsNullOrEmpty(d.CategoryTag) ? "EXECUTIVE" : d.CategoryTag.ToUpperInvariant();
            _expiryBadgeText.text = "Expires in " + d.DaysRemaining + "d";
            _titleText.text = d.Title;
            _descriptionText.text = d.Description;

            UiFactory.ClearChildren(_optionsContainer);
            if (d.Options == null) return;

            for (int i = 0; i < d.Options.Count; i++)
            {
                ExecutiveDecisionOptionDto opt = d.Options[i];
                bool affordable = opt.CanAfford;
                int optIdx = opt.OptionIndex;

                RectTransform card = UiFactory.CreateCard(
                    "Opt_" + i,
                    _optionsContainer,
                    affordable ? UiTheme.BgCard : UiTheme.BtnDisabled,
                    affordable ? UiTheme.BorderAccent : UiTheme.BorderSubtle,
                    new RectOffset(12, 12, 9, 9),
                    3f,
                    horizontal: false,
                    accentStripeColor: affordable ? DecisionGold : UiTheme.BorderSubtle);
                RectTransform cardRoot = UiFactory.GetCardRoot(card);

                Text lbl = UiFactory.CreateLabel("Label", card, opt.Label, 13, affordable ? UiTheme.TextPrimary : UiTheme.TextDisabled, TextAnchor.MiddleLeft, FontStyle.Bold, wrap: true);
                UiFactory.SetLayout(lbl.gameObject, prefHeight: 20f);

                string eff = opt.EffectSummary;
                if (!affordable) eff += "  (Cannot afford)";
                Text effLbl = UiFactory.CreateLabel("Effect", card, eff, UiTheme.FontCaption, affordable ? UiTheme.Info : UiTheme.Danger, TextAnchor.MiddleLeft, FontStyle.Normal, wrap: true);
                UiFactory.SetLayout(effLbl.gameObject, minHeight: 16f);

                Button btn = cardRoot.gameObject.AddComponent<Button>();
                Image targetImg = cardRoot.GetComponent<Image>();
                if (targetImg != null) btn.targetGraphic = targetImg;
                btn.interactable = affordable;
                btn.colors = new ColorBlock
                {
                    normalColor = Color.white,
                    highlightedColor = new Color(1.12f, 1.12f, 1.12f, 1f),
                    pressedColor = new Color(0.9f, 0.9f, 0.9f, 1f),
                    selectedColor = Color.white,
                    disabledColor = new Color(0.65f, 0.65f, 0.65f, 0.8f),
                    colorMultiplier = 1f,
                    fadeDuration = 0.06f
                };
                btn.onClick.AddListener(() => OnOptionClicked(optIdx));
            }
        }

        private void OnOptionClicked(int optionIndex)
        {
            IGameApplicationService game = _root.Game;
            if (game == null || !game.HasActiveGame || string.IsNullOrEmpty(_currentDecisionId)) return;

            CommandResult res = game.ResolveExecutiveDecision(_currentDecisionId, optionIndex);
            if (!res.IsSuccess)
            {
                if (HoteliumAudioManager.Instance != null) HoteliumAudioManager.Instance.PlayError();
                _root.ShowToast(res.ErrorMessage, ToastSeverity.Error);
                return;
            }

            if (HoteliumAudioManager.Instance != null) HoteliumAudioManager.Instance.PlayUiClick();
            _root.ShowToast("Decision enacted.", ToastSeverity.Success);
            _root.NotifyStateChanged();

            IReadOnlyList<ExecutiveDecisionDto> remaining = game.GetExecutiveDecisionsView();
            if (remaining != null && remaining.Count > 0)
            {
                RenderNextDecision();
            }
            else
            {
                Close();
            }
        }
    }
}
