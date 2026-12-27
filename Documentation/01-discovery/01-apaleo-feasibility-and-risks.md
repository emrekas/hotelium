# Apaleo Feasibility, Live Verification & Risks

Sandbox verified **2026-12-24** (`[Explicit] [Category("LiveApaleo")]`, `tests/Hotelium.Tests.Apaleo/LiveApaleoTests.cs`, gitignored `apaleo.local.json`). Links: [04-integration-and-data.md](../02-architecture/04-integration-and-data.md) · [05-decisions.md](../02-architecture/05-decisions.md) · [00-active-roadmap.md](../07-research/00-active-roadmap.md).

## Ownership & Runtime
- **Read-only seed:** Property metadata, `BedRoom` unit groups, active units, check-in/out times, and `rates` median (nullable) -> `PropertySnapshot` JSON v1 (`FilePropertySnapshotCache`). All guests, reservations, housekeeping, ledger, loans, and reviews run locally in `Hotelium.Simulation`.
- **Excluded:** Legal/banking fields (`companyName`, `managingDirectors`, `commercialRegisterEntry`, `taxId`, `bankAccount`, `iban`, `bic`, `paymentTerms`) stripped; guest/booker/payment PII never fetched (`reservations.read` omitted; Apaleo declaration `Omit all`).
- **Adapter:** `netstandard2.1`/C# 9.0, `Newtonsoft.Json` only, zero Unity refs (`ADR-014`/`016`). `ReadOnlyGuardHandler` blocks non-`GET` on API client; token `POST` uses dedicated client (`ADR-015`). Creds: `session -> env -> apaleo.local.json -> null`. Offline presets: `LocalDemoHotelDataProvider` (`DEMO-MUC`, `DEMO-BRS`).

## 2026-12-24 Live Sandbox Facts
- **URLs (defaults in `ApaleoOptions`):** API `https://api.apaleo.com` · OAuth `https://identity.apaleo.com/connect/token`.
- **Scope fix:** Explicit `scope` on `client_credentials` returned **`HTTP 400 invalid_scope`**. Fixed via `ApaleoOptions.SendExplicitScopes = false` (omits `scope`). Form-body `client_id`/`client_secret` returned `200`; keep HTTP Basic auth in mind for any broker.
- **Sweep:** `6` properties (`0` Live, `6` Test), `[AT, DE, FR, GB]`, `[EUR, GBP]`. First snapshot: `DE`, `EUR`, `Europe/Berlin`, `IsTest=True`, `CheckIn=17:00` (`1020`), `CheckOut=10:00` (`600`), `RoomTypes=4`, `Units=102`, `FloorHints=102/102`, `UnitsWithAttrs=0/102`, `DirtyUnits=35`, `MaintenanceUnits=0`, `Warnings=7` (unassigned/non-`BedRoom` skipped, 3 uninitialized-price, 1 no-public-`OverNight`-plan, 1 optional-services).
- **Rates gap:** `0/6` properties populated (`0/4` first property); `rates` returned `200` with 15 `{from, to}` items and **no `price`** -> archetype fallback mandatory.
- **Hygiene & offline:** Recursive JSON scan = **`0` forbidden legal/bank/PII keys**. Fresh `FilePropertySnapshotCache` reloaded schema v1, location, currency, times, counts, and rate flags identically.
- **Rate limits:** `X-Rate-Limit-Limit: 1m`, `X-Rate-Limit-Remaining: 599` (to `539` across 6-property sweep; **600/min observed**), `X-Rate-Limit-Reset: <ISO-8601 UTC>`. `429` not hit live; `RetryBackoffHandler` (`429`/`500`/`503`, `Retry-After`) covered by mocks.

| Method & Path | Status | Notes |
|---|---|---|
| `POST /connect/token` | `200` | Dedicated client; omit `scope`; no rate headers |
| `GET /account/v1/accounts/current` | `200` | `DefaultLanguage` (`en`) |
| `GET /inventory/v1/properties` | `200` | `pageSize=500`; 6 test properties |
| `GET /inventory/v1/properties/{id}` | `200` | Localized maps; legal/bank stripped |
| `GET /inventory/v1/unit-groups` | `200` | `BedRoom` filter |
| `GET /inventory/v1/units` | `200` | Active + `expand=unitGroup`; floor hints `102/102` |
| `GET /inventory/v1/unit-attributes` | `200` | When `IncludeUnitAttributes = true` |
| `GET /rateplan/v1/rate-plans` | `200` | `OverNight` + `BedRoom` filter |
| `GET /rateplan/v1/rate-plans/{id}/rates` | `200` | 15 `{from, to}` items, no `price` |
| `GET /settings/v1/properties/{id}/time-slice-definitions` | `200` | Supplied `17:00` / `10:00` |
| `GET /rateplan/v1/services` | `200` | Optional; warning recorded |
| `GET /operations/v1/maintenances` | `204` | Clean empty-window handling |

## Risk Register (`R-01`–`R-09`)

| ID | Risk | Imp | Status | State / Action |
|---|---|---|---|---|
| **R-01** | Prod `429` / quota variance | Med | **Open (Prod)** | Sandbox 600/min observed; verify prod burst limits & `Retry-After`. `RetryBackoffHandler` + `pageSize=500` built. |
| **R-02** | Missing spatial/star/bed fields | High | **Mitigated** | Seed only; local floor hints, archetypes, grid builder fill gaps. |
| **R-03** | Uninitialized/derived rates | Med | **Mitigated** | `0/6` populated confirmed; archetype pricing fallback active. |
| **R-04** | Commercial Apaleo ToS/Store T&C | High | **Open (Commercial)** | B2B (BGB §14), no free-tier SLA; legal review before Steam release with live non-owned hotels. |
| **R-05** | Steam desktop OAuth secret risk | Crit | **Open (Steam)** | Dev uses env/gitignored file. Ship **Auth Code + PKCE** or **stateless auth broker** (no embedded secret). |
| **R-06** | Guest/legal PII exposure | Crit | **Resolved** | `reservations.read` omitted, legal/bank stripped, `0` leaks on live scan. |
| **R-07** | Undocumented OAuth/base URLs | Med | **Resolved** | Defaults set; `SendExplicitScopes = false` fixed `400 invalid_scope`. |
| **R-08** | Test/archived/non-bedroom noise | Med | **Mitigated** | Active `BedRoom`/`OverNight` filter; `isTest` surfaced. |
| **R-09** | API outage / `401`/`403`/`503` | High | **Resolved** | Atomic JSON cache (`ADR-010`, `FilePropertySnapshotCache`, not SQLite) keeps play 100% offline post-import; `401` refreshes once. |

## Open Post-Slice Milestones (from retired `05-planning/01-development-roadmap.md`)
- **`R-04` Legal sign-off:** Apaleo API ToU, tenant consent, preset licensing before Steam.
- **`R-05` Steam auth:** Pick PKCE vs auth broker (HTTP Basic token call); confirm prod `429` limits (`R-01`).
- **`WP-10` Hardening:** Unity Profiler 50-room/100-agent 1080p capture (`NFR-003`), balance pass, GitHub Actions CI + secret scan. Active Waves K–M: [00-active-roadmap.md](../07-research/00-active-roadmap.md).
