using System.Collections.Generic;
using Hotelium.Application.Common;
using Hotelium.Application.Queries;
using Hotelium.Domain.Common;
using UnityEngine;
using UnityEngine.UI;

namespace Hotelium.Presentation.UI
{
    /// <summary>
    /// Clickable MGT2-style Employee Inspector Card.
    /// Shows role, state, skill/morale/fatigue bars, salary, shift presets, active task progress,
    /// Send to Break, Raise +10%, Focus, and Fire controls.
    /// </summary>
    public sealed class EmployeeInspectorPanel : MonoBehaviour
    {
        private HoteliumUiRoot _root;
        private RectTransform _panelRt;
        private GameObject _panelGo;

        private Text _nameLabel;
        private RectTransform _roleBadge;
        private RectTransform _stateBadge;
        private RectTransform _poachBadge;
        private Text _salaryShiftLabel;
        private Button _btnRetentionBonus;

        private Text _skillText;
        private RectTransform _skillBar;
        private Text _moraleText;
        private RectTransform _moraleBar;
        private Text _fatigueText;
        private RectTransform _fatigueBar;

        private Button _btnShift07;
        private Button _btnShift14;
        private Button _btnShift16;

        private Text _taskLabel;
        private RectTransform _taskBar;

        private EmployeeId? _currentEmployeeId;
        private int _lastTileX;
        private int _lastTileY;

        public bool IsOpen { get { return _panelGo != null && _panelGo.activeSelf; } }

        public void Initialize(HoteliumUiRoot root, RectTransform parent)
        {
            _root = root;

            _panelRt = UiFactory.CreatePanel("EmployeeInspectorPanel", parent, UiTheme.BgPanelSolid, UiTheme.BorderAccent, 1f, true, 12, true);
            _panelRt.anchorMin = new Vector2(0f, 0f);
            _panelRt.anchorMax = new Vector2(0f, 0f);
            _panelRt.pivot = new Vector2(0f, 0f);
            _panelRt.sizeDelta = new Vector2(UiTheme.InspectorWidth, 390f);
            _panelRt.anchoredPosition = new Vector2(12f, 12f + UiTheme.EventTickerExpandedHeight + 8f);
            _panelGo = _panelRt.gameObject;

            RectTransform fill = UiFactory.GetPanelFill(_panelRt);
            var vlg = fill.gameObject.AddComponent<VerticalLayoutGroup>();
            vlg.padding = new RectOffset(12, 12, 10, 12);
            vlg.spacing = 7f;
            vlg.childAlignment = TextAnchor.UpperLeft;
            vlg.childControlWidth = true;
            vlg.childControlHeight = true;
            vlg.childForceExpandWidth = true;
            vlg.childForceExpandHeight = false;

            // Header
            RectTransform header = UiFactory.CreateRow("Header", fill, 6f);
            _nameLabel = UiFactory.CreateLabel("Name", header, "Employee", 16, UiTheme.TextPrimary, TextAnchor.MiddleLeft, FontStyle.Bold);
            UiFactory.SetLayout(_nameLabel.gameObject, flexWidth: 1f, prefHeight: 24f);
            _roleBadge = UiFactory.CreateBadge("RoleBadge", header, "REC", UiTheme.InfoBg, UiTheme.Info, 9, 19f);
            UiFactory.CreateButton("Close", header, "X", UiTheme.BtnNeutral, UiTheme.TextSecondary, OnCloseClicked, 11, 24f, 24f);

            RectTransform subRow = UiFactory.CreateRow("SubRow", fill, 6f);
            _stateBadge = UiFactory.CreateBadge("StateBadge", subRow, "Idle", UiTheme.AccentSoft, UiTheme.TextPrimary, 9, 18f);
            _poachBadge = UiFactory.CreateBadge("PoachBadge", subRow, "POACH", UiTheme.DangerBg, UiTheme.Danger, 8, 17f);
            _poachBadge.gameObject.SetActive(false);
            _salaryShiftLabel = UiFactory.CreateLabel("SalaryShift", subRow, string.Empty, UiTheme.FontCaption, UiTheme.TextSecondary, TextAnchor.MiddleRight);
            UiFactory.SetLayout(_salaryShiftLabel.gameObject, flexWidth: 1f, prefHeight: 18f);

            UiFactory.CreateDivider(fill);

            // Stat bars
            _skillText = CreateStatBar(fill, "Skill", UiTheme.Info, out _skillBar);
            _moraleText = CreateStatBar(fill, "Morale", UiTheme.Success, out _moraleBar);
            _fatigueText = CreateStatBar(fill, "Fatigue", UiTheme.Warning, out _fatigueBar);

            UiFactory.CreateDivider(fill);

            // Shift presets
            Text shiftHdr = UiFactory.CreateLabel("ShiftHdr", fill, "SHIFT PRESET (8H)", 10, UiTheme.TextMuted, TextAnchor.MiddleLeft, FontStyle.Bold);
            UiFactory.SetLayout(shiftHdr.gameObject, prefHeight: 14f);

            RectTransform shiftRow = UiFactory.CreateRow("ShiftRow", fill, 4f);
            _btnShift07 = UiFactory.CreateButton("Shift07", shiftRow, "07-15", UiTheme.BtnNeutral, UiTheme.TextSecondary, () => SetShift(420), 10, 0f, 24f);
            UiFactory.SetLayout(_btnShift07.gameObject, flexWidth: 1f);
            _btnShift14 = UiFactory.CreateButton("Shift14", shiftRow, "14-22", UiTheme.BtnNeutral, UiTheme.TextSecondary, () => SetShift(840), 10, 0f, 24f);
            UiFactory.SetLayout(_btnShift14.gameObject, flexWidth: 1f);
            _btnShift16 = UiFactory.CreateButton("Shift16", shiftRow, "16-00", UiTheme.BtnNeutral, UiTheme.TextSecondary, () => SetShift(960), 10, 0f, 24f);
            UiFactory.SetLayout(_btnShift16.gameObject, flexWidth: 1f);

            // Active task
            RectTransform taskCard = UiFactory.CreateCard("TaskCard", fill, UiTheme.BgCard, UiTheme.BorderSubtle, new RectOffset(8, 8, 5, 5), 3f);
            _taskLabel = UiFactory.CreateLabel("TaskLbl", taskCard, "Task: None", 11, UiTheme.TextSecondary, TextAnchor.MiddleLeft, FontStyle.Bold);
            UiFactory.SetLayout(_taskLabel.gameObject, prefHeight: 16f);
            _taskBar = UiFactory.CreateProgressBar("TaskBar", taskCard, 0f, UiTheme.Info, 6f);

            RectTransform spacer = UiFactory.CreateRect("Spacer", fill);
            UiFactory.SetLayout(spacer.gameObject, flexHeight: 1f);

            // MGT2 Action buttons (2 rows x 2 buttons)
            RectTransform actRow1 = UiFactory.CreateRow("Actions1", fill, 6f);
            Button btnBreak = UiFactory.CreateButton("Break", actRow1, "Send to Break", UiTheme.AccentSoft, UiTheme.TextPrimary, OnSendToBreakClicked, 11, 0f, 28f, UiTheme.BorderAccent);
            UiFactory.SetLayout(btnBreak.gameObject, flexWidth: 1f);
            Button btnRaise = UiFactory.CreateButton("Raise", actRow1, "Raise +10%", UiTheme.SuccessBtn, UiTheme.TextPrimary, OnRaiseClicked, 11, 0f, 28f, UiTheme.Success);
            UiFactory.SetLayout(btnRaise.gameObject, flexWidth: 1f);

            RectTransform actRow2 = UiFactory.CreateRow("Actions2", fill, 6f);
            _btnRetentionBonus = UiFactory.CreateButton("RetentionBonus", actRow2, "Retention Bonus", UiTheme.WarningBtn, UiTheme.TextPrimary, OnRetentionBonusClicked, 10, 0f, 26f, UiTheme.Warning);
            UiFactory.SetLayout(_btnRetentionBonus.gameObject, flexWidth: 1.2f);
            Button btnFocus = UiFactory.CreateButton("Focus", actRow2, "Focus", UiTheme.BtnNeutral, UiTheme.TextPrimary, OnFocusClicked, 11, 0f, 26f);
            UiFactory.SetLayout(btnFocus.gameObject, flexWidth: 0.7f);
            Button btnFire = UiFactory.CreateButton("Fire", actRow2, "Fire", UiTheme.DangerBtn, UiTheme.TextPrimary, OnFireClicked, 11, 0f, 26f, UiTheme.Danger);
            UiFactory.SetLayout(btnFire.gameObject, flexWidth: 0.7f);

            _panelGo.SetActive(false);
        }

        private static Text CreateStatBar(Transform parent, string label, Color color, out RectTransform bar)
        {
            RectTransform row = UiFactory.CreateRow("Stat_" + label, parent, 6f);
            Text txt = UiFactory.CreateLabel("Txt", row, label + " 0", UiTheme.FontCaption, UiTheme.TextSecondary);
            UiFactory.SetLayout(txt.gameObject, minWidth: 82f, prefWidth: 84f, prefHeight: 15f);
            bar = UiFactory.CreateProgressBar("Bar", row, 0f, color, 8f);
            return txt;
        }

        public void SetBottomOffset(float bottomY)
        {
            if (_panelRt != null)
            {
                _panelRt.anchoredPosition = new Vector2(12f, bottomY);
            }
        }

        public void Refresh(IGameApplicationService game, EmployeeId? employeeId)
        {
            if (game == null || !game.HasActiveGame || !employeeId.HasValue)
            {
                _currentEmployeeId = null;
                _panelGo.SetActive(false);
                return;
            }

            AgentProxyDto agent = FindAgent(game.GetAgentsView(), employeeId.Value);
            if (agent == null)
            {
                _currentEmployeeId = null;
                _panelGo.SetActive(false);
                return;
            }

            _currentEmployeeId = agent.EmployeeId;
            _lastTileX = agent.CurrentTileX;
            _lastTileY = agent.CurrentTileY;
            _panelGo.SetActive(true);

            KpiSummaryDto kpi = game.GetKpiSummary();
            string sym = UiTheme.GetCurrencySymbol(kpi.CurrencyCode);
            int currentDay = kpi.DayNumber;
            _nameLabel.text = string.IsNullOrEmpty(agent.DisplayName) ? UiTheme.FormatRole(agent.Role) : agent.DisplayName;
            UiFactory.SetBadgeText(_roleBadge, UiTheme.FormatRoleShort(agent.Role), UiTheme.GetRoleBgColor(agent.Role), UiTheme.GetRoleColor(agent.Role));

            Color stateBg = agent.State == EmployeeState.Working ? UiTheme.SuccessBg : (agent.State == EmployeeState.Resting ? UiTheme.InfoBg : (agent.State == EmployeeState.OffShift ? UiTheme.BgInput : UiTheme.AccentSoft));
            Color stateFg = agent.State == EmployeeState.Working ? UiTheme.Success : (agent.State == EmployeeState.Resting ? UiTheme.Info : (agent.State == EmployeeState.OffShift ? UiTheme.TextMuted : UiTheme.TextPrimary));
            UiFactory.SetBadgeText(_stateBadge, agent.State.ToString(), stateBg, stateFg);

            // Poach risk or Retention Protected badge
            int protectedUntil = 0;
            StaffRosterReadModel roster = game.GetStaffView();
            if (roster != null && roster.Employees != null)
            {
                for (int i = 0; i < roster.Employees.Count; i++)
                {
                    if (roster.Employees[i].Id == agent.EmployeeId)
                    {
                        protectedUntil = roster.Employees[i].RetentionProtectedUntilDayNumber;
                        break;
                    }
                }
            }

            if (agent.PoachRiskActive)
            {
                int daysLeft = Mathf.Max(0, agent.PoachExpiresOnDayNumber - currentDay);
                _poachBadge.gameObject.SetActive(true);
                UiFactory.SetBadgeText(_poachBadge, "POACH " + UiTheme.FormatMoney(agent.PoachOfferSalary, sym) + " (" + daysLeft + "d)", UiTheme.DangerBg, UiTheme.Danger);
            }
            else if (protectedUntil >= currentDay)
            {
                _poachBadge.gameObject.SetActive(true);
                UiFactory.SetBadgeText(_poachBadge, "PROTECTED D" + protectedUntil, UiTheme.SuccessBg, UiTheme.Success);
            }
            else
            {
                _poachBadge.gameObject.SetActive(false);
            }

            if (_btnRetentionBonus != null)
            {
                _btnRetentionBonus.interactable = agent.PoachRiskActive || protectedUntil < currentDay;
                UiFactory.SetButtonStyle(
                    _btnRetentionBonus,
                    agent.PoachRiskActive ? UiTheme.DangerBtn : UiTheme.WarningBtn,
                    UiTheme.TextPrimary,
                    agent.PoachRiskActive ? UiTheme.Danger : UiTheme.Warning);
            }

            _salaryShiftLabel.text = UiTheme.FormatMoney(agent.MonthlySalary, sym) + "/mo  |  " +
                                     UiTheme.FormatShiftRange(agent.ShiftStartMinuteOfDay, agent.ShiftDurationMinutes);

            _skillText.text = "Skill " + agent.Skill;
            UiFactory.SetProgressBarValue(_skillBar, agent.Skill / 100f, UiTheme.Info);

            bool moraleCritical = agent.Morale < 30f || agent.LowMoraleWarning;
            Color moraleCol = agent.Morale < 30f ? UiTheme.Danger : (agent.Morale < 55f ? UiTheme.Warning : UiTheme.Success);
            _moraleText.text = "Morale " + agent.Morale.ToString("0") + (agent.LowMoraleWarning ? " [!]" : string.Empty);
            _moraleText.color = moraleCritical ? UiTheme.Danger : UiTheme.TextSecondary;
            UiFactory.SetProgressBarValue(_moraleBar, agent.Morale / 100f, moraleCol);

            Color fatCol = agent.Fatigue > 85f ? UiTheme.Danger : (agent.Fatigue > 70f ? UiTheme.Warning : UiTheme.Info);
            _fatigueText.text = "Fatigue " + agent.Fatigue.ToString("0");
            _fatigueText.color = agent.Fatigue > 70f ? UiTheme.Warning : UiTheme.TextSecondary;
            UiFactory.SetProgressBarValue(_fatigueBar, agent.Fatigue / 100f, fatCol);

            HighlightShift(_btnShift07, agent.ShiftStartMinuteOfDay == 420);
            HighlightShift(_btnShift14, agent.ShiftStartMinuteOfDay == 840);
            HighlightShift(_btnShift16, agent.ShiftStartMinuteOfDay == 960);

            if (agent.CurrentTaskType.HasValue)
            {
                _taskLabel.text = "Task: " + UiTheme.FormatTaskType(agent.CurrentTaskType.Value) +
                                  " (" + Mathf.RoundToInt(agent.CurrentTaskProgress01 * 100f) + "%)";
                _taskLabel.color = UiTheme.TextPrimary;
                UiFactory.SetProgressBarValue(_taskBar, agent.CurrentTaskProgress01, UiTheme.GetRoleColor(agent.Role));
            }
            else
            {
                _taskLabel.text = "Task: None (" + agent.State + ")";
                _taskLabel.color = UiTheme.TextMuted;
                UiFactory.SetProgressBarValue(_taskBar, 0f, UiTheme.BgTrack);
            }
        }

        private static AgentProxyDto FindAgent(IReadOnlyList<AgentProxyDto> agents, EmployeeId id)
        {
            if (agents == null) return null;
            for (int i = 0; i < agents.Count; i++)
            {
                if (agents[i].EmployeeId == id) return agents[i];
            }

            return null;
        }

        private static void HighlightShift(Button btn, bool active)
        {
            if (btn == null) return;
            UiFactory.SetButtonStyle(
                btn,
                active ? UiTheme.AccentActive : UiTheme.BtnNeutral,
                active ? UiTheme.TextPrimary : UiTheme.TextSecondary,
                active ? UiTheme.BorderAccent : UiTheme.BorderSubtle);
        }

        private void SetShift(int startMinute)
        {
            if (!_currentEmployeeId.HasValue || _root.Game == null) return;
            CommandResult res = _root.Game.SetEmployeeShift(_currentEmployeeId.Value, startMinute, 480);
            if (!res.IsSuccess)
            {
                _root.ShowToast(res.ErrorMessage, ToastSeverity.Error);
            }
            else
            {
                _root.ShowToast("Updated shift to " + UiTheme.FormatShiftRange(startMinute, 480) + ".", ToastSeverity.Success);
                _root.NotifyStateChanged();
            }
        }

        private void OnSendToBreakClicked()
        {
            if (!_currentEmployeeId.HasValue || _root.Game == null) return;
            CommandResult res = _root.Game.SendEmployeeToBreak(_currentEmployeeId.Value);
            if (!res.IsSuccess)
            {
                _root.ShowToast(res.ErrorMessage, ToastSeverity.Error);
            }
            else
            {
                _root.ShowToast("Employee sent to break.", ToastSeverity.Info);
                _root.NotifyStateChanged();
            }
        }

        private void OnRaiseClicked()
        {
            if (!_currentEmployeeId.HasValue || _root.Game == null) return;
            CommandResult res = _root.Game.GiveEmployeeRaise(_currentEmployeeId.Value, 0.10m);
            if (!res.IsSuccess)
            {
                _root.ShowToast(res.ErrorMessage, ToastSeverity.Error);
            }
            else
            {
                _root.ShowToast("Gave +10% raise (morale boosted!).", ToastSeverity.Success);
                _root.NotifyStateChanged();
            }
        }

        private void OnRetentionBonusClicked()
        {
            if (!_currentEmployeeId.HasValue || _root.Game == null) return;
            CommandResult res = _root.Game.PayRetentionBonus(_currentEmployeeId.Value);
            if (!res.IsSuccess)
            {
                _root.ShowToast(res.ErrorMessage, ToastSeverity.Error);
            }
            else
            {
                _root.ShowToast("Retention bonus paid (protected from poaching!).", ToastSeverity.Success);
                _root.NotifyStateChanged();
            }
        }

        private void OnFocusClicked()
        {
            _root.FocusTile(_lastTileX, _lastTileY);
        }

        private void OnFireClicked()
        {
            if (!_currentEmployeeId.HasValue || _root.Game == null) return;
            CommandResult res = _root.Game.FireEmployee(_currentEmployeeId.Value);
            if (!res.IsSuccess)
            {
                _root.ShowToast(res.ErrorMessage, ToastSeverity.Error);
            }
            else
            {
                _root.ShowToast("Employee dismissed.", ToastSeverity.Info);
                _root.CloseContextualInspectors();
                _root.NotifyStateChanged();
            }
        }

        private void OnCloseClicked()
        {
            _root.ClearEmployeeSelection();
        }
    }
}
