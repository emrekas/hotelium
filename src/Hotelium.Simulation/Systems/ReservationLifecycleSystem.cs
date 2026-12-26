using System;
using Hotelium.Domain.Common;
using Hotelium.Domain.Events;
using Hotelium.Domain.Operations;
using Hotelium.Domain.Reservations;
using Hotelium.Domain.Rooms;
using Hotelium.Simulation.Scheduling;

namespace Hotelium.Simulation.Systems
{
    /// <summary>
    /// System 3: Opens CheckIn/CheckOut tasks, retries unready room check-ins, marks NoShow at 23:30,
    /// and executes CheckIn/CheckOut completion side effects (INV-12, FR-034).
    /// </summary>
    public sealed class ReservationLifecycleSystem : ISimulationSystem
    {
        public string Name => "ReservationLifecycle";

        public void Tick(SimulationContext context)
        {
            var due = context.DueEvents;
            for (int i = 0; i < due.Count; i++)
            {
                ScheduledEvent ev = due[i];
                switch (ev.EventType)
                {
                    case ScheduledEventTypes.CheckOutWindowStart:
                        OpenDueCheckOutTasks(context);
                        break;

                    case ScheduledEventTypes.CheckInArrival:
                        if (ev.ReferenceId.HasValue)
                        {
                            HandleCheckInArrival(context, ReservationId.From(ev.ReferenceId.Value), ev.IntPayload ?? 0, ev.StringPayload);
                        }
                        break;

                    case ScheduledEventTypes.ReservationNoShowCheck:
                        if (ev.ReferenceId.HasValue)
                        {
                            HandleNoShowCheck(context, ReservationId.From(ev.ReferenceId.Value));
                        }
                        break;
                }
            }
        }

        private static void OpenDueCheckOutTasks(SimulationContext context)
        {
            var world = context.World;
            context.Navigation.EnsureCacheValid(world.FloorGrid);
            PlacedRoomId? receptionId = context.Navigation.PrimaryReception?.Id;

            for (int i = 0; i < world.ActiveReservations.Count; i++)
            {
                Reservation res = world.ActiveReservations[i];
                if (res.Status != ReservationStatus.InHouse || res.CheckOutDate > context.CurrentDay)
                {
                    continue;
                }

                if (world.HasActiveTask(OperationalTaskType.CheckOut, reservationId: res.Id))
                {
                    continue;
                }

                Unit? unit = res.AssignedUnitId.HasValue ? world.GetUnit(res.AssignedUnitId.Value) : null;
                PlacedRoomId? targetRoom = receptionId ?? unit?.PlacedRoomId;

                var task = new OperationalTask(
                    context.NextTaskId(),
                    OperationalTaskType.CheckOut,
                    EmployeeRole.Receptionist,
                    priority: 90,
                    baseDurationMinutes: context.Config.BaseCheckOutMinutes,
                    createdAtGameMinute: context.CurrentGameMinute,
                    targetPlacedRoomId: targetRoom,
                    targetUnitId: res.AssignedUnitId,
                    targetReservationId: res.Id);

                world.AddTask(task);
                context.Emit(new TaskCreatedEvent(context.CurrentGameMinute, task.Id, task.Type, task.RequiredRole));
            }
        }

        private static void HandleCheckInArrival(
            SimulationContext context,
            ReservationId reservationId,
            int delayedFlag,
            string? originalArrivalText)
        {
            var world = context.World;
            Reservation? res = world.GetReservation(reservationId);
            if (res == null || res.Status != ReservationStatus.Confirmed)
            {
                return;
            }

            if (world.HasActiveTask(OperationalTaskType.CheckIn, reservationId: res.Id))
            {
                return;
            }

            Unit? unit = res.AssignedUnitId.HasValue ? world.GetUnit(res.AssignedUnitId.Value) : null;
            if (unit == null || !unit.IsBookable)
            {
                // Try reassigning to another conflict-free bookable unit.
                Unit? replacement = FindReplacementUnit(world, res);
                if (replacement != null)
                {
                    res.AssignUnit(replacement.Id);
                    unit = replacement;
                }
                else
                {
                    // Cannot accommodate due to room becoming disconnected/OOO.
                    res.Cancel();
                    world.RemoveFromActiveReservations(res.Id);
                    context.Emit(new ReservationCanceledEvent(context.CurrentGameMinute, res.Id));
                    return;
                }
            }

            long originalArrivalMinute = SimulationContext.TryParseLong(originalArrivalText, out long parsed)
                ? parsed
                : context.CurrentGameMinute;

            // If room is dirty or still occupied before 22:30, retry in 15 min and record unready delay.
            bool unready = unit.IsOccupied || unit.Condition != UnitCondition.Clean;
            if (unready && context.CurrentTime.MinuteOfDay < 1350)
            {
                context.Schedule(
                    context.CurrentGameMinute + 15,
                    ScheduledEventTypes.CheckInArrival,
                    referenceId: res.Id.Value,
                    intPayload: 1,
                    stringPayload: SimulationContext.FormatLong(originalArrivalMinute));
                return;
            }

            // Encode original arrival minute in createdAtGameMinute so wait calculation stays exact.
            context.Navigation.EnsureCacheValid(world.FloorGrid);
            PlacedRoomId? receptionId = context.Navigation.PrimaryReception?.Id ?? unit.PlacedRoomId;

            GuestAgentSystem.SpawnForArrival(context, res, unit);

            var task = new OperationalTask(
                context.NextTaskId(),
                OperationalTaskType.CheckIn,
                EmployeeRole.Receptionist,
                priority: delayedFlag != 0 ? 105 : 100,
                baseDurationMinutes: context.Config.BaseCheckInMinutes,
                createdAtGameMinute: originalArrivalMinute,
                targetPlacedRoomId: receptionId,
                targetUnitId: unit.Id,
                targetReservationId: res.Id);

            world.AddTask(task);
            context.Emit(new TaskCreatedEvent(context.CurrentGameMinute, task.Id, task.Type, task.RequiredRole));
        }

        private static void HandleNoShowCheck(SimulationContext context, ReservationId reservationId)
        {
            var world = context.World;
            Reservation? res = world.GetReservation(reservationId);
            if (res == null || res.Status != ReservationStatus.Confirmed)
            {
                return;
            }

            if (world.HasActiveTask(OperationalTaskType.CheckIn, reservationId: res.Id))
            {
                return;
            }

            res.MarkNoShow();
            world.RemoveFromActiveReservations(res.Id);
            context.Emit(new ReservationNoShowEvent(context.CurrentGameMinute, res.Id));
        }

        public static void CompleteCheckInTask(SimulationContext context, OperationalTask task)
        {
            if (!task.TargetReservationId.HasValue) return;
            var world = context.World;
            Reservation? res = world.GetReservation(task.TargetReservationId.Value);
            if (res == null || res.Status != ReservationStatus.Confirmed)
            {
                return;
            }

            if (!res.AssignedUnitId.HasValue) return;
            Unit? unit = world.GetUnit(res.AssignedUnitId.Value);
            if (unit == null) return;

            int waitMinutes = (int)Math.Max(0, context.CurrentGameMinute - task.CreatedAtGameMinute);
            bool experiencedUnreadyDelay = task.Priority > 100 || unit.Condition != UnitCondition.Clean;

            unit.MarkOccupied(res.Id);
            res.MarkInHouse();

            var stay = new Stay(
                context.NextStayId(),
                res.Id,
                unit.Id,
                context.CurrentGameMinute,
                waitMinutes,
                experiencedUnreadyDelay,
                unit.Condition);
            world.AddStay(stay);
            world.CheckInsToday++;
            world.MentorMissions.RecordCheckIn();

            // Record grounded stay events at check-in for decoupled review generation.
            if (waitMinutes <= 5)
            {
                res.RecordStayEvent(context.CurrentGameMinute, StayEventCode.FastCheckIn, 6f, $"{waitMinutes}m wait");
            }
            else if (waitMinutes >= 15)
            {
                res.RecordStayEvent(context.CurrentGameMinute, StayEventCode.SlowCheckIn, -10f, $"{waitMinutes}m wait");
            }

            if (unit.Condition == UnitCondition.Clean && !experiencedUnreadyDelay)
            {
                res.RecordStayEvent(context.CurrentGameMinute, StayEventCode.SpotlessRoom, 8f, $"Room {unit.UnitNumber}");
            }
            else if (unit.Condition == UnitCondition.Dirty || experiencedUnreadyDelay)
            {
                res.RecordStayEvent(context.CurrentGameMinute, StayEventCode.DirtyRoom, -14f, $"Room {unit.UnitNumber}");
            }

            if (unit.Maintenance != MaintenanceState.None)
            {
                res.RecordStayEvent(context.CurrentGameMinute, StayEventCode.RoomBroken, -15f, unit.Maintenance.ToString());
            }

            Domain.Building.PlacedRoom? placedRoom = unit.PlacedRoomId.HasValue
                ? world.FloorGrid.GetRoomById(unit.PlacedRoomId.Value)
                : null;
            RoomFurnitureBonuses fb = FurnitureBonusHelper.SumRoomBonuses(placedRoom, context.Config);
            if (fb.ComfortBonus > 0f || fb.PrestigeBonus > 0f)
            {
                res.RecordStayEvent(context.CurrentGameMinute, StayEventCode.UpgradedFurniture, 8f, $"Room {unit.UnitNumber}");
            }

            // Post first night's room payment immediately at check-in so player hears/sees cash flow live.
            // NightAudit checks folio description to avoid double-charging this business day.
            if (context.CurrentDay >= res.CheckInDate && context.CurrentDay < res.CheckOutDate)
            {
                string nightDesc = $"Room night ({context.CurrentDay})";
                bool alreadyPosted = false;
                for (int i = 0; i < res.Folio.Items.Count; i++)
                {
                    if (res.Folio.Items[i].Type == FolioLineItemType.NightlyCharge &&
                        string.Equals(res.Folio.Items[i].Description, nightDesc, StringComparison.Ordinal))
                    {
                        alreadyPosted = true;
                        break;
                    }
                }

                if (!alreadyPosted)
                {
                    res.Folio.PostLineItem(
                        FolioLineItemType.NightlyCharge,
                        context.CurrentGameMinute,
                        nightDesc,
                        res.LockedNightlyRate,
                        itemId: context.Random.Event.NextDeterministicGuid());
                    res.Folio.RecordPayment(res.LockedNightlyRate);

                    EconomyAndAuditSystem.PostTransaction(
                        context,
                        TransactionCategory.RoomRevenue,
                        res.LockedNightlyRate,
                        $"Check-in payment ({unit.UnitNumber}, {context.CurrentDay})",
                        res.Id.Value,
                        context.CurrentDay);

                    // Debit OTA (18%) vs Direct (6%) distribution fee separately so gross RoomRevenue remains exact.
                    decimal commRate = MarketAndDemandSystem.GetChannelCommissionRate(res.Channel);
                    decimal commAmount = decimal.Round(res.LockedNightlyRate.Amount * commRate, 2, MidpointRounding.AwayFromZero);
                    if (commAmount > 0m)
                    {
                        EconomyAndAuditSystem.PostTransaction(
                            context,
                            TransactionCategory.ChannelCommission,
                            Money.Of(-commAmount, world.Hotel.CurrencyCode),
                            $"{res.Channel} commission ({commRate * 100m:0}%, {unit.UnitNumber})",
                            res.Id.Value,
                            context.CurrentDay);
                    }
                }
            }

            Domain.Guests.Guest? guest = world.GetGuest(res.GuestId);
            context.Emit(new GuestCheckedInEvent(
                context.CurrentGameMinute,
                res.Id,
                stay.Id,
                unit.Id,
                guest?.DisplayName,
                unit.UnitNumber,
                res.LockedNightlyRate.Amount));
        }

        /// <summary>
        /// Completes check-out per INV-12 and FR-034:
        /// settles and closes folio, flips unit Dirty, spawns Cleaning task, and queues Stay satisfaction/review for System 7.
        /// </summary>
        public static void CompleteCheckOutTask(SimulationContext context, OperationalTask task, Employee? receptionist)
        {
            if (!task.TargetReservationId.HasValue) return;
            ExecuteCheckOut(context, task.TargetReservationId.Value, receptionist);
        }

        /// <summary>
        /// Executes check-out transition directly for a given InHouse reservation (used by System 5 and explicit engine commands).
        /// </summary>
        public static DomainResult ExecuteCheckOut(SimulationContext context, ReservationId reservationId, Employee? receptionist = null)
        {
            var world = context.World;
            Reservation? res = world.GetReservation(reservationId);
            if (res == null)
            {
                return DomainResult.Fail("RESERVATION_NOT_FOUND", $"Reservation '{reservationId}' not found.");
            }

            if (res.Status != ReservationStatus.InHouse)
            {
                return DomainResult.Fail("RESERVATION_NOT_IN_HOUSE", $"Reservation '{reservationId}' is in status '{res.Status}'.");
            }

            if (!res.AssignedUnitId.HasValue)
            {
                return DomainResult.Fail("UNIT_NOT_FOUND", "Reservation has no assigned unit.");
            }

            Unit? unit = world.GetUnit(res.AssignedUnitId.Value);
            if (unit == null)
            {
                return DomainResult.Fail("UNIT_NOT_FOUND", $"Assigned unit '{res.AssignedUnitId}' not found.");
            }

            Stay? stay = world.GetStayByReservation(res.Id);
            if (stay == null)
            {
                stay = new Stay(
                    context.NextStayId(),
                    res.Id,
                    unit.Id,
                    res.BookedAtGameMinute,
                    0,
                    false,
                    UnitCondition.Clean);
                world.AddStay(stay);
            }

            // Settle unpaid folio balance and close reservation/folio.
            Money balance = res.Folio.Balance;
            if (balance.Amount > 0m)
            {
                res.Folio.RecordPayment(balance);
            }

            res.MarkCheckedOut();
            world.RemoveFromActiveReservations(res.Id);

            // Vacate & mark Dirty (INV-12, FR-034).
            unit.MarkVacated();
            UnitCondition oldCondition = unit.Condition;
            unit.SetCondition(UnitCondition.Dirty);
            if (oldCondition != UnitCondition.Dirty)
            {
                context.Emit(new RoomConditionChangedEvent(context.CurrentGameMinute, unit.Id, oldCondition, UnitCondition.Dirty));
            }

            // Spawn Cleaning task (FR-034).
            var cleaningTask = new OperationalTask(
                context.NextTaskId(),
                OperationalTaskType.Cleaning,
                EmployeeRole.Housekeeper,
                priority: 70,
                baseDurationMinutes: context.Config.BaseCleaningMinutes,
                createdAtGameMinute: context.CurrentGameMinute,
                targetPlacedRoomId: unit.PlacedRoomId,
                targetUnitId: unit.Id,
                targetReservationId: res.Id);

            world.AddTask(cleaningTask);
            context.Emit(new TaskCreatedEvent(context.CurrentGameMinute, cleaningTask.Id, cleaningTask.Type, cleaningTask.RequiredRole));

            // Queue satisfaction, EMA reputation update, templated review, and GuestCheckedOutEvent for System 7.
            context.PendingCheckOuts.Add(new CompletedCheckOutRecord(res, stay, unit, receptionist));
            return DomainResult.Ok();
        }

        private static Unit? FindReplacementUnit(State.SimulationWorld world, Reservation res)
        {
            for (int i = 0; i < world.SortedUnits.Count; i++)
            {
                Unit u = world.SortedUnits[i];
                if (!u.IsBookable || u.MaxOccupancy < res.PartySize) continue;
                if (u.RoomTypeId != res.RoomTypeId) continue;
                if (!world.HasActiveUnitConflict(u.Id, res.CheckInDate, res.CheckOutDate, res.Id))
                {
                    return u;
                }
            }

            return null;
        }
    }
}
