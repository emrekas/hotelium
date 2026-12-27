# Project Structure — Hotelium

Actual layout, `.csproj` matrix, test conventions, `.gitignore` rules. Links: [05-decisions.md](../02-architecture/05-decisions.md) · [04-integration-and-data.md](../02-architecture/04-integration-and-data.md).

## Repository Tree
```text
hotelium/
├── Hotelium.sln, Directory.Packages.props, .gitignore, AGENTS.md, CLAUDE.md, CREDITS.md
├── apaleo.local.json                    # Gitignored sandbox creds (NFR-005)
├── config/                              # balance.json, calendar.json
├── src/                                 # netstandard2.1 / C# 9.0 (src/Directory.Build.props)
│   ├── Hotelium.Domain/                 # Building, Common, Economy, Events, Guests, Market, Operations, Properties, Reservations, Rooms
│   ├── Hotelium.Simulation/             # Clock/, Navigation/, Randomness/, Scheduling/, State/(4), Systems/(16)
│   ├── Hotelium.Application/            # Abstractions/, Commands/, Common/, Events/, Queries/, Services/
│   ├── Hotelium.Infrastructure.Apaleo/  # Flat layout (DTOs, provider, mapper, auth/retry/read-only, LocalDemo)
│   └── Hotelium.Infrastructure.Persistence/ # Flat layout (atomic writer, save repo/migrator, snapshot cache, config loader, paths)
├── tests/                               # net8.0 NUnit (tests/Directory.Build.props)
│   └── Hotelium.Tests.{Domain,Simulation,Apaleo,Persistence,Application}/
├── Unity/Assets/
│   ├── Hotelium/
│   │   ├── Editor/, Fonts/, Materials/, Prefabs/, Rendering/, Scenes/Main.unity
│   │   └── Presentation/                # Audio(2), Bootstrap(4), Build(1), Camera(1), UI(32), World(17)
│   ├── Plugins/Hotelium/                # Synced DLLs/PDBs (gitignored)
│   ├── StreamingAssets/                 # Synced config JSONs
│   └── Furniture Mega Pack/, ThirdParty/, Resources/, Captures/
├── tools/                               # build_api_docs.py, spec, sync-unity-libs.ps1
├── docs/api/                            # Generated Apaleo OpenAPI markdown (read-only)
└── Documentation/
```

## `.csproj` Matrix & Dependencies

| Project | TFM / Lang | NuGet | Project Refs |
|---|---|---|---|
| `Hotelium.Domain` | `netstandard2.1` / `9.0` | — | — |
| `Hotelium.Simulation` | `netstandard2.1` / `9.0` | — | `Domain` |
| `Hotelium.Application` | `netstandard2.1` / `9.0` | — | `Domain`, `Simulation` |
| `Hotelium.Infrastructure.Apaleo` | `netstandard2.1` / `9.0` | `Newtonsoft.Json` | `Application` |
| `Hotelium.Infrastructure.Persistence` | `netstandard2.1` / `9.0` | `Newtonsoft.Json` | `Application`, `Domain`, `Simulation` |
| `Hotelium.Tests.Domain` | `net8.0` / `12.0` | NUnit, Adapter, Test.Sdk | `Domain` |
| `Hotelium.Tests.Simulation` | `net8.0` / `12.0` | same | `Domain`, `Simulation` |
| `Hotelium.Tests.Apaleo` | `net8.0` / `12.0` | same | `Infrastructure.Apaleo`, `Application` |
| `Hotelium.Tests.Persistence` | `net8.0` / `12.0` | same | `Infrastructure.Persistence`, `Application`, `Domain`, `Simulation` |
| `Hotelium.Tests.Application` | `net8.0` / `12.0` | same | All 5 `src/` projects |

> `tools/sync-unity-libs.ps1` copies built `src/*.dll` into Unity; keep `src/` strictly `netstandard2.1` + C# `9.0`.

## Key Modules
- **`Simulation/State/`:** `GuestAgent`, `SimulationSnapshot`, `SimulationStateHasher`, `SimulationWorld`.
- **`Simulation/Systems/` (16):** Core (`ScheduledEventDispatch`, `MarketAndDemand`, `ReservationLifecycle`, `GuestAgent`, `EmployeeAiAndTask`, `RoomMaintenance`, `EconomyAndAudit`, `ReputationAndProgression`, `DomainEventDispatch`) + Waves G–J (`Incident`, `MacroAndCompliance`, `RivalCompetition`, `MentorMission`, `FurnitureBonusHelper`).
- **`Application/Services/`:** `GameFacade`, `GameSessionFactory`, `AutoPlacer`, `AutosaveCoordinator`, `BuildUndoStack`, `DomainEventPublisher`, `SavePayloadMapper`.
- **`Infrastructure.Apaleo/`:** `ApaleoApiDtos`, `ApaleoHotelDataProvider`, `ApaleoOptions`, `ApaleoToSnapshotMapper`, `EnvironmentAndFileCredentialProvider`, `IDelayProvider`, `LocalDemoHotelDataProvider`, `OAuthClientCredentialsTokenProvider`, `ReadOnlyGuardHandler`, `RetryBackoffHandler`.
- **`Infrastructure.Persistence/`:** `AtomicFileWriter`, `DefaultStoragePaths`, `FilePropertySnapshotCache`, `HoteliumJsonSettings`, `ISaveMigration`, `JsonBalanceConfigLoader`, `JsonSaveRepository`, `SaveGameEnvelope`, `SaveMigrator`, `V0ToV1SaveMigration`.

## Test & `.gitignore` Conventions
- **Tests:** `<Subject>Tests.cs`; `<Behavior>_<Scenario>_<Expected>`. Unit tests use `MockHttpMessageHandler`; live Apaleo tests use `[Explicit] [Category("LiveApaleo")]`.
- **`.gitignore`:** `bin/`, `obj/`, `TestResults/`, `*.trx`, `*.coverage` · secrets (`apaleo.local.json`, `*.local.json`, `.env`) · `[Ss]aves/`, `[Cc]ache/` · synced DLLs/PDBs/XMLs & `StreamingAssets/Config/balance.json` · Unity `Library/`, `Temp/`, `Obj/`, `Build/`, `Builds/`, `Logs/`, `UserSettings/`, `MemoryCaptures/`, `Assets/Captures/`, `Unity/*.{csproj,sln,unityproj,pidb,booproj}`.
