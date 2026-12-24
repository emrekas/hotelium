using System;
using System.Collections.Generic;
using Hotelium.Domain.Common;
using Hotelium.Domain.Properties;

namespace Hotelium.Domain.Rooms
{
    /// <summary>
    /// Physical rentable unit aggregate root enforcing INV-06 bookability invariant.
    /// </summary>
    public sealed class Unit
    {
        private readonly List<string> _attributeTags;

        public UnitId Id { get; }
        public UnitExternalRef? ExternalRef { get; }
        public string UnitNumber { get; }
        public RoomTypeId RoomTypeId { get; }
        public PlacedRoomId? PlacedRoomId { get; private set; }
        public int MaxOccupancy { get; }
        public IReadOnlyList<string> AttributeTags => _attributeTags;
        public UnitCondition Condition { get; private set; }
        public MaintenanceState Maintenance { get; private set; }
        public float WearLevel { get; private set; }
        public float ConditionScore => Clamp0100(100f - WearLevel);
        public int RenovatedUntilDay { get; private set; }
        public int LastRenovatedOnDay { get; private set; }
        public bool IsOccupied { get; private set; }
        public ReservationId? CurrentReservationId { get; private set; }
        public bool IsConnected { get; private set; }

        /// <summary>INV-06: placed on grid, connected to reception via corridor, and not OOO/OOI.</summary>
        public bool IsBookable =>
            PlacedRoomId.HasValue &&
            !PlacedRoomId.Value.IsEmpty &&
            IsConnected &&
            Maintenance != MaintenanceState.OutOfOrder &&
            Maintenance != MaintenanceState.OutOfInventory;

        public bool IsReadyForCheckIn =>
            IsBookable &&
            !IsOccupied &&
            Condition == UnitCondition.Clean;

        public Unit(
            UnitId id,
            UnitExternalRef? externalRef,
            string unitNumber,
            RoomTypeId roomTypeId,
            int maxOccupancy,
            IEnumerable<string>? attributeTags = null,
            UnitCondition initialCondition = UnitCondition.Clean,
            MaintenanceState initialMaintenance = MaintenanceState.None)
        {
            if (id.IsEmpty) throw new ArgumentException("UnitId cannot be empty.", nameof(id));
            if (string.IsNullOrWhiteSpace(unitNumber)) throw new ArgumentException("UnitNumber cannot be empty.", nameof(unitNumber));
            if (roomTypeId.IsEmpty) throw new ArgumentException("RoomTypeId cannot be empty.", nameof(roomTypeId));
            if (maxOccupancy < 1) throw new ArgumentOutOfRangeException(nameof(maxOccupancy), maxOccupancy, "MaxOccupancy must be >= 1.");

            Id = id;
            ExternalRef = externalRef;
            UnitNumber = unitNumber.Trim();
            RoomTypeId = roomTypeId;
            MaxOccupancy = maxOccupancy;
            _attributeTags = attributeTags != null ? new List<string>(attributeTags) : new List<string>();
            Condition = initialCondition;
            Maintenance = initialMaintenance;
        }

        public static Unit Rehydrate(
            UnitId id,
            UnitExternalRef? externalRef,
            string unitNumber,
            RoomTypeId roomTypeId,
            PlacedRoomId? placedRoomId,
            int maxOccupancy,
            IEnumerable<string>? attributeTags,
            UnitCondition condition,
            MaintenanceState maintenance,
            float wearLevel,
            bool isOccupied,
            ReservationId? currentReservationId,
            bool isConnected,
            int renovatedUntilDay = 0,
            int lastRenovatedOnDay = 0)
        {
            var unit = new Unit(id, externalRef, unitNumber, roomTypeId, maxOccupancy, attributeTags, condition, maintenance)
            {
                PlacedRoomId = placedRoomId,
                WearLevel = Clamp0100(wearLevel),
                IsOccupied = isOccupied,
                CurrentReservationId = currentReservationId,
                IsConnected = isConnected,
                RenovatedUntilDay = Math.Max(0, renovatedUntilDay),
                LastRenovatedOnDay = Math.Max(0, lastRenovatedOnDay)
            };
            return unit;
        }

        public void AssignPlacedRoom(PlacedRoomId placedRoomId, bool isConnected)
        {
            if (placedRoomId.IsEmpty) throw new ArgumentException("PlacedRoomId cannot be empty.", nameof(placedRoomId));
            PlacedRoomId = placedRoomId;
            IsConnected = isConnected;
        }

        public void UnassignPlacedRoom()
        {
            PlacedRoomId = null;
            IsConnected = false;
        }

        public void SetConnected(bool isConnected)
        {
            IsConnected = PlacedRoomId.HasValue && isConnected;
        }

        public void SetCondition(UnitCondition condition)
        {
            Condition = condition;
        }

        public void SetMaintenance(MaintenanceState maintenance)
        {
            Maintenance = maintenance;
        }

        public float AddWear(float delta)
        {
            WearLevel = Clamp0100(WearLevel + delta);
            return WearLevel;
        }

        public void ResetWear(float newLevel = 0f)
        {
            WearLevel = Clamp0100(newLevel);
        }

        public void MarkRenovated(int currentDayIndex, int boostDays)
        {
            WearLevel = 0f;
            if (Maintenance == MaintenanceState.OutOfService || Maintenance == MaintenanceState.OutOfOrder)
            {
                Maintenance = MaintenanceState.None;
            }

            LastRenovatedOnDay = Math.Max(0, currentDayIndex);
            RenovatedUntilDay = LastRenovatedOnDay + Math.Max(0, boostDays);
        }

        public void MarkOccupied(ReservationId reservationId)
        {
            if (reservationId.IsEmpty) throw new ArgumentException("ReservationId cannot be empty.", nameof(reservationId));
            IsOccupied = true;
            CurrentReservationId = reservationId;
        }

        public void MarkVacated()
        {
            IsOccupied = false;
            CurrentReservationId = null;
        }

        private static float Clamp0100(float value)
        {
            if (value < 0f) return 0f;
            if (value > 100f) return 100f;
            return value;
        }
    }
}
