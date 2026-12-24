using System;
using Hotelium.Domain.Common;

namespace Hotelium.Domain.Reservations
{
    public sealed class Stay
    {
        public StayId Id { get; }
        public ReservationId ReservationId { get; }
        public UnitId UnitId { get; }
        public long ActualCheckInMinute { get; }
        public long? ActualCheckOutMinute { get; private set; }
        public int CheckInWaitMinutes { get; }
        public bool ExperiencedUnreadyRoomDelay { get; }
        public UnitCondition ConditionAtCheckIn { get; }
        public float? FinalSatisfactionScore { get; private set; }
        public SatisfactionBreakdown? Breakdown { get; private set; }

        public Stay(
            StayId id,
            ReservationId reservationId,
            UnitId unitId,
            long actualCheckInMinute,
            int checkInWaitMinutes,
            bool experiencedUnreadyRoomDelay,
            UnitCondition conditionAtCheckIn)
        {
            if (id.IsEmpty) throw new ArgumentException("StayId cannot be empty.", nameof(id));
            if (reservationId.IsEmpty) throw new ArgumentException("ReservationId cannot be empty.", nameof(reservationId));
            if (unitId.IsEmpty) throw new ArgumentException("UnitId cannot be empty.", nameof(unitId));

            Id = id;
            ReservationId = reservationId;
            UnitId = unitId;
            ActualCheckInMinute = actualCheckInMinute;
            CheckInWaitMinutes = Math.Max(0, checkInWaitMinutes);
            ExperiencedUnreadyRoomDelay = experiencedUnreadyRoomDelay;
            ConditionAtCheckIn = conditionAtCheckIn;
        }

        public static Stay Rehydrate(
            StayId id,
            ReservationId reservationId,
            UnitId unitId,
            long actualCheckInMinute,
            long? actualCheckOutMinute,
            int checkInWaitMinutes,
            bool experiencedUnreadyRoomDelay,
            UnitCondition conditionAtCheckIn,
            float? finalSatisfactionScore,
            SatisfactionBreakdown? breakdown)
        {
            return new Stay(
                id, reservationId, unitId, actualCheckInMinute,
                checkInWaitMinutes, experiencedUnreadyRoomDelay, conditionAtCheckIn)
            {
                ActualCheckOutMinute = actualCheckOutMinute,
                FinalSatisfactionScore = finalSatisfactionScore,
                Breakdown = breakdown
            };
        }

        public void CompleteCheckOut(
            long actualCheckOutMinute,
            SatisfactionBreakdown breakdown,
            SatisfactionWeightsConfig? weights = null)
        {
            if (ActualCheckOutMinute.HasValue)
            {
                throw new InvalidOperationException("Stay is already checked out.");
            }

            ActualCheckOutMinute = actualCheckOutMinute;
            Breakdown = breakdown;
            FinalSatisfactionScore = breakdown.ComputeWeightedTotal(weights);
        }
    }
}
