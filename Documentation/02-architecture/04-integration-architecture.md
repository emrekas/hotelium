# Integration Architecture — Hotelium

**Document type:** External integration & provider abstraction design  
**Status:** Proposed (Apaleo endpoint contracts verified against `docs/api/`; items outside `docs/api/` marked **Pending verification**)  
**Version:** 0.1  
**Last updated:** 2026-12-24  
**Authoritative for:** `IHotelDataProvider`, `ApaleoHotelDataProvider`, `LocalDemoHotelDataProvider`, mapping layer, snapshot caching, credentials handling, and read-only safety guards.  
**Related:** [01-apaleo-api-analysis.md](../01-discovery/01-apaleo-api-analysis.md) · [02-api-capability-matrix.md](../01-discovery/02-api-capability-matrix.md) · [05-risk-assessment.md](../01-discovery/05-risk-assessment.md) · [ADR-005](./07-technical-decisions/ADR-005-provider-abstraction.md) · [ADR-015](./07-technical-decisions/ADR-015-read-only-apaleo-provider-boundary.md)

---

## 1. Three-Contract Boundary

Per `Foundation §5.5` and `Lifecycle §3.3`:

| Contract | Location | Contents | Rule |
|---|---|---|---|
| **Contract A — External Apaleo Contract** | `Hotelium.Infrastructure.Apaleo` (internal DTOs matching `docs/api/`) | Minimal C# DTOs for verified read-only Apaleo JSON payloads (`PropertyItemModel`, `PropertyModel`, `UnitGroupItemModel`, `UnitItemModel`, `RatePlanItemModel`, `RateItemModel`, `TimeSliceDefinitionModel`, etc.). | `internal` visibility only; never exposed outside `Hotelium.Infrastructure.Apaleo`. |
| **Contract B — Internal Game Contract** | `Hotelium.Application.Abstractions` & `Hotelium.Domain` | `IHotelDataProvider`, `PropertySnapshot`, `Hotel`, `RoomType`, `Unit`, `Money`. | Zero Apaleo terminology or HTTP types. |
| **Contract C — Local PMS Subset** | `Hotelium.Domain` + `Hotelium.Simulation` (in-process) | Reservations, availability, folios, housekeeping, maintenance, ledger, night audit. | In-process only for vertical slice (`ADR-006`). No local HTTP server required. |

> **Architectural refinement vs. Foundation §5.3:** Foundation illustrated a mixed `IHotelProvider` containing both property reads and `CreateReservationAsync`/`CancelReservationAsync`. Hotelium **intentionally splits** read-only external seeding (`IHotelDataProvider`) from local fictional operations (`Hotelium.Domain`/`Simulation`), making outbound reservation or payment writes **structurally impossible** (`FR-003`, `ADR-015`).

---

## 2. `IHotelDataProvider` Interface (Read-Only Import)

Defined in `Hotelium.Application.Abstractions`:

```csharp
public interface IHotelDataProvider
{
    string ProviderName { get; } // "Apaleo" or "LocalDemo"

    Task<ProviderResult<ProviderConnectionStatus>> TestConnectionAsync(
        CancellationToken cancellationToken = default);

    Task<ProviderResult<IReadOnlyList<PropertySummaryDto>>> BrowsePropertiesAsync(
        PropertyBrowserFilter filter,
        CancellationToken cancellationToken = default);

    Task<ProviderResult<PropertySnapshot>> GetPropertySnapshotAsync(
        string externalPropertyId,
        PropertyImportOptions options,
        CancellationToken cancellationToken = default);
}

public sealed class PropertyBrowserFilter
{
    public bool IncludeTestProperties { get; set; } = true;
    public bool IncludeArchived { get; set; } = false;
    public string? CountryCode { get; set; }
    public string? PreferredLanguage { get; set; } = "en";
}

public sealed class PropertyImportOptions
{
    public string PreferredLanguage { get; set; } = "en";
    public bool IncludeOptionalServices { get; set; } = false;
    public bool IncludeTimeSliceDefinitions { get; set; } = true;
    public bool IncludeScheduledMaintenances { get; set; } = false;
    public int RateSampleWindowDays { get; set; } = 14;
}

public enum ProviderErrorKind
{
    None,
    InvalidConfiguration,
    Unauthorized,          // HTTP 401
    Forbidden,             // HTTP 403 (missing scope / permission)
    NotFound,              // HTTP 404
    ValidationError,       // HTTP 422
    RateLimited,           // HTTP 429
    TransientServerError,  // HTTP 500 / 503
    NetworkUnavailable,    // DNS / timeout / offline
    UnexpectedPayload
}

public sealed class ProviderResult<T>
{
    public bool IsSuccess { get; }
    public T? Value { get; }
    public ProviderErrorKind ErrorKind { get; }
    public int? HttpStatusCode { get; }
    public string? Message { get; }
    public bool IsRetryable { get; }
}
```

### `PropertySnapshot` (Provider-Agnostic Seed Model)

Produced by `IHotelDataProvider.GetPropertySnapshotAsync(...)` and stored offline by `IPropertySnapshotCache`:

- `int SnapshotSchemaVersion` (`1`)
- `string ProviderName`, `string ExternalPropertyId`, `string ExternalCode`
- `DateTimeOffset ImportedAtUtc`
- `string Name`, `string Description`, `bool IsTestProperty`
- `AddressInfo Location` (`AddressLine1`, `AddressLine2?`, `PostalCode`, `City`, `RegionCode?`, `CountryCode`)
- `string TimeZone` (IANA), `string CurrencyCode` (ISO 4217)
- `GameTime CheckInTime`, `GameTime CheckOutTime` (imported `OverNight` slice or `15:00` / `11:00` fallback)
- `IReadOnlyList<RoomTypeSnapshot> RoomTypes` (`ExternalId`, `Code`, `Name`, `Description`, `MaxPersons`, `Rank?`, `MemberCount`, `SuggestedArchetype`, `BasePriceAmount?`, `BasePriceSourceNote`, `AttributeTags[]`)
- `IReadOnlyList<UnitSnapshot> Units` (`ExternalId`, `UnitNumber`, `ExternalRoomTypeId?`, `MaxPersons`, `AttributeTags[]`, `InitialCondition`, `InitialMaintenance`, `FloorHint?`)
- `IReadOnlyList<string> Warnings` (e.g., `"Rate plan missing initialized prices; archetype fallback applied"`, `"3 unassigned units skipped"`)

> **Zero PII & zero legal/banking data:** `PropertySnapshot` contains no `companyName`, `managingDirectors`, `commercialRegisterEntry`, `taxId`, `bankAccount`, `paymentTerms`, guest names, emails, or payment accounts (`FR-006`, `NFR-005`, `R-06`).

---

## 3. `ApaleoHotelDataProvider`

Lives in `Hotelium.Infrastructure.Apaleo`. Strictly read-only!

### 3.1 Verified Read-Only `operationId`s Used

From [02-api-capability-matrix.md](../01-discovery/02-api-capability-matrix.md):

| Step | Apaleo `operationId` | Method & Path | Purpose | Required in MVP |
|---|---|---|---|---|
| 1 | `AccountAccountsCurrentGet` | `GET /account/v1/accounts/current` | Default language / connection check | Optional (useful for `TestConnectionAsync`) |
| 2 | `InventoryPropertiesGet` | `GET /inventory/v1/properties` | Property browser list (`includeArchived=false`) | **Yes** |
| 3 | `InventoryPropertiesByIdGet` | `GET /inventory/v1/properties/{id}` | Full localized details (`languages=all` or preferred) | **Yes** |
| 4 | `SettingsPropertiesByPropertyIdTime-slice-definitionsGet` | `GET /settings/v1/properties/{propertyId}/time-slice-definitions` | `OverNight` check-in/out hours | Optional (fallback `15:00`/`11:00`) |
| 5 | `InventoryUnit-groupsGet` | `GET /inventory/v1/unit-groups` | Room types (`unitGroupTypes=BedRoom`) | **Yes** |
| 6 | `InventoryUnitsGet` | `GET /inventory/v1/units` | Physical units (`status=Active`, `expand=unitGroup`) | **Yes** |
| 7 | `RateplanRate-plansGet` | `GET /rateplan/v1/rate-plans` | Select public non-archived `OverNight` rate plan per unit group (`isDerived=false` preferred) | **Yes** |
| 8 | `RateplanRate-plansByIdRatesGet` | `GET /rateplan/v1/rate-plans/{id}/rates` | Sample base nightly rate over `RateSampleWindowDays` | **Yes** (with fallback) |
| 9 | `InventoryUnit-attributesGet` | `GET /inventory/v1/unit-attributes` | Room tag descriptions | Optional |
| 10 | `RateplanServicesGet` | `GET /rateplan/v1/services` | Optional amenity/facility hints | Optional |
| 11 | `SettingsCity-taxGet` | `GET /settings/v1/city-tax` | Optional future tax metadata | Post-MVP |
| 12 | `OperationsMaintenancesGet` | `GET /operations/v1/maintenances` | Optional initial maintenance snapshot | Optional |

**Explicitly excluded in MVP:** All `POST`/`PUT`/`PATCH`/`DELETE` operations, all `finance/*` transactional endpoints, `BookingReservationsGet`/`ByIdGet` (contains guest PII — `R-06`), `webhook/*`, `integration/*`, `logs/*`.

### 3.2 Authentication (OAuth 2.0 Client Credentials)

- **MVP / Dev flow (`Proposed`):** OAuth 2.0 `client_credentials` grant exchanging `client_id` + `client_secret` for a bearer token held in memory only (`ITokenProvider`), refreshed proactively before expiry and retried once on HTTP `401`.
- **Scopes requested (least privilege, read-only only):**
  - Core: `unitgroups.read units.read rateplans.read rates.read`
  - Optional (only if enabled in options): `settings.read unitattributes.read services.read maintenances.read`
  - Never request `.manage`, `.create`, `.delete`, `admin`, `reservations.*`, `folios.*`, `payments.*`, `authorizations.*`, `payment-accounts.*`.
- **Items explicitly Pending verification (not in `docs/api/`):**
  - **Base API URL(s)** (sandbox vs. production) — **Pending verification** (`R-07`).
  - **OAuth 2.0 token URL (`tokenUrl`) and authorization URL (`authorizationUrl`)** — **Pending verification** (`R-07`).
  - **Access token TTL / refresh semantics** — **Pending verification**.
  - **Public player distribution auth flow (Authorization Code + PKCE vs. auth broker, `R-05`)** — **Pending verification** before Steam release.
  - **Rate-limit quotas, burst limits, and `429` / `Retry-After` headers** — **Pending verification** (`R-01`).

### 3.3 Read-Only HTTP Pipeline & Resilience

```text
ApaleoHotelDataProvider
  └── HttpClient
        ├── ReadOnlyGuardHandler        (rejects any method != GET && != HEAD locally!)
        ├── BearerTokenHandler          (attaches Authorization header; 1x refresh retry on 401)
        ├── RetryBackoffHandler         (bounded exponential backoff + jitter on 429/500/503)
        └── HttpMessageHandler          (SocketsHttpHandler/HttpClientHandler; mockable in tests)
```

- **Pagination:** All list calls pass `pageSize=500` and loop `pageNumber = 1, 2, ...` until:
  - HTTP **`204 No Content`** is returned (verified Apaleo empty-page behavior!), OR
  - accumulated items `>= count`, OR
  - returned page contains 0 items.
- **Error handling (`docs/api/errors.md`):**
  - `204`: empty list / end of paging.
  - `400` / `415`: fail immediately (`InvalidConfiguration` / bug).
  - `401`: refresh token once; if still `401`, return `ProviderErrorKind.Unauthorized`.
  - `403`: return `Forbidden` naming missing scope/permission; **if optional call (e.g. time slices / services / maintenances), log warning and fall back cleanly instead of failing property import!**
  - `404`: return `NotFound`.
  - `422`: parse `MessageItemCollection.messages[]` into `ValidationError`.
  - `429` / `500` / `503`: up to `3` attempts with injectable `IDelayProvider` (honors `Retry-After` header if present; zero real `Task.Delay` needed in unit tests!).
  - Timeout / DNS failure: return `NetworkUnavailable` so Application layer offers cached offline snapshot.

---

## 4. `LocalDemoHotelDataProvider`

Lives in `Hotelium.Infrastructure.Apaleo` (or sibling namespace `Hotelium.Infrastructure.Apaleo.LocalDemo`) and implements the exact same `IHotelDataProvider` interface (`FR-004`, offline/dev/tests):

- Embedded deterministic JSON demo properties (zero network, zero credentials):
  - **Hotel Isarblick Munich** (`DEMO-MUC`, `EUR`, `Europe/Berlin`, 14 rooms across Single, Double, Family, Deluxe, Suite; check-in `15:00`, check-out `11:00`).
  - **Harborview Inn Bristol** (`DEMO-BRS`, `GBP`, `Europe/London`, 10 rooms — lets tests verify non-EUR currency handling).
- Returns exact `PropertySnapshot` objects matching the Apaleo mapping contract, ensuring offline vertical-slice development and CI tests never require live API credentials.

---

## 5. Mapping Layer (`ApaleoToSnapshotMapper`)

Translates internal Apaleo DTOs → `PropertySnapshot` with deterministic gap handling (`R-02`, `R-03`, `R-08`):

1. **Localization resolver:** On `ById` maps (`map<string,string>`), resolve in order: `options.PreferredLanguage` → account `defaultLanguage` → `"en"` → first available non-empty key → `""`.
2. **Inventory filtering (`R-08`):** Keep `UnitGroup.type == BedRoom` (ignore `MeetingRoom`/`EventSpace`/`ParkingLot` for rentable blueprints); keep `Unit.isArchived == false`; skip units with null `unitGroup` and record a `Warning`.
3. **Archetype classification:** Heuristic mapping of `UnitGroup` (`maxPersons`, `rank`, lowercase name keywords) → `StandardSingle` / `StandardDouble` / `Family` / `Deluxe` / `Suite` (so GDD §12.2 min tile sizes and fallback prices attach deterministically).
4. **BasePrice selection (`R-03`):** Prefer public, non-archived, `OverNight`, non-derived (`isDerived == false`) rate plan for the unit group; take median non-null `RateItemModel.price.amount` over sample window. If only derived plans exist, apply `Absolute`/`Percent` `pricingRule` if base rate is available; if uninitialized/empty (`204`), leave `BasePriceAmount = null` (Application falls back to `BalanceConfig` archetype base price and logs warning).
5. **Initial room state:** `Unit.status.condition` maps directly to `UnitCondition` (`Clean`, `CleanToBeInspected`, `Dirty`); `Unit.status.maintenance?.type` maps to `MaintenanceState` (`OutOfService`, `OutOfOrder`, `OutOfInventory`, else `None`).
6. **Floor hint (optional):** Best-effort parse leading digit(s) of `Unit.name` (e.g., `"204"` → `2`) for informational display; single-floor grid ignores floor in vertical slice.
7. **PII / legal exclusion:** Mapper physically never copies legal, tax, bank, or director properties.

---

## 6. Offline Snapshot Caching (`IPropertySnapshotCache`)

- Implemented by `FilePropertySnapshotCache` in `Hotelium.Infrastructure.Persistence`.
- File path: `<CacheRoot>/Properties/<providerName>_<sanitizedExternalId>.json` (atomic write via temp + rename).
- Contains `PropertySnapshot` + SHA-256 checksum + `schemaVersion`.
- **Offline fallback rule (`ADR-013`, `FR-004`, `NFR-004`):**
  - Opening an already-imported property reads **directly from cache** (zero network call required).
  - Re-syncing/re-importing from Apaleo updates the cache only after successful validation; any HTTP error leaves the prior cached snapshot untouched (`FR-005`).

---

## 7. Credential Configuration (`ICredentialProvider`)

Strictly forbidden to commit secrets to Git or embed them in save files (`NFR-005`, `R-05`). Resolution order:

1. **Environment variables** (highest priority; ideal for CI and dev):
   - `HOTELIUM_APALEO_CLIENT_ID`
   - `HOTELIUM_APALEO_CLIENT_SECRET`
   - `HOTELIUM_APALEO_BASE_URL` *(optional override while Pending verification)*
   - `HOTELIUM_APALEO_TOKEN_URL` *(optional override while Pending verification)*
2. **Gitignored local JSON file** (dev convenience; listed in `.gitignore`):
   - `apaleo.local.json` in repo root (or `<UserDataRoot>/apaleo.local.json`):
     ```json
     {
       "clientId": "",
       "clientSecret": "",
       "baseUrl": "https://PENDING_VERIFICATION",
       "tokenUrl": "https://PENDING_VERIFICATION"
     }
     ```
3. **In-memory session prompt** (UI login dialog; never written into game saves or repo).

> **Commercial release note (`R-05`):** A Windows desktop binary must **not** ship a developer `client_secret` baked into Unity assets or DLLs. Before public Steam distribution, switch player-facing auth to **Authorization Code + PKCE** or a thin token-exchange broker (dependent on Apaleo OAuth verification in `WP-09`).
