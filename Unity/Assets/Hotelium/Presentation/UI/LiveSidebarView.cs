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
    /// Compact collapsible right-side live rail (~276px wide):
    /// 1) Guided starter objectives (auto-collapses once all complete)
    /// 2) Live active staff tasks (click any task to focus the camera on it)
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

        private bool _isExpanded = true;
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

            _panelRt = UiFactory.CreatePanel("LiveSidebar", parent, UiTheme.BgPanelDark, UiTheme.BorderSubtle, 1f, true, 10, true);
            _panelRt.anchorMin = new Vector2(1f, 0f);
            _panelRt.anchorMax = new Vector2(1f, 1f);
            _panelRt.pivot = new Vector2(1f, 0.5f);
            _panelRt.offsetMin = new Vector2(-UiTheme.LiveSidebarWidth, UiTheme.BottomTotalHeight + 6f);
            _panelRt.offsetMax = new Vector2(-8f, -(UiTheme.TopBarTotalHeight + 8f));

            RectTransform fill = UiFactory.GetPanelFill(_panelRt);
            RectTransform col = UiFactory.CreateColumn("Layout", fill, 6f, new RectOffset(8, 8, 6, 8));
            UiFactory.Stretch(col);

            // Top rail header
            RectTransform header = UiFactory.CreateRow("Header", col, 6f);
            Text title = UiFactory.CreateLabel("Title", header, "LIVE OPERATIONS", 11, UiTheme.Info, TextAnchor.MiddleLeft, FontStyle.Bold);
            UiFactory.SetLayout(title.gameObject, flexWidth: 1f, prefHeight: 20f);
            UiFactory.CreateButton("CollapseBtn", header, ">>", UiTheme.BtnNeutral, UiTheme.TextSecondary, () => SetExpanded(false), 10, 30f, 20f);

            UiFactory.CreateDivider(col, UiTheme.BorderSubtle);

            // Section 1: Starter Objectives
            RectTransform objHdr = UiFactory.CreateRow("ObjHdr", col, 6f);
            Text objTitle = UiFactory.CreateLabel("ObjTitle", objHdr, "OBJECTIVES", 10, UiTheme.TextMuted, TextAnchor.MiddleLeft, FontStyle.Bold);
            UiFactory.SetLayout(objTitle.gameObject, flexWidth: 1f, prefHeight: 18f);
            _objectivesToggleBtn = UiFactory.CreateButton("ObjToggle", objHdr, "HIDE", UiTheme.BtnNeutral, UiTheme.TextSecondary, ToggleObjectives, 9, 44f, 18f);

            _objectivesContainer = UiFactory.CreateColumn("ObjectivesList", col, 4f);
            _objectivesBody = _objectivesContainer.gameObject;

            UiFactory.CreateDivider(col, UiTheme.BorderSubtle);

            // Section 2: Active Tasks (scrollable, click to focus)
            RectTransform taskHdr = UiFactory.CreateRow("TaskHdr", col, 6f);
            Text taskTitle = UiFactory.CreateLabel("TaskTitle", taskHdr, "ACTIVE TASKS (CLICK)", 10, UiTheme.TextMuted, TextAnchor.MiddleLeft, FontStyle.Bold);
            UiFactory.SetLayout(taskTitle.gameObject, flexWidth: 1f, prefHeight: 18f);
            _tasksHeaderCount = UiFactory.CreateLabel("Count", taskHdr, "0", 10, UiTheme.Info, TextAnchor.MiddleRight, FontStyle.Bold);
            UiFactory.SetLayout(_tasksHeaderCount.gameObject, minWidth: 24f, prefWidth: 28f, prefHeight: 18f);

            RectTransform taskScroll = UiFactory.CreateScrollView("TasksScroll", col, out _tasksContainer, out _, 4f, new RectOffset(0, 2, 0, 2), true);
            UiFactory.SetLayout(taskScroll.gameObject, flexHeight: 1f, minHeight: 120f);

            UiFactory.CreateDivider(col, UiTheme.BorderSubtle);

            // Section 3: Compact 24h Shift Coverage Bar
            Text covTitle = UiFactory.CreateLabel("CovTitle", col, "24H SHIFT COVERAGE", 10, UiTheme.TextMuted, TextAnchor.MiddleLeft, FontStyle.Bold);
            UiFactory.SetLayout(covTitle.gameObject, prefHeight: 14f);
            _coverageView = UiTheme.BuildShiftCoverageStrip("ShiftCoverage", col, 30f, 9f);

            // Small restore chip when collapsed
            _collapsedToggleBtn = UiFactory.CreateButton(
                "LiveSidebarRestore",
                parent,
                "OPS <<",
                UiTheme.BgPanelSolid,
                UiTheme.Info,
                () => SetExpanded(true),
                10,
                68f,
                26f,
                UiTheme.BorderAccent);
            RectTransform chipRt = _collapsedToggleBtn.GetComponent<RectTransform>();
            chipRt.anchorMin = new Vector2(1f, 1f);
            chipRt.anchorMax = new Vector2(1f, 1f);
            chipRt.pivot = new Vector2(1f, 1f);
            chipRt.sizeDelta = new Vector2(68f, 26f);
            chipRt.anchoredPosition = new Vector2(-10f, -(UiTheme.TopBarTotalHeight + 10f));
            _collapsedToggleBtn.gameObject.SetActive(false);
        }

        public void SetSuppressedByDrawer(bool suppressed)
        {
            if (_suppressedByDrawer == suppressed) return;
            _suppressedByDrawer = suppressed;
            ApplyVisibility();
        }

        public void SetOverdraftVisible(bool overdraftVisible)
        {
            float topOffset = UiTheme.TopBarTotalHeight + (overdraftVisible ? (UiTheme.OverdraftBannerHeight + 4f) : 0f) + 8f;
            if (_panelRt != null)
            {
                _panelRt.offsetMax = new Vector2(-8f, -topOffset);
            }

            if (_collapsedToggleBtn != null)
            {
                RectTransform chipRt = _collapsedToggleBtn.GetComponent<RectTransform>();
                chipRt.anchoredPosition = new Vector2(-10f, -topOffset - 2f);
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
            UiFactory.SetButtonText(_objectivesToggleBtn, _objectivesExpanded ? "HIDE" : "SHOW");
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

            // Auto-collapse once when all starter objectives finish.
            if (allDone && !_autoCollapsedObjectives)
            {
                _autoCollapsedObjectives = true;
                _objectivesExpanded = false;
                _objectivesBody.SetActive(false);
                UiFactory.SetButtonText(_objectivesToggleBtn, "DONE");
            }
            else if (!allDone && _autoCollapsedObjectives)
            {
                _autoCollapsedObjectives = false;
                _objectivesExpanded = true;
                _objectivesBody.SetActive(true);
                UiFactory.SetButtonText(_objectivesToggleBtn, "HIDE");
            }

            string sig = sb.ToString();
            if (!force && sig == _lastObjSig) return;
            _lastObjSig = sig;

            UiFactory.ClearChildren(_objectivesContainer);
            if (count == 0)
            {
                Text empty = UiFactory.CreateLabel("Empty", _objectivesContainer, "No active objectives.", 10, UiTheme.TextMuted);
                UiFactory.SetLayout(empty.gameObject, prefHeight: 16f);
                return;
            }

            for (int i = 0; i < count; i++)
            {
                ObjectiveStatusDto o = objectives[i];
                Color border = o.IsCompleted ? UiTheme.Success : UiTheme.BorderSubtle;
                RectTransform card = UiFactory.CreateCard("Obj_" + i, _objectivesContainer, o.IsCompleted ? UiTheme.SuccessBg : UiTheme.BgCard, border, new RectOffset(6, 6, 4, 4), 2f);

                RectTransform top = UiFactory.CreateRow("Top", card, 4f);
                Text name = UiFactory.CreateLabel("Name", top, o.Title, 10, o.IsCompleted ? UiTheme.Success : UiTheme.TextPrimary, TextAnchor.MiddleLeft, FontStyle.Bold);
                UiFactory.SetLayout(name.gameObject, flexWidth: 1f, prefHeight: 14f);

                if (o.IsCompleted)
                {
                    UiFactory.CreateBadge("Done", top, "[DONE]", UiTheme.SuccessBtn, UiTheme.TextPrimary, 8, 13f);
                }
                else
                {
                    Text val = UiFactory.CreateLabel("Val", top, o.CurrentValue.ToString("0") + "/" + o.TargetValue.ToString("0"), 9, UiTheme.TextMuted, TextAnchor.MiddleRight);
                    UiFactory.SetLayout(val.gameObject, minWidth: 38f, prefWidth: 44f, prefHeight: 14f);
                }

                UiFactory.CreateProgressBar("Bar", card, o.IsCompleted ? 1f : o.Progress01, o.IsCompleted ? UiTheme.Success : UiTheme.AccentPrimary, 4f);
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
                Text empty = UiFactory.CreateLabel("Empty", _tasksContainer, "All caught up - no active tasks.", 10, UiTheme.TextMuted, TextAnchor.MiddleCenter);
                UiFactory.SetLayout(empty.gameObject, prefHeight: 24f);
                return;
            }

            int maxShown = Math.Min(count, 16);
            for (int i = 0; i < maxShown; i++)
            {
                ActiveTaskViewDto task = tasks[i];
                int tx = task.TargetTileX;
                int ty = task.TargetTileY;
                string roomLbl = string.IsNullOrEmpty(task.TargetRoomLabel) ? "Hotel" : task.TargetRoomLabel;

                RectTransform card = UiFactory.CreateCard("Task_" + i, _tasksContainer, UiTheme.BgCard, UiTheme.BorderSubtle, new RectOffset(6, 6, 4, 4), 2f);
                RectTransform rootCard = UiFactory.GetCardRoot(card);
                var btn = rootCard.gameObject.AddComponent<Button>();
                btn.targetGraphic = card.GetComponent<Image>();
                UiFactory.ApplyButtonColorBlock(btn, UiTheme.BgCard);
                btn.onClick.AddListener(() => _root.FocusTile(tx, ty));

                RectTransform top = UiFactory.CreateRow("Top", card, 4f);
                UiFactory.CreateBadge("Role", top, UiTheme.FormatRoleShort(task.RequiredRole), UiTheme.GetRoleBgColor(task.RequiredRole), UiTheme.GetRoleColor(task.RequiredRole), 8, 14f);

                Text lbl = UiFactory.CreateLabel("Lbl", top, UiTheme.FormatTaskType(task.Type) + " - " + roomLbl, 10, UiTheme.TextPrimary, TextAnchor.MiddleLeft, FontStyle.Bold);
                UiFactory.SetLayout(lbl.gameObject, flexWidth: 1f, prefHeight: 14f);

                Text mins = UiFactory.CreateLabel("Min", top, Mathf.CeilToInt(task.MinutesRemaining) + "m", 9, UiTheme.TextMuted, TextAnchor.MiddleRight);
                UiFactory.SetLayout(mins.gameObject, minWidth: 24f, prefWidth: 28f, prefHeight: 14f);

                string emp = string.IsNullOrEmpty(task.AssignedEmployeeName) ? "Unassigned" : task.AssignedEmployeeName;
                Text empLbl = UiFactory.CreateLabel("Emp", card, emp, 9, string.IsNullOrEmpty(task.AssignedEmployeeName) ? UiTheme.Warning : UiTheme.TextSecondary);
                UiFactory.SetLayout(empLbl.gameObject, prefHeight: 12f);

                UiFactory.CreateProgressBar("Prog", card, task.Progress01, UiTheme.GetRoleColor(task.RequiredRole), 4f);
            }
        }
    }
}
