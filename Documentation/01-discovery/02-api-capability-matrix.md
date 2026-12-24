# Apaleo API Capability Matrix & Proposed Mapping

**Document type:** Capability Mapping  
**Status:** Verified against `docs/api/` (gaps/unverified items marked explicitly)  
**Architectural Principle:** **Real property info, fictional operations.** Apaleo is used strictly as a read-only source of property setup and baseline pricing/inventory. Never create real bookings, modify Apaleo state, or import real guest PII.

---

## 1. Capability Matrix

| Game capability | Apaleo operationId(s) | Key fields used | Local implementation | Classification | Status |
|---|---|---|---|---|---|
| Account context / default language | `AccountAccountsCurrentGet` | `code`, `name`, `defaultLanguage`, `type`, `location` | Fallback metadata for adapter session | Useful | Verified |
| Property discovery (browse/select hotel) | `InventoryPropertiesGet` | `properties[].id`, `code`, `name`, `description`, `location` (`city`, `countryCode`, `postalCode`, `addressLine1`), `timeZone`, `currencyCode`, `status`, `isArchived` | Cached list + local JSON/SQLite preset hotels for offline play | Required | Verified |
| Property details (localized / full) | `InventoryPropertiesByIdGet` | `id`, `code`, `name` (map), `description` (map), `location` (`AddressModel`), `timeZone`, `currencyCode` | Persisted into local `Property` snapshot on import | Required | Verified |
| Property check-in / check-out windows | `SettingsPropertiesByPropertyIdTime-slice-definitionsGet` | `timeSliceDefinitions[].id`, `name`, `template` (`OverNight`\|`DayUse`), `checkInTime`, `checkOutTime`, `isUsed` | Local simulation defaults (e.g. 15:00 / 11:00) if unavailable | Useful | Verified |
| Room types (categories & capacity) | `InventoryUnit-groupsGet`, `InventoryUnit-groupsByIdGet` | `id`, `code`, `name`, `description`, `memberCount`, `maxPersons`, `rank`, `type` (`BedRoom`\|`MeetingRoom`\|`EventSpace`\|`ParkingLot`\|`Other`) | Persisted as local `RoomType` entities (supports local editing/expansion) | Required | Verified |
| Physical rooms (inventory & baseline status) | `InventoryUnitsGet`, `InventoryUnitsByIdGet` | `id`, `name`, `description`, `unitGroup.id`, `maxPersons`, `status.condition` (`Clean`\|`CleanToBeInspected`\|`Dirty`), `status.isOccupied`, `status.maintenance.type`, `attributes[]`, `isArchived` | Persisted as local `Room` entities; local simulation owns live occupancy/cleanliness/maintenance | Required | Verified |
| Room attributes / amenities catalog | `InventoryUnit-attributesGet` | `unitAttributes[].id`, `name`, `description` | Mapped to room tags/quality modifiers; local furniture/amenities extend it | Useful | Verified |
| Base room pricing (rate plans & rates) | `RateplanRate-plansGet`, `RateplanRate-plansByIdGet`, `RateplanRate-plansByIdRatesGet` | `ratePlans[].id`, `code`, `name`, `unitGroup.id`, `isDerived`, `pricingRule`, `surcharges[]`, `ratesRange`, `rates[].price` (`amount`, `currency`), `rates[].from`/`to`, `rates[].calculatedPrices[]` | Local dynamic pricing engine owns live prices after import | Required (for initial `BasePrice`; fallback if rates uninitialized) | Verified |
| Computed stay offers / reference rates | `BookingOffersGet`, `BookingRate-plan-offersGet`, `BookingOffer-indexGet` | `offers[].totalGrossAmount`, `unitGroup`, `ratePlan`, `timeSlices[]`, `cityTaxes[]` | Optional price validation; local pricing engine computes stay quotes | Useful | Verified |
| Hotel add-on services (breakfast, parking, etc.) | `RateplanServicesGet`, `RateplanServicesByIdGet` | `id`, `code`, `name`, `description`, `defaultGrossPrice` (`amount`, `currency`), `pricingUnit` (`Room`\|`Person`), `serviceType` (`Other`\|`Accommodation`\|`FoodAndBeverages`), `availability` (`mode`, `quantity`, `daysOfWeek`) | Imported as optional initial extra services; local operations manage delivery | Useful | Verified |
| City tax rules | `SettingsCity-taxGet` | `name`, `type`, `taxHandlingType`, `value`, `includeCityTaxInRateAmount` | Local economy tax configuration | Useful | Verified |
| Scheduled maintenance windows | `OperationsMaintenancesGet` | `id`, `unit.id`, `from`, `to`, `type` (`OutOfService`\|`OutOfOrder`\|`OutOfInventory`), `description` | Local maintenance scheduler; initial snapshot optional | Useful | Verified |
| Initial availability snapshot / counts | `AvailabilityUnit-groupsGet`, `AvailabilityUnitsGet`, `AvailabilityServicesGet`, `AvailabilityPropertiesByIdGet` | `physicalCount`, `houseCount`, `soldCount`, `availableCount`, `sellableCount`, `occupancy` | Local simulation owns all availability once game starts | Not required (optional benchmark) | Verified |
| Market segments (demand hints) | `SettingsMarket-segmentsGet` | `id`, `code`, `name`, `description` | Local guest segments (`Business Traveler`, `Tourist`, `Family`, etc.) | Useful | Verified |
| Historical KPIs (ADR, RevPAR, occupancy) | `ReportsReportsProperty-performanceGet` | `houseCount`, `occupancyPercentage`, `grossAdr`, `netAdr`, `revPar` | Local financial/KPI reporting; optional starting benchmark | Investigate | Verified |
| Existing reservations (demand calibration only, NO PII) | `BookingReservationsGet`, `BookingReservationsByIdGet` | `status`, `arrival`, `departure`, `adults`, `childrenAges`, `unitGroup.id`, `ratePlan.id`, `totalGrossAmount`, `travelPurpose`, `channelCode` | **100% local reservations.** Never import `primaryGuest`, `additionalGuests`, `booker`, `paymentAccount`, `registeredCard` | Investigate (strictly read-only, non-PII) | Verified |
| **Create / modify / cancel bookings & reservations** | `BookingBookingsPost`, `BookingBookings$forcePost`, `BookingBookingsByIdPatch`, `BookingReservationsByIdPatch`, `BookingReservation-actions*`, `BookingBlocks*`, `BookingGroups*` (all `W`/`D` ops) | N/A — **Not used** | **Yes** — `LocalHotelProvider` creates, modifies, checks in/out, and cancels all fictional reservations | Not required (**Not used**) | Verified |
| **Guest profiles & dialogue** | No Apaleo guest-generation API (`GuestModel` on reservations is real guest PII — **forbidden**) | N/A — **Not used** | **Yes** — algorithmic local guest generator + optional LLM dialogue | Not required (**Not used**) | Verified |
| **Payments, folios, invoices & accounting** | `FinanceFolios*`, `FinanceFolio-actions*`, `FinanceFoliosByFolioIdPayments*`, `FinanceInvoices*`, `FinanceAccounts*`, `BookingAuthorizations*`, `BookingPayment-accounts*` (all `W`/`D` ops and transactional reads) | N/A — **Not used** | **Yes** — local simulated payments, folios, revenue, expenses, taxes | Not required (**Not used**) | Verified |
| **Housekeeping & unit condition writes** | `OperationsUnits-conditionPut`, `OperationsMaintenancesPost`/`Patch`/`Delete`, `OperationsNight-auditPut` | N/A — **Not used** | **Yes** — local housekeeping tasks, cleanliness decay, maintenance, daily tick | Not required (**Not used**) | Verified |
| **Property / unit / rate setup mutations** | `InventoryPropertiesPost`/`Patch`/`Delete`, `InventoryProperty-actions*`, `InventoryUnit-groupsPost`/`Put`/`Delete`, `InventoryUnitsPost`/`Patch`/`Delete`, `RateplanRate-plans*` (`W`/`D`), `RateplanRate-plansByIdRatesPut`/`Patch`/`Delete`, `Settings*` (`W`/`D`) | N/A — **Not used** | **Yes** — in-game construction, room expansion, local dynamic pricing | Not required (**Not used**) | Verified |
| **Webhooks, UI integrations & audit logs** | `EventsGet`, `Subscriptions*`, `IntegrationUi-integrations*`, `Logs*`, `AccountAccountsPost`/`Put`/`AccountAccount-actions*` | N/A — **Not used** | Not needed for local single-player game | Not required (**Not used**) | Verified |

---

## 2. Proposed Mapping

This section defines the minimal mapping from Apaleo's read-only DTOs (`Property`, `UnitGroup`, `Unit`, `RatePlan` + `RateItemModel`) to Hotelium's internal domain models (`Property`, `RoomType`, `Room`, `BasePrice`), preserving isolation between **Contract A (Apaleo)** and **Contract B (Game Domain)**.

### 2.1 `Property` Mapping

Source: `PropertyItemModel` (`InventoryPropertiesGet`) / `PropertyModel` (`InventoryPropertiesByIdGet`) + optional `TimeSliceDefinitionModel` (`SettingsPropertiesByPropertyIdTime-slice-definitionsGet`).

| Internal Field (`Property`) | Type | Apaleo Source Field | Notes / Conversion |
|---|---|---|---|
| `Id` | `Guid` / `string` | Locally generated | Internal game identifier |
| `ExternalProviderId` | `string` | `PropertyModel.id` | Preserves Apaleo property ID |
| `ExternalCode` | `string` | `PropertyModel.code` | Short code for display/reference |
| `Name` | `string` | `PropertyItemModel.name` or `PropertyModel.name[lang]` | Resolve default/requested ISO Alpha-2 language from `map<string,string>` on `ById` |
| `Description` | `string` | `PropertyItemModel.description` or `PropertyModel.description[lang]` | Nullable in Apaleo; default to `""` if null |
| `AddressLine1` | `string` | `location.addressLine1` | Required in `AddressModel` |
| `AddressLine2` | `string?` | `location.addressLine2` | Optional |
| `PostalCode` | `string` | `location.postalCode` | Required in `AddressModel` |
| `City` | `string` | `location.city` | Required in `AddressModel` |
| `RegionCode` | `string?` | `location.regionCode` | Optional |
| `CountryCode` | `string` | `location.countryCode` | ISO country code |
| `TimeZone` | `string` | `timeZone` | IANA time zone string |
| `CurrencyCode` | `string` | `currencyCode` | ISO currency code |
| `CheckInTime` / `CheckOutTime` | `TimeOnly` / `string` | `TimeSliceDefinitionModel.checkInTime` / `checkOutTime` | Optional; take active `OverNight` template if available, else default (`15:00` / `11:00`) |
| `Coordinates` | `(double Lat, double Lng)?` | **Not provided by Apaleo** | **Gap:** derive via offline city/country lookup table or optional geocoder |
| `Facilities` | `List<Facility>` | **Not directly provided** | **Gap:** partially infer from `RateplanServicesGet` or `UnitGroup.type` (`MeetingRoom`, `ParkingLot`); remainder generated locally |
| `StarRating` / `Reputation` | `float` | **Not provided by Apaleo** | Game-only / initialized locally |

*(Excluded intentionally from game domain: `companyName`, `managingDirectors`, `commercialRegisterEntry`, `taxId`, `bankAccount`, `paymentTerms`.)*

### 2.2 `RoomType` Mapping

Source: `UnitGroupItemModel` (`InventoryUnit-groupsGet`) / `UnitGroupModel` (`InventoryUnit-groupsByIdGet`).  
Filter recommendation: filter to `unitGroupTypes=BedRoom` for rentable hotel rooms (optionally inspect `MeetingRoom`/`EventSpace`/`ParkingLot` for facility hints).

| Internal Field (`RoomType`) | Type | Apaleo Source Field | Notes / Conversion |
|---|---|---|---|
| `Id` | `Guid` / `string` | Locally generated | Internal game identifier |
| `ExternalId` | `string` | `UnitGroup.id` | Preserves Apaleo unit group ID |
| `Code` | `string` | `UnitGroup.code` | Short code |
| `PropertyId` | `string` | `UnitGroup.property.id` | Links to `Property` |
| `Name` | `string` | `UnitGroupItemModel.name` or `UnitGroupModel.name[lang]` | Resolve language key if `map<string,string>` |
| `Description` | `string` | `UnitGroupItemModel.description` or `UnitGroupModel.description[lang]` | Required in schema |
| `MaxOccupancy` | `int` | `UnitGroup.maxPersons` | Nullable in `UnitGroupItemModel`, required in `UnitGroupModel`; fallback to `1` or max of member units |
| `UnitCount` | `int` | `UnitGroup.memberCount` | Snapshot reference count |
| `Rank` | `int?` | `UnitGroup.rank` | Nullable tier ordering hint (can inform `BaseQuality`) |
| `CategoryType` | `enum` | `UnitGroup.type` | `BedRoom \| MeetingRoom \| EventSpace \| ParkingLot \| Other` |
| `BedConfiguration` | `string` | **Not provided by Apaleo** | **Gap:** infer heuristically from `maxPersons`/`name` or default locally |
| `Amenities` | `List<string>` | **Not provided on UnitGroup** | **Gap:** aggregate from member `Unit.attributes[]` or assign locally |
| `BaseQuality` | `float` | **Not provided by Apaleo** | **Gap:** derive initial value from `rank` + base price tier or local balancing config |

### 2.3 `Room` Mapping

Source: `UnitItemModel` (`InventoryUnitsGet`) / `UnitModel` (`InventoryUnitsByIdGet`).  
Filter recommendation: `status=Active` (exclude archived units on initial import).

| Internal Field (`Room`) | Type | Apaleo Source Field | Notes / Conversion |
|---|---|---|---|
| `Id` | `Guid` / `string` | Locally generated | Internal game identifier |
| `ExternalId` | `string` | `Unit.id` | Preserves Apaleo unit ID |
| `PropertyId` | `string` | `Unit.property.id` | Links to `Property` |
| `RoomTypeId` | `string?` | `Unit.unitGroup.id` | Nullable in `UnitModel` — filter/handle unassigned units |
| `RoomNumber` | `string` | `Unit.name` | Apaleo unit name (e.g., `"101"`) |
| `Description` | `string` | `UnitItemModel.description` or `UnitModel.description[lang]` | Resolve language key on `ById` |
| `Capacity` | `int` | `Unit.maxPersons` | Required `int32` |
| `AttributeTags` | `List<string>` | `Unit.attributes[].name` (and `.id`) | User-defined tags (e.g., `"Balcony"`, `"Sea View"`) |
| `ConnectedRoomIds` | `List<string>` | `Unit.connectedUnits[].id` / `connectingUnit.id` | Optional connecting-room metadata |
| `InitialCleanStatus` | `enum` | `Unit.status.condition` | `Clean \| CleanToBeInspected \| Dirty` -> map to initial `Cleanliness` (e.g., 100 / 75 / 30); local sim owns afterward |
| `InitialMaintenanceState` | `enum` | `Unit.status.maintenance.type` | Nullable: `null` -> Operational; `OutOfService \| OutOfOrder \| OutOfInventory` -> initial condition/block |
| `Floor` | `int` | **Not provided by Apaleo** | **Gap:** optionally parse leading digits of `Unit.name` (e.g., `"204"` -> floor 2) as heuristic, or assign via local layout builder |
| `Cleanliness` / `MaintenanceCondition` / `QualityScore` | `float` | **Not provided as numeric scores** | Game simulation state initialized from `condition`/`maintenance` + local defaults |

### 2.4 `BasePrice` Mapping

Source: `RatePlanItemModel` (`RateplanRate-plansGet`) / `RatePlanModel` (`RateplanRate-plansByIdGet`) + `RateItemModel` (`RateplanRate-plansByIdRatesGet`).

Strategy: For each `RoomType` (`unitGroup.id`), select a representative public, non-archived, `OverNight` base rate plan (`isDerived == false` preferred, or resolve `pricingRule` if derived) and sample `RateplanRate-plansByIdRatesGet` over a reference window (e.g., next 7–30 days from import date).

| Internal Field (`BasePrice`) | Type | Apaleo Source Field | Notes / Conversion |
|---|---|---|---|
| `RoomTypeId` | `string` | `RatePlan.unitGroup.id` | Links base price to `RoomType` |
| `SourceRatePlanId` | `string` | `RatePlan.id` | Preserves source rate plan ID |
| `SourceRatePlanCode` | `string` | `RatePlan.code` | Reference code |
| `Amount` | `decimal` | `RateItemModel.price.amount` (or median/first initialized value in window) | **Gap:** `RateItemModel.price` is empty if rates were never initialized in Apaleo -> fallback to local `BaseQuality` pricing table |
| `CurrencyCode` | `string` | `RateItemModel.price.currency` (fallback `Property.currencyCode`) | ISO currency code |
| `ExtraAdultSurcharges` | `List<Surcharge>` | `RatePlan.surcharges[]` (`adults`, `type`: `Absolute`\|`Percent`, `value`) | Optional multi-occupancy price modifier |
| `IsSubjectToCityTax` | `bool` | `RatePlan.isSubjectToCityTax` | Tax calculation flag |
| `IncludedServiceIds` | `List<string>` | `RatePlan.includedServices[].service.id` | Links to imported services if enabled |
| `MinStay` / `MaxStay` | `int?` | `RateItemModel.restrictions.minLengthOfStay` / `maxLengthOfStay` | Optional initial stay restrictions |

---

## 3. Recommended Read-Only Scope List for `ApaleoHotelProvider`

Principle of least privilege: request **only** read-only scopes; never request `.manage`, `.create`, `.delete`, `admin`, or `payment-accounts.*` / `authorizations.*` / `folios.*` scopes.

### 3.1 Minimal Required Scopes (Core Import MVP)

| Scope | Operations Enabled | Why Needed |
|---|---|---|
| *(none — authenticated client)* | `InventoryPropertiesGet`, `InventoryPropertiesByIdGet` | Discover and load property details |
| `unitgroups.read` | `InventoryUnit-groupsGet`, `InventoryUnit-groupsByIdGet` | Load room types (`RoomType`) |
| `units.read` | `InventoryUnitsGet`, `InventoryUnitsByIdGet` | Load physical rooms (`Room`), attributes, and initial condition |
| `rateplans.read` | `RateplanRate-plansGet`, `RateplanRate-plansByIdGet` | Identify rate plans per room type |
| `rates.read` | `RateplanRate-plansByIdRatesGet` | Read nightly prices for `BasePrice` initialization |

### 3.2 Optional / Useful Read-Only Scopes (Extended Discovery)

| Scope | Operations Enabled | Why Useful |
|---|---|---|
| `unitattributes.read` | `InventoryUnit-attributesGet` | Load full account catalog of room attribute definitions |
| `services.read` | `RateplanServicesGet`, `RateplanServicesByIdGet` | Import real add-on services (breakfast, parking, spa) |
| `settings.read` | `SettingsPropertiesByIdGet`, `SettingsPropertiesByPropertyIdTime-slice-definitionsGet`, `SettingsCity-taxGet`, `SettingsLanguagesGet` | Check-in/out times, city tax configuration, account languages |
| `maintenances.read` | `OperationsMaintenancesGet` | Import scheduled room maintenance windows |
| `availability.read` | `AvailabilityUnit-groupsGet`, `AvailabilityUnitsGet`, `AvailabilityServicesGet` | Optional initial availability/occupancy snapshot |
| `offers.read` | `BookingOffersGet`, `BookingRate-plan-offersGet` | Optional pre-calculated stay pricing including taxes/services |
| `setup.read` | `SettingsMarket-segmentsGet` *(plus covers `unitgroups.read`, `units.read`, `unitattributes.read`, `rateplans.read`, `services.read`, `settings.read`)* | Broad setup read scope if preferred over granular scopes; omit if keeping strictly minimal |
| `reports.read` *(Investigate)* | `ReportsReportsProperty-performanceGet` | Optional historical ADR / RevPAR / occupancy benchmarking |
| `reservations.read` *(Investigate)* | `BookingReservationsGet`, `BookingReservationsByIdGet` | **Only** if calibrating initial demand without PII; omit for MVP to avoid exposing guest PII |
