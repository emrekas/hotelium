using System;
using Hotelium.Domain.Building;
using Hotelium.Domain.Common;

namespace Hotelium.Domain.Operations
{
    public enum LowMoraleEvaluationOutcome
    {
        None = 0,
        WarningIssued = 1,
        ShouldResign = 2
    }

    /// <summary>
    /// Staff entity enforcing INV-10 clamping on Skill [1..100], Morale [0..100], and Fatigue [0..100].
    /// </summary>
    public sealed class Employee
    {
        public EmployeeId Id { get; }
        public string DisplayName { get; }
        public EmployeeRole Role { get; }
        public int Skill { get; private set; }
        public float Morale { get; private set; }
        public float Fatigue { get; private set; }
        public Money MonthlySalary { get; private set; }
        public Money DailySalaryAccrual => MonthlySalary / 30m;
        public int ConsecutiveLowMoraleDays { get; private set; }
        public bool LowMoraleWarningIssued { get; private set; }
        public int ShiftStartMinuteOfDay { get; private set; }
        public int ShiftDurationMinutes { get; private set; }
        public EmployeeState State { get; private set; }
        public GridCoord CurrentTile { get; private set; }
        public float MoveProgress { get; private set; }
        public TaskId? CurrentTaskId { get; private set; }
        public int BreakMinutesRemaining { get; private set; }
        public float ActiveTaskSpeedMultiplier { get; private set; } = 1.0f;
        public float ActiveTaskFatigueMultiplier { get; private set; } = 1.0f;

        /// <summary>GDD §4 formula: Skill 50 = 1.0x, Skill 100 = 1.4x.</summary>
        public float SkillSpeedMultiplier => 0.6f + (0.008f * Skill);

        public Employee(
            EmployeeId id,
            string displayName,
            EmployeeRole role,
            int skill,
            Money monthlySalary,
            int shiftStartMinuteOfDay = 420,
            int shiftDurationMinutes = 480,
            GridCoord startTile = default)
        {
            if (id.IsEmpty) throw new ArgumentException("EmployeeId cannot be empty.", nameof(id));
            if (string.IsNullOrWhiteSpace(displayName)) throw new ArgumentException("DisplayName cannot be empty.", nameof(displayName));
            if (monthlySalary.Amount < 0m) throw new ArgumentOutOfRangeException(nameof(monthlySalary), "MonthlySalary cannot be negative.");

            Id = id;
            DisplayName = displayName.Trim();
            Role = role;
            Skill = ClampSkill(skill);
            Morale = 75f;
            Fatigue = 0f;
            MonthlySalary = monthlySalary;
            ShiftStartMinuteOfDay = ((shiftStartMinuteOfDay % GameDate.MinutesPerDay) + GameDate.MinutesPerDay) % GameDate.MinutesPerDay;
            ShiftDurationMinutes = Math.Max(60, Math.Min(GameDate.MinutesPerDay, shiftDurationMinutes));
            State = EmployeeState.Idle;
            CurrentTile = startTile;
            MoveProgress = 0f;
        }

        public static Employee Rehydrate(
            EmployeeId id,
            string displayName,
            EmployeeRole role,
            int skill,
            float morale,
            float fatigue,
            Money monthlySalary,
            int consecutiveLowMoraleDays,
            bool lowMoraleWarningIssued,
            int shiftStartMinuteOfDay,
            int shiftDurationMinutes,
            EmployeeState state,
            GridCoord currentTile,
            float moveProgress,
            TaskId? currentTaskId,
            int breakMinutesRemaining = 0,
            float activeTaskSpeedMultiplier = 1.0f,
            float activeTaskFatigueMultiplier = 1.0f)
        {
            return new Employee(id, displayName, role, skill, monthlySalary, shiftStartMinuteOfDay, shiftDurationMinutes, currentTile)
            {
                Morale = Clamp0100(morale),
                Fatigue = Clamp0100(fatigue),
                ConsecutiveLowMoraleDays = Math.Max(0, consecutiveLowMoraleDays),
                LowMoraleWarningIssued = lowMoraleWarningIssued,
                State = state,
                MoveProgress = Clamp01(moveProgress),
                CurrentTaskId = currentTaskId,
                BreakMinutesRemaining = Math.Max(0, breakMinutesRemaining),
                ActiveTaskSpeedMultiplier = activeTaskSpeedMultiplier > 0f ? activeTaskSpeedMultiplier : 1.0f,
                ActiveTaskFatigueMultiplier = activeTaskFatigueMultiplier > 0f ? activeTaskFatigueMultiplier : 1.0f
            };
        }

        public float GetEffectiveSpeedMultiplier(
            float lowMoraleThreshold = 40f,
            float lowMoraleMultiplier = 0.75f,
            float highFatigueThreshold = 80f,
            float highFatigueMultiplier = 0.70f)
        {
            float mult = SkillSpeedMultiplier;
            if (Morale < lowMoraleThreshold) mult *= lowMoraleMultiplier;
            if (Fatigue > highFatigueThreshold) mult *= highFatigueMultiplier;
            return mult;
        }

        public bool IsOnShift(int minuteOfDay)
        {
            int normalized = ((minuteOfDay % GameDate.MinutesPerDay) + GameDate.MinutesPerDay) % GameDate.MinutesPerDay;
            int end = ShiftStartMinuteOfDay + ShiftDurationMinutes;
            if (end <= GameDate.MinutesPerDay)
            {
                return normalized >= ShiftStartMinuteOfDay && normalized < end;
            }

            return normalized >= ShiftStartMinuteOfDay || normalized < (end - GameDate.MinutesPerDay);
        }

        public void SetSkill(int value) => Skill = ClampSkill(value);
        public void SetMorale(float value) => Morale = Clamp0100(value);
        public void AdjustMorale(float delta) => Morale = Clamp0100(Morale + delta);
        public void SetFatigue(float value) => Fatigue = Clamp0100(value);
        public void AdjustFatigue(float delta) => Fatigue = Clamp0100(Fatigue + delta);
        public void SetState(EmployeeState state) => State = state;
        public void SetShift(int startMinuteOfDay, int durationMinutes)
        {
            ShiftStartMinuteOfDay = ((startMinuteOfDay % GameDate.MinutesPerDay) + GameDate.MinutesPerDay) % GameDate.MinutesPerDay;
            ShiftDurationMinutes = Math.Max(60, Math.Min(GameDate.MinutesPerDay, durationMinutes));
        }

        public void AdjustSalary(Money newSalary)
        {
            if (newSalary.Amount < 0m)
            {
                throw new ArgumentOutOfRangeException(nameof(newSalary), "MonthlySalary cannot be negative.");
            }

            MonthlySalary = newSalary;
        }

        public void StartManualBreak(int durationMinutes = 30)
        {
            BreakMinutesRemaining = Math.Max(1, durationMinutes);
            State = EmployeeState.Resting;
        }

        public void DecrementBreakMinute()
        {
            if (BreakMinutesRemaining > 0)
            {
                BreakMinutesRemaining--;
            }
        }

        public void SetPosition(GridCoord tile, float moveProgress)
        {
            CurrentTile = tile;
            MoveProgress = Clamp01(moveProgress);
        }

        public void AssignTask(TaskId taskId, float policySpeedMultiplier = 1.0f, float policyFatigueMultiplier = 1.0f)
        {
            if (taskId.IsEmpty) throw new ArgumentException("TaskId cannot be empty.", nameof(taskId));
            CurrentTaskId = taskId;
            ActiveTaskSpeedMultiplier = policySpeedMultiplier > 0f ? policySpeedMultiplier : 1.0f;
            ActiveTaskFatigueMultiplier = policyFatigueMultiplier > 0f ? policyFatigueMultiplier : 1.0f;
        }

        public void ClearTask()
        {
            CurrentTaskId = null;
            ActiveTaskSpeedMultiplier = 1.0f;
            ActiveTaskFatigueMultiplier = 1.0f;
        }

        public LowMoraleEvaluationOutcome EvaluateDailyLowMorale(
            float resignThreshold = 20f,
            int warningDays = 3,
            int resignDays = 7)
        {
            if (State == EmployeeState.Resigned)
            {
                return LowMoraleEvaluationOutcome.None;
            }

            if (Morale < resignThreshold)
            {
                ConsecutiveLowMoraleDays++;
                if (ConsecutiveLowMoraleDays >= resignDays)
                {
                    return LowMoraleEvaluationOutcome.ShouldResign;
                }

                if (ConsecutiveLowMoraleDays >= warningDays && !LowMoraleWarningIssued)
                {
                    LowMoraleWarningIssued = true;
                    return LowMoraleEvaluationOutcome.WarningIssued;
                }
            }
            else
            {
                ConsecutiveLowMoraleDays = 0;
                LowMoraleWarningIssued = false;
            }

            return LowMoraleEvaluationOutcome.None;
        }

        public void Resign()
        {
            State = EmployeeState.Resigned;
            CurrentTaskId = null;
        }

        private static int ClampSkill(int value)
        {
            if (value < 1) return 1;
            if (value > 100) return 100;
            return value;
        }

        private static float Clamp0100(float value)
        {
            if (value < 0f) return 0f;
            if (value > 100f) return 100f;
            return value;
        }

        private static float Clamp01(float value)
        {
            if (value < 0f) return 0f;
            if (value > 1f) return 1f;
            return value;
        }
    }
}
