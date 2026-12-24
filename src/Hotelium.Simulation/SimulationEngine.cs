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
using Hotelium.Domain.Reservations;
using Hotelium.Domain.Rooms;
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
            _systems = new ISimulationSystem[]
            {
                new ScheduledEventDispatchSystem(),
                new MarketAndDemandSystem(),
                new ReservationLifecycleSystem(),
                new RoomMaintenanceSystem(),
                new EmployeeAiAndTaskSystem(),
                new EconomyAndAuditSystem(),
                new ReputationAndProgressionSystem(),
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
            if (seedStartingCash && config.StartingCash > 0m)
            {
                EconomyAndAuditSystem.PostTransaction(
                    context,
                    TransactionCategory.LoanDraw,
                    Money.Of(config.StartingCash, hotel.CurrencyCode),
                    "Opening capital",
                    businessDay: clock.CurrentDate);
            }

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
            world.RebuildIndices();

            var navigation = new GridNavigationService();
            navigation.EnsureCacheValid(world.FloorGrid);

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
                ScheduledEvents = eventDtos
            };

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
                simDto);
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
            bool chargeCost = true)
        {
            RoomSizeSpec minSize;
            Money buildCost;
            RoomType? guestRoomType = null;
            string currency = World.Hotel.CurrencyCode;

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
                buildCost = guestRoomType.CalculateBuildCost(bounds);
            }
            else
            {
                RoomCategoryCostConfig catCfg = Config.GetCategoryCostConfig(category);
                if ((int)catCfg.UnlockTier > (int)World.Hotel.CurrentTier)
                {
                    return DomainResult<PlacedRoom>.Fail("ROOM_CATEGORY_LOCKED", $"Room category '{category}' requires {catCfg.UnlockTier}.");
                }

                minSize = new RoomSizeSpec(catCfg.MinWidth, catCfg.MinHeight);
                buildCost = Money.Of((catCfg.CostPerTile * bounds.Area) + catCfg.FixtureKitCost, currency);
            }

            if (chargeCost && World.Ledger.CurrentBalance < buildCost)
            {
                return DomainResult<PlacedRoom>.Fail("INSUFFICIENT_FUNDS", $"Need {buildCost} to build {category}, have {World.Ledger.CurrentBalance}.");
            }

            // Validate grid placement before allocating or mutating any Unit slot.
            DomainResult preValidation = World.FloorGrid.ValidatePlacement(category, bounds, minSize, doors, roomTypeId);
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
                roomId, category, bounds, minSize, doors, buildCost, roomTypeId, linkedUnitId, workAnchorTile);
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
            if ((int)World.Hotel.CurrentTier < (int)ProgressionTier.Tier3CityHotel)
            {
                return DomainResult.Fail("EXPANSION_LOCKED", "Grid expansion requires Tier 3 (City Hotel).");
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
            Money salary = monthlySalary ?? EmployeeAiAndTaskSystem.CalculateSalaryForSkill(
                Config,
                Config.GetStaffRoleConfig(role).BaseMonthlySalary,
                skill,
                World.Hotel.CurrencyCode);

            Navigation.EnsureCacheValid(World.FloorGrid);
            GridCoord spawnTile = startTile
                ?? Navigation.PrimaryReception?.WorkAnchorTile
                ?? World.FloorGrid.EntranceTile;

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
            _context.Emit(new EmployeeHiredEvent(TotalGameMinutes, emp.Id, emp.Role));
            return DomainResult<Employee>.Ok(emp);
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

            Money principal = Money.Of(tierCfg.Principal, World.Hotel.CurrencyCode);
            var loan = new Loan(
                _context.NextLoanId(),
                tier,
                principal,
                tierCfg.MonthlyInterestRate,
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
                EconomyAndAuditSystem.PostTransaction(
                    _context,
                    TransactionCategory.EmergencyRepair,
                    Money.Of(-Config.EmergencyRepairCost, World.Hotel.CurrencyCode),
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

            var repSystem = (ReputationAndProgressionSystem)_systems[6];
            _context.NightAuditTriggeredThisTick = false;
            _context.MonthlyCycleTriggeredThisTick = false;
            repSystem.Tick(_context);
            _context.PendingCheckOuts.Clear();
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
