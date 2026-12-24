# Technical Feasibility — Apaleo & Unity Integration

**Document type:** Discovery — Integration & Runtime Feasibility  
**Status:** Proposed (live Apaleo sandbox endpoints & auth verified 2026-12-24; Steam auth strategy open)  
**Last updated:** 2026-12-24  
**Related:** [01-apaleo-api-analysis.md](./01-apaleo-api-analysis.md) · [03-data-source-analysis.md](./03-data-source-analysis.md) · [05-risk-assessment.md](./05-risk-assessment.md) · [ADR-014](../02-architecture/07-technical-decisions/ADR-014-shared-library-layout-and-unity-consumption.md) · [ADR-015](../02-architecture/07-technical-decisions/ADR-015-read-only-apaleo-provider-boundary.md)

---

## 1. Runtime & Adapter Compatibility

- **Shared library target:** `Hotelium.Infrastructure.Apaleo` compiles cleanly as `netstandard2.1` / C# 9.0 with `Newtonsoft.Json` only — zero Unity dependencies and direct compatibility with Unity 6000.7.1f1 (`ADR-014`, `ADR-016`).
- **Structural read-only guard:** `ReadOnlyGuardHandler` wraps the API `HttpClient` and throws on any non-`GET` request. OAuth token `POST` calls execute on a separate dedicated `HttpClient`.
- **Credential isolation:** `EnvironmentAndFileCredentialProvider` resolves `session -> env vars -> gitignored apaleo.local.json -> null`. No credentials are embedded in binaries or committed to Git.

---

## 2. Live Verification Results (2026-12-24)

### 2.1 Verified Endpoints & OAuth2 Finding

- **API base URL (now default in `ApaleoOptions`):** `https://api.apaleo.com`
- **OAuth2 token URL (now default in `ApaleoOptions`):** `https://identity.apaleo.com/connect/token`
- **Real mismatch found & fixed:** Sending an explicit `scope` string (`unitgroups.read units.read rateplans.read rates.read`) on `grant_type=client_credentials` caused Apaleo Identity Connect to return **`HTTP 400 invalid_scope`** (fine-grained / pre-configured Apaleo clients reject explicit API scopes on token exchange).
  - **Fix applied:** Added `ApaleoOptions.SendExplicitScopes` defaulting to `false` so `OAuthClientCredentialsTokenProvider` omits `scope` unless explicitly enabled. Form-body `client_id`/`client_secret` returned **`HTTP 200`** and issued a working bearer token.
  - **Note for future hardening:** Apaleo's public docs recommend HTTP Basic auth (`Authorization: Basic ...`) on `/connect/token`; form-body credentials worked against the sandbox, but Basic auth support should be kept in mind during auth-broker implementation.

### 2.2 Live Endpoint Status & Deserialization

All endpoints succeeded with **zero JSON deserialization mismatches** and **GET-only** traffic:

| Method & Path | Observed Status | Notes |
|---|---|---|
| `POST /connect/token` | `200` | Succeeds when `scope` omitted; no rate-limit headers returned |
| `GET /account/v1/accounts/current` | `200` | Populates `DefaultLanguage` (`en`) |
| `GET /inventory/v1/properties` | `200` | Paginated (`pageSize=500`); returned 6 test properties |
| `GET /inventory/v1/properties/{id}` | `200` | Localized maps parsed cleanly; legal/bank fields omitted |
| `GET /inventory/v1/unit-groups` | `200` | Filtered to `BedRoom` |
| `GET /inventory/v1/units` | `200` | Active units + `expand=unitGroup`; floor hints inferred (`102/102`) |
| `GET /inventory/v1/unit-attributes` | `200` | Accessible when `IncludeUnitAttributes = true` |
| `GET /rateplan/v1/rate-plans` | `200` | `OverNight` + `BedRoom` filter parsed cleanly |
| `GET /rateplan/v1/rate-plans/{id}/rates` | `200` | Returned 15 items with `{from, to}` only (uninitialized prices in sandbox) |
| `GET /settings/v1/properties/{id}/time-slice-definitions` | `200` | Optional endpoint accessible; supplied `17:00` / `10:00` |
| `GET /rateplan/v1/services` | `200` | Optional endpoint accessible; count warning recorded |
| `GET /operations/v1/maintenances` | `204` | Clean empty-window handling verified live |

### 2.3 Observed Rate-Limit Headers

Every `/api` response included:
- `X-Rate-Limit-Limit: 1m`
- `X-Rate-Limit-Remaining: 599` (decremented per call to `539` during the 6-property sweep)
- `X-Rate-Limit-Reset: <ISO-8601 UTC timestamp>`

Live throttling (`429 Too Many Requests` / `Retry-After`) was **not** triggered against the sandbox (remaining stayed > 530/600 per minute); `RetryBackoffHandler` handling for `429`/`500`/`503` and `Retry-After` remains covered by mocked unit tests. Note per public Apaleo developer docs that trial/dev limits differ from production and apply per Client ID + Account Code.

---

## 3. Open Items for Commercial / Steam Builds

1. **Public desktop OAuth strategy (`R-05`):** Steam desktop executables cannot safely embed a `client_secret`. Before enabling player-facing Apaleo login in shipped builds, choose between:
   - **Authorization Code + PKCE (RFC 7636)** with a public client and localhost loopback redirect (if approved for Apaleo user-delegated apps), or
   - **Thin stateless auth broker** holding the confidential `client_secret` server-side for token exchange/refresh.
   Developer/sandbox testing continues using env vars or gitignored `apaleo.local.json`.
2. **Rate-limit quota variance (`R-01`):** Confirm exact burst/per-resource limits and `Retry-After` formatting across trial vs. production tenants; consider lazy/on-demand import if large portfolios are supported.
3. **Uninitialized rates fallback (`R-03`):** Ensure gameplay/import UX clearly communicates when an Apaleo property uses archetype fallback base prices because rates are uninitialized.
4. **Commercial ToS & licensing (`R-04`):** Complete legal review before bundling or encouraging live import of non-owned hotel data (see [03-data-source-analysis.md](./03-data-source-analysis.md)).
