using System;
using System.Collections.Generic;
using Hotelium.Domain.Common;
using Hotelium.Domain.World;

namespace Hotelium.Application.Abstractions
{
    /// <summary>
    /// Complete serializable snapshot payload for versioned JSON saves (05-data-architecture.md §4).
    /// Zero Unity references, zero credentials, zero real guest PII.
    /// </summary>
    public sealed class GameSavePayload
    {
        public HotelSaveData Hotel { get; set; } = new HotelSaveData();
        public FloorGridSaveData FloorGrid { get; set; } = new FloorGridSaveData();
        public List<RoomTypeSaveData> RoomTypes { get; set; } = new List<RoomTypeSaveData>();
        public List<UnitSaveData> Units { get; set; } = new List<UnitSaveData>();
        public List<GuestSaveData> Guests { get; set; } = new List<GuestSaveData>();
        public List<ReservationSaveData> Reservations { get; set; } = new List<ReservationSaveData>();
        public List<StaySaveData> Stays { get; set; } = new List<StaySaveData>();
        public List<EmployeeSaveData> Employees { get; set; } = new List<EmployeeSaveData>();
        public List<EmployeeCandidateSaveData> CandidatePool { get; set; } = new List<EmployeeCandidateSaveData>();
        public List<OperationalTaskSaveData> Tasks { get; set; } = new List<OperationalTaskSaveData>();
        public LedgerSaveData Ledger { get; set; } = new LedgerSaveData();
        public List<LoanSaveData> Loans { get; set; } = new List<LoanSaveData>();
        public MarketingSaveData Marketing { get; set; } = new MarketingSaveData();
        public ReputationSaveData Reputation { get; set; } = new ReputationSaveData();
        public List<MarketEventSaveData> MarketEvents { get; set; } = new List<MarketEventSaveData>();
        public SimulationSaveData Simulation { get; set; } = new SimulationSaveData();
        public List<GuestAgentSaveData> GuestAgents { get; set; } = new List<GuestAgentSaveData>();
        public List<HotelIncidentSaveData> Incidents { get; set; } = new List<HotelIncidentSaveData>();
        public List<NightReportSaveData> NightReports { get; set; } = new List<NightReportSaveData>();
        public List<RoomBlueprintSaveData> RoomTemplates { get; set; } = new List<RoomBlueprintSaveData>();
        public List<RivalHotelSaveData> Rivals { get; set; } = new List<RivalHotelSaveData>();
        public MacroEconomySaveData? MacroEconomy { get; set; }
        public ComplianceSaveData? Compliance { get; set; }
        public MentorMissionSaveData? MentorMissions { get; set; }
        public ResearchSaveDto? Research { get; set; }
        public EmpireSaveDto? Empire { get; set; }
        public ExecutiveDecisionStateSaveDto? Decisions { get; set; }
    }

    public sealed class ExternalRefSaveData
    {
        public string ProviderName { get; set; } = string.Empty;
        public string ExternalId { get; set; } = string.Empty;
        public string? ExternalCode { get; set; }
    }

    public sealed class HotelSaveData
    {
        public Guid Id { get; set; }
        public ExternalRefSaveData? ExternalRef { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public AddressSnapshot Location { get; set; } = new AddressSnapshot();
        public string TimeZone { get; set; } = "UTC";
        public string CurrencyCode { get; set; } = "EUR";
        public int CheckInMinuteOfDay { get; set; } = 900;
        public int CheckOutMinuteOfDay { get; set; } = 660;
        public bool IsTestProperty { get; set; }
        public DateTimeOffset ImportedAtUtc { get; set; }

        public ProgressionTier CurrentTier { get; set; } = ProgressionTier.Tier1Startup;
        public int ProfitableMonthsCount { get; set; }
        public int ConsecutiveOverdraftDays { get; set; }
        public bool IsBankrupt { get; set; }
        public BankruptcyReason? BankruptcyCause { get; set; }
        public int TurnedAwayTodayCount { get; set; }
        public int TotalTurnedAwayCount { get; set; }
        public long LastCandidateRefreshDay { get; set; }
        public PropertyStartMode StartMode { get; set; } = PropertyStartMode.EmptyGridWithStarterStub;
        public int PeakBookableRooms { get; set; }
        public float PeakReputation { get; set; }
        public decimal PeakRevPar { get; set; }
        public DifficultyPreset Difficulty { get; set; } = DifficultyPreset.Normal;
        public bool IsInsolvencyWarning { get; set; }
        public int InsolvencyRecoveryDaysRemaining { get; set; }
        public int CrisisRecoveryUntilDay { get; set; }
        public decimal TotalRenovationSpend { get; set; }
    }

    public sealed class GridCoordSaveData
    {
        public int X { get; set; }
        public int Y { get; set; }
    }

    public sealed class RoomRectSaveData
    {
        public int X { get; set; }
        public int Y { get; set; }
        public int Width { get; set; }
        public int Height { get; set; }
    }

    public sealed class DoorPlacementSaveData
    {
        public GridCoordSaveData RoomEdgeTile { get; set; } = new GridCoordSaveData();
        public GridCoordSaveData AdjacentTile { get; set; } = new GridCoordSaveData();
    }

    public sealed class PlacedRoomSaveData
    {
        public Guid Id { get; set; }
        public RoomCategory Category { get; set; }
        public Guid? RoomTypeId { get; set; }
        public Guid? LinkedUnitId { get; set; }
        public RoomRectSaveData Bounds { get; set; } = new RoomRectSaveData();
        public List<DoorPlacementSaveData> Doors { get; set; } = new List<DoorPlacementSaveData>();
        public decimal BuildCostPaidAmount { get; set; }
        public bool IsConnectedToEntrance { get; set; }
        public bool IsConnectedToReception { get; set; }
        public GridCoordSaveData WorkAnchorTile { get; set; } = new GridCoordSaveData();
        public List<string> InstalledFurnitureKeys { get; set; } = new List<string>();
        public int? FloorIndex { get; set; }
    }

    public sealed class FloorGridSaveData
    {
        public int Width { get; set; }
        public int Height { get; set; }
        public int ExpansionCount { get; set; }
        public GridCoordSaveData EntranceTile { get; set; } = new GridCoordSaveData();
        public int TopologyVersion { get; set; } = 1;
        public int? UnlockedFloors { get; set; }
        public List<PlacedRoomSaveData> Rooms { get; set; } = new List<PlacedRoomSaveData>();
    }

    public sealed class RoomTypeSaveData
    {
        public Guid Id { get; set; }
        public ExternalRefSaveData? ExternalRef { get; set; }
        public string Code { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public RoomArchetype Archetype { get; set; }
        public int MaxOccupancy { get; set; }
        public int? Rank { get; set; }
        public int MinWidth { get; set; }
        public int MinHeight { get; set; }
        public decimal CostPerTileAmount { get; set; }
        public decimal FixtureKitCostAmount { get; set; }
        public decimal BaseNightlyPriceAmount { get; set; }
        public decimal PlayerNightlyRateAmount { get; set; }
        public float BaseQuality { get; set; }
        public ProgressionTier UnlockTier { get; set; }
        public bool IsUnlocked { get; set; }
        public int ImportedUnitCount { get; set; }
        public List<string> AttributeTags { get; set; } = new List<string>();
    }

    public sealed class UnitSaveData
    {
        public Guid Id { get; set; }
        public ExternalRefSaveData? ExternalRef { get; set; }
        public string UnitNumber { get; set; } = string.Empty;
        public Guid RoomTypeId { get; set; }
        public Guid? PlacedRoomId { get; set; }
        public int MaxOccupancy { get; set; }
        public List<string> AttributeTags { get; set; } = new List<string>();
        public UnitCondition Condition { get; set; }
        public MaintenanceState Maintenance { get; set; }
        public float WearLevel { get; set; }
        public bool IsOccupied { get; set; }
        public Guid? CurrentReservationId { get; set; }
        public bool IsConnected { get; set; }
        public int RenovatedUntilDay { get; set; }
        public int LastRenovatedOnDay { get; set; }
    }

    public sealed class GuestSaveData
    {
        public Guid Id { get; set; }
        public string DisplayName { get; set; } = string.Empty;
        public GuestSegment Segment { get; set; }
        public int PartySize { get; set; }
        public int DesiredStayNights { get; set; }
        public decimal FairPriceBudgetAmount { get; set; }
        public float PriceSensitivity { get; set; }
        public float ServiceExpectation { get; set; }
        public List<string> Preferences { get; set; } = new List<string>();
        public List<GuestTrait> Traits { get; set; } = new List<GuestTrait>();
    }

    public sealed class FolioLineItemSaveData
    {
        public Guid ItemId { get; set; }
        public FolioLineItemType Type { get; set; }
        public long PostedAtGameMinute { get; set; }
        public string Description { get; set; } = string.Empty;
        public decimal SignedAmount { get; set; }
    }

    public sealed class FolioSaveData
    {
        public string CurrencyCode { get; set; } = "EUR";
        public List<FolioLineItemSaveData> Items { get; set; } = new List<FolioLineItemSaveData>();
        public decimal TotalPaidAmount { get; set; }
        public FolioStatus Status { get; set; }
    }

    public sealed class ReservationSaveData
    {
        public Guid Id { get; set; }
        public Guid GuestId { get; set; }
        public Guid RoomTypeId { get; set; }
        public Guid? AssignedUnitId { get; set; }
        public int CheckInDayIndex { get; set; }
        public int CheckOutDayIndex { get; set; }
        public int PartySize { get; set; }
        public decimal LockedNightlyRateAmount { get; set; }
        public ReservationStatus Status { get; set; }
        public long BookedAtGameMinute { get; set; }
        public FolioSaveData Folio { get; set; } = new FolioSaveData();
        public BookingChannel Channel { get; set; }
        public bool IsCritic { get; set; }
        public bool CriticRevealed { get; set; }
        public List<StayEventRecordSaveData> StayEvents { get; set; } = new List<StayEventRecordSaveData>();
    }

    public sealed class StayEventRecordSaveData
    {
        public long GameMinute { get; set; }
        public StayEventCode Code { get; set; }
        public float Delta { get; set; }
        public string Detail { get; set; } = string.Empty;
    }

    public sealed class SatisfactionBreakdownSaveData
    {
        public float Cleanliness { get; set; }
        public float RoomQuality { get; set; }
        public float CheckInService { get; set; }
        public float ValueForMoney { get; set; }
        public float Facilities { get; set; }
    }

    public sealed class StaySaveData
    {
        public Guid Id { get; set; }
        public Guid ReservationId { get; set; }
        public Guid UnitId { get; set; }
        public long ActualCheckInMinute { get; set; }
        public long? ActualCheckOutMinute { get; set; }
        public int CheckInWaitMinutes { get; set; }
        public bool ExperiencedUnreadyRoomDelay { get; set; }
        public UnitCondition ConditionAtCheckIn { get; set; }
        public float? FinalSatisfactionScore { get; set; }
        public SatisfactionBreakdownSaveData? Breakdown { get; set; }
    }

    public sealed class EmployeeSaveData
    {
        public Guid Id { get; set; }
        public string DisplayName { get; set; } = string.Empty;
        public EmployeeRole Role { get; set; }
        public int Skill { get; set; }
        public float Morale { get; set; }
        public float Fatigue { get; set; }
        public decimal MonthlySalaryAmount { get; set; }
        public int ConsecutiveLowMoraleDays { get; set; }
        public bool LowMoraleWarningIssued { get; set; }
        public int ShiftStartMinuteOfDay { get; set; }
        public int ShiftDurationMinutes { get; set; }
        public EmployeeState State { get; set; }
        public GridCoordSaveData CurrentTile { get; set; } = new GridCoordSaveData();
        public float MoveProgress { get; set; }
        public Guid? CurrentTaskId { get; set; }
        public int BreakMinutesRemaining { get; set; }
        public float ActiveTaskSpeedMultiplier { get; set; } = 1.0f;
        public float ActiveTaskFatigueMultiplier { get; set; } = 1.0f;
        public bool PoachRiskActive { get; set; }
        public int PoachExpiresOnDay { get; set; }
        public string PoachRivalId { get; set; } = string.Empty;
        public decimal PoachOfferSalary { get; set; }
        public int RetentionProtectedUntilDay { get; set; }
    }

    public sealed class EmployeeCandidateSaveData
    {
        public Guid CandidateId { get; set; }
        public string DisplayName { get; set; } = string.Empty;
        public EmployeeRole Role { get; set; }
        public int Skill { get; set; }
        public decimal MonthlySalaryAmount { get; set; }
    }

    public sealed class OperationalTaskSaveData
    {
        public Guid Id { get; set; }
        public OperationalTaskType Type { get; set; }
        public EmployeeRole RequiredRole { get; set; }
        public int Priority { get; set; }
        public Guid? TargetPlacedRoomId { get; set; }
        public Guid? TargetUnitId { get; set; }
        public Guid? TargetReservationId { get; set; }
        public Guid? AssignedEmployeeId { get; set; }
        public float BaseDurationMinutes { get; set; }
        public float RemainingWorkMinutes { get; set; }
        public OperationalTaskStatus Status { get; set; }
        public long CreatedAtGameMinute { get; set; }
        public long? CompletedAtGameMinute { get; set; }
    }

    public sealed class FinancialTransactionSaveData
    {
        public Guid Id { get; set; }
        public long GameMinute { get; set; }
        public int BusinessDayIndex { get; set; }
        public TransactionCategory Category { get; set; }
        public decimal SignedAmount { get; set; }
        public string Description { get; set; } = string.Empty;
        public Guid? ReferenceId { get; set; }
    }

    public sealed class DailyFinancialSnapshotSaveData
    {
        public int DayIndex { get; set; }
        public int HouseCount { get; set; }
        public int OutOfOrderCount { get; set; }
        public int AvailableRooms { get; set; }
        public int SoldRooms { get; set; }
        public decimal RoomRevenueAmount { get; set; }
        public decimal OperatingExpensesAmount { get; set; }
        public decimal OperatingProfitAmount { get; set; }
        public decimal CapExNetAmount { get; set; }
        public decimal DebtServiceAmount { get; set; }
        public decimal NetCashFlowAmount { get; set; }
        public float OccupancyPercent { get; set; }
        public decimal AdrAmount { get; set; }
        public decimal RevParAmount { get; set; }
        public decimal EndingCashAmount { get; set; }
        public float CashRunwayDays { get; set; }
        public decimal AncillaryRevenueAmount { get; set; }
        public decimal? GopparAmount { get; set; }
    }

    public sealed class LedgerSaveData
    {
        public string CurrencyCode { get; set; } = "EUR";
        public List<FinancialTransactionSaveData> Transactions { get; set; } = new List<FinancialTransactionSaveData>();
        public List<DailyFinancialSnapshotSaveData> DailySnapshots { get; set; } = new List<DailyFinancialSnapshotSaveData>();
    }

    public sealed class LoanSaveData
    {
        public Guid Id { get; set; }
        public LoanTier Tier { get; set; }
        public decimal OriginalPrincipalAmount { get; set; }
        public decimal RemainingPrincipalAmount { get; set; }
        public decimal MonthlyInterestRate { get; set; }
        public int TermMonths { get; set; }
        public int RemainingMonths { get; set; }
        public int OriginatedOnDayIndex { get; set; }
        public decimal ScheduledMonthlyPrincipalAmount { get; set; }
    }

    public sealed class MarketingSaveData
    {
        public MarketingTier ActiveTier { get; set; }
    }

    public sealed class GuestReviewSaveData
    {
        public Guid Id { get; set; }
        public Guid ReservationId { get; set; }
        public int DayIndex { get; set; }
        public GuestSegment Segment { get; set; }
        public float OverallScore { get; set; }
        public SatisfactionBreakdownSaveData Breakdown { get; set; } = new SatisfactionBreakdownSaveData();
        public string Headline { get; set; } = string.Empty;
        public string BodyTemplateKey { get; set; } = string.Empty;
        public string BodyRendered { get; set; } = string.Empty;
        public List<string> PositiveDrivers { get; set; } = new List<string>();
        public List<string> NegativeDrivers { get; set; } = new List<string>();
        public bool IsCriticReview { get; set; }
    }

    public sealed class ReputationSaveData
    {
        public float Score { get; set; } = 50f;
        public List<GuestReviewSaveData> Reviews { get; set; } = new List<GuestReviewSaveData>();
    }

    public sealed class MarketEventSaveData
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public int StartDayIndex { get; set; }
        public int EndDayIndex { get; set; }
        public float DemandMultiplier { get; set; } = 1.0f;
        public List<GuestSegment> AffectedSegments { get; set; } = new List<GuestSegment>();
    }

    public sealed class RngStreamSaveData
    {
        /// <summary>Exact 64-bit PCG32 state encoded as invariant unsigned decimal string to prevent double rounding.</summary>
        public string State { get; set; } = "0";
        /// <summary>Exact 64-bit PCG32 increment encoded as invariant unsigned decimal string.</summary>
        public string Increment { get; set; } = "1";
    }

    public sealed class ScheduledEventSaveData
    {
        public long ExecuteAtGameMinute { get; set; }
        public long SequenceId { get; set; }
        public string EventType { get; set; } = string.Empty;
        public Guid? ReferenceId { get; set; }
        public int? IntPayload { get; set; }
        public string? StringPayload { get; set; }
    }

    public sealed class SimulationSaveData
    {
        public long TotalGameMinutes { get; set; }
        public string Speed { get; set; } = "Normal1x";
        public long NextEventSequenceId { get; set; } = 1;
        public Dictionary<string, RngStreamSaveData> RngStreams { get; set; } = new Dictionary<string, RngStreamSaveData>();
        public List<ScheduledEventSaveData> ScheduledEvents { get; set; } = new List<ScheduledEventSaveData>();
        public StaffPolicySaveData? StaffPolicy { get; set; }
        public float OtaSharePercent { get; set; } = 50f;
        public int PrestigePoints { get; set; }
        public long NextCriticSpawnDay { get; set; } = 7;
        public long NextIncidentSpawnMinute { get; set; } = 2160;
        public int CheckInsToday { get; set; }
        public int CheckOutsToday { get; set; }
        public int CriticVisitsToday { get; set; }
        public int IncidentsResolvedToday { get; set; }
        public int IncidentsEscalatedToday { get; set; }
        public float SatisfactionSumToday { get; set; }
        public int SatisfactionCountToday { get; set; }
        public Dictionary<string, int> PositiveDriverCountsToday { get; set; } = new Dictionary<string, int>(StringComparer.Ordinal);
        public Dictionary<string, int> NegativeDriverCountsToday { get; set; } = new Dictionary<string, int>(StringComparer.Ordinal);
    }

    public sealed class StaffPolicySaveData
    {
        public float BreakFatigueThreshold { get; set; } = 75f;
        public StaffPressureLevel PressureLevel { get; set; } = StaffPressureLevel.Normal;
        public bool AutoBreakEnabled { get; set; } = true;
    }

    public sealed class HotelIncidentSaveData
    {
        public Guid Id { get; set; }
        public IncidentType Type { get; set; }
        public Guid? TargetPlacedRoomId { get; set; }
        public Guid? TargetUnitId { get; set; }
        public Guid? TargetReservationId { get; set; }
        public long CreatedAtGameMinute { get; set; }
        public long EscalationDeadlineGameMinute { get; set; }
        public int Severity { get; set; } = 1;
        public decimal SuggestedCompensation { get; set; }
        public IncidentStatus Status { get; set; }
        public IncidentResponse? ChosenResponse { get; set; }
        public long? ResolvedAtGameMinute { get; set; }
        public string Summary { get; set; } = string.Empty;
    }

    public sealed class NightReportSaveData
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
        public decimal DailyRent { get; set; }
        public decimal DailyUtilities { get; set; }
        public decimal DailyPropertyTaxAccrual { get; set; }
        public decimal DailyInterest { get; set; }
        public decimal DailyInspectionFines { get; set; }
        public bool InsolvencyWarningActive { get; set; }
        public int InsolvencyDaysRemaining { get; set; }
        public EconomicPhase EconomicPhase { get; set; } = EconomicPhase.Normal;
    }

    public sealed class RoomBlueprintSaveData
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public RoomCategory Category { get; set; }
        public Guid? RoomTypeId { get; set; }
        public int Width { get; set; } = 1;
        public int Height { get; set; } = 1;
        public List<string> InstalledFurnitureKeys { get; set; } = new List<string>();
        public decimal EstimatedCost { get; set; }
    }

    public sealed class GuestAgentSaveData
    {
        public Guid ReservationId { get; set; }
        public Guid GuestId { get; set; }
        public string DisplayName { get; set; } = string.Empty;
        public GuestSegment Segment { get; set; }
        public int PartySize { get; set; }
        public Guid? AssignedPlacedRoomId { get; set; }
        public Guid? AssignedUnitId { get; set; }
        public string AssignedUnitNumber { get; set; } = string.Empty;
        public GuestVisualState VisualState { get; set; }
        public int CurrentTileX { get; set; }
        public int CurrentTileY { get; set; }
        public int TargetTileX { get; set; }
        public int TargetTileY { get; set; }
        public float MoveProgress { get; set; }
        public float MoodScore { get; set; }
        public int StayNights { get; set; }
        public decimal NightlyRate { get; set; }
        public int StateTimerMinutes { get; set; }
        public int WanderCooldownMinutes { get; set; }
    }

    public sealed class RivalActionSaveData
    {
        public RivalActionKind Kind { get; set; }
        public int OccurredOnDay { get; set; }
        public float Magnitude { get; set; }
        public int DurationDays { get; set; }
        public Guid? TargetEmployeeId { get; set; }
        public string PublicDescription { get; set; } = string.Empty;
    }

    public sealed class RivalHotelSaveData
    {
        public string Id { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public RivalArchetype Archetype { get; set; }
        public float Stars { get; set; } = 3f;
        public decimal BaseRate { get; set; } = 100m;
        public decimal CurrentRate { get; set; } = 100m;
        public decimal OperatingCostFloor { get; set; } = 60m;
        public float Occupancy { get; set; } = 0.65f;
        public float MarketShare { get; set; } = 0.25f;
        public float MarketingBudget { get; set; } = 1.0f;
        public float PricingAggressiveness { get; set; } = 0.5f;
        public RivalActionKind ActiveAction { get; set; }
        public int ActiveActionUntilDay { get; set; }
        public float ActiveActionMagnitude { get; set; }
        public int PlayerCounterPromoUntilDay { get; set; }
        public int? LastMatchedOnDay { get; set; }
        public int CooldownUntilDay { get; set; }
        public List<RivalActionSaveData> RecentActions { get; set; } = new List<RivalActionSaveData>();
    }

    public sealed class MacroEconomySaveData
    {
        public EconomicPhase Phase { get; set; } = EconomicPhase.Normal;
        public float LaggedDemandIndex { get; set; } = 1.0f;
        public int WeeksInPhase { get; set; }
        public int LastUpdatedWeekIndex { get; set; }
    }

    public sealed class ComplianceViolationSaveData
    {
        public Guid Id { get; set; }
        public InspectionType Type { get; set; }
        public int Severity { get; set; } = 1;
        public decimal DailyFineRate { get; set; }
        public int IssuedOnDay { get; set; }
        public int DaysOpen { get; set; }
        public string Reason { get; set; } = string.Empty;
        public bool IsResolved { get; set; }
        public int? ResolvedOnDay { get; set; }
    }

    public sealed class InspectionRecordSaveData
    {
        public Guid Id { get; set; }
        public int DayIndex { get; set; }
        public InspectionType Type { get; set; }
        public int Score { get; set; }
        public bool Passed { get; set; }
        public string Summary { get; set; } = string.Empty;
    }

    public sealed class ComplianceSaveData
    {
        public int NextInspectionDayIndex { get; set; } = 20;
        public InspectionType NextInspectionType { get; set; } = InspectionType.Hygiene;
        public int? LastInspectionScore { get; set; }
        public int? LastInspectionDayIndex { get; set; }
        public List<ComplianceViolationSaveData> Violations { get; set; } = new List<ComplianceViolationSaveData>();
        public List<InspectionRecordSaveData> History { get; set; } = new List<InspectionRecordSaveData>();
    }

    public sealed class MentorMissionSaveData
    {
        public int TotalCheckIns { get; set; }
        public int TotalCheckOuts { get; set; }
        public int TotalIncidentsResolved { get; set; }
        public List<string> CompletedMissionIds { get; set; } = new List<string>();
        public List<string> ClaimedMissionIds { get; set; } = new List<string>();
    }

    public sealed class ResearchSaveDto
    {
        public List<string> CompletedNodeIds { get; set; } = new List<string>();
        public string? ActiveNodeId { get; set; }
        public int ActiveDaysProgress { get; set; }
        public int ActiveDaysRequired { get; set; }
    }

    public sealed class OwnedHotelBranchSaveDto
    {
        public string BranchId { get; set; } = string.Empty;
        public string HotelName { get; set; } = string.Empty;
        public string CountryCode { get; set; } = "DE";
        public HotelConceptType Concept { get; set; } = HotelConceptType.StandardCity;
        public int Level { get; set; } = 1;
        public int RoomCount { get; set; }
        public int UnlockedFloors { get; set; } = 1;
        public float StarRating { get; set; } = 2.5f;
        public decimal EstimatedDailyRevenue { get; set; }
        public decimal EstimatedDailyProfit { get; set; }
        public float MarketSharePercent { get; set; } = 25f;
        public int LaunchedOnDay { get; set; }
        public string? SerializedPropertyStateJson { get; set; }
    }

    public sealed class EmpireSaveDto
    {
        public string ActiveBranchId { get; set; } = "branch_de_hq";
        public string ActiveCountryCode { get; set; } = "DE";
        public HotelConceptType ActiveConcept { get; set; } = HotelConceptType.StandardCity;
        public decimal TotalEmpireDailyProfitLastDay { get; set; }
        public List<OwnedHotelBranchSaveDto> Branches { get; set; } = new List<OwnedHotelBranchSaveDto>();
    }

    public sealed class ExecutiveDecisionOptionSaveDto
    {
        public int OptionIndex { get; set; }
        public string Label { get; set; } = string.Empty;
        public string EffectSummary { get; set; } = string.Empty;
        public decimal CashDelta { get; set; }
        public float ReputationDelta { get; set; }
        public int ResearchDaysDelta { get; set; }
        public int DemandBoostDays { get; set; }
        public float DemandBoostMultiplier { get; set; } = 1.0f;
        public float StaffSkillDelta { get; set; }
        public float StaffMoraleDelta { get; set; }
        public float RoomConditionDelta { get; set; }
    }

    public sealed class ExecutiveDecisionItemSaveDto
    {
        public string Id { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string CategoryTag { get; set; } = string.Empty;
        public int SpawnedOnDay { get; set; }
        public int ExpiresOnDay { get; set; }
        public bool IsResolved { get; set; }
        public List<ExecutiveDecisionOptionSaveDto> Options { get; set; } = new List<ExecutiveDecisionOptionSaveDto>();
    }

    public sealed class ExecutiveDecisionStateSaveDto
    {
        public int NextDecisionDay { get; set; } = 2;
        public int DemandBoostUntilDay { get; set; }
        public float ActiveDemandBoostMultiplier { get; set; } = 1.0f;
        public int TotalResolvedCount { get; set; }
        public List<ExecutiveDecisionItemSaveDto> ActiveDecisions { get; set; } = new List<ExecutiveDecisionItemSaveDto>();
    }
}
