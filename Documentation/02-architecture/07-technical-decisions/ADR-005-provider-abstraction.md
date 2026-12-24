# ADR-005 — Provider Abstraction (`IHotelDataProvider`)

- **Status:** Proposed *(refines Accepted Foundation `ADR-005`; reconciles Lifecycle `ADR-002`)*
- **Date:** 2026-12-24
- **Related:** [04-integration-architecture.md](../04-integration-architecture.md), [ADR-015](./ADR-015-read-only-apaleo-provider-boundary.md), `FR-002`, `FR-003`, `NFR-007`

## Context
Hotelium imports real property data from Apaleo while keeping all game operations local and offline-playable. Developers, CI tests, and players without live credentials must run the complete game loop without depending on Apaleo servers. Foundation §5.3 sketched a combined `IHotelProvider` interface mixing external reads with local reservation writes.

## Considered Alternatives
1. **Direct Apaleo SDK calls inside Domain/Application** — rejected; violates `NFR-007`, prevents offline/demo play, couples saves to vendor schemas.
2. **Mixed read/write `IHotelProvider` (Foundation §5.3 draft)** — creates risk of accidentally invoking Apaleo write endpoints; conflates external seeding with local gameplay operations.
3. **Read-only `IHotelDataProvider` port in `Hotelium.Application.Abstractions`** implemented by both `ApaleoHotelDataProvider` and `LocalDemoHotelDataProvider`.

## Decision
Define a **read-only `IHotelDataProvider`** interface returning provider-agnostic `PropertySnapshot` objects via `ProviderResult<T>`, isolating all vendor DTOs inside `Hotelium.Infrastructure.Apaleo` and separating external import completely from local fictional operations (`ADR-015`).

## Consequences
- **Positive:** Domain and Simulation stay 100% vendor-independent; adding future providers (e.g., another PMS or community presets) requires only a new adapter; offline demo mode exercises identical mapping/game-init paths.
- **Negative:** Slight upfront mapping boilerplate (`ApaleoToSnapshotMapper`) between Contract A DTOs and Contract B `PropertySnapshot`.
