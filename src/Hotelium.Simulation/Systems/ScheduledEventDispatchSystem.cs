using Hotelium.Domain.Common;
using Hotelium.Simulation.Scheduling;

namespace Hotelium.Simulation.Systems
{
    /// <summary>
    /// System 1: Pops all due scheduled events in deterministic (ExecuteAtGameMinute, SequenceId) order
    /// and reschedules recurring cadence events (06-simulation-architecture.md §3, §5).
    /// </summary>
    public sealed class ScheduledEventDispatchSystem : ISimulationSystem
    {
        public string Name => "ScheduledEventDispatch";

        public void Tick(SimulationContext context)
        {
            long now = context.CurrentGameMinute;
            var scheduler = context.Scheduler;

            while (scheduler.TryPeek(out ScheduledEvent next) && next.ExecuteAtGameMinute <= now)
            {
                ScheduledEvent ev = scheduler.Dequeue();
                context.DueEvents.Add(ev);

                switch (ev.EventType)
                {
                    case ScheduledEventTypes.NightAudit:
                    {
                        int auditedDay = ev.IntPayload ?? (context.CurrentDay.DayIndex > 0 ? context.CurrentDay.DayIndex - 1 : 0);
                        context.NightAuditTriggeredThisTick = true;
                        context.NightAuditDay = new GameDate(auditedDay);

                        // Reschedule next Night Audit at next midnight (+1440 min).
                        context.Schedule(
                            ev.ExecuteAtGameMinute + GameDate.MinutesPerDay,
                            ScheduledEventTypes.NightAudit,
                            intPayload: auditedDay + 1);
                        break;
                    }

                    case ScheduledEventTypes.DailyDemandRoll:
                    {
                        int nextDayIndex = context.CurrentDay.DayIndex + 1;
                        long nextDemandMinute = ((long)nextDayIndex * GameDate.MinutesPerDay) + 360; // 06:00
                        context.Schedule(
                            nextDemandMinute,
                            ScheduledEventTypes.DailyDemandRoll,
                            intPayload: nextDayIndex);
                        break;
                    }

                    case ScheduledEventTypes.CheckOutWindowStart:
                    {
                        int checkOutStartMin = context.World.Hotel.CheckOutTime.MinuteOfDay - 240;
                        if (checkOutStartMin < 0) checkOutStartMin = 0;
                        int nextDayIndex = context.CurrentDay.DayIndex + 1;
                        long nextMinute = ((long)nextDayIndex * GameDate.MinutesPerDay) + checkOutStartMin;
                        context.Schedule(
                            nextMinute,
                            ScheduledEventTypes.CheckOutWindowStart,
                            intPayload: nextDayIndex);
                        break;
                    }

                    case ScheduledEventTypes.CandidatePoolRefresh:
                    {
                        int refreshDays = context.Config.CandidateRefreshDays > 0 ? context.Config.CandidateRefreshDays : 7;
                        context.Schedule(
                            ev.ExecuteAtGameMinute + ((long)refreshDays * GameDate.MinutesPerDay),
                            ScheduledEventTypes.CandidatePoolRefresh,
                            intPayload: context.CurrentDay.DayIndex + refreshDays);
                        break;
                    }

                    case ScheduledEventTypes.MonthlyCycle:
                    {
                        int monthIndex = ev.IntPayload ?? 1;
                        context.MonthlyCycleTriggeredThisTick = true;
                        context.MonthlyCycleIndex = monthIndex;

                        int cycleDays = context.Config.PayrollCycleDays > 0 ? context.Config.PayrollCycleDays : 30;
                        context.Schedule(
                            ev.ExecuteAtGameMinute + ((long)cycleDays * GameDate.MinutesPerDay),
                            ScheduledEventTypes.MonthlyCycle,
                            intPayload: monthIndex + 1);
                        break;
                    }
                }
            }
        }
    }
}
