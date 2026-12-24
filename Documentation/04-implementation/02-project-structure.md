# Project Structure — Hotelium

**Document type:** Implementation layout & naming standard  
**Status:** Proposed  
**Version:** 0.1  
**Last updated:** 2026-12-24  
**Authoritative for:** Repository folders, `.csproj` names, TFMs, namespaces, Unity project layout, test naming, and `.gitignore` rules.  
**Related:** [01-system-architecture.md](../02-architecture/01-system-architecture.md) · [ADR-014](../02-architecture/07-technical-decisions/ADR-014-shared-library-layout-and-unity-consumption.md) · [01-development-roadmap.md](../05-planning/01-development-roadmap.md)

> This document specifies the **target** layout created in `WP-01` through `WP-08`. No `.csproj` or `.cs` files are created by this documentation task.

---

## 1. Repository Root Layout

```text
hotelium/
├── Hotelium.sln
├── Directory.Build.props                # Enforces netstandard2.1 / LangVersion 9.0 / Nullable on src/
├── Directory.Packages.props             # Central NuGet versions (Newtonsoft.Json, NUnit, etc.)
├── .gitignore                           # Excludes bin/, obj/, Unity Library/, apaleo.local.json, synced DLLs
│
├── config/
│   └── balance.json                     # Authoritative GDD §12 tuning numbers (copied to StreamingAssets)
│
├── src/                                 # Pure .NET libraries (netstandard2.1, C# 9, zero Unity refs)
│   ├── Hotelium.Domain/
│   ├── Hotelium.Simulation/
│   ├── Hotelium.Application/
│   ├── Hotelium.Infrastructure.Apaleo/
│   └── Hotelium.Infrastructure.Persistence/
│
├── tests/                               # NUnit test projects (net8.0)
│   ├── Hotelium.Tests.Domain/
│   ├── Hotelium.Tests.Simulation/
│   ├── Hotelium.Tests.Apaleo/
│   ├── Hotelium.Tests.Persistence/
│   └── Hotelium.Tests.Application/      # Headless vertical-slice E2E & replay tests
│
├── Unity/                               # Unity 6000.7.1f1 Windows project
│   ├── Assets/
│   │   ├── Hotelium/
│   │   │   ├── Presentation/
│   │   │   │   ├── Bootstrap/           # GameBootstrap (composition root), SimulationHost
│   │   │   │   ├── Camera/              # IsometricCameraController (WASD, zoom, Q/E rotate)
│   │   │   │   ├── World/               # GridRenderer, RoomBlockView, DoorView, OverlayController, AgentProxyView
│   │   │   │   ├── Build/               # BuildToolController (drag-rect, door pick, demolish)
│   │   │   │   ├── UI/                  # PropertyBrowser, KpiBar, FinancePanel, MarketPanel, LoansPanel, StaffPanel, ReviewsPanel, SpeedBar, SaveLoadPanel, GameOverModal
│   │   │   │   └── Hotelium.Presentation.asmdef
│   │   │   ├── Prefabs/                 # Primitive low-poly room blocks, doors, agent capsules
│   │   │   ├── Materials/               # Flat colors & overlay tints
│   │   │   └── Scenes/
│   │   │       ├── Boot.unity
│   │   │       └── HotelGame.unity
│   │   ├── Plugins/
│   │   │   └── Hotelium/                # Populated by tools/sync-unity-libs.ps1 (DLLs + portable PDBs; gitignored)
│   │   └── StreamingAssets/
│   │       └── Config/                  # Synced copy of config/balance.json
│   ├── Packages/
│   │   └── manifest.json                # Includes com.unity.nuget.newtonsoft-json
│   └── ProjectSettings/
│
├── tools/
│   ├── build_api_docs.py                # Existing OpenAPI doc generator
│   ├── spec                             # Existing API spec search CLI
│   └── sync-unity-libs.ps1              # Builds src/ & copies DLLs/PDBs + balance.json into Unity/
│
├── docs/api/                            # Generated Apaleo OpenAPI markdown reference (read-only)
└── Documentation/                       # Architecture, discovery, GDD, planning docs
```

---

## 2. `.csproj` Matrix, TFMs & Root Namespaces

| Project File | TFM | Lang | Root Namespace | Key NuGet Packages | Project References |
|---|---|---|---|---|---|
| `src/Hotelium.Domain/Hotelium.Domain.csproj` | `netstandard2.1` | `9.0` | `Hotelium.Domain` | *(none)* | *(none)* |
| `src/Hotelium.Simulation/Hotelium.Simulation.csproj` | `netstandard2.1` | `9.0` | `Hotelium.Simulation` | *(none)* | `Hotelium.Domain` |
| `src/Hotelium.Application/Hotelium.Application.csproj` | `netstandard2.1` | `9.0` | `Hotelium.Application` | *(none)* | `Hotelium.Domain`, `Hotelium.Simulation` |
| `src/Hotelium.Infrastructure.Apaleo/Hotelium.Infrastructure.Apaleo.csproj` | `netstandard2.1` | `9.0` | `Hotelium.Infrastructure.Apaleo` | `Newtonsoft.Json` | `Hotelium.Application` |
| `src/Hotelium.Infrastructure.Persistence/Hotelium.Infrastructure.Persistence.csproj` | `netstandard2.1` | `9.0` | `Hotelium.Infrastructure.Persistence` | `Newtonsoft.Json` | `Hotelium.Application`, `Hotelium.Domain`, `Hotelium.Simulation` |
| `tests/Hotelium.Tests.Domain/Hotelium.Tests.Domain.csproj` | `net8.0` | `12.0` *(tests only)* | `Hotelium.Tests.Domain` | `NUnit`, `NUnit3TestAdapter`, `Microsoft.NET.Test.Sdk` | `Hotelium.Domain` |
| `tests/Hotelium.Tests.Simulation/Hotelium.Tests.Simulation.csproj` | `net8.0` | `12.0` | `Hotelium.Tests.Simulation` | `NUnit`, `NUnit3TestAdapter`, `Microsoft.NET.Test.Sdk` | `Hotelium.Domain`, `Hotelium.Simulation` |
| `tests/Hotelium.Tests.Apaleo/Hotelium.Tests.Apaleo.csproj` | `net8.0` | `12.0` | `Hotelium.Tests.Apaleo` | `NUnit`, `NUnit3TestAdapter`, `Microsoft.NET.Test.Sdk` | `Hotelium.Infrastructure.Apaleo`, `Hotelium.Application` |
| `tests/Hotelium.Tests.Persistence/Hotelium.Tests.Persistence.csproj` | `net8.0` | `12.0` | `Hotelium.Tests.Persistence` | `NUnit`, `NUnit3TestAdapter`, `Microsoft.NET.Test.Sdk` | `Hotelium.Infrastructure.Persistence`, `Hotelium.Application`, `Hotelium.Domain`, `Hotelium.Simulation` |
| `tests/Hotelium.Tests.Application/Hotelium.Tests.Application.csproj` | `net8.0` | `12.0` | `Hotelium.Tests.Application` | `NUnit`, `NUnit3TestAdapter`, `Microsoft.NET.Test.Sdk` | All 5 `src/` projects |

> **Note:** Test projects may use `net8.0` and newer C# syntax since they never ship into Unity. **All `src/` projects remain strictly `netstandard2.1` + `LangVersion 9.0`.** `Directory.Build.props` applies `netstandard2.1` + `9.0` to `src/` only (e.g., via `src/Directory.Build.props` + `tests/Directory.Build.props` or MSBuild condition).

---

## 3. Internal Folder Layout per `src/` Project

### `src/Hotelium.Domain/`
- `Common/` — Entity IDs, `Money`, `GameDate`, `GameTime`, `IDomainEvent`, `IsExternalInit` polyfill, `BalanceConfig`, enums
- `Properties/` — `Hotel`, `AddressInfo`, `UnitExternalRef`, `ProgressionTier`, `PropertyStartMode`
- `Building/` — `FloorGrid`, `PlacedRoom`, `GridCoord`, `RoomRect`, `DoorPlacement`, `RoomCategory`
- `Rooms/` — `RoomType`, `Unit`, `UnitCondition`, `MaintenanceState`, `RoomArchetype`
- `Guests/` — `Guest`, `GuestSegment`
- `Reservations/` — `Reservation`, `Stay`, `LocalFolio`, `ReservationStatus`, `SatisfactionBreakdown`, `ReservationConflictChecker`
- `Operations/` — `Employee`, `EmployeeCandidate`, `OperationalTask`, `EmployeeRole`, `EmployeeState`, `OperationalTaskType`
- `Economy/` — `Ledger`, `FinancialTransaction`, `DailyFinancialSnapshot`, `Loan`, `LoanTier`, `MarketingState`, `MarketingTier`
- `Market/` — `ReputationState`, `GuestReview`, `MarketEvent`
- `Events/` — All concrete `IDomainEvent` implementations

### `src/Hotelium.Simulation/`
- `Clock/` — `SimulationClock`, `SimulationSpeed`, `TickBatchResult`
- `Scheduling/` — `MinHeapPriorityQueue`, `ScheduledEvent`, `ScheduledEventType`, `EventScheduler`
- `Randomness/` — `IRandomStream`, `Pcg32RandomStream`, `RngStreamRegistry`, `RngStreamState`
- `Navigation/` — `GridNavigationService` (connectivity BFS + cached shortest paths)
- `Systems/` — `ISimulationSystem` + the 8 ordered systems (`ScheduledEventDispatchSystem` .. `DomainEventDispatchSystem`)
- `Determinism/` — `SimulationStateHasher`
- `SimulationEngine.cs`, `SimulationContext.cs`, `SimulationState.cs`

### `src/Hotelium.Application/`
- `Abstractions/` — `IHotelDataProvider`, `IPropertySnapshotCache`, `ISaveRepository`, `IGameConfigLoader`, `IStoragePaths`, `IGameEventBus`, `ICredentialProvider`, `PropertySnapshot` DTOs
- `Common/` — `CommandResult`, `CommandResult<T>`, `IGameApplicationService`, `InProcessGameEventBus`, `CommandJournal`
- `Commands/` — One file per command group (`BuildCommands.cs`, `StaffCommands.cs`, `FinanceCommands.cs`, `PropertyCommands.cs`, `SimulationCommands.cs`, `SaveCommands.cs`)
- `Queries/` — Immutable Read Model DTOs (`HotelOverviewDto`, `FloorGridReadModel`, `FinanceDashboardReadModel`, etc.)
- `Services/` — `GameFacade`, `GameSessionFactory`, `AutoPlacer`, `AutosaveCoordinator`
- `Events/` — Application-level UI notification events

### `src/Hotelium.Infrastructure.Apaleo/`
- `Auth/` — `ITokenProvider`, `OAuthClientCredentialsTokenProvider`, `EnvironmentAndFileCredentialProvider`, `ApaleoOptions`
- `Http/` — `ReadOnlyGuardHandler`, `BearerTokenHandler`, `RetryBackoffHandler`, `IDelayProvider`, `ApaleoHttpClientFactory`
- `Dtos/` — `internal` read-only DTOs matching `docs/api/` (property, unit group, unit, rate plan, rate item, time slice, error messages)
- `Mapping/` — `ApaleoToSnapshotMapper`, `ArchetypeClassifier`, `LocalizationResolver`
- `ApaleoHotelDataProvider.cs`
- `LocalDemo/` — `LocalDemoHotelDataProvider.cs`, embedded JSON fixtures (`demo_muc.json`, `demo_brs.json`)

### `src/Hotelium.Infrastructure.Persistence/`
- `Paths/` — `DefaultStoragePaths`
- `Config/` — `JsonBalanceConfigLoader`
- `Cache/` — `FilePropertySnapshotCache`
- `Saves/` — `SaveGameEnvelope`, `SaveGameMapper`, `JsonSaveRepository`, `CanonicalJsonHasher`, `ISaveMigration`, `SaveMigrator`, `Migrations/`

---

## 4. Test Naming & Structure Conventions

- **Framework:** NUnit 3/4 (consistent across all test projects).
- **File naming:** `<SubjectUnderTest>Tests.cs` (e.g., `FloorGridTests.cs`, `ReservationConflictCheckerTests.cs`, `ApaleoHotelDataProviderTests.cs`, `JsonSaveRepositoryTests.cs`, `DeterminismReplayTests.cs`).
- **Method naming:** `<MethodOrBehavior>_<Scenario>_<ExpectedOutcome>`  
  Examples:
  - `PlaceRoom_OverlappingExistingRoom_ReturnsBuildOverlapFailure()`
  - `CheckOut_InHouseGuest_FlipsUnitDirtyAndCreatesCleaningTask()`
  - `BrowsePropertiesAsync_WhenApiReturns204_ReturnsEmptyListAndStopsPaging()`
  - `SaveAndReload_AtDay10_ProducesIdenticalDay30LedgerHash()`
- **Fixtures & Builders:** Put local helpers in `Fixtures/` inside each test project (`HotelTestBuilder.cs`, `FakeHttpMessageHandler.cs`, `TempStorageScope.cs`).
- **No live network in unit tests:** `Hotelium.Tests.Apaleo` uses `FakeHttpMessageHandler` exclusively; optional live sandbox tests (if added in `WP-09`) carry `[Category("LiveApaleo")]` and `[Explicit]`.

---

## 5. Required `.gitignore` Entries (Applied in `WP-01`)

```gitignore
# .NET build outputs
bin/
obj/
TestResults/

# Local secrets (NFR-005 — never commit!)
apaleo.local.json
*.local.json
.env

# Synced Unity plugin artifacts (built by tools/sync-unity-libs.ps1)
Unity/Assets/Plugins/Hotelium/*.dll
Unity/Assets/Plugins/Hotelium/*.pdb
Unity/Assets/Plugins/Hotelium/*.xml
Unity/Assets/StreamingAssets/Config/balance.json

# Unity generated folders
Unity/[Ll]ibrary/
Unity/[Tt]emp/
Unity/[Oo]bj/
Unity/[Bb]uild/
Unity/[Bb]uilds/
Unity/[Ll]ogs/
Unity/[Uu]ser[Ss]ettings/
```

*(Note: Keep `Unity/Assets/Plugins/Hotelium/.gitkeep` or create folder inside `sync-unity-libs.ps1` so Unity doesn't track stale `.meta` orphans.)*
