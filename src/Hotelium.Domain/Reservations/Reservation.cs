using System;
using System.Collections.Generic;
using Hotelium.Domain.Common;

namespace Hotelium.Domain.Reservations
{
    public sealed class Reservation
    {
        private readonly List<StayEventRecord> _stayEvents = new List<StayEventRecord>();

        public ReservationId Id { get; }
        public GuestId GuestId { get; }
        public RoomTypeId RoomTypeId { get; }
        public UnitId? AssignedUnitId { get; private set; }
        public GameDate CheckInDate { get; }
        public GameDate CheckOutDate { get; }
        public int Nights => CheckOutDate - CheckInDate;
        public int PartySize { get; }
        public Money LockedNightlyRate { get; }
        public Money TotalExpectedRevenue => LockedNightlyRate * Nights;
        public ReservationStatus Status { get; private set; }
        public long BookedAtGameMinute { get; }
        public LocalFolio Folio { get; }
        public BookingChannel Channel { get; private set; }
        public bool IsCritic { get; private set; }
        public bool CriticRevealed { get; private set; }
        public IReadOnlyList<StayEventRecord> StayEvents => _stayEvents;

        public bool IsActive => Status == ReservationStatus.Confirmed || Status == ReservationStatus.InHouse;

        public Reservation(
            ReservationId id,
            GuestId guestId,
            RoomTypeId roomTypeId,
            UnitId? assignedUnitId,
            GameDate checkInDate,
            GameDate checkOutDate,
            int partySize,
            Money lockedNightlyRate,
            long bookedAtGameMinute,
            LocalFolio? folio = null,
            BookingChannel channel = BookingChannel.Direct,
            bool isCritic = false)
        {
            if (id.IsEmpty) throw new ArgumentException("ReservationId cannot be empty.", nameof(id));
            if (guestId.IsEmpty) throw new ArgumentException("GuestId cannot be empty.", nameof(guestId));
            if (roomTypeId.IsEmpty) throw new ArgumentException("RoomTypeId cannot be empty.", nameof(roomTypeId));
            if (checkOutDate <= checkInDate)
            {
                throw new ArgumentException("CheckOutDate must be strictly after CheckInDate.");
            }
            if (partySize < 1) throw new ArgumentOutOfRangeException(nameof(partySize), partySize, "PartySize must be >= 1.");
            if (lockedNightlyRate.Amount < 0m) throw new ArgumentOutOfRangeException(nameof(lockedNightlyRate), "LockedNightlyRate cannot be negative.");

            Id = id;
            GuestId = guestId;
            RoomTypeId = roomTypeId;
            AssignedUnitId = assignedUnitId;
            CheckInDate = checkInDate;
            CheckOutDate = checkOutDate;
            PartySize = partySize;
            LockedNightlyRate = lockedNightlyRate;
            Status = ReservationStatus.Confirmed;
            BookedAtGameMinute = bookedAtGameMinute;
            Folio = folio ?? new LocalFolio(lockedNightlyRate.CurrencyCode);
            Channel = channel;
            IsCritic = isCritic;
            CriticRevealed = false;
        }

        public static Reservation Rehydrate(
            ReservationId id,
            GuestId guestId,
            RoomTypeId roomTypeId,
            UnitId? assignedUnitId,
            GameDate checkInDate,
            GameDate checkOutDate,
            int partySize,
            Money lockedNightlyRate,
            ReservationStatus status,
            long bookedAtGameMinute,
            LocalFolio folio,
            BookingChannel channel = BookingChannel.Direct,
            bool isCritic = false,
            bool criticRevealed = false,
            IEnumerable<StayEventRecord>? stayEvents = null)
        {
            var res = new Reservation(
                id, guestId, roomTypeId, assignedUnitId, checkInDate, checkOutDate,
                partySize, lockedNightlyRate, bookedAtGameMinute, folio, channel, isCritic)
            {
                Status = status,
                CriticRevealed = criticRevealed
            };
            if (stayEvents != null)
            {
                res._stayEvents.AddRange(stayEvents);
            }
            return res;
        }

        public void SetChannel(BookingChannel channel) => Channel = channel;
        public void SetCritic(bool isCritic, bool revealed = false)
        {
            IsCritic = isCritic;
            CriticRevealed = revealed;
        }

        public void RevealCritic()
        {
            if (IsCritic)
            {
                CriticRevealed = true;
            }
        }

        public void RecordStayEvent(long gameMinute, StayEventCode code, float delta, string detail = "")
        {
            _stayEvents.Add(new StayEventRecord(gameMinute, code, delta, detail));
        }

        public bool HasStayEvent(StayEventCode code)
        {
            for (int i = 0; i < _stayEvents.Count; i++)
            {
                if (_stayEvents[i].Code == code) return true;
            }

            return false;
        }

        /// <summary>Checks half-open interval [CheckInDate, CheckOutDate) overlap.</summary>
        public bool OverlapsDateRange(GameDate checkIn, GameDate checkOut)
            => CheckInDate < checkOut && CheckOutDate > checkIn;

        public void AssignUnit(UnitId unitId)
        {
            if (unitId.IsEmpty) throw new ArgumentException("UnitId cannot be empty.", nameof(unitId));
            if (Status != ReservationStatus.Confirmed)
            {
                throw new InvalidOperationException($"Cannot reassign unit when reservation status is '{Status}'.");
            }

            AssignedUnitId = unitId;
        }

        public void MarkInHouse()
        {
            if (Status != ReservationStatus.Confirmed)
            {
                throw new InvalidOperationException($"Cannot check in reservation in status '{Status}'.");
            }

            if (!AssignedUnitId.HasValue || AssignedUnitId.Value.IsEmpty)
            {
                throw new InvalidOperationException("Cannot check in reservation without an assigned unit.");
            }

            Status = ReservationStatus.InHouse;
        }

        public void MarkCheckedOut()
        {
            if (Status != ReservationStatus.InHouse)
            {
                throw new InvalidOperationException($"Cannot check out reservation in status '{Status}'.");
            }

            Status = ReservationStatus.CheckedOut;
            Folio.Close();
        }

        public void Cancel()
        {
            if (Status != ReservationStatus.Confirmed)
            {
                throw new InvalidOperationException($"Cannot cancel reservation in status '{Status}'.");
            }

            Status = ReservationStatus.Canceled;
            Folio.Close();
        }

        public void MarkNoShow()
        {
            if (Status != ReservationStatus.Confirmed)
            {
                throw new InvalidOperationException($"Cannot mark reservation no-show in status '{Status}'.");
            }

            Status = ReservationStatus.NoShow;
            Folio.Close();
        }
    }
}
