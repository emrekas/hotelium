# ADR-010 — Versioned Atomic JSON Saves for Vertical Slice (Re-evaluating SQLite)

- **Status:** **Proposed — Requires User Approval** *(supersedes Foundation `ADR-010` Proposed SQLite choice; reconciles Lifecycle `ADR-003`)*
- **Date:** 2026-12-24
- **Related:** [05-data-architecture.md](../05-data-architecture.md), [ADR-016](./ADR-016-json-serialization-newtonsoft.md), `FR-062`, `FR-063`, `NFR-006`

## Context
Foundation `ADR-010` (`Proposed`), `FR-062`, and Lifecycle §3.3 initially suggested **SQLite** for local persistence. For the Unity 6000.7.1f1 vertical slice (single hotel, single floor, ~50 rooms, 30–365 game days), saves are small (`~50–500 KB`), written as whole consistent snapshots, and built/tested in parallel across headless `.NET 8` CI and Unity Windows players.

SQLite in Unity requires native C libraries (`e_sqlite3.dll`/`sqlite3.dll`), platform plugin importer configuration, and IL2CPP/Mono binding verification, and yields opaque binary `.db` files that slow debugging of determinism/RNG/ledger bugs.

## Considered Alternatives
1. **SQLite (`sqlite-net-pcl` or `Microsoft.Data.Sqlite`)** — strong relational indexing and partial writes for massive multi-year/multi-property data, but adds native plugin friction, Unity IL2CPP risk, and opaque diffs for vertical slice.
2. **Versioned Atomic JSON Saves (`Newtonsoft.Json`)** — zero native plugins, pure managed IL, official Unity package support, human-readable for determinism/ledger inspection, atomic `.tmp` → `.bak` → `File.Replace` with SHA-256 checksum, `< 50 ms` round-trip.
3. **Binary custom serializer / protobuf** — compact and fast, but high schema-migration complexity and non-inspectable during slice iteration.

## Decision
Use **Versioned Atomic JSON Saves** behind `ISaveRepository` (`Hotelium.Application.Abstractions`) for the vertical slice, with `schemaVersion` + `JObject` `SaveMigrator`, SHA-256 payload checksum, and `.bak` / autosave recovery (`NFR-006`).

Preserve `ISaveRepository` cleanly so **SQLite can be reintroduced post-MVP** if multi-property portfolios (`FR-072`) exceed 5 MB saves, 250 ms latency, or 50,000 ledger rows requiring SQL queries.

## Consequences
- **Positive:** Zero native plugin crashes or Unity import hassles; identical serializer on `net8.0` and Unity; trivial JSON fixture tests for save migrations; instant human inspection of RNG/ledger state.
- **Negative:** Full snapshot rewritten on each save (acceptable under ~5 MB); requires updating `FR-062` / Foundation `ADR-010` wording if approved by user.
