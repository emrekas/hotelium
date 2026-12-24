using System;
using System.Collections.Generic;
using Hotelium.Domain.Common;
using Hotelium.Domain.Rooms;

namespace Hotelium.Domain.Reservations
{
    /// <summary>
    /// Domain service enforcing INV-01 (no overlapping active reservations on the same unit).
    /// </summary>
    public static class ReservationConflictChecker
    {
        public static bool HasConflict(
            IEnumerable<Reservation> existingReservations,
            UnitId unitId,
            GameDate checkInDate,
            GameDate checkOutDate,
            ReservationId? excludeReservationId = null)
        {
            if (existingReservations is null) throw new ArgumentNullException(nameof(existingReservations));
            if (checkOutDate <= checkInDate)
            {
                throw new ArgumentException("CheckOutDate must be strictly after CheckInDate.");
            }

            foreach (Reservation reservation in existingReservations)
            {
                if (!reservation.IsActive) continue;
                if (excludeReservationId.HasValue && reservation.Id == excludeReservationId.Value) continue;
                if (!reservation.AssignedUnitId.HasValue || reservation.AssignedUnitId.Value != unitId) continue;

                if (reservation.OverlapsDateRange(checkInDate, checkOutDate))
                {
                    return true;
                }
            }

            return false;
        }

        public static DomainResult ValidateAssignment(
            IEnumerable<Reservation> existingReservations,
            Unit unit,
            GameDate checkInDate,
            GameDate checkOutDate,
            int partySize,
            ReservationId? excludeReservationId = null)
        {
            if (existingReservations is null) throw new ArgumentNullException(nameof(existingReservations));
            if (unit is null) throw new ArgumentNullException(nameof(unit));

            if (checkOutDate <= checkInDate)
            {
                return DomainResult.Fail("RESERVATION_INVALID_DATES", "Check-out date must be after check-in date.");
            }

            if (!unit.IsBookable)
            {
                return DomainResult.Fail("UNIT_NOT_BOOKABLE", $"Unit '{unit.UnitNumber}' is not bookable.");
            }

            if (partySize > unit.MaxOccupancy)
            {
                return DomainResult.Fail("UNIT_CAPACITY_EXCEEDED", $"Party size {partySize} exceeds unit '{unit.UnitNumber}' capacity {unit.MaxOccupancy}.");
            }

            if (HasConflict(existingReservations, unit.Id, checkInDate, checkOutDate, excludeReservationId))
            {
                return DomainResult.Fail(
                    "RESERVATION_OVERLAP",
                    $"INV-01 violation: unit '{unit.UnitNumber}' already has an overlapping active reservation.");
            }

            return DomainResult.Ok();
        }
    }
}
