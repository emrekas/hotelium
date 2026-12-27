# Integration & Data Architecture

Links: [Discovery & Risks](../01-discovery/01-apaleo-feasibility-and-risks.md) · [Requirements](../00-project-management/04-scope-and-requirements.md) · [System & Application](./01-system-and-application.md) · [ADRs](./05-decisions.md) · API: [docs/api/index.md](../../docs/api/index.md) (`tools/spec search|op|schema|uses|needs|path`; never open `./specs/`)

## Three-Contract Boundary & Safety (`ADR-005`, `ADR-015`)

- **A — External:** `internal` Apaleo DTOs inside `Hotelium.Infrastructure.Apaleo` matching `docs/api/`. Never leak outward.
- **B — Internal:** `IHotelDataProvider` + `PropertySnapshot` (`Hotelium.Application.Abstractions`) mapped to Domain. Adapters: `ApaleoHotelDataProvider`, offline `LocalDemoHotelDataProvider` (`DEMO-MUC` EUR, `DEMO-BRS` GBP).
- **C — Local PMS:** In-process `Domain` + `Simulation` owning reservations, folios, housekeeping, maintenance, ledger, night audit (`ADR-006`).
- **HTTP pipeline:** `ReadOnlyGuardHandler` (blocks != `GET`/`HEAD` locally; token `POST` isolated in `OAuthClientCredentialsTokenProvider`) -> bearer token (1× refresh on `401`) -> `RetryBackoffHandler` (bounded backoff + jitter via `IDelayProvider`).
- **Credentials (`ICredentialProvider`):** (1) env `HOTELIUM_APALEO_CLIENT_ID`, `HOTELIUM_APALEO_CLIENT_SECRET`, opt `HOTELIUM_APALEO_BASE_URL`/`TOKEN_URL` -> (2) gitignored `apaleo.local.json` -> (3) in-memory prompt. Never committed/saved (`NFR-005`). Public Steam release requires PKCE or token broker (no baked `client_secret`).
- **Scopes (`SendExplicitScopes = false`):** OAuth token requests omit explicit `scope` params by default; least-privilege `.read` permissions live on the Apaleo app registration (core: `unitgroups.read`, `units.read`, `rateplans.read`, `rates.read`; opt: `settings.read`, `unitattributes.read`, `services.read`, `maintenances.read`; never `.manage`/`.create`/`.delete`/`admin`/`reservations.*`/`folios.*`/`payments.*`/`authorizations.*`/`payment-accounts.*`).

## Verified Read-Only Apaleo Operations

| `operationId` | Path | Purpose | MVP |
|---|---|---|---|
| `AccountAccountsCurrentGet` | `GET /account/v1/accounts/current` | Default language / test conn | Opt |
| `InventoryPropertiesGet` | `GET /inventory/v1/properties` | Property list (`includeArchived=false`) | **Yes** |
| `InventoryPropertiesByIdGet` | `GET /inventory/v1/properties/{id}` | Localized details (`languages=all`) | **Yes** |
| `SettingsPropertiesByPropertyIdTime-slice-definitionsGet` | `GET /settings/v1/properties/{propertyId}/time-slice-definitions` | `OverNight` check-in/out (fb `15:00`/`11:00`) | Opt |
| `InventoryUnit-groupsGet` | `GET /inventory/v1/unit-groups` | Room types (`unitGroupTypes=BedRoom`) | **Yes** |
| `InventoryUnitsGet` | `GET /inventory/v1/units` | Units (`status=Active`, `expand=unitGroup`) | **Yes** |
| `RateplanRate-plansGet` | `GET /rateplan/v1/rate-plans` | Public `OverNight` non-archived plan | **Yes** |
| `RateplanRate-plansByIdRatesGet` | `GET /rateplan/v1/rate-plans/{id}/rates` | Nightly rates (`RateSampleWindowDays`) | **Yes** |
| `InventoryUnit-attributesGet` | `GET /inventory/v1/unit-attributes` | Room tags | Opt |
| `RateplanServicesGet` | `GET /rateplan/v1/services` | Amenity/facility hints | Opt |
| `SettingsCity-taxGet` | `GET /settings/v1/city-tax` | City tax metadata | Post-MVP |
| `OperationsMaintenancesGet` | `GET /operations/v1/maintenances` | Initial maintenance | Opt |

Verified future-only reads: `SettingsPropertiesByIdGet`, `SettingsMarket-segmentsGet`, `Availability*Get`, `BookingOffers*Get`, `ReportsReportsProperty-performanceGet`.
**Pending verification** (outside `docs/api/`): base URLs, `tokenUrl`/`authorizationUrl`, grant types/PKCE, token TTL, `429`/`Retry-After` quotas — see [01-apaleo-feasibility-and-risks.md](../01-discovery/01-apaleo-feasibility-and-risks.md).

## Pagination, 3 API Gotchas & Error Matrix

Paging: `pageSize=500`, `pageNumber=1,2,...`; stop on `204`, `accumulated >= count`, or empty page.
1. **`204 No Content` empty page:** Empty lists/past-end pages return `204` (no body), not `200 []` — treat as empty / stop paging.
2. **Scalar vs `map<string,string>` localization:** List endpoints return scalar `name`/`description` (except `RateplanServicesGet` maps); `ById` endpoints return `map<string,string>` with `languages`.
3. **Corporate caveat (`rateplans.read-corporate`):** `RateplanRate-plansGet`, `ByIdGet`, and `ByIdRatesGet` additionally require `rateplans.read-corporate` to include corporate rate plans/rates.

| HTTP | Handling |
|---|---|
| `204` | Empty collection / end of paging |
| `400` / `415` | Fail fast (`InvalidConfiguration`), no retry |
| `401` | Refresh token once; else `Unauthorized` |
| `403` | Optional calls warn & fall back; core calls return `Forbidden` |
| `404` / `422` | `NotFound` / `ValidationError` (`MessageItemCollection.messages[]`), no retry |
| `429` / `500` / `503` | 3 retries backoff + `Retry-After` (`IDelayProvider`); fallback to cache |
| `499` / timeout / DNS | `NetworkUnavailable`; offer cached offline snapshot |

## DTO -> Domain Mapping & `Not used` Boundaries

`ApaleoToSnapshotMapper`:
- **`Property`/`Hotel`:** Lang fallback: `PreferredLanguage` -> account `defaultLanguage` -> `"en"` -> first non-empty -> `""`. Times from active `OverNight` slice else `15:00`/`11:00`. Gaps generated locally: geo coords, facilities (hints from services/non-`BedRoom` groups), stars/rep.
- **`RoomType`:** Filter `BedRoom`; `MaxOccupancy` fb `1`/member max; heuristic archetype from `maxPersons`/`rank`/keywords; bed config, aggregated amenities, `BaseQuality` local.
- **`Room`/`Unit`:** Filter `status=Active`; skip null `unitGroup` (warn). `condition` (`Clean`/`CleanToBeInspected`/`Dirty`) -> `100`/`75`/`30`; `maintenance.type` -> initial state; floor hint from leading digits of `Unit.name`.
- **`BasePrice`:** Prefer public, non-archived, `OverNight`, `isDerived==false` plan; median non-null `price.amount` (or `Absolute`/`Percent` `pricingRule` for derived-only); empty/`204` -> `null` + `BalanceConfig` archetype fallback + warn.
- **Excluded legal/PII:** `companyName`, `managingDirectors`, `commercialRegisterEntry`, `taxId`, `bankAccount`, `paymentTerms`, `primaryGuest`, `additionalGuests`, `booker`, `paymentAccount`, `registeredCard`.
- **Explicit `Not used`:** All `POST`/`PUT`/`PATCH`/`DELETE` ops; booking/reservation/block/group writes; `finance/*` transactional reads & writes (folios, payments, invoices, authorizations, payment accounts); housekeeping/condition/night-audit writes; inventory/rate setup writes; webhooks, UI integrations, audit logs; `BookingReservationsGet` excluded in MVP (PII risk).

## Storage, Atomic Saves & Migrations (`ADR-010`, `ADR-016`)

| Data | Location | In Save? |
|---|---|---|
| Property baseline | `Cache/Properties/<provider>_<id>.json` | Immutable block |
| Balance/calendar JSON | `config/{balance,calendar}.json` (-> `Unity/Assets/StreamingAssets/Config/`) | Version hash |
| Active game state | `Saves/{slot_XX,autosave_daily,autosave_monthly}.json` (+ `.bak`) | Full snapshot |
| Creds/PII/legal | Env or gitignored `apaleo.local.json` / Prohibited | **Never** |
| Prefs | `<UserDataRoot>/settings.json` / PlayerPrefs | No |

`<UserDataRoot>` = Unity `Application.persistentDataPath` (temp dir in tests). Cache updates only after valid re-sync (`FR-005`, `ADR-013`).
- **Envelope (`schemaVersion: 1`):** `saveId`, `slotId`, `displayName`, `savedAtUtc`, `gameVersion`, `balanceConfigVersion`, `contentChecksumSha256`, `summary`, `payload`. `Newtonsoft.Json` 13.0.x; SHA-256 over canonical UTF-8 `payload` (`Formatting.None`, `InvariantCulture`); exact `decimal` `Money`; PCG32 `ulong` as strings; zero Unity types.
- **Atomic write (`AtomicFileWriter`):** serialize -> `<target>.tmp` -> `Flush(true)` -> verify length -> `File.Replace(tmp, target, bak, true)` (move on first write) -> purge orphan `.tmp` on startup.
- **Recovery:** `schemaVersion > Current` -> `SAVE_VERSION_TOO_NEW`; migrate (`<target>.v{old}.bak` first) -> verify SHA-256 -> corrupt/missing **never overwrites**; returns `Corrupted(backupAvailable, latestAutosaveSlotId)` -> rehydrate `TileIndex`/BFS + verify `INV-02`.
- **Migrations (`ISaveMigration`):** `JObject Migrate(JObject)` run sequentially by `SaveMigrator` (`V0ToV1SaveMigration`, rejects gaps/loops); missing fields default cleanly.
- **SQLite revisit trigger:** uncompressed `> 5 MB`, latency `> 250 ms`, `> 50k` ledger rows needing SQL, or mid-day streaming.
