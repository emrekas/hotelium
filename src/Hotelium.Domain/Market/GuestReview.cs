using System;
using Hotelium.Domain.Common;
using Hotelium.Domain.Reservations;

namespace Hotelium.Domain.Market
{
    public sealed class GuestReview
    {
        public ReviewId Id { get; }
        public ReservationId ReservationId { get; }
        public GameDate Day { get; }
        public GuestSegment Segment { get; }
        public float OverallScore { get; }
        public SatisfactionBreakdown Breakdown { get; }
        public string Headline { get; }
        public string BodyTemplateKey { get; }
        public string BodyRendered { get; }

        public GuestReview(
            ReviewId id,
            ReservationId reservationId,
            GameDate day,
            GuestSegment segment,
            float overallScore,
            SatisfactionBreakdown breakdown,
            string headline,
            string bodyTemplateKey,
            string bodyRendered)
        {
            if (id.IsEmpty) throw new ArgumentException("ReviewId cannot be empty.", nameof(id));
            Id = id;
            ReservationId = reservationId;
            Day = day;
            Segment = segment;
            OverallScore = overallScore < 0f ? 0f : (overallScore > 100f ? 100f : overallScore);
            Breakdown = breakdown;
            Headline = headline ?? string.Empty;
            BodyTemplateKey = bodyTemplateKey ?? string.Empty;
            BodyRendered = bodyRendered ?? string.Empty;
        }
    }
}
