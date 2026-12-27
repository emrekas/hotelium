using System;
using System.Collections.Generic;
using Hotelium.Domain.Building;
using Hotelium.Domain.Common;
using Hotelium.Domain.Research;
using Hotelium.Domain.World;
using Hotelium.Simulation.Clock;

namespace Hotelium.Application.Queries
{
    public sealed class KpiSummaryDto
    {
        public string HotelName { get; set; } = string.Empty;
        public string ExternalCode { get; set; } = string.Empty;
        public string City { get; set; } = string.Empty;
        public string CountryCode { get; set; } = string.Empty;
        public string CurrencyCode { get; set; } = "EUR";
        public string CurrencySymbol { get; set; } = "\u20AC";
        public int DayNumber { get; set; } = 1;
        public int DayIndex { get; set; }
        public int MinuteOfDay { get; set; }
        public string FormattedTime { get; set; } = "07:00";
        public long TotalGameMinutes { get; set; }
        public SimulationSpeed SimulationSpeed { get; set; } = SimulationSpeed.Normal1x;
        public decimal CashBalance { get; set; }
        public float ReputationScore { get; set; }
        public float StarRating { get; set; }
        public int BookableRoomCount { get; set; }
        public int TotalPlacedRooms { get; set; }
        public int TotalImportedUnits { get; set; }
        public int StaffCount { get; set; }
        public float OccupancyPercent { get; set; }
        public decimal Adr { get; set; }
        public decimal RevPar { get; set; }
        public decimal TodayOperatingProfit { get; set; }
        public float CashRunwayDays { get; set; }
        public bool IsOverdraft { get; set; }
        public int ConsecutiveOverdraftDays { get; set; }
        public int OverdraftDaysRemaining { get; set; }
        public ProgressionTier CurrentTier { get; set; } = ProgressionTier.Tier1Startup;
        public int ProfitableMonthsCount { get; set; }
        public bool IsBankrupt { get; set; }
        public BankruptcyReason? BankruptcyCause { get; set; }
        public bool HasHousekeepingRoom { get; set; }
        public bool HasStaffRoom { get; set; }
        public bool HasReception { get; set; }
        public int TurnedAwayToday { get; set; }
        public int TotalTurnedAway { get; set; }
        public WeatherCondition TodayWeather { get; set; }
        public bool IsWeekend { get; set; }
        public string ActiveCalendarEvent { get; set; } = string.Empty;
        public decimal Goppar { get; set; }
        public float DirectSharePct { get; set; } = 50f;
        public int PrestigePoints { get; set; }
        public int ActiveIncidentCount { get; set; }

        // Wave I challenge, cash-flow pressure, insolvency, macro & compliance read-model fields
        public DifficultyPreset Difficulty { get; set; } = DifficultyPreset.Normal;
        public decimal ProjectedDailyNetCashFlow { get; set; }
        public decimal DailyRentAmount { get; set; }
        public decimal DailyUtilitiesAmount { get; set; }
        public decimal DailyPropertyTaxAccrual { get; set; }
        public decimal DailyInterestAmount { get; set; }
        public decimal DailyInspectionFinesAmount { get; set; }
        public decimal TotalRenovationSpend { get; set; }
        public bool InsolvencyWarningActive { get; set; }
        public int InsolvencyDaysRemaining { get; set; }
        public int ConsecutiveNegativeDays { get; set; }
        public decimal OverdraftInterestRateDaily { get; set; } = 0.01m;
        public EconomicPhase EconomicPhase { get; set; } = EconomicPhase.Normal;
        public float MacroDemandMultiplier { get; set; } = 1.0f;
        public float MacroWageMultiplier { get; set; } = 1.0f;
        public string EconomicForecast { get; set; } = string.Empty;
        public int NextInspectionDayNumber { get; set; }
        public int UnresolvedViolationCount { get; set; }
        public bool CrisisRecoveryActive { get; set; }
        public int CrisisRecoveryDaysRemaining { get; set; }

        // Tycoon depth: Research, Empire & Decisions summary
        public string? ActiveResearchName { get; set; }
        public int ActiveResearchProgressDays { get; set; }
        public int ActiveResearchRequiredDays { get; set; }
        public int CompletedResearchCount { get; set; }
        public int TotalResearchCount { get; set; }
        public string ActiveCountryCode { get; set; } = "DE";
        public string ActiveCountryName { get; set; } = "Germany";
        public string ActiveCityName { get; set; } = "Munich";
        public string ActiveConceptName { get; set; } = "Standard City";
        public int OwnedHotelsCount { get; set; } = 1;
        public decimal EmpireDailyProfit { get; set; }
        public int PendingDecisionsCount { get; set; }
        public int UnlockedFloors { get; set; } = 1;
    }

    public sealed class DoorDto
    {
        public int RoomEdgeX { get; set; }
        public int RoomEdgeY { get; set; }
        public int AdjacentX { get; set; }
        public int AdjacentY { get; set; }
    }

    public sealed class PlacedRoomDto
    {
        public PlacedRoomId Id { get; set; }
        public RoomCategory Category { get; set; }
        public RoomTypeId? RoomTypeId { get; set; }
        public string RoomTypeCode { get; set; } = string.Empty;
        public string RoomTypeName { get; set; } = string.Empty;
        public UnitId? LinkedUnitId { get; set; }
        public string Label { get; set; } = string.Empty;
        public int X { get; set; }
        public int Y { get; set; }
        public int Width { get; set; }
        public int Height { get; set; }
        public int WorkAnchorX { get; set; }
        public int WorkAnchorY { get; set; }
        public IReadOnlyList<DoorDto> Doors { get; set; } = Array.Empty<DoorDto>();
        public decimal BuildCostPaid { get; set; }
        public decimal DemolishRefund { get; set; }
        public bool IsConnectedToEntrance { get; set; }
        public bool IsConnectedToReception { get; set; }
        public UnitCondition? Condition { get; set; }
        public MaintenanceState? Maintenance { get; set; }
        public float WearLevel { get; set; }
        public bool IsOccupied { get; set; }
        public bool IsBookable { get; set; }
        public bool HasWarning { get; set; }
        public IReadOnlyList<string> InstalledFurnitureKeys { get; set; } = Array.Empty<string>();
        public float RoomQualityScore { get; set; } = 50f;
        public int RoomQualityStars { get; set; } = 3;
        public float ConditionScore { get; set; } = 100f;
        public decimal RenovationQuote { get; set; }
        public bool IsRenovationBoostActive { get; set; }
        public int FloorIndex { get; set; }
    }

    public sealed class FloorGridReadModel
    {
        public int Width { get; set; }
        public int Height { get; set; }
        public int ExpansionCount { get; set; }
        public int EntranceX { get; set; }
        public int EntranceY { get; set; }
        public int TopologyVersion { get; set; }
        public bool CanExpand { get; set; }
        public decimal ExpandCost { get; set; }
        public int ExpandAddWidth { get; set; }
        public int ExpandAddHeight { get; set; }
        public int UnlockedFloors { get; set; } = 1;
        public int MaxFloors { get; set; } = FloorGrid.MaxFloors;
        public decimal NextFloorCost { get; set; }
        public string? NextFloorRequiredResearchId { get; set; }
        public bool NextFloorResearchUnlocked { get; set; }
        public IReadOnlyList<PlacedRoomDto> Rooms { get; set; } = Array.Empty<PlacedRoomDto>();
    }

    public sealed class RoomDetailDto
    {
        public PlacedRoomDto Room { get; set; } = new PlacedRoomDto();
        public decimal? NightlyRate { get; set; }
        public string CurrencyCode { get; set; } = "EUR";
        public int? MaxOccupancy { get; set; }
        public ReservationId? CurrentReservationId { get; set; }
        public string? CurrentGuestName { get; set; }
        public IReadOnlyList<string> AttributeTags { get; set; } = Array.Empty<string>();
    }

    public sealed class RoomTypeViewDto
    {
        public RoomTypeId Id { get; set; }
        public string Code { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public RoomArchetype Archetype { get; set; }
        public int MaxOccupancy { get; set; }
        public int MinWidth { get; set; }
        public int MinHeight { get; set; }
        public decimal CostPerTile { get; set; }
        public decimal FixtureKitCost { get; set; }
        public decimal MinBuildCost { get; set; }
        public decimal BaseNightlyPrice { get; set; }
        public decimal PlayerNightlyRate { get; set; }
        public decimal MinAllowedRate { get; set; }
        public decimal MaxAllowedRate { get; set; }
        public string CurrencyCode { get; set; } = "EUR";
        public float BaseQuality { get; set; }
        public ProgressionTier UnlockTier { get; set; }
        public bool IsUnlocked { get; set; }
        public int ImportedUnitCount { get; set; }
        public int TotalUnits { get; set; }
        public int PlacedUnitCount { get; set; }
        public int UnplacedUnitCount { get; set; }
        public int BookableUnitCount { get; set; }
        public int OccupiedUnitCount { get; set; }
        public float OccupancyPercent { get; set; }
        public IReadOnlyList<string> AttributeTags { get; set; } = Array.Empty<string>();
    }

    public sealed class UnitViewDto
    {
        public UnitId Id { get; set; }
        public string UnitNumber { get; set; } = string.Empty;
        public RoomTypeId RoomTypeId { get; set; }
        public string RoomTypeCode { get; set; } = string.Empty;
        public string RoomTypeName { get; set; } = string.Empty;
        public PlacedRoomId? PlacedRoomId { get; set; }
        public int MaxOccupancy { get; set; }
        public UnitCondition Condition { get; set; }
        public MaintenanceState Maintenance { get; set; }
        public float WearLevel { get; set; }
        public bool IsOccupied { get; set; }
        public bool IsConnected { get; set; }
        public bool IsBookable { get; set; }
        public bool IsReadyForCheckIn { get; set; }
        public ReservationId? CurrentReservationId { get; set; }
        public IReadOnlyList<string> AttributeTags { get; set; } = Array.Empty<string>();
    }

    public sealed class EmployeeViewDto
    {
        public EmployeeId Id { get; set; }
        public string DisplayName { get; set; } = string.Empty;
        public EmployeeRole Role { get; set; }
        public int Skill { get; set; }
        public float Morale { get; set; }
        public float Fatigue { get; set; }
        public decimal MonthlySalary { get; set; }
        public string CurrencyCode { get; set; } = "EUR";
        public int ConsecutiveLowMoraleDays { get; set; }
        public bool LowMoraleWarningIssued { get; set; }
        public int ShiftStartMinuteOfDay { get; set; }
        public int ShiftDurationMinutes { get; set; }
        public EmployeeState State { get; set; }
        public int CurrentTileX { get; set; }
        public int CurrentTileY { get; set; }
        public float MoveProgress { get; set; }
        public TaskId? CurrentTaskId { get; set; }
        public OperationalTaskType? CurrentTaskType { get; set; }
        public PlacedRoomId? TargetPlacedRoomId { get; set; }
        public bool PoachRiskActive { get; set; }
        public int PoachExpiresOnDayNumber { get; set; }
        public string PoachRivalId { get; set; } = string.Empty;
        public decimal PoachOfferSalary { get; set; }
        public int RetentionProtectedUntilDayNumber { get; set; }
    }

    public sealed class EmployeeCandidateDto
    {
        public Guid CandidateId { get; set; }
        public string DisplayName { get; set; } = string.Empty;
        public EmployeeRole Role { get; set; }
        public int Skill { get; set; }
        public decimal MonthlySalary { get; set; }
        public string CurrencyCode { get; set; } = "EUR";
    }

    public sealed class OperationalTaskViewDto
    {
        public TaskId Id { get; set; }
        public OperationalTaskType Type { get; set; }
        public EmployeeRole RequiredRole { get; set; }
        public int Priority { get; set; }
        public PlacedRoomId? TargetPlacedRoomId { get; set; }
        public UnitId? TargetUnitId { get; set; }
        public EmployeeId? AssignedEmployeeId { get; set; }
        public float BaseDurationMinutes { get; set; }
        public float RemainingWorkMinutes { get; set; }
        public OperationalTaskStatus Status { get; set; }
        public long CreatedAtGameMinute { get; set; }
    }

    public sealed class StaffRosterReadModel
    {
        public string CurrencyCode { get; set; } = "EUR";
        public decimal TotalMonthlyPayroll { get; set; }
        public decimal CandidateRefreshFee { get; set; }
        public IReadOnlyList<EmployeeViewDto> Employees { get; set; } = Array.Empty<EmployeeViewDto>();
        public IReadOnlyList<EmployeeCandidateDto> Candidates { get; set; } = Array.Empty<EmployeeCandidateDto>();
        public IReadOnlyList<OperationalTaskViewDto> OpenTasks { get; set; } = Array.Empty<OperationalTaskViewDto>();
        public Hotelium.Domain.Operations.StaffPolicySettings StaffPolicy { get; set; } = new Hotelium.Domain.Operations.StaffPolicySettings();
        public int ActiveHousekeepers { get; set; }
        public int RecommendedHousekeepers { get; set; }
        public float RoomsPerHousekeeper { get; set; }
        public bool IsHousekeepingUnderstaffed { get; set; }
    }

    public sealed class TransactionViewDto
    {
        public TransactionId Id { get; set; }
        public long GameMinute { get; set; }
        public int DayNumber { get; set; }
        public TransactionCategory Category { get; set; }
        public decimal SignedAmount { get; set; }
        public string CurrencyCode { get; set; } = "EUR";
        public string Description { get; set; } = string.Empty;
        public Guid? ReferenceId { get; set; }
    }

    public sealed class DailyFinancialSnapshotDto
    {
        public int DayIndex { get; set; }
        public int DayNumber { get; set; }
        public int HouseCount { get; set; }
        public int OutOfOrderCount { get; set; }
        public int AvailableRooms { get; set; }
        public int SoldRooms { get; set; }
        public decimal RoomRevenue { get; set; }
        public decimal OperatingExpenses { get; set; }
        public decimal OperatingProfit { get; set; }
        public decimal CapExNet { get; set; }
        public decimal DebtService { get; set; }
        public decimal NetCashFlow { get; set; }
        public float OccupancyPercent { get; set; }
        public decimal Adr { get; set; }
        public decimal RevPar { get; set; }
        public decimal EndingCash { get; set; }
        public float CashRunwayDays { get; set; }
        public decimal AncillaryRevenue { get; set; }
        public decimal Goppar { get; set; }
    }

    public sealed class FinanceDashboardReadModel
    {
        public string CurrencyCode { get; set; } = "EUR";
        public decimal CurrentBalance { get; set; }
        public bool LedgerIntegrityValid { get; set; }
        public decimal OverdraftLimit { get; set; }
        public int RangeDays { get; set; }
        public decimal TotalRoomRevenue { get; set; }
        public decimal TotalOperatingExpenses { get; set; }
        public decimal TotalOperatingProfit { get; set; }
        public decimal TotalCapExNet { get; set; }
        public decimal TotalDebtService { get; set; }
        public decimal TotalNetCashFlow { get; set; }
        public float AverageOccupancyPercent { get; set; }
        public decimal AverageAdr { get; set; }
        public decimal AverageRevPar { get; set; }
        public float LatestCashRunwayDays { get; set; }
        public IReadOnlyList<DailyFinancialSnapshotDto> DailySnapshots { get; set; } = Array.Empty<DailyFinancialSnapshotDto>();
        public IReadOnlyList<TransactionViewDto> RecentTransactions { get; set; } = Array.Empty<TransactionViewDto>();
        public decimal Goppar { get; set; }
        public decimal AverageGoppar { get; set; }
        public float DirectSharePct { get; set; } = 50f;
        public decimal TotalChannelCommissions { get; set; }
        public decimal TotalAncillaryRevenue { get; set; }
        public decimal TotalServiceRecovery { get; set; }

        // Wave I cash-flow crunch & insolvency fields
        public decimal ProjectedDailyNetCashFlow { get; set; }
        public decimal DailyRentAmount { get; set; }
        public decimal DailyUtilitiesAmount { get; set; }
        public decimal DailyPropertyTaxAccrual { get; set; }
        public decimal DailyInterestAmount { get; set; }
        public decimal DailyInspectionFinesAmount { get; set; }
        public decimal TotalRenovationSpend { get; set; }
        public bool InsolvencyWarningActive { get; set; }
        public int InsolvencyDaysRemaining { get; set; }
        public int ConsecutiveNegativeDays { get; set; }
        public decimal OverdraftInterestRateDaily { get; set; } = 0.01m;
        public int RecentLoansInWindow { get; set; }
        public decimal LoanCovenantSurchargePct { get; set; }
    }

    public sealed class LoanViewDto
    {
        public LoanId Id { get; set; }
        public LoanTier Tier { get; set; }
        public decimal OriginalPrincipal { get; set; }
        public decimal RemainingPrincipal { get; set; }
        public decimal MonthlyInterestRate { get; set; }
        public int TermMonths { get; set; }
        public int RemainingMonths { get; set; }
        public int OriginatedOnDayNumber { get; set; }
        public decimal ScheduledMonthlyPrincipal { get; set; }
        public decimal NextMonthlyInterest { get; set; }
        public bool IsPaidOff { get; set; }
        public string CurrencyCode { get; set; } = "EUR";
    }

    public sealed class LoanOfferDto
    {
        public LoanTier Tier { get; set; }
        public decimal Principal { get; set; }
        public decimal MonthlyInterestRate { get; set; }
        public int TermMonths { get; set; }
        public bool IsUnlocked { get; set; }
        public bool IsAlreadyActive { get; set; }
        public bool CanTakeNow { get; set; }
        public ProgressionTier RequiredProgressionTier { get; set; }
        public float MinReputation { get; set; }
        public int MinProfitableMonths { get; set; }
        public string CriteriaSummary { get; set; } = string.Empty;
        public string CurrencyCode { get; set; } = "EUR";
    }

    public sealed class LoansReadModel
    {
        public string CurrencyCode { get; set; } = "EUR";
        public int MaxConcurrentLoans { get; set; }
        public int ActiveLoanCount { get; set; }
        public decimal TotalRemainingDebt { get; set; }
        public int RecentLoansInWindow { get; set; }
        public decimal NextLoanCovenantSurchargePct { get; set; }
        public IReadOnlyList<LoanViewDto> Loans { get; set; } = Array.Empty<LoanViewDto>();
        public IReadOnlyList<LoanOfferDto> Offers { get; set; } = Array.Empty<LoanOfferDto>();
    }

    public sealed class MarketingTierOfferDto
    {
        public MarketingTier Tier { get; set; }
        public decimal DailyCost { get; set; }
        public float DemandMultiplier { get; set; }
        public bool IsUnlocked { get; set; }
        public bool IsActive { get; set; }
        public ProgressionTier RequiredProgressionTier { get; set; }
        public float MinReputation { get; set; }
        public string CurrencyCode { get; set; } = "EUR";
    }

    public sealed class SegmentShareDto
    {
        public GuestSegment Segment { get; set; }
        public int GuestCount { get; set; }
        public float SharePercent { get; set; }
    }

    public sealed class MarketDashboardReadModel
    {
        public string CurrencyCode { get; set; } = "EUR";
        public MarketingTier ActiveMarketingTier { get; set; }
        public decimal ActiveMarketingDailyCost { get; set; }
        public float ActiveMarketingDemandMultiplier { get; set; }
        public int TurnedAwayToday { get; set; }
        public int TotalTurnedAway { get; set; }
        public IReadOnlyList<RoomTypeViewDto> RoomTypePricing { get; set; } = Array.Empty<RoomTypeViewDto>();
        public IReadOnlyList<MarketingTierOfferDto> MarketingOffers { get; set; } = Array.Empty<MarketingTierOfferDto>();
        public IReadOnlyList<SegmentShareDto> SegmentShares { get; set; } = Array.Empty<SegmentShareDto>();
        public float OtaSharePercent { get; set; } = 50f;
        public float DirectSharePct { get; set; } = 50f;
        public WeatherCondition TodayWeather { get; set; }
        public bool IsWeekend { get; set; }
        public string ActiveCalendarEvent { get; set; } = string.Empty;
        public IReadOnlyList<CalendarEventViewDto> UpcomingEvents { get; set; } = Array.Empty<CalendarEventViewDto>();
        public decimal Goppar { get; set; }

        // Wave I rivals, macro cycle & compliance
        public float PlayerMarketShare { get; set; } = 0.25f;
        public float RivalDemandShareMultiplier { get; set; } = 1.0f;
        public IReadOnlyList<RivalHotelDto> Rivals { get; set; } = Array.Empty<RivalHotelDto>();
        public EconomicPhase EconomicPhase { get; set; } = EconomicPhase.Normal;
        public float MacroDemandMultiplier { get; set; } = 1.0f;
        public float MacroWageMultiplier { get; set; } = 1.0f;
        public string EconomicForecast { get; set; } = string.Empty;
        public ComplianceReadModel Compliance { get; set; } = new ComplianceReadModel();
    }

    public sealed class GuestReviewDto
    {
        public ReviewId Id { get; set; }
        public ReservationId ReservationId { get; set; }
        public int DayNumber { get; set; }
        public GuestSegment Segment { get; set; }
        public float OverallScore { get; set; }
        public float Cleanliness { get; set; }
        public float RoomQuality { get; set; }
        public float CheckInService { get; set; }
        public float ValueForMoney { get; set; }
        public float Facilities { get; set; }
        public string Headline { get; set; } = string.Empty;
        public string BodyRendered { get; set; } = string.Empty;
        public IReadOnlyList<string> PositiveDrivers { get; set; } = Array.Empty<string>();
        public IReadOnlyList<string> NegativeDrivers { get; set; } = Array.Empty<string>();
        public bool IsCriticReview { get; set; }
    }

    public sealed class ReviewsReadModel
    {
        public float StarRating { get; set; }
        public float ReputationScore { get; set; }
        public int TotalReviews { get; set; }
        public IReadOnlyList<GuestReviewDto> Reviews { get; set; } = Array.Empty<GuestReviewDto>();
    }

    public sealed class ReservationViewDto
    {
        public ReservationId Id { get; set; }
        public GuestId GuestId { get; set; }
        public string GuestName { get; set; } = string.Empty;
        public GuestSegment Segment { get; set; }
        public RoomTypeId RoomTypeId { get; set; }
        public UnitId? AssignedUnitId { get; set; }
        public string AssignedUnitNumber { get; set; } = string.Empty;
        public int CheckInDayNumber { get; set; }
        public int CheckOutDayNumber { get; set; }
        public int Nights { get; set; }
        public int PartySize { get; set; }
        public decimal LockedNightlyRate { get; set; }
        public decimal TotalExpectedRevenue { get; set; }
        public string CurrencyCode { get; set; } = "EUR";
        public ReservationStatus Status { get; set; }
        public BookingChannel Channel { get; set; }
        public bool IsRevealedCritic { get; set; }
        public IReadOnlyList<GuestTrait> Traits { get; set; } = Array.Empty<GuestTrait>();
        public int StayEventCount { get; set; }
    }

    public sealed class ReservationsReadModel
    {
        public int ActiveCount { get; set; }
        public int ConfirmedCount { get; set; }
        public int InHouseCount { get; set; }
        public int TotalHistoricalCount { get; set; }
        public IReadOnlyList<ReservationViewDto> Reservations { get; set; } = Array.Empty<ReservationViewDto>();
    }

    public sealed class AgentProxyDto
    {
        public EmployeeId EmployeeId { get; set; }
        public string DisplayName { get; set; } = string.Empty;
        public EmployeeRole Role { get; set; }
        public EmployeeState State { get; set; }
        public int Skill { get; set; }
        public float Morale { get; set; }
        public float Fatigue { get; set; }
        public int ShiftStartMinuteOfDay { get; set; }
        public int ShiftDurationMinutes { get; set; }
        public decimal MonthlySalary { get; set; }
        public int CurrentTileX { get; set; }
        public int CurrentTileY { get; set; }
        public float MoveProgress { get; set; }
        public double InterpolationAlpha { get; set; }
        public TaskId? CurrentTaskId { get; set; }
        public OperationalTaskType? CurrentTaskType { get; set; }
        public float CurrentTaskProgress01 { get; set; }
        public PlacedRoomId? TargetPlacedRoomId { get; set; }
        public int? TargetTileX { get; set; }
        public int? TargetTileY { get; set; }
        public bool LowMoraleWarning { get; set; }
        public bool PoachRiskActive { get; set; }
        public int PoachExpiresOnDayNumber { get; set; }
        public decimal PoachOfferSalary { get; set; }
    }

    public sealed class GuestProxyDto
    {
        public ReservationId ReservationId { get; set; }
        public GuestId GuestId { get; set; }
        public string DisplayName { get; set; } = string.Empty;
        public GuestSegment Segment { get; set; }
        public int PartySize { get; set; }
        public PlacedRoomId? AssignedPlacedRoomId { get; set; }
        public UnitId? AssignedUnitId { get; set; }
        public string AssignedUnitNumber { get; set; } = string.Empty;
        public GuestVisualState VisualState { get; set; }
        public int CurrentTileX { get; set; }
        public int CurrentTileY { get; set; }
        public int TargetTileX { get; set; }
        public int TargetTileY { get; set; }
        public float MoveProgress { get; set; }
        public double InterpolationAlpha { get; set; }
        public float MoodScore { get; set; }
        public int StayNights { get; set; }
        public decimal NightlyRate { get; set; }
    }

    public sealed class ActiveTaskViewDto
    {
        public TaskId TaskId { get; set; }
        public OperationalTaskType Type { get; set; }
        public EmployeeRole RequiredRole { get; set; }
        public EmployeeId? AssignedEmployeeId { get; set; }
        public string AssignedEmployeeName { get; set; } = string.Empty;
        public PlacedRoomId? TargetPlacedRoomId { get; set; }
        public string TargetRoomLabel { get; set; } = string.Empty;
        public int TargetTileX { get; set; }
        public int TargetTileY { get; set; }
        public float Progress01 { get; set; }
        public float MinutesRemaining { get; set; }
        public OperationalTaskStatus Status { get; set; }
    }

    public sealed class FurnitureItemDto
    {
        public string Key { get; set; } = string.Empty;
        public string DisplayName { get; set; } = string.Empty;
        public RoomCategory Category { get; set; }
        public decimal CostEur { get; set; }
        public float CheckInSpeedBonusPct { get; set; }
        public float CleanSpeedBonusPct { get; set; }
        public float RepairSpeedBonusPct { get; set; }
        public float ComfortBonus { get; set; }
        public float PrestigeBonus { get; set; }
        public float RateBonusPct { get; set; }
        public float MoraleRecoveryBonusPct { get; set; }
        public float FatigueRecoveryBonusPct { get; set; }
        public int MaxPerRoom { get; set; } = 1;
    }

    public sealed class ObjectiveStatusDto
    {
        public string Id { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public bool IsCompleted { get; set; }
        public float CurrentValue { get; set; }
        public float TargetValue { get; set; }
        public float Progress01 { get; set; }
    }

    public sealed class ProgressionTierStatusDto
    {
        public ProgressionTier Tier { get; set; }
        public bool IsUnlocked { get; set; }
        public int MinBookableRooms { get; set; }
        public float MinReputation { get; set; }
        public int MinProfitableMonths { get; set; }
        public decimal MinCash { get; set; }
    }

    public sealed class ProgressionReadModel
    {
        public ProgressionTier CurrentTier { get; set; }
        public int CurrentBookableRooms { get; set; }
        public float CurrentReputation { get; set; }
        public int CurrentProfitableMonths { get; set; }
        public decimal CurrentCash { get; set; }
        public string CurrencyCode { get; set; } = "EUR";
        public ProgressionTierStatusDto? NextTier { get; set; }
        public IReadOnlyList<ProgressionTierStatusDto> AllTiers { get; set; } = Array.Empty<ProgressionTierStatusDto>();
    }

    public sealed class EventLogEntryDto
    {
        public long SequenceId { get; set; }
        public long TotalGameMinutes { get; set; }
        public int DayNumber { get; set; }
        public string EventType { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
        public bool RequiresAutoPause { get; set; }
    }

    public sealed class GameOverSummaryDto
    {
        public BankruptcyReason Reason { get; set; }
        public string ReasonText { get; set; } = string.Empty;
        public decimal FinalCash { get; set; }
        public string CurrencyCode { get; set; } = "EUR";
        public int DaysSurvived { get; set; }
        public int PeakBookableRooms { get; set; }
        public float PeakReputation { get; set; }
        public decimal PeakRevPar { get; set; }
        public int TotalReviews { get; set; }
    }

    public sealed class AutoPlaceResultDto
    {
        public int PlacedRoomsCount { get; set; }
        public int PlacedGuestRoomsCount { get; set; }
        public int SkippedGuestRoomsCount { get; set; }
        public int LockedGuestRoomsSkippedCount { get; set; }
        public IReadOnlyList<string> Warnings { get; set; } = Array.Empty<string>();
    }

    public sealed class DemolishRoomResultDto
    {
        public PlacedRoomId PlacedRoomId { get; set; }
        public decimal RefundAmount { get; set; }
        public string CurrencyCode { get; set; } = "EUR";
    }

    public sealed class TickResultDto
    {
        public int TicksExecuted { get; set; }
        public long TotalGameMinutes { get; set; }
        public int DayNumber { get; set; }
        public bool StoppedDueToBankruptcy { get; set; }
        public int EventsPublished { get; set; }
        public bool RequiresAutoPause { get; set; }
        public IReadOnlyList<string> CriticalAlerts { get; set; } = Array.Empty<string>();
    }

    public sealed class SaveRecoveryInfoDto
    {
        public string SlotId { get; set; } = string.Empty;
        public string ErrorCode { get; set; } = string.Empty;
        public string ErrorMessage { get; set; } = string.Empty;
        public bool BackupAvailable { get; set; }
        public string? LatestAutosaveSlotId { get; set; }
    }

    public sealed class GameSnapshotReadModel
    {
        public KpiSummaryDto Kpi { get; set; } = new KpiSummaryDto();
        public FloorGridReadModel Grid { get; set; } = new FloorGridReadModel();
        public IReadOnlyList<RoomTypeViewDto> RoomTypes { get; set; } = Array.Empty<RoomTypeViewDto>();
        public IReadOnlyList<UnitViewDto> Units { get; set; } = Array.Empty<UnitViewDto>();
        public StaffRosterReadModel Staff { get; set; } = new StaffRosterReadModel();
        public FinanceDashboardReadModel Finance { get; set; } = new FinanceDashboardReadModel();
        public LoansReadModel Loans { get; set; } = new LoansReadModel();
        public MarketDashboardReadModel Market { get; set; } = new MarketDashboardReadModel();
        public ReviewsReadModel Reviews { get; set; } = new ReviewsReadModel();
        public ProgressionReadModel Progression { get; set; } = new ProgressionReadModel();
        public IReadOnlyList<AgentProxyDto> Agents { get; set; } = Array.Empty<AgentProxyDto>();
        public IReadOnlyList<GuestProxyDto> Guests { get; set; } = Array.Empty<GuestProxyDto>();
        public IReadOnlyList<ActiveTaskViewDto> ActiveTasks { get; set; } = Array.Empty<ActiveTaskViewDto>();
        public IReadOnlyList<ObjectiveStatusDto> Objectives { get; set; } = Array.Empty<ObjectiveStatusDto>();
        public IReadOnlyList<EventLogEntryDto> EventLog { get; set; } = Array.Empty<EventLogEntryDto>();
        public GameOverSummaryDto? GameOver { get; set; }
        public IReadOnlyList<HotelIncidentDto> ActiveIncidents { get; set; } = Array.Empty<HotelIncidentDto>();
        public NightReportDto? LatestNightReport { get; set; }
    }

    public sealed class HotelIncidentDto
    {
        public Guid Id { get; set; }
        public IncidentType Type { get; set; }
        public PlacedRoomId? TargetPlacedRoomId { get; set; }
        public UnitId? TargetUnitId { get; set; }
        public string UnitNumber { get; set; } = string.Empty;
        public ReservationId? TargetReservationId { get; set; }
        public string GuestName { get; set; } = string.Empty;
        public long CreatedAtGameMinute { get; set; }
        public long EscalationDeadlineGameMinute { get; set; }
        public int MinutesRemaining { get; set; }
        public int Severity { get; set; }
        public decimal SuggestedCompensation { get; set; }
        public IncidentStatus Status { get; set; }
        public IncidentResponse? ChosenResponse { get; set; }
        public string Summary { get; set; } = string.Empty;
    }

    public sealed class ChannelMixDto
    {
        public float OtaSharePercent { get; set; } = 50f;
        public float DirectSharePercent { get; set; } = 50f;
        public float OtaCommissionPct { get; set; } = 18f;
        public float DirectCommissionPct { get; set; } = 6f;
        public float DemandBoostMultiplier { get; set; } = 1.0f;
    }

    public sealed class CalendarEventViewDto
    {
        public string Name { get; set; } = string.Empty;
        public int StartDayOfYear { get; set; }
        public int EndDayOfYear { get; set; }
        public float DemandMultiplier { get; set; } = 1.0f;
        public int DaysUntil { get; set; }
        public string Description { get; set; } = string.Empty;
    }

    public sealed class NightReportDto
    {
        public int DayNumber { get; set; }
        public float OccupancyPercent { get; set; }
        public decimal Adr { get; set; }
        public decimal RevPar { get; set; }
        public decimal Goppar { get; set; }
        public decimal Revenue { get; set; }
        public decimal Expenses { get; set; }
        public decimal NetProfit { get; set; }
        public int CheckIns { get; set; }
        public int CheckOuts { get; set; }
        public float AvgSatisfaction { get; set; }
        public int CriticVisits { get; set; }
        public int IncidentsResolved { get; set; }
        public int IncidentsEscalated { get; set; }
        public string TopPositiveDriver { get; set; } = string.Empty;
        public string TopNegativeDriver { get; set; } = string.Empty;
        public string SuggestedTip { get; set; } = string.Empty;
        public decimal DailyRentAmount { get; set; }
        public decimal DailyUtilitiesAmount { get; set; }
        public decimal DailyPropertyTaxAccrual { get; set; }
        public decimal DailyInterestAmount { get; set; }
        public decimal DailyInspectionFinesAmount { get; set; }
        public bool InsolvencyWarningActive { get; set; }
        public int InsolvencyDaysRemaining { get; set; }
        public EconomicPhase EconomicPhase { get; set; } = EconomicPhase.Normal;
    }

    public sealed class RoomBlueprintDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public RoomCategory Category { get; set; }
        public RoomTypeId? RoomTypeId { get; set; }
        public int Width { get; set; }
        public int Height { get; set; }
        public IReadOnlyList<string> InstalledFurnitureKeys { get; set; } = Array.Empty<string>();
        public decimal EstimatedCost { get; set; }
    }

    public sealed class RivalActionDto
    {
        public RivalActionKind Kind { get; set; }
        public int OccurredOnDayNumber { get; set; }
        public float Magnitude { get; set; }
        public int DurationDays { get; set; }
        public Guid? TargetEmployeeId { get; set; }
        public string PublicDescription { get; set; } = string.Empty;
    }

    public sealed class RivalHotelDto
    {
        public string Id { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public RivalArchetype Archetype { get; set; }
        public float Stars { get; set; }
        public decimal BaseRate { get; set; }
        public decimal CurrentRate { get; set; }
        public decimal OperatingCostFloor { get; set; }
        public float Occupancy { get; set; }
        public float MarketShare { get; set; }
        public float PricingAggressiveness { get; set; }
        public RivalActionKind ActiveAction { get; set; }
        public int ActiveActionUntilDayNumber { get; set; }
        public bool IsCounterPromoActive { get; set; }
        public int CounterPromoUntilDayNumber { get; set; }
        public int? LastMatchedDayNumber { get; set; }
        public IReadOnlyList<RivalActionDto> RecentActions { get; set; } = Array.Empty<RivalActionDto>();
    }

    public sealed class ComplianceViolationDto
    {
        public Guid Id { get; set; }
        public InspectionType Type { get; set; }
        public int Severity { get; set; }
        public decimal CurrentDailyFine { get; set; }
        public decimal EstimatedRemediationCost { get; set; }
        public int IssuedOnDayNumber { get; set; }
        public int DaysOpen { get; set; }
        public string Reason { get; set; } = string.Empty;
        public bool IsResolved { get; set; }
    }

    public sealed class InspectionRecordDto
    {
        public Guid Id { get; set; }
        public int DayNumber { get; set; }
        public InspectionType Type { get; set; }
        public int Score { get; set; }
        public bool Passed { get; set; }
        public string Summary { get; set; } = string.Empty;
    }

    public sealed class ComplianceReadModel
    {
        public int NextInspectionDayNumber { get; set; }
        public InspectionType NextInspectionType { get; set; }
        public int? LastInspectionScore { get; set; }
        public int? LastInspectionDayNumber { get; set; }
        public int UnresolvedViolationCount { get; set; }
        public decimal TotalDailyFines { get; set; }
        public IReadOnlyList<ComplianceViolationDto> Violations { get; set; } = Array.Empty<ComplianceViolationDto>();
        public IReadOnlyList<InspectionRecordDto> History { get; set; } = Array.Empty<InspectionRecordDto>();
    }

    public sealed class MentorMissionReadModel
    {
        public bool HasActiveMission { get; set; }
        public bool IsAllComplete { get; set; }
        public int CompletedCount { get; set; }
        public int ClaimedCount { get; set; }
        public int TotalCount { get; set; }
        public string ActiveMissionId { get; set; } = string.Empty;
        public MentorMissionTier Tier { get; set; } = MentorMissionTier.Bronze;
        public string Title { get; set; } = string.Empty;
        public string MentorTip { get; set; } = string.Empty;
        public string ActionHint { get; set; } = "None";
        public int CurrentValue { get; set; }
        public int TargetValue { get; set; }
        public bool IsReadyToClaim { get; set; }
        public decimal CashReward { get; set; }
        public int PrestigeReward { get; set; }
        public string CurrencyCode { get; set; } = "EUR";
    }

    public sealed class ResearchNodeDto
    {
        public string Id { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public ResearchCategory Category { get; set; }
        public decimal Cost { get; set; }
        public int DaysRequired { get; set; }
        public IReadOnlyList<string> PrerequisiteIds { get; set; } = Array.Empty<string>();
        public string UnlockSummary { get; set; } = string.Empty;
        public bool IsCompleted { get; set; }
        public bool IsInProgress { get; set; }
        public bool PrerequisitesMet { get; set; }
        public bool CanAfford { get; set; }
        public int ProgressDays { get; set; }
    }

    public sealed class HotelConceptDto
    {
        public HotelConceptType Concept { get; set; }
        public string DisplayName { get; set; } = string.Empty;
        public string? RequiredResearchId { get; set; }
        public bool IsUnlocked { get; set; }
        public bool IsActive { get; set; }
        public float DemandMultiplier { get; set; } = 1.0f;
        public float AdrMultiplier { get; set; } = 1.0f;
        public float BuildCostMultiplier { get; set; } = 1.0f;
        public float UpkeepMultiplier { get; set; } = 1.0f;
        public float SatisfactionBonus { get; set; }
        public string Summary { get; set; } = string.Empty;
    }

    public sealed class ResearchViewDto
    {
        public int CompletedCount { get; set; }
        public int TotalCount { get; set; }
        public string? ActiveNodeId { get; set; }
        public string? ActiveNodeName { get; set; }
        public string? ActiveNodeDescription { get; set; }
        public int ActiveProgressDays { get; set; }
        public int ActiveRequiredDays { get; set; }
        public HotelConceptType ActiveConcept { get; set; } = HotelConceptType.StandardCity;
        public IReadOnlyList<ResearchNodeDto> Nodes { get; set; } = Array.Empty<ResearchNodeDto>();
        public IReadOnlyList<HotelConceptDto> Concepts { get; set; } = Array.Empty<HotelConceptDto>();
    }

    public sealed class CountryRivalPreviewDto
    {
        public string Id { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public RivalArchetype Archetype { get; set; }
        public decimal BaseRate { get; set; }
        public float QualityScore { get; set; }
    }

    public sealed class CountryMarketDto
    {
        public string CountryCode { get; set; } = string.Empty;
        public string CountryName { get; set; } = string.Empty;
        public string CityName { get; set; } = string.Empty;
        public string CurrencyCode { get; set; } = "EUR";
        public float MapX { get; set; }
        public float MapY { get; set; }
        public string? RequiredResearchId { get; set; }
        public string? RequiredResearchName { get; set; }
        public bool IsUnlocked { get; set; }
        public bool IsOwned { get; set; }
        public bool IsActive { get; set; }
        public string? OwnedBranchId { get; set; }
        public decimal LandAcquisitionCost { get; set; }
        public float DemandMultiplier { get; set; } = 1.0f;
        public float AdrMultiplier { get; set; } = 1.0f;
        public float WageMultiplier { get; set; } = 1.0f;
        public float BuildCostMultiplier { get; set; } = 1.0f;
        public string ChallengeTitle { get; set; } = string.Empty;
        public string ChallengeDescription { get; set; } = string.Empty;
        public string PrimarySegmentsSummary { get; set; } = string.Empty;
        public IReadOnlyList<CountryRivalPreviewDto> Rivals { get; set; } = Array.Empty<CountryRivalPreviewDto>();
    }

    public sealed class OwnedHotelBranchDto
    {
        public string BranchId { get; set; } = string.Empty;
        public string HotelName { get; set; } = string.Empty;
        public string CountryCode { get; set; } = string.Empty;
        public string CityName { get; set; } = string.Empty;
        public HotelConceptType Concept { get; set; } = HotelConceptType.StandardCity;
        public string ConceptName { get; set; } = string.Empty;
        public int Level { get; set; } = 1;
        public int MaxLevel { get; set; } = 5;
        public int RoomCount { get; set; }
        public int UnlockedFloors { get; set; } = 1;
        public float StarRating { get; set; }
        public decimal EstimatedDailyRevenue { get; set; }
        public decimal EstimatedDailyProfit { get; set; }
        public float MarketSharePercent { get; set; }
        public decimal UpgradeCost { get; set; }
        public bool IsActive { get; set; }
    }

    public sealed class WorldMapViewDto
    {
        public string ActiveBranchId { get; set; } = string.Empty;
        public string ActiveCountryCode { get; set; } = "DE";
        public string ActiveCityName { get; set; } = string.Empty;
        public string ActiveConceptName { get; set; } = string.Empty;
        public int OwnedHotelsCount { get; set; }
        public decimal TotalEmpireDailyProfit { get; set; }
        public decimal GlobalCash { get; set; }
        public IReadOnlyList<CountryMarketDto> Countries { get; set; } = Array.Empty<CountryMarketDto>();
        public IReadOnlyList<OwnedHotelBranchDto> Branches { get; set; } = Array.Empty<OwnedHotelBranchDto>();
        public IReadOnlyList<HotelConceptDto> UnlockedConcepts { get; set; } = Array.Empty<HotelConceptDto>();
    }

    public sealed class ExecutiveDecisionOptionDto
    {
        public int OptionIndex { get; set; }
        public string Label { get; set; } = string.Empty;
        public string EffectSummary { get; set; } = string.Empty;
        public decimal CashDelta { get; set; }
        public bool CanAfford { get; set; }
    }

    public sealed class ExecutiveDecisionDto
    {
        public string Id { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string CategoryTag { get; set; } = string.Empty;
        public int SpawnedOnDay { get; set; }
        public int ExpiresOnDay { get; set; }
        public int DaysRemaining { get; set; }
        public IReadOnlyList<ExecutiveDecisionOptionDto> Options { get; set; } = Array.Empty<ExecutiveDecisionOptionDto>();
    }
}
