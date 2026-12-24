using System;
using System.Collections.Generic;
using Hotelium.Application.Commands;
using Hotelium.Application.Common;
using Hotelium.Application.Queries;
using Hotelium.Domain.Common;
using UnityEngine;
using UnityEngine.UI;

namespace Hotelium.Presentation.UI
{
    /// <summary>
    /// Staff &amp; Recruitment tab: 24h Shift Coverage Bar, active staff list with Inspect,
    /// quick shift presets (07-15 / 14-22 / 16-00), Break, Raise +10%, Fire,
    /// quick direct-hire controls (Receptionist defaults to 14:00-22:00 shift), and candidate pool.
    /// </summary>
    public sealed class StaffPanel : MonoBehaviour
    {
        private HoteliumUiRoot _root;
        private Text _summaryLabel;
        private ShiftCoverageView _coverageView;
        private RectTransform _scrollContent;

        // Direct hire state (kept outside dynamic rebuild so controls never lose user input)
        private EmployeeRole _directRole = EmployeeRole.Receptionist;
        private int _directShiftStartMinute = 840; // 14:00-22:00 default for Receptionist
        private int _directSkill = 50;
        private string _directName = string.Empty;

        private Button _btnRoleRec;
        private Button _btnRoleHk;
        private Button _btnRoleMaint;
        private Button _btnShiftMorning;
        private Button _btnShiftEvening;
        private Button _btnShiftNight;
        private InputField _directNameInput;
        private Text _directSkillLabel;
        private Slider _directSkillSlider;
        private Button _btnRefreshCandidates;

        private RectTransform _employeesContainer;
        private RectTransform _candidatesContainer;
        private string _lastRosterSig = string.Empty;

        public void Initialize(HoteliumUiRoot root, RectTransform parent)
        {
            _root = root;
            UiFactory.Stretch(parent);

            RectTransform col = UiFactory.CreateColumn("StaffRoot", parent, 8f, new RectOffset(10, 10, 8, 8));
            UiFactory.Stretch(col);

            // Summary strip + 24h Shift Coverage Bar
            RectTransform summaryCard = UiFactory.CreateCard("Summary", col, UiTheme.BgCard, UiTheme.BorderSubtle, new RectOffset(10, 10, 6, 8), 5f);
            _summaryLabel = UiFactory.CreateLabel("SummaryLabel", summaryCard, "Staff: 0  \u00B7  Monthly Payroll: \u20AC0", UiTheme.FontSmall, UiTheme.TextPrimary, TextAnchor.MiddleLeft, FontStyle.Bold);
            UiFactory.SetLayout(_summaryLabel.gameObject, prefHeight: 20f);
            _coverageView = UiTheme.BuildShiftCoverageStrip("ShiftCoverage", summaryCard, 34f, 10f);

            RectTransform scroll = UiFactory.CreateScrollView("StaffScroll", col, out _scrollContent, out _, 8f);
            UiFactory.SetLayout(scroll.gameObject, flexHeight: 1f);

            // Section 1: Active Staff dynamic container
            Text activeHdr = UiFactory.CreateLabel("ActiveHdr", _scrollContent, "ACTIVE STAFF", UiTheme.FontCaption, UiTheme.TextMuted, TextAnchor.MiddleLeft, FontStyle.Bold);
            UiFactory.SetLayout(activeHdr.gameObject, prefHeight: 16f);
            _employeesContainer = UiFactory.CreateColumn("EmployeesContainer", _scrollContent, 5f);

            // Section 2: Quick Direct Hire (persistent controls!)
            Text directHdr = UiFactory.CreateLabel("DirectHdr", _scrollContent, "QUICK DIRECT HIRE", UiTheme.FontCaption, UiTheme.TextMuted, TextAnchor.MiddleLeft, FontStyle.Bold);
            UiFactory.SetLayout(directHdr.gameObject, prefHeight: 20f);

            RectTransform directCard = UiFactory.CreateCard("DirectHireCard", _scrollContent, UiTheme.BgCard, UiTheme.BorderSubtle, new RectOffset(10, 10, 8, 8), 6f);

            RectTransform roleRow = UiFactory.CreateRow("RoleRow", directCard, 4f);
            _btnRoleRec = UiFactory.CreateButton("RoleRec", roleRow, "Receptionist", UiTheme.AccentActive, UiTheme.TextPrimary, () => SelectDirectRole(EmployeeRole.Receptionist), 11, 0f, 26f, UiTheme.BorderAccent);
            UiFactory.SetLayout(_btnRoleRec.gameObject, flexWidth: 1f);
            _btnRoleHk = UiFactory.CreateButton("RoleHk", roleRow, "Housekeeper", UiTheme.BtnNeutral, UiTheme.TextSecondary, () => SelectDirectRole(EmployeeRole.Housekeeper), 11, 0f, 26f);
            UiFactory.SetLayout(_btnRoleHk.gameObject, flexWidth: 1f);
            _btnRoleMaint = UiFactory.CreateButton("RoleMaint", roleRow, "Maint. Tech", UiTheme.BtnNeutral, UiTheme.TextSecondary, () => SelectDirectRole(EmployeeRole.MaintenanceTechnician), 11, 0f, 26f);
            UiFactory.SetLayout(_btnRoleMaint.gameObject, flexWidth: 1f);

            Text shiftHint = UiFactory.CreateLabel("ShiftHint", directCard, "Shift (Receptionist default: 14:00\u201322:00 check-in coverage):", UiTheme.FontCaption, UiTheme.TextMuted);
            UiFactory.SetLayout(shiftHint.gameObject, prefHeight: 15f);

            RectTransform shiftRow = UiFactory.CreateRow("ShiftRow", directCard, 4f);
            _btnShiftMorning = UiFactory.CreateButton("ShiftMorn", shiftRow, "07:00\u201315:00", UiTheme.BtnNeutral, UiTheme.TextSecondary, () => SelectShift(420), 10, 0f, 24f);
            UiFactory.SetLayout(_btnShiftMorning.gameObject, flexWidth: 1f);
            _btnShiftEvening = UiFactory.CreateButton("ShiftEve", shiftRow, "14:00\u201322:00 (Def)", UiTheme.AccentActive, UiTheme.TextPrimary, () => SelectShift(840), 10, 0f, 24f, UiTheme.BorderAccent);
            UiFactory.SetLayout(_btnShiftEvening.gameObject, flexWidth: 1f);
            _btnShiftNight = UiFactory.CreateButton("ShiftNight", shiftRow, "16:00\u201300:00", UiTheme.BtnNeutral, UiTheme.TextSecondary, () => SelectShift(960), 10, 0f, 24f);
            UiFactory.SetLayout(_btnShiftNight.gameObject, flexWidth: 1f);

            RectTransform nameSkillRow = UiFactory.CreateRow("NameSkillRow", directCard, 8f);
            _directNameInput = UiFactory.CreateInputField("NameInput", nameSkillRow, "Name (optional)", string.Empty, InputField.ContentType.Standard, 26f, 11);
            UiFactory.SetLayout(_directNameInput.gameObject, minWidth: 140f, prefWidth: 165f);
            _directNameInput.onValueChanged.AddListener(v => _directName = v ?? string.Empty);

            _directSkillLabel = UiFactory.CreateLabel("SkillLbl", nameSkillRow, "Skill 50", UiTheme.FontCaption, UiTheme.TextSecondary);
            UiFactory.SetLayout(_directSkillLabel.gameObject, minWidth: 52f, prefWidth: 52f);

            _directSkillSlider = UiFactory.CreateSlider("SkillSlider", nameSkillRow, 20f, 95f, 50f, val =>
            {
                _directSkill = Mathf.RoundToInt(val);
                _directSkillLabel.text = "Skill " + _directSkill;
            }, wholeNumbers: true, height: 22f);

            UiFactory.CreateButton("DirectHireBtn", directCard, "Hire Directly", UiTheme.SuccessBtn, UiTheme.TextPrimary, OnDirectHireClicked, 11, 0f, 28f, UiTheme.Success);

            // Section 3: Candidate Pool
            RectTransform candHdrRow = UiFactory.CreateRow("CandHdrRow", _scrollContent, 8f);
            Text candHdr = UiFactory.CreateLabel("CandHdr", candHdrRow, "CANDIDATE POOL", UiTheme.FontCaption, UiTheme.TextMuted, TextAnchor.MiddleLeft, FontStyle.Bold);
            UiFactory.SetLayout(candHdr.gameObject, flexWidth: 1f, prefHeight: 22f);
            _btnRefreshCandidates = UiFactory.CreateButton("RefreshCand", candHdrRow, "Refresh (\u20AC100)", UiTheme.AccentSoft, UiTheme.TextPrimary, OnRefreshCandidatesClicked, 11, 130f, 24f, UiTheme.BorderAccent);

            _candidatesContainer = UiFactory.CreateColumn("CandidatesContainer", _scrollContent, 5f);

            UpdateDirectHireHighlights();
        }

        public void Refresh(IGameApplicationService game, bool force = false)
        {
            if (game == null || !game.HasActiveGame) return;

            StaffRosterReadModel roster = game.GetStaffView();
            IReadOnlyList<AgentProxyDto> agents = game.GetAgentsView();
            KpiSummaryDto kpi = game.GetKpiSummary();
            string sym = UiTheme.GetCurrencySymbol(roster.CurrencyCode);

            if (_coverageView != null)
            {
                _coverageView.Update(agents, kpi.MinuteOfDay);
            }

            int empCount = roster.Employees != null ? roster.Employees.Count : 0;
            int openTasks = roster.OpenTasks != null ? roster.OpenTasks.Count : 0;
            _summaryLabel.text = "Staff: " + empCount +
                                 "  \u00B7  Monthly Payroll: " + UiTheme.FormatMoney(roster.TotalMonthlyPayroll, sym) +
                                 "  \u00B7  Open Tasks: " + openTasks;
            UiFactory.SetButtonText(_btnRefreshCandidates, "Refresh (" + UiTheme.FormatMoney(roster.CandidateRefreshFee, sym) + ")");

            string sig = BuildSignature(roster);
            if (!force && sig == _lastRosterSig) return;
            _lastRosterSig = sig;

            RebuildEmployees(roster.Employees, sym);
            RebuildCandidates(roster.Candidates, sym);
        }

        private static string BuildSignature(StaffRosterReadModel roster)
        {
            var sb = new System.Text.StringBuilder();
            if (roster.Employees != null)
            {
                for (int i = 0; i < roster.Employees.Count; i++)
                {
                    EmployeeViewDto e = roster.Employees[i];
                    sb.Append(e.Id).Append(':')
                        .Append((int)e.State).Append(':')
                        .Append(Mathf.RoundToInt(e.Morale)).Append(':')
                        .Append(Mathf.RoundToInt(e.Fatigue)).Append(':')
                        .Append(e.ShiftStartMinuteOfDay).Append(':')
                        .Append(e.MonthlySalary.ToString("0")).Append(':')
                        .Append(e.LowMoraleWarningIssued ? '1' : '0').Append(':')
                        .Append(e.CurrentTaskType.HasValue ? (int)e.CurrentTaskType.Value : -1)
                        .Append(';');
                }
            }

            sb.Append('|');
            if (roster.Candidates != null)
            {
                for (int i = 0; i < roster.Candidates.Count; i++)
                {
                    sb.Append(roster.Candidates[i].CandidateId).Append(';');
                }
            }

            return sb.ToString();
        }

        private void RebuildEmployees(IReadOnlyList<EmployeeViewDto> employees, string sym)
        {
            UiFactory.ClearChildren(_employeesContainer);
            if (employees == null || employees.Count == 0)
            {
                RectTransform emptyCard = UiFactory.CreateCard("NoStaff", _employeesContainer, UiTheme.BgCardAlt, UiTheme.BorderSubtle, new RectOffset(10, 10, 10, 10), 2f);
                Text emptyTxt = UiFactory.CreateLabel("Txt", emptyCard, "No staff hired yet. Hire below to run Reception, Cleaning & Maintenance.", UiTheme.FontSmall, UiTheme.TextMuted, TextAnchor.MiddleCenter, wrap: true);
                UiFactory.SetLayout(emptyTxt.gameObject, prefHeight: 28f);
                return;
            }

            for (int i = 0; i < employees.Count; i++)
            {
                EmployeeViewDto emp = employees[i];
                bool moraleWarn = emp.LowMoraleWarningIssued || emp.Morale < 30f;
                RectTransform card = UiFactory.CreateCard("Emp_" + i, _employeesContainer, UiTheme.BgCard, moraleWarn ? UiTheme.Warning : UiTheme.BorderSubtle, new RectOffset(10, 10, 7, 7), 4f);

                RectTransform top = UiFactory.CreateRow("Top", card, 5f);
                Text name = UiFactory.CreateLabel("Name", top, emp.DisplayName, UiTheme.FontSmall, UiTheme.TextPrimary, TextAnchor.MiddleLeft, FontStyle.Bold);
                UiFactory.SetLayout(name.gameObject, flexWidth: 1f, prefHeight: 18f);

                UiFactory.CreateBadge("Role", top, UiTheme.FormatRoleShort(emp.Role), UiTheme.GetRoleBgColor(emp.Role), UiTheme.GetRoleColor(emp.Role), 9, 17f);
                if (emp.LowMoraleWarningIssued)
                {
                    UiFactory.CreateBadge("Warn", top, "LOW D" + emp.ConsecutiveLowMoraleDays, UiTheme.DangerBg, UiTheme.Danger, 9, 17f);
                }
                else if (emp.Morale < 30f)
                {
                    UiFactory.CreateBadge("Warn", top, "LOW MORALE", UiTheme.WarningBg, UiTheme.Warning, 9, 17f);
                }

                EmployeeId empId = emp.Id;
                string empName = emp.DisplayName;
                UiFactory.CreateButton("Inspect", top, "Inspect", UiTheme.AccentSoft, UiTheme.TextPrimary, () => _root.OpenEmployeeInspector(empId), 9, 54f, 20f, UiTheme.BorderAccent);
                UiFactory.CreateButton("Fire", top, "Fire", UiTheme.DangerBg, UiTheme.Danger, () => OnFireClicked(empId, empName), 9, 40f, 20f, UiTheme.Danger);

                string taskText = emp.CurrentTaskType.HasValue ? UiTheme.FormatTaskType(emp.CurrentTaskType.Value) : emp.State.ToString();
                Text meta = UiFactory.CreateLabel(
                    "Meta",
                    card,
                    "Skill " + emp.Skill +
                    "  \u00B7  Shift " + UiTheme.FormatShiftRange(emp.ShiftStartMinuteOfDay, emp.ShiftDurationMinutes) +
                    "  \u00B7  " + UiTheme.FormatMoney(emp.MonthlySalary, sym) + "/mo" +
                    "  \u00B7  " + taskText,
                    UiTheme.FontCaption,
                    UiTheme.TextSecondary);
                UiFactory.SetLayout(meta.gameObject, prefHeight: 16f);

                RectTransform barsRow = UiFactory.CreateRow("Bars", card, 10f);
                Text mLbl = UiFactory.CreateLabel("MLbl", barsRow, "Morale " + emp.Morale.ToString("0"), UiTheme.FontCaption, moraleWarn ? UiTheme.Danger : UiTheme.TextMuted);
                UiFactory.SetLayout(mLbl.gameObject, minWidth: 66f, prefWidth: 68f);
                UiFactory.CreateProgressBar("MoraleBar", barsRow, emp.Morale / 100f, emp.Morale < 30f ? UiTheme.Danger : (emp.Morale < 55f ? UiTheme.Warning : UiTheme.Success), 6f);

                Text fLbl = UiFactory.CreateLabel("FLbl", barsRow, "Fatigue " + emp.Fatigue.ToString("0"), UiTheme.FontCaption, emp.Fatigue > 70f ? UiTheme.Warning : UiTheme.TextMuted);
                UiFactory.SetLayout(fLbl.gameObject, minWidth: 66f, prefWidth: 68f);
                UiFactory.CreateProgressBar("FatigueBar", barsRow, emp.Fatigue / 100f, emp.Fatigue > 85f ? UiTheme.Danger : (emp.Fatigue > 70f ? UiTheme.Warning : UiTheme.Info), 6f);

                // Quick MGT2 action row: shift presets + Break + Raise +10%
                RectTransform quickRow = UiFactory.CreateRow("QuickActions", card, 4f);
                AddShiftPresetBtn(quickRow, "07-15", emp.ShiftStartMinuteOfDay == 420, () => OnSetShiftClicked(empId, 420));
                AddShiftPresetBtn(quickRow, "14-22", emp.ShiftStartMinuteOfDay == 840, () => OnSetShiftClicked(empId, 840));
                AddShiftPresetBtn(quickRow, "16-00", emp.ShiftStartMinuteOfDay == 960, () => OnSetShiftClicked(empId, 960));

                RectTransform qSp = UiFactory.CreateRect("Spacer", quickRow);
                UiFactory.SetLayout(qSp.gameObject, flexWidth: 1f);

                UiFactory.CreateButton("Break", quickRow, "Break", UiTheme.BtnNeutral, UiTheme.Info, () => OnSendToBreakClicked(empId, empName), 9, 52f, 20f);
                UiFactory.CreateButton("Raise", quickRow, "+10%", UiTheme.SuccessBtn, UiTheme.TextPrimary, () => OnRaiseClicked(empId, empName), 9, 52f, 20f, UiTheme.Success);
            }
        }

        private static void AddShiftPresetBtn(Transform parent, string label, bool active, UnityEngine.Events.UnityAction onClick)
        {
            UiFactory.CreateButton(
                "S_" + label,
                parent,
                label,
                active ? UiTheme.AccentActive : UiTheme.BtnNeutral,
                active ? UiTheme.TextPrimary : UiTheme.TextSecondary,
                onClick,
                9,
                46f,
                20f,
                active ? UiTheme.BorderAccent : UiTheme.BorderSubtle);
        }

        private void RebuildCandidates(IReadOnlyList<EmployeeCandidateDto> candidates, string sym)
        {
            UiFactory.ClearChildren(_candidatesContainer);
            if (candidates == null || candidates.Count == 0)
            {
                Text empty = UiFactory.CreateLabel("Empty", _candidatesContainer, "No candidates available — click Refresh.", UiTheme.FontSmall, UiTheme.TextMuted, TextAnchor.MiddleCenter);
                UiFactory.SetLayout(empty.gameObject, prefHeight: 24f);
                return;
            }

            for (int i = 0; i < candidates.Count; i++)
            {
                EmployeeCandidateDto c = candidates[i];
                RectTransform card = UiFactory.CreateCard("Cand_" + i, _candidatesContainer, UiTheme.BgCard, UiTheme.BorderSubtle, new RectOffset(10, 10, 6, 6), 8f, horizontal: true);

                RectTransform info = UiFactory.CreateColumn("Info", card, 1f);
                UiFactory.SetLayout(info.gameObject, flexWidth: 1f);

                Text name = UiFactory.CreateLabel("Name", info, c.DisplayName + "  \u00B7  " + UiTheme.FormatRole(c.Role), UiTheme.FontSmall, UiTheme.TextPrimary, TextAnchor.MiddleLeft, FontStyle.Bold);
                UiFactory.SetLayout(name.gameObject, prefHeight: 18f);

                Text meta = UiFactory.CreateLabel("Meta", info, "Skill " + c.Skill + "  \u00B7  " + UiTheme.FormatMoney(c.MonthlySalary, sym) + "/mo", UiTheme.FontCaption, UiTheme.TextSecondary);
                UiFactory.SetLayout(meta.gameObject, prefHeight: 15f);

                Guid candId = c.CandidateId;
                string candName = c.DisplayName;
                UiFactory.CreateButton("Hire", card, "Hire", UiTheme.SuccessBtn, UiTheme.TextPrimary, () => OnHireCandidateClicked(candId, candName), 11, 68f, 28f, UiTheme.Success);
            }
        }

        private void SelectDirectRole(EmployeeRole role)
        {
            _directRole = role;
            _directShiftStartMinute = role == EmployeeRole.Receptionist ? 840 : 420;
            UpdateDirectHireHighlights();
        }

        private void SelectShift(int startMinute)
        {
            _directShiftStartMinute = startMinute;
            UpdateDirectHireHighlights();
        }

        private void UpdateDirectHireHighlights()
        {
            HighlightChoice(_btnRoleRec, _directRole == EmployeeRole.Receptionist);
            HighlightChoice(_btnRoleHk, _directRole == EmployeeRole.Housekeeper);
            HighlightChoice(_btnRoleMaint, _directRole == EmployeeRole.MaintenanceTechnician);

            HighlightChoice(_btnShiftMorning, _directShiftStartMinute == 420);
            HighlightChoice(_btnShiftEvening, _directShiftStartMinute == 840);
            HighlightChoice(_btnShiftNight, _directShiftStartMinute == 960);
        }

        private static void HighlightChoice(Button btn, bool active)
        {
            if (btn == null) return;
            UiFactory.SetButtonStyle(
                btn,
                active ? UiTheme.AccentActive : UiTheme.BtnNeutral,
                active ? UiTheme.TextPrimary : UiTheme.TextSecondary,
                active ? UiTheme.BorderAccent : UiTheme.BorderSubtle);
        }

        private void OnDirectHireClicked()
        {
            IGameApplicationService game = _root.Game;
            if (game == null || !game.HasActiveGame) return;

            string name = string.IsNullOrWhiteSpace(_directName)
                ? UiTheme.FormatRole(_directRole) + " " + (game.GetStaffView().Employees.Count + 1)
                : _directName.Trim();

            var cmd = new HireEmployeeCommand(name, _directRole, _directSkill, null, _directShiftStartMinute);
            CommandResult<EmployeeId> res = game.HireEmployee(cmd);
            if (!res.IsSuccess)
            {
                _root.ShowToast(res.ErrorMessage, ToastSeverity.Error);
            }
            else
            {
                _root.ShowToast("Hired " + name + " (" + UiTheme.FormatRole(_directRole) + ").", ToastSeverity.Success);
                _directName = string.Empty;
                _directNameInput.SetTextWithoutNotify(string.Empty);
                _root.NotifyStateChanged();
            }
        }

        private void OnHireCandidateClicked(Guid candidateId, string candidateName)
        {
            IGameApplicationService game = _root.Game;
            if (game == null || !game.HasActiveGame) return;
            CommandResult<EmployeeId> res = game.HireCandidate(candidateId);
            if (!res.IsSuccess)
            {
                _root.ShowToast(res.ErrorMessage, ToastSeverity.Error);
            }
            else
            {
                _root.ShowToast("Hired " + candidateName + ".", ToastSeverity.Success);
                _root.NotifyStateChanged();
            }
        }

        private void OnSetShiftClicked(EmployeeId id, int startMinute)
        {
            IGameApplicationService game = _root.Game;
            if (game == null || !game.HasActiveGame) return;
            CommandResult res = game.SetEmployeeShift(id, startMinute, 480);
            if (!res.IsSuccess)
            {
                _root.ShowToast(res.ErrorMessage, ToastSeverity.Error);
            }
            else
            {
                _root.ShowToast("Shift set to " + UiTheme.FormatShiftRange(startMinute, 480) + ".", ToastSeverity.Success);
                _root.NotifyStateChanged();
            }
        }

        private void OnSendToBreakClicked(EmployeeId id, string name)
        {
            IGameApplicationService game = _root.Game;
            if (game == null || !game.HasActiveGame) return;
            CommandResult res = game.SendEmployeeToBreak(id);
            if (!res.IsSuccess)
            {
                _root.ShowToast(res.ErrorMessage, ToastSeverity.Error);
            }
            else
            {
                _root.ShowToast("Sent " + name + " to break.", ToastSeverity.Info);
                _root.NotifyStateChanged();
            }
        }

        private void OnRaiseClicked(EmployeeId id, string name)
        {
            IGameApplicationService game = _root.Game;
            if (game == null || !game.HasActiveGame) return;
            CommandResult res = game.GiveEmployeeRaise(id, 0.10m);
            if (!res.IsSuccess)
            {
                _root.ShowToast(res.ErrorMessage, ToastSeverity.Error);
            }
            else
            {
                _root.ShowToast(name + " received a +10% raise!", ToastSeverity.Success);
                _root.NotifyStateChanged();
            }
        }

        private void OnFireClicked(EmployeeId id, string name)
        {
            IGameApplicationService game = _root.Game;
            if (game == null || !game.HasActiveGame) return;
            CommandResult res = game.FireEmployee(id);
            if (!res.IsSuccess)
            {
                _root.ShowToast(res.ErrorMessage, ToastSeverity.Error);
            }
            else
            {
                _root.ShowToast("Dismissed " + name + ".", ToastSeverity.Info);
                _root.NotifyStateChanged();
            }
        }

        private void OnRefreshCandidatesClicked()
        {
            IGameApplicationService game = _root.Game;
            if (game == null || !game.HasActiveGame) return;
            CommandResult res = game.RefreshCandidates(chargeFee: true);
            if (!res.IsSuccess)
            {
                _root.ShowToast(res.ErrorMessage, ToastSeverity.Error);
            }
            else
            {
                _root.ShowToast("Candidate pool refreshed.", ToastSeverity.Success);
                _root.NotifyStateChanged();
            }
        }
    }
}
