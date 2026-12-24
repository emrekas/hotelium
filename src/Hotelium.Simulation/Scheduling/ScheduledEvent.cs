using System;
using System.Collections.Generic;

namespace Hotelium.Simulation.Scheduling
{
    public static class ScheduledEventTypes
    {
        public const string NightAudit = "NightAudit";
        public const string DailyDemandRoll = "DailyDemandRoll";
        public const string GuestInquiryArrival = "GuestInquiryArrival";
        public const string CheckOutWindowStart = "CheckOutWindowStart";
        public const string CheckInArrival = "CheckInArrival";
        public const string ReservationNoShowCheck = "ReservationNoShowCheck";
        public const string CandidatePoolRefresh = "CandidatePoolRefresh";
        public const string MonthlyCycle = "MonthlyCycle";
    }

    public sealed class ScheduledEvent : IComparable<ScheduledEvent>
    {
        public long ExecuteAtGameMinute { get; }
        public long SequenceId { get; }
        public string EventType { get; }
        public Guid? ReferenceId { get; }
        public int? IntPayload { get; }
        public string? StringPayload { get; }

        public ScheduledEvent(
            long executeAtGameMinute,
            long sequenceId,
            string eventType,
            Guid? referenceId = null,
            int? intPayload = null,
            string? stringPayload = null)
        {
            if (string.IsNullOrWhiteSpace(eventType))
            {
                throw new ArgumentException("EventType cannot be null or whitespace.", nameof(eventType));
            }

            ExecuteAtGameMinute = executeAtGameMinute;
            SequenceId = sequenceId;
            EventType = eventType;
            ReferenceId = referenceId;
            IntPayload = intPayload;
            StringPayload = stringPayload;
        }

        public int CompareTo(ScheduledEvent? other)
        {
            if (other is null) return 1;
            int cmp = ExecuteAtGameMinute.CompareTo(other.ExecuteAtGameMinute);
            return cmp != 0 ? cmp : SequenceId.CompareTo(other.SequenceId);
        }
    }

    public sealed class ScheduledEventComparer : IComparer<ScheduledEvent>
    {
        public static readonly ScheduledEventComparer Instance = new ScheduledEventComparer();

        public int Compare(ScheduledEvent? x, ScheduledEvent? y)
        {
            if (ReferenceEquals(x, y)) return 0;
            if (x is null) return -1;
            if (y is null) return 1;
            return x.CompareTo(y);
        }
    }
}
