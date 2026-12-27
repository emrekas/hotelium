# Hotelium Core Map

Single-player hotel tycoon (*Mad Games Tycoon 2* × *Big Ambitions*) with read-only Apaleo import (offline cached, zero PII, local/fictional ops).

## Layout
- `src/Hotelium.Domain` — models, enums, `BalanceConfig`, `CalendarConfig`, events, rivals, macro, compliance
- `src/Hotelium.Simulation` — `SimulationEngine`, PCG32 RNG, BFS nav, scheduling, economy/rival/macro systems
- `src/Hotelium.Application` — `IGameApplicationService`, `GameFacade`, commands, `ReadModels.cs`, `SavePayloadMapper`, undo/redo
- `src/Hotelium.Infrastructure.Apaleo` — read-only OAuth/HTTP adapter
- `src/Hotelium.Infrastructure.Persistence` — atomic versioned JSON saves, migrations, `JsonBalanceConfigLoader`
- `tests/` — NUnit suites (`Hotelium.Tests.*`); `config/` — `balance.json`, `calendar.json`
- `Unity/Assets/Hotelium/` — `Editor/`, `Presentation/`, `Rendering/`, `Scenes/Main.unity`
- `Unity/Assets/Resources/` — runtime fonts, `Materials/Hotelium*.mat` templates
- `Documentation/` — GDD, architecture, research (`07-research/00..14-*.md`); `tools/` — `sync-unity-libs.ps1`, `spec`, `build_api_docs.py`

## Hard Invariants
- Never open `./specs/`; use `docs/api/index.md` + `tools/spec`.
- Never read/echo/log/commit `apaleo.local.json` or `*.local.json` (gitignored creds).
- Never leak mutable Domain objects to Unity; use `IGameApplicationService`.
- PCG32 RNG streams only (never `System.Random`, `Random.Shared`, `DateTime.Now`).
- Backward-compatible `SaveDtos.cs` / `GameSavePayload` (missing fields default cleanly).
- `Unity/Assets/Plugins/Hotelium/` DLLs + `StreamingAssets/Config/balance.json` are gitignored generated artifacts.

## Memory Index
- `mem:core` — layout, invariants, index
- `mem:tech_stack` — frameworks, packages, URP, fonts, exe
- `mem:conventions` — C#/Unity rules, Apaleo OAuth, traps
- `mem:suggested_commands` — commands + verification checklist
