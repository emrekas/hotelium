using System;
using System.Collections.Generic;
using Hotelium.Domain.Common;
using Hotelium.Domain.Events;
using Hotelium.Domain.Operations;
using Hotelium.Domain.Reservations;
using Hotelium.Domain.Rooms;

namespace Hotelium.Simulation.Systems
{
    /// <summary>
    /// Spawns rare deterministic hotel incidents on occupied rooms (~every 1.5–3 days, max 2 active),
    /// escalates ignored incidents after 30 game minutes, and resolves player recovery choices
    /// including the 80% compensation service recovery paradox.
    /// </summary>
    public sealed class IncidentSystem : ISimulationSystem
    {
        public const int MaxActiveIncidents = 2;
        public const int MinSpawnIntervalMinutes = 2160; // 1.5 days
        public const int MaxSpawnIntervalMinutes = 4320; // 3.0 days

        public string Name => "IncidentSystem";

        public void Tick(SimulationContext context)
        {
            var world = context.World;
            long now = context.CurrentGameMinute;

            // 1. Escalate active incidents whose 30-minute deadline expired.
            for (int i = 0; i < world.Incidents.Count; i++)
            {
                HotelIncident inc = world.Incidents[i];
                if (inc.Status != IncidentStatus.Active || now < inc.EscalationDeadlineGameMinute)
                {
                    continue;
                }

                inc.Escalate();
                world.IncidentsEscalatedToday++;

                if (inc.TargetReservationId.HasValue)
                {
                    Reservation? res = world.GetReservation(inc.TargetReservationId.Value);
                    res?.RecordStayEvent(now, StayEventCode.IncidentIgnored, -18f, inc.Type.ToString());
                    State.GuestAgent? agent = world.GetGuestAgentByReservation(inc.TargetReservationId.Value);
                    agent?.AdjustMood(-20f);
                }

                world.Reputation.ApplyDirectDelta(-2.0f);
                world.Hotel.ActivateCrisisRecovery(context.CurrentDay.DayIndex, context.Config.Challenge.CrisisRecoveryDampingDays);
                context.Emit(new IncidentEscalatedEvent(
                    now, inc.Id, inc.Type, inc.TargetUnitId, inc.TargetReservationId, inc.Summary));
            }

            // 2. Deterministic rare spawning (capped at 2 active simultaneously).
            if (now < world.NextIncidentSpawnMinute || world.CountActiveIncidents() >= MaxActiveIncidents)
            {
                return;
            }

            // Collect eligible occupied InHouse reservations (already sorted by ReservationId).
            var eligible = new List<Reservation>(world.ActiveReservations.Count);
            for (int i = 0; i < world.ActiveReservations.Count; i++)
            {
                Reservation r = world.ActiveReservations[i];
                if (r.Status == ReservationStatus.InHouse && r.AssignedUnitId.HasValue)
                {
                    eligible.Add(r);
                }
            }

            if (eligible.Count == 0)
            {
                world.NextIncidentSpawnMinute = now + 360; // Retry in 6 hours without consuming RNG.
                return;
            }

            SpawnIncidentForReservation(context, eligible[context.Random.Event.NextInt(0, eligible.Count)]);
            float incMult = context.Config.GetDifficultyPreset(world.Hotel.Difficulty).WearAndIncidentMultiplier;
            if (incMult < 0.25f) incMult = 0.25f;
            int minWait = Math.Max(480, (int)Math.Round(MinSpawnIntervalMinutes / incMult));
            int maxWait = Math.Max(minWait + 120, (int)Math.Round(MaxSpawnIntervalMinutes / incMult));
            world.NextIncidentSpawnMinute = now + context.Random.Event.NextInt(minWait, maxWait + 1);
        }

        public static HotelIncident SpawnIncidentForReservation(
            SimulationContext context,
            Reservation res,
            IncidentType? explicitType = null,
            int? explicitSeverity = null)
        {
            var world = context.World;
            long now = context.CurrentGameMinute;

            IncidentType type;
            if (explicitType.HasValue)
            {
                type = explicitType.Value;
            }
            else
            {
                WeatherCondition weather = context.Config.Calendar.GetWeatherForDay(context.CurrentDay.DayIndex);
                int roll = context.Random.Event.NextInt(0, 100);
                if (weather == WeatherCondition.Stormy)
                {
                    // Stormy weather elevates PowerFlicker & PlumbingLeak frequency.
                    type = roll < 38 ? IncidentType.PowerFlicker
                         : roll < 70 ? IncidentType.PlumbingLeak
                         : roll < 86 ? IncidentType.NoiseComplaint
                         : IncidentType.Lockout;
                }
                else
                {
                    type = (IncidentType)(roll % 4);
                }
            }

            int severity = explicitSeverity.HasValue
                ? Math.Max(1, Math.Min(3, explicitSeverity.Value))
                : context.Random.Event.NextInt(1, 4);

            Unit? unit = res.AssignedUnitId.HasValue ? world.GetUnit(res.AssignedUnitId.Value) : null;
            decimal suggestedComp = decimal.Round(res.LockedNightlyRate.Amount * 0.80m, 2, MidpointRounding.AwayFromZero);
            string unitLabel = unit != null ? $"Room {unit.UnitNumber}" : "guest room";
            string summary = FormatSummary(type, unitLabel, severity);

            var incident = new HotelIncident(
                context.Random.Event.NextDeterministicGuid(),
                type,
                unit?.PlacedRoomId,
                unit?.Id,
                res.Id,
                now,
                now + HotelIncident.DefaultEscalationWindowMinutes,
                severity,
                suggestedComp,
                summary);

            world.Incidents.Add(incident);
            context.Emit(new IncidentSpawnedEvent(
                now,
                incident.Id,
                incident.Type,
                incident.TargetUnitId,
                incident.TargetReservationId,
                incident.Severity,
                incident.EscalationDeadlineGameMinute,
                incident.SuggestedCompensation,
                incident.Summary));

            return incident;
        }

        public static DomainResult ResolveIncident(
            SimulationContext context,
            Guid incidentId,
            IncidentResponse response)
        {
            var world = context.World;
            HotelIncident? inc = world.GetIncident(incidentId);
            if (inc == null)
            {
                return DomainResult.Fail("INCIDENT_NOT_FOUND", $"Incident '{incidentId}' not found.");
            }

            if (inc.Status != IncidentStatus.Active)
            {
                return DomainResult.Fail("INCIDENT_NOT_ACTIVE", $"Incident '{incidentId}' is already {inc.Status}.");
            }

            long now = context.CurrentGameMinute;
            string currency = world.Hotel.CurrencyCode;
            Reservation? res = inc.TargetReservationId.HasValue ? world.GetReservation(inc.TargetReservationId.Value) : null;
            State.GuestAgent? agent = inc.TargetReservationId.HasValue ? world.GetGuestAgentByReservation(inc.TargetReservationId.Value) : null;

            decimal costPaid = 0m;
            float satDelta = 0f;
            float repDelta = 0f;

            switch (response)
            {
                case IncidentResponse.Compensate80Pct:
                    costPaid = inc.SuggestedCompensation;
                    satDelta = 15f;
                    repDelta = 3.0f;
                    if (costPaid > 0m)
                    {
                        EconomyAndAuditSystem.PostTransaction(
                            context,
                            TransactionCategory.ServiceRecovery,
                            Money.Of(-costPaid, currency),
                            $"Service recovery (80% comp: {inc.Type})",
                            inc.Id);
                    }
                    res?.RecordStayEvent(now, StayEventCode.IncidentResolvedWell, satDelta, $"80% recovery ({inc.Type})");
                    agent?.AdjustMood(20f);
                    world.Reputation.ApplyDirectDelta(repDelta);
                    break;

                case IncidentResponse.QuickRepair:
                    costPaid = 25m * inc.Severity;
                    satDelta = 6f;
                    repDelta = 0.5f;
                    if (costPaid > 0m)
                    {
                        EconomyAndAuditSystem.PostTransaction(
                            context,
                            TransactionCategory.MaintenanceRepair,
                            Money.Of(-costPaid, currency),
                            $"Quick repair ({inc.Type})",
                            inc.Id);
                    }

                    EmployeeRole role = (inc.Type == IncidentType.Lockout || inc.Type == IncidentType.NoiseComplaint)
                        ? EmployeeRole.Receptionist
                        : EmployeeRole.MaintenanceTechnician;
                    var urgentTask = new OperationalTask(
                        context.NextTaskId(),
                        OperationalTaskType.IncidentResponse,
                        role,
                        priority: 120,
                        baseDurationMinutes: 15f,
                        createdAtGameMinute: now,
                        targetPlacedRoomId: inc.TargetPlacedRoomId,
                        targetUnitId: inc.TargetUnitId,
                        targetReservationId: inc.TargetReservationId);
                    world.AddTask(urgentTask);
                    context.Emit(new TaskCreatedEvent(now, urgentTask.Id, urgentTask.Type, urgentTask.RequiredRole));

                    res?.RecordStayEvent(now, StayEventCode.IncidentResolvedWell, satDelta, $"Quick repair ({inc.Type})");
                    agent?.AdjustMood(8f);
                    world.Reputation.ApplyDirectDelta(repDelta);
                    break;

                case IncidentResponse.ApologizeOnly:
                    costPaid = 0m;
                    satDelta = -3f;
                    repDelta = 0f;
                    res?.RecordStayEvent(now, StayEventCode.IncidentIgnored, satDelta, $"Apology only ({inc.Type})");
                    agent?.AdjustMood(-4f);
                    break;

                default:
                    return DomainResult.Fail("INVALID_RESPONSE", $"Unsupported incident response '{response}'.");
            }

            inc.Resolve(response, now);
            world.IncidentsResolvedToday++;
            world.MentorMissions.RecordIncidentResolved();
            context.Emit(new IncidentResolvedEvent(now, inc.Id, inc.Type, response, costPaid, satDelta, repDelta));
            return DomainResult.Ok();
        }

        private static string FormatSummary(IncidentType type, string roomLabel, int severity)
        {
            string sevLabel = severity >= 3 ? "Urgent" : severity == 2 ? "Moderate" : "Minor";
            switch (type)
            {
                case IncidentType.PlumbingLeak: return $"{sevLabel} plumbing leak reported in {roomLabel}.";
                case IncidentType.PowerFlicker: return $"{sevLabel} power flicker affecting {roomLabel}.";
                case IncidentType.NoiseComplaint: return $"{sevLabel} noise complaint from {roomLabel}.";
                case IncidentType.Lockout: return $"{sevLabel} keycard lockout at {roomLabel}.";
                default: return $"{sevLabel} incident in {roomLabel}.";
            }
        }
    }
}
