# Hotelium Core Map

Single-player hotel management tycoon (*Mad Games Tycoon 2* × *Big Ambitions*) with read-only Apaleo property import (offline cached, zero guest PII, all operations local/fictional).

## Layout
- `src/Hotelium.Domain` — pure domain models, enums, `BalanceConfig`, `CalendarConfig`, events, rivals, macro economy, compliance.
- `src/Hotelium.Simulation` — deterministic simulation engine (`SimulationEngine`), PCG32 RNG streams, BFS nav, scheduling, systems (`EconomyAndAuditSystem`, `RivalCompetitionSystem`, `MacroAndComplianceSystem`, etc.).
- `src/Hotelium.Application` — `IGameApplicationService`, `GameFacade`, commands, immutable read models (`ReadModels.cs`), `SavePayloadMapper`, undo/redo stack, auto-placer.
- `src/Hotelium.Infrastructure.Apaleo` — read-only Apaleo OAuth/HTTP adapter (`SendExplicitScopes = false`).
- `src/Hotelium.Infrastructure.Persistence` — atomic versioned JSON saves, migrations, `JsonBalanceConfigLoader`.
- `tests/` — NUnit suites mirroring the 5 `src/` projects (`Hotelium.Tests.*`).
- `config/` — `balance.json` (presets, costs, rates, challenge knobs) and `calendar.json` (offline weather/holidays).
- `Unity/Assets/Hotelium/` — Unity presentation (`Editor/`, `Presentation/{Audio,Bootstrap,Build,Camera,UI,World}`, `Rendering/`, `Scenes/Main.unity`).
- `Unity/Assets/Resources/` — runtime-loaded assets (`Fonts/Inter-{Regular,Bold}.ttf`, `Materials/Hotelium*.mat` shader templates).
- `Documentation/` — architecture, GDD, discovery, research dossiers (`07-research/00..14-*.md`).
- `tools/` — `sync-unity-libs.ps1`, `spec`, `build_api_docs.py`.

## Hard Invariants
- Never open anything in `./specs/`. Use `docs/api/index.md` and `tools/spec search|op|schema|uses|needs|path`.
- Never read, echo, log, or commit `apaleo.local.json` or `*.local.json` (live Apaleo credentials, gitignored).
- Never leak mutable Domain objects into Unity; go through `IGameApplicationService`.
- Simulation determinism: PCG32 RNG streams only — never `System.Random`, `Random.Shared`, or `DateTime.Now`.
- Keep backward compatibility when extending `SaveDtos.cs` / `GameSavePayload` (missing fields on older saves default cleanly).
- `.NET` DLLs and `config/balance.json` under `Unity/Assets/Plugins/Hotelium/` and `Unity/Assets/StreamingAssets/Config/` are gitignored generated artifacts synced from Release builds.

## Memory Index
- Versions, target frameworks, packages, URP/rendering setup: `mem:tech_stack`
- Windows PowerShell build, test, DLL sync, Unity batchmode, and Apaleo spec lookup commands: `mem:suggested_commands`
- C#/Unity coding rules, shader-stripping/font traps, and UI conventions: `mem:conventions`
- Mandatory verification steps before finishing `.NET` or Unity tasks: `mem:task_completion`
