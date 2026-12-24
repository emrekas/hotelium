using System;
using System.Collections.Generic;
using System.Globalization;
using Hotelium.Domain.Common;
using Hotelium.Domain.Operations;
using Hotelium.Domain.Reservations;
using Hotelium.Domain.Rooms;
using Hotelium.Simulation.Clock;
using Hotelium.Simulation.Navigation;
using Hotelium.Simulation.Randomness;
using Hotelium.Simulation.Scheduling;
using Hotelium.Simulation.State;

namespace Hotelium.Simulation.Systems
{
    public readonly struct CompletedCheckOutRecord
    {
        public readonly Reservation Reservation;
        public readonly Stay Stay;
        public readonly Unit Unit;
        public readonly Employee? Receptionist;

        public CompletedCheckOutRecord(Reservation reservation, Stay stay, Unit unit, Employee? receptionist)
        {
            Reservation = reservation;
            Stay = stay;
            Unit = unit;
            Receptionist = receptionist;
        }
    }

    /// <summary>
    /// Shared per-tick execution context passed across all 8 ordered <see cref="ISimulationSystem"/>s.
    /// Reuses scratch collections across ticks to avoid GC pressure (NFR-003).
    /// </summary>
    public sealed class SimulationContext
    {
        public SimulationWorld World { get; }
        public BalanceConfig Config { get; }
        public SimulationClock Clock { get; }
        public SimulationRandomStreams Random { get; }
        public MinHeapPriorityQueue<ScheduledEvent> Scheduler { get; }
        public GridNavigationService Navigation { get; }

        public List<ScheduledEvent> DueEvents { get; } = new List<ScheduledEvent>(16);
        public List<CompletedCheckOutRecord> PendingCheckOuts { get; } = new List<CompletedCheckOutRecord>(8);
        public List<IDomainEvent> PendingEvents { get; } = new List<IDomainEvent>(16);
        public List<IDomainEvent> TickBatchEvents { get; } = new List<IDomainEvent>(32);

        public Action<IDomainEvent>? EventSink { get; set; }

        public long CurrentGameMinute => Clock.TotalGameMinutes;
        public GameDate CurrentDay => Clock.CurrentDate;
        public GameTime CurrentTime => Clock.CurrentTime;

        public bool NightAuditTriggeredThisTick { get; set; }
        public GameDate NightAuditDay { get; set; }
        public bool MonthlyCycleTriggeredThisTick { get; set; }
        public int MonthlyCycleIndex { get; set; }

        public SimulationContext(
            SimulationWorld world,
            BalanceConfig config,
            SimulationClock clock,
            SimulationRandomStreams random,
            MinHeapPriorityQueue<ScheduledEvent> scheduler,
            GridNavigationService navigation)
        {
            World = world ?? throw new ArgumentNullException(nameof(world));
            Config = config ?? throw new ArgumentNullException(nameof(config));
            Clock = clock ?? throw new ArgumentNullException(nameof(clock));
            Random = random ?? throw new ArgumentNullException(nameof(random));
            Scheduler = scheduler ?? throw new ArgumentNullException(nameof(scheduler));
            Navigation = navigation ?? throw new ArgumentNullException(nameof(navigation));
        }

        public void BeginTick()
        {
            DueEvents.Clear();
            PendingCheckOuts.Clear();
            NightAuditTriggeredThisTick = false;
            MonthlyCycleTriggeredThisTick = false;
        }

        public void Emit(IDomainEvent domainEvent)
        {
            if (domainEvent is null) throw new ArgumentNullException(nameof(domainEvent));
            PendingEvents.Add(domainEvent);
        }

        public ScheduledEvent Schedule(
            long executeAtGameMinute,
            string eventType,
            Guid? referenceId = null,
            int? intPayload = null,
            string? stringPayload = null)
        {
            long seq = Scheduler.NextSequenceId;
            var ev = new ScheduledEvent(executeAtGameMinute, seq, eventType, referenceId, intPayload, stringPayload);
            Scheduler.EnqueueWithSequence(ev, seq);
            return ev;
        }

        public GuestId NextGuestId() => GuestId.From(Random.Guest.NextDeterministicGuid());
        public ReservationId NextReservationId() => ReservationId.From(Random.Demand.NextDeterministicGuid());
        public StayId NextStayId() => StayId.From(Random.Guest.NextDeterministicGuid());
        public TaskId NextTaskId() => TaskId.From(Random.Staff.NextDeterministicGuid());
        public TransactionId NextTransactionId() => TransactionId.From(Random.Event.NextDeterministicGuid());
        public ReviewId NextReviewId() => ReviewId.From(Random.Guest.NextDeterministicGuid());
        public EmployeeId NextEmployeeId() => EmployeeId.From(Random.Staff.NextDeterministicGuid());
        public LoanId NextLoanId() => LoanId.From(Random.Event.NextDeterministicGuid());
        public UnitId NextUnitId() => UnitId.From(Random.Event.NextDeterministicGuid());
        public PlacedRoomId NextPlacedRoomId() => PlacedRoomId.From(Random.Event.NextDeterministicGuid());
        public Guid NextCandidateId() => Random.Staff.NextDeterministicGuid();

        public static string FormatLong(long value) => value.ToString(CultureInfo.InvariantCulture);

        public static bool TryParseLong(string? text, out long value)
        {
            if (string.IsNullOrEmpty(text))
            {
                value = 0;
                return false;
            }

            return long.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out value);
        }
    }
}
