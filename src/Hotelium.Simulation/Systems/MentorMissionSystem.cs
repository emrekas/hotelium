using System;
using Hotelium.Domain.Common;
using Hotelium.Domain.Events;
using Hotelium.Domain.Operations;
using Hotelium.Simulation.State;

namespace Hotelium.Simulation.Systems
{
    /// <summary>
    /// Evaluates the active Bronze/Silver/Gold Mentor Mission without mutating cash or prestige automatically.
    /// Rewards are granted exclusively via explicit player claim (SimulationEngine.ClaimMentorMissionReward)
    /// so existing economy and determinism tests remain unperturbed.
    /// </summary>
    public sealed class MentorMissionSystem : ISimulationSystem
    {
        public string Name => "MentorMission";

        public void Tick(SimulationContext context)
        {
            EvaluateActiveMission(context);
        }

        public static int EvaluateMetricValue(SimulationWorld world, MentorMissionMetric metric)
        {
            if (world is null) return 0;

            switch (metric)
            {
                case MentorMissionMetric.ConnectedGuestRooms:
                {
                    int count = 0;
                    var rooms = world.FloorGrid.Rooms;
                    for (int i = 0; i < rooms.Count; i++)
                    {
                        if (rooms[i].Category == RoomCategory.GuestRoom && rooms[i].IsConnectedToReception)
                        {
                            count++;
                        }
                    }
                    return count;
                }

                case MentorMissionMetric.InstalledFurnitureCount:
                {
                    int count = 0;
                    var rooms = world.FloorGrid.Rooms;
                    for (int i = 0; i < rooms.Count; i++)
                    {
                        count += rooms[i].InstalledFurnitureKeys.Count;
                    }
                    return count;
                }

                case MentorMissionMetric.HiredEmployees:
                {
                    int count = 0;
                    var emps = world.Employees;
                    for (int i = 0; i < emps.Count; i++)
                    {
                        if (emps[i].State != EmployeeState.Resigned)
                        {
                            count++;
                        }
                    }
                    return count;
                }

                case MentorMissionMetric.CompletedCheckIns:
                    return world.MentorMissions.TotalCheckIns;

                case MentorMissionMetric.CompletedCheckOuts:
                    return world.MentorMissions.TotalCheckOuts;

                case MentorMissionMetric.HousekeepingRoomsBuilt:
                {
                    int count = 0;
                    var rooms = world.FloorGrid.Rooms;
                    for (int i = 0; i < rooms.Count; i++)
                    {
                        if (rooms[i].Category == RoomCategory.HousekeepingRoom && rooms[i].IsConnectedToReception)
                        {
                            count++;
                        }
                    }
                    return count;
                }

                case MentorMissionMetric.StaffRoomsBuilt:
                {
                    int count = 0;
                    var rooms = world.FloorGrid.Rooms;
                    for (int i = 0; i < rooms.Count; i++)
                    {
                        if (rooms[i].Category == RoomCategory.StaffRoom && rooms[i].IsConnectedToReception)
                        {
                            count++;
                        }
                    }
                    return count;
                }

                case MentorMissionMetric.ReputationReached:
                    return (int)Math.Floor(world.Reputation.Score);

                case MentorMissionMetric.CashReached:
                    return (int)Math.Floor(world.Ledger.CurrentBalance.Amount);

                case MentorMissionMetric.IncidentsResolved:
                    return world.MentorMissions.TotalIncidentsResolved;

                default:
                    return 0;
            }
        }

        public static bool EvaluateActiveMission(SimulationContext context)
        {
            if (context is null) return false;
            var world = context.World;
            MentorMissionDefinition? active = world.MentorMissions.GetActiveMission();
            if (active == null || world.MentorMissions.IsCompleted(active.Id))
            {
                return false;
            }

            int current = EvaluateMetricValue(world, active.Metric);
            if (current >= active.TargetValue)
            {
                if (world.MentorMissions.MarkCompleted(active.Id))
                {
                    context.Emit(new MentorMissionCompletedEvent(
                        context.CurrentGameMinute,
                        active.Id,
                        active.Title,
                        active.CashReward,
                        active.PrestigeReward));
                    return true;
                }
            }

            return false;
        }
    }
}
