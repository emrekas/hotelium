# Apaleo Integration Risk Assessment

**Document type:** Discovery Risk Register  
**Status:** Initial baseline  
**Scope:** Risks identified from `docs/api/` analysis and architectural constraints in `Hotel Tycoon — Project Foundation & Technical Architecture.md`.

---

## 1. Risk Register

| ID | Risk | Category | Likelihood | Impact | Mitigation / Action |
|---|---|---|---|---|---|
| **R-01** | **API rate limits and throttling behavior undocumented in `docs/api/`** (`429 Too Many Requests` and quota headers are absent from `docs/api/errors.md`). Bulk importing many properties, units, and per-rate-plan `rates` could hit rate limits. | Technical / API | High | Medium | **Pending verification** against Apaleo developer docs/headers. Implement rate-limit-aware retry (`429`/`503` backoff), paginate with `pageSize=500`, lazy-load details on property selection, and persist a local cached snapshot so the game runs offline after initial import. |
| **R-02** | **Missing spatial, physical, and gameplay-critical fields in Apaleo** (no lat/lng coordinates, no `floor` number, no room size/geometry, no bed configuration, no property star rating, no structured property-wide facilities list, nullable `description`). | Data Quality | High | High | Treat Apaleo as structural seed data only. Build deterministic local defaults/generators: derive coordinates from `city`/`countryCode` lookup; optionally parse floor hints from `Unit.name` (with local floor-layout fallback); generate bed config, quality scores, facilities, and 3D room layout locally. |
| **R-03** | **Uninitialized or complex derived rates in Apaleo** (`RateItemModel.price` is empty when rates are not initialized for the queried date range; derived rate plans require resolving `pricingRule` chains; `204 No Content` is returned for empty results). | Data / Pricing | Medium | Medium | Prefer non-derived (`isDerived=false`) `OverNight` rate plans; resolve `PricingRuleModel` (`Absolute`/`Percent`) if only derived plans exist; handle `204` as empty collection; fall back to local `RoomType.BaseQuality` pricing tables when no initialized rates exist. |
| **R-04** | **Commercial licensing and legal restrictions on real hotel data** (displaying real hotel names, addresses, legal `companyName`, `taxId`, or `commercialRegisterEntry` in a commercial Steam game). | Legal / Licensing | Medium | High | **Pending verification** of Apaleo Terms of Service and tenant data ownership agreements before commercial release. Strip legal/banking fields (`companyName`, `taxId`, `commercialRegisterEntry`, `bankAccount`) during mapping; support user-owned/sandbox properties or anonymized local presets as fallback. |
| **R-05** | **Credential leakage or improper secret storage** in a distributed Unity desktop build or Git repository. | Security | Medium | Critical | **Never commit** client IDs, client secrets, or tokens to source control. For local development/testing, load credentials exclusively from environment variables or a gitignored local config file. For end-user builds, evaluate Authorization Code + PKCE (no embedded client secret) or a thin auth broker — **Pending verification** of Apaleo OAuth flows. |
| **R-06** | **Personal Identifiable Information (PII) exposure** if `BookingReservationsGet`/`ByIdGet` (`primaryGuest`, `additionalGuests`, `booker`, `paymentAccount`, `registeredCard`) or `PropertyModel` legal/bank fields are fetched or saved. | Privacy / Compliance | Medium | Critical | Omit `reservations.read` from MVP scope altogether. If ever enabled later for statistical demand calibration, project and discard all PII fields in the adapter before data leaves the HTTP boundary; never serialize PII to SQLite or save files. |
| **R-07** | **OAuth2 endpoints, base URLs, and grant flows absent from `docs/api/`** (no `tokenUrl`, `authorizationUrl`, or server URLs in generated API docs). | Technical / Auth | High | Medium | Mark auth endpoints/flows **Pending verification** and verify directly in Apaleo's developer portal / OAuth discovery metadata before Phase 4 integration. Keep `IHotelProvider` decoupled so Phase 3 simulation proceeds using `LocalHotelProvider`. |
| **R-08** | **Test/archived/non-bedroom inventory pollution** (Apaleo accounts may include `Test` properties, `isArchived` units/rate plans, `ParkingLot`/`MeetingRoom`/`EventSpace` unit groups, or unassigned units where `unitGroup` is null). | Data Quality | High | Medium | Explicitly filter in adapter queries (`includeArchived=false`, `status=Active`, `unitGroupTypes=BedRoom` for rentable rooms) and surface `status` (`Test` vs `Live`) clearly in the property browser UI. |
| **R-09** | **External API outage or tenant permission mismatch (`401`/`403`/`503`)** preventing game startup or mid-session play. | Availability | Medium | High | Cache imported property snapshots locally in SQLite/JSON immediately upon import (ADR-013). Once imported, gameplay and save loading must operate 100% offline with zero Apaleo dependency. |

---

## 2. Verification Backlog (Before Phase 4 Implementation)

1. Verify Apaleo base API URLs (sandbox vs. production) and OAuth2 endpoints (`authorizationUrl`, `tokenUrl`, supported grant flows including PKCE).
2. Verify Apaleo rate-limit quotas, burst limits, and `429` response headers.
3. Verify Apaleo Terms of Service and property-owner consent requirements for commercial game usage.
4. Test against a sandbox tenant to confirm whether sample properties have initialized `rates` and localized `map<string,string>` entries.
