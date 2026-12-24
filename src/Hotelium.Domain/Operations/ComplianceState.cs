using System;
using System.Collections.Generic;
using Hotelium.Domain.Common;

namespace Hotelium.Domain.Operations
{
    public sealed class ComplianceViolation
    {
        public Guid Id { get; }
        public InspectionType Type { get; }
        public int Severity { get; }
        public decimal DailyFineRate { get; }
        public int IssuedOnDay { get; }
        public int DaysOpen { get; private set; }
        public string Reason { get; }
        public bool IsResolved { get; private set; }
        public int? ResolvedOnDay { get; private set; }

        public decimal CurrentDailyFine => IsResolved
            ? 0m
            : decimal.Round(DailyFineRate * Severity * (1m + (0.05m * Math.Min(DaysOpen, 30))), 2, MidpointRounding.AwayFromZero);

        public ComplianceViolation(
            Guid id,
            InspectionType type,
            int severity,
            decimal dailyFineRate,
            int issuedOnDay,
            string reason)
        {
            Id = id;
            Type = type;
            Severity = Math.Max(1, Math.Min(5, severity));
            DailyFineRate = Math.Max(0m, dailyFineRate);
            IssuedOnDay = Math.Max(0, issuedOnDay);
            Reason = reason ?? string.Empty;
        }

        public static ComplianceViolation Rehydrate(
            Guid id,
            InspectionType type,
            int severity,
            decimal dailyFineRate,
            int issuedOnDay,
            int daysOpen,
            string reason,
            bool isResolved,
            int? resolvedOnDay)
        {
            return new ComplianceViolation(id, type, severity, dailyFineRate, issuedOnDay, reason)
            {
                DaysOpen = Math.Max(0, daysOpen),
                IsResolved = isResolved,
                ResolvedOnDay = resolvedOnDay
            };
        }

        public void IncrementDayOpen()
        {
            if (!IsResolved)
            {
                DaysOpen++;
            }
        }

        public void Resolve(int dayIndex)
        {
            IsResolved = true;
            ResolvedOnDay = dayIndex;
        }
    }

    public sealed class InspectionRecord
    {
        public Guid Id { get; }
        public int DayIndex { get; }
        public InspectionType Type { get; }
        public int Score { get; }
        public bool Passed { get; }
        public string Summary { get; }

        public InspectionRecord(Guid id, int dayIndex, InspectionType type, int score, bool passed, string summary)
        {
            Id = id;
            DayIndex = Math.Max(0, dayIndex);
            Type = type;
            Score = Math.Max(0, Math.Min(100, score));
            Passed = passed;
            Summary = summary ?? string.Empty;
        }
    }

    public sealed class ComplianceState
    {
        private readonly List<ComplianceViolation> _violations = new List<ComplianceViolation>();
        private readonly List<InspectionRecord> _history = new List<InspectionRecord>();

        public int NextInspectionDayIndex { get; set; } = 20;
        public InspectionType NextInspectionType { get; set; } = InspectionType.Hygiene;
        public int? LastInspectionScore { get; set; }
        public int? LastInspectionDayIndex { get; set; }
        public IReadOnlyList<ComplianceViolation> Violations => _violations;
        public IReadOnlyList<InspectionRecord> History => _history;

        public int UnresolvedViolationCount
        {
            get
            {
                int count = 0;
                for (int i = 0; i < _violations.Count; i++)
                {
                    if (!_violations[i].IsResolved) count++;
                }

                return count;
            }
        }

        public bool HasUnresolvedViolations => UnresolvedViolationCount > 0;

        public decimal ComputeDailyFineTotal()
        {
            decimal total = 0m;
            for (int i = 0; i < _violations.Count; i++)
            {
                if (!_violations[i].IsResolved)
                {
                    total += _violations[i].CurrentDailyFine;
                }
            }

            return total;
        }

        public ComplianceViolation? GetViolation(Guid id)
        {
            for (int i = 0; i < _violations.Count; i++)
            {
                if (_violations[i].Id == id) return _violations[i];
            }

            return null;
        }

        public void AddViolation(ComplianceViolation violation)
        {
            if (violation is null) throw new ArgumentNullException(nameof(violation));
            _violations.Add(violation);
        }

        public void AddHistory(InspectionRecord record, int maxHistory = 20)
        {
            if (record is null) throw new ArgumentNullException(nameof(record));
            _history.Add(record);
            while (_history.Count > maxHistory)
            {
                _history.RemoveAt(0);
            }
        }

        public void ReplaceState(IEnumerable<ComplianceViolation>? violations, IEnumerable<InspectionRecord>? history)
        {
            _violations.Clear();
            if (violations != null) _violations.AddRange(violations);

            _history.Clear();
            if (history != null) _history.AddRange(history);
        }
    }
}
