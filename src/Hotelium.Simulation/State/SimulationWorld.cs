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

namespace Hotelium.Simulation.State
{
    /// <summary>
    /// Holds live hotel domain aggregates plus deterministic sorted/active lookup indices
    /// so per-tick simulation loops run without LINQ or full-history scans (NFR-003).
    /// </summary>
    public sealed class SimulationWorld
    {
        public Hotel Hotel { get; private set; }
        public FloorGrid FloorGrid { get; private set; }
        public Ledger Ledger { get; }
        public MarketingState Marketing { get; }
        public ReputationState Reputation { get; }

        public List<RoomType> RoomTypes { get; } = new List<RoomType>();
        public List<Unit> Units { get; } = new List<Unit>();
        public List<Guest> Guests { get; } = new List<Guest>();
        public List<Reservation> Reservations { get; } = new List<Reservation>();
        public List<Stay> Stays { get; } = new List<Stay>();
        public List<Employee> Employees { get; } = new List<Employee>();
        public List<EmployeeCandidate> CandidatePool { get; } = new List<EmployeeCandidate>();
        public List<OperationalTask> Tasks { get; } = new List<OperationalTask>();
        public List<Loan> Loans { get; } = new List<Loan>();
        public List<MarketEvent> MarketEvents { get; } = new List<MarketEvent>();
        public List<GuestAgent> GuestAgents { get; } = new List<GuestAgent>();
        public List<HotelIncident> Incidents { get; } = new List<HotelIncident>();
        public List<NightReportRecord> NightReports { get; } = new List<NightReportRecord>();
        public List<RoomBlueprint> RoomTemplates { get; } = new List<RoomBlueprint>();
        public List<RivalHotelState> Rivals { get; } = new List<RivalHotelState>();
        public MacroEconomyState MacroEconomy { get; private set; } = new MacroEconomyState();
        public ComplianceState Compliance { get; private set; } = new ComplianceState();
        public MentorMissionState MentorMissions { get; private set; } = new MentorMissionState();
        public ResearchState Research { get; private set; } = new ResearchState();
        public EmpireState Empire { get; private set; } = new EmpireState();
        public ExecutiveDecisionState Decisions { get; private set; } = new ExecutiveDecisionState();

        // Wave G+H policy, dual-currency, channel mix, scheduler state
        public StaffPolicySettings StaffPolicy { get; private set; } = new StaffPolicySettings();
        public float OtaSharePercent { get; private set; } = 50f;
        public int PrestigePoints { get; private set; }
        public long NextCriticSpawnDay { get; set; } = 7;
        public long NextIncidentSpawnMinute { get; set; } = 2160;

        // Per-day Night Report accumulators (reset after each Night Audit)
        public int CheckInsToday { get; set; }
        public int CheckOutsToday { get; set; }
        public int CriticVisitsToday { get; set; }
        public int IncidentsResolvedToday { get; set; }
        public int IncidentsEscalatedToday { get; set; }
        public float SatisfactionSumToday { get; set; }
        public int SatisfactionCountToday { get; set; }
        public Dictionary<string, int> PositiveDriverCountsToday { get; } = new Dictionary<string, int>(StringComparer.Ordinal);
        public Dictionary<string, int> NegativeDriverCountsToday { get; } = new Dictionary<string, int>(StringComparer.Ordinal);

        // Deterministic fast indices (rebuilt on load and maintained incrementally)
        public List<RoomType> SortedRoomTypes { get; } = new List<RoomType>();
        public List<Unit> SortedUnits { get; } = new List<Unit>();
        public List<Employee> SortedEmployees { get; } = new List<Employee>();
        public List<Loan> SortedLoans { get; } = new List<Loan>();
        public List<Reservation> ActiveReservations { get; } = new List<Reservation>();
        public List<OperationalTask> OpenTasks { get; } = new List<OperationalTask>();

        private readonly Dictionary<RoomTypeId, RoomType> _roomTypesById = new Dictionary<RoomTypeId, RoomType>();
        private readonly Dictionary<UnitId, Unit> _unitsById = new Dictionary<UnitId, Unit>();
        private readonly Dictionary<GuestId, Guest> _guestsById = new Dictionary<GuestId, Guest>();
        private readonly Dictionary<ReservationId, Reservation> _reservationsById = new Dictionary<ReservationId, Reservation>();
        private readonly Dictionary<StayId, Stay> _staysById = new Dictionary<StayId, Stay>();
        private readonly Dictionary<ReservationId, Stay> _staysByReservationId = new Dictionary<ReservationId, Stay>();
        private readonly Dictionary<EmployeeId, Employee> _employeesById = new Dictionary<EmployeeId, Employee>();
        private readonly Dictionary<TaskId, OperationalTask> _tasksById = new Dictionary<TaskId, OperationalTask>();
        private readonly Dictionary<LoanId, Loan> _loansById = new Dictionary<LoanId, Loan>();
        private readonly Dictionary<ReservationId, GuestAgent> _guestAgentsByReservation = new Dictionary<ReservationId, GuestAgent>();

        public SimulationWorld(
            Hotel hotel,
            FloorGrid floorGrid,
            Ledger ledger,
            MarketingState marketing,
            ReputationState reputation)
        {
            Hotel = hotel ?? throw new ArgumentNullException(nameof(hotel));
            FloorGrid = floorGrid ?? throw new ArgumentNullException(nameof(floorGrid));
            Ledger = ledger ?? throw new ArgumentNullException(nameof(ledger));
            Marketing = marketing ?? throw new ArgumentNullException(nameof(marketing));
            Reputation = reputation ?? throw new ArgumentNullException(nameof(reputation));
        }

        public RoomType? GetRoomType(RoomTypeId id) => _roomTypesById.TryGetValue(id, out RoomType? v) ? v : null;
        public Unit? GetUnit(UnitId id) => _unitsById.TryGetValue(id, out Unit? v) ? v : null;
        public Guest? GetGuest(GuestId id) => _guestsById.TryGetValue(id, out Guest? v) ? v : null;
        public Reservation? GetReservation(ReservationId id) => _reservationsById.TryGetValue(id, out Reservation? v) ? v : null;
        public Stay? GetStay(StayId id) => _staysById.TryGetValue(id, out Stay? v) ? v : null;
        public Stay? GetStayByReservation(ReservationId id) => _staysByReservationId.TryGetValue(id, out Stay? v) ? v : null;
        public Employee? GetEmployee(EmployeeId id) => _employeesById.TryGetValue(id, out Employee? v) ? v : null;
        public OperationalTask? GetTask(TaskId id) => _tasksById.TryGetValue(id, out OperationalTask? v) ? v : null;
        public Loan? GetLoan(LoanId id) => _loansById.TryGetValue(id, out Loan? v) ? v : null;
        public GuestAgent? GetGuestAgentByReservation(ReservationId id) => _guestAgentsByReservation.TryGetValue(id, out GuestAgent? v) ? v : null;

        public void SetStaffPolicy(StaffPolicySettings policy)
        {
            if (policy is null) throw new ArgumentNullException(nameof(policy));
            StaffPolicySettings copy = policy.Clone();
            copy.Normalize();
            StaffPolicy = copy;
        }

        public void SetOtaSharePercent(float otaSharePercent)
        {
            if (otaSharePercent < 0f) otaSharePercent = 0f;
            if (otaSharePercent > 100f) otaSharePercent = 100f;
            OtaSharePercent = otaSharePercent;
        }

        public void AddPrestigePoints(int points)
        {
            if (points == 0) return;
            int updated = PrestigePoints + points;
            PrestigePoints = updated < 0 ? 0 : updated;
        }

        public void SetPrestigePoints(int points)
        {
            PrestigePoints = points < 0 ? 0 : points;
        }

        public HotelIncident? GetIncident(Guid incidentId)
        {
            for (int i = 0; i < Incidents.Count; i++)
            {
                if (Incidents[i].Id == incidentId) return Incidents[i];
            }

            return null;
        }

        public int CountActiveIncidents()
        {
            int count = 0;
            for (int i = 0; i < Incidents.Count; i++)
            {
                if (Incidents[i].Status == IncidentStatus.Active) count++;
            }

            return count;
        }

        public void RecordNightReport(NightReportRecord report, int maxHistory = 30)
        {
            if (report is null) throw new ArgumentNullException(nameof(report));
            NightReports.Add(report);
            while (NightReports.Count > maxHistory)
            {
                NightReports.RemoveAt(0);
            }
        }

        public void RecordDriverCount(Dictionary<string, int> counts, string driver)
        {
            if (string.IsNullOrWhiteSpace(driver)) return;
            counts[driver] = counts.TryGetValue(driver, out int c) ? c + 1 : 1;
        }

        public void ResetDailyReportCounters()
        {
            CheckInsToday = 0;
            CheckOutsToday = 0;
            CriticVisitsToday = 0;
            IncidentsResolvedToday = 0;
            IncidentsEscalatedToday = 0;
            SatisfactionSumToday = 0f;
            SatisfactionCountToday = 0;
            PositiveDriverCountsToday.Clear();
            NegativeDriverCountsToday.Clear();
        }

        public RoomBlueprint? GetRoomTemplate(Guid templateId)
        {
            for (int i = 0; i < RoomTemplates.Count; i++)
            {
                if (RoomTemplates[i].Id == templateId) return RoomTemplates[i];
            }

            return null;
        }

        public RivalHotelState? GetRival(string rivalId)
        {
            if (string.IsNullOrWhiteSpace(rivalId)) return null;
            for (int i = 0; i < Rivals.Count; i++)
            {
                if (string.Equals(Rivals[i].Id, rivalId, StringComparison.Ordinal))
                {
                    return Rivals[i];
                }
            }

            return null;
        }

        public void SetMacroEconomy(MacroEconomyState macro)
        {
            MacroEconomy = macro ?? new MacroEconomyState();
        }

        public void SetCompliance(ComplianceState compliance)
        {
            Compliance = compliance ?? new ComplianceState();
        }

        public void SetMentorMissions(MentorMissionState state)
        {
            MentorMissions = state ?? new MentorMissionState();
        }

        public void SetResearch(ResearchState state)
        {
            Research = state ?? new ResearchState();
        }

        public void SetEmpire(EmpireState state)
        {
            Empire = state ?? new EmpireState();
        }

        public void SetDecisions(ExecutiveDecisionState state)
        {
            Decisions = state ?? new ExecutiveDecisionState();
        }

        public void ReplaceActiveProperty(
            Hotel newHotel,
            FloorGrid newGrid,
            IEnumerable<RoomType> newRoomTypes,
            IEnumerable<Unit> newUnits,
            IEnumerable<Employee> newEmployees,
            IEnumerable<RivalHotelState> newRivals,
            IEnumerable<Guest>? newGuests = null,
            IEnumerable<Reservation>? newReservations = null,
            IEnumerable<Stay>? newStays = null,
            IEnumerable<OperationalTask>? newTasks = null,
            IEnumerable<GuestAgent>? newGuestAgents = null,
            IEnumerable<HotelIncident>? newIncidents = null)
        {
            Hotel = newHotel ?? throw new ArgumentNullException(nameof(newHotel));
            FloorGrid = newGrid ?? throw new ArgumentNullException(nameof(newGrid));

            RoomTypes.Clear();
            if (newRoomTypes != null) RoomTypes.AddRange(newRoomTypes);

            Units.Clear();
            if (newUnits != null) Units.AddRange(newUnits);

            Employees.Clear();
            if (newEmployees != null) Employees.AddRange(newEmployees);

            Rivals.Clear();
            if (newRivals != null) Rivals.AddRange(newRivals);

            Guests.Clear();
            if (newGuests != null) Guests.AddRange(newGuests);

            Reservations.Clear();
            if (newReservations != null) Reservations.AddRange(newReservations);

            Stays.Clear();
            if (newStays != null) Stays.AddRange(newStays);

            Tasks.Clear();
            if (newTasks != null) Tasks.AddRange(newTasks);

            GuestAgents.Clear();
            _guestAgentsByReservation.Clear();
            if (newGuestAgents != null)
            {
                foreach (GuestAgent ga in newGuestAgents)
                {
                    AddGuestAgent(ga);
                }
            }

            Incidents.Clear();
            if (newIncidents != null) Incidents.AddRange(newIncidents);

            RebuildIndices();
        }

        public int CountLoansOriginatedSince(int minDayIndex)
        {
            int count = 0;
            for (int i = 0; i < SortedLoans.Count; i++)
            {
                if (SortedLoans[i].OriginatedOnDay.DayIndex >= minDayIndex)
                {
                    count++;
                }
            }

            return count;
        }

        public bool RemoveRoomTemplate(Guid templateId)
        {
            for (int i = RoomTemplates.Count - 1; i >= 0; i--)
            {
                if (RoomTemplates[i].Id == templateId)
                {
                    RoomTemplates.RemoveAt(i);
                    return true;
                }
            }

            return false;
        }

        public void AddGuestAgent(GuestAgent agent)
        {
            if (agent is null) throw new ArgumentNullException(nameof(agent));
            if (_guestAgentsByReservation.ContainsKey(agent.ReservationId))
            {
                return;
            }

            GuestAgents.Add(agent);
            _guestAgentsByReservation[agent.ReservationId] = agent;
        }

        public void RemoveGuestAgentAt(int index)
        {
            GuestAgent agent = GuestAgents[index];
            _guestAgentsByReservation.Remove(agent.ReservationId);
            GuestAgents.RemoveAt(index);
        }

        public void ClearGuestAgents()
        {
            GuestAgents.Clear();
            _guestAgentsByReservation.Clear();
        }

        public void AddRoomType(RoomType roomType)
        {
            if (roomType is null) throw new ArgumentNullException(nameof(roomType));
            RoomTypes.Add(roomType);
            _roomTypesById[roomType.Id] = roomType;
            SortedRoomTypes.Add(roomType);
            SortedRoomTypes.Sort((a, b) => a.Id.CompareTo(b.Id));
        }

        public void AddUnit(Unit unit)
        {
            if (unit is null) throw new ArgumentNullException(nameof(unit));
            Units.Add(unit);
            _unitsById[unit.Id] = unit;
            SortedUnits.Add(unit);
            SortedUnits.Sort((a, b) => a.Id.CompareTo(b.Id));
        }

        public void AddGuest(Guest guest)
        {
            if (guest is null) throw new ArgumentNullException(nameof(guest));
            Guests.Add(guest);
            _guestsById[guest.Id] = guest;
        }

        public void AddReservation(Reservation reservation)
        {
            if (reservation is null) throw new ArgumentNullException(nameof(reservation));
            Reservations.Add(reservation);
            _reservationsById[reservation.Id] = reservation;
            if (reservation.IsActive)
            {
                ActiveReservations.Add(reservation);
                ActiveReservations.Sort((a, b) => a.Id.CompareTo(b.Id));
            }
        }

        public void RemoveFromActiveReservations(ReservationId reservationId)
        {
            for (int i = ActiveReservations.Count - 1; i >= 0; i--)
            {
                if (ActiveReservations[i].Id == reservationId)
                {
                    ActiveReservations.RemoveAt(i);
                }
            }
        }

        public void AddStay(Stay stay)
        {
            if (stay is null) throw new ArgumentNullException(nameof(stay));
            Stays.Add(stay);
            _staysById[stay.Id] = stay;
            _staysByReservationId[stay.ReservationId] = stay;
        }

        public void AddEmployee(Employee employee)
        {
            if (employee is null) throw new ArgumentNullException(nameof(employee));
            Employees.Add(employee);
            _employeesById[employee.Id] = employee;
            SortedEmployees.Add(employee);
            SortedEmployees.Sort((a, b) => a.Id.CompareTo(b.Id));
        }

        public bool RemoveEmployee(EmployeeId employeeId)
        {
            if (!_employeesById.Remove(employeeId))
            {
                return false;
            }

            for (int i = Employees.Count - 1; i >= 0; i--)
            {
                if (Employees[i].Id == employeeId) Employees.RemoveAt(i);
            }

            for (int i = SortedEmployees.Count - 1; i >= 0; i--)
            {
                if (SortedEmployees[i].Id == employeeId) SortedEmployees.RemoveAt(i);
            }

            return true;
        }

        public void AddTask(OperationalTask task)
        {
            if (task is null) throw new ArgumentNullException(nameof(task));
            Tasks.Add(task);
            _tasksById[task.Id] = task;
            if (task.Status != OperationalTaskStatus.Completed && task.Status != OperationalTaskStatus.Cancelled)
            {
                OpenTasks.Add(task);
            }
        }

        public void RemoveFromOpenTasks(TaskId taskId)
        {
            for (int i = OpenTasks.Count - 1; i >= 0; i--)
            {
                if (OpenTasks[i].Id == taskId)
                {
                    OpenTasks.RemoveAt(i);
                }
            }
        }

        public void AddLoan(Loan loan)
        {
            if (loan is null) throw new ArgumentNullException(nameof(loan));
            Loans.Add(loan);
            _loansById[loan.Id] = loan;
            SortedLoans.Add(loan);
            SortedLoans.Sort((a, b) => a.Id.CompareTo(b.Id));
        }

        public void RebuildIndices()
        {
            _roomTypesById.Clear();
            SortedRoomTypes.Clear();
            for (int i = 0; i < RoomTypes.Count; i++)
            {
                RoomType rt = RoomTypes[i];
                _roomTypesById[rt.Id] = rt;
                SortedRoomTypes.Add(rt);
            }
            SortedRoomTypes.Sort((a, b) => a.Id.CompareTo(b.Id));

            _unitsById.Clear();
            SortedUnits.Clear();
            for (int i = 0; i < Units.Count; i++)
            {
                Unit u = Units[i];
                _unitsById[u.Id] = u;
                SortedUnits.Add(u);
            }
            SortedUnits.Sort((a, b) => a.Id.CompareTo(b.Id));

            _guestsById.Clear();
            for (int i = 0; i < Guests.Count; i++)
            {
                _guestsById[Guests[i].Id] = Guests[i];
            }

            _reservationsById.Clear();
            ActiveReservations.Clear();
            for (int i = 0; i < Reservations.Count; i++)
            {
                Reservation r = Reservations[i];
                _reservationsById[r.Id] = r;
                if (r.IsActive)
                {
                    ActiveReservations.Add(r);
                }
            }
            ActiveReservations.Sort((a, b) => a.Id.CompareTo(b.Id));

            _staysById.Clear();
            _staysByReservationId.Clear();
            for (int i = 0; i < Stays.Count; i++)
            {
                Stay s = Stays[i];
                _staysById[s.Id] = s;
                _staysByReservationId[s.ReservationId] = s;
            }

            _employeesById.Clear();
            SortedEmployees.Clear();
            for (int i = 0; i < Employees.Count; i++)
            {
                Employee e = Employees[i];
                _employeesById[e.Id] = e;
                SortedEmployees.Add(e);
            }
            SortedEmployees.Sort((a, b) => a.Id.CompareTo(b.Id));

            _tasksById.Clear();
            OpenTasks.Clear();
            for (int i = 0; i < Tasks.Count; i++)
            {
                OperationalTask t = Tasks[i];
                _tasksById[t.Id] = t;
                if (t.Status != OperationalTaskStatus.Completed && t.Status != OperationalTaskStatus.Cancelled)
                {
                    OpenTasks.Add(t);
                }
            }

            _loansById.Clear();
            SortedLoans.Clear();
            for (int i = 0; i < Loans.Count; i++)
            {
                Loan l = Loans[i];
                _loansById[l.Id] = l;
                SortedLoans.Add(l);
            }
            SortedLoans.Sort((a, b) => a.Id.CompareTo(b.Id));

            _guestAgentsByReservation.Clear();
            for (int i = 0; i < GuestAgents.Count; i++)
            {
                GuestAgent ga = GuestAgents[i];
                _guestAgentsByReservation[ga.ReservationId] = ga;
            }
        }

        public int CountBookableUnits()
        {
            int count = 0;
            for (int i = 0; i < SortedUnits.Count; i++)
            {
                if (SortedUnits[i].IsBookable)
                {
                    count++;
                }
            }

            return count;
        }

        public bool HasActiveTask(OperationalTaskType type, ReservationId? reservationId = null, UnitId? unitId = null)
        {
            for (int i = 0; i < OpenTasks.Count; i++)
            {
                OperationalTask task = OpenTasks[i];
                if (task.Type != type) continue;
                if (reservationId.HasValue && task.TargetReservationId != reservationId) continue;
                if (unitId.HasValue && task.TargetUnitId != unitId) continue;
                return true;
            }

            return false;
        }

        public int CountUnpaidLoans()
        {
            int count = 0;
            for (int i = 0; i < SortedLoans.Count; i++)
            {
                if (!SortedLoans[i].IsPaidOff)
                {
                    count++;
                }
            }

            return count;
        }

        public bool HasUnpaidLoanOfTier(LoanTier tier)
        {
            for (int i = 0; i < SortedLoans.Count; i++)
            {
                Loan loan = SortedLoans[i];
                if (!loan.IsPaidOff && loan.Tier == tier)
                {
                    return true;
                }
            }

            return false;
        }

        public bool HasActiveUnitConflict(UnitId unitId, GameDate checkInDate, GameDate checkOutDate, ReservationId? excludeId = null)
        {
            for (int i = 0; i < ActiveReservations.Count; i++)
            {
                Reservation r = ActiveReservations[i];
                if (excludeId.HasValue && r.Id == excludeId.Value) continue;
                if (!r.AssignedUnitId.HasValue || r.AssignedUnitId.Value != unitId) continue;
                if (r.OverlapsDateRange(checkInDate, checkOutDate))
                {
                    return true;
                }
            }

            return false;
        }
    }
}
