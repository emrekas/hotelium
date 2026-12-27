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
                case FurniturePlacedEvent e: bus.Publish(e); break;
                case FurnitureRemovedEvent e: bus.Publish(e); break;
                case EmployeeRaiseGivenEvent e: bus.Publish(e); break;
                case EmployeeSentToBreakEvent e: bus.Publish(e); break;
                case EmployeeShiftChangedEvent e: bus.Publish(e); break;
                case TransactionRecordedEvent e: bus.Publish(e); break;
                case NightAuditCompletedEvent e: bus.Publish(e); break;
                case MonthlyCycleCompletedEvent e: bus.Publish(e); break;
                case TierUnlockedEvent e: bus.Publish(e); break;
                case OverdraftWarningChangedEvent e: bus.Publish(e); break;
                case BankruptcyTriggeredEvent e: bus.Publish(e); break;
                case StaffPolicyChangedEvent e: bus.Publish(e); break;
                case CriticRevealedEvent e: bus.Publish(e); break;
                case IncidentSpawnedEvent e: bus.Publish(e); break;
                case IncidentResolvedEvent e: bus.Publish(e); break;
                case IncidentEscalatedEvent e: bus.Publish(e); break;
                case RoomTemplateSavedEvent e: bus.Publish(e); break;
                case ChannelMixChangedEvent e: bus.Publish(e); break;
                case InsolvencyWarningEvent e: bus.Publish(e); break;
                case InsolvencyClearedEvent e: bus.Publish(e); break;
                case RivalActionTriggeredEvent e: bus.Publish(e); break;
                case RivalCounterplayEvent e: bus.Publish(e); break;
                case EmployeePoachWarningEvent e: bus.Publish(e); break;
                case EmployeePoachedEvent e: bus.Publish(e); break;
                case EconomicPhaseChangedEvent e: bus.Publish(e); break;
                case InspectionCompletedEvent e: bus.Publish(e); break;
                case InspectionViolationResolvedEvent e: bus.Publish(e); break;
                case RoomRenovatedEvent e: bus.Publish(e); break;
                case ResearchStartedEvent e: bus.Publish(e); break;
                case ResearchCompletedEvent e: bus.Publish(e); break;
                case FloorConstructedEvent e: bus.Publish(e); break;
                case CountryHotelLaunchedEvent e: bus.Publish(e); break;
                case ActiveHotelSwitchedEvent e: bus.Publish(e); break;
                case HotelConceptChangedEvent e: bus.Publish(e); break;
                case ExecutiveDecisionSpawnedEvent e: bus.Publish(e); break;
                case ExecutiveDecisionResolvedEvent e: bus.Publish(e); break;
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
                case GuestCheckedInEvent e:
                    if (!string.IsNullOrWhiteSpace(e.GuestName))
                    {
                        return string.IsNullOrWhiteSpace(e.UnitNumber)
                            ? $"{e.GuestName} checked in (\u20AC{e.NightlyRate:0.##}/night)."
                            : $"{e.GuestName} checked into Room {e.UnitNumber} (\u20AC{e.NightlyRate:0.##}/night).";
                    }
                    return "Guest checked in.";
                case GuestCheckedOutEvent e:
                    if (!string.IsNullOrWhiteSpace(e.GuestName))
                    {
                        return string.IsNullOrWhiteSpace(e.UnitNumber)
                            ? $"{e.GuestName} checked out (score {e.SatisfactionScore:0.0})."
                            : $"{e.GuestName} checked out of Room {e.UnitNumber} (score {e.SatisfactionScore:0.0}).";
                    }
                    return $"Guest checked out (score {e.SatisfactionScore:0.0}).";
                case RoomConditionChangedEvent e: return $"Room condition: {e.OldCondition} -> {e.NewCondition}.";
                case RoomMaintenanceChangedEvent e: return $"Room maintenance: {e.OldState} -> {e.NewState}.";
                case EmployeeHiredEvent e:
                    return !string.IsNullOrWhiteSpace(e.DisplayName)
                        ? $"Hired {e.Role} {e.DisplayName}."
                        : $"Hired {e.Role}.";
                case EmployeeFiredEvent _: return "Employee dismissed.";
                case EmployeeResignedEvent e: return $"{e.DisplayName} resigned due to low morale.";
                case EmployeeLowMoraleWarningEvent e: return $"{e.DisplayName} low morale warning ({e.ConsecutiveDays} days).";
                case EmployeeRaiseGivenEvent e: return $"Gave {e.DisplayName} a raise ({e.OldSalary.ToDisplayString()} -> {e.NewSalary.ToDisplayString()}, +{e.MoraleDelta:0} morale).";
                case EmployeeSentToBreakEvent e: return $"Sent {e.DisplayName} on a break to Staff Room.";
                case EmployeeShiftChangedEvent e: return $"Updated {e.DisplayName} shift to {e.ShiftStartMinuteOfDay / 60:00}:{e.ShiftStartMinuteOfDay % 60:00} ({e.ShiftDurationMinutes / 60}h).";
                case FurniturePlacedEvent e: return $"Installed {e.DisplayName} ({e.Cost.ToDisplayString()}).";
                case FurnitureRemovedEvent e: return $"Removed {e.DisplayName} (refund {e.Refund.ToDisplayString()}).";
                case TaskCreatedEvent e: return $"Task created: {e.TaskType}.";
                case TaskCompletedEvent e:
                    return !string.IsNullOrWhiteSpace(e.EmployeeName)
                        ? $"{e.EmployeeName} completed {e.TaskType}."
                        : $"Task completed: {e.TaskType}.";
                case TransactionRecordedEvent e: return $"{e.Category}: {e.SignedAmount.ToDisplayString()} (bal {e.NewBalance.ToDisplayString()}).";
                case NightAuditCompletedEvent e: return $"Night Audit {e.Day}: Occ {e.OccupancyPercent:0.0}%, ADR {e.Adr.ToDisplayString()}, RevPAR {e.RevPar.ToDisplayString()}.";
                case MonthlyCycleCompletedEvent e: return $"Month {e.MonthIndex} settled (payroll {e.TotalPayrollPaid.ToDisplayString()}, loans {e.TotalLoanPayment.ToDisplayString()}, profitable: {e.WasProfitableMonth}).";
                case TierUnlockedEvent e: return $"Unlocked {e.NewTier}!";
                case OverdraftWarningChangedEvent e: return e.IsInOverdraft ? $"Overdraft warning: day {e.ConsecutiveDays}." : "Exited overdraft.";
                case BankruptcyTriggeredEvent e: return $"BANKRUPTCY: {e.Reason} ({e.FinalCash.ToDisplayString()}).";
                case StaffPolicyChangedEvent e: return $"Staff policy updated: break {e.BreakFatigueThreshold:0}%, pressure {e.PressureLevel}, auto-break {e.AutoBreakEnabled}.";
                case CriticRevealedEvent e: return $"MYSTERY CRITIC REVEALED: {e.GuestName} scored {e.SatisfactionScore:0.0} (rep {e.ReputationDelta:+0.0;-0.0}, +{e.PrestigePointsAwarded} Prestige).";
                case IncidentSpawnedEvent e: return $"INCIDENT: {e.Summary} (respond within 30 min).";
                case IncidentResolvedEvent e: return $"Incident {e.Type} resolved via {e.Response} (sat {e.SatisfactionDelta:+0;-0}, cost \u20AC{e.CostPaid:0.##}).";
                case IncidentEscalatedEvent e: return $"INCIDENT ESCALATED: {e.Summary} (ignored past deadline!).";
                case RoomTemplateSavedEvent e: return $"Saved room blueprint '{e.Name}' ({e.Category}).";
                case ChannelMixChangedEvent e: return $"Channel mix updated: {e.DirectSharePercent:0}% Direct / {e.OtaSharePercent:0}% OTA.";
                case InsolvencyWarningEvent e: return $"INSOLVENCY WARNING: {e.ConsecutiveNegativeDays} days negative! {e.RecoveryDaysRemaining} days to recover cash ({e.CurrentCash.ToDisplayString()}).";
                case InsolvencyClearedEvent e: return $"Insolvency warning cleared (cash {e.CurrentCash.ToDisplayString()}).";
                case RivalActionTriggeredEvent e: return $"RIVAL ALERT ({e.RivalName}): {e.Description}";
                case RivalCounterplayEvent e: return $"Counterplay: {e.Description}";
                case EmployeePoachWarningEvent e: return $"POACH ALERT: {e.RivalName} offered {e.DisplayName} {e.OfferSalary:0.##}/mo (expires Day {e.ExpiresOnDayNumber}).";
                case EmployeePoachedEvent e: return $"{e.DisplayName} was poached by a rival hotel!";
                case EconomicPhaseChangedEvent e: return $"Economy shifted: {e.PreviousPhase} -> {e.NewPhase} (demand index {e.LaggedDemandIndex:0.00}x).";
                case InspectionCompletedEvent e: return $"INSPECTION: {e.Summary}";
                case InspectionViolationResolvedEvent e: return e.AutoCleared
                    ? $"{e.InspectionType} violation auto-cleared."
                    : $"{e.InspectionType} violation remediated ({e.RemediationCost:0.##}).";
                case RoomRenovatedEvent e: return $"Renovated room ({e.Cost.ToDisplayString()}, quality boost until Day {e.BoostUntilDayNumber}).";
                case MentorMissionCompletedEvent e: return $"MENTOR GOAL READY: {e.Title} (claim \u20AC{e.CashReward:0} + {e.PrestigeReward} Prestige).";
                case MentorMissionClaimedEvent e: return $"Claimed mentor goal '{e.Title}' (+\u20AC{e.CashReward:0}, +{e.PrestigeReward} Prestige).";
                case ResearchStartedEvent e: return $"Started research '{e.NodeName}' ({e.DaysRequired} days, \u20AC{e.Cost:0}).";
                case ResearchCompletedEvent e: return $"RESEARCH COMPLETED: {e.NodeName} — {e.UnlockSummary}.";
                case FloorConstructedEvent e: return $"Constructed Floor {e.NewFloorIndex + 1} ({e.UnlockedFloors} unlocked, \u20AC{e.Cost:0}).";
                case CountryHotelLaunchedEvent e: return $"Launched '{e.HotelName}' in {e.CountryCode} ({e.Concept}, \u20AC{e.AcquisitionCost:0}).";
                case ActiveHotelSwitchedEvent e: return $"Switched active hotel to '{e.HotelName}' ({e.CountryCode}).";
                case HotelConceptChangedEvent e: return $"Rebranded hotel concept: {e.PreviousConcept} -> {e.NewConcept} (\u20AC{e.Fee:0}).";
                case ExecutiveDecisionSpawnedEvent e: return $"EXECUTIVE DECISION: {e.Title} [{e.CategoryTag}]";
                case ExecutiveDecisionResolvedEvent e: return $"Decision resolved: {e.OptionLabel}.";
                default: return evt.GetType().Name;
            }
        }
    }
}
