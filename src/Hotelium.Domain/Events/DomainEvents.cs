using System;
using Hotelium.Domain.Common;

namespace Hotelium.Domain.Events
{
    public abstract class DomainEventBase : IDomainEvent
    {
        public Guid EventId { get; }
        public long OccurredAtGameMinute { get; }

        protected DomainEventBase(long occurredAtGameMinute, Guid? eventId = null)
        {
            EventId = eventId ?? Guid.NewGuid();
            OccurredAtGameMinute = occurredAtGameMinute;
        }
    }

    public sealed class PropertyImportedEvent : DomainEventBase
    {
        public HotelId HotelId { get; }
        public string ProviderName { get; }
        public string ExternalPropertyId { get; }
        public PropertyImportedEvent(long atMinute, HotelId hotelId, string providerName, string externalPropertyId)
            : base(atMinute)
        {
            HotelId = hotelId;
            ProviderName = providerName;
            ExternalPropertyId = externalPropertyId;
        }
    }

    public sealed class RoomPlacedEvent : DomainEventBase
    {
        public PlacedRoomId PlacedRoomId { get; }
        public RoomCategory Category { get; }
        public UnitId? LinkedUnitId { get; }
        public RoomPlacedEvent(long atMinute, PlacedRoomId placedRoomId, RoomCategory category, UnitId? linkedUnitId)
            : base(atMinute)
        {
            PlacedRoomId = placedRoomId;
            Category = category;
            LinkedUnitId = linkedUnitId;
        }
    }

    public sealed class RoomDemolishedEvent : DomainEventBase
    {
        public PlacedRoomId PlacedRoomId { get; }
        public RoomCategory Category { get; }
        public Money RefundAmount { get; }
        public RoomDemolishedEvent(long atMinute, PlacedRoomId placedRoomId, RoomCategory category, Money refundAmount)
            : base(atMinute)
        {
            PlacedRoomId = placedRoomId;
            Category = category;
            RefundAmount = refundAmount;
        }
    }

    public sealed class GridExpandedEvent : DomainEventBase
    {
        public int NewWidth { get; }
        public int NewHeight { get; }
        public int ExpansionCount { get; }
        public GridExpandedEvent(long atMinute, int newWidth, int newHeight, int expansionCount)
            : base(atMinute)
        {
            NewWidth = newWidth;
            NewHeight = newHeight;
            ExpansionCount = expansionCount;
        }
    }

    public sealed class RoomConnectivityChangedEvent : DomainEventBase
    {
        public PlacedRoomId PlacedRoomId { get; }
        public UnitId? LinkedUnitId { get; }
        public bool IsConnectedToReception { get; }
        public RoomConnectivityChangedEvent(long atMinute, PlacedRoomId placedRoomId, UnitId? linkedUnitId, bool isConnectedToReception)
            : base(atMinute)
        {
            PlacedRoomId = placedRoomId;
            LinkedUnitId = linkedUnitId;
            IsConnectedToReception = isConnectedToReception;
        }
    }

    public sealed class ReservationCreatedEvent : DomainEventBase
    {
        public ReservationId ReservationId { get; }
        public UnitId UnitId { get; }
        public GuestSegment Segment { get; }
        public ReservationCreatedEvent(long atMinute, ReservationId reservationId, UnitId unitId, GuestSegment segment)
            : base(atMinute)
        {
            ReservationId = reservationId;
            UnitId = unitId;
            Segment = segment;
        }
    }

    public sealed class ReservationCanceledEvent : DomainEventBase
    {
        public ReservationId ReservationId { get; }
        public ReservationCanceledEvent(long atMinute, ReservationId reservationId)
            : base(atMinute)
        {
            ReservationId = reservationId;
        }
    }

    public sealed class ReservationNoShowEvent : DomainEventBase
    {
        public ReservationId ReservationId { get; }
        public ReservationNoShowEvent(long atMinute, ReservationId reservationId)
            : base(atMinute)
        {
            ReservationId = reservationId;
        }
    }

    public sealed class DemandTurnedAwayEvent : DomainEventBase
    {
        public GuestSegment Segment { get; }
        public string Reason { get; }
        public DemandTurnedAwayEvent(long atMinute, GuestSegment segment, string reason)
            : base(atMinute)
        {
            Segment = segment;
            Reason = reason;
        }
    }

    public sealed class GuestCheckedInEvent : DomainEventBase
    {
        public ReservationId ReservationId { get; }
        public StayId StayId { get; }
        public UnitId UnitId { get; }
        public string? GuestName { get; }
        public string? UnitNumber { get; }
        public decimal NightlyRate { get; }
        public GuestCheckedInEvent(
            long atMinute,
            ReservationId reservationId,
            StayId stayId,
            UnitId unitId,
            string? guestName = null,
            string? unitNumber = null,
            decimal nightlyRate = 0m)
            : base(atMinute)
        {
            ReservationId = reservationId;
            StayId = stayId;
            UnitId = unitId;
            GuestName = guestName;
            UnitNumber = unitNumber;
            NightlyRate = nightlyRate;
        }
    }

    public sealed class GuestCheckedOutEvent : DomainEventBase
    {
        public ReservationId ReservationId { get; }
        public StayId StayId { get; }
        public UnitId UnitId { get; }
        public float SatisfactionScore { get; }
        public string? GuestName { get; }
        public string? UnitNumber { get; }
        public GuestCheckedOutEvent(
            long atMinute,
            ReservationId reservationId,
            StayId stayId,
            UnitId unitId,
            float satisfactionScore,
            string? guestName = null,
            string? unitNumber = null)
            : base(atMinute)
        {
            ReservationId = reservationId;
            StayId = stayId;
            UnitId = unitId;
            SatisfactionScore = satisfactionScore;
            GuestName = guestName;
            UnitNumber = unitNumber;
        }
    }

    public sealed class RoomConditionChangedEvent : DomainEventBase
    {
        public UnitId UnitId { get; }
        public UnitCondition OldCondition { get; }
        public UnitCondition NewCondition { get; }
        public RoomConditionChangedEvent(long atMinute, UnitId unitId, UnitCondition oldCondition, UnitCondition newCondition)
            : base(atMinute)
        {
            UnitId = unitId;
            OldCondition = oldCondition;
            NewCondition = newCondition;
        }
    }

    public sealed class RoomMaintenanceChangedEvent : DomainEventBase
    {
        public UnitId UnitId { get; }
        public MaintenanceState OldState { get; }
        public MaintenanceState NewState { get; }
        public RoomMaintenanceChangedEvent(long atMinute, UnitId unitId, MaintenanceState oldState, MaintenanceState newState)
            : base(atMinute)
        {
            UnitId = unitId;
            OldState = oldState;
            NewState = newState;
        }
    }

    public sealed class EmployeeHiredEvent : DomainEventBase
    {
        public EmployeeId EmployeeId { get; }
        public EmployeeRole Role { get; }
        public string? DisplayName { get; }
        public EmployeeHiredEvent(long atMinute, EmployeeId employeeId, EmployeeRole role, string? displayName = null)
            : base(atMinute)
        {
            EmployeeId = employeeId;
            Role = role;
            DisplayName = displayName;
        }
    }

    public sealed class EmployeeFiredEvent : DomainEventBase
    {
        public EmployeeId EmployeeId { get; }
        public EmployeeFiredEvent(long atMinute, EmployeeId employeeId)
            : base(atMinute)
        {
            EmployeeId = employeeId;
        }
    }

    public sealed class EmployeeResignedEvent : DomainEventBase
    {
        public EmployeeId EmployeeId { get; }
        public string DisplayName { get; }
        public EmployeeResignedEvent(long atMinute, EmployeeId employeeId, string displayName)
            : base(atMinute)
        {
            EmployeeId = employeeId;
            DisplayName = displayName;
        }
    }

    public sealed class EmployeeLowMoraleWarningEvent : DomainEventBase
    {
        public EmployeeId EmployeeId { get; }
        public string DisplayName { get; }
        public int ConsecutiveDays { get; }
        public EmployeeLowMoraleWarningEvent(long atMinute, EmployeeId employeeId, string displayName, int consecutiveDays)
            : base(atMinute)
        {
            EmployeeId = employeeId;
            DisplayName = displayName;
            ConsecutiveDays = consecutiveDays;
        }
    }

    public sealed class TaskCreatedEvent : DomainEventBase
    {
        public TaskId TaskId { get; }
        public OperationalTaskType TaskType { get; }
        public EmployeeRole RequiredRole { get; }
        public TaskCreatedEvent(long atMinute, TaskId taskId, OperationalTaskType taskType, EmployeeRole requiredRole)
            : base(atMinute)
        {
            TaskId = taskId;
            TaskType = taskType;
            RequiredRole = requiredRole;
        }
    }

    public sealed class TaskCompletedEvent : DomainEventBase
    {
        public TaskId TaskId { get; }
        public OperationalTaskType TaskType { get; }
        public EmployeeId? CompletedByEmployeeId { get; }
        public string? EmployeeName { get; }
        public TaskCompletedEvent(long atMinute, TaskId taskId, OperationalTaskType taskType, EmployeeId? completedByEmployeeId, string? employeeName = null)
            : base(atMinute)
        {
            TaskId = taskId;
            TaskType = taskType;
            CompletedByEmployeeId = completedByEmployeeId;
            EmployeeName = employeeName;
        }
    }

    public sealed class FurniturePlacedEvent : DomainEventBase
    {
        public PlacedRoomId PlacedRoomId { get; }
        public string ItemKey { get; }
        public string DisplayName { get; }
        public Money Cost { get; }
        public FurniturePlacedEvent(long atMinute, PlacedRoomId placedRoomId, string itemKey, string displayName, Money cost)
            : base(atMinute)
        {
            PlacedRoomId = placedRoomId;
            ItemKey = itemKey;
            DisplayName = displayName;
            Cost = cost;
        }
    }

    public sealed class FurnitureRemovedEvent : DomainEventBase
    {
        public PlacedRoomId PlacedRoomId { get; }
        public string ItemKey { get; }
        public string DisplayName { get; }
        public Money Refund { get; }
        public FurnitureRemovedEvent(long atMinute, PlacedRoomId placedRoomId, string itemKey, string displayName, Money refund)
            : base(atMinute)
        {
            PlacedRoomId = placedRoomId;
            ItemKey = itemKey;
            DisplayName = displayName;
            Refund = refund;
        }
    }

    public sealed class EmployeeRaiseGivenEvent : DomainEventBase
    {
        public EmployeeId EmployeeId { get; }
        public string DisplayName { get; }
        public Money OldSalary { get; }
        public Money NewSalary { get; }
        public float MoraleDelta { get; }
        public EmployeeRaiseGivenEvent(long atMinute, EmployeeId employeeId, string displayName, Money oldSalary, Money newSalary, float moraleDelta)
            : base(atMinute)
        {
            EmployeeId = employeeId;
            DisplayName = displayName;
            OldSalary = oldSalary;
            NewSalary = newSalary;
            MoraleDelta = moraleDelta;
        }
    }

    public sealed class EmployeeSentToBreakEvent : DomainEventBase
    {
        public EmployeeId EmployeeId { get; }
        public string DisplayName { get; }
        public EmployeeSentToBreakEvent(long atMinute, EmployeeId employeeId, string displayName)
            : base(atMinute)
        {
            EmployeeId = employeeId;
            DisplayName = displayName;
        }
    }

    public sealed class EmployeeShiftChangedEvent : DomainEventBase
    {
        public EmployeeId EmployeeId { get; }
        public string DisplayName { get; }
        public int ShiftStartMinuteOfDay { get; }
        public int ShiftDurationMinutes { get; }
        public EmployeeShiftChangedEvent(long atMinute, EmployeeId employeeId, string displayName, int shiftStartMinuteOfDay, int shiftDurationMinutes)
            : base(atMinute)
        {
            EmployeeId = employeeId;
            DisplayName = displayName;
            ShiftStartMinuteOfDay = shiftStartMinuteOfDay;
            ShiftDurationMinutes = shiftDurationMinutes;
        }
    }

    public sealed class TransactionRecordedEvent : DomainEventBase
    {
        public TransactionId TransactionId { get; }
        public TransactionCategory Category { get; }
        public Money SignedAmount { get; }
        public Money NewBalance { get; }
        public TransactionRecordedEvent(long atMinute, TransactionId transactionId, TransactionCategory category, Money signedAmount, Money newBalance)
            : base(atMinute)
        {
            TransactionId = transactionId;
            Category = category;
            SignedAmount = signedAmount;
            NewBalance = newBalance;
        }
    }

    public sealed class NightAuditCompletedEvent : DomainEventBase
    {
        public GameDate Day { get; }
        public float OccupancyPercent { get; }
        public Money Adr { get; }
        public Money RevPar { get; }
        public Money EndingCash { get; }
        public NightAuditCompletedEvent(long atMinute, GameDate day, float occupancyPercent, Money adr, Money revPar, Money endingCash)
            : base(atMinute)
        {
            Day = day;
            OccupancyPercent = occupancyPercent;
            Adr = adr;
            RevPar = revPar;
            EndingCash = endingCash;
        }
    }

    public sealed class MonthlyCycleCompletedEvent : DomainEventBase
    {
        public int MonthIndex { get; }
        public bool WasProfitableMonth { get; }
        public Money TotalPayrollPaid { get; }
        public Money TotalLoanPayment { get; }
        public MonthlyCycleCompletedEvent(long atMinute, int monthIndex, bool wasProfitableMonth, Money totalPayrollPaid, Money totalLoanPayment)
            : base(atMinute)
        {
            MonthIndex = monthIndex;
            WasProfitableMonth = wasProfitableMonth;
            TotalPayrollPaid = totalPayrollPaid;
            TotalLoanPayment = totalLoanPayment;
        }
    }

    public sealed class TierUnlockedEvent : DomainEventBase
    {
        public ProgressionTier NewTier { get; }
        public TierUnlockedEvent(long atMinute, ProgressionTier newTier)
            : base(atMinute)
        {
            NewTier = newTier;
        }
    }

    public sealed class OverdraftWarningChangedEvent : DomainEventBase
    {
        public bool IsInOverdraft { get; }
        public int ConsecutiveDays { get; }
        public OverdraftWarningChangedEvent(long atMinute, bool isInOverdraft, int consecutiveDays)
            : base(atMinute)
        {
            IsInOverdraft = isInOverdraft;
            ConsecutiveDays = consecutiveDays;
        }
    }

    public sealed class BankruptcyTriggeredEvent : DomainEventBase
    {
        public BankruptcyReason Reason { get; }
        public Money FinalCash { get; }
        public BankruptcyTriggeredEvent(long atMinute, BankruptcyReason reason, Money finalCash)
            : base(atMinute)
        {
            Reason = reason;
            FinalCash = finalCash;
        }
    }

    public sealed class StaffPolicyChangedEvent : DomainEventBase
    {
        public float BreakFatigueThreshold { get; }
        public StaffPressureLevel PressureLevel { get; }
        public bool AutoBreakEnabled { get; }
        public StaffPolicyChangedEvent(long atMinute, float breakFatigueThreshold, StaffPressureLevel pressureLevel, bool autoBreakEnabled)
            : base(atMinute)
        {
            BreakFatigueThreshold = breakFatigueThreshold;
            PressureLevel = pressureLevel;
            AutoBreakEnabled = autoBreakEnabled;
        }
    }

    public sealed class CriticRevealedEvent : DomainEventBase
    {
        public ReservationId ReservationId { get; }
        public string GuestName { get; }
        public float SatisfactionScore { get; }
        public float ReputationDelta { get; }
        public int PrestigePointsAwarded { get; }
        public CriticRevealedEvent(
            long atMinute,
            ReservationId reservationId,
            string guestName,
            float satisfactionScore,
            float reputationDelta,
            int prestigePointsAwarded)
            : base(atMinute)
        {
            ReservationId = reservationId;
            GuestName = guestName ?? string.Empty;
            SatisfactionScore = satisfactionScore;
            ReputationDelta = reputationDelta;
            PrestigePointsAwarded = prestigePointsAwarded;
        }
    }

    public sealed class IncidentSpawnedEvent : DomainEventBase
    {
        public Guid IncidentId { get; }
        public IncidentType Type { get; }
        public UnitId? TargetUnitId { get; }
        public ReservationId? TargetReservationId { get; }
        public int Severity { get; }
        public long EscalationDeadlineGameMinute { get; }
        public decimal SuggestedCompensation { get; }
        public string Summary { get; }
        public IncidentSpawnedEvent(
            long atMinute,
            Guid incidentId,
            IncidentType type,
            UnitId? targetUnitId,
            ReservationId? targetReservationId,
            int severity,
            long escalationDeadlineGameMinute,
            decimal suggestedCompensation,
            string summary)
            : base(atMinute)
        {
            IncidentId = incidentId;
            Type = type;
            TargetUnitId = targetUnitId;
            TargetReservationId = targetReservationId;
            Severity = severity;
            EscalationDeadlineGameMinute = escalationDeadlineGameMinute;
            SuggestedCompensation = suggestedCompensation;
            Summary = summary ?? string.Empty;
        }
    }

    public sealed class IncidentResolvedEvent : DomainEventBase
    {
        public Guid IncidentId { get; }
        public IncidentType Type { get; }
        public IncidentResponse Response { get; }
        public decimal CostPaid { get; }
        public float SatisfactionDelta { get; }
        public float ReputationDelta { get; }
        public IncidentResolvedEvent(
            long atMinute,
            Guid incidentId,
            IncidentType type,
            IncidentResponse response,
            decimal costPaid,
            float satisfactionDelta,
            float reputationDelta)
            : base(atMinute)
        {
            IncidentId = incidentId;
            Type = type;
            Response = response;
            CostPaid = costPaid;
            SatisfactionDelta = satisfactionDelta;
            ReputationDelta = reputationDelta;
        }
    }

    public sealed class IncidentEscalatedEvent : DomainEventBase
    {
        public Guid IncidentId { get; }
        public IncidentType Type { get; }
        public UnitId? TargetUnitId { get; }
        public ReservationId? TargetReservationId { get; }
        public string Summary { get; }
        public IncidentEscalatedEvent(
            long atMinute,
            Guid incidentId,
            IncidentType type,
            UnitId? targetUnitId,
            ReservationId? targetReservationId,
            string summary)
            : base(atMinute)
        {
            IncidentId = incidentId;
            Type = type;
            TargetUnitId = targetUnitId;
            TargetReservationId = targetReservationId;
            Summary = summary ?? string.Empty;
        }
    }

    public sealed class RoomTemplateSavedEvent : DomainEventBase
    {
        public Guid TemplateId { get; }
        public string Name { get; }
        public RoomCategory Category { get; }
        public RoomTemplateSavedEvent(long atMinute, Guid templateId, string name, RoomCategory category)
            : base(atMinute)
        {
            TemplateId = templateId;
            Name = name ?? string.Empty;
            Category = category;
        }
    }

    public sealed class ChannelMixChangedEvent : DomainEventBase
    {
        public float OtaSharePercent { get; }
        public float DirectSharePercent { get; }
        public ChannelMixChangedEvent(long atMinute, float otaSharePercent)
            : base(atMinute)
        {
            OtaSharePercent = otaSharePercent;
            DirectSharePercent = 100f - otaSharePercent;
        }
    }

    public interface ICriticalAlertEvent
    {
        bool RequiresAutoPause { get; }
    }

    public sealed class InsolvencyWarningEvent : DomainEventBase, ICriticalAlertEvent
    {
        public int ConsecutiveNegativeDays { get; }
        public int RecoveryDaysRemaining { get; }
        public Money CurrentCash { get; }
        public bool RequiresAutoPause => true;

        public InsolvencyWarningEvent(long atMinute, int consecutiveNegativeDays, int recoveryDaysRemaining, Money currentCash)
            : base(atMinute)
        {
            ConsecutiveNegativeDays = consecutiveNegativeDays;
            RecoveryDaysRemaining = recoveryDaysRemaining;
            CurrentCash = currentCash;
        }
    }

    public sealed class InsolvencyClearedEvent : DomainEventBase
    {
        public Money CurrentCash { get; }

        public InsolvencyClearedEvent(long atMinute, Money currentCash)
            : base(atMinute)
        {
            CurrentCash = currentCash;
        }
    }

    public sealed class RivalActionTriggeredEvent : DomainEventBase, ICriticalAlertEvent
    {
        public string RivalId { get; }
        public string RivalName { get; }
        public RivalActionKind ActionKind { get; }
        public float Magnitude { get; }
        public int DurationDays { get; }
        public string Description { get; }
        public bool RequiresAutoPause { get; }

        public RivalActionTriggeredEvent(
            long atMinute,
            string rivalId,
            string rivalName,
            RivalActionKind actionKind,
            float magnitude,
            int durationDays,
            string description)
            : base(atMinute)
        {
            RivalId = rivalId ?? string.Empty;
            RivalName = rivalName ?? string.Empty;
            ActionKind = actionKind;
            Magnitude = magnitude;
            DurationDays = durationDays;
            Description = description ?? string.Empty;
            RequiresAutoPause = actionKind == RivalActionKind.TargetedRateUndercut || actionKind == RivalActionKind.StaffPoachAttempt;
        }
    }

    public sealed class RivalCounterplayEvent : DomainEventBase
    {
        public string RivalId { get; }
        public string ActionName { get; }
        public string Description { get; }

        public RivalCounterplayEvent(long atMinute, string rivalId, string actionName, string description)
            : base(atMinute)
        {
            RivalId = rivalId ?? string.Empty;
            ActionName = actionName ?? string.Empty;
            Description = description ?? string.Empty;
        }
    }

    public sealed class EmployeePoachWarningEvent : DomainEventBase, ICriticalAlertEvent
    {
        public EmployeeId EmployeeId { get; }
        public string DisplayName { get; }
        public string RivalId { get; }
        public string RivalName { get; }
        public decimal OfferSalary { get; }
        public int ExpiresOnDayNumber { get; }
        public bool RequiresAutoPause => true;

        public EmployeePoachWarningEvent(
            long atMinute,
            EmployeeId employeeId,
            string displayName,
            string rivalId,
            string rivalName,
            decimal offerSalary,
            int expiresOnDayNumber)
            : base(atMinute)
        {
            EmployeeId = employeeId;
            DisplayName = displayName ?? string.Empty;
            RivalId = rivalId ?? string.Empty;
            RivalName = rivalName ?? string.Empty;
            OfferSalary = offerSalary;
            ExpiresOnDayNumber = expiresOnDayNumber;
        }
    }

    public sealed class EmployeePoachedEvent : DomainEventBase, ICriticalAlertEvent
    {
        public EmployeeId EmployeeId { get; }
        public string DisplayName { get; }
        public string RivalId { get; }
        public bool RequiresAutoPause => true;

        public EmployeePoachedEvent(long atMinute, EmployeeId employeeId, string displayName, string rivalId)
            : base(atMinute)
        {
            EmployeeId = employeeId;
            DisplayName = displayName ?? string.Empty;
            RivalId = rivalId ?? string.Empty;
        }
    }

    public sealed class EconomicPhaseChangedEvent : DomainEventBase
    {
        public EconomicPhase PreviousPhase { get; }
        public EconomicPhase NewPhase { get; }
        public float LaggedDemandIndex { get; }

        public EconomicPhaseChangedEvent(long atMinute, EconomicPhase previousPhase, EconomicPhase newPhase, float laggedDemandIndex)
            : base(atMinute)
        {
            PreviousPhase = previousPhase;
            NewPhase = newPhase;
            LaggedDemandIndex = laggedDemandIndex;
        }
    }

    public sealed class InspectionCompletedEvent : DomainEventBase, ICriticalAlertEvent
    {
        public InspectionType InspectionType { get; }
        public int Score { get; }
        public bool Passed { get; }
        public Guid? ViolationId { get; }
        public string Summary { get; }
        public bool RequiresAutoPause => !Passed;

        public InspectionCompletedEvent(
            long atMinute,
            InspectionType inspectionType,
            int score,
            bool passed,
            Guid? violationId,
            string summary)
            : base(atMinute)
        {
            InspectionType = inspectionType;
            Score = score;
            Passed = passed;
            ViolationId = violationId;
            Summary = summary ?? string.Empty;
        }
    }

    public sealed class InspectionViolationResolvedEvent : DomainEventBase
    {
        public Guid ViolationId { get; }
        public InspectionType InspectionType { get; }
        public decimal RemediationCost { get; }
        public bool AutoCleared { get; }

        public InspectionViolationResolvedEvent(
            long atMinute,
            Guid violationId,
            InspectionType inspectionType,
            decimal remediationCost,
            bool autoCleared)
            : base(atMinute)
        {
            ViolationId = violationId;
            InspectionType = inspectionType;
            RemediationCost = remediationCost;
            AutoCleared = autoCleared;
        }
    }

    public sealed class RoomRenovatedEvent : DomainEventBase
    {
        public PlacedRoomId PlacedRoomId { get; }
        public UnitId? UnitId { get; }
        public Money Cost { get; }
        public int BoostUntilDayNumber { get; }

        public RoomRenovatedEvent(long atMinute, PlacedRoomId placedRoomId, UnitId? unitId, Money cost, int boostUntilDayNumber)
            : base(atMinute)
        {
            PlacedRoomId = placedRoomId;
            UnitId = unitId;
            Cost = cost;
            BoostUntilDayNumber = boostUntilDayNumber;
        }
    }

    public sealed class MentorMissionCompletedEvent : DomainEventBase
    {
        public string MissionId { get; }
        public string Title { get; }
        public decimal CashReward { get; }
        public int PrestigeReward { get; }

        public MentorMissionCompletedEvent(
            long atMinute,
            string missionId,
            string title,
            decimal cashReward,
            int prestigeReward)
            : base(atMinute)
        {
            MissionId = missionId ?? string.Empty;
            Title = title ?? string.Empty;
            CashReward = cashReward;
            PrestigeReward = prestigeReward;
        }
    }

    public sealed class MentorMissionClaimedEvent : DomainEventBase
    {
        public string MissionId { get; }
        public string Title { get; }
        public decimal CashReward { get; }
        public int PrestigeReward { get; }

        public MentorMissionClaimedEvent(
            long atMinute,
            string missionId,
            string title,
            decimal cashReward,
            int prestigeReward)
            : base(atMinute)
        {
            MissionId = missionId ?? string.Empty;
            Title = title ?? string.Empty;
            CashReward = cashReward;
            PrestigeReward = prestigeReward;
        }
    }

    public sealed class ResearchStartedEvent : DomainEventBase
    {
        public string NodeId { get; }
        public string NodeName { get; }
        public decimal Cost { get; }
        public int DaysRequired { get; }

        public ResearchStartedEvent(long atMinute, string nodeId, string nodeName, decimal cost, int daysRequired)
            : base(atMinute)
        {
            NodeId = nodeId ?? string.Empty;
            NodeName = nodeName ?? string.Empty;
            Cost = cost;
            DaysRequired = daysRequired;
        }
    }

    public sealed class ResearchCompletedEvent : DomainEventBase
    {
        public string NodeId { get; }
        public string NodeName { get; }
        public string UnlockSummary { get; }

        public ResearchCompletedEvent(long atMinute, string nodeId, string nodeName, string unlockSummary)
            : base(atMinute)
        {
            NodeId = nodeId ?? string.Empty;
            NodeName = nodeName ?? string.Empty;
            UnlockSummary = unlockSummary ?? string.Empty;
        }
    }

    public sealed class FloorConstructedEvent : DomainEventBase
    {
        public int NewFloorIndex { get; }
        public int UnlockedFloors { get; }
        public decimal Cost { get; }

        public FloorConstructedEvent(long atMinute, int newFloorIndex, int unlockedFloors, decimal cost)
            : base(atMinute)
        {
            NewFloorIndex = newFloorIndex;
            UnlockedFloors = unlockedFloors;
            Cost = cost;
        }
    }

    public sealed class CountryHotelLaunchedEvent : DomainEventBase
    {
        public string BranchId { get; }
        public string CountryCode { get; }
        public string HotelName { get; }
        public HotelConceptType Concept { get; }
        public decimal AcquisitionCost { get; }

        public CountryHotelLaunchedEvent(long atMinute, string branchId, string countryCode, string hotelName, HotelConceptType concept, decimal acquisitionCost)
            : base(atMinute)
        {
            BranchId = branchId ?? string.Empty;
            CountryCode = countryCode ?? string.Empty;
            HotelName = hotelName ?? string.Empty;
            Concept = concept;
            AcquisitionCost = acquisitionCost;
        }
    }

    public sealed class ActiveHotelSwitchedEvent : DomainEventBase
    {
        public string BranchId { get; }
        public string CountryCode { get; }
        public string HotelName { get; }

        public ActiveHotelSwitchedEvent(long atMinute, string branchId, string countryCode, string hotelName)
            : base(atMinute)
        {
            BranchId = branchId ?? string.Empty;
            CountryCode = countryCode ?? string.Empty;
            HotelName = hotelName ?? string.Empty;
        }
    }

    public sealed class HotelConceptChangedEvent : DomainEventBase
    {
        public HotelConceptType PreviousConcept { get; }
        public HotelConceptType NewConcept { get; }
        public decimal Fee { get; }

        public HotelConceptChangedEvent(long atMinute, HotelConceptType previousConcept, HotelConceptType newConcept, decimal fee)
            : base(atMinute)
        {
            PreviousConcept = previousConcept;
            NewConcept = newConcept;
            Fee = fee;
        }
    }

    public sealed class ExecutiveDecisionSpawnedEvent : DomainEventBase
    {
        public string DecisionId { get; }
        public string Title { get; }
        public string CategoryTag { get; }

        public ExecutiveDecisionSpawnedEvent(long atMinute, string decisionId, string title, string categoryTag)
            : base(atMinute)
        {
            DecisionId = decisionId ?? string.Empty;
            Title = title ?? string.Empty;
            CategoryTag = categoryTag ?? string.Empty;
        }
    }

    public sealed class ExecutiveDecisionResolvedEvent : DomainEventBase
    {
        public string DecisionId { get; }
        public int OptionIndex { get; }
        public string OptionLabel { get; }

        public ExecutiveDecisionResolvedEvent(long atMinute, string decisionId, int optionIndex, string optionLabel)
            : base(atMinute)
        {
            DecisionId = decisionId ?? string.Empty;
            OptionIndex = optionIndex;
            OptionLabel = optionLabel ?? string.Empty;
        }
    }
}
