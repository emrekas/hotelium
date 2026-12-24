using System.Collections.Generic;
using Hotelium.Domain.Building;
using Hotelium.Domain.Common;
using Hotelium.Domain.Guests;
using Hotelium.Domain.Operations;
using Hotelium.Domain.Reservations;
using Hotelium.Domain.Rooms;
using Hotelium.Simulation.Navigation;
using Hotelium.Simulation.State;

namespace Hotelium.Simulation.Systems
{
    /// <summary>
    /// Maintains deterministic visual <see cref="GuestAgent"/> movement and state transitions
    /// synchronized with reservations and operational check-in/check-out tasks.
    /// Zero RNG consumption so movement stays strictly reproducible and lightweight.
    /// </summary>
    public static class GuestAgentSystem
    {
        public const float WalkSpeedTilesPerMinute = 0.5f;
        private const int TaxiArriveDurationMinutes = 2;
        private const int TaxiLeaveDurationMinutes = 2;
        private const int DepartedRetainMinutes = 5;
        private const int RoomActivityToggleMinutes = 20;

        public static GuestAgent SpawnForArrival(SimulationContext context, Reservation res, Unit? unit)
        {
            var world = context.World;
            GuestAgent? existing = world.GetGuestAgentByReservation(res.Id);
            if (existing != null)
            {
                return existing;
            }

            Guest? guest = world.GetGuest(res.GuestId);
            GridCoord entrance = world.FloorGrid.EntranceTile;

            var agent = new GuestAgent(
                res.Id,
                res.GuestId,
                guest?.DisplayName ?? "Guest",
                guest?.Segment ?? GuestSegment.Tourist,
                res.PartySize,
                unit?.PlacedRoomId,
                unit?.Id,
                unit?.UnitNumber ?? string.Empty,
                GuestVisualState.TaxiArriving,
                entrance,
                moodScore: 78f,
                stayNights: res.Nights,
                nightlyRate: res.LockedNightlyRate.Amount,
                stateTimerMinutes: TaxiArriveDurationMinutes,
                wanderCooldownMinutes: RoomActivityToggleMinutes,
                targetTile: entrance,
                moveProgress: 0f);

            world.AddGuestAgent(agent);
            return agent;
        }

        public static void RebuildFromReservations(SimulationWorld world, GridNavigationService nav)
        {
            world.ClearGuestAgents();
            nav.EnsureCacheValid(world.FloorGrid);

            GridCoord receptionTile = nav.PrimaryReception?.WorkAnchorTile ?? world.FloorGrid.EntranceTile;

            for (int i = 0; i < world.ActiveReservations.Count; i++)
            {
                Reservation res = world.ActiveReservations[i];
                Guest? guest = world.GetGuest(res.GuestId);
                Unit? unit = res.AssignedUnitId.HasValue ? world.GetUnit(res.AssignedUnitId.Value) : null;
                PlacedRoom? room = unit?.PlacedRoomId.HasValue == true
                    ? nav.GetRoomByIdCached(world.FloorGrid, unit.PlacedRoomId.Value)
                    : null;

                if (res.Status == ReservationStatus.InHouse)
                {
                    bool hasCheckOutTask = world.HasActiveTask(OperationalTaskType.CheckOut, reservationId: res.Id);
                    GridCoord tile = hasCheckOutTask
                        ? receptionTile
                        : (room?.WorkAnchorTile ?? world.FloorGrid.EntranceTile);
                    GuestVisualState state = hasCheckOutTask
                        ? GuestVisualState.CheckingOut
                        : GuestVisualState.InRoomActive;

                    world.AddGuestAgent(new GuestAgent(
                        res.Id, res.GuestId, guest?.DisplayName ?? "Guest",
                        guest?.Segment ?? GuestSegment.Tourist, res.PartySize,
                        unit?.PlacedRoomId, unit?.Id, unit?.UnitNumber ?? string.Empty,
                        state, tile, 78f, res.Nights, res.LockedNightlyRate.Amount,
                        stateTimerMinutes: 0, wanderCooldownMinutes: RoomActivityToggleMinutes,
                        targetTile: tile, moveProgress: 0f));
                }
                else if (res.Status == ReservationStatus.Confirmed &&
                         world.HasActiveTask(OperationalTaskType.CheckIn, reservationId: res.Id))
                {
                    world.AddGuestAgent(new GuestAgent(
                        res.Id, res.GuestId, guest?.DisplayName ?? "Guest",
                        guest?.Segment ?? GuestSegment.Tourist, res.PartySize,
                        unit?.PlacedRoomId, unit?.Id, unit?.UnitNumber ?? string.Empty,
                        GuestVisualState.CheckingIn, receptionTile, 78f, res.Nights, res.LockedNightlyRate.Amount,
                        stateTimerMinutes: 0, wanderCooldownMinutes: RoomActivityToggleMinutes,
                        targetTile: receptionTile, moveProgress: 0f));
                }
            }
        }

        public static void Tick(SimulationContext context)
        {
            var world = context.World;
            var grid = world.FloorGrid;
            var nav = context.Navigation;
            nav.EnsureCacheValid(grid);

            GridCoord entrance = grid.EntranceTile;
            GridCoord receptionTile = nav.PrimaryReception?.WorkAnchorTile ?? entrance;

            // Ensure any InHouse reservation added via CheckInNow has a visual actor too.
            for (int i = 0; i < world.ActiveReservations.Count; i++)
            {
                Reservation res = world.ActiveReservations[i];
                if (res.Status == ReservationStatus.InHouse && world.GetGuestAgentByReservation(res.Id) == null)
                {
                    Guest? guest = world.GetGuest(res.GuestId);
                    Unit? unit = res.AssignedUnitId.HasValue ? world.GetUnit(res.AssignedUnitId.Value) : null;
                    PlacedRoom? room = unit?.PlacedRoomId.HasValue == true ? nav.GetRoomByIdCached(grid, unit.PlacedRoomId.Value) : null;
                    GridCoord tile = room?.WorkAnchorTile ?? receptionTile;
                    world.AddGuestAgent(new GuestAgent(
                        res.Id, res.GuestId, guest?.DisplayName ?? "Guest",
                        guest?.Segment ?? GuestSegment.Tourist, res.PartySize,
                        unit?.PlacedRoomId, unit?.Id, unit?.UnitNumber ?? string.Empty,
                        GuestVisualState.WalkingToRoom, receptionTile, 80f, res.Nights, res.LockedNightlyRate.Amount,
                        targetTile: tile));
                }
            }

            List<GuestAgent> agents = world.GuestAgents;
            for (int i = agents.Count - 1; i >= 0; i--)
            {
                GuestAgent agent = agents[i];
                Reservation? res = world.GetReservation(agent.ReservationId);
                if (res == null || res.Status == ReservationStatus.Canceled || res.Status == ReservationStatus.NoShow)
                {
                    world.RemoveGuestAgentAt(i);
                    continue;
                }

                // Sync room assignment if reassigned.
                if (res.AssignedUnitId != agent.AssignedUnitId)
                {
                    Unit? newUnit = res.AssignedUnitId.HasValue ? world.GetUnit(res.AssignedUnitId.Value) : null;
                    agent.SetAssignedRoom(newUnit?.PlacedRoomId, newUnit?.Id, newUnit?.UnitNumber ?? string.Empty);
                }

                PlacedRoom? guestRoom = agent.AssignedPlacedRoomId.HasValue
                    ? nav.GetRoomByIdCached(grid, agent.AssignedPlacedRoomId.Value)
                    : null;
                GridCoord roomTile = guestRoom?.WorkAnchorTile ?? receptionTile;

                switch (agent.VisualState)
                {
                    case GuestVisualState.TaxiArriving:
                        if (res.Status == ReservationStatus.InHouse)
                        {
                            agent.SetState(GuestVisualState.WalkingToRoom);
                        }
                        else if (res.Status == ReservationStatus.CheckedOut)
                        {
                            agent.SetState(GuestVisualState.LeavingToTaxi, TaxiLeaveDurationMinutes);
                        }
                        else if (agent.StateTimerMinutes > 0)
                        {
                            agent.DecrementStateTimer();
                            if (agent.StateTimerMinutes <= 0)
                            {
                                agent.SetState(GuestVisualState.WalkingToReception);
                            }
                        }
                        else
                        {
                            agent.SetState(GuestVisualState.WalkingToReception);
                        }
                        break;

                    case GuestVisualState.WalkingToReception:
                        if (res.Status == ReservationStatus.InHouse)
                        {
                            agent.SetState(GuestVisualState.WalkingToRoom);
                            break;
                        }

                        if (AdvanceAlongPath(grid, nav, agent, receptionTile))
                        {
                            agent.SetState(IsTaskActive(world, OperationalTaskType.CheckIn, res.Id)
                                ? GuestVisualState.CheckingIn
                                : GuestVisualState.QueuingAtReception);
                        }
                        break;

                    case GuestVisualState.QueuingAtReception:
                        if (res.Status == ReservationStatus.InHouse)
                        {
                            agent.SetState(GuestVisualState.WalkingToRoom);
                        }
                        else if (IsTaskActive(world, OperationalTaskType.CheckIn, res.Id))
                        {
                            agent.SetState(GuestVisualState.CheckingIn);
                        }
                        else
                        {
                            agent.AdjustMood(-0.25f);
                        }
                        break;

                    case GuestVisualState.CheckingIn:
                        if (res.Status == ReservationStatus.InHouse)
                        {
                            agent.AdjustMood(3f);
                            agent.SetState(GuestVisualState.WalkingToRoom);
                        }
                        else if (!IsTaskActive(world, OperationalTaskType.CheckIn, res.Id))
                        {
                            agent.SetState(GuestVisualState.QueuingAtReception);
                        }
                        break;

                    case GuestVisualState.WalkingToRoom:
                        if (res.Status == ReservationStatus.CheckedOut)
                        {
                            agent.SetState(GuestVisualState.LeavingToTaxi, TaxiLeaveDurationMinutes);
                            break;
                        }

                        if (HasOpenTask(world, OperationalTaskType.CheckOut, res.Id))
                        {
                            agent.SetState(GuestVisualState.WalkingToCheckOut);
                            break;
                        }

                        if (AdvanceAlongPath(grid, nav, agent, roomTile))
                        {
                            float quality = FurnitureBonusHelper.ComputeRoomQualityScore(
                                guestRoom,
                                res.RoomTypeId.IsEmpty ? null : world.GetRoomType(res.RoomTypeId),
                                context.Config);
                            agent.AdjustMood((quality - 55f) * 0.1f);
                            agent.SetState(GuestVisualState.InRoomActive);
                            agent.SetWanderCooldown(RoomActivityToggleMinutes);
                        }
                        break;

                    case GuestVisualState.InRoomActive:
                    case GuestVisualState.InRoomResting:
                        if (res.Status == ReservationStatus.CheckedOut)
                        {
                            agent.SetState(GuestVisualState.LeavingToTaxi, TaxiLeaveDurationMinutes);
                            break;
                        }

                        if (HasOpenTask(world, OperationalTaskType.CheckOut, res.Id))
                        {
                            agent.SetState(GuestVisualState.WalkingToCheckOut);
                            break;
                        }

                        agent.DecrementWanderCooldown();
                        if (agent.WanderCooldownMinutes <= 0)
                        {
                            GuestVisualState nextRoomState = agent.VisualState == GuestVisualState.InRoomActive
                                ? GuestVisualState.InRoomResting
                                : GuestVisualState.InRoomActive;
                            agent.SetState(nextRoomState);
                            agent.SetWanderCooldown(RoomActivityToggleMinutes);
                        }
                        break;

                    case GuestVisualState.WalkingToCheckOut:
                        if (res.Status == ReservationStatus.CheckedOut)
                        {
                            agent.SetState(GuestVisualState.LeavingToTaxi, TaxiLeaveDurationMinutes);
                            break;
                        }

                        if (AdvanceAlongPath(grid, nav, agent, receptionTile))
                        {
                            agent.SetState(GuestVisualState.CheckingOut);
                        }
                        break;

                    case GuestVisualState.CheckingOut:
                        if (res.Status == ReservationStatus.CheckedOut)
                        {
                            agent.SetState(GuestVisualState.LeavingToTaxi, TaxiLeaveDurationMinutes);
                        }
                        break;

                    case GuestVisualState.LeavingToTaxi:
                        if (AdvanceAlongPath(grid, nav, agent, entrance))
                        {
                            if (agent.StateTimerMinutes > 0)
                            {
                                agent.DecrementStateTimer();
                            }
                            else
                            {
                                agent.SetState(GuestVisualState.Departed, DepartedRetainMinutes);
                            }
                        }
                        break;

                    case GuestVisualState.Departed:
                        agent.DecrementStateTimer();
                        if (agent.StateTimerMinutes <= 0)
                        {
                            world.RemoveGuestAgentAt(i);
                        }
                        break;
                }
            }
        }

        private static bool AdvanceAlongPath(FloorGrid grid, GridNavigationService nav, GuestAgent agent, GridCoord goal)
        {
            if (agent.CurrentTile == goal)
            {
                agent.SetPosition(goal, goal, 0f);
                return true;
            }

            if (!nav.TryFindPath(grid, agent.CurrentTile, goal, out IReadOnlyList<GridCoord> path) || path.Count == 0)
            {
                // If unreachable (e.g. empty test grid or demolished corridor), snap cleanly so guests never deadlock.
                agent.SetPosition(goal, goal, 0f);
                return true;
            }

            GridCoord nextStep = path[0];
            float progress = agent.MoveProgress + WalkSpeedTilesPerMinute;
            if (progress >= 1.0f)
            {
                GridCoord current = nextStep;
                progress -= 1.0f;
                if (progress >= 1.0f) progress = 0f;

                if (current == goal)
                {
                    agent.SetPosition(goal, goal, 0f);
                    return true;
                }

                GridCoord nextTarget = path.Count > 1 ? path[1] : current;
                agent.SetPosition(current, nextTarget, progress);
                return false;
            }

            agent.SetPosition(agent.CurrentTile, nextStep, progress);
            return false;
        }

        private static bool HasOpenTask(SimulationWorld world, OperationalTaskType type, ReservationId resId)
        {
            return world.HasActiveTask(type, reservationId: resId);
        }

        private static bool IsTaskActive(SimulationWorld world, OperationalTaskType type, ReservationId resId)
        {
            for (int i = 0; i < world.OpenTasks.Count; i++)
            {
                OperationalTask task = world.OpenTasks[i];
                if (task.Type == type &&
                    task.TargetReservationId == resId &&
                    (task.Status == OperationalTaskStatus.Assigned || task.Status == OperationalTaskStatus.InProgress))
                {
                    return true;
                }
            }

            return false;
        }
    }
}
