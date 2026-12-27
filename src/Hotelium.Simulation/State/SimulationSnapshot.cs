using System;
using System.Collections.Generic;
using Hotelium.Domain.Building;
using Hotelium.Domain.Common;
using Hotelium.Domain.Economy;
using Hotelium.Domain.Guests;
using Hotelium.Domain.Market;
using Hotelium.Domain.Operations;
using Hotelium.Domain.Properties;
using Hotelium.Domain.Research;
using Hotelium.Domain.Reservations;
using Hotelium.Domain.Rooms;
using Hotelium.Domain.World;
using Hotelium.Simulation.Clock;
using Hotelium.Simulation.Randomness;
using Hotelium.Simulation.Scheduling;

namespace Hotelium.Simulation.State
{
    /// <summary>
    /// Exact 64-bit PCG32 state encoded as invariant unsigned decimal strings (matches RngStreamSaveData).
    /// </summary>
    public sealed class RngStreamSnapshot
    {
        public string State { get; set; } = "0";
        public string Increment { get; set; } = "1";

        public RngStreamSnapshot() { }

        public RngStreamSnapshot(RngStreamState state)
        {
            State = state.StateDecimalString;
            Increment = state.IncrementDecimalString;
        }

        public RngStreamState ToStreamState() => RngStreamState.FromDecimalStrings(State, Increment);
    }

    /// <summary>
    /// Serialized scheduled event snapshot (matches ScheduledEventSaveData).
    /// </summary>
    public sealed class ScheduledEventSnapshot
    {
        public long ExecuteAtGameMinute { get; set; }
        public long SequenceId { get; set; }
        public string EventType { get; set; } = string.Empty;
        public Guid? ReferenceId { get; set; }
        public int? IntPayload { get; set; }
        public string? StringPayload { get; set; }

        public ScheduledEventSnapshot() { }

        public ScheduledEventSnapshot(ScheduledEvent ev)
        {
            ExecuteAtGameMinute = ev.ExecuteAtGameMinute;
            SequenceId = ev.SequenceId;
            EventType = ev.EventType;
            ReferenceId = ev.ReferenceId;
            IntPayload = ev.IntPayload;
            StringPayload = ev.StringPayload;
        }

        public ScheduledEvent ToScheduledEvent()
            => new ScheduledEvent(ExecuteAtGameMinute, SequenceId, EventType, ReferenceId, IntPayload, StringPayload);
    }

    /// <summary>
    /// Simulation-owned runtime metadata snapshot (mirrors Application.Abstractions.SimulationSaveData field-for-field).
    /// </summary>
    public sealed class SimulationSaveSnapshot
    {
        public long TotalGameMinutes { get; set; }
        public string Speed { get; set; } = nameof(SimulationSpeed.Normal1x);
        public long NextEventSequenceId { get; set; } = 1;
        public Dictionary<string, RngStreamSnapshot> RngStreams { get; set; } = new Dictionary<string, RngStreamSnapshot>(StringComparer.Ordinal);
        public List<ScheduledEventSnapshot> ScheduledEvents { get; set; } = new List<ScheduledEventSnapshot>();
        public StaffPolicySettings StaffPolicy { get; set; } = new StaffPolicySettings();
        public float OtaSharePercent { get; set; } = 50f;
        public int PrestigePoints { get; set; }
        public long NextCriticSpawnDay { get; set; } = 7;
        public long NextIncidentSpawnMinute { get; set; } = 2160;
        public int CheckInsToday { get; set; }
        public int CheckOutsToday { get; set; }
        public int CriticVisitsToday { get; set; }
        public int IncidentsResolvedToday { get; set; }
        public int IncidentsEscalatedToday { get; set; }
        public float SatisfactionSumToday { get; set; }
        public int SatisfactionCountToday { get; set; }
        public Dictionary<string, int> PositiveDriverCountsToday { get; set; } = new Dictionary<string, int>(StringComparer.Ordinal);
        public Dictionary<string, int> NegativeDriverCountsToday { get; set; } = new Dictionary<string, int>(StringComparer.Ordinal);
    }

    /// <summary>
    /// Complete immutable snapshot envelope bridging SimulationEngine and Persistence/Application layers.
    /// </summary>
    public sealed class SimulationWorldSnapshot
    {
        public Hotel Hotel { get; set; }
        public FloorGrid FloorGrid { get; set; }
        public List<RoomType> RoomTypes { get; set; }
        public List<Unit> Units { get; set; }
        public List<Guest> Guests { get; set; }
        public List<Reservation> Reservations { get; set; }
        public List<Stay> Stays { get; set; }
        public List<Employee> Employees { get; set; }
        public List<EmployeeCandidate> CandidatePool { get; set; }
        public List<OperationalTask> Tasks { get; set; }
        public Ledger Ledger { get; set; }
        public List<Loan> Loans { get; set; }
        public MarketingState Marketing { get; set; }
        public ReputationState Reputation { get; set; }
        public List<MarketEvent> MarketEvents { get; set; }
        public SimulationSaveSnapshot Simulation { get; set; }
        public List<GuestAgentSnapshot> GuestAgents { get; set; }
        public List<HotelIncident> Incidents { get; set; }
        public List<NightReportRecord> NightReports { get; set; }
        public List<RoomBlueprint> RoomTemplates { get; set; }
        public List<RivalHotelState> Rivals { get; set; }
        public MacroEconomyState MacroEconomy { get; set; }
        public ComplianceState Compliance { get; set; }
        public MentorMissionState MentorMissions { get; set; }
        public ResearchState Research { get; set; }
        public EmpireState Empire { get; set; }
        public ExecutiveDecisionState Decisions { get; set; }

        public SimulationWorldSnapshot(
            Hotel hotel,
            FloorGrid floorGrid,
            List<RoomType> roomTypes,
            List<Unit> units,
            List<Guest> guests,
            List<Reservation> reservations,
            List<Stay> stays,
            List<Employee> employees,
            List<EmployeeCandidate> candidatePool,
            List<OperationalTask> tasks,
            Ledger ledger,
            List<Loan> loans,
            MarketingState marketing,
            ReputationState reputation,
            List<MarketEvent> marketEvents,
            SimulationSaveSnapshot simulation,
            List<GuestAgentSnapshot>? guestAgents = null,
            List<HotelIncident>? incidents = null,
            List<NightReportRecord>? nightReports = null,
            List<RoomBlueprint>? roomTemplates = null,
            List<RivalHotelState>? rivals = null,
            MacroEconomyState? macroEconomy = null,
            ComplianceState? compliance = null,
            MentorMissionState? mentorMissions = null,
            ResearchState? research = null,
            EmpireState? empire = null,
            ExecutiveDecisionState? decisions = null)
        {
            Hotel = hotel;
            FloorGrid = floorGrid;
            RoomTypes = roomTypes;
            Units = units;
            Guests = guests;
            Reservations = reservations;
            Stays = stays;
            Employees = employees;
            CandidatePool = candidatePool;
            Tasks = tasks;
            Ledger = ledger;
            Loans = loans;
            Marketing = marketing;
            Reputation = reputation;
            MarketEvents = marketEvents;
            Simulation = simulation;
            GuestAgents = guestAgents ?? new List<GuestAgentSnapshot>();
            Incidents = incidents ?? new List<HotelIncident>();
            NightReports = nightReports ?? new List<NightReportRecord>();
            RoomTemplates = roomTemplates ?? new List<RoomBlueprint>();
            Rivals = rivals ?? new List<RivalHotelState>();
            MacroEconomy = macroEconomy ?? new MacroEconomyState();
            Compliance = compliance ?? new ComplianceState();
            MentorMissions = mentorMissions ?? new MentorMissionState();
            Research = research ?? new ResearchState();
            Empire = empire ?? new EmpireState();
            Decisions = decisions ?? new ExecutiveDecisionState();
        }
    }

    public sealed class GuestAgentSnapshot
    {
        public Guid ReservationId { get; set; }
        public Guid GuestId { get; set; }
        public string DisplayName { get; set; } = string.Empty;
        public GuestSegment Segment { get; set; }
        public int PartySize { get; set; }
        public Guid? AssignedPlacedRoomId { get; set; }
        public Guid? AssignedUnitId { get; set; }
        public string AssignedUnitNumber { get; set; } = string.Empty;
        public GuestVisualState VisualState { get; set; }
        public int CurrentTileX { get; set; }
        public int CurrentTileY { get; set; }
        public int TargetTileX { get; set; }
        public int TargetTileY { get; set; }
        public float MoveProgress { get; set; }
        public float MoodScore { get; set; }
        public int StayNights { get; set; }
        public decimal NightlyRate { get; set; }
        public int StateTimerMinutes { get; set; }
        public int WanderCooldownMinutes { get; set; }
    }
}
