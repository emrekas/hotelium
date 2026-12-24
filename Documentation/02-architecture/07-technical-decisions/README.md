# Architecture Decision Records (ADR) — Hotelium

**Document type:** ADR reconciliation index  
**Status:** Proposed (baseline Accepted items carried from Foundation §19)  
**Version:** 0.1  
**Last updated:** 2026-12-24  
**Related:** [Hotel Tycoon — Project Foundation & Technical Architecture.md](../../../Hotel%20Tycoon%20%E2%80%94%20Project%20Foundation%20%26%20Technical%20Architecture.md) (§19) · [Hotel Tycoon - Documentation & Development Lifecycle.md](../../../Hotel%20Tycoon%20-%20Documentation%20%26%20Development%20Lifecycle.md) (§2)

> **Numbering reconciliation:** Foundation §19 established `ADR-001`–`ADR-013`, while Lifecycle §2 sketched a 4-item placeholder list (`ADR-001`–`ADR-004`). To preserve all existing Foundation references without renumbering, **Foundation IDs `ADR-001`–`ADR-013` are kept canonical**, Lifecycle's 4 topics map directly onto them below, and new architectural decisions begin at **`ADR-014`**.

> **Acronym note:** Here **ADR** means *Architecture Decision Record*, not *Average Daily Rate*.

---

## Master ADR Registry

| ID | Title | Lifecycle §2 Equivalent | Status | File |
|---|---|---|---|---|
| **ADR-001** | Use Unity 6000.7.1f1 as game engine | Lifecycle `ADR-001` (engine-selection) | Accepted | [ADR-001-engine-selection.md](./ADR-001-engine-selection.md) |
| **ADR-002** | Use C# as primary language (C# 9 ceiling for core libs) | — | Accepted | *(Foundation §19; details in ADR-014)* |
| **ADR-003** | Use modular monolith architecture | — | Accepted | *(Foundation §19; details in `01-system-architecture.md`)* |
| **ADR-004** | Use Apaleo as initial real-world hotel data provider | — | Accepted | *(Foundation §19; read-only details in ADR-015)* |
| **ADR-005** | Use a provider abstraction (`IHotelDataProvider`) | Lifecycle `ADR-002` (provider-abstraction) | Proposed *(refines Accepted baseline)* | [ADR-005-provider-abstraction.md](./ADR-005-provider-abstraction.md) |
| **ADR-006** | Implement compatible local PMS subset in-process (no HTTP server for MVP) | — | Accepted *(in-process refined)* | *(Foundation §19; `04-integration-architecture.md §1`)* |
| **ADR-007** | Keep fictional reservations local | — | Accepted | *(Foundation §19)* |
| **ADR-008** | Implement payments & append-only ledger locally | — | Accepted | *(Foundation §19)* |
| **ADR-009** | Generate guests algorithmically | — | Accepted | *(Foundation §19)* |
| **ADR-010** | Use Versioned Atomic JSON Saves for vertical slice *(re-evaluates SQLite)* | Lifecycle `ADR-003` (local-persistence) | **Proposed (User approval needed)** | [ADR-010-local-persistence-versioned-json.md](./ADR-010-local-persistence-versioned-json.md) |
| **ADR-011** | Use deterministic fixed-tick simulation engine (`PCG32` + `MinHeapPriorityQueue`) | Lifecycle `ADR-004` (simulation-engine) | Proposed *(principle Accepted)* | [ADR-011-deterministic-simulation-engine.md](./ADR-011-deterministic-simulation-engine.md) |
| **ADR-012** | Use LLMs for optional flavor content only, never authoritative logic | — | Accepted | *(Foundation §19)* |
| **ADR-013** | Support offline gameplay after property initialization via local cache | — | Accepted | *(Foundation §19)* |
| **ADR-014** | Shared `netstandard2.1` libraries in `src/` synced as built DLLs to Unity | *(New)* | **Proposed (User approval needed)** | [ADR-014-shared-library-layout-and-unity-consumption.md](./ADR-014-shared-library-layout-and-unity-consumption.md) |
| **ADR-015** | Split read-only `IHotelDataProvider` from local PMS with GET-only HTTP guard | *(New)* | Proposed | [ADR-015-read-only-apaleo-provider-boundary.md](./ADR-015-read-only-apaleo-provider-boundary.md) |
| **ADR-016** | Use `Newtonsoft.Json` for `netstandard2.1` + Unity JSON serialization | *(New)* | Proposed | [ADR-016-json-serialization-newtonsoft.md](./ADR-016-json-serialization-newtonsoft.md) |
| **ADR-017** | Working defaults for open gameplay questions (start grid, currency, inspection) | *(New)* | **Proposed (User approval needed)** | [ADR-017-open-gameplay-defaults-flexibility.md](./ADR-017-open-gameplay-defaults-flexibility.md) |
