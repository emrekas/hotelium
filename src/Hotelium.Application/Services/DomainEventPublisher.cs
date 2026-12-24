using System.Collections.Generic;
using Hotelium.Application.Abstractions;
using Hotelium.Domain.Common;
using Hotelium.Domain.Events;

namespace Hotelium.Application.Services
{
    /// <summary>
    /// Reflection-free strongly-typed dispatcher publishing drained domain events
    /// onto <see cref="IGameEventBus"/> under both their concrete type and <see cref="IDomainEvent"/>.
    /// </summary>
    internal static class DomainEventPublisher
    {
        public static void PublishAll(IGameEventBus bus, IReadOnlyList<IDomainEvent> events)
        {
            for (int i = 0; i < events.Count; i++)
            {
                IDomainEvent evt = events[i];
                PublishConcrete(bus, evt);
                bus.Publish(evt);
            }
        }

        private static void PublishConcrete(IGameEventBus bus, IDomainEvent evt)
        {
            switch (evt)
            {
                case PropertyImportedEvent e: bus.Publish(e); break;
                case RoomPlacedEvent e: bus.Publish(e); break;
                case RoomDemolishedEvent e: bus.Publish(e); break;
                case GridExpandedEvent e: bus.Publish(e); break;
                case RoomConnectivityChangedEvent e: bus.Publish(e); break;
                case ReservationCreatedEvent e: bus.Publish(e); break;
                case ReservationCanceledEvent e: bus.Publish(e); break;
                case ReservationNoShowEvent e: bus.Publish(e); break;
                case DemandTurnedAwayEvent e: bus.Publish(e); break;
                case GuestCheckedInEvent e: bus.Publish(e); break;
                case GuestCheckedOutEvent e: bus.Publish(e); break;
                case RoomConditionChangedEvent e: bus.Publish(e); break;
                case RoomMaintenanceChangedEvent e: bus.Publish(e); break;
                case EmployeeHiredEvent e: bus.Publish(e); break;
                case EmployeeFiredEvent e: bus.Publish(e); break;
                case EmployeeResignedEvent e: bus.Publish(e); break;
                case EmployeeLowMoraleWarningEvent e: bus.Publish(e); break;
                case TaskCreatedEvent e: bus.Publish(e); break;
                case TaskCompletedEvent e: bus.Publish(e); break;
                case TransactionRecordedEvent e: bus.Publish(e); break;
                case NightAuditCompletedEvent e: bus.Publish(e); break;
                case MonthlyCycleCompletedEvent e: bus.Publish(e); break;
                case TierUnlockedEvent e: bus.Publish(e); break;
                case OverdraftWarningChangedEvent e: bus.Publish(e); break;
                case BankruptcyTriggeredEvent e: bus.Publish(e); break;
            }
        }

        public static string FormatEventMessage(IDomainEvent evt)
        {
            switch (evt)
            {
                case RoomPlacedEvent e: return $"Placed {e.Category} room.";
                case RoomDemolishedEvent e: return $"Demolished {e.Category} room (refund {e.RefundAmount.ToDisplayString()}).";
                case GridExpandedEvent e: return $"Floor grid expanded to {e.NewWidth}x{e.NewHeight}.";
                case RoomConnectivityChangedEvent e: return e.IsConnectedToReception ? "Room connected to Reception." : "Room disconnected from Reception.";
                case ReservationCreatedEvent e: return $"New {e.Segment} reservation booked.";
                case ReservationCanceledEvent _: return "Reservation canceled.";
                case ReservationNoShowEvent _: return "Guest marked no-show.";
                case DemandTurnedAwayEvent e: return $"Turned away {e.Segment} guest ({e.Reason}).";
                case GuestCheckedInEvent _: return "Guest checked in.";
                case GuestCheckedOutEvent e: return $"Guest checked out (score {e.SatisfactionScore:0.0}).";
                case RoomConditionChangedEvent e: return $"Room condition: {e.OldCondition} -> {e.NewCondition}.";
                case RoomMaintenanceChangedEvent e: return $"Room maintenance: {e.OldState} -> {e.NewState}.";
                case EmployeeHiredEvent e: return $"Hired {e.Role}.";
                case EmployeeFiredEvent _: return "Employee dismissed.";
                case EmployeeResignedEvent e: return $"{e.DisplayName} resigned due to low morale.";
                case EmployeeLowMoraleWarningEvent e: return $"{e.DisplayName} low morale warning ({e.ConsecutiveDays} days).";
                case TaskCreatedEvent e: return $"Task created: {e.TaskType}.";
                case TaskCompletedEvent e: return $"Task completed: {e.TaskType}.";
                case TransactionRecordedEvent e: return $"{e.Category}: {e.SignedAmount.ToDisplayString()} (bal {e.NewBalance.ToDisplayString()}).";
                case NightAuditCompletedEvent e: return $"Night Audit {e.Day}: Occ {e.OccupancyPercent:0.0}%, ADR {e.Adr.ToDisplayString()}, RevPAR {e.RevPar.ToDisplayString()}.";
                case MonthlyCycleCompletedEvent e: return $"Month {e.MonthIndex} settled (payroll {e.TotalPayrollPaid.ToDisplayString()}, loans {e.TotalLoanPayment.ToDisplayString()}, profitable: {e.WasProfitableMonth}).";
                case TierUnlockedEvent e: return $"Unlocked {e.NewTier}!";
                case OverdraftWarningChangedEvent e: return e.IsInOverdraft ? $"Overdraft warning: day {e.ConsecutiveDays}." : "Exited overdraft.";
                case BankruptcyTriggeredEvent e: return $"BANKRUPTCY: {e.Reason} ({e.FinalCash.ToDisplayString()}).";
                default: return evt.GetType().Name;
            }
        }
    }
}
