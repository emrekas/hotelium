using System;
using System.Collections.Generic;
using Hotelium.Domain.Common;

namespace Hotelium.Domain.Market
{
    /// <summary>
    /// Post-MVP dynamic event hook (empty in vertical slice; SeasonMult = 1.0).
    /// </summary>
    public sealed class MarketEvent
    {
        private readonly List<GuestSegment> _affectedSegments;

        public EventId Id { get; }
        public string Name { get; }
        public GameDate StartDate { get; }
        public GameDate EndDate { get; }
        public float DemandMultiplier { get; }
        public IReadOnlyList<GuestSegment> AffectedSegments => _affectedSegments;

        public MarketEvent(
            EventId id,
            string name,
            GameDate startDate,
            GameDate endDate,
            float demandMultiplier,
            IEnumerable<GuestSegment>? affectedSegments = null)
        {
            if (id.IsEmpty) throw new ArgumentException("EventId cannot be empty.", nameof(id));
            if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("Event name cannot be empty.", nameof(name));
            if (endDate < startDate) throw new ArgumentException("EndDate cannot precede StartDate.");

            Id = id;
            Name = name.Trim();
            StartDate = startDate;
            EndDate = endDate;
            DemandMultiplier = demandMultiplier;
            _affectedSegments = affectedSegments != null
                ? new List<GuestSegment>(affectedSegments)
                : new List<GuestSegment>();
        }
    }
}
