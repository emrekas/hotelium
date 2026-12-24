# Glossary — Hotelium

**Document type:** Shared vocabulary  
**Status:** Proposed (Apaleo PMS terms verified against `docs/api/`)  
**Version:** 0.1  
**Last updated:** 2026-12-24  
**Authoritative for:** Shared game, hospitality/KPI, Apaleo/PMS, and architecture terminology.  
**Related:** [00-documentation-index.md](./00-documentation-index.md) · [03-game-design-document.md](./03-game-design-document.md) · [04-scope-and-requirements.md](./04-scope-and-requirements.md)

> **Acronym warning:** **ADR** means *Average Daily Rate* in hospitality/gameplay dashboards and *Architecture Decision Record* in engineering docs. Always disambiguate when context is mixed.

---

## 1. Property, Inventory & PMS Terms

| Term | Definition | Source / Status |
|---|---|---|
| **Property** | A single hotel site being managed. In Apaleo (`PropertyModel`), holds `id`, `code`, localized `name`/`description`, `location`, `timeZone`, `currencyCode`, and `status` (`Test` or `Live`). In Hotelium, real properties are extended locally with fictional game stats (reputation, cash, layout). | Verified (`docs/api/schemas/inventory/PropertyModel.md`) |
| **Unit** | An individual physical, rentable room inside a property (Apaleo `UnitModel`: `id`, `name`, `unitGroup`, `maxPersons`, `status`, `isArchived`). Mapped 1:1 to sellable guest rooms placed on the grid where available. | Verified (`docs/api/schemas/inventory/UnitModel.md`) |
| **Unit Group** | A category/type of rentable units sharing capacity and rank (Apaleo `UnitGroupModel`: `code`, `name`, `maxPersons`, `memberCount`, `rank`, `type`: `BedRoom \| MeetingRoom \| EventSpace \| ParkingLot \| Other`). Serves as the source for Hotelium Room Type blueprints. | Verified (`docs/api/schemas/inventory/UnitGroupModel.md`) |
| **Room Type** | Hotelium's player-facing guest-room blueprint category (e.g., Standard Single, Standard Double, Family Room, Deluxe Room, Suite), mapped from Apaleo `UnitGroup` records. | Proposed |
| **Non-Rentable / Operational Room** | Support space placed on the build grid that generates no direct room revenue but enables operations: Reception, Corridor, Housekeeping Room, Staff Room (and Restaurant post-MVP). Never synced to Apaleo. | Confirmed |
| **Rate Plan** | A commercial pricing configuration attached to a Unit Group (Apaleo `RatePlanModel`: `minGuaranteeType`, `cancellationPolicy`, `noShowPolicy`, `channelCodes`, `isDerived`, `surcharges`, `restrictions`). Vertical slice simplifies to one nightly rate slider per Room Type. | Verified (`docs/api/schemas/rateplan/RatePlanModel.md`) |
| **Time Slice / Time Slice Definition** | The billable stay interval for a property (Apaleo `TimeSliceDefinitionModel`: `template`: `OverNight \| DayUse`, `checkInTime`, `checkOutTime`). Governs Hotelium's daily check-in/check-out cadence. | Verified (`docs/api/schemas/settings/TimeSliceDefinitionModel.md`) |
| **Reservation** | A single guest stay contract for a room type / unit over arrival–departure dates (Apaleo `ReservationModel` statuses: `Confirmed \| InHouse \| CheckedOut \| Canceled \| NoShow`). Strictly fictional and local in Hotelium. | Verified (`docs/api/schemas/booking/ReservationModel.md`) |
| **Booking** | In Apaleo, the parent wrapper containing one or more Reservations sharing a booker/payment context. Hotelium vertical slice treats 1 booking = 1 reservation. | Verified (`docs/api/index.md`) |
| **Folio** | The itemized financial bill attached to a reservation, booking, external debtor, or house account (Apaleo `FolioModel`: `charges`, `transitoryCharges`, `allowances`, `balance`, `status`: `Open \| Closed \| ClosedWithInvoice`). Simulated locally in Hotelium. | Verified (`docs/api/schemas/finance/FolioModel.md`) |
| **Charge / Allowance / City Tax** | A posted revenue line on a folio (*Charge*), a credit/discount offsetting a charge (*Allowance*), or a local municipal lodging levy (*City Tax*). | Verified (`docs/api/index.md`) |
| **Unit Condition** | Physical housekeeping state of a unit (Apaleo `UnitStatusModel.condition`: `Clean \| CleanToBeInspected \| Dirty`). Vertical slice uses `Clean` and `Dirty` directly (`CleanToBeInspected` deferred). | Verified (`docs/api/schemas/inventory/UnitStatusModel.md`) |
| **Maintenance Type** | Severity of a room maintenance block (Apaleo `UnitMaintenanceModel.type`): `OutOfService` (minor repair, still sellable), `OutOfOrder` (major fault, unsellable but stays in House Count), `OutOfInventory` (construction/closed, excluded from House Count). | Verified (`docs/api/schemas/inventory/UnitMaintenanceModel.md`) |
| **House Count** | Total physically existing units in the property excluding `OutOfInventory` units (`PropertyPerformanceReportModel.houseCount`). | Verified (`docs/api/schemas/reports/PropertyPerformanceReportModel.md`) |
| **Night Audit** | End-of-day hotel rollover (00:00 game clock; Apaleo `OperationsNight-auditPut`) that posts room charges, expenses, and snapshots daily KPIs (Occupancy, ADR, RevPAR). | Verified (`docs/api/index.md`) |
| **PMS (Property Management System)** | Software hotels use to manage inventory, rates, reservations, front desk, housekeeping, and billing. Apaleo is the external PMS supplying read-only real property data; Hotelium contains a lightweight local fictional PMS. | Confirmed |
| **Local PMS** | Hotelium's internal offline implementation of the subset of PMS capabilities needed for fictional gameplay (reservations, availability, folios, housekeeping, ledger). | Confirmed |
| **Channel Code** | Distribution source of a reservation (e.g., `Direct`, `BookingCom`, `Expedia`). Post-MVP concept for OTA commissions. | Verified (`docs/api/schemas/booking/ReservationModel.md`) |

---

## 2. Hospitality KPIs & Financial Terms

| Term | Formula / Definition | Source / Status |
|---|---|---|
| **Occupancy (%)** | Percentage of sellable rooms occupied/sold: `soldCount / (houseCount - outOfOrderCount) × 100`. | Verified (`PropertyPerformanceReportModel`) |
| **ADR (Average Daily Rate)** | Average revenue earned per sold room night: `Room Revenue / Sold Room Nights`. Note Apaleo distinguishes `grossAdr` (tax-inclusive) and `netAdr` (tax-exclusive). | Verified (`PropertyPerformanceReportModel`) |
| **RevPAR (Revenue Per Available Room)** | Revenue earned per *available* room (including empty ones): `Room Revenue / Available Rooms`, equivalent to `ADR × (Occupancy % / 100)`. Primary measure of combined pricing + occupancy effectiveness. | Verified (`PropertyPerformanceReportModel`) |
| **P&L (Profit & Loss)** | Daily or monthly financial summary comparing Revenues against Operating Expenses to show Operating Profit, alongside CapEx and Debt Service. | Proposed |
| **OpEx (Operating Expense)** | Recurring costs of running the hotel: salaries, utilities, cleaning supplies, repairs, marketing. | Proposed |
| **CapEx (Capital Expenditure)** | One-time investment costs such as room construction, fixture kits, and grid expansions (offset by demolish refunds). | Proposed |
| **Operating Profit** | `Total Revenue - OpEx` (excludes CapEx and loan principal). Core measure of business health (analogous to simplified GOP). | Proposed |
| **Cash Runway** | Estimated days until cash hits €0 at the current rolling net daily cash burn rate. | Proposed |
| **Overdraft Zone** | State where cash is below `€0` but above the `-€5,000` bankruptcy threshold. Triggers warning banner and 14-day grace countdown. | Proposed |
| **Bankruptcy** | Lose condition triggered when Cash `< -€5,000` or Cash `< €0` for 14 consecutive in-game days without an eligible loan. | Proposed |
| **Turned-Away Demand** | Guest inquiries lost because no matching connected, clean/bookable room was available for the requested stay dates. | Proposed |
| **LOS (Length of Stay)** | Number of consecutive nights in a reservation. | Proposed |
| **No-Show** | Confirmed reservation whose guest never checks in during the arrival window. | Verified (`ReservationModel.status`) |
| **Walk-In** | Guest arriving directly at Reception seeking a same-day stay without a prior reservation. | Proposed |
| **Turnaround Time** | Elapsed time from guest check-out (`Dirty`) until housekeeping returns the room to `Clean` and sellable again. | Proposed |

---

## 3. Game Design & Tycoon Terms

| Term | Definition | Source / Status |
|---|---|---|
| **Vertical Slice** | First thin, end-to-end playable Windows build proving real Apaleo import, grid building, staff loop, P&L/loans/marketing, save/load, progression, and bankruptcy using primitive visuals. | Confirmed |
| **Build Mode** | Interactive isometric grid mode for zoning rectangular rooms, placing doors, and demolishing spaces. | Confirmed |
| **Grid Tile** | Single square building unit on the floorplate (e.g., starter 20 × 16 grid). | Proposed |
| **Connectivity Validation** | Rule verifying every non-corridor room has a Door connected via Corridor tiles to Entrance/Reception before it can accept bookings or function properly. | Proposed |
| **Guest Segment** | Archetype of generated fictional guest sharing stay habits, budget, price sensitivity, and service expectations (7 segments: Business, Tourist, Family, Event, Luxury, Budget, Long-stay). | Confirmed (Foundation §7.2) |
| **Price Elasticity** | Sensitivity of a guest segment's booking probability to changes in `PlayerRate / SegmentFairPrice`. | Proposed |
| **Reputation Score** | Rolling 0–100 hotel perception metric updated at check-out via EMA; drives demand multiplier, loan/tier unlocks, and Star Rating (1.0–5.0). | Proposed |
| **Stay Satisfaction** | Per-check-out 0–100 score combining Cleanliness (30%), Room Quality (20%), Check-in Speed (20%), Value for Money (20%), and Facilities (10%). | Proposed |
| **Skill / Morale / Fatigue** | Core staff stats: **Skill** (1–100) drives task speed & wage; **Morale** (0–100) prevents resignation & slowdowns; **Fatigue** (0–100) rises on task and resets in the Staff Room. | Proposed |
| **Progression Tier** | Milestone-based unlock gate (Tier 1–3 vertical slice; Tier 4–5 post-MVP) opening room types, larger loans, marketing campaigns, and grid expansion. | Proposed |
| **Marketing Campaign** | Daily-billed demand-boosting toggle (Local Listings, City Ads, Travel Campaigns). | Proposed |
| **Time Controls** | Player simulation speed buttons: `Pause (0×)`, `1×`, `2×`, `4×`. | Confirmed |

---

## 4. Architecture & Technical Terms

| Term | Definition | Source / Status |
|---|---|---|
| **ADR (Architecture Decision Record)** | Short versioned markdown record documenting an important architectural choice, alternatives, and consequences. Distinct from *Average Daily Rate*. | Confirmed (Lifecycle Rule 3) |
| **Provider Abstraction** | Internal interface separating game domain logic from external data sources so Apaleo and the Local PMS are swappable without altering rules. | Confirmed (Foundation §5) |
| **Apaleo Adapter** | Infrastructure module translating Apaleo OpenAPI responses into internal game domain models (read-only). | Confirmed (Foundation §5) |
| **Deterministic Simulation** | Property guaranteeing identical inputs (save state, player commands, RNG seed) produce identical outcomes independent of frame rate or rendering. | Confirmed (Foundation §12.4) |
| **Seeded RNG** | Pseudo-random number generator initialized from a saved seed so guest demand and events replay identically across tests and reloads. | Confirmed (Foundation §12.4) |
| **Append-Only Ledger** | Immutable financial transaction log; corrections append compensating entries rather than mutating history. | Confirmed (Foundation §10.4) |
| **Headless Simulation** | Running domain and simulation ticks in automated tests (NUnit) without launching Unity graphics or GameObjects. | Confirmed (Foundation §16) |
| **PII (Personally Identifiable Information)** | Real individuals' personal details (names, emails, passports, payment cards). Strictly excluded from Hotelium saves. | Confirmed |
| **LLM (Large Language Model)** | Optional future AI service for non-authoritative guest/employee dialogue and flavor text. Never owns financial or simulation truth. | Confirmed (Foundation §13) |
