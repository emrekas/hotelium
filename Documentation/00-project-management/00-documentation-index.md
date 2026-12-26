# Documentation Index

**Document type:** Navigation & governance index  
**Status:** Proposed  
**Version:** 0.1  
**Last updated:** 2026-12-24  
**Purpose:** Single entry point for all Hotelium documentation, tracking file ownership, status, and vertical-slice reading order.

---

## Status Legend

Per [Documentation Governance Rule 6](../../Hotel%20Tycoon%20-%20Documentation%20&%20Development%20Lifecycle.md), every document and major decision carries one status:

| Status | Meaning |
|---|---|
| **Confirmed** | Explicitly agreed by the user or verified against source specs/docs. |
| **Proposed** | Recommended baseline; awaiting user or team approval. |
| **Pending** | Not yet authored, investigated, or decided. |
| **Rejected** | Considered and explicitly ruled out. |
| **Implemented** | Verified in codebase and automated tests. |

> **Governance note:** Each concept has one authoritative document (Rule 1). Link rather than duplicate. Never open `./specs/` directly — use `docs/api/index.md` and `tools/spec` for Apaleo API lookups.

---

## Root Baseline & Reference Documents

| Path | Role | Status | Notes |
|---|---|---|---|
| [Hotel Tycoon — Project Foundation & Technical Architecture.md](../../Hotel%20Tycoon%20%E2%80%94%20Project%20Foundation%20%26%20Technical%20Architecture.md) | Initial architecture baseline (v1.0) | Confirmed | Baseline reference; build-mode MVP scope and `Pause/1x/2x/4x` speed labels are updated in `03-game-design-document.md` and `04-scope-and-requirements.md`. |
| [Hotel Tycoon - Documentation & Development Lifecycle.md](../../Hotel%20Tycoon%20-%20Documentation%20%26%20Development%20Lifecycle.md) | Documentation structure & governance strategy (v1.0) | Proposed | Defines folder taxonomy, lifecycle phases, and Governance Rules 1–8. |
| [docs/api/index.md](../../docs/api/index.md) | Generated Apaleo OpenAPI index | Confirmed | Authoritative local reference for verified Apaleo operations and schemas. |

---

## `Documentation/` Registry

### `00-project-management/` — Product Definition & Governance

| Document | Scope | Status | Notes |
|---|---|---|---|
| [00-documentation-index.md](./00-documentation-index.md) | Index, statuses, reading order | Proposed | This file (v0.1). |
| `01-project-charter.md` | Objectives, constraints, success criteria | Pending | Deferred; thin-doc focus prioritizes vision, GDD, and scope. |
| [02-product-vision.md](./02-product-vision.md) | Concept, audience, pillars, differentiators, principles | Proposed | Incorporates Confirmed user decisions on feel, visuals, and Apaleo. |
| [03-game-design-document.md](./03-game-design-document.md) | Core loop, build mode, staff, guests, economy, fail state, balance table | Proposed | Balance table and vertical-slice defaults marked Proposed for review. |
| [04-scope-and-requirements.md](./04-scope-and-requirements.md) | Testable FR/NFR list, adapted vertical slice, exclusions | Proposed | Adapts Lifecycle §9 to include grid build mode, basic staff, P&L, loans. |
| [05-glossary.md](./05-glossary.md) | Shared game, hospitality/KPI, Apaleo/PMS, and architecture terms | Proposed | PMS entries cross-checked against `docs/api/`. |

### `01-discovery/` — External API & Feasibility Analysis

> Initial Apaleo discovery docs verified against `docs/api/`; items outside `docs/api/` (URLs, OAuth endpoints, rate limits, licensing) remain **Pending verification**.

| Document | Scope | Status |
|---|---|---|
| [01-apaleo-api-analysis.md](../01-discovery/01-apaleo-api-analysis.md) | Verified endpoints, auth, pagination, rate limits, errors | Proposed |
| [02-api-capability-matrix.md](../01-discovery/02-api-capability-matrix.md) | Mapping Apaleo data vs local game simulation | Proposed |
| `01-discovery/03-data-source-analysis.md` | Data ownership, caching, licensing, offline rules | Pending |
| `01-discovery/04-technical-feasibility.md` | Unity integration, HTTP client, offline constraints | Pending |
| [05-risk-assessment.md](../01-discovery/05-risk-assessment.md) | API, licensing, data quality, and scope risks | Proposed |

### `02-architecture/` — System & Domain Architecture

> Foundation §19 `ADR-001`–`ADR-013` and Lifecycle §2 placeholders are reconciled in [07-technical-decisions/README.md](../02-architecture/07-technical-decisions/README.md). New decisions start at `ADR-014`.

| Document | Scope | Status |
|---|---|---|
| [01-system-architecture.md](../02-architecture/01-system-architecture.md) | Layers, `netstandard2.1` libraries, Unity DLL sync, C# 9 rules | Proposed |
| [02-domain-model.md](../02-architecture/02-domain-model.md) | Entities, aggregates, domain events, invariants, FR map | Proposed |
| [03-application-architecture.md](../02-architecture/03-application-architecture.md) | Commands, queries, read models, event bus, ports | Proposed |
| [04-integration-architecture.md](../02-architecture/04-integration-architecture.md) | Read-only `IHotelDataProvider`, Apaleo adapter, demo provider, caching | Proposed |
| [05-data-architecture.md](../02-architecture/05-data-architecture.md) | SQLite vs. versioned atomic JSON evaluation, schema, migrations | Proposed |
| [06-simulation-architecture.md](../02-architecture/06-simulation-architecture.md) | Clock, `MinHeapPriorityQueue`, PCG32 RNG, 8-system tick order | Proposed |
| [07-technical-decisions/README.md](../02-architecture/07-technical-decisions/README.md) | Reconciled ADR index (`ADR-001`–`ADR-017`) | Proposed |
| [ADR-001-engine-selection.md](../02-architecture/07-technical-decisions/ADR-001-engine-selection.md) | Unity 6000.7.1f1 engine decision (Lifecycle ADR-001) | Confirmed |
| [ADR-005-provider-abstraction.md](../02-architecture/07-technical-decisions/ADR-005-provider-abstraction.md) | Read-only `IHotelDataProvider` abstraction (Lifecycle ADR-002) | Proposed |
| [ADR-010-local-persistence-versioned-json.md](../02-architecture/07-technical-decisions/ADR-010-local-persistence-versioned-json.md) | Versioned atomic JSON saves vs. SQLite (Lifecycle ADR-003) | Proposed |
| [ADR-011-deterministic-simulation-engine.md](../02-architecture/07-technical-decisions/ADR-011-deterministic-simulation-engine.md) | Fixed-tick PCG32 + custom priority queue (Lifecycle ADR-004) | Proposed |
| [ADR-014-shared-library-layout-and-unity-consumption.md](../02-architecture/07-technical-decisions/ADR-014-shared-library-layout-and-unity-consumption.md) | `netstandard2.1` libs synced as DLLs into Unity | Proposed |
| [ADR-015-read-only-apaleo-provider-boundary.md](../02-architecture/07-technical-decisions/ADR-015-read-only-apaleo-provider-boundary.md) | GET-only HTTP guard, minimal scopes, zero PII | Proposed |
| [ADR-016-json-serialization-newtonsoft.md](../02-architecture/07-technical-decisions/ADR-016-json-serialization-newtonsoft.md) | `Newtonsoft.Json` for `netstandard2.1` + Unity | Proposed |
| [ADR-017-open-gameplay-defaults-flexibility.md](../02-architecture/07-technical-decisions/ADR-017-open-gameplay-defaults-flexibility.md) | Configurable defaults for open gameplay questions | Proposed |

### `03-game-systems/` — Detailed System Specifications

| Document | Scope | Status |
|---|---|---|
| `03-game-systems/01-property-management.md` | Property import, configuration, extensions | Pending |
| `03-game-systems/02-construction-and-building.md` | Grid, walls, doors, rooms, validation | Pending |
| `03-game-systems/03-room-management.md` | Room types, cleaning states, maintenance | Pending |
| `03-game-systems/04-guest-generation.md` | Guest segments, preferences, demand sampling | Pending |
| `03-game-systems/05-reservation-management.md` | Booking lifecycle, assignment, check-in/out | Pending |
| `03-game-systems/06-employee-management.md` | Hiring, salaries, skills, morale, shifts | Pending |
| `03-game-systems/07-hotel-operations.md` | Reception, housekeeping, maintenance, later F&B | Pending |
| `03-game-systems/08-economy-and-finance.md` | Ledger, P&L, loans, taxes, bankruptcy | Pending |
| `03-game-systems/09-market-and-demand.md` | Pricing elasticity, marketing, competitors | Pending |
| `03-game-systems/10-events-and-seasonality.md` | Local events, holidays, seasons, weather | Pending |
| `03-game-systems/11-reputation-and-satisfaction.md` | Satisfaction formula, reviews, star tiers | Pending |
| `03-game-systems/12-ai-and-dialogue.md` | Optional LLM dialogue, reviews, scenarios | Pending |

### `04-implementation/` — Engineering Standards

| Document | Scope | Status |
|---|---|---|
| `04-implementation/01-development-standards.md` | Branching, commits, reviews, versioning | Pending |
| [02-project-structure.md](../04-implementation/02-project-structure.md) | `src/`, `tests/`, `Unity/` folders, `.csproj`, namespaces, test naming | Proposed |
| `04-implementation/03-coding-guidelines.md` | C# conventions, DI, errors, naming | Pending |
| `04-implementation/04-testing-strategy.md` | Unit, simulation, integration tests | Pending |
| `04-implementation/05-save-game-and-migrations.md` | Save slots, serialization, recovery | Pending |
| `04-implementation/06-build-and-deployment.md` | Build configs, packaging, distribution | Pending |

### `05-planning/` — Execution & Backlog

| Document | Scope | Status |
|---|---|---|
| [01-development-roadmap.md](../05-planning/01-development-roadmap.md) | Waves, parallel work packages (`WP-01`–`WP-10`), acceptance tests | Proposed |
| `05-planning/02-epics-and-features.md` | Epic and feature breakdown | Pending |
| `05-planning/03-user-stories.md` | Player stories and acceptance scenarios | Pending |
| `05-planning/04-task-breakdown.md` | Engineering tasks and estimates | Pending |
| `05-planning/05-milestones-and-release-plan.md` | Vertical slice, alpha, beta, release | Pending |

### `06-quality-and-release/` — QA & Readiness

| Document | Scope | Status |
|---|---|---|
| `06-quality-and-release/01-quality-requirements.md` | Measurable quality targets | Pending |
| `06-quality-and-release/02-performance-requirements.md` | Tick/FPS/memory budgets | Pending |
| `06-quality-and-release/03-acceptance-criteria.md` | Release & milestone gates | Pending |
| `06-quality-and-release/04-release-checklist.md` | Licensing, saves, packaging checklist | Pending |
| `06-quality-and-release/05-known-issues.md` | Active defects and deferred fixes | Pending |

### `07-research/` — Research & CREDITS (Completed)

| Document | Status | Notes |
|---|---|---|
| [00-action-plan-and-priorities.md](../07-research/00-action-plan-and-priorities.md) | Complete | Research synthesis & action plan. |
| [01-mad-games-tycoon-2-mechanics-and-ux.md](../07-research/01-mad-games-tycoon-2-mechanics-and-ux.md) | Complete | Mechanics & UX research. |
| [02-hotel-tycoon-competitors.md](../07-research/02-hotel-tycoon-competitors.md) | Complete | Competitor comparative research. |
| [03-hotel-economy-pricing-and-balancing.md](../07-research/03-hotel-economy-pricing-and-balancing.md) | Complete | Hotel economy, pricing & balancing notes. |
| [04-tycoon-ui-ux-and-readability.md](../07-research/04-tycoon-ui-ux-and-readability.md) | Complete | UI/UX patterns & readability research. |
| [05-unity-urp-low-poly-diorama-visuals.md](../07-research/05-unity-urp-low-poly-diorama-visuals.md) | Complete | Unity 6 URP low-poly diorama visuals. |
| [06-procedural-audio-and-game-feel.md](../07-research/06-procedural-audio-and-game-feel.md) | Complete | Procedural audio & game feel research. |
| [07-guest-ai-emergent-stories-and-reviews.md](../07-research/07-guest-ai-emergent-stories-and-reviews.md) | Complete | Guest AI, emergent stories & reviews. |
| [08-staff-ai-schedules-and-automation.md](../07-research/08-staff-ai-schedules-and-automation.md) | Complete | Staff AI, scheduling & automation. |
| [09-building-grid-expansion-and-furniture.md](../07-research/09-building-grid-expansion-and-furniture.md) | Complete | Building grid, expansion & furniture UX. |
| [10-free-cc0-assets-and-tools-catalog.md](../07-research/10-free-cc0-assets-and-tools-catalog.md) | Complete | Free CC0 asset & tool catalog. |
| [11-apaleo-real-world-data-opportunities.md](../07-research/11-apaleo-real-world-data-opportunities.md) | Complete | Apaleo & real-world data opportunities. |
| [15-big-ambitions-mechanics-and-ux.md](../07-research/15-big-ambitions-mechanics-and-ux.md) | Complete | Big Ambitions onboarding, `BizMan`, HQ automation & furnishing UX. |
| [16-apaleo-events-and-group-blocks-design.md](../07-research/16-apaleo-events-and-group-blocks-design.md) | Proposed | Apaleo `MeetingRoom`/`EventSpace`, `DayUse`, Groups/Blocks active loop design. |
| [17-game-feel-transformation-roadmap.md](../07-research/17-game-feel-transformation-roadmap.md) | Proposed | Master roadmap for Waves J–M game-feel transformation. |
| [CREDITS.md](../../CREDITS.md) | Confirmed | Root-level third-party tools, libraries, and services credits. |

---

## Vertical-Slice Reading Order

1. [02-product-vision.md](./02-product-vision.md) — understand product feel and non-goals.
2. [03-game-design-document.md](./03-game-design-document.md) — learn core loop, build rules, and starting numbers.
3. [04-scope-and-requirements.md](./04-scope-and-requirements.md) — check exact MVP boundaries and testable FR/NFRs.
4. [05-glossary.md](./05-glossary.md) — align terminology before reading API or architecture docs.
5. [01-apaleo-api-analysis.md](../01-discovery/01-apaleo-api-analysis.md), [02-api-capability-matrix.md](../01-discovery/02-api-capability-matrix.md), and [05-risk-assessment.md](../01-discovery/05-risk-assessment.md) — verified Apaleo contracts, gaps, and risks.
6. [01-system-architecture.md](../02-architecture/01-system-architecture.md) through [06-simulation-architecture.md](../02-architecture/06-simulation-architecture.md) and [ADR Index](../02-architecture/07-technical-decisions/README.md) — architecture & technical decisions.
7. [02-project-structure.md](../04-implementation/02-project-structure.md) and [01-development-roadmap.md](../05-planning/01-development-roadmap.md) — implementation layout and parallel work packages (`WP-01`–`WP-10`).
