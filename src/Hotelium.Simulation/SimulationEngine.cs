using System;
using System.Collections.Generic;
using Hotelium.Domain.Building;
using Hotelium.Domain.Common;
using Hotelium.Domain.Economy;
using Hotelium.Domain.Events;
using Hotelium.Domain.Guests;
using Hotelium.Domain.Market;
using Hotelium.Domain.Operations;
using Hotelium.Domain.Properties;
using Hotelium.Domain.Research;
using Hotelium.Domain.Reservations;
using Hotelium.Domain.Rooms;
using Hotelium.Domain.World;
using Hotelium.Simulation.Clock;
using Hotelium.Simulation.Navigation;
using Hotelium.Simulation.Randomness;
using Hotelium.Simulation.Scheduling;
using Hotelium.Simulation.State;
using Hotelium.Simulation.Systems;

namespace Hotelium.Simulation
{
    /// <summary>
    /// Headless deterministic simulation engine orchestrating clock, scheduler, PCG32 streams,
    /// BFS navigation cache, 8 ordered simulation systems, command helpers, and state snapshots.
    /// </summary>
    public sealed class SimulationEngine
    {
        private readonly SimulationContext _context;
        private readonly ISimulationSystem[] _systems;
        private readonly ReputationAndProgressionSystem _reputationSystem;
        private int _expansionUnitSequence = 1;

        public SimulationWorld World => _context.World;
        public BalanceConfig Config => _context.Config;
        public SimulationClock Clock => _context.Clock;
        public SimulationRandomStreams Random => _context.Random;
        public MinHeapPriorityQueue<ScheduledEvent> Scheduler => _context.Scheduler;
        public GridNavigationService Navigation => _context.Navigation;
        public IReadOnlyList<ISimulationSystem> Systems => _systems;

        public long TotalGameMinutes => Clock.TotalGameMinutes;
        public SimulationSpeed Speed => Clock.Speed;
        public double MoveInterpolationAlpha => Clock.MoveInterpolationAlpha;

        public Action<IDomainEvent>? EventSink
        {
            get => _context.EventSink;
            set => _context.EventSink = value;
        }

        private SimulationEngine(SimulationContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
            _reputationSystem = new ReputationAndProgressionSystem();
            _systems = new ISimulationSystem[]
            {
                new ScheduledEventDispatchSystem(),
                new MarketAndDemandSystem(),
                new ReservationLifecycleSystem(),
                new RoomMaintenanceSystem(),
                new IncidentSystem(),
                new EmployeeAiAndTaskSystem(),
                new MacroAndComplianceSystem(),
                new EconomyAndAuditSystem(),
                _reputationSystem,
                new MentorMissionSystem(),
                new RivalCompetitionSystem(),
                new ResearchAndEmpireSystem(),
                new DomainEventDispatchSystem()
            };

            // Determine next expansion unit counter deterministically from existing units.
            for (int i = 0; i < context.World.Units.Count; i++)
            {
                if (context.World.Units[i].UnitNumber.StartsWith("EXP-", StringComparison.Ordinal))
                {
                    _expansionUnitSequence++;
                }
            }
        }

        public static SimulationEngine CreateNew(
            Hotel hotel,
            FloorGrid floorGrid,
            IEnumerable<RoomType> roomTypes,
            IEnumerable<Unit> units,
            BalanceConfig config,
            ulong masterSeed,
            bool seedStartingCash = true,
            long? startTotalGameMinutes = null,
            SimulationSpeed initialSpeed = SimulationSpeed.Normal1x)
        {
            if (hotel is null) throw new ArgumentNullException(nameof(hotel));
            if (floorGrid is null) throw new ArgumentNullException(nameof(floorGrid));
            if (roomTypes is null) throw new ArgumentNullException(nameof(roomTypes));
            if (units is null) throw new ArgumentNullException(nameof(units));
            if (config is null) throw new ArgumentNullException(nameof(config));

            DomainResult cfgValidation = config.Validate();
            if (!cfgValidation.IsSuccess)
            {
                throw new ArgumentException($"Invalid BalanceConfig: {cfgValidation.ErrorMessage}", nameof(config));
            }

            long startMinutes = startTotalGameMinutes ?? config.StartingMinuteOfDay;
            var clock = new SimulationClock(startMinutes, initialSpeed);
            var random = SimulationRandomStreams.FromMasterSeed(masterSeed);
            var scheduler = new MinHeapPriorityQueue<ScheduledEvent>(ScheduledEventComparer.Instance, initialSequenceId: 1);
            var navigation = new GridNavigationService();

            var ledger = new Ledger(hotel.CurrencyCode);
            var marketing = new MarketingState(MarketingTier.None);
            var reputation = new ReputationState(config.StartingReputation);
            var world = new SimulationWorld(hotel, floorGrid, ledger, marketing, reputation);

            foreach (RoomType rt in roomTypes)
            {
                world.AddRoomType(rt);
            }

            foreach (Unit u in units)
            {
                world.AddUnit(u);
            }

            var context = new SimulationContext(world, config, clock, random, scheduler, navigation);
            var engine = new SimulationEngine(context);

            // Seed starting capital (TransactionCategory has no OpeningCapital enum; LoanDraw is non-OpEx/non-CapEx/non-Revenue financing inflow).
            DifficultyPresetConfig preset = config.GetDifficultyPreset(hotel.Difficulty);
            decimal startingCash = config.ResolveStartingCash(hotel.Difficulty);
            if (seedStartingCash && startingCash > 0m)
            {
                EconomyAndAuditSystem.PostTransaction(
                    context,
                    TransactionCategory.LoanDraw,
                    Money.Of(startingCash, hotel.CurrencyCode),
                    $"Opening capital ({hotel.Difficulty})",
                    businessDay: clock.CurrentDate);
            }

            // Seed starting debt liability on Hard / Tycoon presets without adding free cash.
            if (seedStartingCash && preset.StartingDebt > 0m)
            {
                decimal debtRate = decimal.Round(0.01m * preset.LoanInterestRateMultiplier, 6, MidpointRounding.AwayFromZero);
                var startupDebt = new Loan(
                    context.NextLoanId(),
                    LoanTier.StartupDebt,
                    Money.Of(preset.StartingDebt, hotel.CurrencyCode),
                    debtRate,
                    termMonths: 30,
                    clock.CurrentDate);
                world.AddLoan(startupDebt);
            }

            // Seed starter HQ empire branch, 3 symmetric local AI rival hotels, and first municipal inspection cadence.
            world.Empire.EnsureStarterBranch(hotel.Name);
            RivalCompetitionSystem.SeedRivalsForCountry(world, world.Empire.ActiveCountryCode);
            world.Compliance.NextInspectionDayIndex = clock.DayIndex + Math.Max(1, config.Challenge.FirstInspectionDay);

            navigation.RecomputeConnectivity(floorGrid);
            RoomMaintenanceSystem.SyncUnitConnectivity(context);

            // Schedule initial recurring cadence events.
            int startDay = clock.DayIndex;
            int startMinOfDay = clock.MinuteOfDay;
            long dayMidnight = (long)startDay * GameDate.MinutesPerDay;

            // First Night Audit closes startDay at next 00:00.
            context.Schedule(
                ((long)(startDay + 1) * GameDate.MinutesPerDay),
                ScheduledEventTypes.NightAudit,
                intPayload: startDay);

            // Demand roll: 1 min after start if already past 06:00, else at 06:00 today.
            long firstDemandMinute = startMinOfDay >= 360 ? startMinutes + 1 : dayMidnight + 360;
            context.Schedule(firstDemandMinute, ScheduledEventTypes.DailyDemandRoll, intPayload: startDay);

            // Check-out window start: checkOutTime - 4h (default 07:00).
            int checkOutStartMin = hotel.CheckOutTime.MinuteOfDay - 240;
            if (checkOutStartMin < 0) checkOutStartMin = 0;
            long firstCheckOutMinute = startMinOfDay >= checkOutStartMin
                ? ((long)(startDay + 1) * GameDate.MinutesPerDay) + checkOutStartMin
                : dayMidnight + checkOutStartMin;
            context.Schedule(firstCheckOutMinute, ScheduledEventTypes.CheckOutWindowStart, intPayload: startDay);

            // Candidate pool: populate immediately + schedule periodic refresh.
            EmployeeAiAndTaskSystem.RefreshCandidatePool(context);
            int refreshDays = config.CandidateRefreshDays > 0 ? config.CandidateRefreshDays : 7;
            context.Schedule(
                ((long)(startDay + refreshDays) * GameDate.MinutesPerDay) + 480, // 08:00
                ScheduledEventTypes.CandidatePoolRefresh,
                intPayload: startDay + refreshDays);

            // Monthly cycle: Day 30 at 00:05 (after Day 30's 00:00 Night Audit).
            int cycleDays = config.PayrollCycleDays > 0 ? config.PayrollCycleDays : 30;
            context.Schedule(
                ((long)(startDay + cycleDays) * GameDate.MinutesPerDay) + 5,
                ScheduledEventTypes.MonthlyCycle,
                intPayload: 1);

            // Drain setup events so Tick 1 starts clean (Wait: keep them available via DrainEvents() for callers).
            return engine;
        }

        public static SimulationEngine RestoreFromSaveData(SimulationWorldSnapshot snapshot, BalanceConfig config)
        {
            if (snapshot is null) throw new ArgumentNullException(nameof(snapshot));
            if (config is null) throw new ArgumentNullException(nameof(config));

            SimulationSaveSnapshot sim = snapshot.Simulation ?? throw new ArgumentException("Missing Simulation metadata.", nameof(snapshot));
            if (!Enum.TryParse(sim.Speed, ignoreCase: true, out SimulationSpeed speed))
            {
                speed = SimulationSpeed.Normal1x;
            }

            var clock = new SimulationClock(sim.TotalGameMinutes, speed);

            var rngMap = new Dictionary<string, RngStreamState>(StringComparer.Ordinal);
            foreach (KeyValuePair<string, RngStreamSnapshot> kvp in sim.RngStreams)
            {
                rngMap[kvp.Key] = kvp.Value.ToStreamState();
            }

            var random = SimulationRandomStreams.FromMasterSeed(0UL);
            random.RestoreAll(rngMap);

            var scheduler = new MinHeapPriorityQueue<ScheduledEvent>(
                ScheduledEventComparer.Instance,
                sim.NextEventSequenceId < 1 ? 1 : sim.NextEventSequenceId);
            if (sim.ScheduledEvents != null)
            {
                for (int i = 0; i < sim.ScheduledEvents.Count; i++)
                {
                    ScheduledEvent ev = sim.ScheduledEvents[i].ToScheduledEvent();
                    scheduler.EnqueueWithSequence(ev, ev.SequenceId);
                }
            }
            if (sim.NextEventSequenceId > scheduler.NextSequenceId)
            {
                scheduler.SetNextSequenceId(sim.NextEventSequenceId);
            }

            var world = new SimulationWorld(
                snapshot.Hotel,
                snapshot.FloorGrid,
                snapshot.Ledger,
                snapshot.Marketing,
                snapshot.Reputation);

            world.RoomTypes.AddRange(snapshot.RoomTypes);
            world.Units.AddRange(snapshot.Units);
            world.Guests.AddRange(snapshot.Guests);
            world.Reservations.AddRange(snapshot.Reservations);
            world.Stays.AddRange(snapshot.Stays);
            world.Employees.AddRange(snapshot.Employees);
            world.CandidatePool.AddRange(snapshot.CandidatePool);
            world.Tasks.AddRange(snapshot.Tasks);
            world.Loans.AddRange(snapshot.Loans);
            world.MarketEvents.AddRange(snapshot.MarketEvents);
            if (snapshot.Incidents != null) world.Incidents.AddRange(snapshot.Incidents);
            if (snapshot.NightReports != null) world.NightReports.AddRange(snapshot.NightReports);
            if (snapshot.RoomTemplates != null) world.RoomTemplates.AddRange(snapshot.RoomTemplates);
            if (snapshot.Rivals != null && snapshot.Rivals.Count > 0)
            {
                world.Rivals.AddRange(snapshot.Rivals);
            }
            else
            {
                RivalCompetitionSystem.SeedDefaultRivals(world);
            }
            world.SetMacroEconomy(snapshot.MacroEconomy ?? new MacroEconomyState());
            world.SetCompliance(snapshot.Compliance ?? new ComplianceState
            {
                NextInspectionDayIndex = Math.Max(1, clock.DayIndex + config.Challenge.FirstInspectionDay)
            });
            world.SetMentorMissions(CloneMentorMissions(snapshot.MentorMissions));
            world.SetResearch(snapshot.Research != null ? snapshot.Research.Clone() : new ResearchState());
            world.SetEmpire(snapshot.Empire != null ? snapshot.Empire.Clone() : new EmpireState());
            world.Empire.EnsureStarterBranch(world.Hotel.Name);
            world.SetDecisions(snapshot.Decisions != null ? snapshot.Decisions.Clone() : new ExecutiveDecisionState());
            world.SetStaffPolicy(sim.StaffPolicy ?? new StaffPolicySettings());
            world.SetOtaSharePercent(sim.OtaSharePercent);
            world.SetPrestigePoints(sim.PrestigePoints);
            world.NextCriticSpawnDay = sim.NextCriticSpawnDay;
            world.NextIncidentSpawnMinute = sim.NextIncidentSpawnMinute;
            world.CheckInsToday = sim.CheckInsToday;
            world.CheckOutsToday = sim.CheckOutsToday;
            world.CriticVisitsToday = sim.CriticVisitsToday;
            world.IncidentsResolvedToday = sim.IncidentsResolvedToday;
            world.IncidentsEscalatedToday = sim.IncidentsEscalatedToday;
            world.SatisfactionSumToday = sim.SatisfactionSumToday;
            world.SatisfactionCountToday = sim.SatisfactionCountToday;
            if (sim.PositiveDriverCountsToday != null)
            {
                foreach (var kvp in sim.PositiveDriverCountsToday)
                {
                    world.PositiveDriverCountsToday[kvp.Key] = kvp.Value;
                }
            }
            if (sim.NegativeDriverCountsToday != null)
            {
                foreach (var kvp in sim.NegativeDriverCountsToday)
                {
                    world.NegativeDriverCountsToday[kvp.Key] = kvp.Value;
                }
            }
            world.RebuildIndices();

            var navigation = new GridNavigationService();
            navigation.EnsureCacheValid(world.FloorGrid);

            if (snapshot.GuestAgents != null && snapshot.GuestAgents.Count > 0)
            {
                for (int i = 0; i < snapshot.GuestAgents.Count; i++)
                {
                    GuestAgentSnapshot ga = snapshot.GuestAgents[i];
                    world.AddGuestAgent(GuestAgent.Rehydrate(
                        ReservationId.From(ga.ReservationId),
                        GuestId.From(ga.GuestId),
                        ga.DisplayName,
                        ga.Segment,
                        ga.PartySize,
                        ga.AssignedPlacedRoomId.HasValue ? PlacedRoomId.From(ga.AssignedPlacedRoomId.Value) : (PlacedRoomId?)null,
                        ga.AssignedUnitId.HasValue ? UnitId.From(ga.AssignedUnitId.Value) : (UnitId?)null,
                        ga.AssignedUnitNumber,
                        ga.VisualState,
                        new GridCoord(ga.CurrentTileX, ga.CurrentTileY),
                        new GridCoord(ga.TargetTileX, ga.TargetTileY),
                        ga.MoveProgress,
                        ga.MoodScore,
                        ga.StayNights,
                        ga.NightlyRate,
                        ga.StateTimerMinutes,
                        ga.WanderCooldownMinutes));
                }
            }
            else
            {
                GuestAgentSystem.RebuildFromReservations(world, navigation);
            }

            var context = new SimulationContext(world, config, clock, random, scheduler, navigation);
            return new SimulationEngine(context);
        }

        public SimulationWorldSnapshot ExportSaveData()
        {
            var rngStates = Random.CaptureAll();
            var rngDto = new Dictionary<string, RngStreamSnapshot>(rngStates.Count, StringComparer.Ordinal);
            foreach (KeyValuePair<string, RngStreamState> kvp in rngStates)
            {
                rngDto[kvp.Key] = new RngStreamSnapshot(kvp.Value);
            }

            var orderedEvents = Scheduler.ToOrderedList();
            var eventDtos = new List<ScheduledEventSnapshot>(orderedEvents.Count);
            for (int i = 0; i < orderedEvents.Count; i++)
            {
                eventDtos.Add(new ScheduledEventSnapshot(orderedEvents[i]));
            }

            var simDto = new SimulationSaveSnapshot
            {
                TotalGameMinutes = Clock.TotalGameMinutes,
                Speed = Clock.Speed.ToString(),
                NextEventSequenceId = Scheduler.NextSequenceId,
                RngStreams = rngDto,
                ScheduledEvents = eventDtos,
                StaffPolicy = World.StaffPolicy.Clone(),
                OtaSharePercent = World.OtaSharePercent,
                PrestigePoints = World.PrestigePoints,
                NextCriticSpawnDay = World.NextCriticSpawnDay,
                NextIncidentSpawnMinute = World.NextIncidentSpawnMinute,
                CheckInsToday = World.CheckInsToday,
                CheckOutsToday = World.CheckOutsToday,
                CriticVisitsToday = World.CriticVisitsToday,
                IncidentsResolvedToday = World.IncidentsResolvedToday,
                IncidentsEscalatedToday = World.IncidentsEscalatedToday,
                SatisfactionSumToday = World.SatisfactionSumToday,
                SatisfactionCountToday = World.SatisfactionCountToday,
                PositiveDriverCountsToday = new Dictionary<string, int>(World.PositiveDriverCountsToday, StringComparer.Ordinal),
                NegativeDriverCountsToday = new Dictionary<string, int>(World.NegativeDriverCountsToday, StringComparer.Ordinal)
            };

            var guestAgentDtos = new List<GuestAgentSnapshot>(World.GuestAgents.Count);
            for (int i = 0; i < World.GuestAgents.Count; i++)
            {
                GuestAgent ga = World.GuestAgents[i];
                guestAgentDtos.Add(new GuestAgentSnapshot
                {
                    ReservationId = ga.ReservationId.Value,
                    GuestId = ga.GuestId.Value,
                    DisplayName = ga.DisplayName,
                    Segment = ga.Segment,
                    PartySize = ga.PartySize,
                    AssignedPlacedRoomId = ga.AssignedPlacedRoomId?.Value,
                    AssignedUnitId = ga.AssignedUnitId?.Value,
                    AssignedUnitNumber = ga.AssignedUnitNumber,
                    VisualState = ga.VisualState,
                    CurrentTileX = ga.CurrentTile.X,
                    CurrentTileY = ga.CurrentTile.Y,
                    TargetTileX = ga.TargetTile.X,
                    TargetTileY = ga.TargetTile.Y,
                    MoveProgress = ga.MoveProgress,
                    MoodScore = ga.MoodScore,
                    StayNights = ga.StayNights,
                    NightlyRate = ga.NightlyRate,
                    StateTimerMinutes = ga.StateTimerMinutes,
                    WanderCooldownMinutes = ga.WanderCooldownMinutes
                });
            }

            return new SimulationWorldSnapshot(
                World.Hotel,
                World.FloorGrid,
                new List<RoomType>(World.RoomTypes),
                new List<Unit>(World.Units),
                new List<Guest>(World.Guests),
                new List<Reservation>(World.Reservations),
                new List<Stay>(World.Stays),
                new List<Employee>(World.Employees),
                new List<EmployeeCandidate>(World.CandidatePool),
                new List<OperationalTask>(World.Tasks),
                World.Ledger,
                new List<Loan>(World.Loans),
                World.Marketing,
                World.Reputation,
                new List<MarketEvent>(World.MarketEvents),
                simDto,
                guestAgentDtos,
                new List<HotelIncident>(World.Incidents),
                new List<NightReportRecord>(World.NightReports),
                new List<RoomBlueprint>(World.RoomTemplates),
                new List<RivalHotelState>(World.Rivals),
                MacroEconomyState.Rehydrate(
                    World.MacroEconomy.Phase,
                    World.MacroEconomy.LaggedDemandIndex,
                    World.MacroEconomy.WeeksInPhase,
                    World.MacroEconomy.LastUpdatedWeekIndex),
                CloneCompliance(World.Compliance),
                CloneMentorMissions(World.MentorMissions),
                World.Research.Clone(),
                World.Empire.Clone(),
                World.Decisions.Clone());
        }

        private static MentorMissionState CloneMentorMissions(MentorMissionState? src)
        {
            var copy = new MentorMissionState();
            if (src != null)
            {
                copy.Restore(
                    src.TotalCheckIns,
                    src.TotalCheckOuts,
                    src.TotalIncidentsResolved,
                    src.CompletedMissionIds,
                    src.ClaimedMissionIds);
            }
            return copy;
        }

        private static ComplianceState CloneCompliance(ComplianceState src)
        {
            var copy = new ComplianceState
            {
                NextInspectionDayIndex = src.NextInspectionDayIndex,
                NextInspectionType = src.NextInspectionType,
                LastInspectionScore = src.LastInspectionScore,
                LastInspectionDayIndex = src.LastInspectionDayIndex
            };
            var violations = new List<ComplianceViolation>(src.Violations.Count);
            for (int i = 0; i < src.Violations.Count; i++)
            {
                ComplianceViolation v = src.Violations[i];
                violations.Add(ComplianceViolation.Rehydrate(
                    v.Id, v.Type, v.Severity, v.DailyFineRate, v.IssuedOnDay, v.DaysOpen, v.Reason, v.IsResolved, v.ResolvedOnDay));
            }
            var history = new List<InspectionRecord>(src.History.Count);
            for (int i = 0; i < src.History.Count; i++)
            {
                InspectionRecord h = src.History[i];
                history.Add(new InspectionRecord(h.Id, h.DayIndex, h.Type, h.Score, h.Passed, h.Summary));
            }
            copy.ReplaceState(violations, history);
            return copy;
        }

        public string ComputeStateHash()
            => SimulationStateHasher.ComputeHash(World, Clock, Random, Scheduler);

        public void SetSpeed(SimulationSpeed speed) => Clock.SetSpeed(speed);

        /// <summary>
        /// Real-time frame driver called by Unity Update() or timed tests.
        /// Clamps dt spikes and stops cleanly when Paused or Bankrupt.
        /// </summary>
        public TickBatchResult Advance(double realDeltaSeconds)
        {
            int ticks = Clock.ConsumeRealDelta(realDeltaSeconds, World.Hotel.IsBankrupt);
            if (ticks <= 0)
            {
                return new TickBatchResult(0, Clock.TotalGameMinutes, World.Hotel.IsBankrupt, Array.Empty<IDomainEvent>());
            }

            return ExecuteTicks(ticks);
        }

        /// <summary>Deterministic headless driver advancing exactly <paramref name="count"/> 1-minute ticks.</summary>
        public TickBatchResult AdvanceTicks(int count)
        {
            if (count <= 0 || World.Hotel.IsBankrupt)
            {
                return new TickBatchResult(0, Clock.TotalGameMinutes, World.Hotel.IsBankrupt, Array.Empty<IDomainEvent>());
            }

            return ExecuteTicks(count);
        }

        public TickBatchResult AdvanceDays(int days)
            => AdvanceTicks(checked(days * SimulationClock.MinutesPerDay));

        private TickBatchResult ExecuteTicks(int tickCount)
        {
            _context.TickBatchEvents.Clear();
            int executed = 0;

            for (int t = 0; t < tickCount; t++)
            {
                if (World.Hotel.IsBankrupt)
                {
                    Clock.ResetAccumulator();
                    break;
                }

                Clock.StepOneMinute();
                _context.BeginTick();

                for (int s = 0; s < _systems.Length; s++)
                {
                    _systems[s].Tick(_context);
                }

                executed++;

                if (World.Hotel.IsBankrupt)
                {
                    Clock.ResetAccumulator();
                    break;
                }
            }

            var events = _context.TickBatchEvents.Count == 0
                ? (IReadOnlyList<IDomainEvent>)Array.Empty<IDomainEvent>()
                : _context.TickBatchEvents.ToArray();

            return new TickBatchResult(executed, Clock.TotalGameMinutes, World.Hotel.IsBankrupt, events);
        }

        public IReadOnlyList<IDomainEvent> DrainEvents()
        {
            if (_context.PendingEvents.Count == 0)
            {
                return Array.Empty<IDomainEvent>();
            }

            var drained = _context.PendingEvents.ToArray();
            _context.PendingEvents.Clear();
            return drained;
        }

        // ─────────────────────────────────────────────────────────────────────
        // Command Helpers for WP-06 Application Layer
        // ─────────────────────────────────────────────────────────────────────

        public DomainResult<PlacedRoom> PlaceRoom(
            RoomCategory category,
            RoomRect bounds,
            IReadOnlyList<DoorPlacement> doors,
            RoomTypeId? roomTypeId = null,
            GridCoord? workAnchorTile = null,
            bool chargeCost = true,
            int floorIndex = 0)
        {
            RoomSizeSpec minSize;
            Money buildCost;
            RoomType? guestRoomType = null;
            string currency = World.Hotel.CurrencyCode;

            // Research gates for advanced room categories.
            if (category == RoomCategory.Elevator && !World.Research.IsCompleted("arch_floor_2"))
            {
                return DomainResult<PlacedRoom>.Fail("RESEARCH_REQUIRED", "Elevator requires 'Structural Core II' research.");
            }
            if (category == RoomCategory.Restaurant && !World.Research.IsCompleted("amenity_restaurant"))
            {
                return DomainResult<PlacedRoom>.Fail("RESEARCH_REQUIRED", "Restaurant requires 'Bistro Kitchen Standards' research.");
            }
            if (category == RoomCategory.Spa && !World.Research.IsCompleted("amenity_spa"))
            {
                return DomainResult<PlacedRoom>.Fail("RESEARCH_REQUIRED", "Spa requires 'Thermal Spa Engineering' research.");
            }

            CountryDefinition activeCountry = CountryMarketCatalog.GetOrDefault(World.Empire.ActiveCountryCode);
            HotelConceptDefinition activeConcept = HotelConceptCatalog.Get(World.Empire.ActiveConcept);
            decimal buildCostMult = (decimal)activeCountry.BuildCostMultiplier *
                                    (decimal)activeConcept.BuildCostMultiplier *
                                    (World.Research.IsCompleted("arch_modular_grid") ? 0.85m : 1.00m);

            if (category == RoomCategory.GuestRoom)
            {
                if (!roomTypeId.HasValue || roomTypeId.Value.IsEmpty)
                {
                    return DomainResult<PlacedRoom>.Fail("BUILD_MISSING_ROOM_TYPE", "Guest rooms require a RoomTypeId.");
                }

                guestRoomType = World.GetRoomType(roomTypeId.Value);
                if (guestRoomType == null)
                {
                    return DomainResult<PlacedRoom>.Fail("ROOM_TYPE_NOT_FOUND", $"RoomType '{roomTypeId}' not found.");
                }

                if (!guestRoomType.IsUnlocked)
                {
                    return DomainResult<PlacedRoom>.Fail("ROOM_TYPE_LOCKED", $"RoomType '{guestRoomType.Name}' is not unlocked yet.");
                }

                minSize = guestRoomType.MinSize;
                decimal rawCost = guestRoomType.CalculateBuildCost(bounds).Amount;
                buildCost = Money.Of(decimal.Round(rawCost * buildCostMult, 2, MidpointRounding.AwayFromZero), currency);
            }
            else
            {
                RoomCategoryCostConfig catCfg = Config.GetCategoryCostConfig(category);
                if ((int)catCfg.UnlockTier > (int)World.Hotel.CurrentTier)
                {
                    return DomainResult<PlacedRoom>.Fail("ROOM_CATEGORY_LOCKED", $"Room category '{category}' requires {catCfg.UnlockTier}.");
                }

                minSize = new RoomSizeSpec(catCfg.MinWidth, catCfg.MinHeight);
                decimal rawCost = (catCfg.CostPerTile * bounds.Area) + catCfg.FixtureKitCost;
                buildCost = Money.Of(decimal.Round(rawCost * buildCostMult, 2, MidpointRounding.AwayFromZero), currency);
            }

            if (chargeCost && World.Ledger.CurrentBalance < buildCost)
            {
                return DomainResult<PlacedRoom>.Fail("INSUFFICIENT_FUNDS", $"Need {buildCost} to build {category}, have {World.Ledger.CurrentBalance}.");
            }

            // Validate grid placement before allocating or mutating any Unit slot.
            DomainResult preValidation = World.FloorGrid.ValidatePlacement(category, bounds, minSize, doors, roomTypeId, floorIndex);
            if (!preValidation.IsSuccess)
            {
                return DomainResult<PlacedRoom>.Fail(preValidation.ErrorCode!, preValidation.ErrorMessage!);
            }

            UnitId? linkedUnitId = null;
            Unit? unitToLink = null;
            bool isNewExpansionUnit = false;
            if (category == RoomCategory.GuestRoom && guestRoomType != null)
            {
                unitToLink = FindUnplacedUnitOfType(guestRoomType.Id);
                if (unitToLink == null)
                {
                    string unitNum = $"EXP-{_expansionUnitSequence++:00}";
                    unitToLink = new Unit(
                        _context.NextUnitId(),
                        externalRef: null,
                        unitNum,
                        guestRoomType.Id,
                        guestRoomType.MaxOccupancy,
                        guestRoomType.AttributeTags);
                    isNewExpansionUnit = true;
                }

                linkedUnitId = unitToLink.Id;
            }

            PlacedRoomId roomId = _context.NextPlacedRoomId();
            DomainResult<PlacedRoom> placed = World.FloorGrid.PlaceRoom(
                roomId, category, bounds, minSize, doors, buildCost, roomTypeId, linkedUnitId, workAnchorTile, floorIndex);
            if (!placed.IsSuccess)
            {
                return placed;
            }

            PlacedRoom room = placed.Value!;
            if (unitToLink != null)
            {
                if (isNewExpansionUnit)
                {
                    World.AddUnit(unitToLink);
                }

                unitToLink.AssignPlacedRoom(room.Id, room.IsConnectedToReception);
            }

            if (chargeCost && buildCost.Amount > 0m)
            {
                EconomyAndAuditSystem.PostTransaction(
                    _context,
                    TransactionCategory.ConstructionCapEx,
                    -buildCost,
                    $"Built {category} ({bounds.Width}x{bounds.Height})",
                    room.Id.Value);
            }

            Navigation.EnsureCacheValid(World.FloorGrid);
            _context.Emit(new RoomPlacedEvent(TotalGameMinutes, room.Id, room.Category, room.LinkedUnitId));
            RoomMaintenanceSystem.SyncUnitConnectivity(_context);
            MentorMissionSystem.EvaluateActiveMission(_context);
            return placed;
        }

        public DomainResult<Money> DemolishRoom(PlacedRoomId roomId)
        {
            PlacedRoom? existing = World.FloorGrid.GetRoomById(roomId);
            if (existing == null)
            {
                return DomainResult<Money>.Fail("ROOM_NOT_FOUND", $"Placed room '{roomId}' not found.");
            }

            Unit? linkedUnit = existing.LinkedUnitId.HasValue ? World.GetUnit(existing.LinkedUnitId.Value) : null;
            bool occupied = linkedUnit != null && linkedUnit.IsOccupied;

            DomainResult<PlacedRoom> result = World.FloorGrid.DemolishRoom(roomId, isLinkedUnitOccupied: occupied);
            if (!result.IsSuccess)
            {
                return DomainResult<Money>.Fail(result.ErrorCode!, result.ErrorMessage!);
            }

            if (linkedUnit != null)
            {
                linkedUnit.UnassignPlacedRoom();
            }

            Money refund = existing.BuildCostPaid * Config.DemolishRefundRatio;
            if (refund.Amount > 0m)
            {
                EconomyAndAuditSystem.PostTransaction(
                    _context,
                    TransactionCategory.DemolishRefund,
                    refund,
                    $"Demolish refund ({existing.Category})",
                    existing.Id.Value);
            }

            Navigation.EnsureCacheValid(World.FloorGrid);
            _context.Emit(new RoomDemolishedEvent(TotalGameMinutes, existing.Id, existing.Category, refund));
            RoomMaintenanceSystem.SyncUnitConnectivity(_context);
            return DomainResult<Money>.Ok(refund);
        }

        public DomainResult ExpandGrid()
        {
            bool unlockedByTier = (int)World.Hotel.CurrentTier >= (int)ProgressionTier.Tier3CityHotel;
            bool unlockedByResearch = World.Research.IsCompleted("arch_modular_grid");
            if (!unlockedByTier && !unlockedByResearch)
            {
                return DomainResult.Fail("EXPANSION_LOCKED", "Grid expansion requires Tier 3 (City Hotel) or 'Modular Construction' research.");
            }

            Money cost = Money.Of(Config.Tier3ExpandCost, World.Hotel.CurrencyCode);
            if (World.Ledger.CurrentBalance < cost)
            {
                return DomainResult.Fail("INSUFFICIENT_FUNDS", $"Need {cost} to expand grid, have {World.Ledger.CurrentBalance}.");
            }

            World.FloorGrid.Expand(Config.Tier3ExpandWidth, Config.Tier3ExpandHeight);
            if (cost.Amount > 0m)
            {
                EconomyAndAuditSystem.PostTransaction(
                    _context,
                    TransactionCategory.ExpansionCapEx,
                    -cost,
                    $"Grid expansion (+{Config.Tier3ExpandWidth}x{Config.Tier3ExpandHeight})");
            }

            Navigation.EnsureCacheValid(World.FloorGrid);
            _context.Emit(new GridExpandedEvent(TotalGameMinutes, World.FloorGrid.Width, World.FloorGrid.Height, World.FloorGrid.ExpansionCount));
            return DomainResult.Ok();
        }

        public DomainResult StartResearch(string nodeId)
        {
            ResearchNodeDefinition? def = ResearchCatalog.GetById(nodeId);
            if (def == null)
            {
                return DomainResult.Fail("RESEARCH_NOT_FOUND", $"Research node '{nodeId}' does not exist.");
            }

            if (World.Research.IsCompleted(def.Id))
            {
                return DomainResult.Fail("RESEARCH_ALREADY_COMPLETED", $"Research '{def.Name}' is already completed.");
            }

            if (!string.IsNullOrEmpty(World.Research.ActiveNodeId))
            {
                return DomainResult.Fail("RESEARCH_BUSY", "Another research project is currently active.");
            }

            if (!World.Research.CanStart(def))
            {
                return DomainResult.Fail("RESEARCH_PREREQ_MISSING", $"Missing prerequisite research for '{def.Name}'.");
            }

            Money cost = Money.Of(def.Cost, World.Hotel.CurrencyCode);
            if (World.Ledger.CurrentBalance < cost)
            {
                return DomainResult.Fail("INSUFFICIENT_FUNDS", $"Need {cost} to start '{def.Name}', have {World.Ledger.CurrentBalance}.");
            }

            World.Research.Start(def);
            if (cost.Amount > 0m)
            {
                EconomyAndAuditSystem.PostTransaction(
                    _context,
                    TransactionCategory.ExpansionCapEx,
                    -cost,
                    $"Research started: {def.Name}");
            }

            _context.Emit(new ResearchStartedEvent(TotalGameMinutes, def.Id, def.Name, def.Cost, def.DaysRequired));
            return DomainResult.Ok();
        }

        public DomainResult CancelResearch()
        {
            if (!World.Research.Cancel())
            {
                return DomainResult.Fail("NO_ACTIVE_RESEARCH", "No active research project to cancel.");
            }

            return DomainResult.Ok();
        }

        public DomainResult<int> ConstructNewFloor()
        {
            if (World.FloorGrid.UnlockedFloors >= FloorGrid.MaxFloors)
            {
                return DomainResult<int>.Fail("MAX_FLOORS_REACHED", $"Maximum of {FloorGrid.MaxFloors} floors is already unlocked.");
            }

            int newFloorIndex = World.FloorGrid.UnlockedFloors;
            string reqResearch;
            decimal costEur;
            switch (newFloorIndex)
            {
                case 1:
                    reqResearch = "arch_floor_2";
                    costEur = 18000m;
                    break;
                case 2:
                    reqResearch = "arch_floor_3";
                    costEur = 32000m;
                    break;
                case 3:
                    reqResearch = "arch_floor_4_5";
                    costEur = 50000m;
                    break;
                default:
                    reqResearch = "arch_floor_4_5";
                    costEur = 75000m;
                    break;
            }

            if (!World.Research.IsCompleted(reqResearch))
            {
                ResearchNodeDefinition? reqDef = ResearchCatalog.GetById(reqResearch);
                return DomainResult<int>.Fail("RESEARCH_REQUIRED", $"Floor {newFloorIndex + 1} requires '{reqDef?.Name ?? reqResearch}' research.");
            }

            Money cost = Money.Of(costEur, World.Hotel.CurrencyCode);
            if (World.Ledger.CurrentBalance < cost)
            {
                return DomainResult<int>.Fail("INSUFFICIENT_FUNDS", $"Need {cost} to construct Floor {newFloorIndex + 1}, have {World.Ledger.CurrentBalance}.");
            }

            DomainResult unlockResult = World.FloorGrid.UnlockNextFloor();
            if (!unlockResult.IsSuccess)
            {
                return DomainResult<int>.Fail(unlockResult.ErrorCode!, unlockResult.ErrorMessage!);
            }

            if (cost.Amount > 0m)
            {
                EconomyAndAuditSystem.PostTransaction(
                    _context,
                    TransactionCategory.ConstructionCapEx,
                    -cost,
                    $"Constructed Floor {newFloorIndex + 1}");
            }

            // Auto-stamp connected Elevator shaft on the new floor above every Elevator on the floor below for free.
            var lowerElevators = new List<PlacedRoom>();
            for (int i = 0; i < World.FloorGrid.Rooms.Count; i++)
            {
                PlacedRoom r = World.FloorGrid.Rooms[i];
                if (r.FloorIndex == newFloorIndex - 1 && r.Category == RoomCategory.Elevator)
                {
                    lowerElevators.Add(r);
                }
            }

            var noDoors = Array.Empty<DoorPlacement>();
            RoomCategoryCostConfig elevCfg = Config.GetCategoryCostConfig(RoomCategory.Elevator);
            var elevMinSize = new RoomSizeSpec(elevCfg.MinWidth, elevCfg.MinHeight);
            for (int i = 0; i < lowerElevators.Count; i++)
            {
                PlacedRoom lower = lowerElevators[i];
                World.FloorGrid.PlaceRoom(
                    _context.NextPlacedRoomId(),
                    RoomCategory.Elevator,
                    lower.Bounds,
                    elevMinSize,
                    noDoors,
                    Money.Zero(World.Hotel.CurrencyCode),
                    roomTypeId: null,
                    linkedUnitId: null,
                    workAnchorTile: lower.WorkAnchorTile,
                    floorIndex: newFloorIndex);
            }

            Navigation.EnsureCacheValid(World.FloorGrid);
            _context.Emit(new FloorConstructedEvent(TotalGameMinutes, newFloorIndex, World.FloorGrid.UnlockedFloors, costEur));
            return DomainResult<int>.Ok(newFloorIndex);
        }

        public DomainResult SetHotelConcept(HotelConceptType concept)
        {
            if (World.Empire.ActiveConcept == concept)
            {
                return DomainResult.Ok();
            }

            HotelConceptDefinition def = HotelConceptCatalog.Get(concept);
            if (!string.IsNullOrEmpty(def.RequiredResearchId) && !World.Research.IsCompleted(def.RequiredResearchId))
            {
                ResearchNodeDefinition? reqDef = ResearchCatalog.GetById(def.RequiredResearchId);
                return DomainResult.Fail("RESEARCH_REQUIRED", $"Concept '{def.DisplayName}' requires '{reqDef?.Name ?? def.RequiredResearchId}' research.");
            }

            const decimal rebrandFee = 2500m;
            Money fee = Money.Of(rebrandFee, World.Hotel.CurrencyCode);
            if (World.Ledger.CurrentBalance < fee)
            {
                return DomainResult.Fail("INSUFFICIENT_FUNDS", $"Need {fee} rebrand fee to switch concept, have {World.Ledger.CurrentBalance}.");
            }

            HotelConceptType prev = World.Empire.ActiveConcept;
            World.Empire.ActiveConcept = concept;
            OwnedHotelBranch? activeBranch = World.Empire.GetBranch(World.Empire.ActiveBranchId);
            if (activeBranch != null)
            {
                activeBranch.Concept = concept;
            }

            EconomyAndAuditSystem.PostTransaction(
                _context,
                TransactionCategory.MarketingSpend,
                -fee,
                $"Hotel concept rebrand: {prev} -> {concept}");

            _context.Emit(new HotelConceptChangedEvent(TotalGameMinutes, prev, concept, rebrandFee));
            return DomainResult.Ok();
        }

        public DomainResult<OwnedHotelBranch> LaunchCountryHotel(string countryCode, string hotelName, HotelConceptType concept)
        {
            CountryDefinition? country = CountryMarketCatalog.GetByCode(countryCode);
            if (country == null)
            {
                return DomainResult<OwnedHotelBranch>.Fail("COUNTRY_NOT_FOUND", $"Country '{countryCode}' is not in the market catalog.");
            }

            if (!string.IsNullOrEmpty(country.RequiredResearchId) && !World.Research.IsCompleted(country.RequiredResearchId))
            {
                ResearchNodeDefinition? reqDef = ResearchCatalog.GetById(country.RequiredResearchId);
                return DomainResult<OwnedHotelBranch>.Fail("RESEARCH_REQUIRED", $"Expansion to {country.CountryName} requires '{reqDef?.Name ?? country.RequiredResearchId}' research.");
            }

            HotelConceptDefinition conceptDef = HotelConceptCatalog.Get(concept);
            if (!string.IsNullOrEmpty(conceptDef.RequiredResearchId) && !World.Research.IsCompleted(conceptDef.RequiredResearchId))
            {
                ResearchNodeDefinition? reqDef = ResearchCatalog.GetById(conceptDef.RequiredResearchId);
                return DomainResult<OwnedHotelBranch>.Fail("RESEARCH_REQUIRED", $"Concept '{conceptDef.DisplayName}' requires '{reqDef?.Name ?? conceptDef.RequiredResearchId}' research.");
            }

            Money cost = Money.Of(country.LandAcquisitionCost, World.Hotel.CurrencyCode);
            if (World.Ledger.CurrentBalance < cost)
            {
                return DomainResult<OwnedHotelBranch>.Fail("INSUFFICIENT_FUNDS", $"Need {cost} to acquire land in {country.CityName}, have {World.Ledger.CurrentBalance}.");
            }

            string cleanName = string.IsNullOrWhiteSpace(hotelName)
                ? $"{country.CityName} {conceptDef.DisplayName}"
                : hotelName.Trim();

            string branchId = $"branch_{country.CountryCode.ToLowerInvariant()}_{World.Empire.Branches.Count + 1}_{Clock.DayIndex}";
            var branch = new OwnedHotelBranch
            {
                BranchId = branchId,
                HotelName = cleanName,
                CountryCode = country.CountryCode,
                Concept = concept,
                Level = 1,
                RoomCount = 6,
                UnlockedFloors = 1,
                StarRating = 2.8f,
                EstimatedDailyRevenue = decimal.Round(6 * 0.58m * 115m * (decimal)country.AdrMultiplier * (decimal)conceptDef.AdrMultiplier, 2, MidpointRounding.AwayFromZero),
                EstimatedDailyProfit = 0m,
                MarketSharePercent = 20f,
                LaunchedOnDay = Clock.DayIndex
            };

            World.Empire.AddBranch(branch);
            if (cost.Amount > 0m)
            {
                EconomyAndAuditSystem.PostTransaction(
                    _context,
                    TransactionCategory.ExpansionCapEx,
                    -cost,
                    $"Launched branch '{cleanName}' ({country.CityName}, {country.CountryCode})");
            }

            _context.Emit(new CountryHotelLaunchedEvent(TotalGameMinutes, branch.BranchId, branch.CountryCode, branch.HotelName, branch.Concept, country.LandAcquisitionCost));
            return DomainResult<OwnedHotelBranch>.Ok(branch);
        }

        public DomainResult UpgradeBranchHotel(string branchId)
        {
            OwnedHotelBranch? branch = World.Empire.GetBranch(branchId);
            if (branch == null)
            {
                return DomainResult.Fail("BRANCH_NOT_FOUND", $"Branch '{branchId}' not found.");
            }

            if (branch.Level >= 5)
            {
                return DomainResult.Fail("BRANCH_MAX_LEVEL", $"Branch '{branch.HotelName}' is already at maximum Level 5.");
            }

            decimal upgradeCostEur = 15000m * branch.Level;
            Money cost = Money.Of(upgradeCostEur, World.Hotel.CurrencyCode);
            if (World.Ledger.CurrentBalance < cost)
            {
                return DomainResult.Fail("INSUFFICIENT_FUNDS", $"Need {cost} to upgrade '{branch.HotelName}', have {World.Ledger.CurrentBalance}.");
            }

            branch.Level++;
            branch.RoomCount = Math.Max(branch.RoomCount + 3, 4 + (branch.Level * 3));
            branch.StarRating = Math.Min(5.0f, branch.StarRating + 0.4f);
            EconomyAndAuditSystem.PostTransaction(
                _context,
                TransactionCategory.ExpansionCapEx,
                -cost,
                $"Upgraded branch '{branch.HotelName}' to Level {branch.Level}");

            return DomainResult.Ok();
        }

        public DomainResult ResolveExecutiveDecision(string decisionId, int optionIndex)
        {
            ExecutiveDecisionItem? item = null;
            for (int i = 0; i < World.Decisions.ActiveDecisions.Count; i++)
            {
                if (string.Equals(World.Decisions.ActiveDecisions[i].Id, decisionId, StringComparison.Ordinal))
                {
                    item = World.Decisions.ActiveDecisions[i];
                    break;
                }
            }

            if (item == null)
            {
                return DomainResult.Fail("DECISION_NOT_FOUND", $"Decision '{decisionId}' not found.");
            }

            if (item.IsResolved)
            {
                return DomainResult.Fail("DECISION_ALREADY_RESOLVED", $"Decision '{item.Title}' was already resolved.");
            }

            if (optionIndex < 0 || optionIndex >= item.Options.Count)
            {
                return DomainResult.Fail("INVALID_OPTION", $"Option index {optionIndex} is out of range.");
            }

            ExecutiveDecisionOption opt = item.Options[optionIndex];
            if (opt.CashDelta < 0m)
            {
                Money needed = Money.Of(-opt.CashDelta, World.Hotel.CurrencyCode);
                if (World.Ledger.CurrentBalance < needed)
                {
                    return DomainResult.Fail("INSUFFICIENT_FUNDS", $"Need {needed} for '{opt.Label}', have {World.Ledger.CurrentBalance}.");
                }
            }

            item.IsResolved = true;
            World.Decisions.TotalResolvedCount++;

            if (opt.CashDelta != 0m)
            {
                TransactionCategory cat = opt.CashDelta > 0m ? TransactionCategory.AncillaryRevenue : TransactionCategory.MarketingSpend;
                EconomyAndAuditSystem.PostTransaction(
                    _context,
                    cat,
                    Money.Of(opt.CashDelta, World.Hotel.CurrencyCode),
                    $"Decision: {item.Title} ({opt.Label})");
            }

            if (opt.ReputationDelta != 0f)
            {
                World.Reputation.ApplyDirectDelta(opt.ReputationDelta);
            }

            if (opt.ResearchDaysDelta > 0 && !string.IsNullOrEmpty(World.Research.ActiveNodeId))
            {
                string? completedId = World.Research.AccelerateDays(opt.ResearchDaysDelta);
                if (!string.IsNullOrEmpty(completedId))
                {
                    ResearchNodeDefinition? def = ResearchCatalog.GetById(completedId);
                    _context.Emit(new ResearchCompletedEvent(
                        TotalGameMinutes,
                        completedId!,
                        def?.Name ?? completedId!,
                        def?.UnlockSummary ?? string.Empty));
                }
            }

            if (opt.DemandBoostDays > 0 && opt.DemandBoostMultiplier > 1.0f)
            {
                int targetDay = Clock.DayIndex + opt.DemandBoostDays;
                if (targetDay > World.Decisions.DemandBoostUntilDay)
                {
                    World.Decisions.DemandBoostUntilDay = targetDay;
                }
                if (opt.DemandBoostMultiplier > World.Decisions.ActiveDemandBoostMultiplier)
                {
                    World.Decisions.ActiveDemandBoostMultiplier = opt.DemandBoostMultiplier;
                }
            }

            if (opt.StaffSkillDelta != 0f || opt.StaffMoraleDelta != 0f)
            {
                for (int i = 0; i < World.Employees.Count; i++)
                {
                    Employee emp = World.Employees[i];
                    if (emp.State == EmployeeState.Resigned) continue;
                    if (opt.StaffSkillDelta != 0f) emp.SetSkill((int)Math.Round(emp.Skill + opt.StaffSkillDelta));
                    if (opt.StaffMoraleDelta != 0f) emp.AdjustMorale(opt.StaffMoraleDelta);
                }
            }

            if (opt.RoomConditionDelta != 0f)
            {
                for (int i = 0; i < World.Units.Count; i++)
                {
                    World.Units[i].AddWear(-opt.RoomConditionDelta);
                }
            }

            _context.Emit(new ExecutiveDecisionResolvedEvent(TotalGameMinutes, item.Id, optionIndex, opt.Label));
            return DomainResult.Ok();
        }

        public void ReplaceActivePropertyForBranchSwitch(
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
            World.ReplaceActiveProperty(
                newHotel,
                newGrid,
                newRoomTypes,
                newUnits,
                newEmployees,
                newRivals,
                newGuests,
                newReservations,
                newStays,
                newTasks,
                newGuestAgents,
                newIncidents);

            _expansionUnitSequence = 0;
            for (int i = 0; i < World.Units.Count; i++)
            {
                if (World.Units[i].UnitNumber.StartsWith("EXP-", StringComparison.Ordinal))
                {
                    _expansionUnitSequence++;
                }
            }

            Navigation.ForceClear();
            Navigation.RecomputeConnectivity(World.FloorGrid);
            RoomMaintenanceSystem.SyncUnitConnectivity(_context);

            _context.Emit(new ActiveHotelSwitchedEvent(
                TotalGameMinutes,
                World.Empire.ActiveBranchId,
                World.Empire.ActiveCountryCode,
                World.Hotel.Name));
        }

        public DomainResult<Employee> HireCandidate(Guid candidateId)
        {
            int idx = -1;
            for (int i = 0; i < World.CandidatePool.Count; i++)
            {
                if (World.CandidatePool[i].CandidateId == candidateId)
                {
                    idx = i;
                    break;
                }
            }

            if (idx < 0)
            {
                return DomainResult<Employee>.Fail("CANDIDATE_NOT_FOUND", $"Candidate '{candidateId}' not found in pool.");
            }

            EmployeeCandidate cand = World.CandidatePool[idx];
            World.CandidatePool.RemoveAt(idx);
            return HireEmployee(cand.DisplayName, cand.Role, cand.Skill, cand.MonthlySalary);
        }

        private const int DefaultReceptionistShiftStartMinuteOfDay = 840; // 14:00..22:00 covers 15:00..22:00 check-ins.

        private int GetDefaultShiftStartMinuteOfDay(EmployeeRole role)
            => role == EmployeeRole.Receptionist
                ? DefaultReceptionistShiftStartMinuteOfDay
                : Config.StartingMinuteOfDay;

        public DomainResult<Employee> HireEmployee(
            string displayName,
            EmployeeRole role,
            int skill,
            Money? monthlySalary = null,
            int? shiftStartMinuteOfDay = null,
            GridCoord? startTile = null)
        {
            decimal wageMult = Config.GetDifficultyPreset(World.Hotel.Difficulty).StaffSalaryMultiplier
                               * (decimal)World.MacroEconomy.PhaseWageMultiplier;
            Money salary = monthlySalary ?? EmployeeAiAndTaskSystem.CalculateSalaryForSkill(
                Config,
                Config.GetStaffRoleConfig(role).BaseMonthlySalary,
                skill,
                World.Hotel.CurrencyCode,
                wageMult);

            Navigation.EnsureCacheValid(World.FloorGrid);
            GridCoord spawnTile = startTile ?? ResolveSpawnTileForRole(role);

            int resolvedShiftStart = shiftStartMinuteOfDay ?? GetDefaultShiftStartMinuteOfDay(role);

            var emp = new Employee(
                _context.NextEmployeeId(),
                displayName,
                role,
                skill,
                salary,
                resolvedShiftStart,
                Config.DefaultShiftDurationMinutes,
                spawnTile);

            World.AddEmployee(emp);
            _context.Emit(new EmployeeHiredEvent(TotalGameMinutes, emp.Id, emp.Role, emp.DisplayName));
            MentorMissionSystem.EvaluateActiveMission(_context);
            return DomainResult<Employee>.Ok(emp);
        }

        private GridCoord ResolveSpawnTileForRole(EmployeeRole role)
        {
            switch (role)
            {
                case EmployeeRole.Receptionist:
                    return Navigation.PrimaryReception?.WorkAnchorTile ?? World.FloorGrid.EntranceTile;
                case EmployeeRole.Housekeeper:
                    return Navigation.PrimaryHousekeepingRoom?.WorkAnchorTile
                           ?? Navigation.PrimaryReception?.WorkAnchorTile
                           ?? World.FloorGrid.EntranceTile;
                case EmployeeRole.MaintenanceTechnician:
                    return Navigation.PrimaryStaffRoom?.WorkAnchorTile
                           ?? Navigation.PrimaryReception?.WorkAnchorTile
                           ?? World.FloorGrid.EntranceTile;
                default:
                    return Navigation.PrimaryReception?.WorkAnchorTile ?? World.FloorGrid.EntranceTile;
            }
        }

        /// <summary>
        /// Seeds a lively opening starter team (2 Receptionists for full day coverage, 1 Housekeeper, 1 Maintenance Tech)
        /// with zero hiring fee so players see active staff immediately on Day 1.
        /// </summary>
        public int SeedStarterTeam()
        {
            if (World.Employees.Count > 0)
            {
                return 0;
            }

            Navigation.EnsureCacheValid(World.FloorGrid);
            if (Navigation.PrimaryReception == null && Navigation.PrimaryHousekeepingRoom == null)
            {
                return 0;
            }

            int dayStart = Config.StartingMinuteOfDay;
            int hired = 0;
            if (HireEmployee("Lena Braun", EmployeeRole.Receptionist, 62, shiftStartMinuteOfDay: dayStart).IsSuccess) hired++;
            if (HireEmployee("Marcus Klein", EmployeeRole.Receptionist, 58, shiftStartMinuteOfDay: DefaultReceptionistShiftStartMinuteOfDay).IsSuccess) hired++;
            if (HireEmployee("Hannah Weber", EmployeeRole.Housekeeper, 60, shiftStartMinuteOfDay: dayStart).IsSuccess) hired++;
            if (HireEmployee("Lukas Meyer", EmployeeRole.MaintenanceTechnician, 55, shiftStartMinuteOfDay: dayStart).IsSuccess) hired++;
            return hired;
        }

        /// <summary>
        /// Seeds up to 3 immediate Day 1 guest arrivals checking in shortly after game start
        /// so the hotel feels alive right away without waiting until 15:00.
        /// </summary>
        public int SeedOpeningArrivals()
        {
            var bookableUnits = new List<Unit>();
            // Prefer sparkling-clean ready units so Day 1 opening guests check in right away.
            for (int i = 0; i < World.SortedUnits.Count; i++)
            {
                Unit u = World.SortedUnits[i];
                if (u.IsReadyForCheckIn)
                {
                    bookableUnits.Add(u);
                }
            }

            if (bookableUnits.Count < 3)
            {
                for (int i = 0; i < World.SortedUnits.Count; i++)
                {
                    Unit u = World.SortedUnits[i];
                    if (u.IsBookable && !u.IsOccupied && !bookableUnits.Contains(u))
                    {
                        bookableUnits.Add(u);
                    }
                }
            }

            if (bookableUnits.Count == 0)
            {
                return 0;
            }

            (string Name, GuestSegment Segment, int Nights, int DelayMinutes)[] openingSpecs =
            {
                ("Clara Hoffmann", GuestSegment.Business, 2, 5),
                ("Jonas Keller", GuestSegment.Tourist, 2, 25),
                ("Sofia Wagner", GuestSegment.EventVisitor, 1, 55)
            };

            GameDate today = Clock.CurrentDate;
            int seeded = 0;

            for (int i = 0; i < openingSpecs.Length && i < bookableUnits.Count; i++)
            {
                var spec = openingSpecs[i];
                Unit unit = bookableUnits[i];
                RoomType? rt = World.GetRoomType(unit.RoomTypeId);
                if (rt == null) continue;

                GameDate checkOut = today.AddDays(spec.Nights);
                if (World.HasActiveUnitConflict(unit.Id, today, checkOut))
                {
                    continue;
                }

                var guest = new Guest(
                    _context.NextGuestId(),
                    spec.Name,
                    spec.Segment,
                    Math.Min(unit.MaxOccupancy, spec.Segment == GuestSegment.Tourist ? 2 : 1),
                    spec.Nights,
                    rt.BaseNightlyPrice,
                    priceSensitivity: 0.45f,
                    serviceExpectation: 0.55f,
                    new[] { "EarlyArrival" });
                World.AddGuest(guest);

                var res = new Reservation(
                    _context.NextReservationId(),
                    guest.Id,
                    rt.Id,
                    unit.Id,
                    today,
                    checkOut,
                    guest.PartySize,
                    rt.PlayerNightlyRate,
                    TotalGameMinutes);
                World.AddReservation(res);
                _context.Emit(new ReservationCreatedEvent(TotalGameMinutes, res.Id, unit.Id, guest.Segment));

                long arrivalMinute = TotalGameMinutes + spec.DelayMinutes;
                _context.Schedule(
                    arrivalMinute,
                    ScheduledEventTypes.CheckInArrival,
                    referenceId: res.Id.Value,
                    intPayload: 0,
                    stringPayload: SimulationContext.FormatLong(arrivalMinute));
                _context.Schedule(
                    today.ToMidnightGameMinute() + 1410,
                    ScheduledEventTypes.ReservationNoShowCheck,
                    referenceId: res.Id.Value);

                seeded++;
            }

            return seeded;
        }

        public DomainResult SendEmployeeToBreak(EmployeeId employeeId, int durationMinutes = 30)
        {
            Employee? emp = World.GetEmployee(employeeId);
            if (emp == null || emp.State == EmployeeState.Resigned)
            {
                return DomainResult.Fail("EMPLOYEE_NOT_FOUND", $"Employee '{employeeId}' not found.");
            }

            EmployeeAiAndTaskSystem.ReleaseEmployeeTask(World, emp);
            emp.StartManualBreak(durationMinutes);
            _context.Emit(new EmployeeSentToBreakEvent(TotalGameMinutes, emp.Id, emp.DisplayName));
            return DomainResult.Ok();
        }

        public DomainResult GiveEmployeeRaise(EmployeeId employeeId, decimal percentIncrease = 0.10m)
        {
            Employee? emp = World.GetEmployee(employeeId);
            if (emp == null || emp.State == EmployeeState.Resigned)
            {
                return DomainResult.Fail("EMPLOYEE_NOT_FOUND", $"Employee '{employeeId}' not found.");
            }

            if (percentIncrease <= 0m || percentIncrease > 1.00m)
            {
                return DomainResult.Fail("INVALID_RAISE_PERCENT", "Raise percentage must be between 0% and 100%.");
            }

            Money oldSalary = emp.MonthlySalary;
            Money newSalary = Money.Of(oldSalary.Amount * (1m + percentIncrease), oldSalary.CurrencyCode);
            emp.AdjustSalary(newSalary);
            const float moraleBoost = 20f;
            emp.AdjustMorale(moraleBoost);
            _context.Emit(new EmployeeRaiseGivenEvent(TotalGameMinutes, emp.Id, emp.DisplayName, oldSalary, newSalary, moraleBoost));
            return DomainResult.Ok();
        }

        public DomainResult SetEmployeeShift(EmployeeId employeeId, int shiftStartMinuteOfDay, int shiftDurationMinutes = 480)
        {
            Employee? emp = World.GetEmployee(employeeId);
            if (emp == null || emp.State == EmployeeState.Resigned)
            {
                return DomainResult.Fail("EMPLOYEE_NOT_FOUND", $"Employee '{employeeId}' not found.");
            }

            emp.SetShift(shiftStartMinuteOfDay, shiftDurationMinutes);
            _context.Emit(new EmployeeShiftChangedEvent(
                TotalGameMinutes, emp.Id, emp.DisplayName, emp.ShiftStartMinuteOfDay, emp.ShiftDurationMinutes));
            return DomainResult.Ok();
        }

        public DomainResult PlaceFurniture(PlacedRoomId roomId, string itemKey)
        {
            PlacedRoom? room = World.FloorGrid.GetRoomById(roomId);
            if (room == null)
            {
                return DomainResult.Fail("ROOM_NOT_FOUND", $"Placed room '{roomId}' not found.");
            }

            FurnitureItemDefinition? item = Config.GetFurnitureItem(itemKey);
            if (item == null)
            {
                return DomainResult.Fail("FURNITURE_NOT_FOUND", $"Furniture item '{itemKey}' not found in catalog.");
            }

            if (item.Category != room.Category)
            {
                return DomainResult.Fail(
                    "FURNITURE_CATEGORY_MISMATCH",
                    $"'{item.DisplayName}' requires a {item.Category}, not {room.Category}.");
            }

            int existingCount = room.CountFurniture(item.Key);
            if (existingCount >= item.MaxPerRoom)
            {
                return DomainResult.Fail(
                    "FURNITURE_LIMIT_REACHED",
                    $"Maximum {item.MaxPerRoom}x '{item.DisplayName}' allowed per room.");
            }

            Money cost = Money.Of(item.CostEur, World.Hotel.CurrencyCode);
            if (World.Ledger.CurrentBalance < cost)
            {
                return DomainResult.Fail(
                    "INSUFFICIENT_FUNDS",
                    $"Need {cost} to install '{item.DisplayName}', have {World.Ledger.CurrentBalance}.");
            }

            room.AddFurniture(item.Key);
            if (cost.Amount > 0m)
            {
                EconomyAndAuditSystem.PostTransaction(
                    _context,
                    TransactionCategory.ConstructionCapEx,
                    -cost,
                    $"Installed {item.DisplayName}",
                    room.Id.Value);
            }

            _context.Emit(new FurniturePlacedEvent(TotalGameMinutes, room.Id, item.Key, item.DisplayName, cost));
            MentorMissionSystem.EvaluateActiveMission(_context);
            return DomainResult.Ok();
        }

        public DomainResult<Money> RemoveFurniture(PlacedRoomId roomId, string itemKey)
        {
            PlacedRoom? room = World.FloorGrid.GetRoomById(roomId);
            if (room == null)
            {
                return DomainResult<Money>.Fail("ROOM_NOT_FOUND", $"Placed room '{roomId}' not found.");
            }

            FurnitureItemDefinition? item = Config.GetFurnitureItem(itemKey);
            if (item == null)
            {
                return DomainResult<Money>.Fail("FURNITURE_NOT_FOUND", $"Furniture item '{itemKey}' not found in catalog.");
            }

            if (!room.RemoveFurniture(item.Key))
            {
                return DomainResult<Money>.Fail("FURNITURE_NOT_INSTALLED", $"'{item.DisplayName}' is not installed in this room.");
            }

            Money refund = Money.Of(item.CostEur, World.Hotel.CurrencyCode) * Config.DemolishRefundRatio;
            if (refund.Amount > 0m)
            {
                EconomyAndAuditSystem.PostTransaction(
                    _context,
                    TransactionCategory.DemolishRefund,
                    refund,
                    $"Removed {item.DisplayName} (50% refund)",
                    room.Id.Value);
            }

            _context.Emit(new FurnitureRemovedEvent(TotalGameMinutes, room.Id, item.Key, item.DisplayName, refund));
            return DomainResult<Money>.Ok(refund);
        }

        public DomainResult FireEmployee(EmployeeId employeeId)
        {
            Employee? emp = World.GetEmployee(employeeId);
            if (emp == null)
            {
                return DomainResult.Fail("EMPLOYEE_NOT_FOUND", $"Employee '{employeeId}' not found.");
            }

            EmployeeAiAndTaskSystem.ReleaseEmployeeTask(World, emp);
            World.RemoveEmployee(employeeId);
            _context.Emit(new EmployeeFiredEvent(TotalGameMinutes, employeeId));
            return DomainResult.Ok();
        }

        public DomainResult RefreshCandidates(bool chargeFee = true)
        {
            if (chargeFee && Config.CandidateRefreshFee > 0m)
            {
                Money fee = Money.Of(Config.CandidateRefreshFee, World.Hotel.CurrencyCode);
                EconomyAndAuditSystem.PostTransaction(
                    _context,
                    TransactionCategory.RecruitingFee,
                    -fee,
                    "Candidate pool refresh");
            }

            EmployeeAiAndTaskSystem.RefreshCandidatePool(_context);
            return DomainResult.Ok();
        }

        public DomainResult<Money> SetRoomTypeRate(RoomTypeId roomTypeId, decimal nightlyAmount)
        {
            RoomType? rt = World.GetRoomType(roomTypeId);
            if (rt == null)
            {
                return DomainResult<Money>.Fail("ROOM_TYPE_NOT_FOUND", $"RoomType '{roomTypeId}' not found.");
            }

            Money updated = rt.SetRate(nightlyAmount, Config.MinRateMultiplier, Config.MaxRateMultiplier);
            return DomainResult<Money>.Ok(updated);
        }

        public DomainResult SetMarketingTier(MarketingTier tier)
        {
            MarketingTierConfig cfg = Config.GetMarketingTierConfig(tier);
            bool unlocked = tier == MarketingTier.None ||
                            ((int)World.Hotel.CurrentTier >= (int)cfg.RequiredProgressionTier &&
                             World.Reputation.Score >= cfg.MinReputation);

            return World.Marketing.Activate(tier, unlocked);
        }

        public DomainResult<Loan> TakeLoan(LoanTier tier)
        {
            if (World.CountUnpaidLoans() >= Config.MaxConcurrentLoans)
            {
                return DomainResult<Loan>.Fail("LOAN_LIMIT_REACHED", $"Maximum {Config.MaxConcurrentLoans} concurrent loans reached.");
            }

            if (World.HasUnpaidLoanOfTier(tier))
            {
                return DomainResult<Loan>.Fail("LOAN_ALREADY_ACTIVE", $"An unpaid {tier} loan is already active.");
            }

            LoanTierConfig tierCfg = Config.GetLoanTierConfig(tier);
            if ((int)World.Hotel.CurrentTier < (int)tierCfg.RequiredProgressionTier ||
                World.Reputation.Score < tierCfg.MinReputation ||
                World.Hotel.ProfitableMonthsCount < tierCfg.MinProfitableMonths)
            {
                return DomainResult<Loan>.Fail("LOAN_LOCKED", $"Loan tier '{tier}' unlock requirements not met.");
            }

            DifficultyPresetConfig preset = Config.GetDifficultyPreset(World.Hotel.Difficulty);
            int lookbackMinDay = Math.Max(0, Clock.DayIndex - Config.Challenge.LoanCovenantLookbackDays);
            int priorRecentLoans = World.CountLoansOriginatedSince(lookbackMinDay);
            decimal covenantMult = 1m + (priorRecentLoans * Config.Challenge.LoanCovenantSurchargePerPriorLoan);
            decimal effectiveRate = decimal.Round(
                tierCfg.MonthlyInterestRate * preset.LoanInterestRateMultiplier * covenantMult,
                6,
                MidpointRounding.AwayFromZero);

            Money principal = Money.Of(tierCfg.Principal, World.Hotel.CurrencyCode);
            var loan = new Loan(
                _context.NextLoanId(),
                tier,
                principal,
                effectiveRate,
                tierCfg.TermMonths,
                Clock.CurrentDate);
            World.AddLoan(loan);

            EconomyAndAuditSystem.PostTransaction(
                _context,
                TransactionCategory.LoanDraw,
                principal,
                $"Loan draw ({tier})",
                loan.Id.Value);

            return DomainResult<Loan>.Ok(loan);
        }

        public DomainResult RepayLoan(LoanId loanId, decimal amount)
        {
            Loan? loan = World.GetLoan(loanId);
            if (loan == null)
            {
                return DomainResult.Fail("LOAN_NOT_FOUND", $"Loan '{loanId}' not found.");
            }

            Money payment = Money.Of(amount, World.Hotel.CurrencyCode);
            DomainResult result = loan.ApplyEarlyRepayment(payment);
            if (!result.IsSuccess)
            {
                return result;
            }

            EconomyAndAuditSystem.PostTransaction(
                _context,
                TransactionCategory.LoanRepayment,
                -payment,
                $"Early loan repayment ({loan.Tier})",
                loan.Id.Value);

            return DomainResult.Ok();
        }

        public DomainResult TriggerEmergencyRepair(UnitId unitId)
        {
            Unit? unit = World.GetUnit(unitId);
            if (unit == null)
            {
                return DomainResult.Fail("UNIT_NOT_FOUND", $"Unit '{unitId}' not found.");
            }

            if (unit.Maintenance == MaintenanceState.None)
            {
                return DomainResult.Fail("UNIT_NOT_DAMAGED", $"Unit '{unit.UnitNumber}' does not need repair.");
            }

            MaintenanceState oldState = unit.Maintenance;
            unit.ResetWear(0f);
            unit.SetMaintenance(MaintenanceState.None);
            RoomMaintenanceSystem.CancelPendingTaskForUnit(World, unit.Id, OperationalTaskType.MinorRepair);
            RoomMaintenanceSystem.CancelPendingTaskForUnit(World, unit.Id, OperationalTaskType.OutOfOrderRepair);

            if (Config.EmergencyRepairCost > 0m)
            {
                decimal cogMult = Config.GetDifficultyPreset(World.Hotel.Difficulty).CostOfGoodsMultiplier;
                decimal cost = decimal.Round(Config.EmergencyRepairCost * cogMult, 2, MidpointRounding.AwayFromZero);
                EconomyAndAuditSystem.PostTransaction(
                    _context,
                    TransactionCategory.EmergencyRepair,
                    Money.Of(-cost, World.Hotel.CurrencyCode),
                    $"Emergency repair ({unit.UnitNumber})",
                    unit.Id.Value);
            }

            _context.Emit(new RoomMaintenanceChangedEvent(TotalGameMinutes, unit.Id, oldState, MaintenanceState.None));
            return DomainResult.Ok();
        }

        public DomainResult<Reservation> CreateReservation(
            Guest guest,
            UnitId unitId,
            GameDate checkInDate,
            GameDate checkOutDate)
        {
            if (guest is null) throw new ArgumentNullException(nameof(guest));
            Unit? unit = World.GetUnit(unitId);
            if (unit == null)
            {
                return DomainResult<Reservation>.Fail("UNIT_NOT_FOUND", $"Unit '{unitId}' not found.");
            }

            RoomType? rt = World.GetRoomType(unit.RoomTypeId);
            if (rt == null)
            {
                return DomainResult<Reservation>.Fail("ROOM_TYPE_NOT_FOUND", $"RoomType '{unit.RoomTypeId}' not found.");
            }

            DomainResult validation = ReservationConflictChecker.ValidateAssignment(
                World.ActiveReservations, unit, checkInDate, checkOutDate, guest.PartySize);
            if (!validation.IsSuccess)
            {
                return DomainResult<Reservation>.Fail(validation.ErrorCode!, validation.ErrorMessage!);
            }

            if (World.GetGuest(guest.Id) == null)
            {
                World.AddGuest(guest);
            }

            var res = new Reservation(
                _context.NextReservationId(),
                guest.Id,
                rt.Id,
                unit.Id,
                checkInDate,
                checkOutDate,
                guest.PartySize,
                rt.PlayerNightlyRate,
                TotalGameMinutes);

            World.AddReservation(res);
            _context.Emit(new ReservationCreatedEvent(TotalGameMinutes, res.Id, unit.Id, guest.Segment));
            return DomainResult<Reservation>.Ok(res);
        }

        public DomainResult CancelReservation(ReservationId reservationId)
        {
            Reservation? res = World.GetReservation(reservationId);
            if (res == null)
            {
                return DomainResult.Fail("RESERVATION_NOT_FOUND", $"Reservation '{reservationId}' not found.");
            }

            if (res.Status != ReservationStatus.Confirmed)
            {
                return DomainResult.Fail("RESERVATION_NOT_CANCELABLE", $"Cannot cancel reservation in status '{res.Status}'.");
            }

            res.Cancel();
            World.RemoveFromActiveReservations(res.Id);
            _context.Emit(new ReservationCanceledEvent(TotalGameMinutes, res.Id));
            return DomainResult.Ok();
        }

        /// <summary>Checks in a Confirmed reservation immediately (useful for tests/application commands).</summary>
        public DomainResult<Stay> CheckInNow(ReservationId reservationId, int waitMinutes = 0, bool unreadyDelay = false)
        {
            Reservation? res = World.GetReservation(reservationId);
            if (res == null) return DomainResult<Stay>.Fail("RESERVATION_NOT_FOUND", $"Reservation '{reservationId}' not found.");
            if (res.Status != ReservationStatus.Confirmed) return DomainResult<Stay>.Fail("INVALID_STATUS", $"Reservation is '{res.Status}'.");
            if (!res.AssignedUnitId.HasValue) return DomainResult<Stay>.Fail("NO_UNIT", "Reservation has no assigned unit.");

            Unit? unit = World.GetUnit(res.AssignedUnitId.Value);
            if (unit == null) return DomainResult<Stay>.Fail("UNIT_NOT_FOUND", "Assigned unit not found.");

            unit.MarkOccupied(res.Id);
            res.MarkInHouse();
            var stay = new Stay(_context.NextStayId(), res.Id, unit.Id, TotalGameMinutes, waitMinutes, unreadyDelay, unit.Condition);
            World.AddStay(stay);
            _context.Emit(new GuestCheckedInEvent(TotalGameMinutes, res.Id, stay.Id, unit.Id));
            return DomainResult<Stay>.Ok(stay);
        }

        /// <summary>Checks out an InHouse reservation immediately and runs full INV-12 side effects (Dirty, Cleaning task, Satisfaction, Reputation EMA, Review, GuestCheckedOutEvent).</summary>
        public DomainResult CheckOutNow(ReservationId reservationId, Employee? receptionist = null)
        {
            _context.PendingCheckOuts.Clear();
            DomainResult res = ReservationLifecycleSystem.ExecuteCheckOut(_context, reservationId, receptionist);
            if (!res.IsSuccess)
            {
                return res;
            }

            _context.NightAuditTriggeredThisTick = false;
            _context.MonthlyCycleTriggeredThisTick = false;
            _reputationSystem.Tick(_context);
            _context.PendingCheckOuts.Clear();
            return DomainResult.Ok();
        }

        // ─────────────────────────────────────────────────────────────────────
        // Wave I Challenge, Rival Counterplay, Renovation & Compliance Commands
        // ─────────────────────────────────────────────────────────────────────

        public DomainResult MatchRivalRate(string rivalId)
            => RivalCompetitionSystem.MatchRivalRate(_context, rivalId);

        public DomainResult LaunchCounterPromo(string rivalId)
            => RivalCompetitionSystem.LaunchCounterPromo(_context, rivalId);

        public DomainResult PayRetentionBonus(EmployeeId employeeId)
            => RivalCompetitionSystem.PayRetentionBonus(_context, employeeId);

        public DomainResult ResolveInspectionViolation(Guid violationId)
            => MacroAndComplianceSystem.ResolveViolation(_context, violationId);

        public DomainResult<Money> RenovateRoom(PlacedRoomId roomId)
        {
            PlacedRoom? room = World.FloorGrid.GetRoomById(roomId);
            if (room == null)
            {
                return DomainResult<Money>.Fail("ROOM_NOT_FOUND", $"Placed room '{roomId}' not found.");
            }

            Unit? unit = room.LinkedUnitId.HasValue ? World.GetUnit(room.LinkedUnitId.Value) : null;
            if (unit == null)
            {
                return DomainResult<Money>.Fail("ROOM_NOT_RENOVATABLE", "Only guest rooms linked to a unit can be renovated.");
            }

            DifficultyPresetConfig preset = Config.GetDifficultyPreset(World.Hotel.Difficulty);
            decimal quoteAmount = ComputeRenovationQuote(Config, preset, unit, Clock.DayIndex);
            Money cost = Money.Of(quoteAmount, World.Hotel.CurrencyCode);
            if (World.Ledger.CurrentBalance < cost)
            {
                return DomainResult<Money>.Fail("INSUFFICIENT_FUNDS", $"Need {cost} to renovate room {unit.UnitNumber}, have {World.Ledger.CurrentBalance}.");
            }

            MaintenanceState oldState = unit.Maintenance;
            unit.MarkRenovated(Clock.DayIndex, Config.Challenge.RenovationBoostDays);
            RoomMaintenanceSystem.CancelPendingTaskForUnit(World, unit.Id, OperationalTaskType.MinorRepair);
            RoomMaintenanceSystem.CancelPendingTaskForUnit(World, unit.Id, OperationalTaskType.OutOfOrderRepair);

            if (cost.Amount > 0m)
            {
                EconomyAndAuditSystem.PostTransaction(
                    _context,
                    TransactionCategory.RenovationCapEx,
                    -cost,
                    $"Renovated room {unit.UnitNumber}",
                    room.Id.Value);
                World.Hotel.AddRenovationSpend(cost.Amount);
            }

            if (oldState != unit.Maintenance)
            {
                _context.Emit(new RoomMaintenanceChangedEvent(TotalGameMinutes, unit.Id, oldState, unit.Maintenance));
            }

            _context.Emit(new RoomRenovatedEvent(TotalGameMinutes, room.Id, unit.Id, cost, unit.RenovatedUntilDay + 1));
            return DomainResult<Money>.Ok(cost);
        }

        public static decimal ComputeRenovationQuote(BalanceConfig cfg, DifficultyPresetConfig preset, Unit? unit, int dayIndex)
        {
            if (unit == null) return 0m;
            int ageMonths = Math.Max(0, dayIndex / 30);
            decimal ageMult = 1m + (cfg.Challenge.RenovationAgeStepPer30Days * ageMonths);
            decimal raw = cfg.Challenge.RenovationBaseCost + ((decimal)unit.WearLevel * cfg.Challenge.RenovationPerWearPointCost);
            return decimal.Round(raw * ageMult * preset.CostOfGoodsMultiplier, 2, MidpointRounding.AwayFromZero);
        }

        // ─────────────────────────────────────────────────────────────────────
        // Wave G+H Command Helpers
        // ─────────────────────────────────────────────────────────────────────

        public DomainResult SetStaffPolicy(StaffPolicySettings policy)
        {
            if (policy is null)
            {
                return DomainResult.Fail("INVALID_POLICY", "Staff policy settings cannot be null.");
            }

            World.SetStaffPolicy(policy);
            _context.Emit(new StaffPolicyChangedEvent(
                TotalGameMinutes,
                World.StaffPolicy.BreakFatigueThreshold,
                World.StaffPolicy.PressureLevel,
                World.StaffPolicy.AutoBreakEnabled));
            return DomainResult.Ok();
        }

        public DomainResult SetOtaShare(float otaSharePercent)
        {
            World.SetOtaSharePercent(otaSharePercent);
            _context.Emit(new ChannelMixChangedEvent(TotalGameMinutes, World.OtaSharePercent));
            return DomainResult.Ok();
        }

        public DomainResult ResolveIncident(Guid incidentId, IncidentResponse response)
        {
            DomainResult res = IncidentSystem.ResolveIncident(_context, incidentId, response);
            if (res.IsSuccess)
            {
                MentorMissionSystem.EvaluateActiveMission(_context);
            }
            return res;
        }

        public void EvaluateMentorMissions()
        {
            MentorMissionSystem.EvaluateActiveMission(_context);
        }

        public DomainResult<MentorMissionDefinition> ClaimMentorMissionReward(string missionId)
        {
            MentorMissionDefinition? def = MentorMissionCatalog.FindById(missionId);
            if (def == null)
            {
                return DomainResult<MentorMissionDefinition>.Fail("MISSION_NOT_FOUND", $"Mentor mission '{missionId}' not found.");
            }

            MentorMissionSystem.EvaluateActiveMission(_context);

            if (World.MentorMissions.IsClaimed(def.Id))
            {
                return DomainResult<MentorMissionDefinition>.Fail("MISSION_ALREADY_CLAIMED", $"Mentor mission '{def.Id}' reward was already claimed.");
            }

            MentorMissionDefinition? active = World.MentorMissions.GetActiveMission();
            if (active == null || !string.Equals(active.Id, def.Id, StringComparison.Ordinal))
            {
                return DomainResult<MentorMissionDefinition>.Fail("MISSION_NOT_ACTIVE", $"Mentor mission '{def.Id}' is not the active mission.");
            }

            if (!World.MentorMissions.IsCompleted(def.Id))
            {
                return DomainResult<MentorMissionDefinition>.Fail("MISSION_NOT_COMPLETED", $"Mentor mission '{def.Title}' is not completed yet.");
            }

            World.MentorMissions.MarkClaimed(def.Id);

            if (def.CashReward > 0m)
            {
                EconomyAndAuditSystem.PostTransaction(
                    _context,
                    TransactionCategory.MissionReward,
                    Money.Of(def.CashReward, World.Hotel.CurrencyCode),
                    $"Mentor grant: {def.Title}");
            }

            if (def.PrestigeReward > 0)
            {
                World.AddPrestigePoints(def.PrestigeReward);
            }

            _context.Emit(new MentorMissionClaimedEvent(
                TotalGameMinutes,
                def.Id,
                def.Title,
                def.CashReward,
                def.PrestigeReward));

            MentorMissionSystem.EvaluateActiveMission(_context);
            return DomainResult<MentorMissionDefinition>.Ok(def);
        }

        public HotelIncident? SpawnIncidentForTest(ReservationId reservationId, IncidentType? type = null, int? severity = null)
        {
            Reservation? res = World.GetReservation(reservationId);
            if (res == null) return null;
            return IncidentSystem.SpawnIncidentForReservation(_context, res, type, severity);
        }

        public DomainResult<RoomBlueprint> SaveRoomTemplate(PlacedRoomId roomId, string name)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                return DomainResult<RoomBlueprint>.Fail("INVALID_TEMPLATE_NAME", "Template name cannot be empty.");
            }

            PlacedRoom? room = World.FloorGrid.GetRoomById(roomId);
            if (room == null)
            {
                return DomainResult<RoomBlueprint>.Fail("ROOM_NOT_FOUND", $"Placed room '{roomId}' not found.");
            }

            decimal furnitureCost = 0m;
            for (int i = 0; i < room.InstalledFurnitureKeys.Count; i++)
            {
                FurnitureItemDefinition? item = Config.GetFurnitureItem(room.InstalledFurnitureKeys[i]);
                if (item != null) furnitureCost += item.CostEur;
            }

            var bp = new RoomBlueprint(
                Guid.NewGuid(),
                name,
                room.Category,
                room.RoomTypeId,
                room.Bounds.Width,
                room.Bounds.Height,
                room.InstalledFurnitureKeys,
                room.BuildCostPaid.Amount + furnitureCost);

            World.RoomTemplates.Add(bp);
            _context.Emit(new RoomTemplateSavedEvent(TotalGameMinutes, bp.Id, bp.Name, bp.Category));
            return DomainResult<RoomBlueprint>.Ok(bp);
        }

        public DomainResult DeleteRoomTemplate(Guid templateId)
        {
            return World.RemoveRoomTemplate(templateId)
                ? DomainResult.Ok()
                : DomainResult.Fail("TEMPLATE_NOT_FOUND", $"Room template '{templateId}' not found.");
        }

        public DomainResult RestorePlacedRoomExact(
            PlacedRoomId roomId,
            RoomCategory category,
            RoomTypeId? roomTypeId,
            UnitId? linkedUnitId,
            RoomRect bounds,
            IReadOnlyList<DoorPlacement> doors,
            Money buildCostPaid,
            GridCoord workAnchorTile,
            IReadOnlyList<string> installedFurnitureKeys,
            Money cashDelta)
        {
            RoomSizeSpec minSize;
            if (category == RoomCategory.GuestRoom && roomTypeId.HasValue)
            {
                RoomType? rt = World.GetRoomType(roomTypeId.Value);
                minSize = rt?.MinSize ?? new RoomSizeSpec(1, 1);
            }
            else
            {
                RoomCategoryCostConfig catCfg = Config.GetCategoryCostConfig(category);
                minSize = new RoomSizeSpec(catCfg.MinWidth, catCfg.MinHeight);
            }

            DomainResult<PlacedRoom> placed = World.FloorGrid.PlaceRoom(
                roomId, category, bounds, minSize, doors, buildCostPaid, roomTypeId, linkedUnitId, workAnchorTile);
            if (!placed.IsSuccess || placed.Value == null)
            {
                return DomainResult.Fail(placed.ErrorCode ?? "UNDO_RESTORE_FAILED", placed.ErrorMessage ?? "Failed to restore room.");
            }

            PlacedRoom room = placed.Value;
            if (installedFurnitureKeys != null)
            {
                for (int i = 0; i < installedFurnitureKeys.Count; i++)
                {
                    room.AddFurniture(installedFurnitureKeys[i]);
                }
            }

            if (linkedUnitId.HasValue)
            {
                Unit? unit = World.GetUnit(linkedUnitId.Value);
                unit?.AssignPlacedRoom(room.Id, room.IsConnectedToReception);
            }

            if (cashDelta.Amount != 0m)
            {
                TransactionCategory cat = cashDelta.Amount >= 0m ? TransactionCategory.DemolishRefund : TransactionCategory.ConstructionCapEx;
                EconomyAndAuditSystem.PostTransaction(_context, cat, cashDelta, $"Undo/Redo {category}", room.Id.Value);
            }

            Navigation.EnsureCacheValid(World.FloorGrid);
            _context.Emit(new RoomPlacedEvent(TotalGameMinutes, room.Id, room.Category, room.LinkedUnitId));
            RoomMaintenanceSystem.SyncUnitConnectivity(_context);
            return DomainResult.Ok();
        }

        public DomainResult RemovePlacedRoomExact(PlacedRoomId roomId, Money cashDelta)
        {
            PlacedRoom? existing = World.FloorGrid.GetRoomById(roomId);
            if (existing == null)
            {
                return DomainResult.Fail("ROOM_NOT_FOUND", $"Placed room '{roomId}' not found.");
            }

            Unit? linkedUnit = existing.LinkedUnitId.HasValue ? World.GetUnit(existing.LinkedUnitId.Value) : null;
            bool occupied = linkedUnit != null && linkedUnit.IsOccupied;

            DomainResult<PlacedRoom> removed = World.FloorGrid.DemolishRoom(roomId, isLinkedUnitOccupied: occupied);
            if (!removed.IsSuccess)
            {
                return DomainResult.Fail(removed.ErrorCode ?? "UNDO_DEMOLISH_FAILED", removed.ErrorMessage ?? "Failed to remove room.");
            }

            linkedUnit?.UnassignPlacedRoom();

            if (cashDelta.Amount != 0m)
            {
                TransactionCategory cat = cashDelta.Amount >= 0m ? TransactionCategory.DemolishRefund : TransactionCategory.ConstructionCapEx;
                EconomyAndAuditSystem.PostTransaction(_context, cat, cashDelta, $"Undo/Redo remove {existing.Category}", existing.Id.Value);
            }

            Navigation.EnsureCacheValid(World.FloorGrid);
            _context.Emit(new RoomDemolishedEvent(TotalGameMinutes, existing.Id, existing.Category, cashDelta.Amount > 0m ? cashDelta : Money.Zero(World.Hotel.CurrencyCode)));
            RoomMaintenanceSystem.SyncUnitConnectivity(_context);
            return DomainResult.Ok();
        }

        public DomainResult AddFurnitureExact(PlacedRoomId roomId, string itemKey, Money cashDelta)
        {
            PlacedRoom? room = World.FloorGrid.GetRoomById(roomId);
            FurnitureItemDefinition? item = Config.GetFurnitureItem(itemKey);
            if (room == null || item == null)
            {
                return DomainResult.Fail("UNDO_FURNITURE_FAILED", "Room or furniture item not found.");
            }

            room.AddFurniture(item.Key);
            if (cashDelta.Amount != 0m)
            {
                TransactionCategory cat = cashDelta.Amount >= 0m ? TransactionCategory.DemolishRefund : TransactionCategory.ConstructionCapEx;
                EconomyAndAuditSystem.PostTransaction(_context, cat, cashDelta, $"Undo/Redo install {item.DisplayName}", room.Id.Value);
            }

            _context.Emit(new FurniturePlacedEvent(TotalGameMinutes, room.Id, item.Key, item.DisplayName, cashDelta.Amount < 0m ? -cashDelta : Money.Zero(World.Hotel.CurrencyCode)));
            return DomainResult.Ok();
        }

        public DomainResult RemoveFurnitureExact(PlacedRoomId roomId, string itemKey, Money cashDelta)
        {
            PlacedRoom? room = World.FloorGrid.GetRoomById(roomId);
            FurnitureItemDefinition? item = Config.GetFurnitureItem(itemKey);
            if (room == null || item == null)
            {
                return DomainResult.Fail("UNDO_FURNITURE_FAILED", "Room or furniture item not found.");
            }

            if (!room.RemoveFurniture(item.Key))
            {
                return DomainResult.Fail("FURNITURE_NOT_INSTALLED", $"'{item.DisplayName}' is not installed.");
            }

            if (cashDelta.Amount != 0m)
            {
                TransactionCategory cat = cashDelta.Amount >= 0m ? TransactionCategory.DemolishRefund : TransactionCategory.ConstructionCapEx;
                EconomyAndAuditSystem.PostTransaction(_context, cat, cashDelta, $"Undo/Redo remove {item.DisplayName}", room.Id.Value);
            }

            _context.Emit(new FurnitureRemovedEvent(TotalGameMinutes, room.Id, item.Key, item.DisplayName, cashDelta.Amount > 0m ? cashDelta : Money.Zero(World.Hotel.CurrencyCode)));
            return DomainResult.Ok();
        }

        public void PostLedgerEntry(TransactionCategory category, Money signedAmount, string description, Guid? referenceId = null)
        {
            EconomyAndAuditSystem.PostTransaction(_context, category, signedAmount, description, referenceId);
        }

        private Unit? FindUnplacedUnitOfType(RoomTypeId roomTypeId)
        {
            for (int i = 0; i < World.SortedUnits.Count; i++)
            {
                Unit u = World.SortedUnits[i];
                if (u.RoomTypeId == roomTypeId && !u.PlacedRoomId.HasValue)
                {
                    return u;
                }
            }

            return null;
        }
    }
}
