# Data Source Analysis — Hotelium

**Document type:** Discovery — Data Ownership, Caching & Licensing  
**Status:** Proposed (live Apaleo sandbox verified 2026-12-24; commercial legal review pending)  
**Last updated:** 2026-12-24  
**Related:** [01-apaleo-api-analysis.md](./01-apaleo-api-analysis.md) · [02-api-capability-matrix.md](./02-api-capability-matrix.md) · [04-technical-feasibility.md](./04-technical-feasibility.md) · [05-risk-assessment.md](./05-risk-assessment.md) · [ADR-015](../02-architecture/07-technical-decisions/ADR-015-read-only-apaleo-provider-boundary.md)

---

## 1. Data Ownership Boundary ("Real Property Info, Fictional Operations")

| Domain | Authoritative Source | Persistence |
|---|---|---|
| Property baseline (name, address, timezone, currency, check-in/out times) | Apaleo (`GET` read-only) or `LocalDemoHotelDataProvider` | `PropertySnapshot` JSON cache (schema v1) |
| Room types (`BedRoom` unit groups) & physical rooms (active units, attributes, initial condition) | Apaleo (`GET` read-only) or `LocalDemoHotelDataProvider` | `PropertySnapshot` JSON cache + game save |
| Baseline nightly rates | Apaleo `rate-plans/{id}/rates` median when initialized; archetype fallback when empty | `PropertySnapshot` (`BasePriceAmount` nullable) |
| Gameplay state (reservations, guests, housekeeping, maintenance ticks, finances, ledger, loans, reviews) | Local simulation (`Hotelium.Simulation`) | Versioned atomic JSON game saves |
| Legal/financial/banking entity fields (`companyName`, `managingDirectors`, `commercialRegisterEntry`, `taxId`, `bankAccount`, `iban`, `bic`, `paymentTerms`) | **Stripped / never materialized** | Never cached or saved |
| Guest / booker / payment PII (`primaryGuest`, `additionalGuests`, `booker`, `paymentAccount`, `registeredCard`) | **Never fetched** (`reservations.read` omitted) | Never cached or saved |

---

## 2. Live Sandbox Verification (2026-12-24)

Verified via `[Explicit] [Category("LiveApaleo")]` test (`tests/Hotelium.Tests.Apaleo/LiveApaleoTests.cs`) against an authorized Apaleo sandbox account using credentials loaded from gitignored `apaleo.local.json`:

- **Properties discovered:** `6` total (`0` Live, `6` Test), countries `[AT, DE, FR, GB]`, currencies `[EUR, GBP]`.
- **First property snapshot import:** `Country=DE`, `Currency=EUR`, `TimeZone=Europe/Berlin`, `IsTest=True`, `CheckIn=17:00` (`1020`), `CheckOut=10:00` (`600`), `RoomTypes=4`, `Units=102`, `FloorHints=102/102`, `UnitsWithAttrs=0/102`, `DirtyUnits=35`, `MaintenanceUnits=0`, `Warnings=7` (unassigned units skipped, non-`BedRoom` units skipped, 3 uninitialized-price warnings, 1 no-public-`OverNight`-rate-plan warning, 1 optional-services-observed note).
- **Rate population gap confirmed live:** Across all `6/6` sandbox properties, `GET /rateplan/v1/rate-plans/{id}/rates` returned `200 OK` with `15` items per rate plan containing **only `{from, to}` keys** (no `price` object) for the 14-day import window. `RatesPopulated=0/4` on the first property and `0/6` properties overall had initialized prices, confirming `R-03`: local archetype pricing fallback is mandatory for sandbox properties.
- **Data hygiene check:** Recursive JSON key scan of the cached `PropertySnapshot` confirmed `0` matches for forbidden legal, banking, or PII keys.
- **Offline reload check:** Saved via `FilePropertySnapshotCache` to a temp directory and reloaded offline with a fresh cache instance; schema version, location, currency, check-in/out minutes, room type count, unit count, warning count, and rate-presence flags matched identically.

---

## 3. Caching & Offline Rules

1. **Immediate snapshot persistence:** Imported snapshots are written atomically to local cache (`FilePropertySnapshotCache`, `snapshotSchemaVersion = 1`) before starting gameplay (`FR-004`).
2. **Offline-first runtime:** After import, gameplay and save loading require zero network connectivity. `LocalDemoHotelDataProvider` (`DEMO-MUC`, `DEMO-BRS`) provides built-in offline presets with initialized EUR/GBP pricing.
3. **Zero secrets in cache/saves:** `clientId`, `clientSecret`, bearer tokens, and raw auth headers remain strictly in memory / environment or gitignored `apaleo.local.json` (`NFR-005`).

---

## 4. Open Commercial & Legal Items

- **Apaleo API ToU / Store T&C (`R-04`):** Apaleo contracts target B2B entities (German BGB §14) and offer no uptime SLA on free developer API access. Listing publicly in the Apaleo Store requires a separate agreement. Legal review is required before displaying third-party live hotel names/addresses in a commercial Steam release.
- **PII declaration:** App registration in Apaleo locks guest PII access mode permanently (`Omit all` aligns with Hotelium's zero-PII contract).
- **Tenant consent:** Commercial builds using live data should limit import to user-authorized accounts or bundled fictional/licensed presets.
