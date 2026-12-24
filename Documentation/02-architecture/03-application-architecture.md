# Application Architecture — Hotelium

**Document type:** Application layer design  
**Status:** Proposed  
**Version:** 0.1  
**Last updated:** 2026-12-24  
**Authoritative for:** Commands, queries, read models, event bus, port interfaces, error handling, and Unity presentation interaction contract in `Hotelium.Application`.  
**Related:** [01-system-architecture.md](./01-system-architecture.md) · [02-domain-model.md](./02-domain-model.md) · [04-integration-architecture.md](./04-integration-architecture.md) · [06-simulation-architecture.md](./06-simulation-architecture.md)

---

## 1. Design Approach: CQRS-Lite + Explicit Facade

`Hotelium.Application` coordinates use cases without relying on heavy reflection-based mediators. It exposes:

- **Commands** (state-mutating requests returning `CommandResult` / `CommandResult<T>`)
- **Queries** (side-effect-free requests returning immutable **Read Model** DTOs)
- **Simulation Driver** (`AdvanceSimulation(float deltaRealSeconds)` called by Unity's `SimulationHost` or headless tests)
- **In-Process Event Bus** (`IGameEventBus`) publishing domain & application notifications to UI subscribers
- **Port Interfaces** implemented by `Hotelium.Infrastructure.Apaleo` and `Hotelium.Infrastructure.Persistence`

```csharp
// Hotelium.Application.Common (signature sketch)
public sealed class CommandResult
{
    public bool IsSuccess { get; }
    public string? ErrorCode { get; }     // e.g. "BUILD_OVERLAP", "INSUFFICIENT_CASH"
    public string? ErrorMessage { get; }  // player-facing explanation (NFR-008)
    public static CommandResult Ok() => ...;
    public static CommandResult Fail(string code, string message) => ...;
}

public sealed class CommandResult<T> : CommandResult
{
    public T? Value { get; }
}
```

> Expected gameplay rejections (insufficient cash, overlapping room, occupied demolish, locked loan tier, API 401/429) **return `CommandResult.Fail(...)` instead of throwing exceptions**. Exceptions are reserved for programmer bugs and fatal unrecoverable IO failures.

---

## 2. `IGameApplicationService` (Single Entry Point for Presentation)

Unity views interact with one cohesive interface (`GameFacade`), keeping `MonoBehaviour`s free of business rules and domain references:

```csharp
public interface IGameApplicationService
{
    IGameEventBus Events { get; }
    bool HasActiveGame { get; }

    // Async external/IO operations
    Task<CommandResult<IReadOnlyList<PropertySummaryDto>>> BrowsePropertiesAsync(
        PropertyBrowserFilter filter, CancellationToken ct = default);
    Task<CommandResult<PropertySnapshotDto>> ImportPropertyAsync(
        ImportPropertyCommand command, CancellationToken ct = default);
    Task<CommandResult> SaveGameAsync(
        SaveGameCommand command, CancellationToken ct = default);
    Task<CommandResult> LoadGameAsync(
        LoadGameCommand command, CancellationToken ct = default);

    // Synchronous game lifecycle & player commands
    CommandResult StartNewGame(StartNewGameCommand command);
    CommandResult AutoPlaceImportedRooms(AutoPlaceImportedRoomsCommand command);
    CommandResult RestartProperty(RestartPropertyCommand command);
    CommandResult<PlacedRoomId> PlaceRoom(PlaceRoomCommand command);
    CommandResult DemolishRoom(DemolishRoomCommand command);
    CommandResult ExpandGrid(ExpandGridCommand command);
    CommandResult SetRoomPrice(SetRoomPriceCommand command);
    CommandResult<EmployeeId> HireEmployee(HireEmployeeCommand command);
    CommandResult FireEmployee(FireEmployeeCommand command);
    CommandResult RefreshCandidates(RefreshCandidatesCommand command);
    CommandResult EmergencyRepairRoom(EmergencyRepairRoomCommand command);
    CommandResult<LoanId> TakeLoan(TakeLoanCommand command);
    CommandResult RepayLoan(RepayLoanCommand command);
    CommandResult SetMarketingCampaign(SetMarketingCampaignCommand command);
    CommandResult SetSimulationSpeed(SetSimulationSpeedCommand command);
    CommandResult TogglePause(TogglePauseCommand command);

    // Simulation pump (called from Unity Update() or test driver)
    TickBatchResult AdvanceSimulation(float deltaRealSeconds);

    // Read models (queries)
    HotelOverviewDto GetHotelOverview();
    FloorGridReadModel GetFloorGrid();
    RoomDetailDto? GetRoomDetails(PlacedRoomId placedRoomId);
    IReadOnlyList<RoomTypePricingDto> GetRoomTypePricing();
    StaffRosterReadModel GetStaffRoster();
    IReadOnlyList<EmployeeCandidateDto> GetCandidatePool();
    ReservationsReadModel GetReservations();
    FinanceDashboardReadModel GetFinanceDashboard(int rangeDays);
    MarketDashboardReadModel GetMarketDashboard();
    LoansReadModel GetLoans();
    ReviewsReadModel GetReviews(int limit = 50);
    ProgressionReadModel GetProgressionStatus();
    IReadOnlyList<SaveSlotSummaryDto> ListSaveSlots();
    IReadOnlyList<CachedPropertySummaryDto> ListCachedProperties();
    GameOverSummaryDto? GetBankruptcySummary();
}
```

---

## 3. Command Catalog

| Command | Parameters | Validation / Effects | Replay-Logged | FR |
|---|---|---|---|---|
| `ConfigureProviderCredentialsCommand` *(local/session helper)* | `ClientId`, `ClientSecret`, `UseLocalDemo` | Configures active `IHotelDataProvider` in memory only; never saved to disk or game save. | No | FR-001 |
| `ImportPropertyCommand` | `ExternalPropertyId`, `ProviderName` | Calls `IHotelDataProvider.GetPropertySnapshotAsync`, strips prohibited fields, caches JSON snapshot via `IPropertySnapshotCache`. | No | FR-003, FR-004 |
| `StartNewGameCommand` | `SnapshotKey`, `Seed`, `StartMode` | Loads cached snapshot + `BalanceConfig`, creates `Hotel`, `FloorGrid` (starter stub or auto-placed per `ADR-017`), `RoomType`s, `Unit`s, `Ledger` (€60,000), `SimulationEngine`, initial candidate pool. | Yes (initial state) | FR-004, FR-062 |
| `AutoPlaceImportedRoomsCommand` | *(none)* | Deterministic helper packing unplaced starter `Unit`s + `Reception`/`Corridor`/`Housekeeping`/`StaffRoom` onto free tiles if player wants instant start (`ADR-017`). | Yes | FR-011, GDD §13 |
| `PlaceRoomCommand` | `RoomCategory`, `RoomTypeId?`, `RoomRect Bounds`, `DoorPlacement[] Doors` | Checks unlocked tier, bounds/overlap, min size, door adjacency, cash >= cost; deducts CapEx via `Ledger`, links next unplaced `Unit` (or creates expansion unit), updates BFS connectivity. | Yes | FR-011–FR-013 |
| `DemolishRoomCommand` | `PlacedRoomId` | Rejects if linked `Unit` is `IsOccupied` or has `InHouse` guest; refunds exact `50%` of `BuildCostPaid`, cancels pending tasks on room, unlinks `Unit`, updates connectivity. | Yes | FR-014 |
| `ExpandGridCommand` | *(none)* | Requires Tier 3 unlocked & cash >= expansion cost; expands grid `+8 × +4`, posts `ExpansionCapEx`. | Yes | FR-016 |
| `SetRoomPriceCommand` | `RoomTypeId`, `decimal NightlyAmount` | Clamps/validates `[0.5×, 2.0×]` base; updates `RoomType.PlayerNightlyRate` for future bookings only. | Yes | FR-040 |
| `HireEmployeeCommand` | `Guid CandidateId` | Removes candidate from pool, creates `Employee`, adds to roster (activates payroll accrual). | Yes | FR-020 |
| `FireEmployeeCommand` | `EmployeeId` | Removes employee, releases & re-queues active `OperationalTask` back to `Pending`. | Yes | FR-020 |
| `RefreshCandidatesCommand` | *(none)* | Charges `€100` recruiting fee (if not free window), regenerates 3 candidates per role from `StaffStream`. | Yes | GDD §4 |
| `EmergencyRepairRoomCommand` | `UnitId` | Charges `€250` (`EmergencyRepair` ledger entry), clears `OutOfOrder`/`OutOfService`, cancels open repair tasks, recomputes bookability. | Yes | FR-035 |
| `TakeLoanCommand` | `LoanTier` | Validates unlock criteria and concurrent loan limit (`<= 2`); appends `LoanDraw` inflow and creates `Loan`. | Yes | FR-053 |
| `RepayLoanCommand` | `LoanId`, `decimal Amount` | Validates `0 < Amount <= RemainingPrincipal` and cash; appends `LoanRepayment` outflow, reduces principal. | Yes | FR-053 |
| `SetMarketingCampaignCommand` | `MarketingTier` | Validates tier unlocked; replaces active tier (or disables with `None`). | Yes | FR-041 |
| `SetSimulationSpeedCommand` | `SimulationSpeed` (`Paused`, `Normal1x`, `Fast2x`, `VeryFast4x`) | Updates clock multiplier (`0×`, `1×`, `2×`, `4×`). Allowed while running or paused. | No (clock speed doesn't alter deterministic outcome per tick) | FR-060 |
| `TogglePauseCommand` | *(none)* | Toggles between `Paused` and last non-zero speed (`Spacebar`). | No | FR-060 |
| `SaveGameCommand` | `string SlotId`, `string DisplayName` | Captures immutable `SaveGameEnvelope` on main thread, writes atomically via `ISaveRepository`. | No | FR-062 |
| `LoadGameCommand` | `string SlotId`, `bool UseBackupIfCorrupted` | Reads/migrates/verifies checksum via `ISaveRepository`, rebuilds `GameSession` & `SimulationEngine`, emits `GameLoaded`. | No | FR-063 |
| `RestartPropertyCommand` | `int? NewSeed` | Re-initializes a fresh run from the same cached `PropertySnapshot`. | No | FR-055 |

> **Command Validation Rule:** Player commands that mutate simulation state are allowed **while paused** (`FR-060`). If `Hotel.IsBankrupt == true`, all gameplay-mutating commands return `CommandResult.Fail("GAME_OVER", ...)` except `LoadGameCommand`, `RestartPropertyCommand`, and `ListSaveSlots`.

---

## 4. Query / Read Model Catalog

All read models are immutable C# snapshots (no references to mutable domain entities — Unity cannot accidentally mutate state!).

| Query / Read Model | Key Fields | Update Trigger |
|---|---|---|
| `HotelOverviewDto` | Property name/code/city/currency, `GameDate`, `GameTime`, `SimulationSpeed`, `CashBalance`, `ReputationScore`, `StarRating`, `OccupancyPercent`, `Adr`, `RevPar`, `TodayOperatingProfit`, `IsOverdraft`, `OverdraftDaysLeft`, `CurrentTier`, `IsBankrupt` | Per tick (clock) / `TransactionRecorded` / `NightAuditCompleted` |
| `FloorGridReadModel` | `Width`, `Height`, `EntranceTile`, `TopologyVersion`, `PlacedRoomDto[]` (bounds, category, color key, label, door tiles, `Condition`, `Maintenance`, `IsOccupied`, `IsConnected`, `IsBookable`, `HasWarning`) | `RoomPlaced`, `RoomDemolished`, `GridExpanded`, `RoomConditionChanged`, `RoomConnectivityChanged`, `RoomMaintenanceChanged` |
| `StaffRosterReadModel` | `EmployeeDto[]` (id, name, role, skill, morale, fatigue, salary, state, `CurrentTile`, `MoveProgress`, target room, task type, low-morale days) | Per tick (positions throttled/interpolated) / `Employee*` events |
| `FinanceDashboardReadModel` | Range summary + `DailySnapshotDto[]`, Revenue/OpEx/OperatingProfit/CapEx/DebtService/NetCashFlow, `CashRunwayDays`, recent `TransactionDto[]` | `NightAuditCompleted` / `TransactionRecorded` |
| `MarketDashboardReadModel` | `RoomTypePricingDto[]` (base, player rate, min/max, occupancy %, bookable count), `ActiveMarketingTier`, `TurnedAwayToday`, `TotalTurnedAway`, segment share stats | `NightAuditCompleted` / `DemandTurnedAway` / `SetRoomPrice` |
| `LoansReadModel` | `LoanDto[]` (active), `LoanOfferDto[]` (locked/unlocked + unlock criteria text), max concurrent count | `TakeLoan` / `RepayLoan` / `MonthlyCycleCompleted` / `TierUnlocked` |
| `ReviewsReadModel` | `StarRating`, `ReputationScore`, `GuestReviewDto[]` (headline, rendered text, scores, segment, day) | `GuestCheckedOut` |
| `ProgressionReadModel` | `CurrentTier`, next tier criteria progress (rooms, rep, profitable months, cash), unlock list | `NightAuditCompleted` / `MonthlyCycleCompleted` / `RoomPlaced` |

---

## 5. Ports Defined in `Hotelium.Application.Abstractions`

| Port Interface | Implemented By | Purpose |
|---|---|---|
| `IHotelDataProvider` | `ApaleoHotelDataProvider`, `LocalDemoHotelDataProvider` | Read-only property discovery & snapshot import (`04-integration-architecture.md`) |
| `IPropertySnapshotCache` | `FilePropertySnapshotCache` | Offline local storage of imported `PropertySnapshot`s |
| `ISaveRepository` | `JsonSaveRepository` | Save slot CRUD, atomic write, checksum, backup recovery (`05-data-architecture.md`) |
| `IGameConfigLoader` | `JsonBalanceConfigLoader` | Loads external GDD §12 `BalanceConfig` JSON (`NFR-010`) |
| `IStoragePaths` | `DefaultStoragePaths` (or Unity `Application.persistentDataPath` impl) | Resolves writable `Saves/`, `Cache/`, `Config/` roots |
| `IGameEventBus` | `InProcessGameEventBus` | Typed `Subscribe<T>(Action<T>)` / `Unsubscribe` / `Publish<T>` |
| `ICredentialProvider` | `EnvironmentAndFileCredentialProvider` | Supplies Apaleo client ID/secret without touching repo/saves |

---

## 6. How Unity Presentation Calls & Observes State

```text
Unity Update()
  └── SimulationHost.Update()
        └── var batch = _app.AdvanceSimulation(Time.deltaTime);
        └── (if batch.TicksExecuted > 0) view coordinators read delta events

Player clicks "Place Room" / drags slider / clicks "Hire"
  └── BuildToolController / UIPanel
        └── var result = _app.PlaceRoom(cmd);
        └── if (!result.IsSuccess) ToastService.ShowError(result.ErrorMessage);
        └── (on success, GameEventBus fires RoomPlaced + TransactionRecorded)

UI Panels / World Views
  └── Subscribe once in OnEnable(), unsubscribe in OnDisable()
  └── Never hold references to Hotel, Unit, Reservation, or Ledger
  └── Dirty-flag pattern: event sets _isDirty = true; LateUpdate() refreshes DTO view once per frame
```

### UI Dirty-Flag Coalescing
At `4×` speed or during rapid agent movement, multiple events may fire inside a single Unity frame. Subscribing panels set a dirty flag (`_dirty = true`) and pull the corresponding `ReadModel` at most once per `LateUpdate()`, preventing redundant layout rebuilds and GC spikes.

---

## 7. Command Replay & Determinism Support (`NFR-002`)

Optionally (enabled in test harnesses and debug builds), `GameFacade` appends each replay-relevant command with its exact `TotalGameMinutes` stamp into an in-memory `CommandJournal`. Automated replay tests save at Day 10, continue to Day 20 while recording commands, reload Day 10, replay commands at identical ticks, and assert identical SHA-256 `SimulationStateHash` and `LedgerHash`.

---

## 8. Autosave Orchestration

The Application layer subscribes internally to `NightAuditCompleted` (triggers `autosave_daily` asynchronously on a cloned snapshot) and `MonthlyCycleCompleted` (triggers `autosave_monthly`). Autosave never blocks the simulation tick; failures emit a non-fatal `SaveFailedNotification` without corrupting prior saves (`NFR-006`).
