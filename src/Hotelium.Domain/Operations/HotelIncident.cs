using System;
using Hotelium.Domain.Common;

namespace Hotelium.Domain.Operations
{
    public sealed class HotelIncident
    {
        public const int DefaultEscalationWindowMinutes = 30;

        public Guid Id { get; }
        public IncidentType Type { get; }
        public PlacedRoomId? TargetPlacedRoomId { get; }
        public UnitId? TargetUnitId { get; }
        public ReservationId? TargetReservationId { get; }
        public long CreatedAtGameMinute { get; }
        public long EscalationDeadlineGameMinute { get; }
        public int Severity { get; }
        public decimal SuggestedCompensation { get; }
        public IncidentStatus Status { get; private set; }
        public IncidentResponse? ChosenResponse { get; private set; }
        public long? ResolvedAtGameMinute { get; private set; }
        public string Summary { get; }

        public HotelIncident(
            Guid id,
            IncidentType type,
            PlacedRoomId? targetPlacedRoomId,
            UnitId? targetUnitId,
            ReservationId? targetReservationId,
            long createdAtGameMinute,
            long escalationDeadlineGameMinute,
            int severity,
            decimal suggestedCompensation,
            string summary)
        {
            if (id == Guid.Empty) throw new ArgumentException("Incident Id cannot be empty.", nameof(id));
            Id = id;
            Type = type;
            TargetPlacedRoomId = targetPlacedRoomId;
            TargetUnitId = targetUnitId;
            TargetReservationId = targetReservationId;
            CreatedAtGameMinute = createdAtGameMinute;
            EscalationDeadlineGameMinute = Math.Max(createdAtGameMinute + 1, escalationDeadlineGameMinute);
            Severity = Math.Max(1, Math.Min(3, severity));
            SuggestedCompensation = Math.Max(0m, suggestedCompensation);
            Status = IncidentStatus.Active;
            Summary = summary ?? string.Empty;
        }

        public static HotelIncident Rehydrate(
            Guid id,
            IncidentType type,
            PlacedRoomId? targetPlacedRoomId,
            UnitId? targetUnitId,
            ReservationId? targetReservationId,
            long createdAtGameMinute,
            long escalationDeadlineGameMinute,
            int severity,
            decimal suggestedCompensation,
            IncidentStatus status,
            IncidentResponse? chosenResponse,
            long? resolvedAtGameMinute,
            string summary)
        {
            return new HotelIncident(
                id,
                type,
                targetPlacedRoomId,
                targetUnitId,
                targetReservationId,
                createdAtGameMinute,
                escalationDeadlineGameMinute,
                severity,
                suggestedCompensation,
                summary)
            {
                Status = status,
                ChosenResponse = chosenResponse,
                ResolvedAtGameMinute = resolvedAtGameMinute
            };
        }

        public void Resolve(IncidentResponse response, long gameMinute)
        {
            if (Status != IncidentStatus.Active)
            {
                return;
            }

            Status = IncidentStatus.Resolved;
            ChosenResponse = response;
            ResolvedAtGameMinute = gameMinute;
        }

        public void Escalate()
        {
            if (Status != IncidentStatus.Active)
            {
                return;
            }

            Status = IncidentStatus.Escalated;
        }
    }
}
