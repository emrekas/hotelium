# System Architecture — Hotelium

**Document type:** System architecture  
**Status:** Proposed (confirmed constraints labeled inline)  
**Version:** 0.1  
**Last updated:** 2026-12-24  
**Authoritative for:** Solution layout, module/project boundaries, dependency rules, Unity integration strategy, and C# / TFM compatibility constraints.  
**Related:** [00-documentation-index.md](../00-project-management/00-documentation-index.md) · [04-scope-and-requirements.md](../00-project-management/04-scope-and-requirements.md) · [02-project-structure.md](../04-implementation/02-project-structure.md) · [ADR Index](./07-technical-decisions/README.md)

---

## 1. Architectural Overview

Hotelium is a **modular monolith** built in **C#** targeting **Unity 6000.7.1f1** on Windows (`Confirmed`). All core business rules, deterministic simulation, application orchestration, Apaleo integration, and save persistence live in **pure .NET class libraries (`netstandard2.1`) with zero Unity Engine references**, compiled and tested independently with `dotnet test` (NUnit on `net8.0`).

Unity serves strictly as the **Presentation Layer** (`MonoBehaviour` views, camera, low-poly block rendering, UI dashboards, input, audio). It drives the simulation clock from `Update` and issues commands/queries through the Application layer.

```text
+-----------------------------------------------------------------------+
|                       Unity Presentation Layer                        |
|  (Unity 6000.7.1f1 — Assets/Hotelium/Presentation/)                   |
|  Camera | Grid/Block Renderer | Agent Proxies | UI Dashboards | Audio |
|  SimulationHost (drives Advance(dt) & dispatches commands)            |
+----------------------------------+------------------------------------+
                                   | calls commands/queries; subscribes to events
                                   v
+-----------------------------------------------------------------------+
|                       Hotelium.Application                            |
|  (netstandard2.1 — Commands, Queries, Handlers, GameFacade,           |
|   Read Models, Event Bus, Ports: IHotelDataProvider, ISaveRepository, |
|   IPropertySnapshotCache, IGameConfigLoader, IStoragePaths)           |
+------------+----------------------------------------+-----------------+
             |                                        |
             v                                        | implemented by
+-------------------------+                           |
|   Hotelium.Simulation   |           +---------------+-------------------+
|  (netstandard2.1 —      |           |                                   |
|   Clock, MinHeapQueue,  |           v                                   v
|   RNG Streams, 8 Systems| +---------------------------+ +-------------------------------+
|   Grid Pathfinding)     | | Hotelium.Infrastructure.  | | Hotelium.Infrastructure.      |
+------------+------------+ | Apaleo (netstandard2.1)   | | Persistence (netstandard2.1)  |
             |              | OAuth2, GET-only guard,   | | Atomic Versioned JSON Saves,  |
             v              | Mapper, LocalDemoProvider | | Migrations, Snapshot Cache,   |
+-------------------------+ |                           | | Balance JSON Config Loader    |
|    Hotelium.Domain      | +---------------------------+ +-------------------------------+
|  (netstandard2.1 —      |
|   Aggregates, Entities, |       External Boundary:
|   Value Objects,        |       - Apaleo REST API (read-only HTTPS GET)
|   Invariants, Events)   |       - Local Filesystem (Saves / Cache / Config)
+-------------------------+
```

> **Note:** An optional future `Hotelium.Infrastructure.Ai` library (`ADR-012`) will plug into an `IAiContentProvider` port in `Hotelium.Application` for non-authoritative guest/employee dialogue and reviews without modifying `Domain` or `Simulation`.

---

## 2. Projects & Dependency Matrix

| Project | Target Framework | Responsibilities | Allowed Project References | Forbidden Dependencies |
|---|---|---|---|---|
| `Hotelium.Domain` | `netstandard2.1` | Pure domain aggregates, entities, value objects, invariants, domain events, enums, balance config model. | *(none)* | UnityEngine, HTTP, JSON, IO, Apaleo DTOs |
| `Hotelium.Simulation` | `netstandard2.1` | Deterministic clock, priority queue scheduler, pure-C# RNG streams, grid BFS pathfinding, 8 `ISimulationSystem` implementations, state hash calculation. | `Hotelium.Domain` | UnityEngine, HTTP, JSON, IO, `System.DateTime.Now`, `System.Random` |
| `Hotelium.Application` | `netstandard2.1` | Commands, queries, `CommandResult<T>`, handlers, `GameFacade`, immutable read models, in-process event bus, and port interfaces (`IHotelDataProvider`, `ISaveRepository`, `IPropertySnapshotCache`, `IGameConfigLoader`, `IStoragePaths`). | `Hotelium.Domain`, `Hotelium.Simulation` | UnityEngine, Apaleo HTTP/DTOs, filesystem concrete classes |
| `Hotelium.Infrastructure.Apaleo` | `netstandard2.1` | Read-only `ApaleoHotelDataProvider`, GET-only `DelegatingHandler`, OAuth2 client-credentials provider, pagination/`204`/backoff handling, external DTOs, `ApaleoToSnapshotMapper`, `LocalDemoHotelDataProvider`, credential resolution. | `Hotelium.Application` *(and transitively `Domain` types only where needed)* | UnityEngine, Apaleo write endpoints, PII serialization |
| `Hotelium.Infrastructure.Persistence` | `netstandard2.1` | `JsonSaveRepository` (atomic temp+rename, `.bak`, SHA-256), `SaveMigrator`, `FilePropertySnapshotCache`, `JsonBalanceConfigLoader`, `DefaultStoragePaths`. | `Hotelium.Application`, `Hotelium.Domain`, `Hotelium.Simulation` | UnityEngine, HTTP, Apaleo DTOs |
| `Hotelium.Tests.*` *(5 test projects)* | `net8.0` | NUnit unit, determinism, replay, mocked-HTTP integration, persistence recovery, and headless end-to-end tests. | Corresponding `src/` project(s) | UnityEngine |
| `Unity/Assets/Hotelium/Presentation/` | Unity 6000.7.1f1 (`.NET Standard 2.1` profile) | `SimulationHost`, camera, grid/low-poly room rendering, agent proxies, UI Toolkit / uGUI dashboards, input, scene wiring, DI composition root. | Compiled plugin DLLs of all 5 `src/` libraries (via `Assets/Plugins/Hotelium/`) | Direct mutation of domain entities (must go through `GameFacade` commands) |

### Key Dependency Rules (Enforced by `.csproj` & CI)

1. **Inward-only dependencies:** `Domain` knows nothing; `Simulation` knows only `Domain`; `Application` defines ports implemented outward by `Infrastructure.*`.
2. **Provider isolation (`NFR-007`):** Apaleo DTOs (`PropertyModel`, `UnitGroupModel`, `UnitModel`, etc.) are `internal` to `Hotelium.Infrastructure.Apaleo` and mapped to `PropertySnapshot` before leaving the assembly.
3. **Zero Unity references in core (`NFR-001`):** None of the five `src/` projects reference `UnityEngine.dll` or `UnityEditor.dll`.
4. **No business logic in `MonoBehaviour`s:** Presentation reads DTO snapshots and dispatches commands via `IGameApplicationService`.
5. **Single composition root:** In Unity, a single `GameBootstrap` component instantiates `DefaultStoragePaths`, `JsonBalanceConfigLoader`, `FilePropertySnapshotCache`, `JsonSaveRepository`, `ApaleoHotelDataProvider` / `LocalDemoHotelDataProvider`, and `GameFacade`. In headless tests, a test fixture wires the exact same objects with temp directories and mock HTTP handlers.

---

## 3. Shared .NET + Unity Consumption Strategy (`ADR-014`)

Two options exist for sharing `src/` libraries between `dotnet test` and Unity 6000.7.1f1:

| Criterion | Option A: Built `netstandard2.1` DLLs synced to `Unity/Assets/Plugins/Hotelium/` | Option B: Source files linked/symlinked with `.asmdef` |
|---|---|---|
| Single source of truth | **Yes** — `.csproj` only | No — duplicate `.csproj` + `.asmdef` maintenance |
| Unity `.meta` churn in parallel agent PRs | **Minimal** (only plugin dir; DLLs gitignored) | High — every added `.cs` triggers Unity `.meta` diffs |
| Windows symlink/junction fragility | **None** | High without admin/developer mode |
| Enforces zero-Unity-ref & C# 9 | **Yes** — hard MSBuild compiler gate | Weak unless dual builds run continuously |
| NuGet package resolution (`Newtonsoft.Json`) | **Clean** — sync copies only required non-Unity DLLs | Manual DLL copy needed anyway |
| Unity iteration speed | Extra build+sync step (`tools/sync-unity-libs.ps1`) | Instant recompile inside Unity |
| Debugging in Unity | Full stepping via portable `.pdb` (`<DebugType>portable</DebugType>`) | Native |

**Decision (`Proposed` — see [ADR-014](./07-technical-decisions/ADR-014-shared-library-layout-and-unity-consumption.md)):** Choose **Option A — Built `netstandard2.1` DLLs synced into `Unity/Assets/Plugins/Hotelium/`** via `tools/sync-unity-libs.ps1`.

- `Hotelium.Domain.dll`, `Hotelium.Simulation.dll`, `Hotelium.Application.dll`, `Hotelium.Infrastructure.Apaleo.dll`, `Hotelium.Infrastructure.Persistence.dll` (plus portable `.pdb` and `.xml` docs) are copied after `dotnet build` / `dotnet publish`.
- `Newtonsoft.Json.dll` is **not** copied from NuGet into `Assets/Plugins/` if Unity installs `com.unity.nuget.newtonsoft-json` (avoids duplicate-type errors). `tools/sync-unity-libs.ps1` explicitly excludes assemblies supplied by Unity packages.
- Synced `.dll`/`.pdb` outputs in `Unity/Assets/Plugins/Hotelium/` are `.gitignore`d and produced by `tools/sync-unity-libs.ps1` (also runnable in CI).

---

## 4. Unity C# 9 & `netstandard2.1` Compatibility Constraints

Unity 6000.7.1f1 compiles scripts with the **C# 9** language ceiling and the **`.NET Standard 2.1`** API profile (`Proposed` verification on target editor build before `WP-07`). To prevent syntax or BCL mismatches across `dotnet test` (`net8.0`) and Unity, `Directory.Build.props` enforces:

```xml
<!-- Shared MSBuild rules for src/*.csproj (illustrative) -->
<PropertyGroup>
  <TargetFramework>netstandard2.1</TargetFramework>
  <LangVersion>9.0</LangVersion>
  <Nullable>enable</Nullable>
  <TreatWarningsAsErrors>true</TreatWarningsAsErrors>
  <DebugType>portable</DebugType>
  <Deterministic>true</Deterministic>
</PropertyGroup>
```

### Forbidden C# 10+ Features in `src/`
- File-scoped namespaces (`namespace Foo;`) — use block namespaces (`namespace Foo { ... }`).
- `global using` directives.
- `required` members and `init`-only caveats (note: `record` and `init` work in C# 9 **only** with `IsExternalInit` shim polyfill when targeting `netstandard2.1`! Define a tiny `internal static class IsExternalInit {}` polyfill or use standard classes with read-only constructors — recommend plain immutable classes/structs or internal `IsExternalInit` shim documented in `WP-01`).
- Primary constructors on classes/structs (C# 12).
- Collection expressions (`[1, 2, 3]`, C# 12).
- Raw string literals (`"""..."""`, C# 11).
- `record struct` (C# 10).

### Missing .NET 6+ BCL Types in `netstandard2.1`
- **No `DateOnly` / `TimeOnly`:** Use domain value objects `GameDate` (integer `DayIndex`) and `GameTime` (integer `MinuteOfDay`, `0..1439`).
- **No `System.Collections.Generic.PriorityQueue<TElement, TPriority>`:** `Hotelium.Simulation` implements its own deterministic `MinHeapPriorityQueue<T>` keyed by `(long ExecuteAtMinute, long SequenceId)`.
- **No built-in `System.Text.Json`:** Use **`Newtonsoft.Json` 13.0.x** (`ADR-016`), matching Unity's official `com.unity.nuget.newtonsoft-json` package.
- **No `ArgumentNullException.ThrowIfNull`:** Use explicit `if (x is null) throw new ArgumentNullException(nameof(x));`.
- **No `System.Random.Shared` / unstable `System.Random`:** Use pure-C# seeded RNG (`Pcg32RandomStream`, `ADR-011`).

---

## 5. Runtime Threading & Execution Model

| Concern | Thread | Notes |
|---|---|---|
| Domain mutation & simulation ticks | Unity main thread (or test thread) | Single-threaded deterministic mutation; zero locks required inside `Domain`/`Simulation`. |
| Apaleo HTTPS requests | Async background I/O (`Task`) | Never blocks main thread (`Foundation §18`); UI displays loading/error state; result marshaled back on completion. |
| Save/Load disk serialization | Main thread snapshot → optional background file write (`Task`) | Snapshot captured atomically between ticks so state cannot tear; `< 1s` target (`NFR-006`). |
| Future AI/LLM calls (`ADR-012`) | Async background I/O (`Task`) | Never blocks simulation; outputs validated before presentation or command dispatch. |

---

## 6. Traceability & Key Decisions

- **Replaces/refines:** `Foundation §4` (layered layout), `Foundation §15` (repository layout adapted for `src/` + `Unity/` separation).
- **Decisions recorded:** [ADR-014](./07-technical-decisions/ADR-014-shared-library-layout-and-unity-consumption.md), [ADR-015](./07-technical-decisions/ADR-015-read-only-apaleo-provider-boundary.md), [ADR-016](./07-technical-decisions/ADR-016-json-serialization-newtonsoft.md).
- **Verification pending:** Confirm Unity 6000.7.1f1's exact bundled `com.unity.nuget.newtonsoft-json` version and `.NET Standard 2.1` IL2CPP/Mono player settings during `WP-07`.
