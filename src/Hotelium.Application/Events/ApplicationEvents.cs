using System;
using Hotelium.Domain.Common;
using Hotelium.Simulation.Clock;

namespace Hotelium.Application.Events
{
    public sealed class GameStartedEvent
    {
        public HotelId HotelId { get; }
        public string HotelName { get; }
        public PropertyStartMode StartMode { get; }
        public ulong Seed { get; }

        public GameStartedEvent(HotelId hotelId, string hotelName, PropertyStartMode startMode, ulong seed)
        {
            HotelId = hotelId;
            HotelName = hotelName;
            StartMode = startMode;
            Seed = seed;
        }
    }

    public sealed class GameLoadedEvent
    {
        public string SlotId { get; }
        public bool UsedBackup { get; }
        public HotelId HotelId { get; }
        public int DayNumber { get; }

        public GameLoadedEvent(string slotId, bool usedBackup, HotelId hotelId, int dayNumber)
        {
            SlotId = slotId;
            UsedBackup = usedBackup;
            HotelId = hotelId;
            DayNumber = dayNumber;
        }
    }

    public sealed class GameSavedEvent
    {
        public string SlotId { get; }
        public string DisplayName { get; }
        public int DayNumber { get; }

        public GameSavedEvent(string slotId, string displayName, int dayNumber)
        {
            SlotId = slotId;
            DisplayName = displayName;
            DayNumber = dayNumber;
        }
    }

    public sealed class SaveFailedNotification
    {
        public string SlotId { get; }
        public string ErrorCode { get; }
        public string ErrorMessage { get; }
        public bool IsAutosave { get; }

        public SaveFailedNotification(string slotId, string errorCode, string errorMessage, bool isAutosave)
        {
            SlotId = slotId;
            ErrorCode = errorCode;
            ErrorMessage = errorMessage;
            IsAutosave = isAutosave;
        }
    }

    public sealed class SimulationSpeedChangedEvent
    {
        public SimulationSpeed PreviousSpeed { get; }
        public SimulationSpeed NewSpeed { get; }

        public SimulationSpeedChangedEvent(SimulationSpeed previousSpeed, SimulationSpeed newSpeed)
        {
            PreviousSpeed = previousSpeed;
            NewSpeed = newSpeed;
        }
    }

    public sealed class PropertyCachedEvent
    {
        public string ProviderName { get; }
        public string ExternalPropertyId { get; }
        public string Name { get; }

        public PropertyCachedEvent(string providerName, string externalPropertyId, string name)
        {
            ProviderName = providerName;
            ExternalPropertyId = externalPropertyId;
            Name = name;
        }
    }

    public sealed class AutoPlaceCompletedEvent
    {
        public int PlacedRoomsCount { get; }
        public int PlacedGuestRoomsCount { get; }
        public int SkippedGuestRoomsCount { get; }

        public AutoPlaceCompletedEvent(int placedRoomsCount, int placedGuestRoomsCount, int skippedGuestRoomsCount)
        {
            PlacedRoomsCount = placedRoomsCount;
            PlacedGuestRoomsCount = placedGuestRoomsCount;
            SkippedGuestRoomsCount = skippedGuestRoomsCount;
        }
    }

    public sealed class RoomPriceChangedEvent
    {
        public RoomTypeId RoomTypeId { get; }
        public decimal NewNightlyRate { get; }
        public string CurrencyCode { get; }

        public RoomPriceChangedEvent(RoomTypeId roomTypeId, decimal newNightlyRate, string currencyCode)
        {
            RoomTypeId = roomTypeId;
            NewNightlyRate = newNightlyRate;
            CurrencyCode = currencyCode;
        }
    }

    public sealed class MarketingCampaignChangedEvent
    {
        public MarketingTier NewTier { get; }

        public MarketingCampaignChangedEvent(MarketingTier newTier)
        {
            NewTier = newTier;
        }
    }

    public sealed class CandidatePoolRefreshedEvent
    {
        public int CandidateCount { get; }
        public bool ChargedFee { get; }

        public CandidatePoolRefreshedEvent(int candidateCount, bool chargedFee)
        {
            CandidateCount = candidateCount;
            ChargedFee = chargedFee;
        }
    }
}
