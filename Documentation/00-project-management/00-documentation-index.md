# Hotelium Documentation Index

Single entry point for all active project docs. Read only the file needed for your task.

## Reading Order

1. **Code/architecture rules**: `AGENTS.md` + Serena memories (`core`, `tech_stack`, `conventions`, `suggested_commands`).
2. **Product & requirements**: `03-game-design-document.md` or `04-scope-and-requirements.md`.
3. **Architecture & data**: target file in `Documentation/02-architecture/`.
4. **Active work**: `Documentation/07-research/00-active-roadmap.md` (Waves K–M + open todos).

## Document Map

| Area | File | Owns |
|---|---|---|
| Project Mgmt | [03-game-design-document.md](03-game-design-document.md) | Vision, pillars, non-goals, core loop, formulas, progression, `config/*.json` pointers |
| Project Mgmt | [04-scope-and-requirements.md](04-scope-and-requirements.md) | Permanent exclusions, `FR-001`–`FR-073`, `NFR-001`–`NFR-010`, shipped status |
| Project Mgmt | [05-glossary.md](05-glossary.md) | Acronym disambiguation (`ADR`), Apaleo→Hotelium terms, KPI formulas |
| Discovery | [01-apaleo-feasibility-and-risks.md](../01-discovery/01-apaleo-feasibility-and-risks.md) | 2026-12-24 live Apaleo facts, `R-01`–`R-09` risks, open `R-04`/`R-05` items |
| Architecture | [01-system-and-application.md](../02-architecture/01-system-and-application.md) | Dependencies, threading, C# 9 traps, CQRS/`CommandResult`, UI dirty-flag, undo/redo |
| Architecture | [02-domain-invariants.md](../02-architecture/02-domain-invariants.md) | Aggregate boundaries, `INV-01`–`INV-14`, state transitions, domain events |
| Architecture | [03-simulation.md](../02-architecture/03-simulation.md) | Clock/accumulator, 5 PCG32 streams, system order, BFS cache, perf budgets |
| Architecture | [04-integration-and-data.md](../02-architecture/04-integration-and-data.md) | 3-contract Apaleo boundary, gotchas, mapping/PII exclusions, atomic JSON saves, migrations |
| Architecture | [05-decisions.md](../02-architecture/05-decisions.md) | Single ADR registry (`ADR-001`–`ADR-017`, status, rationale, revisit triggers) |
| Structure | [02-project-structure.md](../04-implementation/02-project-structure.md) | `.csproj`/TFM matrix, actual `src/`/`tests/`/`Unity/` layout, NUnit & `.gitignore` rules |
| Roadmap | [00-active-roadmap.md](../07-research/00-active-roadmap.md) | Waves K–M contracts, Steam pitfalls, legal checklist, open UI/asset todos |
| Research | [01-wave-k-apaleo-events.md](../07-research/01-wave-k-apaleo-events.md) | Wave K Apaleo schemas, block lifecycle, `DayUse`, 4-score reveal, `src/` seams |
| Research | [02-economy-balance-reference.md](../07-research/02-economy-balance-reference.md) | STR KPIs, P&L/elasticity/demand, DSCR, `challenge.json`, rivals, macro/upkeep formulas |
| Research | [03-wave-lm-tech-ux-reference.md](../07-research/03-wave-lm-tech-ux-reference.md) | Wave L/M juice/audio caps, Cornell/PA2 staff, blueprints/prestige, `BizMan`, URP/UI DoD |
| Research | [04-tycoon-depth-research-floors-worldmap.md](../07-research/04-tycoon-depth-research-floors-worldmap.md) | Day-by-day pacing, 18-node R&D tree, F1–F5 multi-floor, 8-country world map, concepts, executive decisions |
| Legal | [CREDITS.md](../../CREDITS.md) | Third-party asset, font, library, and data attributions |

## Apaleo API Lookup (Never Open `./specs/`)

- Start at [docs/api/index.md](../../docs/api/index.md) (12-service TOC; per-service lists in `docs/api/index/<svc>.md`) or run `tools/spec services` / `tools/spec search <term>`.
- Fetch cards with `tools/spec op <id> [--brief]`, `tools/spec schema <Name> [--brief]`, `uses`, `needs`, `path`.
- Error codes: [docs/api/errors.md](../../docs/api/errors.md).
- Rebuild after spec changes: `python tools/build_api_docs.py`.
