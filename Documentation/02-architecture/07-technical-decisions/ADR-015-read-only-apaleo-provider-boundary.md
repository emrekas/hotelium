# ADR-015 — Read-Only Apaleo Provider Boundary & Safety Guards

- **Status:** Proposed
- **Date:** 2026-12-24
- **Related:** [04-integration-architecture.md](../04-integration-architecture.md), [02-api-capability-matrix.md](../../01-discovery/02-api-capability-matrix.md), [05-risk-assessment.md](../../01-discovery/05-risk-assessment.md), `FR-001`, `FR-003`, `NFR-005`

## Context
Hotelium's foundational rule is **real property data, fictional operations**: never create real bookings, modify Apaleo state, handle real payments, or import guest PII (`primaryGuest`, `booker`, `paymentAccount`) or legal/bank fields (`companyName`, `taxId`, `commercialRegisterEntry`, `bankAccount`). Relying purely on developer discipline risks accidental calls or PII leakage.

## Considered Alternatives
1. **Use generated full Apaleo OpenAPI client directly** — exposes 303 operations including ~180 writes and PII endpoints; huge compile/dependency surface and accidental-write risk.
2. **Hand-written minimal read-only DTOs + `ReadOnlyGuardHandler` rejecting non-`GET`/`HEAD` requests + minimal read-only OAuth scopes + explicit field allow-list mapper.**

## Decision
Implement **Option 2** inside `Hotelium.Infrastructure.Apaleo`:
- Only verified read-only `GET` endpoints from `02-api-capability-matrix.md` are implemented.
- An `HttpMessageHandler` (`ReadOnlyGuardHandler`) intercepts and throws locally on any method other than `GET`/`HEAD` (except token endpoint `POST` inside the dedicated `ITokenProvider` HTTP client).
- OAuth requests ask strictly for minimal `.read` scopes (`unitgroups.read units.read rateplans.read rates.read` + optional `settings.read`/`unitattributes.read`/`services.read`/`maintenances.read`) — never `.manage`/`.create`/`.delete`/`admin`/`reservations.read`.
- Credentials resolve strictly from environment variables (`HOTELIUM_APALEO_CLIENT_ID`, `HOTELIUM_APALEO_CLIENT_SECRET`), gitignored `apaleo.local.json`, or in-memory session prompt — never committed or saved into game saves.

## Consequences
- **Positive:** Defense-in-depth against unintended writes, PII ingestion, and credential leakage; tiny, readable HTTP adapter with fast mocked unit tests.
- **Negative:** Adding a newly desired Apaleo read endpoint requires writing a small DTO class (acceptable because MVP needs only ~8–12 GET operations).
