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
    /// Sleek collapsible right-side operations rail (256px wide):
    /// 1) Guided starter objectives (auto-collapses once complete)
    /// 2) Live active staff tasks (click any task to focus the camera)
    /// 3) Compact 24h Shift Coverage bar (REC / HK / MNT)
    /// </summary>
    public sealed class LiveSidebarView : MonoBehaviour
    {
        private HoteliumUiRoot _root;
        private RectTransform _panelRt;
        private Button _collapsedToggleBtn;
        private GameObject _objectivesBody;
        private Button _objectivesToggleBtn;
        private RectTransform _objectivesContainer;
        private RectTransform _tasksContainer;
        private Text _tasksHeaderCount;
        private ShiftCoverageView _coverageView;

        private bool _isExpanded = false;
        private bool _suppressedByDrawer;
        private bool _objectivesExpanded = true;
        private bool _autoCollapsedObjectives;
        private string _lastObjSig = string.Empty;
        private string _lastTasksSig = string.Empty;

        public event Action OnLayoutChanged;

        public bool IsExpanded { get { return _isExpanded; } }
        public float OccupiedRightWidth
        {
            get { return (!_suppressedByDrawer && _isExpanded) ? UiTheme.LiveSidebarWidth : 0f; }
        }

        public void Initialize(HoteliumUiRoot root, RectTransform parent)
        {
            _root = root;

            _panelRt = UiFactory.CreatePanel("LiveSidebar", parent, UiTheme.BgPanelDark, UiTheme.BorderBrassDim, 2f, true, 5, true);
            _panelRt.anchorMin = new Vector2(1f, 0f);
            _panelRt.anchorMax = new Vector2(1f, 1f);
            _panelRt.pivot = new Vector2(1f, 0.5f);
            _panelRt.offsetMin = new Vector2(-(UiTheme.LiveSidebarWidth + 12f), 68f);
            _panelRt.offsetMax = new Vector2(-12f, -104f);

            RectTransform fill = UiFactory.GetPanelFill(_panelRt);
            RectTransform col = UiFactory.CreateColumn("Layout", fill, 8f, new RectOffset(10, 10, 10, 10));
            UiFactory.Stretch(col);

            // Sleek compact header
            RectTransform header = UiFactory.CreateRow("Header", col, 6f);
            RectTransform dot = UiFactory.CreateRect("Dot", header);
            UiFactory.AddIconImage(dot.gameObject, UiSprites.Circle, UiTheme.Success, false);
            UiFactory.SetLayout(dot.gameObject, minWidth: 7f, minHeight: 7f, prefWidth: 7f, prefHeight: 7f);

            Text title = UiFactory.CreateLabel("Title", header, "LIVE OPS", 11, UiTheme.TextPrimary, TextAnchor.MiddleLeft, FontStyle.Bold);
            UiFactory.SetLayout(title.gameObject, flexWidth: 1f, prefHeight: 20f);
            UiFactory.CreateButton("CollapseBtn", header, "\u203A", UiTheme.BtnNeutral, UiTheme.TextSecondary, () => SetExpanded(false), 12, 24f, 22f, UiTheme.BorderBrassDim);

            UiFactory.CreateDivider(col, UiTheme.BorderSubtle);

            // Section 1: Starter Objectives
            RectTransform objHdr = UiFactory.CreateRow("ObjHdr", col, 6f);
            Text objTitle = UiFactory.CreateLabel("ObjTitle", objHdr, "OBJECTIVES", UiTheme.FontKpiLabel, UiTheme.TextMuted, TextAnchor.MiddleLeft, FontStyle.Bold);
            UiFactory.SetLayout(objTitle.gameObject, flexWidth: 1f, prefHeight: 18f);
            _objectivesToggleBtn = UiFactory.CreateButton("ObjToggle", objHdr, "Hide", UiTheme.BtnNeutral, UiTheme.TextSecondary, ToggleObjectives, 10, 44f, 20f, Color.clear);

            _objectivesContainer = UiFactory.CreateColumn("ObjectivesList", col, 5f);
            _objectivesBody = _objectivesContainer.gameObject;

            UiFactory.CreateDivider(col, UiTheme.BorderSubtle);

            // Section 2: Active Tasks
            RectTransform taskHdr = UiFactory.CreateRow("TaskHdr", col, 6f);
            Text taskTitle = UiFactory.CreateLabel("TaskTitle", taskHdr, "ACTIVE TASKS", UiTheme.FontKpiLabel, UiTheme.TextMuted, TextAnchor.MiddleLeft, FontStyle.Bold);
            UiFactory.SetLayout(taskTitle.gameObject, flexWidth: 1f, prefHeight: 18f);
            _tasksHeaderCount = UiFactory.CreateLabel("Count", taskHdr, "0", 10, UiTheme.AccentGold, TextAnchor.MiddleRight, FontStyle.Bold);
            UiFactory.SetLayout(_tasksHeaderCount.gameObject, minWidth: 24f, prefWidth: 28f, prefHeight: 18f);

            RectTransform taskScroll = UiFactory.CreateScrollView("TasksScroll", col, out _tasksContainer, out _, 5f, new RectOffset(0, 2, 0, 2), true);
            UiFactory.SetLayout(taskScroll.gameObject, flexHeight: 1f, minHeight: 120f);

            UiFactory.CreateDivider(col, UiTheme.BorderSubtle);

            // Section 3: Compact 24h Shift Coverage Bar
            Text covTitle = UiFactory.CreateLabel("CovTitle", col, "24H SHIFT COVERAGE", UiTheme.FontKpiLabel, UiTheme.TextMuted, TextAnchor.MiddleLeft, FontStyle.Bold);
            UiFactory.SetLayout(covTitle.gameObject, prefHeight: 14f);
            _coverageView = UiTheme.BuildShiftCoverageStrip("ShiftCoverage", col, 30f, 9f);

            // Sleek vertical brass-trimmed edge tab when collapsed
            _collapsedToggleBtn = UiFactory.CreateButton(
                "LiveSidebarRestore",
                parent,
                "T\nA\nS\nK\nS",
                UiTheme.BgPanelSolid,
                UiTheme.AccentGold,
                () => SetExpanded(true),
                10,
                30f,
                88f,
                UiTheme.BorderBrass);
            Text chipLabel = _collapsedToggleBtn.GetComponentInChildren<Text>();
            if (chipLabel != null)
            {
                chipLabel.lineSpacing = 0.92f;
                chipLabel.verticalOverflow = VerticalWrapMode.Overflow;
                UiFactory.Stretch(chipLabel.rectTransform, 1f, 2f, 1f, 2f);
            }

            RectTransform chipRt = _collapsedToggleBtn.GetComponent<RectTransform>();
            chipRt.anchorMin = new Vector2(1f, 1f);
            chipRt.anchorMax = new Vector2(1f, 1f);
            chipRt.pivot = new Vector2(1f, 1f);
            chipRt.sizeDelta = new Vector2(30f, 88f);
            chipRt.anchoredPosition = new Vector2(0f, -148f);

            ApplyVisibility();
        }

        public void SetSuppressedByDrawer(bool suppressed)
        {
            if (_suppressedByDrawer == suppressed) return;
            _suppressedByDrawer = suppressed;
            ApplyVisibility();
        }

        public void SetOverdraftVisible(bool overdraftVisible)
        {
            float topOffset = 104f + (overdraftVisible ? (UiTheme.OverdraftBannerHeight + 6f) : 0f);
            if (_panelRt != null)
            {
                _panelRt.offsetMax = new Vector2(-12f, -topOffset);
            }

            if (_collapsedToggleBtn != null)
            {
                RectTransform chipRt = _collapsedToggleBtn.GetComponent<RectTransform>();
                chipRt.anchoredPosition = new Vector2(0f, -148f);
            }
        }

        public void SetExpanded(bool expanded)
        {
            if (_isExpanded == expanded) return;
            _isExpanded = expanded;
            ApplyVisibility();
            Action handler = OnLayoutChanged;
            if (handler != null) handler();
        }

        private void ApplyVisibility()
        {
            if (_panelRt != null)
            {
                _panelRt.gameObject.SetActive(!_suppressedByDrawer && _isExpanded);
            }

            if (_collapsedToggleBtn != null)
            {
                _collapsedToggleBtn.gameObject.SetActive(!_suppressedByDrawer && !_isExpanded);
            }
        }

        private void ToggleObjectives()
        {
            _objectivesExpanded = !_objectivesExpanded;
            _objectivesBody.SetActive(_objectivesExpanded);
            UiFactory.SetButtonText(_objectivesToggleBtn, _objectivesExpanded ? "Hide" : "Show");
        }

        public void Refresh(IGameApplicationService game, bool force = false)
        {
            if (game == null || !game.HasActiveGame)
            {
                _autoCollapsedObjectives = false;
                return;
            }

            KpiSummaryDto kpi = game.GetKpiSummary();
            IReadOnlyList<ObjectiveStatusDto> objectives = game.GetStarterObjectives();
            IReadOnlyList<ActiveTaskViewDto> tasks = game.GetActiveTasksView();
            IReadOnlyList<AgentProxyDto> agents = game.GetAgentsView();

            if (_coverageView != null)
            {
                _coverageView.Update(agents, kpi.MinuteOfDay);
            }

            RebuildObjectivesIfChanged(objectives, force);
            RebuildTasksIfChanged(tasks, force);
        }

        private void RebuildObjectivesIfChanged(IReadOnlyList<ObjectiveStatusDto> objectives, bool force)
        {
            int count = objectives != null ? objectives.Count : 0;
            bool allDone = count > 0;
            var sb = new System.Text.StringBuilder();
            for (int i = 0; i < count; i++)
            {
                ObjectiveStatusDto o = objectives[i];
                if (!o.IsCompleted) allDone = false;
                sb.Append(o.Id).Append(o.IsCompleted ? '1' : '0').Append(Mathf.RoundToInt(o.Progress01 * 100f)).Append(';');
            }

            if (allDone && !_autoCollapsedObjectives)
            {
                _autoCollapsedObjectives = true;
                _objectivesExpanded = false;
                _objectivesBody.SetActive(false);
                UiFactory.SetButtonText(_objectivesToggleBtn, "Done");
            }
            else if (!allDone && _autoCollapsedObjectives)
            {
                _autoCollapsedObjectives = false;
                _objectivesExpanded = true;
                _objectivesBody.SetActive(true);
                UiFactory.SetButtonText(_objectivesToggleBtn, "Hide");
            }

            string sig = sb.ToString();
            if (!force && sig == _lastObjSig) return;
            _lastObjSig = sig;

            UiFactory.ClearChildren(_objectivesContainer);
            if (count == 0)
            {
                Text empty = UiFactory.CreateLabel("Empty", _objectivesContainer, "No active objectives.", UiTheme.FontCaption, UiTheme.TextMuted);
                UiFactory.SetLayout(empty.gameObject, prefHeight: 16f);
                return;
            }

            for (int i = 0; i < count; i++)
            {
                ObjectiveStatusDto o = objectives[i];
                Color border = o.IsCompleted ? UiTheme.Success : UiTheme.BorderCard;
                RectTransform card = UiFactory.CreateCard("Obj_" + i, _objectivesContainer, o.IsCompleted ? UiTheme.SuccessBg : UiTheme.BgCard, border, new RectOffset(8, 8, 6, 6), 4f);

                RectTransform top = UiFactory.CreateRow("Top", card, 4f);
                Text name = UiFactory.CreateLabel("Name", top, o.Title, 11, o.IsCompleted ? UiTheme.Success : UiTheme.TextPrimary, TextAnchor.MiddleLeft, FontStyle.Bold);
                UiFactory.SetLayout(name.gameObject, flexWidth: 1f, prefHeight: 14f);

                if (o.IsCompleted)
                {
                    UiFactory.CreateBadge("Done", top, "DONE", UiTheme.SuccessBtn, UiTheme.TextPrimary, 8, 13f);
                }
                else
                {
                    Text val = UiFactory.CreateLabel("Val", top, o.CurrentValue.ToString("0") + "/" + o.TargetValue.ToString("0"), 9, UiTheme.TextMuted, TextAnchor.MiddleRight);
                    UiFactory.SetLayout(val.gameObject, minWidth: 34f, prefWidth: 40f, prefHeight: 14f);
                }

                UiFactory.CreateProgressBar("Bar", card, o.IsCompleted ? 1f : o.Progress01, o.IsCompleted ? UiTheme.Success : UiTheme.AccentPrimary, 5f);
            }
        }

        private void RebuildTasksIfChanged(IReadOnlyList<ActiveTaskViewDto> tasks, bool force)
        {
            int count = tasks != null ? tasks.Count : 0;
            _tasksHeaderCount.text = count.ToString();

            var sb = new System.Text.StringBuilder();
            for (int i = 0; i < count; i++)
            {
                ActiveTaskViewDto t = tasks[i];
                sb.Append(t.TaskId).Append(':')
                    .Append(Mathf.RoundToInt(t.Progress01 * 100f)).Append(':')
                    .Append(Mathf.RoundToInt(t.MinutesRemaining)).Append(':')
                    .Append(t.AssignedEmployeeName ?? string.Empty).Append(';');
            }

            string sig = sb.ToString();
            if (!force && sig == _lastTasksSig) return;
            _lastTasksSig = sig;

            UiFactory.ClearChildren(_tasksContainer);
            if (count == 0)
            {
                RectTransform emptyCard = UiFactory.CreateCard("EmptyTasksCard", _tasksContainer, UiTheme.BgCardAlt, UiTheme.BorderSubtle, new RectOffset(8, 8, 10, 10), 2f);
                Text empty = UiFactory.CreateLabel("Empty", emptyCard, "All caught up — hotel running smoothly.", UiTheme.FontCaption, UiTheme.TextSecondary, TextAnchor.MiddleCenter, FontStyle.Normal, wrap: true);
                UiFactory.SetLayout(empty.gameObject, minHeight: 28f, prefHeight: 28f);
                return;
            }

            int maxShown = Math.Min(count, 16);
            for (int i = 0; i < maxShown; i++)
            {
                ActiveTaskViewDto task = tasks[i];
                int tx = task.TargetTileX;
                int ty = task.TargetTileY;
                string roomLbl = string.IsNullOrEmpty(task.TargetRoomLabel) ? "Hotel" : task.TargetRoomLabel;

                RectTransform card = UiFactory.CreateCard("Task_" + i, _tasksContainer, UiTheme.BgCard, UiTheme.BorderCard, new RectOffset(8, 8, 6, 6), 3f);
                RectTransform rootCard = UiFactory.GetCardRoot(card);
                var btn = rootCard.gameObject.AddComponent<Button>();
                btn.targetGraphic = card.GetComponent<Image>();
                UiFactory.ApplyButtonColorBlock(btn, UiTheme.BgCard);
                btn.onClick.AddListener(() => _root.FocusTile(tx, ty));

                RectTransform top = UiFactory.CreateRow("Top", card, 4f);
                UiFactory.CreateBadge("Role", top, UiTheme.FormatRoleShort(task.RequiredRole), UiTheme.GetRoleBgColor(task.RequiredRole), UiTheme.GetRoleColor(task.RequiredRole), 8, 14f);

                Text lbl = UiFactory.CreateLabel("Lbl", top, UiTheme.FormatTaskType(task.Type) + " \u00B7 " + roomLbl, 10, UiTheme.TextPrimary, TextAnchor.MiddleLeft, FontStyle.Bold);
                UiFactory.SetLayout(lbl.gameObject, flexWidth: 1f, prefHeight: 14f);

                Text mins = UiFactory.CreateLabel("Min", top, Mathf.CeilToInt(task.MinutesRemaining) + "m", 9, UiTheme.TextMuted, TextAnchor.MiddleRight);
                UiFactory.SetLayout(mins.gameObject, minWidth: 24f, prefWidth: 28f, prefHeight: 14f);

                string emp = string.IsNullOrEmpty(task.AssignedEmployeeName) ? "Unassigned" : task.AssignedEmployeeName;
                Text empLbl = UiFactory.CreateLabel("Emp", card, emp, 10, string.IsNullOrEmpty(task.AssignedEmployeeName) ? UiTheme.Warning : UiTheme.TextSecondary);
                UiFactory.SetLayout(empLbl.gameObject, prefHeight: 13f);

                UiFactory.CreateProgressBar("Prog", card, task.Progress01, UiTheme.GetRoleColor(task.RequiredRole), 5f);
            }
        }
    }
}
