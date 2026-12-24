using System;
using System.Collections.Generic;
using Hotelium.Application.Abstractions;
using Hotelium.Domain.Building;
using Hotelium.Domain.Common;
using Hotelium.Simulation.Clock;

namespace Hotelium.Application.Commands
{
    public sealed class ImportPropertyCommand
    {
        public string ExternalPropertyId { get; }
        public PropertyImportOptions Options { get; }

        public ImportPropertyCommand(string externalPropertyId, PropertyImportOptions? options = null)
        {
            ExternalPropertyId = externalPropertyId ?? string.Empty;
            Options = options ?? new PropertyImportOptions();
        }
    }

    public sealed class StartNewGameCommand
    {
        public string ProviderName { get; }
        public string ExternalPropertyId { get; }
        public ulong Seed { get; }
        public PropertyStartMode? StartMode { get; }
        public SimulationSpeed InitialSpeed { get; }

        public StartNewGameCommand(
            string providerName,
            string externalPropertyId,
            ulong seed = 42UL,
            PropertyStartMode? startMode = null,
            SimulationSpeed initialSpeed = SimulationSpeed.Normal1x)
        {
            ProviderName = providerName ?? string.Empty;
            ExternalPropertyId = externalPropertyId ?? string.Empty;
            Seed = seed;
            StartMode = startMode;
            InitialSpeed = initialSpeed;
        }
    }

    public sealed class RestartPropertyCommand
    {
        public ulong? NewSeed { get; }
        public PropertyStartMode? StartMode { get; }

        public RestartPropertyCommand(ulong? newSeed = null, PropertyStartMode? startMode = null)
        {
            NewSeed = newSeed;
            StartMode = startMode;
        }
    }

    public sealed class AutoPlaceImportedRoomsCommand
    {
        public bool ChargeCost { get; }

        public AutoPlaceImportedRoomsCommand(bool chargeCost = true)
        {
            ChargeCost = chargeCost;
        }
    }

    public sealed class PlaceRoomCommand
    {
        public RoomCategory Category { get; }
        public RoomRect Bounds { get; }
        public IReadOnlyList<DoorPlacement> Doors { get; }
        public RoomTypeId? RoomTypeId { get; }
        public GridCoord? WorkAnchorTile { get; }

        public PlaceRoomCommand(
            RoomCategory category,
            RoomRect bounds,
            IReadOnlyList<DoorPlacement>? doors = null,
            RoomTypeId? roomTypeId = null,
            GridCoord? workAnchorTile = null)
        {
            Category = category;
            Bounds = bounds;
            Doors = doors ?? Array.Empty<DoorPlacement>();
            RoomTypeId = roomTypeId;
            WorkAnchorTile = workAnchorTile;
        }
    }

    public sealed class DemolishRoomCommand
    {
        public PlacedRoomId PlacedRoomId { get; }

        public DemolishRoomCommand(PlacedRoomId placedRoomId)
        {
            PlacedRoomId = placedRoomId;
        }
    }

    public sealed class ExpandGridCommand
    {
    }

    public sealed class SetRoomPriceCommand
    {
        public RoomTypeId RoomTypeId { get; }
        public decimal NightlyAmount { get; }

        public SetRoomPriceCommand(RoomTypeId roomTypeId, decimal nightlyAmount)
        {
            RoomTypeId = roomTypeId;
            NightlyAmount = nightlyAmount;
        }
    }

    public sealed class HireCandidateCommand
    {
        public Guid CandidateId { get; }

        public HireCandidateCommand(Guid candidateId)
        {
            CandidateId = candidateId;
        }
    }

    public sealed class HireEmployeeCommand
    {
        public string DisplayName { get; }
        public EmployeeRole Role { get; }
        public int Skill { get; }
        public decimal? MonthlySalaryOverride { get; }
        public int? ShiftStartMinuteOfDay { get; }

        public HireEmployeeCommand(
            string displayName,
            EmployeeRole role,
            int skill,
            decimal? monthlySalaryOverride = null,
            int? shiftStartMinuteOfDay = null)
        {
            DisplayName = displayName ?? string.Empty;
            Role = role;
            Skill = skill;
            MonthlySalaryOverride = monthlySalaryOverride;
            ShiftStartMinuteOfDay = shiftStartMinuteOfDay;
        }
    }

    public sealed class FireEmployeeCommand
    {
        public EmployeeId EmployeeId { get; }

        public FireEmployeeCommand(EmployeeId employeeId)
        {
            EmployeeId = employeeId;
        }
    }

    public sealed class RefreshCandidatesCommand
    {
        public bool ChargeFee { get; }

        public RefreshCandidatesCommand(bool chargeFee = true)
        {
            ChargeFee = chargeFee;
        }
    }

    public sealed class EmergencyRepairRoomCommand
    {
        public UnitId UnitId { get; }

        public EmergencyRepairRoomCommand(UnitId unitId)
        {
            UnitId = unitId;
        }
    }

    public sealed class TakeLoanCommand
    {
        public LoanTier Tier { get; }

        public TakeLoanCommand(LoanTier tier)
        {
            Tier = tier;
        }
    }

    public sealed class RepayLoanCommand
    {
        public LoanId LoanId { get; }
        public decimal Amount { get; }

        public RepayLoanCommand(LoanId loanId, decimal amount)
        {
            LoanId = loanId;
            Amount = amount;
        }
    }

    public sealed class SetMarketingCampaignCommand
    {
        public MarketingTier Tier { get; }

        public SetMarketingCampaignCommand(MarketingTier tier)
        {
            Tier = tier;
        }
    }

    public sealed class SetSimulationSpeedCommand
    {
        public SimulationSpeed Speed { get; }

        public SetSimulationSpeedCommand(SimulationSpeed speed)
        {
            Speed = speed;
        }
    }

    public sealed class TogglePauseCommand
    {
    }

    public sealed class SaveGameCommand
    {
        public string SlotId { get; }
        public string DisplayName { get; }

        public SaveGameCommand(string slotId, string? displayName = null)
        {
            SlotId = slotId ?? string.Empty;
            DisplayName = string.IsNullOrWhiteSpace(displayName) ? SlotId : displayName!;
        }
    }

    public sealed class LoadGameCommand
    {
        public string SlotId { get; }
        public bool UseBackup { get; }

        public LoadGameCommand(string slotId, bool useBackup = false)
        {
            SlotId = slotId ?? string.Empty;
            UseBackup = useBackup;
        }
    }
}
