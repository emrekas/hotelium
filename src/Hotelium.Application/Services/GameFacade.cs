using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Json;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Hotelium.Application.Abstractions;
using Hotelium.Application.Commands;
using Hotelium.Application.Common;
using Hotelium.Application.Events;
using Hotelium.Application.Queries;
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
using Hotelium.Simulation;
using Hotelium.Simulation.Clock;
using Hotelium.Simulation.State;

namespace Hotelium.Application.Services
{
    /// <summary>
    /// Concrete <see cref="IGameApplicationService"/> coordinating providers, offline cache,
    /// persistence, event bus, command journal, autosaves, and SimulationEngine.
    /// </summary>
    public sealed class GameFacade : IGameApplicationService, IDisposable
    {
        private const int MaxEventLogEntries = 250;

        private IHotelDataProvider _dataProvider;
        private readonly IPropertySnapshotCache _snapshotCache;
        private readonly ISaveRepository _saveRepository;
        private readonly IGameConfigLoader _configLoader;
        private readonly IGameEventBus _eventBus;
        private readonly Func<DateTimeOffset> _utcNow;
        private readonly List<EventLogEntryDto> _eventLog = new List<EventLogEntryDto>();
        private readonly BuildUndoStack _buildUndoStack = new BuildUndoStack();

        private BalanceConfig? _activeConfig;
        private SimulationEngine? _engine;
        private PropertySnapshot? _lastSnapshot;
        private ulong _lastSeed = 42UL;
        private SimulationSpeed _lastNonZeroSpeed = SimulationSpeed.Normal1x;
        private long _nextLogSeq = 1;
        private bool _disposed;

        public IGameEventBus Events => _eventBus;
        public CommandJournal Journal { get; }
        public AutosaveCoordinator Autosave { get; }
        public bool HasActiveGame => _engine != null;
        public string ActiveProviderName => _dataProvider.ProviderName;
        public SaveRecoveryInfoDto? LastLoadFailure { get; private set; }
        public string GameVersion { get; set; } = "0.1.0";

        public GameFacade(
            IHotelDataProvider dataProvider,
            IPropertySnapshotCache snapshotCache,
            ISaveRepository saveRepository,
            IGameConfigLoader configLoader,
            IGameEventBus? eventBus = null,
            BalanceConfig? preloadedConfig = null,
            int autosaveDayInterval = 1,
            bool enableAutosave = true,
            bool enableCommandJournal = true,
            Func<DateTimeOffset>? utcNow = null)
        {
            _dataProvider = dataProvider ?? throw new ArgumentNullException(nameof(dataProvider));
            _snapshotCache = snapshotCache ?? throw new ArgumentNullException(nameof(snapshotCache));
            _saveRepository = saveRepository ?? throw new ArgumentNullException(nameof(saveRepository));
            _configLoader = configLoader ?? throw new ArgumentNullException(nameof(configLoader));
            _eventBus = eventBus ?? new InProcessGameEventBus();
            _activeConfig = preloadedConfig;
            _utcNow = utcNow ?? (() => DateTimeOffset.UtcNow);

            Journal = new CommandJournal(enableCommandJournal);
            Autosave = new AutosaveCoordinator(
                _eventBus,
                (slot, display, ct) => SaveGameInternalAsync(slot, display, isAutosave: true, emitFailureEvent: false, ct),
                dayInterval: autosaveDayInterval,
                saveOnMonthlyCycle: true,
                saveOnTierUnlock: true,
                isEnabled: enableAutosave);
        }

        public void SetDataProvider(IHotelDataProvider provider)
        {
            _dataProvider = provider ?? throw new ArgumentNullException(nameof(provider));
        }

        public void SetActiveConfig(BalanceConfig config)
        {
            if (config is null) throw new ArgumentNullException(nameof(config));
            DomainResult validation = config.Validate();
            if (!validation.IsSuccess)
            {
                throw new ArgumentException($"Invalid BalanceConfig: {validation.ErrorMessage}", nameof(config));
            }

            _activeConfig = config;
        }

        public CommandResult ReloadBalanceConfig(string? overrideFilePath = null)
        {
            ConfigLoadResult loaded = _configLoader.Load(overrideFilePath);
            if (!loaded.IsSuccess || loaded.Config == null)
            {
                return CommandResult.Fail("CONFIG_LOAD_FAILED", loaded.ErrorMessage ?? "Failed to load balance config.");
            }

            _activeConfig = loaded.Config;
            return CommandResult.Ok();
        }

        // ─────────────────────────────────────────────────────────────────────
        // Provider & Import
        // ─────────────────────────────────────────────────────────────────────

        public async Task<CommandResult<ProviderConnectionStatus>> TestProviderConnectionAsync(
            CancellationToken cancellationToken = default)
        {
            ProviderResult<ProviderConnectionStatus> res = await _dataProvider
                .TestConnectionAsync(cancellationToken)
                .ConfigureAwait(false);

            return res.IsSuccess && res.Value != null
                ? CommandResult<ProviderConnectionStatus>.Ok(res.Value)
                : CommandResult<ProviderConnectionStatus>.Fail(
                    $"PROVIDER_{res.ErrorKind.ToString().ToUpperInvariant()}",
                    res.Message ?? "Provider connection test failed.");
        }

        public async Task<CommandResult<IReadOnlyList<PropertySummaryDto>>> BrowsePropertiesAsync(
            PropertyBrowserFilter? filter = null,
            CancellationToken cancellationToken = default)
        {
            ProviderResult<IReadOnlyList<PropertySummaryDto>> res = await _dataProvider
                .BrowsePropertiesAsync(filter ?? new PropertyBrowserFilter(), cancellationToken)
                .ConfigureAwait(false);

            return res.IsSuccess && res.Value != null
                ? CommandResult<IReadOnlyList<PropertySummaryDto>>.Ok(res.Value)
                : CommandResult<IReadOnlyList<PropertySummaryDto>>.Fail(
                    $"PROVIDER_{res.ErrorKind.ToString().ToUpperInvariant()}",
                    res.Message ?? "Failed to browse properties.");
        }

        public async Task<CommandResult<PropertySnapshot>> ImportPropertyAsync(
            ImportPropertyCommand command,
            CancellationToken cancellationToken = default)
        {
            if (command is null) throw new ArgumentNullException(nameof(command));
            if (string.IsNullOrWhiteSpace(command.ExternalPropertyId))
            {
                return CommandResult<PropertySnapshot>.Fail("INVALID_PROPERTY_ID", "ExternalPropertyId cannot be empty.");
            }

            ProviderResult<PropertySnapshot> fetched = await _dataProvider
                .GetPropertySnapshotAsync(command.ExternalPropertyId, command.Options, cancellationToken)
                .ConfigureAwait(false);

            if (!fetched.IsSuccess || fetched.Value == null)
            {
                return CommandResult<PropertySnapshot>.Fail(
                    $"PROVIDER_{fetched.ErrorKind.ToString().ToUpperInvariant()}",
                    fetched.Message ?? "Failed to import property snapshot.");
            }

            PropertySnapshot snapshot = fetched.Value;
            SaveOperationResult cached = await _snapshotCache
                .SaveAsync(snapshot, cancellationToken)
                .ConfigureAwait(false);

            if (!cached.IsSuccess)
            {
                return CommandResult<PropertySnapshot>.Fail(
                    cached.ErrorCode ?? "CACHE_WRITE_FAILED",
                    cached.ErrorMessage ?? "Failed to cache imported property snapshot.");
            }

            _eventBus.Publish(new PropertyCachedEvent(snapshot.ProviderName, snapshot.ExternalPropertyId, snapshot.Name));
            AppendLog(0, nameof(PropertyCachedEvent), $"Cached property '{snapshot.Name}' ({snapshot.ExternalPropertyId}).");
            return CommandResult<PropertySnapshot>.Ok(snapshot);
        }

        public IReadOnlyList<CachedPropertySummaryDto> ListCachedProperties()
            => _snapshotCache.ListCachedProperties();

        public async Task<CommandResult<PropertySnapshot>> LoadCachedPropertyAsync(
            string providerName,
            string externalPropertyId,
            CancellationToken cancellationToken = default)
        {
            CacheLoadResult loaded = await _snapshotCache
                .LoadAsync(providerName, externalPropertyId, cancellationToken)
                .ConfigureAwait(false);

            if (!loaded.IsSuccess || loaded.Snapshot == null)
            {
                return CommandResult<PropertySnapshot>.Fail(
                    $"CACHE_{loaded.Status.ToString().ToUpperInvariant()}",
                    loaded.ErrorMessage ?? "Failed to load cached property snapshot.");
            }

            return CommandResult<PropertySnapshot>.Ok(loaded.Snapshot);
        }

        // ─────────────────────────────────────────────────────────────────────
        // Game Lifecycle
        // ─────────────────────────────────────────────────────────────────────

        public CommandResult StartNewGameFromSnapshot(
            PropertySnapshot snapshot,
            ulong seed = 42UL,
            PropertyStartMode? startMode = null,
            SimulationSpeed initialSpeed = SimulationSpeed.Normal1x,
            bool includeStarterTeam = true,
            bool seedOpeningArrivals = true,
            DifficultyPreset difficulty = DifficultyPreset.Normal)
        {
            if (snapshot is null)
            {
                return CommandResult.Fail("INVALID_SNAPSHOT", "PropertySnapshot cannot be null.");
            }

            CommandResult<BalanceConfig> cfgRes = EnsureConfigLoaded();
            if (!cfgRes.IsSuccess || cfgRes.Value == null)
            {
                return CommandResult.Fail(cfgRes.ErrorCode ?? "CONFIG_LOAD_FAILED", cfgRes.ErrorMessage ?? "Failed to load balance config.");
            }

            BalanceConfig config = cfgRes.Value;
            PropertyStartMode resolvedMode = startMode ?? config.DefaultStartMode;

            SimulationEngine engine = GameSessionFactory.CreateFromSnapshot(
                snapshot,
                config,
                seed,
                resolvedMode,
                initialSpeed,
                includeStarterTeam,
                seedOpeningArrivals,
                difficulty);

            _engine = engine;
            _lastSnapshot = snapshot;
            _lastSeed = seed;
            _lastNonZeroSpeed = initialSpeed == SimulationSpeed.Paused ? SimulationSpeed.Normal1x : initialSpeed;
            LastLoadFailure = null;
            _eventLog.Clear();
            _nextLogSeq = 1;
            Journal.Clear();
            _buildUndoStack.Clear();

            DrainAndPublishEvents(engine);
            _eventBus.Publish(new GameStartedEvent(engine.World.Hotel.Id, engine.World.Hotel.Name, resolvedMode, seed));
            AppendLog(engine.TotalGameMinutes, nameof(GameStartedEvent), $"Started '{engine.World.Hotel.Name}' ({resolvedMode}, seed {seed}).");

            var ok = CommandResult.Ok();
            Journal.Record(engine.TotalGameMinutes, nameof(StartNewGameFromSnapshot), new { snapshot.ProviderName, snapshot.ExternalPropertyId, seed, resolvedMode }, ok);
            return ok;
        }

        public async Task<CommandResult> StartNewGameAsync(
            StartNewGameCommand command,
            CancellationToken cancellationToken = default)
        {
            if (command is null) throw new ArgumentNullException(nameof(command));

            CommandResult<PropertySnapshot> cached = await LoadCachedPropertyAsync(
                command.ProviderName,
                command.ExternalPropertyId,
                cancellationToken).ConfigureAwait(false);

            if (!cached.IsSuccess || cached.Value == null)
            {
                return CommandResult.Fail(cached.ErrorCode ?? "CACHE_NOT_FOUND", cached.ErrorMessage ?? "Cached property not found.");
            }

            return StartNewGameFromSnapshot(cached.Value, command.Seed, command.StartMode, command.InitialSpeed, command.IncludeStarterTeam, command.SeedOpeningArrivals, command.Difficulty);
        }

        public CommandResult RestartProperty(RestartPropertyCommand? command = null)
        {
            PropertySnapshot? snapshot = _lastSnapshot;
            if (snapshot == null && _engine != null)
            {
                snapshot = ReconstructSnapshotFromEngine(_engine);
            }

            if (snapshot == null)
            {
                return CommandResult.Fail("NO_PROPERTY_SNAPSHOT", "No active or cached property snapshot is available to restart.");
            }

            ulong seed = command?.NewSeed ?? _lastSeed;
            PropertyStartMode? mode = command?.StartMode ?? _engine?.World.Hotel.StartMode;
            DifficultyPreset difficulty = command?.Difficulty ?? _engine?.World.Hotel.Difficulty ?? DifficultyPreset.Normal;
            return StartNewGameFromSnapshot(snapshot, seed, mode, SimulationSpeed.Normal1x, difficulty: difficulty);
        }

        // ─────────────────────────────────────────────────────────────────────
        // Build Commands
        // ─────────────────────────────────────────────────────────────────────

        public CommandResult<PlacedRoomId> PlaceRoom(PlaceRoomCommand command)
        {
            if (command is null) throw new ArgumentNullException(nameof(command));
            if (!TryRequireMutableEngine(out SimulationEngine? engine, out CommandResult? guardErr))
            {
                return CommandResult<PlacedRoomId>.Fail(guardErr!.ErrorCode!, guardErr.ErrorMessage!);
            }

            DomainResult<PlacedRoom> placed = engine!.PlaceRoom(
                command.Category,
                command.Bounds,
                command.Doors,
                command.RoomTypeId,
                command.WorkAnchorTile,
                chargeCost: true,
                floorIndex: command.FloorIndex);

            DrainAndPublishEvents(engine);

            CommandResult<PlacedRoomId> result = placed.IsSuccess && placed.Value != null
                ? CommandResult<PlacedRoomId>.Ok(placed.Value.Id)
                : CommandResult<PlacedRoomId>.Fail(placed.ErrorCode ?? "BUILD_FAILED", placed.ErrorMessage ?? "Room placement failed.");

            if (placed.IsSuccess && placed.Value != null)
            {
                _buildUndoStack.Push(new PlaceRoomUndoAction(
                    new RoomActionSnapshot(placed.Value),
                    placed.Value.BuildCostPaid));
            }

            Journal.Record(engine.TotalGameMinutes, nameof(PlaceRoom), command, result);
            return result;
        }

        public CommandResult<DemolishRoomResultDto> DemolishRoom(DemolishRoomCommand command)
        {
            if (command is null) throw new ArgumentNullException(nameof(command));
            if (!TryRequireMutableEngine(out SimulationEngine? engine, out CommandResult? guardErr))
            {
                return CommandResult<DemolishRoomResultDto>.Fail(guardErr!.ErrorCode!, guardErr.ErrorMessage!);
            }

            PlacedRoom? preDemolish = engine!.World.FloorGrid.GetRoomById(command.PlacedRoomId);
            RoomActionSnapshot? snapshot = preDemolish != null ? new RoomActionSnapshot(preDemolish) : null;

            DomainResult<Money> res = engine!.DemolishRoom(command.PlacedRoomId);
            DrainAndPublishEvents(engine);

            if (res.IsSuccess && snapshot != null)
            {
                _buildUndoStack.Push(new DemolishRoomUndoAction(snapshot, res.Value));
            }

            CommandResult<DemolishRoomResultDto> result = res.IsSuccess
                ? CommandResult<DemolishRoomResultDto>.Ok(new DemolishRoomResultDto
                {
                    PlacedRoomId = command.PlacedRoomId,
                    RefundAmount = res.Value.Amount,
                    CurrencyCode = res.Value.CurrencyCode
                })
                : CommandResult<DemolishRoomResultDto>.Fail(res.ErrorCode ?? "DEMOLISH_FAILED", res.ErrorMessage ?? "Room demolish failed.");

            Journal.Record(engine.TotalGameMinutes, nameof(DemolishRoom), command, result);
            return result;
        }

        public CommandResult ExpandGrid()
        {
            if (!TryRequireMutableEngine(out SimulationEngine? engine, out CommandResult? guardErr))
            {
                return guardErr!;
            }

            DomainResult res = engine!.ExpandGrid();
            DrainAndPublishEvents(engine);

            CommandResult result = res.IsSuccess
                ? CommandResult.Ok()
                : CommandResult.Fail(res.ErrorCode ?? "EXPAND_FAILED", res.ErrorMessage ?? "Grid expansion failed.");

            Journal.Record(engine.TotalGameMinutes, nameof(ExpandGrid), new ExpandGridCommand(), result);
            return result;
        }

        public CommandResult<AutoPlaceResultDto> AutoPlaceImportedRooms(bool chargeCost = true)
        {
            if (!TryRequireMutableEngine(out SimulationEngine? engine, out CommandResult? guardErr))
            {
                return CommandResult<AutoPlaceResultDto>.Fail(guardErr!.ErrorCode!, guardErr.ErrorMessage!);
            }

            AutoPlaceResultDto summary = AutoPlacer.PlaceImportedRooms(engine!, chargeCost);
            DrainAndPublishEvents(engine!);
            _eventBus.Publish(new AutoPlaceCompletedEvent(
                summary.PlacedRoomsCount,
                summary.PlacedGuestRoomsCount,
                summary.SkippedGuestRoomsCount));
            AppendLog(
                engine!.TotalGameMinutes,
                nameof(AutoPlaceCompletedEvent),
                $"Auto-placed {summary.PlacedRoomsCount} rooms ({summary.PlacedGuestRoomsCount} guest, {summary.SkippedGuestRoomsCount} skipped).");

            var result = CommandResult<AutoPlaceResultDto>.Ok(summary);
            Journal.Record(engine.TotalGameMinutes, nameof(AutoPlaceImportedRooms), new AutoPlaceImportedRoomsCommand(chargeCost), result);
            return result;
        }

        // ─────────────────────────────────────────────────────────────────────
        // Operations & Staff Commands
        // ─────────────────────────────────────────────────────────────────────

        public CommandResult<EmployeeId> HireCandidate(Guid candidateId)
        {
            if (!TryRequireMutableEngine(out SimulationEngine? engine, out CommandResult? guardErr))
            {
                return CommandResult<EmployeeId>.Fail(guardErr!.ErrorCode!, guardErr.ErrorMessage!);
            }

            DomainResult<Employee> res = engine!.HireCandidate(candidateId);
            DrainAndPublishEvents(engine);

            CommandResult<EmployeeId> result = res.IsSuccess && res.Value != null
                ? CommandResult<EmployeeId>.Ok(res.Value.Id)
                : CommandResult<EmployeeId>.Fail(res.ErrorCode ?? "HIRE_FAILED", res.ErrorMessage ?? "Failed to hire candidate.");

            Journal.Record(engine.TotalGameMinutes, nameof(HireCandidate), new HireCandidateCommand(candidateId), result);
            return result;
        }

        public CommandResult<EmployeeId> HireEmployee(HireEmployeeCommand command)
        {
            if (command is null) throw new ArgumentNullException(nameof(command));
            if (!TryRequireMutableEngine(out SimulationEngine? engine, out CommandResult? guardErr))
            {
                return CommandResult<EmployeeId>.Fail(guardErr!.ErrorCode!, guardErr.ErrorMessage!);
            }

            if (string.IsNullOrWhiteSpace(command.DisplayName))
            {
                return CommandResult<EmployeeId>.Fail("INVALID_NAME", "Employee display name cannot be empty.");
            }

            Money? salary = command.MonthlySalaryOverride.HasValue
                ? Money.Of(command.MonthlySalaryOverride.Value, engine!.World.Hotel.CurrencyCode)
                : (Money?)null;

            DomainResult<Employee> res = engine!.HireEmployee(
                command.DisplayName,
                command.Role,
                command.Skill,
                salary,
                command.ShiftStartMinuteOfDay);

            DrainAndPublishEvents(engine);

            CommandResult<EmployeeId> result = res.IsSuccess && res.Value != null
                ? CommandResult<EmployeeId>.Ok(res.Value.Id)
                : CommandResult<EmployeeId>.Fail(res.ErrorCode ?? "HIRE_FAILED", res.ErrorMessage ?? "Failed to hire employee.");

            Journal.Record(engine.TotalGameMinutes, nameof(HireEmployee), command, result);
            return result;
        }

        public CommandResult FireEmployee(EmployeeId employeeId)
        {
            if (!TryRequireMutableEngine(out SimulationEngine? engine, out CommandResult? guardErr))
            {
                return guardErr!;
            }

            DomainResult res = engine!.FireEmployee(employeeId);
            DrainAndPublishEvents(engine);

            CommandResult result = res.IsSuccess
                ? CommandResult.Ok()
                : CommandResult.Fail(res.ErrorCode ?? "FIRE_FAILED", res.ErrorMessage ?? "Failed to fire employee.");

            Journal.Record(engine.TotalGameMinutes, nameof(FireEmployee), new FireEmployeeCommand(employeeId), result);
            return result;
        }

        public CommandResult SendEmployeeToBreak(EmployeeId employeeId)
        {
            if (!TryRequireMutableEngine(out SimulationEngine? engine, out CommandResult? guardErr))
            {
                return guardErr!;
            }

            DomainResult res = engine!.SendEmployeeToBreak(employeeId);
            DrainAndPublishEvents(engine);

            CommandResult result = res.IsSuccess
                ? CommandResult.Ok()
                : CommandResult.Fail(res.ErrorCode ?? "BREAK_FAILED", res.ErrorMessage ?? "Failed to send employee to break.");

            Journal.Record(engine.TotalGameMinutes, nameof(SendEmployeeToBreak), new SendEmployeeToBreakCommand(employeeId), result);
            return result;
        }

        public CommandResult GiveEmployeeRaise(EmployeeId employeeId, decimal percentIncrease = 0.10m)
        {
            if (!TryRequireMutableEngine(out SimulationEngine? engine, out CommandResult? guardErr))
            {
                return guardErr!;
            }

            DomainResult res = engine!.GiveEmployeeRaise(employeeId, percentIncrease);
            DrainAndPublishEvents(engine);

            CommandResult result = res.IsSuccess
                ? CommandResult.Ok()
                : CommandResult.Fail(res.ErrorCode ?? "RAISE_FAILED", res.ErrorMessage ?? "Failed to give raise.");

            Journal.Record(engine.TotalGameMinutes, nameof(GiveEmployeeRaise), new GiveEmployeeRaiseCommand(employeeId, percentIncrease), result);
            return result;
        }

        public CommandResult SetEmployeeShift(EmployeeId employeeId, int shiftStartMinuteOfDay, int shiftDurationMinutes = 480)
        {
            if (!TryRequireMutableEngine(out SimulationEngine? engine, out CommandResult? guardErr))
            {
                return guardErr!;
            }

            DomainResult res = engine!.SetEmployeeShift(employeeId, shiftStartMinuteOfDay, shiftDurationMinutes);
            DrainAndPublishEvents(engine);

            CommandResult result = res.IsSuccess
                ? CommandResult.Ok()
                : CommandResult.Fail(res.ErrorCode ?? "SHIFT_FAILED", res.ErrorMessage ?? "Failed to update employee shift.");

            Journal.Record(engine.TotalGameMinutes, nameof(SetEmployeeShift), new SetEmployeeShiftCommand(employeeId, shiftStartMinuteOfDay, shiftDurationMinutes), result);
            return result;
        }

        public IReadOnlyList<FurnitureItemDto> GetFurnitureCatalog(RoomCategory? category = null)
        {
            BalanceConfig? cfg = _engine?.Config ?? _activeConfig;
            if (cfg == null)
            {
                CommandResult<BalanceConfig> loaded = EnsureConfigLoaded();
                if (!loaded.IsSuccess || loaded.Value == null)
                {
                    return Array.Empty<FurnitureItemDto>();
                }

                cfg = loaded.Value;
            }

            List<FurnitureItemDefinition> catalog = cfg.FurnitureCatalog;
            if (catalog == null || catalog.Count == 0)
            {
                return Array.Empty<FurnitureItemDto>();
            }

            var list = new List<FurnitureItemDto>(catalog.Count);
            for (int i = 0; i < catalog.Count; i++)
            {
                FurnitureItemDefinition item = catalog[i];
                if (category.HasValue && item.Category != category.Value)
                {
                    continue;
                }

                list.Add(new FurnitureItemDto
                {
                    Key = item.Key,
                    DisplayName = item.DisplayName,
                    Category = item.Category,
                    CostEur = item.CostEur,
                    CheckInSpeedBonusPct = item.CheckInSpeedBonusPct,
                    CleanSpeedBonusPct = item.CleanSpeedBonusPct,
                    RepairSpeedBonusPct = item.RepairSpeedBonusPct,
                    ComfortBonus = item.ComfortBonus,
                    PrestigeBonus = item.PrestigeBonus,
                    RateBonusPct = item.RateBonusPct,
                    MoraleRecoveryBonusPct = item.MoraleRecoveryBonusPct,
                    FatigueRecoveryBonusPct = item.FatigueRecoveryBonusPct,
                    MaxPerRoom = item.MaxPerRoom
                });
            }

            return list;
        }

        public CommandResult PlaceFurniture(PlacedRoomId roomId, string itemKey)
        {
            if (!TryRequireMutableEngine(out SimulationEngine? engine, out CommandResult? guardErr))
            {
                return guardErr!;
            }

            FurnitureItemDefinition? itemDef = engine!.Config.GetFurnitureItem(itemKey);
            DomainResult res = engine.PlaceFurniture(roomId, itemKey);
            DrainAndPublishEvents(engine);

            if (res.IsSuccess && itemDef != null)
            {
                _buildUndoStack.Push(new PlaceFurnitureUndoAction(
                    roomId,
                    itemDef.Key,
                    itemDef.DisplayName,
                    Money.Of(itemDef.CostEur, engine.World.Hotel.CurrencyCode)));
            }

            CommandResult result = res.IsSuccess
                ? CommandResult.Ok()
                : CommandResult.Fail(res.ErrorCode ?? "FURNITURE_PLACE_FAILED", res.ErrorMessage ?? "Failed to install furniture.");

            Journal.Record(engine.TotalGameMinutes, nameof(PlaceFurniture), new PlaceFurnitureCommand(roomId, itemKey), result);
            return result;
        }

        public CommandResult<decimal> RemoveFurniture(PlacedRoomId roomId, string itemKey)
        {
            if (!TryRequireMutableEngine(out SimulationEngine? engine, out CommandResult? guardErr))
            {
                return CommandResult<decimal>.Fail(guardErr!.ErrorCode!, guardErr.ErrorMessage!);
            }

            FurnitureItemDefinition? itemDef = engine!.Config.GetFurnitureItem(itemKey);
            DomainResult<Money> res = engine.RemoveFurniture(roomId, itemKey);
            DrainAndPublishEvents(engine);

            if (res.IsSuccess && itemDef != null)
            {
                _buildUndoStack.Push(new RemoveFurnitureUndoAction(
                    roomId,
                    itemDef.Key,
                    itemDef.DisplayName,
                    res.Value));
            }

            CommandResult<decimal> result = res.IsSuccess
                ? CommandResult<decimal>.Ok(res.Value.Amount)
                : CommandResult<decimal>.Fail(res.ErrorCode ?? "FURNITURE_REMOVE_FAILED", res.ErrorMessage ?? "Failed to remove furniture.");

            Journal.Record(engine.TotalGameMinutes, nameof(RemoveFurniture), new RemoveFurnitureCommand(roomId, itemKey), result);
            return result;
        }

        // ─────────────────────────────────────────────────────────────────────
        // Wave G+H: Staff Policy, Incidents, Undo/Redo, Templates, Channels, Night Reports
        // ─────────────────────────────────────────────────────────────────────

        public StaffPolicySettings GetStaffPolicy()
            => _engine != null ? _engine.World.StaffPolicy.Clone() : new StaffPolicySettings();

        public CommandResult SetStaffPolicy(StaffPolicySettings policy)
        {
            if (!TryRequireMutableEngine(out SimulationEngine? engine, out CommandResult? guardErr))
            {
                return guardErr!;
            }

            DomainResult res = engine!.SetStaffPolicy(policy);
            DrainAndPublishEvents(engine);
            CommandResult result = res.IsSuccess
                ? CommandResult.Ok()
                : CommandResult.Fail(res.ErrorCode ?? "POLICY_FAILED", res.ErrorMessage ?? "Failed to update staff policy.");
            Journal.Record(engine.TotalGameMinutes, nameof(SetStaffPolicy), policy, result);
            return result;
        }

        public IReadOnlyList<HotelIncidentDto> GetActiveIncidents()
        {
            if (_engine == null)
            {
                return Array.Empty<HotelIncidentDto>();
            }

            SimulationWorld w = _engine.World;
            long now = _engine.TotalGameMinutes;
            var list = new List<HotelIncidentDto>();
            for (int i = 0; i < w.Incidents.Count; i++)
            {
                HotelIncident inc = w.Incidents[i];
                if (inc.Status != IncidentStatus.Active) continue;

                Unit? unit = inc.TargetUnitId.HasValue ? w.GetUnit(inc.TargetUnitId.Value) : null;
                Reservation? res = inc.TargetReservationId.HasValue ? w.GetReservation(inc.TargetReservationId.Value) : null;
                Guest? guest = res != null ? w.GetGuest(res.GuestId) : null;

                list.Add(new HotelIncidentDto
                {
                    Id = inc.Id,
                    Type = inc.Type,
                    TargetPlacedRoomId = inc.TargetPlacedRoomId,
                    TargetUnitId = inc.TargetUnitId,
                    UnitNumber = unit?.UnitNumber ?? string.Empty,
                    TargetReservationId = inc.TargetReservationId,
                    GuestName = guest?.DisplayName ?? string.Empty,
                    CreatedAtGameMinute = inc.CreatedAtGameMinute,
                    EscalationDeadlineGameMinute = inc.EscalationDeadlineGameMinute,
                    MinutesRemaining = (int)Math.Max(0, inc.EscalationDeadlineGameMinute - now),
                    Severity = inc.Severity,
                    SuggestedCompensation = inc.SuggestedCompensation,
                    Status = inc.Status,
                    ChosenResponse = inc.ChosenResponse,
                    Summary = inc.Summary
                });
            }

            return list;
        }

        public CommandResult ResolveIncident(Guid incidentId, IncidentResponse response)
        {
            if (!TryRequireMutableEngine(out SimulationEngine? engine, out CommandResult? guardErr))
            {
                return guardErr!;
            }

            DomainResult res = engine!.ResolveIncident(incidentId, response);
            DrainAndPublishEvents(engine);
            CommandResult result = res.IsSuccess
                ? CommandResult.Ok()
                : CommandResult.Fail(res.ErrorCode ?? "INCIDENT_RESOLVE_FAILED", res.ErrorMessage ?? "Failed to resolve incident.");
            Journal.Record(engine.TotalGameMinutes, nameof(ResolveIncident), new { incidentId, response }, result);
            return result;
        }

        public bool CanUndo => _engine != null && _buildUndoStack.CanUndo;
        public bool CanRedo => _engine != null && _buildUndoStack.CanRedo;
        public string UndoDescription => _engine != null ? _buildUndoStack.UndoDescription : string.Empty;
        public string RedoDescription => _engine != null ? _buildUndoStack.RedoDescription : string.Empty;

        public CommandResult UndoBuildAction()
        {
            if (!TryRequireMutableEngine(out SimulationEngine? engine, out CommandResult? guardErr))
            {
                return guardErr!;
            }

            DomainResult res = _buildUndoStack.Undo(engine!);
            DrainAndPublishEvents(engine!);
            return res.IsSuccess
                ? CommandResult.Ok()
                : CommandResult.Fail(res.ErrorCode ?? "UNDO_FAILED", res.ErrorMessage ?? "Undo failed.");
        }

        public CommandResult RedoBuildAction()
        {
            if (!TryRequireMutableEngine(out SimulationEngine? engine, out CommandResult? guardErr))
            {
                return guardErr!;
            }

            DomainResult res = _buildUndoStack.Redo(engine!);
            DrainAndPublishEvents(engine!);
            return res.IsSuccess
                ? CommandResult.Ok()
                : CommandResult.Fail(res.ErrorCode ?? "REDO_FAILED", res.ErrorMessage ?? "Redo failed.");
        }

        public CommandResult<RoomBlueprintDto> SaveRoomTemplate(PlacedRoomId roomId, string name)
        {
            if (!TryRequireMutableEngine(out SimulationEngine? engine, out CommandResult? guardErr))
            {
                return CommandResult<RoomBlueprintDto>.Fail(guardErr!.ErrorCode!, guardErr.ErrorMessage!);
            }

            DomainResult<RoomBlueprint> res = engine!.SaveRoomTemplate(roomId, name);
            DrainAndPublishEvents(engine);
            if (!res.IsSuccess || res.Value == null)
            {
                return CommandResult<RoomBlueprintDto>.Fail(res.ErrorCode ?? "TEMPLATE_SAVE_FAILED", res.ErrorMessage ?? "Failed to save room template.");
            }

            return CommandResult<RoomBlueprintDto>.Ok(MapBlueprintDto(res.Value));
        }

        public IReadOnlyList<RoomBlueprintDto> GetRoomTemplates()
        {
            if (_engine == null)
            {
                return Array.Empty<RoomBlueprintDto>();
            }

            var src = _engine.World.RoomTemplates;
            var list = new List<RoomBlueprintDto>(src.Count);
            for (int i = 0; i < src.Count; i++)
            {
                list.Add(MapBlueprintDto(src[i]));
            }

            return list;
        }

        public CommandResult DeleteRoomTemplate(Guid templateId)
        {
            if (!TryRequireMutableEngine(out SimulationEngine? engine, out CommandResult? guardErr))
            {
                return guardErr!;
            }

            DomainResult res = engine!.DeleteRoomTemplate(templateId);
            return res.IsSuccess
                ? CommandResult.Ok()
                : CommandResult.Fail(res.ErrorCode ?? "TEMPLATE_DELETE_FAILED", res.ErrorMessage ?? "Failed to delete room template.");
        }

        public CommandResult<PlacedRoomId> PlaceRoomTemplate(
            Guid templateId,
            int x,
            int y,
            bool rotated = false,
            string? doorSideHint = null)
        {
            if (!TryRequireMutableEngine(out SimulationEngine? engine, out CommandResult? guardErr))
            {
                return CommandResult<PlacedRoomId>.Fail(guardErr!.ErrorCode!, guardErr.ErrorMessage!);
            }

            RoomBlueprint? bp = engine!.World.GetRoomTemplate(templateId);
            if (bp == null)
            {
                return CommandResult<PlacedRoomId>.Fail("TEMPLATE_NOT_FOUND", $"Room template '{templateId}' not found.");
            }

            int width = rotated ? bp.Height : bp.Width;
            int height = rotated ? bp.Width : bp.Height;
            var bounds = new RoomRect(x, y, width, height);

            IReadOnlyList<DoorPlacement> doors = bp.Category == RoomCategory.Corridor
                ? Array.Empty<DoorPlacement>()
                : FindTemplateDoors(engine.World.FloorGrid, bounds, bp.Category, doorSideHint);

            DomainResult<PlacedRoom> placed = engine.PlaceRoom(
                bp.Category,
                bounds,
                doors,
                bp.RoomTypeId,
                workAnchorTile: null,
                chargeCost: true);

            if (!placed.IsSuccess || placed.Value == null)
            {
                DrainAndPublishEvents(engine);
                return CommandResult<PlacedRoomId>.Fail(placed.ErrorCode ?? "TEMPLATE_PLACE_FAILED", placed.ErrorMessage ?? "Failed to place template room.");
            }

            PlacedRoom room = placed.Value;
            Money totalPaid = room.BuildCostPaid;
            for (int i = 0; i < bp.InstalledFurnitureKeys.Count; i++)
            {
                string key = bp.InstalledFurnitureKeys[i];
                FurnitureItemDefinition? item = engine.Config.GetFurnitureItem(key);
                if (item == null) continue;
                DomainResult furnRes = engine.PlaceFurniture(room.Id, key);
                if (furnRes.IsSuccess)
                {
                    totalPaid += Money.Of(item.CostEur, engine.World.Hotel.CurrencyCode);
                }
            }

            DrainAndPublishEvents(engine);
            _buildUndoStack.Push(new PlaceRoomUndoAction(new RoomActionSnapshot(room), totalPaid));
            Journal.Record(engine.TotalGameMinutes, nameof(PlaceRoomTemplate), new { templateId, x, y, rotated, doorSideHint }, CommandResult<PlacedRoomId>.Ok(room.Id));
            return CommandResult<PlacedRoomId>.Ok(room.Id);
        }

        public ChannelMixDto GetChannelMix()
        {
            float ota = _engine != null ? _engine.World.OtaSharePercent : 50f;
            return new ChannelMixDto
            {
                OtaSharePercent = ota,
                DirectSharePercent = 100f - ota,
                OtaCommissionPct = 18f,
                DirectCommissionPct = 6f,
                DemandBoostMultiplier = Hotelium.Simulation.Systems.MarketAndDemandSystem.GetOtaDemandMultiplier(ota)
            };
        }

        public CommandResult SetOtaShare(float otaSharePercent)
        {
            if (!TryRequireMutableEngine(out SimulationEngine? engine, out CommandResult? guardErr))
            {
                return guardErr!;
            }

            DomainResult res = engine!.SetOtaShare(otaSharePercent);
            DrainAndPublishEvents(engine);
            return res.IsSuccess
                ? CommandResult.Ok()
                : CommandResult.Fail(res.ErrorCode ?? "CHANNEL_MIX_FAILED", res.ErrorMessage ?? "Failed to set OTA share.");
        }

        public IReadOnlyList<NightReportDto> GetNightReports(int limit = 14)
        {
            if (_engine == null)
            {
                return Array.Empty<NightReportDto>();
            }

            var src = _engine.World.NightReports;
            int clamped = limit < 1 ? 14 : limit;
            int take = Math.Min(clamped, src.Count);
            var list = new List<NightReportDto>(take);
            for (int i = src.Count - 1; i >= src.Count - take; i--)
            {
                list.Add(MapNightReportDto(src[i]));
            }

            return list;
        }

        public NightReportDto? GetLatestNightReport()
        {
            if (_engine == null || _engine.World.NightReports.Count == 0)
            {
                return null;
            }

            return MapNightReportDto(_engine.World.NightReports[_engine.World.NightReports.Count - 1]);
        }

        // ─────────────────────────────────────────────────────────────────────
        // Wave I: Rival Counterplays, Room Renovation & Compliance Remediation
        // ─────────────────────────────────────────────────────────────────────

        public CommandResult MatchRivalRate(string rivalId)
        {
            if (!TryRequireMutableEngine(out SimulationEngine? engine, out CommandResult? guardErr))
            {
                return guardErr!;
            }

            DomainResult res = engine!.MatchRivalRate(rivalId);
            DrainAndPublishEvents(engine);
            CommandResult result = res.IsSuccess
                ? CommandResult.Ok()
                : CommandResult.Fail(res.ErrorCode ?? "MATCH_RATE_FAILED", res.ErrorMessage ?? "Failed to match rival rate.");
            Journal.Record(engine.TotalGameMinutes, nameof(MatchRivalRate), new { rivalId }, result);
            return result;
        }

        public CommandResult LaunchCounterPromo(string rivalId)
        {
            if (!TryRequireMutableEngine(out SimulationEngine? engine, out CommandResult? guardErr))
            {
                return guardErr!;
            }

            DomainResult res = engine!.LaunchCounterPromo(rivalId);
            DrainAndPublishEvents(engine);
            CommandResult result = res.IsSuccess
                ? CommandResult.Ok()
                : CommandResult.Fail(res.ErrorCode ?? "COUNTER_PROMO_FAILED", res.ErrorMessage ?? "Failed to launch counter-promo.");
            Journal.Record(engine.TotalGameMinutes, nameof(LaunchCounterPromo), new { rivalId }, result);
            return result;
        }

        public CommandResult PayRetentionBonus(EmployeeId employeeId)
        {
            if (!TryRequireMutableEngine(out SimulationEngine? engine, out CommandResult? guardErr))
            {
                return guardErr!;
            }

            DomainResult res = engine!.PayRetentionBonus(employeeId);
            DrainAndPublishEvents(engine);
            CommandResult result = res.IsSuccess
                ? CommandResult.Ok()
                : CommandResult.Fail(res.ErrorCode ?? "RETENTION_FAILED", res.ErrorMessage ?? "Failed to pay retention bonus.");
            Journal.Record(engine.TotalGameMinutes, nameof(PayRetentionBonus), new { employeeId }, result);
            return result;
        }

        public CommandResult<decimal> RenovateRoom(PlacedRoomId roomId)
        {
            if (!TryRequireMutableEngine(out SimulationEngine? engine, out CommandResult? guardErr))
            {
                return CommandResult<decimal>.Fail(guardErr!.ErrorCode!, guardErr.ErrorMessage!);
            }

            DomainResult<Money> res = engine!.RenovateRoom(roomId);
            DrainAndPublishEvents(engine);
            CommandResult<decimal> result = res.IsSuccess
                ? CommandResult<decimal>.Ok(res.Value.Amount)
                : CommandResult<decimal>.Fail(res.ErrorCode ?? "RENOVATE_FAILED", res.ErrorMessage ?? "Failed to renovate room.");
            Journal.Record(engine.TotalGameMinutes, nameof(RenovateRoom), new { roomId }, result);
            return result;
        }

        public CommandResult ResolveInspectionViolation(Guid violationId)
        {
            if (!TryRequireMutableEngine(out SimulationEngine? engine, out CommandResult? guardErr))
            {
                return guardErr!;
            }

            DomainResult res = engine!.ResolveInspectionViolation(violationId);
            DrainAndPublishEvents(engine);
            CommandResult result = res.IsSuccess
                ? CommandResult.Ok()
                : CommandResult.Fail(res.ErrorCode ?? "VIOLATION_RESOLVE_FAILED", res.ErrorMessage ?? "Failed to resolve violation.");
            Journal.Record(engine.TotalGameMinutes, nameof(ResolveInspectionViolation), new { violationId }, result);
            return result;
        }

        public IReadOnlyList<RivalHotelDto> GetRivalsView()
        {
            if (_engine == null)
            {
                return Array.Empty<RivalHotelDto>();
            }

            SimulationWorld w = _engine.World;
            int dayIndex = _engine.Clock.DayIndex;
            var list = new List<RivalHotelDto>(w.Rivals.Count);
            for (int i = 0; i < w.Rivals.Count; i++)
            {
                RivalHotelState r = w.Rivals[i];
                var actions = new List<RivalActionDto>(r.RecentActions.Count);
                for (int a = r.RecentActions.Count - 1; a >= 0; a--)
                {
                    RivalActionRecord rec = r.RecentActions[a];
                    actions.Add(new RivalActionDto
                    {
                        Kind = rec.Kind,
                        OccurredOnDayNumber = rec.OccurredOnDay + 1,
                        Magnitude = rec.Magnitude,
                        DurationDays = rec.DurationDays,
                        TargetEmployeeId = rec.TargetEmployeeId,
                        PublicDescription = rec.PublicDescription
                    });
                }

                list.Add(new RivalHotelDto
                {
                    Id = r.Id,
                    Name = r.Name,
                    Archetype = r.Archetype,
                    Stars = r.Stars,
                    BaseRate = r.BaseRate,
                    CurrentRate = r.CurrentRate,
                    OperatingCostFloor = r.OperatingCostFloor,
                    Occupancy = r.Occupancy,
                    MarketShare = r.MarketShare,
                    PricingAggressiveness = r.PricingAggressiveness,
                    ActiveAction = r.ActiveAction,
                    ActiveActionUntilDayNumber = r.ActiveAction != RivalActionKind.None ? r.ActiveActionUntilDay + 1 : 0,
                    IsCounterPromoActive = dayIndex < r.PlayerCounterPromoUntilDay,
                    CounterPromoUntilDayNumber = dayIndex < r.PlayerCounterPromoUntilDay ? r.PlayerCounterPromoUntilDay + 1 : 0,
                    LastMatchedDayNumber = r.LastMatchedOnDay.HasValue ? r.LastMatchedOnDay.Value + 1 : (int?)null,
                    RecentActions = actions
                });
            }

            return list;
        }

        public ComplianceReadModel GetComplianceView()
        {
            if (_engine == null)
            {
                return new ComplianceReadModel();
            }

            SimulationWorld w = _engine.World;
            BalanceConfig cfg = _engine.Config;
            DifficultyPresetConfig preset = cfg.GetDifficultyPreset(w.Hotel.Difficulty);
            _engine.Navigation.EnsureCacheValid(w.FloorGrid);
            int rooms = Math.Max(1, _engine.Navigation.BuiltGuestRoomCount);
            decimal estRemediation = decimal.Round(
                (cfg.Challenge.InspectionRemediationBaseCost + (rooms * cfg.Challenge.InspectionRemediationPerRoomCost)) * preset.CostOfGoodsMultiplier,
                2,
                MidpointRounding.AwayFromZero);

            ComplianceState c = w.Compliance;
            var violations = new List<ComplianceViolationDto>(c.Violations.Count);
            for (int i = c.Violations.Count - 1; i >= 0; i--)
            {
                ComplianceViolation v = c.Violations[i];
                violations.Add(new ComplianceViolationDto
                {
                    Id = v.Id,
                    Type = v.Type,
                    Severity = v.Severity,
                    CurrentDailyFine = v.CurrentDailyFine,
                    EstimatedRemediationCost = estRemediation,
                    IssuedOnDayNumber = v.IssuedOnDay + 1,
                    DaysOpen = v.DaysOpen,
                    Reason = v.Reason,
                    IsResolved = v.IsResolved
                });
            }

            var history = new List<InspectionRecordDto>(c.History.Count);
            for (int i = c.History.Count - 1; i >= 0; i--)
            {
                InspectionRecord rec = c.History[i];
                history.Add(new InspectionRecordDto
                {
                    Id = rec.Id,
                    DayNumber = rec.DayIndex + 1,
                    Type = rec.Type,
                    Score = rec.Score,
                    Passed = rec.Passed,
                    Summary = rec.Summary
                });
            }

            return new ComplianceReadModel
            {
                NextInspectionDayNumber = c.NextInspectionDayIndex + 1,
                NextInspectionType = c.NextInspectionType,
                LastInspectionScore = c.LastInspectionScore,
                LastInspectionDayNumber = c.LastInspectionDayIndex.HasValue ? c.LastInspectionDayIndex.Value + 1 : (int?)null,
                UnresolvedViolationCount = c.UnresolvedViolationCount,
                TotalDailyFines = c.ComputeDailyFineTotal(),
                Violations = violations,
                History = history
            };
        }

        public MentorMissionReadModel GetMentorMissionView()
        {
            if (_engine == null)
            {
                return new MentorMissionReadModel();
            }

            SimulationWorld w = _engine.World;
            int total = Hotelium.Domain.Operations.MentorMissionCatalog.DefaultMissions.Count;
            int claimedCount = w.MentorMissions.ClaimedMissionIds.Count;
            int completedCount = w.MentorMissions.CompletedMissionIds.Count;
            var active = w.MentorMissions.GetActiveMission();

            if (active == null)
            {
                return new MentorMissionReadModel
                {
                    HasActiveMission = false,
                    IsAllComplete = true,
                    CompletedCount = completedCount,
                    ClaimedCount = claimedCount,
                    TotalCount = total,
                    CurrencyCode = w.Hotel.CurrencyCode
                };
            }

            int current = Hotelium.Simulation.Systems.MentorMissionSystem.EvaluateMetricValue(w, active.Metric);
            bool ready = w.MentorMissions.IsCompleted(active.Id) || current >= active.TargetValue;

            return new MentorMissionReadModel
            {
                HasActiveMission = true,
                IsAllComplete = false,
                CompletedCount = completedCount,
                ClaimedCount = claimedCount,
                TotalCount = total,
                ActiveMissionId = active.Id,
                Tier = active.Tier,
                Title = active.Title,
                MentorTip = active.MentorTip,
                ActionHint = active.ActionHint,
                CurrentValue = current,
                TargetValue = active.TargetValue,
                IsReadyToClaim = ready,
                CashReward = active.CashReward,
                PrestigeReward = active.PrestigeReward,
                CurrencyCode = w.Hotel.CurrencyCode
            };
        }

        public CommandResult ClaimMentorMissionReward(ClaimMentorMissionCommand command)
        {
            if (command == null || string.IsNullOrWhiteSpace(command.MissionId))
            {
                return CommandResult.Fail("INVALID_MISSION", "Mission id is required.");
            }

            if (!TryRequireMutableEngine(out SimulationEngine? engine, out CommandResult? guardErr))
            {
                return guardErr!;
            }

            DomainResult<Hotelium.Domain.Operations.MentorMissionDefinition> res =
                engine!.ClaimMentorMissionReward(command.MissionId);
            DrainAndPublishEvents(engine);
            if (!res.IsSuccess)
            {
                return CommandResult.Fail(res.ErrorCode ?? "MISSION_CLAIM_FAILED", res.ErrorMessage ?? "Failed to claim mission reward.");
            }

            return CommandResult.Ok();
        }

        // ─────────────────────────────────────────────────────────────────────
        // Tycoon Depth: Research, Multi-Floor, World Map Empire & Decisions
        // ─────────────────────────────────────────────────────────────────────

        public CommandResult StartResearch(string nodeId)
        {
            if (!TryRequireMutableEngine(out SimulationEngine? engine, out CommandResult? guardErr))
            {
                return guardErr!;
            }

            DomainResult res = engine!.StartResearch(nodeId);
            DrainAndPublishEvents(engine);
            CommandResult result = res.IsSuccess
                ? CommandResult.Ok()
                : CommandResult.Fail(res.ErrorCode ?? "RESEARCH_START_FAILED", res.ErrorMessage ?? "Failed to start research.");
            Journal.Record(engine.TotalGameMinutes, nameof(StartResearch), new StartResearchCommand(nodeId), result);
            return result;
        }

        public CommandResult CancelResearch()
        {
            if (!TryRequireMutableEngine(out SimulationEngine? engine, out CommandResult? guardErr))
            {
                return guardErr!;
            }

            DomainResult res = engine!.CancelResearch();
            DrainAndPublishEvents(engine);
            CommandResult result = res.IsSuccess
                ? CommandResult.Ok()
                : CommandResult.Fail(res.ErrorCode ?? "RESEARCH_CANCEL_FAILED", res.ErrorMessage ?? "Failed to cancel research.");
            Journal.Record(engine.TotalGameMinutes, nameof(CancelResearch), new CancelResearchCommand(), result);
            return result;
        }

        public CommandResult ConstructNewFloor()
        {
            if (!TryRequireMutableEngine(out SimulationEngine? engine, out CommandResult? guardErr))
            {
                return guardErr!;
            }

            DomainResult<int> res = engine!.ConstructNewFloor();
            DrainAndPublishEvents(engine);
            CommandResult result = res.IsSuccess
                ? CommandResult.Ok()
                : CommandResult.Fail(res.ErrorCode ?? "FLOOR_CONSTRUCT_FAILED", res.ErrorMessage ?? "Failed to construct new floor.");
            Journal.Record(engine.TotalGameMinutes, nameof(ConstructNewFloor), new ConstructNewFloorCommand(), result);
            return result;
        }

        public CommandResult SetHotelConcept(HotelConceptType concept)
        {
            if (!TryRequireMutableEngine(out SimulationEngine? engine, out CommandResult? guardErr))
            {
                return guardErr!;
            }

            DomainResult res = engine!.SetHotelConcept(concept);
            DrainAndPublishEvents(engine);
            CommandResult result = res.IsSuccess
                ? CommandResult.Ok()
                : CommandResult.Fail(res.ErrorCode ?? "CONCEPT_SET_FAILED", res.ErrorMessage ?? "Failed to set hotel concept.");
            Journal.Record(engine.TotalGameMinutes, nameof(SetHotelConcept), new SetHotelConceptCommand(concept), result);
            return result;
        }

        public CommandResult LaunchCountryHotel(string countryCode, string hotelName, HotelConceptType concept)
        {
            if (!TryRequireMutableEngine(out SimulationEngine? engine, out CommandResult? guardErr))
            {
                return guardErr!;
            }

            DomainResult<OwnedHotelBranch> res = engine!.LaunchCountryHotel(countryCode, hotelName, concept);
            DrainAndPublishEvents(engine);
            CommandResult result = res.IsSuccess
                ? CommandResult.Ok()
                : CommandResult.Fail(res.ErrorCode ?? "LAUNCH_COUNTRY_FAILED", res.ErrorMessage ?? "Failed to launch country hotel.");
            Journal.Record(engine.TotalGameMinutes, nameof(LaunchCountryHotel), new LaunchCountryHotelCommand(countryCode, hotelName, concept), result);
            return result;
        }

        public CommandResult SwitchActiveHotel(string branchId)
        {
            if (!TryRequireMutableEngine(out SimulationEngine? engine, out CommandResult? guardErr))
            {
                return guardErr!;
            }

            if (string.IsNullOrWhiteSpace(branchId))
            {
                return CommandResult.Fail("BRANCH_NOT_FOUND", "Branch ID cannot be empty.");
            }

            SimulationWorld w = engine!.World;
            OwnedHotelBranch outgoingBranch = w.Empire.EnsureStarterBranch(w.Hotel.Name);
            OwnedHotelBranch? targetBranch = w.Empire.GetBranch(branchId);
            if (targetBranch == null)
            {
                return CommandResult.Fail("BRANCH_NOT_FOUND", $"Branch '{branchId}' not found.");
            }

            if (string.Equals(outgoingBranch.BranchId, targetBranch.BranchId, StringComparison.Ordinal))
            {
                return CommandResult.Ok();
            }

            // Capture outgoing property state and sync summary metrics before switching.
            SimulationWorldSnapshot exportSnap = engine.ExportSaveData();
            outgoingBranch.Concept = w.Empire.ActiveConcept;
            outgoingBranch.RoomCount = w.Units.Count;
            outgoingBranch.UnlockedFloors = w.FloorGrid.UnlockedFloors;
            outgoingBranch.StarRating = w.Reputation.StarRating;
            outgoingBranch.SerializedPropertyStateJson = SerializeBranchState(exportSnap);

            // Switch Empire active pointers BEFORE ReplaceActivePropertyForBranchSwitch so emitted event carries target branch.
            w.Empire.SetActiveBranch(targetBranch.BranchId);

            string ledgerCurrency = w.Ledger.CurrencyCode;
            if (!string.IsNullOrWhiteSpace(targetBranch.SerializedPropertyStateJson))
            {
                BranchPropertyStateDto restored = DeserializeBranchState(targetBranch.SerializedPropertyStateJson!);
                Hotel restoredHotel = SavePayloadMapper.RehydrateHotel(restored.Hotel);
                FloorGrid restoredGrid = SavePayloadMapper.RehydrateFloorGrid(restored.FloorGrid, ledgerCurrency);
                List<RoomType> restoredRoomTypes = SavePayloadMapper.RehydrateRoomTypes(restored.RoomTypes, ledgerCurrency);
                List<Unit> restoredUnits = SavePayloadMapper.RehydrateUnits(restored.Units);
                List<Guest> restoredGuests = SavePayloadMapper.RehydrateGuests(restored.Guests, ledgerCurrency);
                List<Reservation> restoredReservations = SavePayloadMapper.RehydrateReservations(restored.Reservations, ledgerCurrency);
                List<Stay> restoredStays = SavePayloadMapper.RehydrateStays(restored.Stays);
                List<Employee> restoredEmployees = SavePayloadMapper.RehydrateEmployees(restored.Employees, ledgerCurrency);
                List<OperationalTask> restoredTasks = SavePayloadMapper.RehydrateTasks(restored.Tasks);
                List<GuestAgentSnapshot> restoredGuestAgentSnaps = SavePayloadMapper.RehydrateGuestAgents(restored.GuestAgents);
                var restoredGuestAgents = new List<GuestAgent>(restoredGuestAgentSnaps.Count);
                for (int i = 0; i < restoredGuestAgentSnaps.Count; i++)
                {
                    GuestAgentSnapshot ga = restoredGuestAgentSnaps[i];
                    restoredGuestAgents.Add(GuestAgent.Rehydrate(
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
                List<HotelIncident> restoredIncidents = SavePayloadMapper.RehydrateIncidents(restored.Incidents);
                List<RivalHotelState> restoredRivals = SavePayloadMapper.RehydrateRivals(restored.Rivals);

                engine.ReplaceActivePropertyForBranchSwitch(
                    restoredHotel,
                    restoredGrid,
                    restoredRoomTypes,
                    restoredUnits,
                    restoredEmployees,
                    restoredRivals,
                    restoredGuests,
                    restoredReservations,
                    restoredStays,
                    restoredTasks,
                    restoredGuestAgents,
                    restoredIncidents);
            }
            else
            {
                CountryDefinition country = CountryMarketCatalog.GetOrDefault(targetBranch.CountryCode);
                BalanceConfig cfg = engine.Config;

                var newHotel = new Hotel(
                    HotelId.From(GameSessionFactory.CreateDeterministicGuid($"branch|{targetBranch.BranchId}|{country.CountryCode}|{_lastSeed}")),
                    null,
                    string.IsNullOrWhiteSpace(targetBranch.HotelName) ? $"{country.CityName} Hotel" : targetBranch.HotelName,
                    $"{country.CityName}, {country.CountryName} branch ({country.ChallengeTitle})",
                    new AddressInfo($"{country.CityName} Main Blvd", null, string.Empty, country.CityName, null, country.CountryCode),
                    w.Hotel.TimeZone,
                    ledgerCurrency,
                    w.Hotel.CheckInTime,
                    w.Hotel.CheckOutTime,
                    w.Hotel.IsTestProperty,
                    w.Hotel.ImportedAtUtc,
                    PropertyStartMode.EmptyGridWithStarterStub,
                    w.Hotel.Difficulty);

                var newGrid = new FloorGrid(
                    cfg.DefaultGridWidth,
                    cfg.DefaultGridHeight,
                    new GridCoord(cfg.DefaultEntranceX, cfg.DefaultEntranceY),
                    unlockedFloors: 1);

                var newRoomTypes = new List<RoomType>(w.SortedRoomTypes.Count);
                for (int i = 0; i < w.SortedRoomTypes.Count; i++)
                {
                    RoomType src = w.SortedRoomTypes[i];
                    decimal adjustedBase = decimal.Round(src.BaseNightlyPrice.Amount * (decimal)country.AdrMultiplier, 2, MidpointRounding.AwayFromZero);
                    decimal adjustedRate = decimal.Round(src.PlayerNightlyRate.Amount * (decimal)country.AdrMultiplier, 2, MidpointRounding.AwayFromZero);
                    newRoomTypes.Add(RoomType.Rehydrate(
                        RoomTypeId.From(GameSessionFactory.CreateDeterministicGuid($"branch_rt|{targetBranch.BranchId}|{src.Code}")),
                        null,
                        src.Code,
                        src.Name,
                        src.Description,
                        src.Archetype,
                        src.MaxOccupancy,
                        src.Rank,
                        src.MinSize,
                        src.CostPerTile,
                        src.FixtureKitCost,
                        Money.Of(Math.Max(1m, adjustedBase), ledgerCurrency),
                        Money.Of(Math.Max(1m, adjustedRate), ledgerCurrency),
                        src.BaseQuality,
                        src.UnlockTier,
                        src.IsUnlocked,
                        0,
                        src.AttributeTags));
                }

                var newUnits = new List<Unit>();
                int unitSeq = 101;
                for (int i = 0; i < newRoomTypes.Count; i++)
                {
                    RoomType rt = newRoomTypes[i];
                    if (!rt.IsUnlocked) continue;
                    for (int k = 0; k < 2; k++)
                    {
                        string unitNumber = $"{unitSeq++}";
                        newUnits.Add(new Unit(
                            UnitId.From(GameSessionFactory.CreateDeterministicGuid($"branch_unit|{targetBranch.BranchId}|{unitNumber}")),
                            null,
                            unitNumber,
                            rt.Id,
                            rt.MaxOccupancy,
                            rt.AttributeTags));
                    }
                }

                engine.ReplaceActivePropertyForBranchSwitch(
                    newHotel,
                    newGrid,
                    newRoomTypes,
                    newUnits,
                    Array.Empty<Employee>(),
                    Array.Empty<RivalHotelState>());

                Hotelium.Simulation.Systems.RivalCompetitionSystem.SeedRivalsForCountry(engine.World, country.CountryCode);
                AutoPlacer.PlaceStarterStub(engine, chargeCost: false);
                engine.SeedStarterTeam();

                targetBranch.RoomCount = engine.World.Units.Count;
                targetBranch.UnlockedFloors = engine.World.FloorGrid.UnlockedFloors;
            }

            _buildUndoStack.Clear();
            DrainAndPublishEvents(engine);

            var ok = CommandResult.Ok();
            Journal.Record(engine.TotalGameMinutes, nameof(SwitchActiveHotel), new SwitchActiveHotelCommand(branchId), ok);
            return ok;
        }

        public CommandResult UpgradeBranchHotel(string branchId)
        {
            if (!TryRequireMutableEngine(out SimulationEngine? engine, out CommandResult? guardErr))
            {
                return guardErr!;
            }

            DomainResult res = engine!.UpgradeBranchHotel(branchId);
            DrainAndPublishEvents(engine);
            CommandResult result = res.IsSuccess
                ? CommandResult.Ok()
                : CommandResult.Fail(res.ErrorCode ?? "BRANCH_UPGRADE_FAILED", res.ErrorMessage ?? "Failed to upgrade branch hotel.");
            Journal.Record(engine.TotalGameMinutes, nameof(UpgradeBranchHotel), new UpgradeBranchHotelCommand(branchId), result);
            return result;
        }

        public CommandResult ResolveExecutiveDecision(string decisionId, int optionIndex)
        {
            if (!TryRequireMutableEngine(out SimulationEngine? engine, out CommandResult? guardErr))
            {
                return guardErr!;
            }

            DomainResult res = engine!.ResolveExecutiveDecision(decisionId, optionIndex);
            DrainAndPublishEvents(engine);
            CommandResult result = res.IsSuccess
                ? CommandResult.Ok()
                : CommandResult.Fail(res.ErrorCode ?? "DECISION_RESOLVE_FAILED", res.ErrorMessage ?? "Failed to resolve decision.");
            Journal.Record(engine.TotalGameMinutes, nameof(ResolveExecutiveDecision), new ResolveExecutiveDecisionCommand(decisionId, optionIndex), result);
            return result;
        }

        public ResearchViewDto GetResearchView()
        {
            if (_engine == null)
            {
                return new ResearchViewDto();
            }

            SimulationWorld w = _engine.World;
            ResearchState rs = w.Research;
            decimal cash = w.Ledger.CurrentBalance.Amount;
            IReadOnlyList<ResearchNodeDefinition> allNodes = ResearchCatalog.All;

            var nodeDtos = new List<ResearchNodeDto>(allNodes.Count);
            int completedCount = 0;
            for (int i = 0; i < allNodes.Count; i++)
            {
                ResearchNodeDefinition def = allNodes[i];
                bool completed = rs.IsCompleted(def.Id);
                if (completed) completedCount++;

                bool inProgress = string.Equals(rs.ActiveNodeId, def.Id, StringComparison.Ordinal);
                bool prereqsMet = true;
                for (int p = 0; p < def.PrerequisiteIds.Length; p++)
                {
                    if (!rs.IsCompleted(def.PrerequisiteIds[p]))
                    {
                        prereqsMet = false;
                        break;
                    }
                }

                nodeDtos.Add(new ResearchNodeDto
                {
                    Id = def.Id,
                    Name = def.Name,
                    Description = def.Description,
                    Category = def.Category,
                    Cost = def.Cost,
                    DaysRequired = def.DaysRequired,
                    PrerequisiteIds = def.PrerequisiteIds,
                    UnlockSummary = def.UnlockSummary,
                    IsCompleted = completed,
                    IsInProgress = inProgress,
                    PrerequisitesMet = prereqsMet,
                    CanAfford = cash >= def.Cost,
                    ProgressDays = inProgress ? rs.ActiveDaysProgress : (completed ? def.DaysRequired : 0)
                });
            }

            List<HotelConceptDto> conceptDtos = BuildConceptDtos(w);
            ResearchNodeDefinition? activeDef = !string.IsNullOrEmpty(rs.ActiveNodeId)
                ? ResearchCatalog.GetById(rs.ActiveNodeId)
                : null;

            return new ResearchViewDto
            {
                CompletedCount = completedCount,
                TotalCount = allNodes.Count,
                ActiveNodeId = rs.ActiveNodeId,
                ActiveNodeName = activeDef?.Name,
                ActiveNodeDescription = activeDef?.Description,
                ActiveProgressDays = rs.ActiveDaysProgress,
                ActiveRequiredDays = rs.ActiveDaysRequired,
                ActiveConcept = w.Empire.ActiveConcept,
                Nodes = nodeDtos,
                Concepts = conceptDtos
            };
        }

        public WorldMapViewDto GetWorldMapView()
        {
            if (_engine == null)
            {
                return new WorldMapViewDto();
            }

            SimulationWorld w = _engine.World;
            w.Empire.EnsureStarterBranch(w.Hotel.Name);
            CountryDefinition activeCountry = CountryMarketCatalog.GetOrDefault(w.Empire.ActiveCountryCode);
            HotelConceptDefinition activeConcept = HotelConceptCatalog.Get(w.Empire.ActiveConcept);

            var branchByCountry = new Dictionary<string, OwnedHotelBranch>(StringComparer.OrdinalIgnoreCase);
            var branchDtos = new List<OwnedHotelBranchDto>(w.Empire.Branches.Count);
            for (int i = 0; i < w.Empire.Branches.Count; i++)
            {
                OwnedHotelBranch b = w.Empire.Branches[i];
                if (!branchByCountry.ContainsKey(b.CountryCode))
                {
                    branchByCountry[b.CountryCode] = b;
                }

                CountryDefinition bc = CountryMarketCatalog.GetOrDefault(b.CountryCode);
                HotelConceptDefinition bConcept = HotelConceptCatalog.Get(b.Concept);
                bool isActive = string.Equals(b.BranchId, w.Empire.ActiveBranchId, StringComparison.Ordinal);

                branchDtos.Add(new OwnedHotelBranchDto
                {
                    BranchId = b.BranchId,
                    HotelName = b.HotelName,
                    CountryCode = b.CountryCode,
                    CityName = bc.CityName,
                    Concept = b.Concept,
                    ConceptName = bConcept.DisplayName,
                    Level = b.Level,
                    MaxLevel = 5,
                    RoomCount = isActive ? w.Units.Count : b.RoomCount,
                    UnlockedFloors = isActive ? w.FloorGrid.UnlockedFloors : b.UnlockedFloors,
                    StarRating = isActive ? w.Reputation.StarRating : b.StarRating,
                    EstimatedDailyRevenue = b.EstimatedDailyRevenue,
                    EstimatedDailyProfit = b.EstimatedDailyProfit,
                    MarketSharePercent = b.MarketSharePercent,
                    UpgradeCost = b.Level < 5 ? 15000m * b.Level : 0m,
                    IsActive = isActive
                });
            }

            IReadOnlyList<CountryDefinition> allCountries = CountryMarketCatalog.All;
            var countryDtos = new List<CountryMarketDto>(allCountries.Count);
            for (int i = 0; i < allCountries.Count; i++)
            {
                CountryDefinition c = allCountries[i];
                bool unlocked = string.IsNullOrEmpty(c.RequiredResearchId) || w.Research.IsCompleted(c.RequiredResearchId);
                bool owned = branchByCountry.TryGetValue(c.CountryCode, out OwnedHotelBranch? ownedBranch);
                bool isActive = string.Equals(c.CountryCode, w.Empire.ActiveCountryCode, StringComparison.OrdinalIgnoreCase);
                ResearchNodeDefinition? reqDef = !string.IsNullOrEmpty(c.RequiredResearchId)
                    ? ResearchCatalog.GetById(c.RequiredResearchId)
                    : null;

                var rivalDtos = new List<CountryRivalPreviewDto>(c.Rivals.Length);
                for (int r = 0; r < c.Rivals.Length; r++)
                {
                    CountryRivalTemplate rt = c.Rivals[r];
                    rivalDtos.Add(new CountryRivalPreviewDto
                    {
                        Id = rt.Id,
                        Name = rt.Name,
                        Archetype = rt.Archetype,
                        BaseRate = rt.BaseRate,
                        QualityScore = rt.QualityScore
                    });
                }

                countryDtos.Add(new CountryMarketDto
                {
                    CountryCode = c.CountryCode,
                    CountryName = c.CountryName,
                    CityName = c.CityName,
                    CurrencyCode = c.CurrencyCode,
                    MapX = c.MapX,
                    MapY = c.MapY,
                    RequiredResearchId = c.RequiredResearchId,
                    RequiredResearchName = reqDef?.Name,
                    IsUnlocked = unlocked,
                    IsOwned = owned,
                    IsActive = isActive,
                    OwnedBranchId = ownedBranch?.BranchId,
                    LandAcquisitionCost = c.LandAcquisitionCost,
                    DemandMultiplier = c.DemandMultiplier,
                    AdrMultiplier = c.AdrMultiplier,
                    WageMultiplier = c.WageMultiplier,
                    BuildCostMultiplier = c.BuildCostMultiplier,
                    ChallengeTitle = c.ChallengeTitle,
                    ChallengeDescription = c.ChallengeDescription,
                    PrimarySegmentsSummary = c.PrimarySegmentsSummary,
                    Rivals = rivalDtos
                });
            }

            List<HotelConceptDto> allConcepts = BuildConceptDtos(w);
            var unlockedConcepts = new List<HotelConceptDto>(allConcepts.Count);
            for (int i = 0; i < allConcepts.Count; i++)
            {
                if (allConcepts[i].IsUnlocked)
                {
                    unlockedConcepts.Add(allConcepts[i]);
                }
            }

            return new WorldMapViewDto
            {
                ActiveBranchId = w.Empire.ActiveBranchId,
                ActiveCountryCode = w.Empire.ActiveCountryCode,
                ActiveCityName = activeCountry.CityName,
                ActiveConceptName = activeConcept.DisplayName,
                OwnedHotelsCount = w.Empire.Branches.Count,
                TotalEmpireDailyProfit = w.Empire.TotalEmpireDailyProfitLastDay,
                GlobalCash = w.Ledger.CurrentBalance.Amount,
                Countries = countryDtos,
                Branches = branchDtos,
                UnlockedConcepts = unlockedConcepts
            };
        }

        public IReadOnlyList<ExecutiveDecisionDto> GetExecutiveDecisionsView()
        {
            if (_engine == null)
            {
                return Array.Empty<ExecutiveDecisionDto>();
            }

            SimulationWorld w = _engine.World;
            int dayIndex = _engine.Clock.DayIndex;
            decimal cash = w.Ledger.CurrentBalance.Amount;
            List<ExecutiveDecisionItem> pending = w.Decisions.GetPendingDecisions();
            var list = new List<ExecutiveDecisionDto>(pending.Count);

            for (int i = 0; i < pending.Count; i++)
            {
                ExecutiveDecisionItem item = pending[i];
                var opts = new List<ExecutiveDecisionOptionDto>(item.Options.Count);
                for (int o = 0; o < item.Options.Count; o++)
                {
                    ExecutiveDecisionOption opt = item.Options[o];
                    bool canAfford = opt.CashDelta >= 0m || cash >= -opt.CashDelta;
                    opts.Add(new ExecutiveDecisionOptionDto
                    {
                        OptionIndex = opt.OptionIndex,
                        Label = opt.Label,
                        EffectSummary = opt.EffectSummary,
                        CashDelta = opt.CashDelta,
                        CanAfford = canAfford
                    });
                }

                list.Add(new ExecutiveDecisionDto
                {
                    Id = item.Id,
                    Title = item.Title,
                    Description = item.Description,
                    CategoryTag = item.CategoryTag,
                    SpawnedOnDay = item.SpawnedOnDay,
                    ExpiresOnDay = item.ExpiresOnDay,
                    DaysRemaining = Math.Max(0, item.ExpiresOnDay - dayIndex),
                    Options = opts
                });
            }

            return list;
        }

        private static List<HotelConceptDto> BuildConceptDtos(SimulationWorld w)
        {
            IReadOnlyList<HotelConceptDefinition> all = HotelConceptCatalog.All;
            var list = new List<HotelConceptDto>(all.Count);
            for (int i = 0; i < all.Count; i++)
            {
                HotelConceptDefinition def = all[i];
                bool unlocked = string.IsNullOrEmpty(def.RequiredResearchId) || w.Research.IsCompleted(def.RequiredResearchId);
                list.Add(new HotelConceptDto
                {
                    Concept = def.Concept,
                    DisplayName = def.DisplayName,
                    RequiredResearchId = def.RequiredResearchId,
                    IsUnlocked = unlocked,
                    IsActive = w.Empire.ActiveConcept == def.Concept,
                    DemandMultiplier = def.DemandMultiplier,
                    AdrMultiplier = def.AdrMultiplier,
                    BuildCostMultiplier = def.BuildCostMultiplier,
                    UpkeepMultiplier = def.UpkeepMultiplier,
                    SatisfactionBonus = def.SatisfactionBonus,
                    Summary = def.Summary
                });
            }

            return list;
        }

        private static (decimal Cost, string? RequiredResearchId, bool ResearchUnlocked) GetNextFloorInfo(FloorGrid grid, ResearchState research)
        {
            if (grid.UnlockedFloors >= FloorGrid.MaxFloors)
            {
                return (0m, null, false);
            }

            decimal cost;
            string reqId;
            switch (grid.UnlockedFloors)
            {
                case 1:
                    reqId = "arch_floor_2";
                    cost = 18000m;
                    break;
                case 2:
                    reqId = "arch_floor_3";
                    cost = 32000m;
                    break;
                case 3:
                    reqId = "arch_floor_4_5";
                    cost = 50000m;
                    break;
                default:
                    reqId = "arch_floor_4_5";
                    cost = 75000m;
                    break;
            }

            return (cost, reqId, research.IsCompleted(reqId));
        }

        [DataContract]
        private sealed class BranchPropertyStateDto
        {
            [DataMember] public HotelSaveData Hotel { get; set; } = new HotelSaveData();
            [DataMember] public string ImportedAtUtcIso { get; set; } = string.Empty;
            [DataMember] public FloorGridSaveData FloorGrid { get; set; } = new FloorGridSaveData();
            [DataMember] public List<RoomTypeSaveData> RoomTypes { get; set; } = new List<RoomTypeSaveData>();
            [DataMember] public List<UnitSaveData> Units { get; set; } = new List<UnitSaveData>();
            [DataMember] public List<GuestSaveData> Guests { get; set; } = new List<GuestSaveData>();
            [DataMember] public List<ReservationSaveData> Reservations { get; set; } = new List<ReservationSaveData>();
            [DataMember] public List<StaySaveData> Stays { get; set; } = new List<StaySaveData>();
            [DataMember] public List<EmployeeSaveData> Employees { get; set; } = new List<EmployeeSaveData>();
            [DataMember] public List<OperationalTaskSaveData> Tasks { get; set; } = new List<OperationalTaskSaveData>();
            [DataMember] public List<GuestAgentSaveData> GuestAgents { get; set; } = new List<GuestAgentSaveData>();
            [DataMember] public List<HotelIncidentSaveData> Incidents { get; set; } = new List<HotelIncidentSaveData>();
            [DataMember] public List<RivalHotelSaveData> Rivals { get; set; } = new List<RivalHotelSaveData>();
        }

        private static string SerializeBranchState(SimulationWorldSnapshot snap)
        {
            HotelSaveData hotelDto = SavePayloadMapper.MapHotel(snap.Hotel);
            string importedIso = hotelDto.ImportedAtUtc.ToString("O", CultureInfo.InvariantCulture);
            hotelDto.ImportedAtUtc = default;

            var dto = new BranchPropertyStateDto
            {
                Hotel = hotelDto,
                ImportedAtUtcIso = importedIso,
                FloorGrid = SavePayloadMapper.MapFloorGrid(snap.FloorGrid),
                RoomTypes = SavePayloadMapper.MapRoomTypes(snap.RoomTypes),
                Units = SavePayloadMapper.MapUnits(snap.Units),
                Guests = SavePayloadMapper.MapGuests(snap.Guests),
                Reservations = SavePayloadMapper.MapReservations(snap.Reservations),
                Stays = SavePayloadMapper.MapStays(snap.Stays),
                Employees = SavePayloadMapper.MapEmployees(snap.Employees),
                Tasks = SavePayloadMapper.MapTasks(snap.Tasks),
                GuestAgents = SavePayloadMapper.MapGuestAgents(snap.GuestAgents),
                Incidents = SavePayloadMapper.MapIncidents(snap.Incidents),
                Rivals = SavePayloadMapper.MapRivals(snap.Rivals)
            };

            var serializer = new DataContractJsonSerializer(typeof(BranchPropertyStateDto));
            using (var ms = new MemoryStream())
            {
                serializer.WriteObject(ms, dto);
                return Encoding.UTF8.GetString(ms.ToArray());
            }
        }

        private static BranchPropertyStateDto DeserializeBranchState(string json)
        {
            byte[] bytes = Encoding.UTF8.GetBytes(json);
            var serializer = new DataContractJsonSerializer(typeof(BranchPropertyStateDto));
            using (var ms = new MemoryStream(bytes))
            {
                var dto = (BranchPropertyStateDto)serializer.ReadObject(ms)!;
                if (!string.IsNullOrWhiteSpace(dto.ImportedAtUtcIso) &&
                    DateTimeOffset.TryParse(dto.ImportedAtUtcIso, CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind, out DateTimeOffset parsed))
                {
                    dto.Hotel.ImportedAtUtc = parsed;
                }
                return dto;
            }
        }

        public CommandResult RefreshCandidates(bool chargeFee = true)
        {
            if (!TryRequireMutableEngine(out SimulationEngine? engine, out CommandResult? guardErr))
            {
                return guardErr!;
            }

            DomainResult res = engine!.RefreshCandidates(chargeFee);
            DrainAndPublishEvents(engine);

            CommandResult result = res.IsSuccess
                ? CommandResult.Ok()
                : CommandResult.Fail(res.ErrorCode ?? "REFRESH_FAILED", res.ErrorMessage ?? "Failed to refresh candidates.");

            if (result.IsSuccess)
            {
                _eventBus.Publish(new CandidatePoolRefreshedEvent(engine.World.CandidatePool.Count, chargeFee));
                AppendLog(engine.TotalGameMinutes, nameof(CandidatePoolRefreshedEvent), $"Refreshed {engine.World.CandidatePool.Count} candidates.");
            }

            Journal.Record(engine.TotalGameMinutes, nameof(RefreshCandidates), new RefreshCandidatesCommand(chargeFee), result);
            return result;
        }

        public CommandResult TriggerEmergencyRepair(UnitId unitId)
        {
            if (!TryRequireMutableEngine(out SimulationEngine? engine, out CommandResult? guardErr))
            {
                return guardErr!;
            }

            DomainResult res = engine!.TriggerEmergencyRepair(unitId);
            DrainAndPublishEvents(engine);

            CommandResult result = res.IsSuccess
                ? CommandResult.Ok()
                : CommandResult.Fail(res.ErrorCode ?? "REPAIR_FAILED", res.ErrorMessage ?? "Emergency repair failed.");

            Journal.Record(engine.TotalGameMinutes, nameof(TriggerEmergencyRepair), new EmergencyRepairRoomCommand(unitId), result);
            return result;
        }

        // ─────────────────────────────────────────────────────────────────────
        // Market & Finance Commands
        // ─────────────────────────────────────────────────────────────────────

        public CommandResult<decimal> SetRoomTypeRate(RoomTypeId roomTypeId, decimal nightlyAmount)
        {
            if (!TryRequireMutableEngine(out SimulationEngine? engine, out CommandResult? guardErr))
            {
                return CommandResult<decimal>.Fail(guardErr!.ErrorCode!, guardErr.ErrorMessage!);
            }

            DomainResult<Money> res = engine!.SetRoomTypeRate(roomTypeId, nightlyAmount);
            CommandResult<decimal> result = res.IsSuccess
                ? CommandResult<decimal>.Ok(res.Value.Amount)
                : CommandResult<decimal>.Fail(res.ErrorCode ?? "PRICE_FAILED", res.ErrorMessage ?? "Failed to update room rate.");

            if (result.IsSuccess)
            {
                _eventBus.Publish(new RoomPriceChangedEvent(roomTypeId, res.Value.Amount, res.Value.CurrencyCode));
                AppendLog(engine.TotalGameMinutes, nameof(RoomPriceChangedEvent), $"Room rate updated to {res.Value.ToDisplayString()}.");
            }

            Journal.Record(engine.TotalGameMinutes, nameof(SetRoomTypeRate), new SetRoomPriceCommand(roomTypeId, nightlyAmount), result);
            return result;
        }

        public CommandResult SetMarketingTier(MarketingTier tier)
        {
            if (!TryRequireMutableEngine(out SimulationEngine? engine, out CommandResult? guardErr))
            {
                return guardErr!;
            }

            DomainResult res = engine!.SetMarketingTier(tier);
            CommandResult result = res.IsSuccess
                ? CommandResult.Ok()
                : CommandResult.Fail(res.ErrorCode ?? "MARKETING_FAILED", res.ErrorMessage ?? "Failed to set marketing tier.");

            if (result.IsSuccess)
            {
                _eventBus.Publish(new MarketingCampaignChangedEvent(tier));
                AppendLog(engine.TotalGameMinutes, nameof(MarketingCampaignChangedEvent), $"Marketing tier set to {tier}.");
            }

            Journal.Record(engine.TotalGameMinutes, nameof(SetMarketingTier), new SetMarketingCampaignCommand(tier), result);
            return result;
        }

        public CommandResult<LoanId> TakeLoan(LoanTier tier)
        {
            if (!TryRequireMutableEngine(out SimulationEngine? engine, out CommandResult? guardErr))
            {
                return CommandResult<LoanId>.Fail(guardErr!.ErrorCode!, guardErr.ErrorMessage!);
            }

            DomainResult<Loan> res = engine!.TakeLoan(tier);
            DrainAndPublishEvents(engine);

            CommandResult<LoanId> result = res.IsSuccess && res.Value != null
                ? CommandResult<LoanId>.Ok(res.Value.Id)
                : CommandResult<LoanId>.Fail(res.ErrorCode ?? "LOAN_FAILED", res.ErrorMessage ?? "Failed to take loan.");

            Journal.Record(engine.TotalGameMinutes, nameof(TakeLoan), new TakeLoanCommand(tier), result);
            return result;
        }

        public CommandResult RepayLoan(LoanId loanId, decimal amount)
        {
            if (!TryRequireMutableEngine(out SimulationEngine? engine, out CommandResult? guardErr))
            {
                return guardErr!;
            }

            DomainResult res = engine!.RepayLoan(loanId, amount);
            DrainAndPublishEvents(engine);

            CommandResult result = res.IsSuccess
                ? CommandResult.Ok()
                : CommandResult.Fail(res.ErrorCode ?? "REPAY_FAILED", res.ErrorMessage ?? "Loan repayment failed.");

            Journal.Record(engine.TotalGameMinutes, nameof(RepayLoan), new RepayLoanCommand(loanId, amount), result);
            return result;
        }

        // ─────────────────────────────────────────────────────────────────────
        // Simulation Loop
        // ─────────────────────────────────────────────────────────────────────

        public CommandResult SetSpeed(SimulationSpeed speed)
        {
            if (_engine == null)
            {
                return CommandResult.Fail("NO_ACTIVE_GAME", "No active game session.");
            }

            if (_engine.World.Hotel.IsBankrupt)
            {
                return CommandResult.Fail("GAME_OVER", "Simulation clock is frozen after bankruptcy.");
            }

            SimulationSpeed prev = _engine.Speed;
            _engine.SetSpeed(speed);
            if (speed != SimulationSpeed.Paused)
            {
                _lastNonZeroSpeed = speed;
            }

            if (prev != speed)
            {
                _eventBus.Publish(new SimulationSpeedChangedEvent(prev, speed));
            }

            return CommandResult.Ok();
        }

        public CommandResult TogglePause()
        {
            if (_engine == null)
            {
                return CommandResult.Fail("NO_ACTIVE_GAME", "No active game session.");
            }

            return _engine.Speed == SimulationSpeed.Paused
                ? SetSpeed(_lastNonZeroSpeed == SimulationSpeed.Paused ? SimulationSpeed.Normal1x : _lastNonZeroSpeed)
                : SetSpeed(SimulationSpeed.Paused);
        }

        public TickResultDto Advance(double realDeltaSeconds)
        {
            if (_engine == null)
            {
                return new TickResultDto();
            }

            TickBatchResult batch = _engine.Advance(realDeltaSeconds);
            var criticalAlerts = new List<string>();
            int published = PublishEvents(batch.Events, criticalAlerts) + DrainAndPublishEvents(_engine, criticalAlerts);
            return MapTickResult(_engine, batch, published, criticalAlerts);
        }

        public TickResultDto AdvanceTicks(int count)
        {
            if (_engine == null)
            {
                return new TickResultDto();
            }

            TickBatchResult batch = _engine.AdvanceTicks(count);
            var criticalAlerts = new List<string>();
            int published = PublishEvents(batch.Events, criticalAlerts) + DrainAndPublishEvents(_engine, criticalAlerts);
            return MapTickResult(_engine, batch, published, criticalAlerts);
        }

        public TickResultDto AdvanceDays(int days)
        {
            if (_engine == null)
            {
                return new TickResultDto();
            }

            TickBatchResult batch = _engine.AdvanceDays(days);
            var criticalAlerts = new List<string>();
            int published = PublishEvents(batch.Events, criticalAlerts) + DrainAndPublishEvents(_engine, criticalAlerts);
            return MapTickResult(_engine, batch, published, criticalAlerts);
        }

        // ─────────────────────────────────────────────────────────────────────
        // Save / Load
        // ─────────────────────────────────────────────────────────────────────

        public Task<CommandResult> SaveGameAsync(
            string slotId,
            string? displayName = null,
            CancellationToken cancellationToken = default)
            => SaveGameInternalAsync(slotId, displayName ?? slotId, isAutosave: false, emitFailureEvent: true, cancellationToken);

        private async Task<CommandResult> SaveGameInternalAsync(
            string slotId,
            string displayName,
            bool isAutosave,
            bool emitFailureEvent,
            CancellationToken cancellationToken)
        {
            if (_engine == null)
            {
                return CommandResult.Fail("NO_ACTIVE_GAME", "No active game session to save.");
            }

            // Capture immutable snapshot synchronously before async IO to prevent state tearing.
            SimulationWorldSnapshot worldSnapshot = _engine.ExportSaveData();
            GameSavePayload payload = SavePayloadMapper.ToSavePayload(worldSnapshot);

            var summary = new SaveSummaryData
            {
                HotelName = worldSnapshot.Hotel.Name,
                CurrencyCode = worldSnapshot.Hotel.CurrencyCode,
                DayNumber = _engine.Clock.DayNumber,
                CashBalance = worldSnapshot.Ledger.CurrentBalance.Amount,
                StarRating = worldSnapshot.Reputation.StarRating,
                RoomCount = _engine.Navigation.BuiltGuestRoomCount,
                IsBankrupt = worldSnapshot.Hotel.IsBankrupt
            };

            var request = new SaveWriteRequest
            {
                SlotId = slotId,
                DisplayName = string.IsNullOrWhiteSpace(displayName) ? slotId : displayName,
                GameVersion = GameVersion,
                BalanceConfigVersion = _engine.Config.Version,
                SavedAtUtc = _utcNow(),
                Summary = summary,
                Payload = payload
            };

            SaveOperationResult saveRes = await _saveRepository
                .SaveAsync(request, cancellationToken)
                .ConfigureAwait(false);

            if (!saveRes.IsSuccess)
            {
                string code = saveRes.ErrorCode ?? "SAVE_WRITE_FAILED";
                string msg = saveRes.ErrorMessage ?? "Save operation failed.";
                if (emitFailureEvent)
                {
                    _eventBus.Publish(new SaveFailedNotification(slotId, code, msg, isAutosave));
                }

                return CommandResult.Fail(code, msg);
            }

            _eventBus.Publish(new GameSavedEvent(slotId, request.DisplayName, summary.DayNumber));
            AppendLog(_engine.TotalGameMinutes, nameof(GameSavedEvent), $"Saved slot '{slotId}' (Day {summary.DayNumber}).");
            return CommandResult.Ok();
        }

        public async Task<CommandResult> LoadGameAsync(
            string slotId,
            bool useBackup = false,
            CancellationToken cancellationToken = default)
        {
            CommandResult<BalanceConfig> cfgRes = EnsureConfigLoaded();
            if (!cfgRes.IsSuccess || cfgRes.Value == null)
            {
                return CommandResult.Fail(cfgRes.ErrorCode ?? "CONFIG_LOAD_FAILED", cfgRes.ErrorMessage ?? "Failed to load balance config.");
            }

            SaveLoadResult loadRes = await _saveRepository
                .LoadAsync(slotId, useBackup, cancellationToken)
                .ConfigureAwait(false);

            if (!loadRes.IsSuccess || loadRes.Payload == null)
            {
                string code = loadRes.ErrorCode ?? $"SAVE_{loadRes.Status.ToString().ToUpperInvariant()}";
                string msg = loadRes.ErrorMessage ?? "Failed to load save slot.";
                LastLoadFailure = new SaveRecoveryInfoDto
                {
                    SlotId = slotId,
                    ErrorCode = code,
                    ErrorMessage = msg,
                    BackupAvailable = loadRes.BackupAvailable,
                    LatestAutosaveSlotId = loadRes.LatestAutosaveSlotId
                };

                return CommandResult.Fail(code, msg);
            }

            SimulationEngine restored = GameSessionFactory.RestoreFromPayload(loadRes.Payload, cfgRes.Value);
            _engine = restored;
            _lastSnapshot = ReconstructSnapshotFromEngine(restored);
            _lastNonZeroSpeed = restored.Speed == SimulationSpeed.Paused ? SimulationSpeed.Normal1x : restored.Speed;
            LastLoadFailure = null;
            _eventLog.Clear();
            _nextLogSeq = 1;
            Journal.Clear();
            _buildUndoStack.Clear();

            _eventBus.Publish(new GameLoadedEvent(slotId, useBackup, restored.World.Hotel.Id, restored.Clock.DayNumber));
            AppendLog(restored.TotalGameMinutes, nameof(GameLoadedEvent), $"Loaded slot '{slotId}'{(useBackup ? " (backup)" : string.Empty)} at Day {restored.Clock.DayNumber}.");
            return CommandResult.Ok();
        }

        public IReadOnlyList<SaveSlotSummaryDto> ListSaveSlots()
            => _saveRepository.ListSaveSlots();

        public async Task<CommandResult> DeleteSaveSlotAsync(
            string slotId,
            CancellationToken cancellationToken = default)
        {
            SaveOperationResult res = await _saveRepository.DeleteSlotAsync(slotId, cancellationToken).ConfigureAwait(false);
            return res.IsSuccess
                ? CommandResult.Ok()
                : CommandResult.Fail(res.ErrorCode ?? "SAVE_DELETE_FAILED", res.ErrorMessage ?? "Failed to delete save slot.");
        }

        // ─────────────────────────────────────────────────────────────────────
        // Determinism & Integrity
        // ─────────────────────────────────────────────────────────────────────

        public string ComputeStateHash()
            => _engine != null ? _engine.ComputeStateHash() : string.Empty;

        public string ComputeLedgerHash()
        {
            if (_engine == null)
            {
                return string.Empty;
            }

            Ledger ledger = _engine.World.Ledger;
            var sb = new StringBuilder(1024);
            sb.Append(ledger.CurrencyCode).Append('|')
              .Append(ledger.CurrentBalance.Amount.ToString("0.00####", CultureInfo.InvariantCulture)).Append('|')
              .Append(ledger.Transactions.Count).Append('\n');

            IReadOnlyList<FinancialTransaction> txs = ledger.Transactions;
            for (int i = 0; i < txs.Count; i++)
            {
                FinancialTransaction tx = txs[i];
                sb.Append(tx.Id).Append('|')
                  .Append(tx.GameMinute).Append('|')
                  .Append(tx.BusinessDay.DayIndex).Append('|')
                  .Append((int)tx.Category).Append('|')
                  .Append(tx.SignedAmount.Amount.ToString("0.00####", CultureInfo.InvariantCulture)).Append('|')
                  .Append(tx.Description).Append('|')
                  .Append(tx.ReferenceId.HasValue ? tx.ReferenceId.Value.ToString("D") : "N")
                  .Append('\n');
            }

            using (SHA256 sha = SHA256.Create())
            {
                byte[] hash = sha.ComputeHash(Encoding.UTF8.GetBytes(sb.ToString()));
                var hex = new StringBuilder(hash.Length * 2);
                for (int i = 0; i < hash.Length; i++)
                {
                    hex.Append(hash[i].ToString("x2", CultureInfo.InvariantCulture));
                }

                return hex.ToString();
            }
        }

        // ─────────────────────────────────────────────────────────────────────
        // Read-Model Queries (Zero Mutable Domain Leaks)
        // ─────────────────────────────────────────────────────────────────────

        public KpiSummaryDto GetKpiSummary()
        {
            if (_engine == null)
            {
                return new KpiSummaryDto();
            }

            SimulationWorld w = _engine.World;
            BalanceConfig cfg = _engine.Config;
            _engine.Navigation.EnsureCacheValid(w.FloorGrid);

            DailyFinancialSnapshot? latestSnap = w.Ledger.DailySnapshots.Count > 0
                ? w.Ledger.DailySnapshots[w.Ledger.DailySnapshots.Count - 1]
                : null;

            int activeStaff = 0;
            for (int i = 0; i < w.SortedEmployees.Count; i++)
            {
                if (w.SortedEmployees[i].State != EmployeeState.Resigned)
                {
                    activeStaff++;
                }
            }

            decimal cash = w.Ledger.CurrentBalance.Amount;
            bool isOverdraft = cash < 0m;
            int daysRemaining = Math.Max(0, cfg.OverdraftGraceDays - w.Hotel.ConsecutiveOverdraftDays);
            int tierIndex = Math.Max(1, (int)w.Hotel.CurrentTier);
            DifficultyPresetConfig preset = cfg.GetDifficultyPreset(w.Hotel.Difficulty);
            int builtRooms = _engine.Navigation.BuiltGuestRoomCount;
            decimal dailyRent = Hotelium.Simulation.Systems.EconomyAndAuditSystem.ComputeDailyRent(
                cfg, preset, tierIndex, w.FloorGrid.Width * w.FloorGrid.Height, _engine.Clock.DayIndex);
            decimal dailyUtilities = Hotelium.Simulation.Systems.EconomyAndAuditSystem.ComputeDailyUtilities(
                cfg, preset, tierIndex, builtRooms);
            decimal dailyInterest = Hotelium.Simulation.Systems.EconomyAndAuditSystem.ComputeDailyOverdraftInterest(cfg, cash);
            decimal dailyFines = w.Compliance.ComputeDailyFineTotal();
            decimal dailyTaxAccrual = Hotelium.Simulation.Systems.EconomyAndAuditSystem.ComputeDailyPropertyTaxAccrual(
                preset, latestSnap?.OperatingProfit.Amount ?? 0m, latestSnap?.AvailableRooms ?? w.CountBookableUnits());
            decimal dailyPrestige = Hotelium.Simulation.Systems.EconomyAndAuditSystem.ComputeDailyPrestigeUpkeep(cfg, preset, tierIndex);
            decimal dailyPayroll = 0m;
            for (int i = 0; i < w.SortedEmployees.Count; i++)
            {
                if (w.SortedEmployees[i].State != EmployeeState.Resigned)
                {
                    dailyPayroll += w.SortedEmployees[i].DailySalaryAccrual.Amount;
                }
            }
            decimal dailyMkt = cfg.GetMarketingTierConfig(w.Marketing.ActiveTier).DailyCost;
            decimal projectedNet = (latestSnap?.RoomRevenue.Amount ?? 0m) - (dailyRent + dailyUtilities + dailyPrestige + dailyFines + dailyInterest + dailyPayroll + dailyMkt);
            bool crisisActive = w.Hotel.IsInCrisisRecovery(_engine.Clock.DayIndex);
            int crisisDaysLeft = crisisActive ? Math.Max(0, w.Hotel.CrisisRecoveryUntilDay - _engine.Clock.DayIndex) : 0;

            return new KpiSummaryDto
            {
                HotelName = w.Hotel.Name,
                ExternalCode = w.Hotel.ExternalRef?.ExternalCode ?? string.Empty,
                City = w.Hotel.Location.City,
                CountryCode = w.Hotel.Location.CountryCode,
                CurrencyCode = w.Hotel.CurrencyCode,
                CurrencySymbol = w.Ledger.CurrentBalance.GetSymbol(),
                DayNumber = _engine.Clock.DayNumber,
                DayIndex = _engine.Clock.DayIndex,
                MinuteOfDay = _engine.Clock.MinuteOfDay,
                FormattedTime = _engine.Clock.CurrentTime.ToString(),
                TotalGameMinutes = _engine.TotalGameMinutes,
                SimulationSpeed = _engine.Speed,
                CashBalance = cash,
                ReputationScore = w.Reputation.Score,
                StarRating = w.Reputation.StarRating,
                BookableRoomCount = w.CountBookableUnits(),
                TotalPlacedRooms = w.FloorGrid.Rooms.Count,
                TotalImportedUnits = w.Units.Count,
                StaffCount = activeStaff,
                OccupancyPercent = latestSnap?.OccupancyPercent ?? 0f,
                Adr = latestSnap?.Adr.Amount ?? 0m,
                RevPar = latestSnap?.RevPar.Amount ?? 0m,
                TodayOperatingProfit = latestSnap?.OperatingProfit.Amount ?? 0m,
                CashRunwayDays = latestSnap?.CashRunwayDays ?? 999f,
                IsOverdraft = isOverdraft,
                ConsecutiveOverdraftDays = w.Hotel.ConsecutiveOverdraftDays,
                OverdraftDaysRemaining = daysRemaining,
                CurrentTier = w.Hotel.CurrentTier,
                ProfitableMonthsCount = w.Hotel.ProfitableMonthsCount,
                IsBankrupt = w.Hotel.IsBankrupt,
                BankruptcyCause = w.Hotel.BankruptcyCause,
                HasHousekeepingRoom = _engine.Navigation.HasConnectedHousekeepingRoom,
                HasStaffRoom = _engine.Navigation.HasConnectedStaffRoom,
                HasReception = _engine.Navigation.PrimaryReception != null,
                TurnedAwayToday = w.Hotel.TurnedAwayTodayCount,
                TotalTurnedAway = w.Hotel.TotalTurnedAwayCount,
                TodayWeather = cfg.Calendar.GetWeatherForDay(_engine.Clock.DayIndex),
                IsWeekend = _engine.Clock.CurrentDate.IsFridayOrSaturday,
                ActiveCalendarEvent = cfg.Calendar.GetActiveEvent(_engine.Clock.DayIndex)?.Name ?? string.Empty,
                Goppar = latestSnap?.Goppar.Amount ?? 0m,
                DirectSharePct = 100f - w.OtaSharePercent,
                PrestigePoints = w.PrestigePoints,
                ActiveIncidentCount = w.CountActiveIncidents(),
                Difficulty = w.Hotel.Difficulty,
                ProjectedDailyNetCashFlow = decimal.Round(projectedNet, 2, MidpointRounding.AwayFromZero),
                DailyRentAmount = dailyRent,
                DailyUtilitiesAmount = dailyUtilities,
                DailyPropertyTaxAccrual = dailyTaxAccrual,
                DailyInterestAmount = dailyInterest,
                DailyInspectionFinesAmount = dailyFines,
                TotalRenovationSpend = w.Hotel.TotalRenovationSpend,
                InsolvencyWarningActive = w.Hotel.IsInsolvencyWarning,
                InsolvencyDaysRemaining = w.Hotel.InsolvencyRecoveryDaysRemaining,
                ConsecutiveNegativeDays = w.Hotel.ConsecutiveOverdraftDays,
                OverdraftInterestRateDaily = cfg.Challenge.OverdraftDailyInterestRate,
                EconomicPhase = w.MacroEconomy.Phase,
                MacroDemandMultiplier = w.MacroEconomy.LaggedDemandIndex,
                MacroWageMultiplier = w.MacroEconomy.PhaseWageMultiplier,
                EconomicForecast = w.MacroEconomy.ForecastSummary,
                NextInspectionDayNumber = w.Compliance.NextInspectionDayIndex + 1,
                UnresolvedViolationCount = w.Compliance.UnresolvedViolationCount,
                CrisisRecoveryActive = crisisActive,
                CrisisRecoveryDaysRemaining = crisisDaysLeft,
                ActiveResearchName = !string.IsNullOrEmpty(w.Research.ActiveNodeId)
                    ? ResearchCatalog.GetById(w.Research.ActiveNodeId)?.Name
                    : null,
                ActiveResearchProgressDays = w.Research.ActiveDaysProgress,
                ActiveResearchRequiredDays = w.Research.ActiveDaysRequired,
                CompletedResearchCount = w.Research.CompletedNodeIds.Count,
                TotalResearchCount = ResearchCatalog.All.Count,
                ActiveCountryCode = w.Empire.ActiveCountryCode,
                ActiveCountryName = CountryMarketCatalog.GetOrDefault(w.Empire.ActiveCountryCode).CountryName,
                ActiveCityName = CountryMarketCatalog.GetOrDefault(w.Empire.ActiveCountryCode).CityName,
                ActiveConceptName = HotelConceptCatalog.Get(w.Empire.ActiveConcept).DisplayName,
                OwnedHotelsCount = Math.Max(1, w.Empire.Branches.Count),
                EmpireDailyProfit = w.Empire.TotalEmpireDailyProfitLastDay,
                PendingDecisionsCount = w.Decisions.GetPendingDecisions().Count,
                UnlockedFloors = w.FloorGrid.UnlockedFloors
            };
        }

        public FloorGridReadModel GetGridView()
        {
            if (_engine == null)
            {
                return new FloorGridReadModel();
            }

            SimulationWorld w = _engine.World;
            FloorGrid g = w.FloorGrid;
            BalanceConfig cfg = _engine.Config;

            var rooms = new List<PlacedRoomDto>(g.Rooms.Count);
            for (int i = 0; i < g.Rooms.Count; i++)
            {
                rooms.Add(MapPlacedRoomDto(w, cfg, g.Rooms[i], _engine.Clock.DayIndex));
            }

            bool canExpand = (int)w.Hotel.CurrentTier >= (int)ProgressionTier.Tier3CityHotel &&
                             w.Ledger.CurrentBalance.Amount >= cfg.Tier3ExpandCost;

            var nextFloor = GetNextFloorInfo(g, w.Research);

            return new FloorGridReadModel
            {
                Width = g.Width,
                Height = g.Height,
                ExpansionCount = g.ExpansionCount,
                EntranceX = g.EntranceTile.X,
                EntranceY = g.EntranceTile.Y,
                TopologyVersion = g.TopologyVersion,
                CanExpand = canExpand,
                ExpandCost = cfg.Tier3ExpandCost,
                ExpandAddWidth = cfg.Tier3ExpandWidth,
                ExpandAddHeight = cfg.Tier3ExpandHeight,
                UnlockedFloors = g.UnlockedFloors,
                MaxFloors = FloorGrid.MaxFloors,
                NextFloorCost = nextFloor.Cost,
                NextFloorRequiredResearchId = nextFloor.RequiredResearchId,
                NextFloorResearchUnlocked = nextFloor.ResearchUnlocked,
                Rooms = rooms
            };
        }

        public RoomDetailDto? GetRoomDetails(PlacedRoomId placedRoomId)
        {
            if (_engine == null)
            {
                return null;
            }

            SimulationWorld w = _engine.World;
            PlacedRoom? room = w.FloorGrid.GetRoomById(placedRoomId);
            if (room == null)
            {
                return null;
            }

            PlacedRoomDto dto = MapPlacedRoomDto(w, _engine.Config, room, _engine.Clock.DayIndex);
            Unit? unit = room.LinkedUnitId.HasValue ? w.GetUnit(room.LinkedUnitId.Value) : null;
            RoomType? rt = room.RoomTypeId.HasValue ? w.GetRoomType(room.RoomTypeId.Value) : null;

            string? guestName = null;
            if (unit?.CurrentReservationId.HasValue == true)
            {
                Reservation? res = w.GetReservation(unit.CurrentReservationId.Value);
                if (res != null)
                {
                    guestName = w.GetGuest(res.GuestId)?.DisplayName;
                }
            }

            return new RoomDetailDto
            {
                Room = dto,
                NightlyRate = rt?.PlayerNightlyRate.Amount,
                CurrencyCode = w.Hotel.CurrencyCode,
                MaxOccupancy = unit?.MaxOccupancy ?? rt?.MaxOccupancy,
                CurrentReservationId = unit?.CurrentReservationId,
                CurrentGuestName = guestName,
                AttributeTags = unit != null
                    ? (IReadOnlyList<string>)new List<string>(unit.AttributeTags)
                    : (rt != null ? (IReadOnlyList<string>)new List<string>(rt.AttributeTags) : Array.Empty<string>())
            };
        }

        public IReadOnlyList<RoomTypeViewDto> GetRoomTypesView()
        {
            if (_engine == null)
            {
                return Array.Empty<RoomTypeViewDto>();
            }

            SimulationWorld w = _engine.World;
            BalanceConfig cfg = _engine.Config;
            var list = new List<RoomTypeViewDto>(w.SortedRoomTypes.Count);

            for (int i = 0; i < w.SortedRoomTypes.Count; i++)
            {
                RoomType rt = w.SortedRoomTypes[i];
                int total = 0;
                int placed = 0;
                int bookable = 0;
                int occupied = 0;

                for (int u = 0; u < w.SortedUnits.Count; u++)
                {
                    Unit unit = w.SortedUnits[u];
                    if (unit.RoomTypeId != rt.Id) continue;
                    total++;
                    if (unit.PlacedRoomId.HasValue) placed++;
                    if (unit.IsBookable) bookable++;
                    if (unit.IsOccupied) occupied++;
                }

                float occPct = bookable > 0 ? ((float)occupied / bookable) * 100f : 0f;
                int minArea = rt.MinSize.Width * rt.MinSize.Height;

                list.Add(new RoomTypeViewDto
                {
                    Id = rt.Id,
                    Code = rt.Code,
                    Name = rt.Name,
                    Description = rt.Description,
                    Archetype = rt.Archetype,
                    MaxOccupancy = rt.MaxOccupancy,
                    MinWidth = rt.MinSize.Width,
                    MinHeight = rt.MinSize.Height,
                    CostPerTile = rt.CostPerTile.Amount,
                    FixtureKitCost = rt.FixtureKitCost.Amount,
                    MinBuildCost = (rt.CostPerTile.Amount * minArea) + rt.FixtureKitCost.Amount,
                    BaseNightlyPrice = rt.BaseNightlyPrice.Amount,
                    PlayerNightlyRate = rt.PlayerNightlyRate.Amount,
                    MinAllowedRate = rt.GetMinAllowedRate(cfg.MinRateMultiplier).Amount,
                    MaxAllowedRate = rt.GetMaxAllowedRate(cfg.MaxRateMultiplier).Amount,
                    CurrencyCode = rt.BaseNightlyPrice.CurrencyCode,
                    BaseQuality = rt.BaseQuality,
                    UnlockTier = rt.UnlockTier,
                    IsUnlocked = rt.IsUnlocked,
                    ImportedUnitCount = rt.ImportedUnitCount,
                    TotalUnits = total,
                    PlacedUnitCount = placed,
                    UnplacedUnitCount = total - placed,
                    BookableUnitCount = bookable,
                    OccupiedUnitCount = occupied,
                    OccupancyPercent = occPct,
                    AttributeTags = new List<string>(rt.AttributeTags)
                });
            }

            return list;
        }

        public IReadOnlyList<UnitViewDto> GetUnitsView()
        {
            if (_engine == null)
            {
                return Array.Empty<UnitViewDto>();
            }

            SimulationWorld w = _engine.World;
            var list = new List<UnitViewDto>(w.SortedUnits.Count);

            for (int i = 0; i < w.SortedUnits.Count; i++)
            {
                Unit u = w.SortedUnits[i];
                RoomType? rt = w.GetRoomType(u.RoomTypeId);

                list.Add(new UnitViewDto
                {
                    Id = u.Id,
                    UnitNumber = u.UnitNumber,
                    RoomTypeId = u.RoomTypeId,
                    RoomTypeCode = rt?.Code ?? string.Empty,
                    RoomTypeName = rt?.Name ?? string.Empty,
                    PlacedRoomId = u.PlacedRoomId,
                    MaxOccupancy = u.MaxOccupancy,
                    Condition = u.Condition,
                    Maintenance = u.Maintenance,
                    WearLevel = u.WearLevel,
                    IsOccupied = u.IsOccupied,
                    IsConnected = u.IsConnected,
                    IsBookable = u.IsBookable,
                    IsReadyForCheckIn = u.IsReadyForCheckIn,
                    CurrentReservationId = u.CurrentReservationId,
                    AttributeTags = new List<string>(u.AttributeTags)
                });
            }

            return list;
        }

        public StaffRosterReadModel GetStaffView()
        {
            if (_engine == null)
            {
                return new StaffRosterReadModel();
            }

            SimulationWorld w = _engine.World;
            string currency = w.Hotel.CurrencyCode;
            decimal totalPayroll = 0m;

            var employees = new List<EmployeeViewDto>(w.SortedEmployees.Count);
            for (int i = 0; i < w.SortedEmployees.Count; i++)
            {
                Employee e = w.SortedEmployees[i];
                if (e.State != EmployeeState.Resigned)
                {
                    totalPayroll += e.MonthlySalary.Amount;
                }

                OperationalTask? task = e.CurrentTaskId.HasValue ? w.GetTask(e.CurrentTaskId.Value) : null;
                employees.Add(new EmployeeViewDto
                {
                    Id = e.Id,
                    DisplayName = e.DisplayName,
                    Role = e.Role,
                    Skill = e.Skill,
                    Morale = e.Morale,
                    Fatigue = e.Fatigue,
                    MonthlySalary = e.MonthlySalary.Amount,
                    CurrencyCode = currency,
                    ConsecutiveLowMoraleDays = e.ConsecutiveLowMoraleDays,
                    LowMoraleWarningIssued = e.LowMoraleWarningIssued,
                    ShiftStartMinuteOfDay = e.ShiftStartMinuteOfDay,
                    ShiftDurationMinutes = e.ShiftDurationMinutes,
                    State = e.State,
                    CurrentTileX = e.CurrentTile.X,
                    CurrentTileY = e.CurrentTile.Y,
                    MoveProgress = e.MoveProgress,
                    CurrentTaskId = e.CurrentTaskId,
                    CurrentTaskType = task?.Type,
                    TargetPlacedRoomId = task?.TargetPlacedRoomId,
                    PoachRiskActive = e.PoachRiskActive,
                    PoachExpiresOnDayNumber = e.PoachRiskActive ? e.PoachExpiresOnDay + 1 : 0,
                    PoachRivalId = e.PoachRivalId,
                    PoachOfferSalary = e.PoachOfferSalary,
                    RetentionProtectedUntilDayNumber = e.RetentionProtectedUntilDay > _engine.Clock.DayIndex ? e.RetentionProtectedUntilDay + 1 : 0
                });
            }

            var candidates = new List<EmployeeCandidateDto>(w.CandidatePool.Count);
            for (int i = 0; i < w.CandidatePool.Count; i++)
            {
                EmployeeCandidate c = w.CandidatePool[i];
                candidates.Add(new EmployeeCandidateDto
                {
                    CandidateId = c.CandidateId,
                    DisplayName = c.DisplayName,
                    Role = c.Role,
                    Skill = c.Skill,
                    MonthlySalary = c.MonthlySalary.Amount,
                    CurrencyCode = currency
                });
            }

            var openTasks = new List<OperationalTaskViewDto>(w.OpenTasks.Count);
            for (int i = 0; i < w.OpenTasks.Count; i++)
            {
                OperationalTask t = w.OpenTasks[i];
                openTasks.Add(new OperationalTaskViewDto
                {
                    Id = t.Id,
                    Type = t.Type,
                    RequiredRole = t.RequiredRole,
                    Priority = t.Priority,
                    TargetPlacedRoomId = t.TargetPlacedRoomId,
                    TargetUnitId = t.TargetUnitId,
                    AssignedEmployeeId = t.AssignedEmployeeId,
                    BaseDurationMinutes = t.BaseDurationMinutes,
                    RemainingWorkMinutes = t.RemainingWorkMinutes,
                    Status = t.Status,
                    CreatedAtGameMinute = t.CreatedAtGameMinute
                });
            }

            int activeHousekeepers = 0;
            for (int i = 0; i < employees.Count; i++)
            {
                if (employees[i].Role == EmployeeRole.Housekeeper && employees[i].State != EmployeeState.Resigned)
                {
                    activeHousekeepers++;
                }
            }
            int bookableRooms = w.CountBookableUnits();
            // Cornell hospitality ratio: ~13 rooms per housekeeper attendant (soft constraint).
            int recommendedHousekeepers = bookableRooms == 0 ? 0 : Math.Max(1, (int)Math.Ceiling(bookableRooms / 13.0));
            float roomsPerHousekeeper = activeHousekeepers > 0 ? (float)bookableRooms / activeHousekeepers : bookableRooms;

            return new StaffRosterReadModel
            {
                CurrencyCode = currency,
                TotalMonthlyPayroll = totalPayroll,
                CandidateRefreshFee = _engine.Config.CandidateRefreshFee,
                Employees = employees,
                Candidates = candidates,
                OpenTasks = openTasks,
                StaffPolicy = w.StaffPolicy.Clone(),
                ActiveHousekeepers = activeHousekeepers,
                RecommendedHousekeepers = recommendedHousekeepers,
                RoomsPerHousekeeper = roomsPerHousekeeper,
                IsHousekeepingUnderstaffed = activeHousekeepers < recommendedHousekeepers
            };
        }

        public FinanceDashboardReadModel GetFinanceView(int rangeDays = 30)
        {
            if (_engine == null)
            {
                return new FinanceDashboardReadModel();
            }

            int clampedRange = rangeDays < 1 ? 30 : rangeDays;
            Ledger ledger = _engine.World.Ledger;
            string currency = ledger.CurrencyCode;

            IReadOnlyList<DailyFinancialSnapshot> allSnaps = ledger.DailySnapshots;
            int startIdx = Math.Max(0, allSnaps.Count - clampedRange);
            var snaps = new List<DailyFinancialSnapshotDto>(allSnaps.Count - startIdx);

            decimal totalRev = 0m;
            decimal totalOpEx = 0m;
            decimal totalOpProfit = 0m;
            decimal totalCapEx = 0m;
            decimal totalDebt = 0m;
            decimal totalNetCash = 0m;
            float sumOcc = 0f;
            decimal sumAdr = 0m;
            decimal sumRevPar = 0m;
            decimal sumGoppar = 0m;
            decimal latestGoppar = 0m;
            float latestRunway = 999f;

            for (int i = startIdx; i < allSnaps.Count; i++)
            {
                DailyFinancialSnapshot s = allSnaps[i];
                totalRev += s.RoomRevenue.Amount;
                totalOpEx += s.OperatingExpenses.Amount;
                totalOpProfit += s.OperatingProfit.Amount;
                totalCapEx += s.CapExNet.Amount;
                totalDebt += s.DebtService.Amount;
                totalNetCash += s.NetCashFlow.Amount;
                sumOcc += s.OccupancyPercent;
                sumAdr += s.Adr.Amount;
                sumRevPar += s.RevPar.Amount;
                sumGoppar += s.Goppar.Amount;
                latestGoppar = s.Goppar.Amount;
                latestRunway = s.CashRunwayDays;

                snaps.Add(new DailyFinancialSnapshotDto
                {
                    DayIndex = s.Day.DayIndex,
                    DayNumber = s.Day.DayNumber,
                    HouseCount = s.HouseCount,
                    OutOfOrderCount = s.OutOfOrderCount,
                    AvailableRooms = s.AvailableRooms,
                    SoldRooms = s.SoldRooms,
                    RoomRevenue = s.RoomRevenue.Amount,
                    OperatingExpenses = s.OperatingExpenses.Amount,
                    OperatingProfit = s.OperatingProfit.Amount,
                    CapExNet = s.CapExNet.Amount,
                    DebtService = s.DebtService.Amount,
                    NetCashFlow = s.NetCashFlow.Amount,
                    OccupancyPercent = s.OccupancyPercent,
                    Adr = s.Adr.Amount,
                    RevPar = s.RevPar.Amount,
                    EndingCash = s.EndingCash.Amount,
                    CashRunwayDays = s.CashRunwayDays,
                    AncillaryRevenue = s.AncillaryRevenue.Amount,
                    Goppar = s.Goppar.Amount
                });
            }

            int snapCount = snaps.Count;
            IReadOnlyList<FinancialTransaction> allTx = ledger.Transactions;
            decimal totalCommissions = 0m;
            decimal totalAncillary = 0m;
            decimal totalServiceRecovery = 0m;
            for (int i = 0; i < allTx.Count; i++)
            {
                FinancialTransaction t = allTx[i];
                if (t.Category == TransactionCategory.ChannelCommission) totalCommissions -= t.SignedAmount.Amount;
                else if (t.Category == TransactionCategory.AncillaryRevenue) totalAncillary += t.SignedAmount.Amount;
                else if (t.Category == TransactionCategory.ServiceRecovery) totalServiceRecovery -= t.SignedAmount.Amount;
            }
            int txLimit = Math.Min(100, allTx.Count);
            var recentTx = new List<TransactionViewDto>(txLimit);
            for (int i = allTx.Count - 1; i >= allTx.Count - txLimit; i--)
            {
                FinancialTransaction tx = allTx[i];
                recentTx.Add(new TransactionViewDto
                {
                    Id = tx.Id,
                    GameMinute = tx.GameMinute,
                    DayNumber = tx.BusinessDay.DayNumber,
                    Category = tx.Category,
                    SignedAmount = tx.SignedAmount.Amount,
                    CurrencyCode = currency,
                    Description = tx.Description,
                    ReferenceId = tx.ReferenceId
                });
            }

            KpiSummaryDto kpi = GetKpiSummary();
            int lookbackMin = Math.Max(0, _engine.Clock.DayIndex - _engine.Config.Challenge.LoanCovenantLookbackDays);
            int recentLoans = _engine.World.CountLoansOriginatedSince(lookbackMin);
            decimal covenantPct = recentLoans * _engine.Config.Challenge.LoanCovenantSurchargePerPriorLoan * 100m;

            return new FinanceDashboardReadModel
            {
                CurrencyCode = currency,
                CurrentBalance = ledger.CurrentBalance.Amount,
                LedgerIntegrityValid = ledger.VerifyIntegrity(),
                OverdraftLimit = _engine.Config.OverdraftLimit,
                RangeDays = clampedRange,
                TotalRoomRevenue = totalRev,
                TotalOperatingExpenses = totalOpEx,
                TotalOperatingProfit = totalOpProfit,
                TotalCapExNet = totalCapEx,
                TotalDebtService = totalDebt,
                TotalNetCashFlow = totalNetCash,
                AverageOccupancyPercent = snapCount > 0 ? sumOcc / snapCount : 0f,
                AverageAdr = snapCount > 0 ? decimal.Round(sumAdr / snapCount, 2, MidpointRounding.AwayFromZero) : 0m,
                AverageRevPar = snapCount > 0 ? decimal.Round(sumRevPar / snapCount, 2, MidpointRounding.AwayFromZero) : 0m,
                LatestCashRunwayDays = latestRunway,
                DailySnapshots = snaps,
                RecentTransactions = recentTx,
                Goppar = latestGoppar,
                AverageGoppar = snapCount > 0 ? decimal.Round(sumGoppar / snapCount, 2, MidpointRounding.AwayFromZero) : 0m,
                DirectSharePct = 100f - _engine.World.OtaSharePercent,
                TotalChannelCommissions = totalCommissions,
                TotalAncillaryRevenue = totalAncillary,
                TotalServiceRecovery = totalServiceRecovery,
                ProjectedDailyNetCashFlow = kpi.ProjectedDailyNetCashFlow,
                DailyRentAmount = kpi.DailyRentAmount,
                DailyUtilitiesAmount = kpi.DailyUtilitiesAmount,
                DailyPropertyTaxAccrual = kpi.DailyPropertyTaxAccrual,
                DailyInterestAmount = kpi.DailyInterestAmount,
                DailyInspectionFinesAmount = kpi.DailyInspectionFinesAmount,
                TotalRenovationSpend = kpi.TotalRenovationSpend,
                InsolvencyWarningActive = kpi.InsolvencyWarningActive,
                InsolvencyDaysRemaining = kpi.InsolvencyDaysRemaining,
                ConsecutiveNegativeDays = kpi.ConsecutiveNegativeDays,
                OverdraftInterestRateDaily = kpi.OverdraftInterestRateDaily,
                RecentLoansInWindow = recentLoans,
                LoanCovenantSurchargePct = covenantPct
            };
        }

        public LoansReadModel GetLoansView()
        {
            if (_engine == null)
            {
                return new LoansReadModel();
            }

            SimulationWorld w = _engine.World;
            BalanceConfig cfg = _engine.Config;
            string currency = w.Hotel.CurrencyCode;

            int activeCount = 0;
            decimal totalRemaining = 0m;
            var loans = new List<LoanViewDto>(w.SortedLoans.Count);
            for (int i = 0; i < w.SortedLoans.Count; i++)
            {
                Loan l = w.SortedLoans[i];
                if (!l.IsPaidOff)
                {
                    activeCount++;
                    totalRemaining += l.RemainingPrincipal.Amount;
                }

                loans.Add(new LoanViewDto
                {
                    Id = l.Id,
                    Tier = l.Tier,
                    OriginalPrincipal = l.OriginalPrincipal.Amount,
                    RemainingPrincipal = l.RemainingPrincipal.Amount,
                    MonthlyInterestRate = l.MonthlyInterestRate,
                    TermMonths = l.TermMonths,
                    RemainingMonths = l.RemainingMonths,
                    OriginatedOnDayNumber = l.OriginatedOnDay.DayNumber,
                    ScheduledMonthlyPrincipal = l.ScheduledMonthlyPrincipal.Amount,
                    NextMonthlyInterest = l.CalculateMonthlyInterest().Amount,
                    IsPaidOff = l.IsPaidOff,
                    CurrencyCode = currency
                });
            }

            var offers = new List<LoanOfferDto>(cfg.LoanTiers.Count);
            for (int i = 0; i < cfg.LoanTiers.Count; i++)
            {
                LoanTierConfig t = cfg.LoanTiers[i];
                bool unlocked = (int)w.Hotel.CurrentTier >= (int)t.RequiredProgressionTier &&
                                w.Reputation.Score >= t.MinReputation &&
                                w.Hotel.ProfitableMonthsCount >= t.MinProfitableMonths;
                bool active = w.HasUnpaidLoanOfTier(t.Tier);

                offers.Add(new LoanOfferDto
                {
                    Tier = t.Tier,
                    Principal = t.Principal,
                    MonthlyInterestRate = t.MonthlyInterestRate,
                    TermMonths = t.TermMonths,
                    IsUnlocked = unlocked,
                    IsAlreadyActive = active,
                    CanTakeNow = unlocked && !active && activeCount < cfg.MaxConcurrentLoans && !w.Hotel.IsBankrupt,
                    RequiredProgressionTier = t.RequiredProgressionTier,
                    MinReputation = t.MinReputation,
                    MinProfitableMonths = t.MinProfitableMonths,
                    CriteriaSummary = $"Requires {t.RequiredProgressionTier}, Rep >= {t.MinReputation:0}, Profitable months >= {t.MinProfitableMonths}",
                    CurrencyCode = currency
                });
            }

            int lookbackMin = Math.Max(0, _engine.Clock.DayIndex - cfg.Challenge.LoanCovenantLookbackDays);
            int recentLoans = w.CountLoansOriginatedSince(lookbackMin);
            decimal covenantPct = recentLoans * cfg.Challenge.LoanCovenantSurchargePerPriorLoan * 100m;

            return new LoansReadModel
            {
                CurrencyCode = currency,
                MaxConcurrentLoans = cfg.MaxConcurrentLoans,
                ActiveLoanCount = activeCount,
                TotalRemainingDebt = totalRemaining,
                RecentLoansInWindow = recentLoans,
                NextLoanCovenantSurchargePct = covenantPct,
                Loans = loans,
                Offers = offers
            };
        }

        public MarketDashboardReadModel GetMarketView()
        {
            if (_engine == null)
            {
                return new MarketDashboardReadModel();
            }

            SimulationWorld w = _engine.World;
            BalanceConfig cfg = _engine.Config;
            string currency = w.Hotel.CurrencyCode;

            MarketingTier activeTier = w.Marketing.ActiveTier;
            MarketingTierConfig activeCfg = cfg.GetMarketingTierConfig(activeTier);

            var offers = new List<MarketingTierOfferDto>(cfg.MarketingTiers.Count);
            for (int i = 0; i < cfg.MarketingTiers.Count; i++)
            {
                MarketingTierConfig t = cfg.MarketingTiers[i];
                bool unlocked = t.Tier == MarketingTier.None ||
                                ((int)w.Hotel.CurrentTier >= (int)t.RequiredProgressionTier &&
                                 w.Reputation.Score >= t.MinReputation);

                offers.Add(new MarketingTierOfferDto
                {
                    Tier = t.Tier,
                    DailyCost = t.DailyCost,
                    DemandMultiplier = t.DemandMultiplier,
                    IsUnlocked = unlocked,
                    IsActive = t.Tier == activeTier,
                    RequiredProgressionTier = t.RequiredProgressionTier,
                    MinReputation = t.MinReputation,
                    CurrencyCode = currency
                });
            }

            var segmentCounts = new Dictionary<GuestSegment, int>();
            int totalGuests = w.Guests.Count;
            for (int i = 0; i < totalGuests; i++)
            {
                GuestSegment seg = w.Guests[i].Segment;
                segmentCounts[seg] = segmentCounts.TryGetValue(seg, out int c) ? c + 1 : 1;
            }

            var shares = new List<SegmentShareDto>(cfg.GuestSegments.Count);
            for (int i = 0; i < cfg.GuestSegments.Count; i++)
            {
                GuestSegment seg = cfg.GuestSegments[i].Segment;
                int count = segmentCounts.TryGetValue(seg, out int c) ? c : 0;
                shares.Add(new SegmentShareDto
                {
                    Segment = seg,
                    GuestCount = count,
                    SharePercent = totalGuests > 0 ? ((float)count / totalGuests) * 100f : 0f
                });
            }

            int dayIdx = _engine.Clock.DayIndex;
            var rawUpcoming = cfg.Calendar.GetUpcomingEvents(dayIdx, lookAheadDays: 120);
            var upcomingEvents = new List<CalendarEventViewDto>(rawUpcoming.Count);
            for (int i = 0; i < rawUpcoming.Count; i++)
            {
                var entry = rawUpcoming[i];
                upcomingEvents.Add(new CalendarEventViewDto
                {
                    Name = entry.Event.Name,
                    StartDayOfYear = entry.Event.StartDayOfYear,
                    EndDayOfYear = entry.Event.EndDayOfYear,
                    DemandMultiplier = entry.Event.DemandMultiplier,
                    DaysUntil = entry.DaysUntil,
                    Description = entry.Event.Description
                });
            }
            decimal latestGoppar = w.Ledger.DailySnapshots.Count > 0
                ? w.Ledger.DailySnapshots[w.Ledger.DailySnapshots.Count - 1].Goppar.Amount
                : 0m;
            var shareRes = Hotelium.Simulation.Systems.RivalCompetitionSystem.ComputeCurrentMarketShare(w, cfg, dayIdx);

            return new MarketDashboardReadModel
            {
                CurrencyCode = currency,
                ActiveMarketingTier = activeTier,
                ActiveMarketingDailyCost = activeCfg.DailyCost,
                ActiveMarketingDemandMultiplier = activeCfg.DemandMultiplier,
                TurnedAwayToday = w.Hotel.TurnedAwayTodayCount,
                TotalTurnedAway = w.Hotel.TotalTurnedAwayCount,
                RoomTypePricing = GetRoomTypesView(),
                MarketingOffers = offers,
                SegmentShares = shares,
                OtaSharePercent = w.OtaSharePercent,
                DirectSharePct = 100f - w.OtaSharePercent,
                TodayWeather = cfg.Calendar.GetWeatherForDay(dayIdx),
                IsWeekend = _engine.Clock.CurrentDate.IsFridayOrSaturday,
                ActiveCalendarEvent = cfg.Calendar.GetActiveEvent(dayIdx)?.Name ?? string.Empty,
                UpcomingEvents = upcomingEvents,
                Goppar = latestGoppar,
                PlayerMarketShare = shareRes.PlayerShare,
                RivalDemandShareMultiplier = shareRes.DemandShareMultiplier,
                Rivals = GetRivalsView(),
                EconomicPhase = w.MacroEconomy.Phase,
                MacroDemandMultiplier = w.MacroEconomy.LaggedDemandIndex,
                MacroWageMultiplier = w.MacroEconomy.PhaseWageMultiplier,
                EconomicForecast = w.MacroEconomy.ForecastSummary,
                Compliance = GetComplianceView()
            };
        }

        public ReviewsReadModel GetReviewsView(int limit = 50)
        {
            if (_engine == null)
            {
                return new ReviewsReadModel();
            }

            ReputationState rep = _engine.World.Reputation;
            int clamped = limit < 1 ? 50 : limit;
            int take = Math.Min(clamped, rep.Reviews.Count);
            var list = new List<GuestReviewDto>(take);

            for (int i = rep.Reviews.Count - 1; i >= rep.Reviews.Count - take; i--)
            {
                GuestReview r = rep.Reviews[i];
                list.Add(new GuestReviewDto
                {
                    Id = r.Id,
                    ReservationId = r.ReservationId,
                    DayNumber = r.Day.DayNumber,
                    Segment = r.Segment,
                    OverallScore = r.OverallScore,
                    Cleanliness = r.Breakdown.Cleanliness,
                    RoomQuality = r.Breakdown.RoomQuality,
                    CheckInService = r.Breakdown.CheckInService,
                    ValueForMoney = r.Breakdown.ValueForMoney,
                    Facilities = r.Breakdown.Facilities,
                    Headline = r.Headline,
                    BodyRendered = r.BodyRendered,
                    PositiveDrivers = new List<string>(r.PositiveDrivers),
                    NegativeDrivers = new List<string>(r.NegativeDrivers),
                    IsCriticReview = r.IsCriticReview
                });
            }

            return new ReviewsReadModel
            {
                StarRating = rep.StarRating,
                ReputationScore = rep.Score,
                TotalReviews = rep.Reviews.Count,
                Reviews = list
            };
        }

        public ReservationsReadModel GetReservationsView(int limit = 100)
        {
            if (_engine == null)
            {
                return new ReservationsReadModel();
            }

            SimulationWorld w = _engine.World;
            string currency = w.Hotel.CurrencyCode;
            int confirmed = 0;
            int inHouse = 0;

            for (int i = 0; i < w.ActiveReservations.Count; i++)
            {
                ReservationStatus st = w.ActiveReservations[i].Status;
                if (st == ReservationStatus.Confirmed) confirmed++;
                else if (st == ReservationStatus.InHouse) inHouse++;
            }

            int clamped = limit < 1 ? 100 : limit;
            int take = Math.Min(clamped, w.Reservations.Count);
            var list = new List<ReservationViewDto>(take);

            for (int i = w.Reservations.Count - 1; i >= w.Reservations.Count - take; i--)
            {
                Reservation r = w.Reservations[i];
                Guest? guest = w.GetGuest(r.GuestId);
                Unit? unit = r.AssignedUnitId.HasValue ? w.GetUnit(r.AssignedUnitId.Value) : null;

                list.Add(new ReservationViewDto
                {
                    Id = r.Id,
                    GuestId = r.GuestId,
                    GuestName = guest?.DisplayName ?? string.Empty,
                    Segment = guest?.Segment ?? GuestSegment.Tourist,
                    RoomTypeId = r.RoomTypeId,
                    AssignedUnitId = r.AssignedUnitId,
                    AssignedUnitNumber = unit?.UnitNumber ?? string.Empty,
                    CheckInDayNumber = r.CheckInDate.DayNumber,
                    CheckOutDayNumber = r.CheckOutDate.DayNumber,
                    Nights = r.Nights,
                    PartySize = r.PartySize,
                    LockedNightlyRate = r.LockedNightlyRate.Amount,
                    TotalExpectedRevenue = r.TotalExpectedRevenue.Amount,
                    CurrencyCode = currency,
                    Status = r.Status,
                    Channel = r.Channel,
                    // Hidden until checkout so UI never spoils undercover critic identity!
                    IsRevealedCritic = r.CriticRevealed,
                    Traits = guest != null ? (IReadOnlyList<GuestTrait>)new List<GuestTrait>(guest.Traits) : Array.Empty<GuestTrait>(),
                    StayEventCount = r.StayEvents.Count
                });
            }

            return new ReservationsReadModel
            {
                ActiveCount = w.ActiveReservations.Count,
                ConfirmedCount = confirmed,
                InHouseCount = inHouse,
                TotalHistoricalCount = w.Reservations.Count,
                Reservations = list
            };
        }

        public ProgressionReadModel GetProgressionView()
        {
            if (_engine == null)
            {
                return new ProgressionReadModel();
            }

            SimulationWorld w = _engine.World;
            BalanceConfig cfg = _engine.Config;
            ProgressionTierStatusDto? nextTier = null;
            var allTiers = new List<ProgressionTierStatusDto>(cfg.ProgressionTiers.Count);

            for (int i = 0; i < cfg.ProgressionTiers.Count; i++)
            {
                ProgressionTierConfig tc = cfg.ProgressionTiers[i];
                bool unlocked = (int)tc.Tier <= (int)w.Hotel.CurrentTier;
                var dto = new ProgressionTierStatusDto
                {
                    Tier = tc.Tier,
                    IsUnlocked = unlocked,
                    MinBookableRooms = tc.MinBookableRooms,
                    MinReputation = tc.MinReputation,
                    MinProfitableMonths = tc.MinProfitableMonths,
                    MinCash = tc.MinCash
                };

                allTiers.Add(dto);
                if (!unlocked && nextTier == null)
                {
                    nextTier = dto;
                }
            }

            return new ProgressionReadModel
            {
                CurrentTier = w.Hotel.CurrentTier,
                CurrentBookableRooms = w.CountBookableUnits(),
                CurrentReputation = w.Reputation.Score,
                CurrentProfitableMonths = w.Hotel.ProfitableMonthsCount,
                CurrentCash = w.Ledger.CurrentBalance.Amount,
                CurrencyCode = w.Hotel.CurrencyCode,
                NextTier = nextTier,
                AllTiers = allTiers
            };
        }

        public IReadOnlyList<AgentProxyDto> GetAgentsView()
        {
            if (_engine == null)
            {
                return Array.Empty<AgentProxyDto>();
            }

            SimulationWorld w = _engine.World;
            double alpha = _engine.MoveInterpolationAlpha;
            var list = new List<AgentProxyDto>(w.SortedEmployees.Count);

            for (int i = 0; i < w.SortedEmployees.Count; i++)
            {
                Employee e = w.SortedEmployees[i];
                if (e.State == EmployeeState.Resigned)
                {
                    continue;
                }

                OperationalTask? task = e.CurrentTaskId.HasValue ? w.GetTask(e.CurrentTaskId.Value) : null;
                PlacedRoom? targetRoom = task?.TargetPlacedRoomId.HasValue == true
                    ? w.FloorGrid.GetRoomById(task.TargetPlacedRoomId.Value)
                    : null;

                float progress01 = 0f;
                if (task != null && task.BaseDurationMinutes > 0f)
                {
                    float done = task.BaseDurationMinutes - task.RemainingWorkMinutes;
                    progress01 = Clamp01(done / task.BaseDurationMinutes);
                }

                list.Add(new AgentProxyDto
                {
                    EmployeeId = e.Id,
                    DisplayName = e.DisplayName,
                    Role = e.Role,
                    State = e.State,
                    Skill = e.Skill,
                    Morale = e.Morale,
                    Fatigue = e.Fatigue,
                    ShiftStartMinuteOfDay = e.ShiftStartMinuteOfDay,
                    ShiftDurationMinutes = e.ShiftDurationMinutes,
                    MonthlySalary = e.MonthlySalary.Amount,
                    CurrentTileX = e.CurrentTile.X,
                    CurrentTileY = e.CurrentTile.Y,
                    MoveProgress = e.MoveProgress,
                    InterpolationAlpha = alpha,
                    CurrentTaskId = e.CurrentTaskId,
                    CurrentTaskType = task?.Type,
                    CurrentTaskProgress01 = progress01,
                    TargetPlacedRoomId = task?.TargetPlacedRoomId,
                    TargetTileX = targetRoom?.WorkAnchorTile.X,
                    TargetTileY = targetRoom?.WorkAnchorTile.Y,
                    LowMoraleWarning = e.LowMoraleWarningIssued || e.Morale < _engine.Config.LowMoraleSpeedThreshold,
                    PoachRiskActive = e.PoachRiskActive,
                    PoachExpiresOnDayNumber = e.PoachRiskActive ? e.PoachExpiresOnDay + 1 : 0,
                    PoachOfferSalary = e.PoachOfferSalary
                });
            }

            return list;
        }

        public IReadOnlyList<GuestProxyDto> GetGuestAgentsView()
        {
            if (_engine == null)
            {
                return Array.Empty<GuestProxyDto>();
            }

            SimulationWorld w = _engine.World;
            double alpha = _engine.MoveInterpolationAlpha;
            var list = new List<GuestProxyDto>(w.GuestAgents.Count);

            for (int i = 0; i < w.GuestAgents.Count; i++)
            {
                GuestAgent g = w.GuestAgents[i];
                list.Add(new GuestProxyDto
                {
                    ReservationId = g.ReservationId,
                    GuestId = g.GuestId,
                    DisplayName = g.DisplayName,
                    Segment = g.Segment,
                    PartySize = g.PartySize,
                    AssignedPlacedRoomId = g.AssignedPlacedRoomId,
                    AssignedUnitId = g.AssignedUnitId,
                    AssignedUnitNumber = g.AssignedUnitNumber,
                    VisualState = g.VisualState,
                    CurrentTileX = g.CurrentTile.X,
                    CurrentTileY = g.CurrentTile.Y,
                    TargetTileX = g.TargetTile.X,
                    TargetTileY = g.TargetTile.Y,
                    MoveProgress = g.MoveProgress,
                    InterpolationAlpha = alpha,
                    MoodScore = g.MoodScore,
                    StayNights = g.StayNights,
                    NightlyRate = g.NightlyRate
                });
            }

            return list;
        }

        public IReadOnlyList<ActiveTaskViewDto> GetActiveTasksView()
        {
            if (_engine == null)
            {
                return Array.Empty<ActiveTaskViewDto>();
            }

            SimulationWorld w = _engine.World;
            var list = new List<ActiveTaskViewDto>(w.OpenTasks.Count);

            for (int i = 0; i < w.OpenTasks.Count; i++)
            {
                OperationalTask t = w.OpenTasks[i];
                Employee? emp = t.AssignedEmployeeId.HasValue ? w.GetEmployee(t.AssignedEmployeeId.Value) : null;
                PlacedRoom? room = t.TargetPlacedRoomId.HasValue ? w.FloorGrid.GetRoomById(t.TargetPlacedRoomId.Value) : null;
                Unit? unit = t.TargetUnitId.HasValue ? w.GetUnit(t.TargetUnitId.Value) : null;

                string roomLabel = room != null
                    ? (room.Category == RoomCategory.GuestRoom ? (unit?.UnitNumber ?? "Guest Room") : room.Category.ToString())
                    : (unit?.UnitNumber ?? string.Empty);

                float progress01 = t.BaseDurationMinutes > 0f
                    ? Clamp01((t.BaseDurationMinutes - t.RemainingWorkMinutes) / t.BaseDurationMinutes)
                    : 0f;

                list.Add(new ActiveTaskViewDto
                {
                    TaskId = t.Id,
                    Type = t.Type,
                    RequiredRole = t.RequiredRole,
                    AssignedEmployeeId = t.AssignedEmployeeId,
                    AssignedEmployeeName = emp?.DisplayName ?? string.Empty,
                    TargetPlacedRoomId = t.TargetPlacedRoomId,
                    TargetRoomLabel = roomLabel,
                    TargetTileX = room?.WorkAnchorTile.X ?? w.FloorGrid.EntranceTile.X,
                    TargetTileY = room?.WorkAnchorTile.Y ?? w.FloorGrid.EntranceTile.Y,
                    Progress01 = progress01,
                    MinutesRemaining = t.RemainingWorkMinutes,
                    Status = t.Status
                });
            }

            return list;
        }

        public IReadOnlyList<ObjectiveStatusDto> GetStarterObjectives()
        {
            if (_engine == null)
            {
                return Array.Empty<ObjectiveStatusDto>();
            }

            SimulationWorld w = _engine.World;
            int totalCheckIns = w.Stays.Count;
            int totalFurniture = Hotelium.Simulation.Systems.FurnitureBonusHelper.CountTotalInstalledFurniture(w.FloorGrid);
            int activeBookings = w.ActiveReservations.Count;

            decimal totalRevenue = 0m;
            IReadOnlyList<FinancialTransaction> txs = w.Ledger.Transactions;
            for (int i = 0; i < txs.Count; i++)
            {
                if (txs[i].Category == TransactionCategory.RoomRevenue)
                {
                    totalRevenue += txs[i].SignedAmount.Amount;
                }
            }

            return new[]
            {
                BuildObjective("first_checkin", "Welcome Your First Guest", "Have a guest arrive and check in at Reception.", totalCheckIns, 1f),
                BuildObjective("first_upgrade", "Upgrade a Room", "Install furniture or equipment inside any room.", totalFurniture, 1f),
                BuildObjective("active_bookings", "Build Momentum", "Hold 2 or more active guest bookings at once.", activeBookings, 2f),
                BuildObjective("first_1000_revenue", "Earn \u20AC1,000 Revenue", "Collect \u20AC1,000 in room revenue.", (float)totalRevenue, 1000f)
            };
        }

        private static ObjectiveStatusDto BuildObjective(string id, string title, string description, float current, float target)
        {
            float clampedCurrent = current < 0f ? 0f : current;
            float progress = target > 0f ? Clamp01(clampedCurrent / target) : 1f;
            return new ObjectiveStatusDto
            {
                Id = id,
                Title = title,
                Description = description,
                IsCompleted = clampedCurrent >= target,
                CurrentValue = clampedCurrent,
                TargetValue = target,
                Progress01 = progress
            };
        }

        private static float Clamp01(float value)
        {
            if (value < 0f) return 0f;
            if (value > 1f) return 1f;
            return value;
        }

        public IReadOnlyList<EventLogEntryDto> GetEventLog(int limit = 100)
        {
            int clamped = limit < 1 ? 100 : limit;
            int take = Math.Min(clamped, _eventLog.Count);
            var list = new List<EventLogEntryDto>(take);
            for (int i = _eventLog.Count - 1; i >= _eventLog.Count - take; i--)
            {
                list.Add(_eventLog[i]);
            }

            return list;
        }

        public GameOverSummaryDto? GetBankruptcySummary()
        {
            if (_engine == null || !_engine.World.Hotel.IsBankrupt)
            {
                return null;
            }

            SimulationWorld w = _engine.World;
            BankruptcyReason reason = w.Hotel.BankruptcyCause ?? BankruptcyReason.OverdraftLimitExceeded;
            string reasonText = reason == BankruptcyReason.OverdraftLimitExceeded
                ? "Cash balance fell below the allowed overdraft limit."
                : reason == BankruptcyReason.InsolvencyCountdownExpired
                    ? "Insolvency recovery countdown expired with cash balance still negative."
                    : "Overdraft grace period expired with no eligible loans remaining.";

            return new GameOverSummaryDto
            {
                Reason = reason,
                ReasonText = reasonText,
                FinalCash = w.Ledger.CurrentBalance.Amount,
                CurrencyCode = w.Hotel.CurrencyCode,
                DaysSurvived = _engine.Clock.DayNumber,
                PeakBookableRooms = w.Hotel.PeakBookableRooms,
                PeakReputation = w.Hotel.PeakReputation,
                PeakRevPar = w.Hotel.PeakRevPar,
                TotalReviews = w.Reputation.Reviews.Count
            };
        }

        public GameSnapshotReadModel GetFullSnapshot(int financeRangeDays = 30, int reviewLimit = 50, int eventLimit = 100)
        {
            return new GameSnapshotReadModel
            {
                Kpi = GetKpiSummary(),
                Grid = GetGridView(),
                RoomTypes = GetRoomTypesView(),
                Units = GetUnitsView(),
                Staff = GetStaffView(),
                Finance = GetFinanceView(financeRangeDays),
                Loans = GetLoansView(),
                Market = GetMarketView(),
                Reviews = GetReviewsView(reviewLimit),
                Progression = GetProgressionView(),
                Agents = GetAgentsView(),
                Guests = GetGuestAgentsView(),
                ActiveTasks = GetActiveTasksView(),
                Objectives = GetStarterObjectives(),
                EventLog = GetEventLog(eventLimit),
                GameOver = GetBankruptcySummary(),
                ActiveIncidents = GetActiveIncidents(),
                LatestNightReport = GetLatestNightReport()
            };
        }

        public void Dispose()
        {
            if (_disposed) return;
            _disposed = true;
            Autosave.Dispose();
        }

        // ─────────────────────────────────────────────────────────────────────
        // Internal Helpers
        // ─────────────────────────────────────────────────────────────────────

        private CommandResult<BalanceConfig> EnsureConfigLoaded()
        {
            if (_activeConfig != null)
            {
                return CommandResult<BalanceConfig>.Ok(_activeConfig);
            }

            ConfigLoadResult loaded = _configLoader.Load();
            if (!loaded.IsSuccess || loaded.Config == null)
            {
                return CommandResult<BalanceConfig>.Fail("CONFIG_LOAD_FAILED", loaded.ErrorMessage ?? "Failed to load balance config.");
            }

            _activeConfig = loaded.Config;
            return CommandResult<BalanceConfig>.Ok(_activeConfig);
        }

        private bool TryRequireMutableEngine(out SimulationEngine? engine, out CommandResult? error)
        {
            engine = _engine;
            if (engine == null)
            {
                error = CommandResult.Fail("NO_ACTIVE_GAME", "No active game session. Start or load a game first.");
                return false;
            }

            if (engine.World.Hotel.IsBankrupt)
            {
                error = CommandResult.Fail("GAME_OVER", "Hotel is bankrupt. Load a save or restart the property.");
                return false;
            }

            error = null;
            return true;
        }

        private int DrainAndPublishEvents(SimulationEngine engine, List<string>? criticalAlerts = null)
            => PublishEvents(engine.DrainEvents(), criticalAlerts);

        private int PublishEvents(IReadOnlyList<IDomainEvent> events, List<string>? criticalAlerts = null)
        {
            if (events.Count == 0)
            {
                return 0;
            }

            for (int i = 0; i < events.Count; i++)
            {
                IDomainEvent evt = events[i];
                bool requiresPause = evt is ICriticalAlertEvent crit && crit.RequiresAutoPause;
                string message = DomainEventPublisher.FormatEventMessage(evt);
                AppendLog(evt.OccurredAtGameMinute, evt.GetType().Name, message, requiresPause);
                if (requiresPause && criticalAlerts != null)
                {
                    criticalAlerts.Add(message);
                }
            }

            DomainEventPublisher.PublishAll(_eventBus, events);
            return events.Count;
        }

        private void AppendLog(long totalGameMinutes, string eventType, string message, bool requiresAutoPause = false)
        {
            if (_eventLog.Count >= MaxEventLogEntries)
            {
                _eventLog.RemoveAt(0);
            }

            _eventLog.Add(new EventLogEntryDto
            {
                SequenceId = _nextLogSeq++,
                TotalGameMinutes = totalGameMinutes,
                DayNumber = (int)(totalGameMinutes / GameDate.MinutesPerDay) + 1,
                EventType = eventType,
                Message = message,
                RequiresAutoPause = requiresAutoPause
            });
        }

        private static TickResultDto MapTickResult(SimulationEngine engine, TickBatchResult batch, int published, List<string>? criticalAlerts = null)
        {
            bool autoPause = criticalAlerts != null && criticalAlerts.Count > 0;
            return new TickResultDto
            {
                TicksExecuted = batch.TicksExecuted,
                TotalGameMinutes = batch.TotalGameMinutes,
                DayNumber = engine.Clock.DayNumber,
                StoppedDueToBankruptcy = batch.StoppedDueToBankruptcy,
                EventsPublished = published,
                RequiresAutoPause = autoPause,
                CriticalAlerts = autoPause ? criticalAlerts!.ToArray() : Array.Empty<string>()
            };
        }

        private static PlacedRoomDto MapPlacedRoomDto(SimulationWorld w, BalanceConfig cfg, PlacedRoom r, int currentDayIndex)
        {
            Unit? unit = r.LinkedUnitId.HasValue ? w.GetUnit(r.LinkedUnitId.Value) : null;
            RoomType? rt = r.RoomTypeId.HasValue ? w.GetRoomType(r.RoomTypeId.Value) : null;

            var doors = new List<DoorDto>(r.Doors.Count);
            for (int d = 0; d < r.Doors.Count; d++)
            {
                DoorPlacement dp = r.Doors[d];
                doors.Add(new DoorDto
                {
                    RoomEdgeX = dp.RoomEdgeTile.X,
                    RoomEdgeY = dp.RoomEdgeTile.Y,
                    AdjacentX = dp.AdjacentTile.X,
                    AdjacentY = dp.AdjacentTile.Y
                });
            }

            string label = r.Category == RoomCategory.GuestRoom
                ? (unit != null ? unit.UnitNumber : (rt?.Code ?? "Room"))
                : r.Category.ToString();

            bool hasWarning = !r.IsConnectedToReception ||
                              (unit != null && (unit.Maintenance == MaintenanceState.OutOfOrder || unit.Maintenance == MaintenanceState.OutOfService || unit.Condition == UnitCondition.Dirty));

            float qualityScore = Hotelium.Simulation.Systems.FurnitureBonusHelper.ComputeRoomQualityScore(r, rt, cfg);
            int qualityStars = Hotelium.Simulation.Systems.FurnitureBonusHelper.ComputeRoomQualityStars(qualityScore);

            return new PlacedRoomDto
            {
                Id = r.Id,
                Category = r.Category,
                RoomTypeId = r.RoomTypeId,
                RoomTypeCode = rt?.Code ?? string.Empty,
                RoomTypeName = rt?.Name ?? string.Empty,
                LinkedUnitId = r.LinkedUnitId,
                Label = label,
                X = r.Bounds.X,
                Y = r.Bounds.Y,
                Width = r.Bounds.Width,
                Height = r.Bounds.Height,
                WorkAnchorX = r.WorkAnchorTile.X,
                WorkAnchorY = r.WorkAnchorTile.Y,
                Doors = doors,
                BuildCostPaid = r.BuildCostPaid.Amount,
                DemolishRefund = (r.BuildCostPaid * cfg.DemolishRefundRatio).Amount,
                IsConnectedToEntrance = r.IsConnectedToEntrance,
                IsConnectedToReception = r.IsConnectedToReception,
                Condition = unit?.Condition,
                Maintenance = unit?.Maintenance,
                WearLevel = unit?.WearLevel ?? 0f,
                IsOccupied = unit?.IsOccupied ?? false,
                IsBookable = unit?.IsBookable ?? false,
                HasWarning = hasWarning,
                InstalledFurnitureKeys = new List<string>(r.InstalledFurnitureKeys),
                RoomQualityScore = qualityScore,
                RoomQualityStars = qualityStars,
                ConditionScore = unit?.ConditionScore ?? 100f,
                RenovationQuote = unit != null
                    ? SimulationEngine.ComputeRenovationQuote(cfg, cfg.GetDifficultyPreset(w.Hotel.Difficulty), unit, currentDayIndex)
                    : 0m,
                IsRenovationBoostActive = unit != null && currentDayIndex < unit.RenovatedUntilDay,
                FloorIndex = r.FloorIndex
            };
        }

        private static RoomBlueprintDto MapBlueprintDto(RoomBlueprint bp)
        {
            return new RoomBlueprintDto
            {
                Id = bp.Id,
                Name = bp.Name,
                Category = bp.Category,
                RoomTypeId = bp.RoomTypeId,
                Width = bp.Width,
                Height = bp.Height,
                InstalledFurnitureKeys = new List<string>(bp.InstalledFurnitureKeys),
                EstimatedCost = bp.EstimatedCost
            };
        }

        private static NightReportDto MapNightReportDto(NightReportRecord r)
        {
            return new NightReportDto
            {
                DayNumber = r.DayNumber,
                OccupancyPercent = r.OccupancyPercent,
                Adr = r.Adr,
                RevPar = r.RevPar,
                Goppar = r.Goppar,
                Revenue = r.Revenue,
                Expenses = r.Expenses,
                NetProfit = r.NetProfit,
                CheckIns = r.CheckIns,
                CheckOuts = r.CheckOuts,
                AvgSatisfaction = r.AvgSatisfaction,
                CriticVisits = r.CriticVisits,
                IncidentsResolved = r.IncidentsResolved,
                IncidentsEscalated = r.IncidentsEscalated,
                TopPositiveDriver = r.TopPositiveDriver,
                TopNegativeDriver = r.TopNegativeDriver,
                SuggestedTip = r.SuggestedTip,
                DailyRentAmount = r.DailyRent,
                DailyUtilitiesAmount = r.DailyUtilities,
                DailyPropertyTaxAccrual = r.DailyPropertyTaxAccrual,
                DailyInterestAmount = r.DailyInterest,
                DailyInspectionFinesAmount = r.DailyInspectionFines,
                InsolvencyWarningActive = r.InsolvencyWarningActive,
                InsolvencyDaysRemaining = r.InsolvencyDaysRemaining,
                EconomicPhase = r.EconomicPhase
            };
        }

        private static IReadOnlyList<DoorPlacement> FindTemplateDoors(
            FloorGrid grid,
            RoomRect bounds,
            RoomCategory category,
            string? doorSideHint)
        {
            var sides = new List<string>(4);
            if (!string.IsNullOrWhiteSpace(doorSideHint))
            {
                sides.Add(doorSideHint!.Trim().ToLowerInvariant());
            }

            string[] defaults = { "south", "north", "west", "east" };
            for (int i = 0; i < defaults.Length; i++)
            {
                if (!sides.Contains(defaults[i])) sides.Add(defaults[i]);
            }

            bool allowEntrance = category == RoomCategory.Reception;
            for (int s = 0; s < sides.Count; s++)
            {
                string side = sides[s];
                if (side == "south")
                {
                    int y = bounds.Y;
                    for (int x = bounds.X; x < bounds.Right; x++)
                    {
                        var adj = new GridCoord(x, y - 1);
                        if (IsValidDoorTarget(grid, adj, allowEntrance))
                            return new[] { new DoorPlacement(new GridCoord(x, y), adj) };
                    }
                }
                else if (side == "north")
                {
                    int y = bounds.Top - 1;
                    for (int x = bounds.X; x < bounds.Right; x++)
                    {
                        var adj = new GridCoord(x, y + 1);
                        if (IsValidDoorTarget(grid, adj, allowEntrance))
                            return new[] { new DoorPlacement(new GridCoord(x, y), adj) };
                    }
                }
                else if (side == "west")
                {
                    int x = bounds.X;
                    for (int y = bounds.Y; y < bounds.Top; y++)
                    {
                        var adj = new GridCoord(x - 1, y);
                        if (IsValidDoorTarget(grid, adj, allowEntrance))
                            return new[] { new DoorPlacement(new GridCoord(x, y), adj) };
                    }
                }
                else if (side == "east")
                {
                    int x = bounds.Right - 1;
                    for (int y = bounds.Y; y < bounds.Top; y++)
                    {
                        var adj = new GridCoord(x + 1, y);
                        if (IsValidDoorTarget(grid, adj, allowEntrance))
                            return new[] { new DoorPlacement(new GridCoord(x, y), adj) };
                    }
                }
            }

            return Array.Empty<DoorPlacement>();
        }

        private static bool IsValidDoorTarget(FloorGrid grid, GridCoord adj, bool allowEntrance)
        {
            if (!grid.IsInBounds(adj)) return false;
            if (allowEntrance && adj == grid.EntranceTile) return true;
            PlacedRoom? room = grid.GetRoomAt(adj);
            return room != null && room.Category == RoomCategory.Corridor;
        }

        private static PropertySnapshot ReconstructSnapshotFromEngine(SimulationEngine engine)
        {
            Hotel h = engine.World.Hotel;
            var roomTypes = new List<RoomTypeSnapshot>(engine.World.SortedRoomTypes.Count);
            var extRtById = new Dictionary<RoomTypeId, string>();

            for (int i = 0; i < engine.World.SortedRoomTypes.Count; i++)
            {
                RoomType rt = engine.World.SortedRoomTypes[i];
                string extId = rt.ExternalRef?.ExternalId ?? rt.Code;
                extRtById[rt.Id] = extId;
                roomTypes.Add(new RoomTypeSnapshot
                {
                    ExternalId = extId,
                    Code = rt.Code,
                    Name = rt.Name,
                    Description = rt.Description,
                    MaxPersons = rt.MaxOccupancy,
                    Rank = rt.Rank,
                    MemberCount = rt.ImportedUnitCount,
                    SuggestedArchetype = rt.Archetype,
                    BasePriceAmount = rt.BaseNightlyPrice.Amount,
                    BasePriceSourceNote = "Reconstructed from active session",
                    AttributeTags = new List<string>(rt.AttributeTags)
                });
            }

            var units = new List<UnitSnapshot>(engine.World.SortedUnits.Count);
            for (int i = 0; i < engine.World.SortedUnits.Count; i++)
            {
                Unit u = engine.World.SortedUnits[i];
                if (u.ExternalRef == null)
                {
                    continue; // Exclude player-expanded units when reconstructing imported baseline.
                }

                units.Add(new UnitSnapshot
                {
                    ExternalId = u.ExternalRef.ExternalId,
                    UnitNumber = u.UnitNumber,
                    ExternalRoomTypeId = extRtById.TryGetValue(u.RoomTypeId, out string? rtExt) ? rtExt : null,
                    MaxPersons = u.MaxOccupancy,
                    AttributeTags = new List<string>(u.AttributeTags),
                    InitialCondition = UnitCondition.Clean,
                    InitialMaintenance = MaintenanceState.None
                });
            }

            return new PropertySnapshot
            {
                SnapshotSchemaVersion = PropertySnapshot.CurrentSnapshotSchemaVersion,
                ProviderName = h.ExternalRef?.ProviderName ?? "LocalDemo",
                ExternalPropertyId = h.ExternalRef?.ExternalId ?? h.Id.ToString(),
                ExternalCode = h.ExternalRef?.ExternalCode ?? string.Empty,
                ImportedAtUtc = h.ImportedAtUtc,
                Name = h.Name,
                Description = h.Description,
                IsTestProperty = h.IsTestProperty,
                Location = AddressSnapshot.FromDomain(h.Location),
                TimeZone = h.TimeZone,
                CurrencyCode = h.CurrencyCode,
                CheckInMinuteOfDay = h.CheckInTime.MinuteOfDay,
                CheckOutMinuteOfDay = h.CheckOutTime.MinuteOfDay,
                RoomTypes = roomTypes,
                Units = units
            };
        }
    }
}
