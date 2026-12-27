# System & Application Architecture

Links: [Requirements](../00-project-management/04-scope-and-requirements.md) · [Project Structure](../04-implementation/02-project-structure.md) · [Domain](./02-domain-invariants.md) · [Simulation](./03-simulation.md) · [Integration & Data](./04-integration-and-data.md) · [ADRs](./05-decisions.md)

## Modular Monolith & Dependency Matrix

5 pure `netstandard2.1` libs (`LangVersion 9.0`, `Nullable=enable`, zero Unity refs). Unity 6000.7.1f1 consumes built DLLs + portable PDBs synced to `Unity/Assets/Plugins/Hotelium/` via `tools/sync-unity-libs.ps1` (`ADR-014`; gitignored, excludes `Newtonsoft.Json.dll` to match `com.unity.nuget.newtonsoft-json`).

| Project | TFM | Role | Refs | Forbidden |
|---|---|---|---|---|
| `Hotelium.Domain` | `netstandard2.1` | Aggregates, VOs, invariants, events, `BalanceConfig`, `CalendarConfig` | — | Unity, HTTP, JSON, IO, Apaleo DTOs |
| `Hotelium.Simulation` | `netstandard2.1` | Clock, `MinHeapPriorityQueue`, PCG32 RNG, BFS nav, systems, hasher | `Domain` | Unity, HTTP, JSON, IO, `DateTime.Now`, `System.Random` |
| `Hotelium.Application` | `netstandard2.1` | Commands, queries, `CommandResult`, `GameFacade`, read models, bus, ports, undo/redo, autosave | `Domain`, `Simulation` | Unity, Apaleo HTTP/DTOs, concrete IO |
| `Hotelium.Infrastructure.Apaleo` | `netstandard2.1` | OAuth2, `ReadOnlyGuardHandler`, retry, internal DTOs, mapper, `LocalDemoHotelDataProvider` | `Application` | Unity, writes, PII/legal |
| `Hotelium.Infrastructure.Persistence` | `netstandard2.1` | `JsonSaveRepository`, `AtomicFileWriter`, `SaveMigrator`, snapshot cache, config loader, paths | `Application`, `Domain`, `Simulation` | Unity, HTTP, Apaleo DTOs |
| `Hotelium.Tests.*` (5) | `net8.0` | NUnit unit, determinism, replay, HTTP mock, persistence, e2e | `src/*` | Unity |
| `Unity/Assets/Hotelium/` | Unity `netstandard2.1` | `SimulationHost`, camera, renderer, proxies, UI, audio, `GameBootstrap` | Synced DLLs | Direct Domain mutation |

- Inward refs only; Apaleo DTOs `internal` (`NFR-007`); single composition root (`GameBootstrap` / test fixture).
- No business logic or mutable domain refs in `MonoBehaviour`s.

## Threading

- **Domain/Sim ticks:** Main thread (or test thread); single-threaded deterministic, lock-free.
- **Apaleo HTTPS IO:** Async `Task`; non-blocking; result marshaled back to UI.
- **Save/Load IO:** Main-thread snapshot -> async write (`< 1s`, `NFR-006`).
- **Future AI flavor (`ADR-012`):** Async `Task`; non-authoritative, validated before display.

## C# 9 / `netstandard2.1` Traps

`Directory.Build.props` enforces `TreatWarningsAsErrors=true`, `Deterministic=true`.
- **Forbidden C# 10+:** file-scoped namespaces, `global using`, `required`, primary constructors, collection expressions (`[...]`), raw string literals (`"""`), `record struct`.
- **`init`/`record` shim:** `internal static class IsExternalInit {}` (`Hotelium.Domain/Common/IsExternalInit.cs`).
- **Missing BCL:** no `DateOnly`/`TimeOnly` (use `GameDate`/`GameTime`), no `PriorityQueue` (`MinHeapPriorityQueue`), no `System.Text.Json` (`Newtonsoft.Json` 13.0.x, `ADR-016`), no `ArgumentNullException.ThrowIfNull`, no `System.Random.Shared` / unstable `System.Random` (`Pcg32RandomStream`, `ADR-011`).

## CQRS-Lite, Gates & Ports

- Entry point: `IGameApplicationService` (`GameFacade`).
- **Fail-not-throw:** Expected rejections return `CommandResult.Fail(code, message)` / `CommandResult<T>`; throw only for bugs/fatal IO.
- **Pause/bankruptcy gates:** Mutating commands allowed while `Paused` (`FR-060`). When `Hotel.IsBankrupt`, mutating commands fail with `GAME_OVER` except `LoadGame`, `RestartProperty`, `ListSaveSlots`.
- **Ports:** `IHotelDataProvider`, `IPropertySnapshotCache`, `ISaveRepository`, `IGameConfigLoader`, `IStoragePaths`, `IGameEventBus`, `ICredentialProvider`.
- **Read models (`ReadModels.cs`):** Immutable DTO snapshots (`HotelOverview`, `FloorGrid`, `RoomDetail`, `RoomTypePricing`, `StaffRoster`, `CandidatePool`, `Reservations`, `FinanceDashboard`, `MarketDashboard`, `Loans`, `Reviews`, `Progression`, `SaveSlots`, `CachedProperties`, `BankruptcySummary`).

## UI Coalescing, Autosave, Replay & Undo/Redo

- **Dirty-flag coalescing:** Panels subscribe in `OnEnable()`/`OnDisable()`; events set `_isDirty = true`; `LateUpdate()` refreshes once/frame (avoids `4×` burst rebuilds).
- **Autosave (`AutosaveCoordinator`):** `NightAuditCompleted` -> `autosave_daily`, `MonthlyCycleCompleted` -> `autosave_monthly`; async on cloned snapshot; non-fatal failure notice (`NFR-006`).
- **Replay (`CommandJournal`):** Optional log of replay-relevant commands stamped with `TotalGameMinutes` (excludes speed/save/load/UI); reload+replay matches `SimulationStateHash` (`NFR-002`).
- **Undo/redo (`BuildUndoStack`):** `Hotelium.Application/Services/`; tracks reversible build edits above command dispatch.
