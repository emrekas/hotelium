using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Hotelium.Application.Abstractions;
using Hotelium.Application.Commands;
using Hotelium.Application.Queries;
using Hotelium.Domain.Building;
using Hotelium.Domain.Common;
using Hotelium.Domain.World;
using Hotelium.Simulation.Clock;

namespace Hotelium.Application.Common
{
    /// <summary>
    /// Single presentation-facing entry point for Unity (WP-07, WP-08) and headless E2E tests.
    /// Returns immutable read models and CommandResult values with zero mutable Domain leaks.
    /// </summary>
    public interface IGameApplicationService
    {
        IGameEventBus Events { get; }
        CommandJournal Journal { get; }
        bool HasActiveGame { get; }
        string ActiveProviderName { get; }
        SaveRecoveryInfoDto? LastLoadFailure { get; }

        // Provider & import
        Task<CommandResult<ProviderConnectionStatus>> TestProviderConnectionAsync(
            CancellationToken cancellationToken = default);
        Task<CommandResult<IReadOnlyList<PropertySummaryDto>>> BrowsePropertiesAsync(
            PropertyBrowserFilter? filter = null,
            CancellationToken cancellationToken = default);
        Task<CommandResult<PropertySnapshot>> ImportPropertyAsync(
            ImportPropertyCommand command,
            CancellationToken cancellationToken = default);
        IReadOnlyList<CachedPropertySummaryDto> ListCachedProperties();
        Task<CommandResult<PropertySnapshot>> LoadCachedPropertyAsync(
            string providerName,
            string externalPropertyId,
            CancellationToken cancellationToken = default);

        // Game lifecycle
        CommandResult StartNewGameFromSnapshot(
            PropertySnapshot snapshot,
            ulong seed = 42UL,
            PropertyStartMode? startMode = null,
            SimulationSpeed initialSpeed = SimulationSpeed.Normal1x,
            bool includeStarterTeam = true,
            bool seedOpeningArrivals = true,
            DifficultyPreset difficulty = DifficultyPreset.Normal);
        Task<CommandResult> StartNewGameAsync(
            StartNewGameCommand command,
            CancellationToken cancellationToken = default);
        CommandResult RestartProperty(RestartPropertyCommand? command = null);

        // Build
        CommandResult<PlacedRoomId> PlaceRoom(PlaceRoomCommand command);
        CommandResult<DemolishRoomResultDto> DemolishRoom(DemolishRoomCommand command);
        CommandResult ExpandGrid();
        CommandResult<AutoPlaceResultDto> AutoPlaceImportedRooms(bool chargeCost = true);

        // Operations & Staff
        CommandResult<EmployeeId> HireCandidate(Guid candidateId);
        CommandResult<EmployeeId> HireEmployee(HireEmployeeCommand command);
        CommandResult FireEmployee(EmployeeId employeeId);
        CommandResult SendEmployeeToBreak(EmployeeId employeeId);
        CommandResult GiveEmployeeRaise(EmployeeId employeeId, decimal percentIncrease = 0.10m);
        CommandResult SetEmployeeShift(EmployeeId employeeId, int shiftStartMinuteOfDay, int shiftDurationMinutes = 480);
        CommandResult RefreshCandidates(bool chargeFee = true);
        CommandResult TriggerEmergencyRepair(UnitId unitId);
        Hotelium.Domain.Operations.StaffPolicySettings GetStaffPolicy();
        CommandResult SetStaffPolicy(Hotelium.Domain.Operations.StaffPolicySettings policy);

        // Incidents
        IReadOnlyList<HotelIncidentDto> GetActiveIncidents();
        CommandResult ResolveIncident(Guid incidentId, IncidentResponse response);

        // Room Furniture / Equipment
        IReadOnlyList<FurnitureItemDto> GetFurnitureCatalog(RoomCategory? category = null);
        CommandResult PlaceFurniture(PlacedRoomId roomId, string itemKey);
        CommandResult<decimal> RemoveFurniture(PlacedRoomId roomId, string itemKey);

        // Build Undo / Redo & Room Blueprint Templates
        bool CanUndo { get; }
        bool CanRedo { get; }
        string UndoDescription { get; }
        string RedoDescription { get; }
        CommandResult UndoBuildAction();
        CommandResult RedoBuildAction();
        CommandResult<RoomBlueprintDto> SaveRoomTemplate(PlacedRoomId roomId, string name);
        IReadOnlyList<RoomBlueprintDto> GetRoomTemplates();
        CommandResult DeleteRoomTemplate(Guid templateId);
        CommandResult<PlacedRoomId> PlaceRoomTemplate(Guid templateId, int x, int y, bool rotated = false, string? doorSideHint = null);

        // Market, Channels & Finance
        CommandResult<decimal> SetRoomTypeRate(RoomTypeId roomTypeId, decimal nightlyAmount);
        CommandResult SetMarketingTier(MarketingTier tier);
        ChannelMixDto GetChannelMix();
        CommandResult SetOtaShare(float otaSharePercent);
        CommandResult<LoanId> TakeLoan(LoanTier tier);
        CommandResult RepayLoan(LoanId loanId, decimal amount);

        // Night Reports
        IReadOnlyList<NightReportDto> GetNightReports(int limit = 14);
        NightReportDto? GetLatestNightReport();

        // Wave I: Challenge, Rivals, Compliance & Renovation
        CommandResult MatchRivalRate(string rivalId);
        CommandResult LaunchCounterPromo(string rivalId);
        CommandResult PayRetentionBonus(EmployeeId employeeId);
        CommandResult<decimal> RenovateRoom(PlacedRoomId roomId);
        CommandResult ResolveInspectionViolation(Guid violationId);
        IReadOnlyList<RivalHotelDto> GetRivalsView();
        ComplianceReadModel GetComplianceView();

        // Wave J: Mentor Mission Chain
        MentorMissionReadModel GetMentorMissionView();
        CommandResult ClaimMentorMissionReward(ClaimMentorMissionCommand command);

        // Tycoon Depth: Research, Multi-Floor, World Map Empire & Executive Decisions
        CommandResult StartResearch(string nodeId);
        CommandResult CancelResearch();
        CommandResult ConstructNewFloor();
        CommandResult SetHotelConcept(HotelConceptType concept);
        CommandResult LaunchCountryHotel(string countryCode, string hotelName, HotelConceptType concept);
        CommandResult SwitchActiveHotel(string branchId);
        CommandResult UpgradeBranchHotel(string branchId);
        CommandResult ResolveExecutiveDecision(string decisionId, int optionIndex);
        ResearchViewDto GetResearchView();
        WorldMapViewDto GetWorldMapView();
        IReadOnlyList<ExecutiveDecisionDto> GetExecutiveDecisionsView();

        // Simulation loop
        CommandResult SetSpeed(SimulationSpeed speed);
        CommandResult TogglePause();
        TickResultDto Advance(double realDeltaSeconds);
        TickResultDto AdvanceTicks(int count);
        TickResultDto AdvanceDays(int days);

        // Save / Load
        Task<CommandResult> SaveGameAsync(
            string slotId,
            string? displayName = null,
            CancellationToken cancellationToken = default);
        Task<CommandResult> LoadGameAsync(
            string slotId,
            bool useBackup = false,
            CancellationToken cancellationToken = default);
        IReadOnlyList<SaveSlotSummaryDto> ListSaveSlots();
        Task<CommandResult> DeleteSaveSlotAsync(
            string slotId,
            CancellationToken cancellationToken = default);

        // Determinism & integrity helpers
        string ComputeStateHash();
        string ComputeLedgerHash();

        // Queries / Read Models
        KpiSummaryDto GetKpiSummary();
        FloorGridReadModel GetGridView();
        RoomDetailDto? GetRoomDetails(PlacedRoomId placedRoomId);
        IReadOnlyList<RoomTypeViewDto> GetRoomTypesView();
        IReadOnlyList<UnitViewDto> GetUnitsView();
        StaffRosterReadModel GetStaffView();
        FinanceDashboardReadModel GetFinanceView(int rangeDays = 30);
        LoansReadModel GetLoansView();
        MarketDashboardReadModel GetMarketView();
        ReviewsReadModel GetReviewsView(int limit = 50);
        ReservationsReadModel GetReservationsView(int limit = 100);
        ProgressionReadModel GetProgressionView();
        IReadOnlyList<AgentProxyDto> GetAgentsView();
        IReadOnlyList<GuestProxyDto> GetGuestAgentsView();
        IReadOnlyList<ActiveTaskViewDto> GetActiveTasksView();
        IReadOnlyList<ObjectiveStatusDto> GetStarterObjectives();
        IReadOnlyList<EventLogEntryDto> GetEventLog(int limit = 100);
        GameOverSummaryDto? GetBankruptcySummary();
        GameSnapshotReadModel GetFullSnapshot(int financeRangeDays = 30, int reviewLimit = 50, int eventLimit = 100);
    }
}
