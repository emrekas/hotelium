using System;
using Hotelium.Domain.Common;

namespace Hotelium.Domain.Operations
{
    public sealed class EmployeeCandidate
    {
        public Guid CandidateId { get; }
        public string DisplayName { get; }
        public EmployeeRole Role { get; }
        public int Skill { get; }
        public Money MonthlySalary { get; }

        public EmployeeCandidate(
            Guid candidateId,
            string displayName,
            EmployeeRole role,
            int skill,
            Money monthlySalary)
        {
            if (candidateId == Guid.Empty) throw new ArgumentException("CandidateId cannot be empty.", nameof(candidateId));
            if (string.IsNullOrWhiteSpace(displayName)) throw new ArgumentException("DisplayName cannot be empty.", nameof(displayName));

            CandidateId = candidateId;
            DisplayName = displayName.Trim();
            Role = role;
            Skill = skill < 1 ? 1 : (skill > 100 ? 100 : skill);
            MonthlySalary = monthlySalary;
        }
    }
}
