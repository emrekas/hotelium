# Development Roadmap — Hotelium

**Document type:** Implementation wave plan & parallel work packages  
**Status:** Proposed  
**Version:** 0.1  
**Last updated:** 2026-12-24  
**Authoritative for:** Sequencing, parallel-agent work package boundaries, file ownership, dependencies, and acceptance tests through the Unity low-poly vertical slice.  
**Related:** [01-system-architecture.md](../02-architecture/01-system-architecture.md) · [02-project-structure.md](../04-implementation/02-project-structure.md) · [04-scope-and-requirements.md](../00-project-management/04-scope-and-requirements.md)

---

## 1. Execution Waves & Parallelism

```mermaid
flowchart LR
  WP01["WP-01: Solution Scaffold"] --> WP02["WP-02: Domain & Contracts"]
  WP02 --> WP03["WP-03: Simulation Core"]
  WP02 --> WP04["WP-04: Apaleo Adapter & Demo"]
  WP02 --> WP05["WP-05: Persistence & Config"]
  WP03 --> WP06["WP-06: Application Facade & E2E"]
  WP04 --> WP06
  WP05 --> WP06
  WP06 --> WP07["WP-07: Unity World & SimHost"]
  WP07 --> WP08["WP-08: Unity Management UI"]
  WP04 --> WP09["WP-09: Live Apaleo Verification"]
  WP08 --> WP10["WP-10: Balance, Perf & CI"]
```

- **Wave 1 (Serial Gate):** `WP-01` → `WP-02`. Establishes the `.sln`, `netstandard2.1`/C# 9 guardrails, `Hotelium.Domain`, and `Hotelium.Application/Abstractions` ports so Wave 2 agents never edit shared contract files.
- **Wave 2 (Fully Parallel — Zero File Conflicts!):** **`WP-03` (Simulation Core)**, **`WP-04` (Apaleo Adapter & Demo Provider)**, and **`WP-05` (Persistence, Cache & Config)** run simultaneously in disjoint `src/` + `tests/` directories.
- **Wave 2.5 (Integration Gate):** `WP-06` wires `Hotelium.Application` handlers + `GameFacade` + headless 30-day vertical-slice E2E tests.
- **Wave 3 (Unity Low-Poly Vertical Slice):** `WP-07` (Unity bootstrap, synced DLLs, camera, grid/blocks, agents) → `WP-08` (UI dashboards, browser, controls, save/load, Game Over).
- **Wave 4 (Hardening & Verification):** `WP-09` (live Apaleo sandbox, PKCE/rate-limit/ToS checks — can run parallel to Wave 3 once credentials exist) and `WP-10` (balancing, NFR-003 perf profiling, GitHub Actions CI).

---

## 2. Work Packages (One-Agent-Per-WP Ownership)

### WP-01 — Solution Scaffold & Build Tooling (`Wave 1`)
- **Scope:** Create `Hotelium.sln`, `src/Directory.Build.props` (`netstandard2.1`, `LangVersion 9.0`, `Nullable=enable`), `tests/Directory.Build.props` (`net8.0`), `Directory.Packages.props`, empty project shells (5 `src/`, 5 `tests/`), `.gitignore` updates, and `tools/sync-unity-libs.ps1`.
- **Files / Projects Owned:** Root `Hotelium.sln`, `*.props`, `.gitignore`, `tools/sync-unity-libs.ps1`, all initial `.csproj` shells.
- **Dependencies:** None.
- **Acceptance Tests:** `dotnet build Hotelium.sln` and `dotnet test Hotelium.sln` succeed with 0 warnings/errors; intentionally adding a C# 10 file-scoped namespace in `src/` fails compilation.

### WP-02 — Domain Model & Application Port Contracts (`Wave 1`)
- **Scope:** Implement `Hotelium.Domain` aggregates, value objects, invariants (`INV-01`–`INV-14`), events, `BalanceConfig` schema, `IsExternalInit` shim, AND minimal contract interfaces/DTOs in `Hotelium.Application/Abstractions/` (`IHotelDataProvider`, `PropertySnapshot`, `ISaveRepository`, `IPropertySnapshotCache`, `IGameConfigLoader`, `IStoragePaths`, `IGameEventBus`, `ICredentialProvider`) so Wave 2 compiles independently.
- **Files / Projects Owned:** `src/Hotelium.Domain/**`, `src/Hotelium.Application/Abstractions/**`, `tests/Hotelium.Tests.Domain/**`.
- **Dependencies:** `WP-01`.
- **Acceptance Tests:** Unit tests verify `Money` currency guard, `FloorGrid` overlap/min-size/door checks, `Reservation` overlap rejection, `Ledger` append-only sum == balance, `RoomType` rate clamping, `Employee` stat clamping, and `Unit.IsBookable` logic (`NFR-010`).

### WP-03 — Deterministic Simulation Core (`Wave 2 — Parallel`)
- **Scope:** Implement `SimulationEngine`, clock (`Pause`/`1×`/`2×`/`4×`, `Advance(dt)`, `AdvanceTicks`), `MinHeapPriorityQueue`, `Pcg32RandomStream` (5 named streams), `GridNavigationService` (BFS connectivity + path cache), 8 ordered `ISimulationSystem`s, and `SimulationStateHasher`.
- **Files / Projects Owned:** `src/Hotelium.Simulation/**`, `tests/Hotelium.Tests.Simulation/**`.
- **Dependencies:** `WP-02`.
- **Acceptance Tests:**
  - `GuestCheckout` flips unit `Dirty`, spawns `Cleaning` task, logs `Stay` satisfaction, shifts Reputation EMA, emits `GuestCheckedOut` (`FR-034`, `FR-036`).
  - Missing Housekeeping Room doubles clean time; missing Staff Room doubles fatigue gain; Morale < 20 warns Day 3 and resigns Day 7 (`FR-023`, `FR-024`).
  - 7 segments appear over 100 days; doubling price lowers conversions; turned-away counter increments with 0 bookable rooms (`FR-030`, `FR-031`, `FR-033`).
  - Night Audit computes exact Occupancy %, ADR, RevPAR (`FR-051`); Day 30 settles payroll & loan installments (`FR-054`); both bankruptcy branches trigger (`FR-055`).
  - Determinism: Day 0→30 hash matches Day 0→10→snapshot→Day 30 (`NFR-002`, `FR-063`).
  - Perf smoke test: 50 rooms / 100 agents / 30 days finishes `< 2,000 ms` (`NFR-003`).

### WP-04 — Apaleo Read-Only Adapter & Local Demo Provider (`Wave 2 — Parallel`)
- **Scope:** Implement `ApaleoHotelDataProvider` (`GET`-only verified endpoints from `02-api-capability-matrix.md`), `ReadOnlyGuardHandler`, `OAuthClientCredentialsTokenProvider`, `EnvironmentAndFileCredentialProvider` (`HOTELIUM_APALEO_CLIENT_ID`/`SECRET` + `apaleo.local.json`), `RetryBackoffHandler`, `204`/pagination, `ApaleoToSnapshotMapper` (localization, archetype classifier, rate fallback, PII/legal stripping), and `LocalDemoHotelDataProvider` (`DEMO-MUC`, `DEMO-BRS`).
- **Files / Projects Owned:** `src/Hotelium.Infrastructure.Apaleo/**`, `tests/Hotelium.Tests.Apaleo/**`.
- **Dependencies:** `WP-02`.
- **Acceptance Tests:**
  - Mocked HTTP tests confirm `204 No Content` ends pagination cleanly (`pageSize=500`).
  - `ReadOnlyGuardHandler` throws on any `POST`/`PUT`/`PATCH`/`DELETE` request (`FR-003`).
  - Mapper strips `companyName`, `taxId`, `commercialRegisterEntry`, `bankAccount`, `managingDirectors`, `paymentTerms`, and never reads reservations (`NFR-005`, `R-06`).
  - `401` refreshes token once; `403` on optional endpoint warns & falls back; `429`/`503` retries with backoff via fake delay; `422` parses messages (`FR-005`).
  - Uninitialized `RateItemModel.price` leaves `BasePriceAmount = null` with warning (`R-03`).
  - `LocalDemoHotelDataProvider` returns valid EUR + GBP snapshots completely offline.

### WP-05 — Persistence, Snapshot Cache & Balance Config (`Wave 2 — Parallel`)
- **Scope:** Author `config/balance.json` (GDD §12 numbers), `DefaultStoragePaths`, `JsonBalanceConfigLoader`, `FilePropertySnapshotCache`, `SaveGameEnvelope`, `JsonSaveRepository` (atomic `.tmp` → `.bak` → `File.Replace`, SHA-256 checksum, header-only slot listing), and `SaveMigrator` (`ISaveMigration` on `JObject`).
- **Files / Projects Owned:** `src/Hotelium.Infrastructure.Persistence/**`, `tests/Hotelium.Tests.Persistence/**`, `config/balance.json`.
- **Dependencies:** `WP-02`.
- **Acceptance Tests:**
  - Atomic save + reload preserves exact `decimal` ledger amounts, `ulong` PCG32 RNG states (string-encoded), and `FloorGrid` (`FR-062`, `NFR-006`).
  - Corrupted primary file returns `Corrupted` with `.bak`/autosave offer without overwriting primary (`NFR-006`).
  - Future `schemaVersion` returns `SAVE_VERSION_TOO_NEW`; fixture `v0 -> v1` sample migration test verifies `SaveMigrator`.
  - Editing `startingCash` in temp `balance.json` changes loaded config value without recompile (`NFR-010`).
  - Cached property snapshot reloads identically offline (`FR-004`).

### WP-06 — Application Layer Wiring & Headless Vertical Slice (`Wave 2.5`)
- **Scope:** Implement `GameFacade` (`IGameApplicationService`), all command handlers & query read models, `InProcessGameEventBus`, `AutoPlacer` (`AutoPlaceImportedRoomsCommand`), `CommandJournal`, and `AutosaveCoordinator`.
- **Files / Projects Owned:** `src/Hotelium.Application/**` *(excluding `Abstractions/` changes unless coordinated)*, `tests/Hotelium.Tests.Application/**`.
- **Dependencies:** `WP-03`, `WP-04`, `WP-05`.
- **Acceptance Tests:** Full headless slice test runs `LocalDemo` import → offline reopen → `StartNewGame` → `PlaceRoom` / `DemolishRoom` → `HireEmployee` → `SetRoomPrice` → `SetMarketingCampaign` → `TakeLoan` → 30-day sim → Tier unlock & separate bankruptcy run → Save Day 10 → Reload → Replay Day 30 with identical `LedgerHash` (`FR-004`, `FR-011`–`FR-063`, `NFR-002`).

### WP-07 — Unity Project Bootstrap, World Renderer & SimHost (`Wave 3`)
- **Scope:** Create Unity 6000.7.1f1 project under `Unity/`, install `com.unity.nuget.newtonsoft-json`, run `tools/sync-unity-libs.ps1`, implement `GameBootstrap`, `SimulationHost` (`Advance(Time.deltaTime)`), `IsometricCameraController` (WASD/zoom/Q&E), primitive low-poly `GridRenderer` / `RoomBlockView` / `DoorView` / `OverlayController` (room status tints), `BuildToolController` (drag rectangle, door placement, demolish), and capsule `AgentProxyView` interpolation.
- **Files / Projects Owned:** `Unity/Packages/**`, `Unity/ProjectSettings/**`, `Unity/Assets/Hotelium/Presentation/{Bootstrap,Camera,World,Build}/**`, `Unity/Assets/Hotelium/{Prefabs,Materials,Scenes}/**`.
- **Dependencies:** `WP-06`.
- **Acceptance Tests:** Unity opens with zero compile/duplicate-DLL errors; demo hotel renders on isometric grid; drag-building, door connectivity warnings, overlays, demolish refund, and moving staff capsules match live simulation state.

### WP-08 — Unity Management UI & End-to-End Playable Slice (`Wave 3`)
- **Scope:** Build *Big Ambitions*-style crisp management panels consuming `IGameApplicationService` read models with `LateUpdate` dirty flags: Property Browser (Apaleo + LocalDemo + offline cache), Build Bar, Always-visible KPI Bar, Finance & P&L Panel, Market/Pricing/Marketing Panel, Loans Panel, Staff & Candidates Panel, Reviews Feed, Speed Controls (`Pause/1×/2×/4×` + Spacebar), Save/Load Slots + Recovery Prompt, and Bankruptcy Game Over Modal.
- **Files / Projects Owned:** `Unity/Assets/Hotelium/Presentation/UI/**`.
- **Dependencies:** `WP-07`.
- **Acceptance Tests:** Manual playtest checklist completes full vertical slice (`04-scope-and-requirements.md §2`): import/cache → disconnect network → build → hire → run days → borrow/market → hit Tier 2 unlock AND trigger bankruptcy → save/reload cleanly.

### WP-09 — Live Apaleo Sandbox Verification & Commercial Sign-Off (`Wave 4 / Parallel`)
- **Scope:** Verify Apaleo base API URLs, OAuth2 `tokenUrl`/`authorizationUrl`, PKCE/broker plan for Steam builds (`R-05`), rate-limit quotas & `429` headers (`R-01`), initialized sandbox rates (`R-03`), and commercial ToS/licensing (`R-04`). Update `01-discovery/03-data-source-analysis.md`, `04-technical-feasibility.md`, and `04-integration-architecture.md`.
- **Files / Projects Owned:** `Documentation/01-discovery/{03,04}-*.md`, `tests/Hotelium.Tests.Apaleo/` `[Explicit]` live test fixture, minor config defaults in `ApaleoOptions`.
- **Dependencies:** `WP-04` + authorized Apaleo sandbox credentials.
- **Acceptance Tests:** `[Explicit] [Category("LiveApaleo")]` test imports real sandbox property → strips legal/PII → caches JSON → game launches offline from cache.

### WP-10 — Playtest Balancing, Perf Profiling & CI (`Wave 4`)
- **Scope:** Add GitHub Actions workflow (`dotnet build`, `dotnet test`, `sync-unity-libs` dry-run, secret scan), run Unity Profiler on 50-room / 100-agent scene (`NFR-003` ≥ 60 FPS), tune `config/balance.json` against GDD §12.4 sanity targets.
- **Files / Projects Owned:** `.github/workflows/**`, `config/balance.json`, `Documentation/06-quality-and-release/02-performance-requirements.md`.
- **Dependencies:** `WP-08`.
- **Acceptance Tests:** Green CI on PR; 50-room/100-agent build sustains ≥ 60 FPS at 1080p and `< 2s` 30-day headless benchmark.
