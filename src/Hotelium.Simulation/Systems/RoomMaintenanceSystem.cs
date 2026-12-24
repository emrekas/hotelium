using System.Collections.Generic;
using Hotelium.Domain.Building;
using Hotelium.Domain.Common;
using Hotelium.Domain.Events;
using Hotelium.Domain.Operations;
using Hotelium.Domain.Rooms;

namespace Hotelium.Simulation.Systems
{
    /// <summary>
    /// System 4: Accumulates room wear on occupied nights, triggers OutOfService/OutOfOrder
    /// maintenance tickets, and keeps Unit connectivity synced with FloorGrid (FR-013, FR-035, INV-06).
    /// </summary>
    public sealed class RoomMaintenanceSystem : ISimulationSystem
    {
        public string Name => "RoomMaintenance";

        public void Tick(SimulationContext context)
        {
            // Keep navigation cache and unit connectivity synced whenever FloorGrid topology changes.
            var world = context.World;
            if (context.Navigation.CachedTopologyVersion != world.FloorGrid.TopologyVersion)
            {
                context.Navigation.EnsureCacheValid(world.FloorGrid);
                SyncUnitConnectivity(context);
            }

            if (!context.NightAuditTriggeredThisTick)
            {
                return;
            }

            BalanceConfig cfg = context.Config;
            float wearMult = cfg.GetDifficultyPreset(world.Hotel.Difficulty).WearAndIncidentMultiplier;
            if (wearMult <= 0f) wearMult = 1.0f;
            for (int i = 0; i < world.SortedUnits.Count; i++)
            {
                Unit unit = world.SortedUnits[i];
                if (!unit.IsOccupied || unit.Maintenance == MaintenanceState.OutOfInventory)
                {
                    continue;
                }

                float variance = 0.85f + (0.30f * (float)context.Random.Maintenance.NextDouble());
                float newWear = unit.AddWear(cfg.WearPerOccupiedNight * variance * wearMult);

                if (newWear >= cfg.OutOfOrderWearThreshold && unit.Maintenance != MaintenanceState.OutOfOrder)
                {
                    MaintenanceState oldState = unit.Maintenance;
                    unit.SetMaintenance(MaintenanceState.OutOfOrder);
                    context.Emit(new RoomMaintenanceChangedEvent(context.CurrentGameMinute, unit.Id, oldState, MaintenanceState.OutOfOrder));

                    CancelPendingTaskForUnit(world, unit.Id, OperationalTaskType.MinorRepair);
                    if (!world.HasActiveTask(OperationalTaskType.OutOfOrderRepair, unitId: unit.Id))
                    {
                        var repairTask = new OperationalTask(
                            context.NextTaskId(),
                            OperationalTaskType.OutOfOrderRepair,
                            EmployeeRole.MaintenanceTechnician,
                            priority: 80,
                            baseDurationMinutes: cfg.BaseOutOfOrderRepairMinutes,
                            createdAtGameMinute: context.CurrentGameMinute,
                            targetPlacedRoomId: unit.PlacedRoomId,
                            targetUnitId: unit.Id);
                        world.AddTask(repairTask);
                        context.Emit(new TaskCreatedEvent(context.CurrentGameMinute, repairTask.Id, repairTask.Type, repairTask.RequiredRole));
                    }
                }
                else if (newWear >= cfg.OutOfServiceWearThreshold && unit.Maintenance == MaintenanceState.None)
                {
                    unit.SetMaintenance(MaintenanceState.OutOfService);
                    context.Emit(new RoomMaintenanceChangedEvent(context.CurrentGameMinute, unit.Id, MaintenanceState.None, MaintenanceState.OutOfService));

                    if (!world.HasActiveTask(OperationalTaskType.MinorRepair, unitId: unit.Id) &&
                        !world.HasActiveTask(OperationalTaskType.OutOfOrderRepair, unitId: unit.Id))
                    {
                        var repairTask = new OperationalTask(
                            context.NextTaskId(),
                            OperationalTaskType.MinorRepair,
                            EmployeeRole.MaintenanceTechnician,
                            priority: 50,
                            baseDurationMinutes: cfg.BaseMinorRepairMinutes,
                            createdAtGameMinute: context.CurrentGameMinute,
                            targetPlacedRoomId: unit.PlacedRoomId,
                            targetUnitId: unit.Id);
                        world.AddTask(repairTask);
                        context.Emit(new TaskCreatedEvent(context.CurrentGameMinute, repairTask.Id, repairTask.Type, repairTask.RequiredRole));
                    }
                }
            }
        }

        public static void SyncUnitConnectivity(SimulationContext context)
        {
            var world = context.World;
            var grid = world.FloorGrid;

            for (int i = 0; i < world.SortedUnits.Count; i++)
            {
                Unit unit = world.SortedUnits[i];
                if (!unit.PlacedRoomId.HasValue)
                {
                    if (unit.IsConnected)
                    {
                        unit.SetConnected(false);
                    }
                    continue;
                }

                PlacedRoom? room = grid.GetRoomById(unit.PlacedRoomId.Value);
                bool connected = room != null && room.IsConnectedToReception;
                if (unit.IsConnected != connected)
                {
                    unit.SetConnected(connected);
                    context.Emit(new RoomConnectivityChangedEvent(context.CurrentGameMinute, unit.PlacedRoomId.Value, unit.Id, connected));
                }
            }
        }

        public static void CancelPendingTaskForUnit(State.SimulationWorld world, UnitId unitId, OperationalTaskType type)
        {
            List<OperationalTask> open = world.OpenTasks;
            for (int i = open.Count - 1; i >= 0; i--)
            {
                OperationalTask task = open[i];
                if (task.TargetUnitId == unitId && task.Type == type && task.Status == OperationalTaskStatus.Pending)
                {
                    task.Cancel();
                    open.RemoveAt(i);
                }
            }
        }
    }
}
