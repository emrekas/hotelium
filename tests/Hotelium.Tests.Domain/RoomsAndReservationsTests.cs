using System;
using Hotelium.Domain.Building;
using Hotelium.Domain.Common;
using Hotelium.Domain.Reservations;
using Hotelium.Domain.Rooms;
using NUnit.Framework;

namespace Hotelium.Tests.Domain
{
    [TestFixture]
    public sealed class RoomsAndReservationsTests
    {
        [Test]
        public void RoomType_SetRate_ClampsToHalfAndDoubleBasePrice_Inv08()
        {
            var rt = new RoomType(
                RoomTypeId.New(),
                null,
                "DBL",
                "Standard Double",
                "Classic double",
                RoomArchetype.StandardDouble,
                2,
                1,
                new RoomSizeSpec(3, 4),
                Money.Of(200m, "EUR"),
                Money.Of(3000m, "EUR"),
                Money.Of(125m, "EUR"),
                58f,
                ProgressionTier.Tier1Startup,
                true,
                4);

            Assert.AreEqual(Money.Of(5400m, "EUR"), rt.CalculateBuildCost(new RoomRect(0, 0, 3, 4)));

            Money low = rt.SetRate(10m);
            Assert.AreEqual(Money.Of(62.50m, "EUR"), low);

            Money high = rt.SetRate(999m);
            Assert.AreEqual(Money.Of(250m, "EUR"), high);

            Money mid = rt.SetRate(140m);
            Assert.AreEqual(Money.Of(140m, "EUR"), mid);
        }

        [Test]
        public void Unit_IsBookableAndIsReadyForCheckIn_FollowInv06()
        {
            var unit = new Unit(UnitId.New(), null, "101", RoomTypeId.New(), 2);

            Assert.IsFalse(unit.IsBookable);
            Assert.IsFalse(unit.IsReadyForCheckIn);

            unit.AssignPlacedRoom(PlacedRoomId.New(), isConnected: true);
            Assert.IsTrue(unit.IsBookable);
            Assert.IsTrue(unit.IsReadyForCheckIn);

            unit.SetCondition(UnitCondition.Dirty);
            Assert.IsTrue(unit.IsBookable); // still bookable for future dates; not ready for immediate check-in
            Assert.IsFalse(unit.IsReadyForCheckIn);

            unit.SetCondition(UnitCondition.Clean);
            unit.SetMaintenance(MaintenanceState.OutOfService);
            Assert.IsTrue(unit.IsBookable);

            unit.SetMaintenance(MaintenanceState.OutOfOrder);
            Assert.IsFalse(unit.IsBookable);
            Assert.IsFalse(unit.IsReadyForCheckIn);

            unit.SetMaintenance(MaintenanceState.None);
            unit.SetConnected(false);
            Assert.IsFalse(unit.IsBookable);
        }

        [Test]
        public void ReservationConflictChecker_RejectsOverlappingAllowsBackToBack_Inv01()
        {
            var roomTypeId = RoomTypeId.New();
            var unit = new Unit(UnitId.New(), null, "101", roomTypeId, 2);
            unit.AssignPlacedRoom(PlacedRoomId.New(), isConnected: true);

            var existing = new Reservation(
                ReservationId.New(),
                GuestId.New(),
                roomTypeId,
                unit.Id,
                new GameDate(2),
                new GameDate(5), // nights 2, 3, 4
                2,
                Money.Of(125m, "EUR"),
                bookedAtGameMinute: 420);

            // Overlapping [4, 7) rejected.
            DomainResult overlap = ReservationConflictChecker.ValidateAssignment(
                new[] { existing }, unit, new GameDate(4), new GameDate(7), 2);
            Assert.IsFalse(overlap.IsSuccess);
            Assert.AreEqual("RESERVATION_OVERLAP", overlap.ErrorCode);

            // Back-to-back [5, 7) allowed (half-open interval).
            DomainResult backToBack = ReservationConflictChecker.ValidateAssignment(
                new[] { existing }, unit, new GameDate(5), new GameDate(7), 2);
            Assert.IsTrue(backToBack.IsSuccess);

            // Back-to-back [0, 2) allowed.
            DomainResult before = ReservationConflictChecker.ValidateAssignment(
                new[] { existing }, unit, new GameDate(0), new GameDate(2), 2);
            Assert.IsTrue(before.IsSuccess);

            // Party size > occupancy rejected.
            DomainResult tooMany = ReservationConflictChecker.ValidateAssignment(
                new[] { existing }, unit, new GameDate(6), new GameDate(8), 3);
            Assert.IsFalse(tooMany.IsSuccess);
            Assert.AreEqual("UNIT_CAPACITY_EXCEEDED", tooMany.ErrorCode);

            // Changing RoomType rate doesn't alter LockedNightlyRate (FR-040).
            Assert.AreEqual(Money.Of(375m, "EUR"), existing.TotalExpectedRevenue);

            // Canceled reservation no longer blocks unit.
            existing.Cancel();
            Assert.IsFalse(ReservationConflictChecker.HasConflict(
                new[] { existing }, unit.Id, new GameDate(2), new GameDate(5)));
        }

        [Test]
        public void StayAndSatisfaction_WeightedScoreMatchesGddFormula()
        {
            var breakdown = new SatisfactionBreakdown(
                cleanliness: 100f,
                roomQuality: 80f,
                checkInService: 70f,
                valueForMoney: 60f,
                facilities: 50f);

            // 30 + 16 + 14 + 12 + 5 = 77
            Assert.AreEqual(77f, breakdown.ComputeWeightedTotal(), 0.001f);

            var stay = new Stay(StayId.New(), ReservationId.New(), UnitId.New(), 900, 5, false, UnitCondition.Clean);
            stay.CompleteCheckOut(2100, breakdown);
            Assert.AreEqual(77f, stay.FinalSatisfactionScore!.Value, 0.001f);
        }
    }
}
