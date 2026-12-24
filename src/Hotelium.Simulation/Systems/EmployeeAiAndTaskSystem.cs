using System;
using System.Collections.Generic;
using Hotelium.Domain.Building;
using Hotelium.Domain.Common;
using Hotelium.Domain.Events;
using Hotelium.Domain.Operations;
using Hotelium.Domain.Rooms;
using Hotelium.Simulation.Scheduling;

namespace Hotelium.Simulation.Systems
{
    /// <summary>
    /// System 5: Candidate pool refreshes, staff shifts, fatigue/morale support-room modifiers,
    /// deterministic utility-based task assignment, grid path walking, work progress, and task completion
    /// (FR-020..FR-023, ADR-017).
    /// </summary>
    public sealed class EmployeeAiAndTaskSystem : ISimulationSystem
    {
        private static readonly string[] StaffFirstNames = new[]
        {
            "Mia", "Leon", "Nina", "Paul", "Eva", "Tim", "Julia", "Max",
            "Laura", "Jan", "Sarah", "Ben", "Lisa", "Felix", "Marie", "Tom"
        };

        private static readonly string[] StaffLastNames = new[]
        {
            "Schmidt", "Mueller", "Schneider", "Bauer", "Koch", "Richter", "Frank", "Wolf",
            "Becker", "Schulz", "Berger", "Braun", "Kraus", "Vogel", "Seidel", "Winter"
        };

        public static readonly EmployeeRole[] VerticalSliceRoles = new[]
        {
            EmployeeRole.Receptionist,
            EmployeeRole.Housekeeper,
            EmployeeRole.MaintenanceTechnician
        };

        public string Name => "EmployeeAiAndTask";

        public void Tick(SimulationContext context)
        {
            var world = context.World;
            var cfg = context.Config;
            var nav = context.Navigation;
            nav.EnsureCacheValid(world.FloorGrid);

            // Handle scheduled candidate pool refreshes.
            for (int i = 0; i < context.DueEvents.Count; i++)
            {
                if (context.DueEvents[i].EventType == ScheduledEventTypes.CandidatePoolRefresh)
                {
                    RefreshCandidatePool(context);
                }
            }

            bool hasHousekeepingRoom = nav.HasConnectedHousekeepingRoom;
            bool hasStaffRoom = nav.HasConnectedStaffRoom;
            int minuteOfDay = context.CurrentTime.MinuteOfDay;

            // Missing Staff Room daily morale decay runs right before System 7 low-morale streak evaluation.
            if (context.NightAuditTriggeredThisTick && !hasStaffRoom && cfg.MissingStaffRoomDailyMoraleDecay > 0f)
            {
                for (int i = 0; i < world.SortedEmployees.Count; i++)
                {
                    Employee emp = world.SortedEmployees[i];
                    if (emp.State != EmployeeState.Resigned)
                    {
                        emp.AdjustMorale(-cfg.MissingStaffRoomDailyMoraleDecay);
                    }
                }
            }

            for (int i = 0; i < world.SortedEmployees.Count; i++)
            {
                Employee emp = world.SortedEmployees[i];
                if (emp.State == EmployeeState.Resigned)
                {
                    continue;
                }

                // 1. Shift enforcement
                if (!emp.IsOnShift(minuteOfDay))
                {
                    if (emp.CurrentTaskId.HasValue)
                    {
                        ReleaseEmployeeTask(world, emp);
                    }

                    float offShiftRecovery = cfg.FatigueRecoveryPerRestMinute * 0.5f;
                    emp.AdjustFatigue(-offShiftRecovery);
                    emp.SetState(EmployeeState.OffShift);
                    continue;
                }

                if (emp.State == EmployeeState.OffShift)
                {
                    emp.SetState(EmployeeState.Idle);
                }

                // 2. Fatigue / Resting management (walk to Staff Room & recover boosted by furniture)
                if (!emp.CurrentTaskId.HasValue && (emp.Fatigue >= 95f || emp.State == EmployeeState.Resting))
                {
                    if (emp.BreakMinutesRemaining <= 0 && emp.Fatigue <= 15f)
                    {
                        emp.SetState(EmployeeState.Idle);
                    }
                    else
                    {
                        emp.SetState(EmployeeState.Resting);
                        emp.DecrementBreakMinute();

                        GridCoord restTile = nav.PrimaryStaffRoom?.WorkAnchorTile ?? ResolveHomeTile(world.FloorGrid, nav, emp);
                        if (emp.CurrentTile != restTile &&
                            nav.TryFindPath(world.FloorGrid, emp.CurrentTile, restTile, out IReadOnlyList<GridCoord> restPath) &&
                            restPath.Count > 0)
                        {
                            emp.SetPosition(restPath[0], 0f);
                        }

                        var recoveryMults = FurnitureBonusHelper.GetStaffRecoveryMultipliers(world, cfg);
                        float recoveryRate = (hasStaffRoom
                            ? cfg.FatigueRecoveryPerRestMinute
                            : cfg.FatigueRecoveryPerRestMinute * 0.4f) * recoveryMults.FatigueMultiplier;
                        emp.AdjustFatigue(-recoveryRate);
                        if (hasStaffRoom)
                        {
                            emp.AdjustMorale(0.15f * recoveryMults.MoraleMultiplier);
                        }
                        continue;
                    }
                }

                // 3. Task Assignment for idle staff (walk calmly to home room when idle)
                if (!emp.CurrentTaskId.HasValue)
                {
                    OperationalTask? bestTask = world.OpenTasks.Count > 0 ? SelectBestPendingTask(context, emp) : null;
                    if (bestTask == null)
                    {
                        GridCoord homeTile = ResolveHomeTile(world.FloorGrid, nav, emp);
                        if (emp.CurrentTile != homeTile &&
                            nav.TryFindPath(world.FloorGrid, emp.CurrentTile, homeTile, out IReadOnlyList<GridCoord> homePath) &&
                            homePath.Count > 0)
                        {
                            emp.SetState(EmployeeState.Walking);
                            emp.SetPosition(homePath[0], 0f);
                        }
                        else
                        {
                            emp.SetState(EmployeeState.Idle);
                        }
                        continue;
                    }

                    bestTask.AssignTo(emp.Id);
                    emp.AssignTask(bestTask.Id);
                    emp.SetState(EmployeeState.Walking);
                }

                // 4. Execute active task (Walk -> Work -> Complete)
                OperationalTask? activeTask = emp.CurrentTaskId.HasValue ? world.GetTask(emp.CurrentTaskId.Value) : null;
                if (activeTask == null ||
                    activeTask.Status == OperationalTaskStatus.Completed ||
                    activeTask.Status == OperationalTaskStatus.Cancelled)
                {
                    emp.ClearTask();
                    emp.SetState(EmployeeState.Idle);
                    continue;
                }

                GridCoord targetTile = ResolveTaskTargetTile(world.FloorGrid, nav, activeTask, emp.CurrentTile);
                if (emp.CurrentTile != targetTile)
                {
                    if (nav.TryFindPath(world.FloorGrid, emp.CurrentTile, targetTile, out IReadOnlyList<GridCoord> path) && path.Count > 0)
                    {
                        emp.SetState(EmployeeState.Walking);
                        emp.SetPosition(path[0], 0f);
                        if (emp.CurrentTile != targetTile)
                        {
                            continue;
                        }
                    }
                    else if (world.FloorGrid.Rooms.Count > 0 && activeTask.TargetPlacedRoomId.HasValue)
                    {
                        // Target room became unreachable; release task back to pending.
                        activeTask.ReleaseBackToPending();
                        emp.ClearTask();
                        emp.SetState(EmployeeState.Idle);
                        continue;
                    }
                    else
                    {
                        // No physical room layout (e.g. direct unit-test task): work in place.
                        emp.SetPosition(targetTile, 0f);
                    }
                }

                // Wait for arriving guest visual actor to reach Reception before completing check-in work.
                if (activeTask.Type == OperationalTaskType.CheckIn && activeTask.TargetReservationId.HasValue)
                {
                    State.GuestAgent? guestAgent = world.GetGuestAgentByReservation(activeTask.TargetReservationId.Value);
                    if (guestAgent != null &&
                        (guestAgent.VisualState == GuestVisualState.TaxiArriving ||
                         guestAgent.VisualState == GuestVisualState.WalkingToReception))
                    {
                        emp.SetState(EmployeeState.Idle);
                        continue;
                    }
                }

                // 5. Work progress with Skill / Morale / Fatigue / Support-room / Furniture modifiers (FR-021, FR-023)
                emp.SetState(EmployeeState.Working);

                float speed = emp.GetEffectiveSpeedMultiplier(
                    cfg.LowMoraleSpeedThreshold,
                    cfg.LowMoraleSpeedMultiplier,
                    cfg.HighFatigueThreshold,
                    cfg.HighFatigueSpeedMultiplier);

                if (activeTask.Type == OperationalTaskType.Cleaning && !hasHousekeepingRoom)
                {
                    float penalty = cfg.MissingHousekeepingRoomCleaningMultiplier > 0f
                        ? cfg.MissingHousekeepingRoomCleaningMultiplier
                        : 2.0f;
                    speed /= penalty;
                }

                // Apply real furniture/equipment speed bonuses (0% bonus when no furniture is installed).
                switch (activeTask.Type)
                {
                    case OperationalTaskType.CheckIn:
                    case OperationalTaskType.CheckOut:
                        speed *= FurnitureBonusHelper.GetCheckInSpeedMultiplier(world, cfg);
                        break;
                    case OperationalTaskType.Cleaning:
                    case OperationalTaskType.Inspection:
                        speed *= FurnitureBonusHelper.GetCleaningSpeedMultiplier(world, cfg);
                        break;
                    case OperationalTaskType.MinorRepair:
                    case OperationalTaskType.OutOfOrderRepair:
                        speed *= FurnitureBonusHelper.GetRepairSpeedMultiplier(world, cfg);
                        break;
                }

                float fatigueGain = cfg.FatigueGainPerWorkMinute * (hasStaffRoom ? 1.0f : cfg.MissingStaffRoomFatigueMultiplier);
                emp.AdjustFatigue(fatigueGain);

                bool completed = activeTask.AdvanceWork(speed, context.CurrentGameMinute);
                if (completed)
                {
                    world.RemoveFromOpenTasks(activeTask.Id);
                    emp.ClearTask();
                    emp.SetState(EmployeeState.Idle);
                    CompleteTaskSideEffects(context, activeTask, emp);
                    context.Emit(new TaskCompletedEvent(context.CurrentGameMinute, activeTask.Id, activeTask.Type, emp.Id, emp.DisplayName));
                }
            }

            // Advance visual guest actors right after check-in/check-out tasks update this tick.
            GuestAgentSystem.Tick(context);
        }

        public static GridCoord ResolveHomeTile(FloorGrid grid, Navigation.GridNavigationService nav, Employee emp)
        {
            nav.EnsureCacheValid(grid);
            switch (emp.Role)
            {
                case EmployeeRole.Receptionist:
                    return nav.PrimaryReception?.WorkAnchorTile ?? grid.EntranceTile;
                case EmployeeRole.Housekeeper:
                    return nav.PrimaryHousekeepingRoom?.WorkAnchorTile
                           ?? nav.PrimaryReception?.WorkAnchorTile
                           ?? grid.EntranceTile;
                case EmployeeRole.MaintenanceTechnician:
                    return nav.PrimaryStaffRoom?.WorkAnchorTile
                           ?? nav.PrimaryReception?.WorkAnchorTile
                           ?? grid.EntranceTile;
                default:
                    return nav.PrimaryReception?.WorkAnchorTile ?? grid.EntranceTile;
            }
        }

        public static void RefreshCandidatePool(SimulationContext context)
        {
            var world = context.World;
            var cfg = context.Config;
            world.CandidatePool.Clear();

            int countPerRole = cfg.CandidatesPerRole > 0 ? cfg.CandidatesPerRole : 3;
            for (int r = 0; r < VerticalSliceRoles.Length; r++)
            {
                EmployeeRole role = VerticalSliceRoles[r];
                decimal baseSalary = cfg.GetStaffRoleConfig(role).BaseMonthlySalary;

                for (int c = 0; c < countPerRole; c++)
                {
                    int skill = context.Random.Staff.NextInt(25, 86);
                    Money salary = CalculateSalaryForSkill(cfg, baseSalary, skill, world.Hotel.CurrencyCode);
                    string first = StaffFirstNames[context.Random.Staff.NextInt(0, StaffFirstNames.Length)];
                    string last = StaffLastNames[context.Random.Staff.NextInt(0, StaffLastNames.Length)];
                    world.CandidatePool.Add(new EmployeeCandidate(
                        context.NextCandidateId(),
                        string.Concat(first, " ", last),
                        role,
                        skill,
                        salary));
                }
            }

            world.Hotel.SetLastCandidateRefreshDay(context.CurrentDay.DayIndex);
        }

        public static Money CalculateSalaryForSkill(BalanceConfig cfg, decimal baseMonthlySalary, int skill, string currencyCode)
        {
            float range = cfg.SalarySkillMax - cfg.SalarySkillMin;
            float t = range > 0f ? (skill - cfg.SalarySkillMin) / range : 0.5f;
            if (t < 0f) t = 0f;
            if (t > 1f) t = 1f;

            decimal mult = cfg.SalarySkillMinMultiplier + ((decimal)t * (cfg.SalarySkillMaxMultiplier - cfg.SalarySkillMinMultiplier));
            return Money.Of(baseMonthlySalary * mult, currencyCode);
        }

        public static void ReleaseEmployeeTask(State.SimulationWorld world, Employee emp)
        {
            if (!emp.CurrentTaskId.HasValue)
            {
                return;
            }

            OperationalTask? task = world.GetTask(emp.CurrentTaskId.Value);
            if (task != null && task.Status != OperationalTaskStatus.Completed && task.Status != OperationalTaskStatus.Cancelled)
            {
                task.ReleaseBackToPending();
            }

            emp.ClearTask();
        }

        private static OperationalTask? SelectBestPendingTask(SimulationContext context, Employee emp)
        {
            var world = context.World;
            var grid = world.FloorGrid;
            var nav = context.Navigation;
            List<OperationalTask> open = world.OpenTasks;

            OperationalTask? best = null;
            int bestPriority = int.MinValue;
            int bestDistance = int.MaxValue;

            for (int i = 0; i < open.Count; i++)
            {
                OperationalTask task = open[i];
                if (task.Status != OperationalTaskStatus.Pending || task.RequiredRole != emp.Role)
                {
                    continue;
                }

                GridCoord targetTile = ResolveTaskTargetTile(grid, nav, task, emp.CurrentTile);
                int distance;
                if (emp.CurrentTile == targetTile)
                {
                    distance = 0;
                }
                else
                {
                    distance = nav.GetDistance(grid, emp.CurrentTile, targetTile);
                    if (distance < 0)
                    {
                        if (grid.Rooms.Count > 0 && task.TargetPlacedRoomId.HasValue)
                        {
                            // Unreachable room — skip.
                            continue;
                        }

                        distance = emp.CurrentTile.ManhattanDistanceTo(targetTile);
                    }
                }

                bool isBetter = false;
                if (best == null)
                {
                    isBetter = true;
                }
                else if (task.Priority != bestPriority)
                {
                    isBetter = task.Priority > bestPriority;
                }
                else if (distance != bestDistance)
                {
                    isBetter = distance < bestDistance;
                }
                else if (task.CreatedAtGameMinute != best.CreatedAtGameMinute)
                {
                    isBetter = task.CreatedAtGameMinute < best.CreatedAtGameMinute;
                }
                else if (task.Id.CompareTo(best.Id) < 0)
                {
                    isBetter = true;
                }

                if (isBetter)
                {
                    best = task;
                    bestPriority = task.Priority;
                    bestDistance = distance;
                }
            }

            return best;
        }

        private static GridCoord ResolveTaskTargetTile(
            FloorGrid grid,
            Navigation.GridNavigationService nav,
            OperationalTask task,
            GridCoord fallback)
        {
            if (task.TargetPlacedRoomId.HasValue)
            {
                PlacedRoom? room = nav.GetRoomByIdCached(grid, task.TargetPlacedRoomId.Value);
                if (room != null)
                {
                    return room.WorkAnchorTile;
                }
            }

            return fallback;
        }

        private static void CompleteTaskSideEffects(SimulationContext context, OperationalTask task, Employee emp)
        {
            var world = context.World;
            var cfg = context.Config;
            string currency = world.Hotel.CurrencyCode;

            switch (task.Type)
            {
                case OperationalTaskType.CheckIn:
                    ReservationLifecycleSystem.CompleteCheckInTask(context, task);
                    break;

                case OperationalTaskType.CheckOut:
                    ReservationLifecycleSystem.CompleteCheckOutTask(context, task, emp);
                    break;

                case OperationalTaskType.Cleaning:
                {
                    if (!task.TargetUnitId.HasValue) break;
                    Unit? unit = world.GetUnit(task.TargetUnitId.Value);
                    if (unit == null) break;

                    UnitCondition oldCondition = unit.Condition;
                    UnitCondition newCondition = cfg.EnableInspectionStep
                        ? UnitCondition.CleanToBeInspected
                        : UnitCondition.Clean;

                    unit.SetCondition(newCondition);
                    if (oldCondition != newCondition)
                    {
                        context.Emit(new RoomConditionChangedEvent(context.CurrentGameMinute, unit.Id, oldCondition, newCondition));
                    }

                    if (cfg.CleaningSuppliesCost > 0m)
                    {
                        EconomyAndAuditSystem.PostTransaction(
                            context,
                            TransactionCategory.CleaningSupplies,
                            Money.Of(-cfg.CleaningSuppliesCost, currency),
                            $"Cleaning supplies ({unit.UnitNumber})",
                            unit.Id.Value,
                            context.CurrentDay);
                    }

                    if (cfg.EnableInspectionStep)
                    {
                        var inspectTask = new OperationalTask(
                            context.NextTaskId(),
                            OperationalTaskType.Inspection,
                            EmployeeRole.Housekeeper,
                            priority: 60,
                            baseDurationMinutes: cfg.BaseInspectionMinutes,
                            createdAtGameMinute: context.CurrentGameMinute,
                            targetPlacedRoomId: unit.PlacedRoomId,
                            targetUnitId: unit.Id);
                        world.AddTask(inspectTask);
                        context.Emit(new TaskCreatedEvent(context.CurrentGameMinute, inspectTask.Id, inspectTask.Type, inspectTask.RequiredRole));
                    }
                    break;
                }

                case OperationalTaskType.Inspection:
                {
                    if (!task.TargetUnitId.HasValue) break;
                    Unit? unit = world.GetUnit(task.TargetUnitId.Value);
                    if (unit == null) break;
                    UnitCondition oldCondition = unit.Condition;
                    unit.SetCondition(UnitCondition.Clean);
                    if (oldCondition != UnitCondition.Clean)
                    {
                        context.Emit(new RoomConditionChangedEvent(context.CurrentGameMinute, unit.Id, oldCondition, UnitCondition.Clean));
                    }
                    break;
                }

                case OperationalTaskType.MinorRepair:
                {
                    if (!task.TargetUnitId.HasValue) break;
                    Unit? unit = world.GetUnit(task.TargetUnitId.Value);
                    if (unit == null) break;

                    MaintenanceState oldState = unit.Maintenance;
                    unit.ResetWear(20f);
                    unit.SetMaintenance(MaintenanceState.None);
                    if (oldState != MaintenanceState.None)
                    {
                        context.Emit(new RoomMaintenanceChangedEvent(context.CurrentGameMinute, unit.Id, oldState, MaintenanceState.None));
                    }

                    if (cfg.MinorRepairCost > 0m)
                    {
                        EconomyAndAuditSystem.PostTransaction(
                            context,
                            TransactionCategory.MaintenanceRepair,
                            Money.Of(-cfg.MinorRepairCost, currency),
                            $"Minor repair ({unit.UnitNumber})",
                            unit.Id.Value,
                            context.CurrentDay);
                    }
                    break;
                }

                case OperationalTaskType.OutOfOrderRepair:
                {
                    if (!task.TargetUnitId.HasValue) break;
                    Unit? unit = world.GetUnit(task.TargetUnitId.Value);
                    if (unit == null) break;

                    MaintenanceState oldState = unit.Maintenance;
                    unit.ResetWear(0f);
                    unit.SetMaintenance(MaintenanceState.None);
                    if (oldState != MaintenanceState.None)
                    {
                        context.Emit(new RoomMaintenanceChangedEvent(context.CurrentGameMinute, unit.Id, oldState, MaintenanceState.None));
                    }

                    if (cfg.OutOfOrderRepairCost > 0m)
                    {
                        EconomyAndAuditSystem.PostTransaction(
                            context,
                            TransactionCategory.MaintenanceRepair,
                            Money.Of(-cfg.OutOfOrderRepairCost, currency),
                            $"Out-of-order repair ({unit.UnitNumber})",
                            unit.Id.Value,
                            context.CurrentDay);
                    }
                    break;
                }
            }
        }
    }
}
