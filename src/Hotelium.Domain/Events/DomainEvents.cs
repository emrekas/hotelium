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
}
