using System;
using System.Collections.Generic;
using System.Text;
using Hotelium.Application.Common;
using Hotelium.Application.Queries;
using Hotelium.Domain.Common;
using Hotelium.Presentation.Audio;
using UnityEngine;
using UnityEngine.UI;

namespace Hotelium.Presentation.UI
{
    public sealed class ResearchPanel : MonoBehaviour
    {
        private static readonly Color ColorArch = UiTheme.AccentPrimary;
        private static readonly Color ColorArchBg = UiTheme.BgPanelHeader;
        private static readonly Color ColorConcepts = UiTheme.AccentGold;
        private static readonly Color ColorConceptsBg = UiTheme.WarningBg;
        private static readonly Color ColorAmenities = UiTheme.Success;
        private static readonly Color ColorAmenitiesBg = UiTheme.SuccessBg;
        private static readonly Color ColorOps = UiTheme.Purple;
        private static readonly Color ColorOpsBg = UiTheme.PurpleBg;
        private static readonly Color ColorGlobal = UiTheme.Warning;
        private static readonly Color ColorGlobalBg = UiTheme.BgCardAlt;

        private HoteliumUiRoot _root;
        private Text _headerSummaryLabel;
        private RectTransform _activeCardContainer;
        private RectTransform _conceptGridContainer;
        private Button[] _filterButtons;
        private RectTransform _scrollContent;

        private ResearchCategory? _selectedFilter;
        private string _lastSig = string.Empty;

        private static readonly (string Label, ResearchCategory? Category)[] Filters =
        {
            ("All", null),
            ("Architecture", ResearchCategory.Architecture),
            ("Concepts", ResearchCategory.HotelConcepts),
            ("Amenities", ResearchCategory.Amenities),
            ("Operations", ResearchCategory.Operations),
            ("Global", ResearchCategory.GlobalExpansion)
        };

        public void Initialize(HoteliumUiRoot root, RectTransform parent)
        {
            _root = root;
            UiFactory.Stretch(parent);

            RectTransform col = UiFactory.CreateColumn("ResearchRoot", parent, 8f, new RectOffset(14, 14, 10, 12));
            UiFactory.Stretch(col);

            // Header summary row
            RectTransform headerCard = UiFactory.CreateCard(
                "SummaryCard",
                col,
                UiTheme.BgCard,
                UiTheme.BorderBrassDim,
                new RectOffset(12, 12, 8, 8),
                10f,
                horizontal: true,
                accentStripeColor: ColorArch);

            RectTransform iconRt = UiFactory.CreateRect("Icon", headerCard);
            UiFactory.AddIconImage(iconRt.gameObject, UiIcons.Blueprint, ColorArch, false);
            UiFactory.SetLayout(iconRt.gameObject, minWidth: 22f, minHeight: 22f, prefWidth: 22f, prefHeight: 22f);

            _headerSummaryLabel = UiFactory.CreateLabel(
                "HeaderSummary",
                headerCard,
                "0 / 0 Researched",
                UiTheme.FontSubtitle,
                UiTheme.TextPrimary,
                TextAnchor.MiddleLeft,
                FontStyle.Bold);
            UiFactory.SetLayout(_headerSummaryLabel.gameObject, flexWidth: 1f, prefHeight: 24f);
            if (col.childCount > 0)
            {
                UiFactory.SetLayout(col.GetChild(0).gameObject, minHeight: 42f, prefHeight: 42f, flexHeight: 0f);
            }

            // Active research progress card placeholder
            _activeCardContainer = UiFactory.CreateColumn("ActiveCardContainer", col, 0f);
            UiFactory.SetLayout(_activeCardContainer.gameObject, prefHeight: 68f);

            // Hotel Concept Switcher Row
            Text conceptHdr = UiFactory.CreateLabel(
                "ConceptHeader",
                col,
                "HOTEL CONCEPT",
                UiTheme.FontCaption,
                UiTheme.TextMuted,
                TextAnchor.MiddleLeft,
                FontStyle.Bold);
            UiFactory.SetLayout(conceptHdr.gameObject, prefHeight: 16f);

            _conceptGridContainer = UiFactory.CreateColumn("ConceptGrid", col, 5f);

            // Category Filter Chips
            RectTransform filterRow = UiFactory.CreateRow("FilterRow", col, 5f, TextAnchor.MiddleLeft);
            UiFactory.SetLayout(filterRow.gameObject, prefHeight: 28f);

            _filterButtons = new Button[Filters.Length];
            for (int i = 0; i < Filters.Length; i++)
            {
                int idx = i;
                ResearchCategory? cat = Filters[i].Category;
                _filterButtons[i] = UiFactory.CreateButton(
                    "Filter_" + Filters[i].Label,
                    filterRow,
                    Filters[i].Label,
                    UiTheme.BtnNeutral,
                    UiTheme.TextSecondary,
                    () =>
                    {
                        if (HoteliumAudioManager.Instance != null) HoteliumAudioManager.Instance.PlayUiClick();
                        _selectedFilter = cat;
                        UpdateFilterButtonStyles();
                        Refresh(_root.Game, force: true);
                    },
                    10,
                    0f,
                    26f,
                    UiTheme.BorderSubtle,
                    FontStyle.Bold);
                UiFactory.SetLayout(_filterButtons[i].gameObject, flexWidth: 1f, prefHeight: 26f);
            }

            UpdateFilterButtonStyles();

            // Scrollable Tech Tree Cards
            RectTransform scroll = UiFactory.CreateScrollView("TechScroll", col, out _scrollContent, out _, 7f);
            UiFactory.SetLayout(scroll.gameObject, flexHeight: 1f);
        }

        public void Refresh(IGameApplicationService game, bool force = false)
        {
            if (game == null || !game.HasActiveGame) return;

            ResearchViewDto view = game.GetResearchView();
            if (view == null) return;

            string sym = UiTheme.GetCurrencySymbol(game.GetKpiSummary().CurrencyCode);
            string sig = BuildSignature(view);

            if (!force && sig == _lastSig) return;
            _lastSig = sig;

            _headerSummaryLabel.text = view.CompletedCount + " / " + view.TotalCount + " Researched";

            RebuildActiveCard(view);
            RebuildConcepts(view, sym);
            RebuildNodes(view, sym);
        }

        private string BuildSignature(ResearchViewDto view)
        {
            var sb = new StringBuilder();
            sb.Append(view.CompletedCount).Append('/').Append(view.TotalCount)
                .Append('|').Append(view.ActiveNodeId ?? "")
                .Append('|').Append(view.ActiveProgressDays)
                .Append('|').Append(view.ActiveRequiredDays)
                .Append('|').Append((int)view.ActiveConcept)
                .Append('|').Append(_selectedFilter.HasValue ? ((int)_selectedFilter.Value).ToString() : "all");

            if (view.Concepts != null)
            {
                for (int i = 0; i < view.Concepts.Count; i++)
                {
                    HotelConceptDto c = view.Concepts[i];
                    sb.Append('|').Append((int)c.Concept).Append(c.IsUnlocked ? '1' : '0').Append(c.IsActive ? 'A' : '-');
                }
            }

            if (view.Nodes != null)
            {
                for (int i = 0; i < view.Nodes.Count; i++)
                {
                    ResearchNodeDto n = view.Nodes[i];
                    sb.Append(';').Append(n.Id)
                        .Append(n.IsCompleted ? 'C' : (n.IsInProgress ? 'P' : (n.PrerequisitesMet ? 'R' : 'L')))
                        .Append(n.CanAfford ? '$' : '-')
                        .Append(n.ProgressDays);
                }
            }

            return sb.ToString();
        }

        private void RebuildActiveCard(ResearchViewDto view)
        {
            UiFactory.ClearChildren(_activeCardContainer);

            bool hasActive = !string.IsNullOrEmpty(view.ActiveNodeId);
            if (!hasActive)
            {
                RectTransform idle = UiFactory.CreateCard(
                    "IdleCard",
                    _activeCardContainer,
                    UiTheme.BgCardAlt,
                    UiTheme.BorderSubtle,
                    new RectOffset(12, 12, 12, 12),
                    4f,
                    horizontal: true,
                    accentStripeColor: UiTheme.BorderBrassDim);

                Text prompt = UiFactory.CreateLabel(
                    "IdlePrompt",
                    idle,
                    "No active research — pick a project below!",
                    UiTheme.FontSmall,
                    UiTheme.TextSecondary,
                    TextAnchor.MiddleLeft,
                    FontStyle.Bold,
                    wrap: true);
                UiFactory.SetLayout(prompt.gameObject, flexWidth: 1f, prefHeight: 28f);
                return;
            }

            RectTransform card = UiFactory.CreateCard(
                "ActiveCard",
                _activeCardContainer,
                ColorArchBg,
                ColorArch,
                new RectOffset(12, 12, 8, 8),
                5f,
                horizontal: false,
                accentStripeColor: ColorArch);

            RectTransform topRow = UiFactory.CreateRow("Top", card, 8f);
            Text nameLbl = UiFactory.CreateLabel(
                "ActiveName",
                topRow,
                view.ActiveNodeName ?? view.ActiveNodeId,
                UiTheme.FontBody,
                UiTheme.TextPrimary,
                TextAnchor.MiddleLeft,
                FontStyle.Bold);
            UiFactory.SetLayout(nameLbl.gameObject, flexWidth: 1f, prefHeight: 20f);

            int req = Mathf.Max(1, view.ActiveRequiredDays);
            int prog = Mathf.Clamp(view.ActiveProgressDays, 0, req);
            UiFactory.CreateBadge("DayBadge", topRow, "Day " + prog + " / " + req, UiTheme.BgPanelDark, ColorArch, 9, 18f);

            UiFactory.CreateButton(
                "CancelResearch",
                topRow,
                "Cancel",
                UiTheme.DangerBg,
                UiTheme.Danger,
                OnCancelResearchClicked,
                10,
                64f,
                22f,
                UiTheme.Danger,
                FontStyle.Bold);

            UiFactory.CreateProgressBar("ActiveProgress", card, (float)prog / req, ColorArch, 7f);

            if (!string.IsNullOrEmpty(view.ActiveNodeDescription))
            {
                Text desc = UiFactory.CreateLabel(
                    "ActiveDesc",
                    card,
                    view.ActiveNodeDescription,
                    UiTheme.FontCaption,
                    UiTheme.TextSecondary,
                    TextAnchor.MiddleLeft,
                    FontStyle.Normal,
                    wrap: true);
                UiFactory.SetLayout(desc.gameObject, prefHeight: 18f);
            }
        }

        private void RebuildConcepts(ResearchViewDto view, string sym)
        {
            UiFactory.ClearChildren(_conceptGridContainer);

            IReadOnlyList<HotelConceptDto> concepts = view.Concepts;
            if (concepts == null || concepts.Count == 0) return;

            var nodeNameLookup = BuildNodeNameLookup(view.Nodes);
            const int perRow = 3;

            for (int r = 0; r < concepts.Count; r += perRow)
            {
                RectTransform row = UiFactory.CreateRow("ConceptRow_" + r, _conceptGridContainer, 5f, TextAnchor.MiddleLeft);
                int end = Mathf.Min(r + perRow, concepts.Count);

                for (int i = r; i < end; i++)
                {
                    HotelConceptDto c = concepts[i];
                    Color bg = c.IsActive ? ColorConceptsBg : (c.IsUnlocked ? UiTheme.BgCard : UiTheme.BgCardAlt);
                    Color border = c.IsActive ? ColorConcepts : (c.IsUnlocked ? UiTheme.BorderBrassDim : UiTheme.BorderSubtle);
                    Color stripe = c.IsActive ? ColorConcepts : (c.IsUnlocked ? ColorAmenities : UiTheme.BorderSubtle);

                    RectTransform card = UiFactory.CreateCard(
                        "Concept_" + c.Concept,
                        row,
                        bg,
                        border,
                        new RectOffset(8, 8, 6, 6),
                        3f,
                        horizontal: false,
                        accentStripeColor: stripe);
                    RectTransform cardRoot = UiFactory.GetCardRoot(card);
                    UiFactory.SetLayout(cardRoot.gameObject, flexWidth: 1f, minHeight: 58f);

                    RectTransform hdr = UiFactory.CreateRow("Hdr", card, 4f);
                    Text title = UiFactory.CreateLabel(
                        "Name",
                        hdr,
                        c.DisplayName,
                        10,
                        c.IsUnlocked ? UiTheme.TextPrimary : UiTheme.TextMuted,
                        TextAnchor.MiddleLeft,
                        FontStyle.Bold);
                    UiFactory.SetLayout(title.gameObject, flexWidth: 1f, prefHeight: 16f);

                    string stats = "Dem x" + c.DemandMultiplier.ToString("0.00") + "  ADR x" + c.AdrMultiplier.ToString("0.00");
                    Text statsLbl = UiFactory.CreateLabel("Stats", card, stats, 9, UiTheme.TextSecondary, TextAnchor.MiddleLeft);
                    UiFactory.SetLayout(statsLbl.gameObject, prefHeight: 13f);

                    if (c.IsActive)
                    {
                        UiFactory.CreateBadge("ActiveBadge", card, "ACTIVE", ColorConcepts, UiTheme.BgPanelDark, 9, 19f, UiIcons.Check);
                    }
                    else if (c.IsUnlocked)
                    {
                        HotelConceptType captured = c.Concept;
                        UiFactory.CreateButton(
                            "SwitchBtn",
                            card,
                            "Switch (" + sym + "2,500)",
                            UiTheme.BtnNeutral,
                            UiTheme.TextPrimary,
                            () => OnSwitchConceptClicked(captured),
                            9,
                            0f,
                            20f,
                            ColorConcepts,
                            FontStyle.Bold);
                    }
                    else
                    {
                        UiFactory.CreateBadge("LockedBadge", card, "[Locked]", UiTheme.BgInput, UiTheme.TextMuted, 9, 19f);
                        string reqName = ResolveNodeName(c.RequiredResearchId, nodeNameLookup);
                        UiTooltipTrigger.Attach(cardRoot.gameObject, c.DisplayName, "Requires Research: " + reqName + "\n" + c.Summary);
                    }

                    if (c.IsUnlocked)
                    {
                        UiTooltipTrigger.Attach(cardRoot.gameObject, c.DisplayName, c.Summary);
                    }
                }
            }
        }

        private void RebuildNodes(ResearchViewDto view, string sym)
        {
            UiFactory.ClearChildren(_scrollContent);

            IReadOnlyList<ResearchNodeDto> nodes = view.Nodes;
            if (nodes == null || nodes.Count == 0) return;

            var nodeById = new Dictionary<string, ResearchNodeDto>(StringComparer.OrdinalIgnoreCase);
            for (int i = 0; i < nodes.Count; i++)
            {
                nodeById[nodes[i].Id] = nodes[i];
            }

            bool anotherActive = !string.IsNullOrEmpty(view.ActiveNodeId);
            int shown = 0;

            for (int i = 0; i < nodes.Count; i++)
            {
                ResearchNodeDto node = nodes[i];
                if (_selectedFilter.HasValue && node.Category != _selectedFilter.Value) continue;
                shown++;

                GetCategoryVisuals(node.Category, out Color catColor, out Color catBg, out string catLabel);

                Color cardBg = node.IsInProgress ? catBg : (node.IsCompleted ? UiTheme.SuccessBg : UiTheme.BgCard);
                Color border = node.IsInProgress ? catColor : (node.IsCompleted ? UiTheme.Success : (node.PrerequisitesMet ? UiTheme.BorderBrassDim : UiTheme.BorderSubtle));

                RectTransform card = UiFactory.CreateCard(
                    "Node_" + node.Id,
                    _scrollContent,
                    cardBg,
                    border,
                    new RectOffset(10, 10, 8, 8),
                    5f,
                    horizontal: false,
                    accentStripeColor: catColor);

                // Top row: Title, Category chip, Cost, Duration
                RectTransform topRow = UiFactory.CreateRow("Top", card, 6f);
                Text title = UiFactory.CreateLabel(
                    "Title",
                    topRow,
                    node.Name,
                    13,
                    (node.IsCompleted || node.PrerequisitesMet) ? UiTheme.TextPrimary : UiTheme.TextMuted,
                    TextAnchor.MiddleLeft,
                    FontStyle.Bold);
                UiFactory.SetLayout(title.gameObject, flexWidth: 1f, prefHeight: 20f);

                UiFactory.CreateBadge("CatBadge", topRow, catLabel, catBg, catColor, 9, 17f);
                UiFactory.CreateBadge("CostBadge", topRow, UiTheme.FormatMoney(node.Cost, sym), UiTheme.BgPanelDark, node.CanAfford || node.IsCompleted ? UiTheme.TextPrimary : UiTheme.Danger, 9, 17f);
                UiFactory.CreateBadge("DurBadge", topRow, node.DaysRequired + "d", UiTheme.BgPanelDark, UiTheme.TextSecondary, 9, 17f);

                // Unlock summary & description
                Text unlockLbl = UiFactory.CreateLabel(
                    "Unlock",
                    card,
                    node.UnlockSummary,
                    UiTheme.FontCaption,
                    node.IsCompleted ? UiTheme.Success : catColor,
                    TextAnchor.MiddleLeft,
                    FontStyle.Bold,
                    wrap: true);
                UiFactory.SetLayout(unlockLbl.gameObject, prefHeight: 16f);

                Text descLbl = UiFactory.CreateLabel(
                    "Desc",
                    card,
                    node.Description,
                    UiTheme.FontCaption,
                    UiTheme.TextSecondary,
                    TextAnchor.UpperLeft,
                    FontStyle.Normal,
                    wrap: true);
                UiFactory.SetLayout(descLbl.gameObject, minHeight: 16f);

                // Bottom row: Prerequisite tags + Action button
                RectTransform bottomRow = UiFactory.CreateRow("Bottom", card, 5f, TextAnchor.MiddleLeft);

                RectTransform prereqRow = UiFactory.CreateRow("Prereqs", bottomRow, 4f, TextAnchor.MiddleLeft);
                UiFactory.SetLayout(prereqRow.gameObject, flexWidth: 1f, prefHeight: 22f);

                if (node.PrerequisiteIds != null && node.PrerequisiteIds.Count > 0)
                {
                    for (int p = 0; p < node.PrerequisiteIds.Count; p++)
                    {
                        string pid = node.PrerequisiteIds[p];
                        bool met = nodeById.TryGetValue(pid, out ResearchNodeDto pNode) && pNode.IsCompleted;
                        string pName = pNode != null ? pNode.Name : pid;
                        Color pBg = met ? UiTheme.SuccessBg : UiTheme.DangerBg;
                        Color pTxt = met ? UiTheme.Success : UiTheme.Danger;
                        UiFactory.CreateBadge("Pre_" + pid, prereqRow, (met ? "OK: " : "Req: ") + pName, pBg, pTxt, 8, 17f);
                    }
                }
                else
                {
                    UiFactory.CreateBadge("NoPre", prereqRow, "No prerequisites", UiTheme.BgInput, UiTheme.TextMuted, 8, 17f);
                }

                // Action Button
                if (node.IsCompleted)
                {
                    Button doneBtn = UiFactory.CreateButton("ActionBtn", bottomRow, "Researched", UiTheme.SuccessBg, UiTheme.Success, () => { }, 10, 114f, 26f, UiTheme.Success, FontStyle.Bold);
                    doneBtn.interactable = false;
                }
                else if (node.IsInProgress)
                {
                    int req = Mathf.Max(1, node.DaysRequired);
                    Button progBtn = UiFactory.CreateButton("ActionBtn", bottomRow, "In Progress " + node.ProgressDays + "/" + req, catBg, catColor, () => { }, 10, 128f, 26f, catColor, FontStyle.Bold);
                    progBtn.interactable = false;
                }
                else if (!node.PrerequisitesMet)
                {
                    Button lockBtn = UiFactory.CreateButton("ActionBtn", bottomRow, "Locked", UiTheme.BtnDisabled, UiTheme.TextDisabled, () => { }, 10, 114f, 26f, UiTheme.BorderSubtle, FontStyle.Bold);
                    lockBtn.interactable = false;
                }
                else if (anotherActive)
                {
                    Button busyBtn = UiFactory.CreateButton("ActionBtn", bottomRow, "Lab Busy", UiTheme.BtnDisabled, UiTheme.TextDisabled, () => { }, 10, 114f, 26f, UiTheme.BorderSubtle, FontStyle.Bold);
                    busyBtn.interactable = false;
                }
                else if (!node.CanAfford)
                {
                    string capturedId = node.Id;
                    Button btn = UiFactory.CreateButton("ActionBtn", bottomRow, "Start Research", UiTheme.BtnDisabled, UiTheme.Danger, () => OnStartResearchClicked(capturedId), 10, 114f, 26f, UiTheme.Danger, FontStyle.Bold);
                    UiTooltipTrigger.Attach(btn.gameObject, "Insufficient Funds", "Costs " + UiTheme.FormatMoney(node.Cost, sym));
                }
                else
                {
                    string capturedId = node.Id;
                    UiFactory.CreateButton("ActionBtn", bottomRow, "Start Research", catBg, UiTheme.TextPrimary, () => OnStartResearchClicked(capturedId), 10, 114f, 26f, catColor, FontStyle.Bold);
                }
            }

            if (shown == 0)
            {
                Text empty = UiFactory.CreateLabel("Empty", _scrollContent, "No research nodes in this category.", UiTheme.FontSmall, UiTheme.TextMuted, TextAnchor.MiddleCenter);
                UiFactory.SetLayout(empty.gameObject, prefHeight: 60f);
            }
        }

        private void UpdateFilterButtonStyles()
        {
            if (_filterButtons == null) return;
            for (int i = 0; i < _filterButtons.Length && i < Filters.Length; i++)
            {
                bool active = Filters[i].Category == _selectedFilter;
                UiFactory.SetButtonStyle(
                    _filterButtons[i],
                    active ? ColorArchBg : UiTheme.BtnNeutral,
                    active ? ColorArch : UiTheme.TextSecondary,
                    active ? ColorArch : UiTheme.BorderSubtle);
            }
        }

        private void OnStartResearchClicked(string nodeId)
        {
            IGameApplicationService game = _root.Game;
            if (game == null || !game.HasActiveGame) return;

            CommandResult res = game.StartResearch(nodeId);
            if (!res.IsSuccess)
            {
                if (HoteliumAudioManager.Instance != null) HoteliumAudioManager.Instance.PlayError();
                _root.ShowToast(res.ErrorMessage, ToastSeverity.Error);
            }
            else
            {
                if (HoteliumAudioManager.Instance != null) HoteliumAudioManager.Instance.PlayUiClick();
                _root.ShowToast("Research started!", ToastSeverity.Success);
                _root.NotifyStateChanged();
            }
        }

        private void OnCancelResearchClicked()
        {
            IGameApplicationService game = _root.Game;
            if (game == null || !game.HasActiveGame) return;

            CommandResult res = game.CancelResearch();
            if (!res.IsSuccess)
            {
                if (HoteliumAudioManager.Instance != null) HoteliumAudioManager.Instance.PlayError();
                _root.ShowToast(res.ErrorMessage, ToastSeverity.Error);
            }
            else
            {
                if (HoteliumAudioManager.Instance != null) HoteliumAudioManager.Instance.PlayUndoTick();
                _root.ShowToast("Research cancelled.", ToastSeverity.Info);
                _root.NotifyStateChanged();
            }
        }

        private void OnSwitchConceptClicked(HotelConceptType concept)
        {
            IGameApplicationService game = _root.Game;
            if (game == null || !game.HasActiveGame) return;

            CommandResult res = game.SetHotelConcept(concept);
            if (!res.IsSuccess)
            {
                if (HoteliumAudioManager.Instance != null) HoteliumAudioManager.Instance.PlayError();
                _root.ShowToast(res.ErrorMessage, ToastSeverity.Error);
            }
            else
            {
                if (HoteliumAudioManager.Instance != null) HoteliumAudioManager.Instance.PlayUiClick();
                _root.ShowToast("Hotel concept switched to " + concept + ".", ToastSeverity.Success);
                _root.NotifyStateChanged();
            }
        }

        private static Dictionary<string, string> BuildNodeNameLookup(IReadOnlyList<ResearchNodeDto> nodes)
        {
            var dict = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            if (nodes != null)
            {
                for (int i = 0; i < nodes.Count; i++)
                {
                    dict[nodes[i].Id] = nodes[i].Name;
                }
            }
            return dict;
        }

        private static string ResolveNodeName(string id, Dictionary<string, string> lookup)
        {
            if (string.IsNullOrEmpty(id)) return "None";
            return lookup.TryGetValue(id, out string name) ? name : id;
        }

        private static void GetCategoryVisuals(ResearchCategory cat, out Color accent, out Color bg, out string label)
        {
            switch (cat)
            {
                case ResearchCategory.Architecture:
                    accent = ColorArch;
                    bg = ColorArchBg;
                    label = "ARCH";
                    break;
                case ResearchCategory.HotelConcepts:
                    accent = ColorConcepts;
                    bg = ColorConceptsBg;
                    label = "CONCEPT";
                    break;
                case ResearchCategory.Amenities:
                    accent = ColorAmenities;
                    bg = ColorAmenitiesBg;
                    label = "AMENITY";
                    break;
                case ResearchCategory.Operations:
                    accent = ColorOps;
                    bg = ColorOpsBg;
                    label = "OPS";
                    break;
                case ResearchCategory.GlobalExpansion:
                    accent = ColorGlobal;
                    bg = ColorGlobalBg;
                    label = "GLOBAL";
                    break;
                default:
                    accent = UiTheme.Info;
                    bg = UiTheme.InfoBg;
                    label = cat.ToString().ToUpperInvariant();
                    break;
            }
        }
    }
}
