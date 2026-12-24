# Apaleo API Analysis

**Document type:** External API Discovery  
**Status:** Verified against `docs/api/` (items outside `docs/api/` marked **Pending verification**)  
**Source:** [docs/api/index.md](../../docs/api/index.md), [docs/api/errors.md](../../docs/api/errors.md), and operation/schema docs under `docs/api/`

---

## 1. Purpose & Scope

This document summarizes the Apaleo REST API capabilities available in the repository's generated API documentation (`docs/api/`) for **Hotelium** — a single-player hotel tycoon simulation that imports real property setup data from Apaleo while executing all gameplay, reservations, guests, housekeeping, and finances locally.

Per `AGENTS.md` and project rules, only verified documentation under `docs/api/` is cited below. Details not present in `docs/api/` (such as base server URLs, OAuth2 token endpoint URLs, and rate-limit quotas) are explicitly marked **Pending verification**.

---

## 2. Services Overview

The indexed Apaleo API consists of **12 services** totaling **303 operations** (`docs/api/index.md`):

| Service | Operations | Primary Responsibility | Relevance to Hotelium |
|---|---:|---|---|
| `inventory` | 35 | Properties, unit groups (room types), units (physical rooms), unit attributes, supported countries | **High (Required)** — core real-world hotel baseline |
| `rateplan` | 45 | Rate plans, daily rates, services/extras, cancellation policies, no-show policies, companies, age categories | **High (Required/Useful)** — base pricing & optional services |
| `availability` | 7 | Unit group, unit, service, and house overbooking availability per time slice | **Low/Optional (Useful for validation/snapshot)** — simulation computes availability locally |
| `settings` | 35 | Property settings (`timeZone`, `currency`), time slice definitions, city taxes, market segments, languages, feature settings | **Medium (Useful)** — check-in/out times, tax rules, demand segments |
| `booking` | 77 | Bookings, reservations, blocks, groups, offers (`offers`, `rate-plan-offers`, `offer-index`), authorizations, payment accounts | **Low (Read-only offers/reservations optional; all writes Not used)** |
| `operations` | 10 | Unit maintenance windows, unit condition updates (`Clean`/`Dirty`), night audit | **Low (Read-only maintenances Useful)** — writes **Not used** |
| `reports` | 5 | Property performance (ADR, RevPAR, occupancy), revenues, arrivals, ordered services | **Low (Optional)** — optional historical benchmark seeding |
| `account` | 6 | Current account metadata (`defaultLanguage`, `type`, `location`) and account lifecycle | **Low (Useful)** — account language/context lookup |
| `finance` | 65 | Folios, charges, payments, refunds, invoices, routings, sub-ledger, currency/VAT types | **Not required** (optional `types` lookups only; all gameplay finance is local) |
| `logs` | 4 | Reservation, folio, night-audit, and transaction export audit logs | **Not required** |
| `integration` | 7 | UI integration registrations inside Apaleo | **Not required** |
| `webhook` | 7 | Event catalog and webhook subscriptions | **Not required** (offline-first single-player game) |

---

## 3. Authentication & Scopes

### 3.1 Verified Auth Model (`docs/api/`)

- Every documented operation uses **`oauth2`**.
- Operations specify either:
  - **No scope required:** `any authenticated client (no scope required)` — applies to `AccountAccountsCurrentGet`, `InventoryPropertiesGet`, `InventoryPropertiesByIdGet`, `InventoryTypesCountriesGet`, `BookingTypesSourcesGet`, `BookingTypesByTypeAllowed-valuesGet`, and `FinanceTypes*Get`.
  - **Any-of scopes:** e.g., `unitgroups.read, setup.read, setup.manage, admin`. Per `docs/api/index.md`, `admin` always satisfies scope checks.
  - **Fine-grained permissions:** documented alongside scopes (e.g., `core.properties.read`, `core.unit_groups.read`, `core.units.read`, `core.rate_plans.read`, `core.rates.read`).
  - **Corporate rate plans addendum:** `RateplanRate-plansGet`, `RateplanRate-plansByIdGet`, and `RateplanRate-plansByIdRatesGet` note that `rateplans.read-corporate` is additionally required to include corporate rate plans/rates.

### 3.2 Auth Details Pending Verification

The following OAuth2/connection details are **not** included in `docs/api/` and remain **Pending verification**:

- Base API host URL(s) (sandbox vs. production) — **Pending verification**
- OAuth2 authorization endpoint (`authorizationUrl`) and token endpoint (`tokenUrl`) — **Pending verification**
- Supported OAuth2 grant types (e.g., Client Credentials vs. Authorization Code with PKCE for player sign-in) — **Pending verification**
- Access token lifetime, refresh token support, and tenant/account binding behavior — **Pending verification**

---

## 4. Pagination, Filtering, Localization & Expansion

### 4.1 Pagination

List endpoints consistently expose:

- `pageNumber` (`integer`, optional, default `1`): 1-based page index.
- `pageSize` (`integer`, optional, default `500`, maximum `500`): items per page.
- **Empty-page behavior (verified):** If a requested page has no items (or no records match the filter), the API returns **`204 No Content`** with no body instead of `200 OK` with an empty array. The adapter must treat `204` as an empty result set and stop paging.
- List responses return a collection wrapper containing the item array plus `count` (`integer(int64)`, required) representing total matching items.

### 4.2 Common Query Parameters

- **Property scoping:** `propertyId` (string) or `propertyIds` (array of strings) on unit groups, units, rate plans, services, maintenances, market segments, reservations.
- **Status / Archive filtering:**
  - Properties: `status` (`Test|Live`), `includeArchived` (boolean, default `false`), `countryCode` (array).
  - Units: `status` (`Active|Archived|All`, defaults to active), `isOccupied` (boolean), `condition` (`Clean|CleanToBeInspected|Dirty`), `maintenanceType` (`OutOfService|OutOfOrder|OutOfInventory`), `unitGroupIds`, `unitAttributeIds`, `textSearch`.
  - Unit groups: `unitGroupTypes` (`BedRoom|MeetingRoom|EventSpace|ParkingLot|Other`).
  - Rate plans: `unitGroupTypes`, `unitGroupIds`, `channelCodes`, `timeSliceTemplate` (`DayUse|OverNight`), `isDerived`, `includeArchived`.
- **Localization (`languages`):** Detail endpoints (`InventoryPropertiesByIdGet`, `InventoryUnit-groupsByIdGet`, `InventoryUnitsByIdGet`, `RateplanRate-plansByIdGet`, `RateplanServicesByIdGet`, plus `RateplanServicesGet`) accept `languages` (`'all'` or comma-separated ISO Alpha-2 codes). Note schema difference: list endpoints generally return scalar `name`/`description` strings (or `names`/`descriptions` maps on `RateplanServicesGet`), whereas `ById` endpoints return `map<string,string>` for `name` and/or `description`.
- **Resource Expansion (`expand`):** Array of strings (e.g., `unitGroup`, `property`, `connectedUnits`, `connectedUnitGroups`, `services`, `surcharges`, `timeSlices`, `assignedUnits`, `actions`). Unknown values are silently ignored by the API.

---

## 5. Error Model & Reliability Behavior

From [docs/api/errors.md](../../docs/api/errors.md):

| Status Code | Meaning | Response Body | Adapter Handling |
|---|---|---|---|
| `204` | No Content (empty list / page) | None | Treat as empty collection / end of pagination |
| `400` | Bad Request | None | Non-retryable client bug / invalid parameter |
| `401` | Unauthorized | None | Refresh/re-acquire OAuth token; prompt re-auth if invalid |
| `403` | Forbidden | None | Missing scope or fine-grained permission; report gap clearly |
| `404` | Not Found | None | Property/resource missing or deleted |
| `415` | Unsupported Media Type | None | Non-retryable header/content-type error |
| `422` | Unprocessable Entity (validation errors) | `MessageItemCollection` (`messages`: `string[]`) | Surface validation messages; do not retry |
| `499` | Client Closed Request | None | Request cancelled locally |
| `500` | Internal Server Error | None | Transient; eligible for bounded exponential backoff |
| `503` | Service Unavailable | None | Transient; eligible for backoff & fallback to cached snapshot |

- **`Idempotency-Key` header:** Optional header supported on 60 write operations (24h expiry). Not needed for a read-only adapter.
- **Rate Limits (`429 Too Many Requests` / `Retry-After`):** Not documented in `docs/api/errors.md` or op files — **Pending verification**.

---

## 6. Relevant Read-Only Operations Catalog

### 6.1 Account & Context

1. **`GET /account/v1/accounts/current`** — [`AccountAccountsCurrentGet`](../../docs/api/ops/account/AccountAccountsCurrentGet.md)
   - **Auth:** `oauth2`, any authenticated client (no scope required) | permission: `core.current_account.read`
   - **Key response fields (`AccountModel`):** `code`, `name`, `description`, `defaultLanguage` (ISO Alpha-2), `type` (`Trial|Live|Suspended|Development`), `location` (`AddressModel`), `logoUrl`, `additionallySupportedCountries`.

### 6.2 Properties

2. **`GET /inventory/v1/properties`** — [`InventoryPropertiesGet`](../../docs/api/ops/inventory/InventoryPropertiesGet.md)
   - **Auth:** `oauth2`, any authenticated client (no scope required) | permission: `core.properties.read`
   - **Params:** `status` (`Test|Live`), `includeArchived`, `countryCode[]`, `pageNumber`, `pageSize`, `expand=actions`
   - **Key response fields (`PropertyListModel` -> `properties[]` / `PropertyItemModel`):**
     - `id`, `code`, `name` (`string`), `description` (`string?`), `isTemplate`, `propertyTemplateId`
     - `location` (`AddressModel`: `addressLine1`, `addressLine2`, `postalCode`, `city`, `regionCode`, `countryCode`)
     - `timeZone` (IANA TZ name), `currencyCode`
     - `status` (`Test|Live`), `isArchived`, `created`
     - Legal/financial fields (do not display/persist unnecessarily): `companyName`, `managingDirectors`, `commercialRegisterEntry`, `taxId`, `bankAccount`, `paymentTerms`
     - `count`

3. **`GET /inventory/v1/properties/{id}`** — [`InventoryPropertiesByIdGet`](../../docs/api/ops/inventory/InventoryPropertiesByIdGet.md)
   - **Auth:** `oauth2`, any authenticated client (no scope required) | permission: `core.properties.read`
   - **Params:** `id` (path, req), `languages` (opt, e.g. `'all'`), `expand=actions`
   - **Key response fields (`PropertyModel`):** same as `PropertyItemModel`, except `name` and `description` are localized maps (`map<string,string>`).

4. **`GET /settings/v1/properties/{id}`** — [`SettingsPropertiesByIdGet`](../../docs/api/ops/settings/SettingsPropertiesByIdGet.md)
   - **Auth:** `oauth2`, any of `settings.read`, `setup.read`, `setup.manage`, `admin` | permission: `core.property_settings.read`
   - **Key response fields (`PropertySettingsModel`):** `timeZone`, `currency` (redundant with `PropertyModel` if inventory is fetched, useful as lightweight check).

5. **`GET /settings/v1/properties/{propertyId}/time-slice-definitions`** — [`SettingsPropertiesByPropertyIdTime-slice-definitionsGet`](../../docs/api/ops/settings/SettingsPropertiesByPropertyIdTime-slice-definitionsGet.md)
   - **Auth:** `oauth2`, any of `settings.read`, `setup.read`, `setup.manage`, `admin` | permission: `core.time_slice_definitions.read`
   - **Key response fields (`TimeSliceDefinitionListModel` -> `timeSliceDefinitions[]`):** `id`, `name`, `template` (`DayUse|OverNight`), `checkInTime`, `checkOutTime`, `isUsed`.

6. **`GET /settings/v1/city-tax`** — [`SettingsCity-taxGet`](../../docs/api/ops/settings/SettingsCity-taxGet.md)
   - **Auth:** `oauth2`, any of `settings.read`, `setup.read`, `setup.manage`, `admin` | permission: `core.city_taxes.read`
   - **Params:** `propertyId` (opt)
   - **Key response fields (`CityTaxListModel` -> `cityTaxes[]`):** `id`, `code`, `name`, `description`, `propertyId`, `type` (`PercentOfGross|PercentOfNet|PerRoomPerNight|PerPersonPerNight|PerPersonPerNightBasedOnNetPrice|PerPersonPerNightBasedOnGrossPrice`), `taxHandlingType` (`BeforeTax|AfterTax`), `value`, `vatType`, `priority`, `includeCityTaxInRateAmount`.

### 6.3 Unit Groups (Room Types)

7. **`GET /inventory/v1/unit-groups`** — [`InventoryUnit-groupsGet`](../../docs/api/ops/inventory/InventoryUnit-groupsGet.md)
   - **Auth:** `oauth2`, any of `unitgroups.read`, `setup.read`, `setup.manage`, `admin` | permission: `core.unit_groups.read`
   - **Params:** `propertyId`, `unitGroupTypes[]` (`BedRoom|MeetingRoom|EventSpace|ParkingLot|Other`), `pageNumber`, `pageSize`, `expand=property,connectedUnitGroups`
   - **Key response fields (`UnitGroupListModel` -> `unitGroups[]` / `UnitGroupItemModel`):**
     - `id`, `code`, `name` (`string`), `description` (`string`)
     - `memberCount` (int32 — unit count in group), `maxPersons` (int32), `rank` (int32?), `type` (`BedRoom|MeetingRoom|EventSpace|ParkingLot|Other`)
     - `property` (`EmbeddedPropertyModel`), `connectedUnitGroups` (`ConnectedUnitGroupModel[]`)

8. **`GET /inventory/v1/unit-groups/{id}`** — [`InventoryUnit-groupsByIdGet`](../../docs/api/ops/inventory/InventoryUnit-groupsByIdGet.md)
   - **Auth:** `oauth2`, any of `unitgroups.read`, `setup.read`, `setup.manage`, `admin` | permission: `core.unit_groups.read`
   - **Params:** `id` (path, req), `languages`, `expand=property,connectedUnitGroups`
   - **Key response fields (`UnitGroupModel`):** same fields with `name` and `description` as `map<string,string>` and `maxPersons` required.

### 6.4 Units (Physical Rooms), Attributes & Maintenance

9. **`GET /inventory/v1/units`** — [`InventoryUnitsGet`](../../docs/api/ops/inventory/InventoryUnitsGet.md)
   - **Auth:** `oauth2`, any of `units.read`, `setup.read`, `setup.manage`, `admin` | permission: `core.units.read`
   - **Params:** `propertyId`, `unitGroupIds[]`, `unitAttributeIds[]`, `isOccupied`, `maintenanceType`, `condition`, `textSearch`, `status` (`Active|Archived|All`), `pageNumber`, `pageSize`, `expand=property,unitGroup,connectedUnits,actions`
   - **Key response fields (`UnitListModel` -> `units[]` / `UnitItemModel`):**
     - `id`, `name` (`string` — room number/label), `description` (`string`), `maxPersons` (int32)
     - `property` (`EmbeddedPropertyModel`), `unitGroup` (`EmbeddedUnitGroupModel`: `id`, `code`, `name`, `description`, `type`)
     - `connectingUnit` (`EmbeddedUnitModel`), `connectedUnits` (`ConnectedUnitModel[]`)
     - `status` (`UnitItemStatusModel`: `isOccupied`, `condition` (`Clean|CleanToBeInspected|Dirty`), `maintenance` (`id`, `type`: `OutOfService|OutOfOrder|OutOfInventory`))
     - `attributes` (`UnitAttributeModel[]`: `id`, `name`, `description`)
     - `created`, `archived`, `isArchived`

10. **`GET /inventory/v1/units/{id}`** — [`InventoryUnitsByIdGet`](../../docs/api/ops/inventory/InventoryUnitsByIdGet.md)
    - **Auth:** `oauth2`, any of `units.read`, `setup.read`, `setup.manage`, `admin` | permission: `core.units.read`
    - **Params:** `id` (path, req), `languages`, `expand=property,unitGroup,connectedUnits,actions`
    - **Key response fields (`UnitModel`):** `description` is `map<string,string>`; `status.maintenance` (`UnitMaintenanceModel`) adds `from`, `to`, `description`.

11. **`GET /inventory/v1/unit-attributes`** — [`InventoryUnit-attributesGet`](../../docs/api/ops/inventory/InventoryUnit-attributesGet.md)
    - **Auth:** `oauth2`, any of `unitattributes.read`, `setup.read`, `setup.manage`, `admin` | permission: `core.unit_attributes.read`
    - **Key response fields (`UnitAttributeDefinitionListModel` -> `unitAttributes[]`):** `id`, `name`, `description`.

12. **`GET /operations/v1/maintenances`** — [`OperationsMaintenancesGet`](../../docs/api/ops/operations/OperationsMaintenancesGet.md)
    - **Auth:** `oauth2`, any of `maintenances.read`, `maintenances.manage`, `admin` | permission: `core.maintenances.read`
    - **Params:** `propertyId`, `unitId`, `from`, `to`, `types[]` (`OutOfService|OutOfOrder|OutOfInventory`), `pageNumber`, `pageSize`, `expand=unit`
    - **Key response fields (`MaintenanceListModel` -> `maintenances[]`):** `id`, `unit` (`EmbeddedUnitModel`), `from`, `to`, `type`, `description`.

### 6.5 Rate Plans & Rates (Pricing)

13. **`GET /rateplan/v1/rate-plans`** — [`RateplanRate-plansGet`](../../docs/api/ops/rateplan/RateplanRate-plansGet.md)
    - **Auth:** `oauth2`, any of `rateplans.read`, `setup.read`, `setup.manage`, `admin` (+ `rateplans.read-corporate` for corporate plans) | permission: `core.rate_plans.read`
    - **Params:** `propertyId`, `unitGroupIds[]`, `unitGroupTypes[]`, `channelCodes[]`, `timeSliceTemplate`, `isDerived`, `includeArchived`, `pageNumber`, `pageSize`, `expand=property,unitGroup,cancellationPolicy,services,bookingPeriods,surcharges,ageCategories`
    - **Key response fields (`RatePlanListModel` -> `ratePlans[]`):**
      - `id`, `code`, `name`, `description`, `isBookable`, `isArchived`
      - `property` (`EmbeddedPropertyModel`), `unitGroup` (`EmbeddedUnitGroupModel`)
      - `timeSliceDefinition` (`EmbeddedTimeSliceDefinitionModel`: `id`, `name`, `template`, `checkInTime`, `checkOutTime`)
      - `minGuaranteeType` (`PM6Hold|CreditCard|Prepayment|Company`), `channelCodes[]`, `isSubjectToCityTax`
      - `isDerived`, `derivationLevel`, `pricingRule` (`baseRatePlan`, `type`: `Absolute|Percent`, `value`), `priceCalculationMode` (`Truncate|Round`)
      - `surcharges[]` (`adults`, `type`: `Absolute|Percent`, `value`), `ageCategories[]`
      - `includedServices[]` (`service`, `grossPrice`, `pricingMode`: `Included|Additional`)
      - `ratesRange` (`from`, `to`), `cancellationPolicy`, `noShowPolicy`, `marketSegment`, `accountingConfigs[]`

14. **`GET /rateplan/v1/rate-plans/{id}`** — [`RateplanRate-plansByIdGet`](../../docs/api/ops/rateplan/RateplanRate-plansByIdGet.md)
    - **Auth:** same as above
    - **Key response fields (`RatePlanModel`):** localized `name`/`description` maps; same pricing/policy/service metadata.

15. **`GET /rateplan/v1/rate-plans/{id}/rates`** — [`RateplanRate-plansByIdRatesGet`](../../docs/api/ops/rateplan/RateplanRate-plansByIdRatesGet.md)
    - **Auth:** `oauth2`, any of `rates.read`, `rates.manage`, `admin` (+ `rateplans.read-corporate` for corporate plans) | permission: `core.rates.read`
    - **Params:** `id` (path, req), `from` (req), `to` (req), `pageNumber`, `pageSize`
    - **Key response fields (`RateListModel` -> `rates[]` / `RateItemModel`):**
      - `from`, `to` (date-time)
      - `price` (`MonetaryValueModel`: `amount`, `currency`) — may be empty if rates are not initialized
      - `includedServicesPrice` (`MonetaryValueModel`)
      - `calculatedPrices[]` (`adults`, `price`, `includedServicesPrice`)
      - `restrictions` (`minLengthOfStay`, `maxLengthOfStay`, `closed`, `closedOnArrival`, `closedOnDeparture`)

### 6.6 Services (Add-ons & Packages)

16. **`GET /rateplan/v1/services`** — [`RateplanServicesGet`](../../docs/api/ops/rateplan/RateplanServicesGet.md)
    - **Auth:** `oauth2`, any of `services.read`, `setup.read`, `setup.manage`, `admin` | permission: `core.services.read`
    - **Params:** `propertyId`, `onlySoldAsExtras`, `channelCodes[]`, `serviceTypes[]` (`Other|Accommodation|FoodAndBeverages`), `languages`, `pageNumber`, `pageSize`, `expand=property`
    - **Key response fields (`ServiceListModel` -> `services[]`):** `id`, `code`, `name`, `description`, `defaultGrossPrice` (`MonetaryValueModel`: `amount`, `currency`), `pricingUnit` (`Room|Person`), `postNextDay`, `serviceType`, `vatType`, `availability` (`mode`: `Arrival|Departure|Daily`, `quantity`, `daysOfWeek[]`), `channelCodes[]`, `ageCategoryId`.

17. **`GET /rateplan/v1/services/{id}`** — [`RateplanServicesByIdGet`](../../docs/api/ops/rateplan/RateplanServicesByIdGet.md)
    - **Auth:** same as above
    - **Key response fields (`ServiceModel`):** localized `name`/`description` maps, `accountingConfigs[]` (with `vatType`, `serviceType`, `revenueAllocation[]`).

### 6.7 Availability & Offers

18. **`GET /availability/v1/unit-groups`** — [`AvailabilityUnit-groupsGet`](../../docs/api/ops/availability/AvailabilityUnit-groupsGet.md)
    - **Auth:** `oauth2`, any of `availability.read`, `admin` | permission: `core.unit_groups_availability.read`
    - **Params:** `propertyId` (req), `from` (date, req), `to` (date, req), `timeSliceTemplate`, `unitGroupTypes[]`, `unitGroupIds[]`, `onlySellable`, `pageNumber`, `pageSize`
    - **Key response fields (`AvailableUnitGroupListModel` -> `timeSlices[]`):** `from`, `to`, `property` (`PropertyAvailabilityModel`), `unitGroups[]` (`UnitGroupAvailabilityItemModel`: `unitGroup`, `physicalCount`, `houseCount`, `soldCount`, `occupancy`, `availableCount`, `sellableCount`, `allowedOverbookingCount`, `maintenance`, `block`).

19. **`GET /availability/v1/units`** — [`AvailabilityUnitsGet`](../../docs/api/ops/availability/AvailabilityUnitsGet.md)
    - **Auth:** `oauth2`, any of `availability.read`, `admin` | permission: `core.units_availability.read`
    - **Params:** `propertyId` (req), `from` (date-time, req), `to` (date-time, req), `unitGroupId`, `includeOutOfService`, `unitCondition`, `unitAttributeIds[]`, `pageNumber`, `pageSize`
    - **Key response fields (`AvailableUnitListModel` -> `units[]`):** `id`, `name`, `description`, `property`, `unitGroup`, `status` (`isOccupied`, `condition`, `maintenanceType`), `maxPersons`, `attributes[]`.

20. **`GET /availability/v1/services`** — [`AvailabilityServicesGet`](../../docs/api/ops/availability/AvailabilityServicesGet.md)
    - **Auth:** `oauth2`, any of `availability.read`, `admin` | permission: `core.services_availability.read`
    - **Params:** `propertyId` (req), `from` (date, req), `to` (date, req)
    - **Key response fields (`AvailableServiceListModel` -> `timeSlices[]` -> `services[]`):** `service`, `quantity`, `soldCount`, `availableCount`, `serviceDate`, `block`.

21. **`GET /booking/v1/offers`** — [`BookingOffersGet`](../../docs/api/ops/booking/BookingOffersGet.md) (and [`BookingRate-plan-offersGet`](../../docs/api/ops/booking/BookingRate-plan-offersGet.md), [`BookingOffer-indexGet`](../../docs/api/ops/booking/BookingOffer-indexGet.md))
    - **Auth:** `oauth2`, `offers.read` (or `offer-index.read` for `offer-index`, `reservations.manage`, `admin`) | permission: `core.offers.read`
    - **Key response fields (`StayOffersModel` -> `offers[]`):** `unitGroup`, `ratePlan`, `availableUnits`, `totalGrossAmount`, `prePaymentAmount`, `taxDetails[]`, `cityTaxes[]`, `fees[]`, `services[]`, `timeSlices[]`, `validationMessages[]`.

### 6.8 Read-Only Reservations, Market Segments & Reports (Optional)

22. **`GET /booking/v1/reservations`** — [`BookingReservationsGet`](../../docs/api/ops/booking/BookingReservationsGet.md) (and [`BookingReservationsByIdGet`](../../docs/api/ops/booking/BookingReservationsByIdGet.md))
    - **Auth:** `oauth2`, any of `reservations.read`, `reservations.manage`, `admin` | permission: `core.reservations.read`
    - **Key non-PII response fields (`ReservationListModel` -> `reservations[]`):** `id`, `status` (`Confirmed|InHouse|CheckedOut|Canceled|NoShow`), `property`, `ratePlan`, `unitGroup`, `unit`, `marketSegment`, `totalGrossAmount`, `arrival`, `departure`, `adults`, `childrenAges`, `channelCode`, `source`, `travelPurpose` (`Business|Leisure`), `timeSlices[]`, `services[]`.
    - **PII Warning:** Response also includes `primaryGuest`, `additionalGuests`, `booker`, `paymentAccount`, `registeredCard`. Hotelium must **never** store or import guest/booker/payment PII into game saves.

23. **`GET /settings/v1/market-segments`** — [`SettingsMarket-segmentsGet`](../../docs/api/ops/settings/SettingsMarket-segmentsGet.md)
    - **Auth:** `oauth2`, any of `setup.read`, `setup.manage`, `admin` | permission: `core.market_segments.read`
    - **Key response fields:** `marketSegments[]` (`id`, `code`, `name`, `description`, `propertyIds[]`).

24. **`GET /reports/v1/reports/property-performance`** — [`ReportsReportsProperty-performanceGet`](../../docs/api/ops/reports/ReportsReportsProperty-performanceGet.md)
    - **Auth:** `oauth2`, any of `reports.read`, `admin` | permission: `core.property_performance_reports.read`
    - **Key response fields (`PropertyPerformanceReportModel`):** `houseCount`, `soldCount`, `unsoldCount`, `outOfOrderCount`, `occupancyPercentage`, `grossAdr`, `netAdr`, `revPar`, `grossAccommodationRevenue`, `businessDays[]`.
