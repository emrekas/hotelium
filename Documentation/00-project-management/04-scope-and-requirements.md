# Scope & Requirements — Hotelium

**Document type:** Requirements specification & vertical-slice boundary  
**Status:** Proposed (adapted from Lifecycle §9 per Confirmed user decisions)  
**Version:** 0.1  
**Last updated:** 2026-12-24  
**Authoritative for:** Functional requirements (`FR-xxx`), non-functional requirements (`NFR-xxx`), vertical-slice scope, and exclusions.  
**Related:** [02-product-vision.md](./02-product-vision.md) · [03-game-design-document.md](./03-game-design-document.md) · [05-glossary.md](./05-glossary.md)

---

## 1. Adaptation of Lifecycle §9 MVP Baseline

The original [Lifecycle Document §9](../../Hotel%20Tycoon%20-%20Documentation%20&%20Development%20Lifecycle.md) excluded construction, employee gameplay, and business tools. Per **Confirmed** user decisions, Hotelium's vertical slice adapts §9 to validate the **real feel of the game** (*Mad Games Tycoon 2* + *Big Ambitions* flavor) while keeping visuals primitive and systems thin:

| Capability | Lifecycle §9 Baseline | Hotelium Vertical Slice | Reason |
|---|---|---|---|
| Apaleo property import & offline cache | Included | **Included** (`Confirmed`) | Real data from the start |
| Fictional guests, reservations, check-in/out, local ledger | Included | **Included** (`Confirmed`) | Core hotel loop |
| Grid-based build mode (5 core room types, single floor) | Excluded ("complex construction") | **Included — Minimal** (`Confirmed`) | Core MGT2 feel; primitive blocks only |
| Staff (3 roles, skill/morale/fatigue, autonomous tasks) | Excluded ("advanced employee AI") | **Included — Basic** (`Confirmed`) | Needed for Reception/HK/Maint loop; utility AI only |
| Dashboards, loans, marketing, bankruptcy | Not specified | **Included — Basic** (`Confirmed`) | Core *Big Ambitions* flavor |
| Time controls (`Pause / 1x / 2x / 4x`) | Not specified | **Included** (`Confirmed`) | Standard tycoon control |
| Multi-floor, complex construction, furniture detailing | Excluded | **Excluded** (`Confirmed`) | Post-MVP |
| Restaurant / F&B, multi-property portfolios, LLM dialogue | Excluded | **Excluded** (`Confirmed`) | Post-MVP |

---

## 2. Vertical Slice / MVP Scope

A playable vertical slice succeeds when a user can complete this full loop on Windows:

1. Authenticate with Apaleo credentials (kept outside source control), browse properties, select one, and cache its property + unit-group + unit snapshot locally.
2. Start a new game offline or online from that cached property on a single-floor isometric grid using low-poly/primitive visuals.
3. Build and link **Reception**, **Corridor**, **Guest Rooms** (from imported room types), **Housekeeping Room**, and **Staff Room** with connectivity validation.
4. Hire **Receptionists**, **Housekeepers**, and **Maintenance Technicians** who autonomously run check-in/out, cleaning, repair, and rest breaks.
5. Set nightly prices per room type, toggle a marketing campaign, optionally take a Starter/Growth loan, and control time (`Pause / 1× / 2× / 4×`).
6. Watch 7-segment fictional guests generate bookings, arrive, stay, pay locally, check out, leave templated reviews, and shift Reputation.
7. Monitor Occupancy, ADR, RevPAR, Daily P&L, and Cash Runway on a business dashboard, hit a Progression Tier unlock **or** Bankruptcy fail state.
8. Save and reload the game state deterministically into versioned JSON saves, and reopen an initialized property with no internet connection.

---

## 3. Explicit Exclusions

### Permanently Out of Product Scope (`Confirmed`)
- Creating, modifying, or canceling real Apaleo reservations or inventory.
- Processing real guest payments or invoicing real entities.
- Importing real guest personal information (PII) into game saves.
- Multiplayer, co-op, or online competitive economies.
- Full Apaleo API parity or replacing a real PMS.
- Authoritative LLM control over finances, demand, or simulation state.

### Deferred Post-Vertical-Slice (`Proposed`)
- Restaurant, F&B, spa, parking, conference/event spaces.
- Multi-floor buildings, curved/custom walls, decorative furniture placement.
- Multi-property ownership and consolidated portfolio management.
- Detailed staff shift rosters, training, hiring interviews, Manager/Security/Accountant/Restaurant roles.
- Per-date pricing calendars, OTA channels/commissions, promo codes, derived rate plans.
- Dynamic real-world weather, holiday, and trade-fair event feeds.
- AI competitor hotels.
- Optional LLM-generated guest dialogue, complaints, reviews, and scenarios.
- Photorealistic 3D assets, character animations, audio polish, Steamworks achievements/cloud saves.
- Intermediate `CleanToBeInspected` housekeeping inspection workflow (see GDD §13).

---

## 4. Functional Requirements (`FR-xxx`)

> Priority: **MVP** = required for vertical slice; **Post** = deferred. Status per Governance Rule 6.

### A. Apaleo Integration & Property Import

| ID | Requirement | Pri | Status | Testable Acceptance Criterion |
|---|---|---|---|---|
| FR-001 | Player can configure/authenticate Apaleo credentials locally without committing secrets to Git. | MVP | Confirmed | Valid creds authenticate and return token; invalid creds display clear error without crashing or writing creds to repo files. |
| FR-002 | Player can browse available properties returned by Apaleo and view key metadata (name, city/country, currency, time zone). | MVP | Confirmed | Selecting "Browse Properties" lists all accessible properties with name, location, currency, and unit count where available. |
| FR-003 | Selecting a property imports its supported property details, unit groups, and physical units (read-only) into internal game models. | MVP | Confirmed | Imported snapshot contains property ID/code, name, currency, unit groups, and units mapped to internal IDs; zero write HTTP methods (`POST`/`PUT`/`PATCH`/`DELETE`) are called on Apaleo booking, finance, or inventory endpoints. |
| FR-004 | Imported property data is persisted locally as an offline cache snapshot. | MVP | Confirmed | After one successful import, disconnecting network and reopening the cached property loads identically without contacting Apaleo. |
| FR-005 | API errors (401/403/429/5xx/timeout) fail gracefully without corrupting saves or blocking offline play on cached properties. | MVP | Proposed | Simulated 401/429/timeout shows retryable user message and leaves existing versioned JSON save files checksum-intact. |
| FR-006 | All Apaleo property fields displayed in-game obey read-only local extension separation (reputation, rooms built, etc. stay local). | MVP | Confirmed | Changing game price, reputation, or room count alters only local save state; zero outbound mutation requests are emitted. |

### B. Build Mode & Floor Grid

| ID | Requirement | Pri | Status | Testable Acceptance Criterion |
|---|---|---|---|---|
| FR-010 | Player can pan, zoom, and rotate a god-view isometric camera over the hotel floorplate. | MVP | Confirmed | WASD pan, scroll zoom, and Q/E 90° rotation move smoothly within map bounds while paused or running. |
| FR-011 | Player can zone rectangular rooms on a 2D single-floor grid (20×16 starter) using primitive low-poly blocks. | MVP | Confirmed | Dragging a valid rectangle ≥ minimum room size deducts exact `tileCost × area + fixtureCost` from cash and renders the colored room block with label. |
| FR-012 | Build mode supports Reception, Corridor, Guest Rooms (per imported/mapped type), Housekeeping Room, and Staff Room. | MVP | Confirmed | All 5 categories appear in the build bar; attempting to place below minimum size or overlapping existing rooms is blocked with an inline reason. |
| FR-013 | Every non-corridor room requires a door tile facing a Corridor (or Entrance for Reception); connectivity determines bookability. | MVP | Proposed | Disconnecting a Corridor path immediately marks unreachable guest rooms with a warning icon and removes them from sellable inventory; reconnecting restores bookability. |
| FR-014 | Player can demolish unoccupied rooms and receive a 50% build-cost refund. | MVP | Proposed | Demolishing an empty room credits exact 50% refund to ledger and frees tiles; attempting to demolish an occupied room is blocked with message. |
| FR-015 | Player can toggle status overlays showing room condition (`Clean`/`Dirty`/`Occupied`/`OutOfOrder`/`Disconnected`). | MVP | Proposed | Toggling overlay changes room color tints deterministically to match current simulation room state. |
| FR-016 | Grid supports future footprint expansion upon reaching Tier 3 milestone. | MVP | Proposed | Reaching Tier 3 unlocks an expansion action that increases grid bounds by +8×4 tiles for a configured cost without breaking existing room coordinates. |

### C. Staff Management

| ID | Requirement | Pri | Status | Testable Acceptance Criterion |
|---|---|---|---|---|
| FR-020 | Player can hire and fire Receptionists, Housekeepers, and Maintenance Technicians from a refreshed candidate pool. | MVP | Proposed | Hiring removes candidate, adds employee to roster, and activates payroll accrual; firing stops future accrual and drops employee safely from active tasks (re-queueing incomplete task). |
| FR-021 | Each employee exposes Skill (1–100), Morale (0–100), Fatigue (0–100), and Salary scaled by Skill. | MVP | Proposed | Inspecting any employee displays all four stats; higher-skill employees complete identical tasks faster per formula in GDD §4. |
| FR-022 | Employees autonomously execute role tasks: Reception check-in/out, Housekeeping cleaning, Maintenance repair. | MVP | Proposed | Given queued tasks and valid paths, idle matching staff navigate to targets and advance task progress to completion with visible state transition. |
| FR-023 | Missing Housekeeping Room doubles cleaning time; missing Staff Room doubles fatigue gain and decays morale; fatigue > 80 slows/pauses work. | MVP | Proposed | Automated simulation test verifies exact duration/fatigue multipliers with vs without support rooms. |
| FR-024 | Employees with Morale < 20 for 7 consecutive days resign with a warning issued at day 3. | MVP | Proposed | Headless sim test holds Morale at 15: warning fires on day 3, resignation event fires on day 7. |

### D. Guests, Demand & Reservations

| ID | Requirement | Pri | Status | Testable Acceptance Criterion |
|---|---|---|---|---|
| FR-030 | Simulation generates fictional guests across all 7 segments defined in Foundation §7.2 using seeded stochastic demand. | MVP | Confirmed | Over 100 simulated days, all 7 segments appear in stats within expected tolerance of configured weights; identical seed yields identical arrivals. |
| FR-031 | Demand scales by day-of-week, reputation, active marketing tier, and price-to-fair-value elasticity. | MVP | Proposed | Doubling room price measurably lowers booking conversion vs baseline on same seed; activating Local Listings raises daily inquiries by ~15%. |
| FR-032 | System creates, assigns, modifies (pre-check-in), and cancels fictional reservations locally with no double-booking invariant. | MVP | Confirmed | No two active overlapping reservations can ever be assigned to the same physical room; unit tests verify overlap rejection. |
| FR-033 | Unfulfilled inquiries due to full capacity or unready/disconnected rooms are logged as "Turned Away" counts. | MVP | Proposed | With 0 bookable rooms, incoming inquiries increment the daily turned-away counter on the Market dashboard. |
| FR-034 | Guest lifecycle runs Check-in → Stay → Check-out; check-out settles local folio, flips room to `Dirty`, and spawns a cleaning task. | MVP | Confirmed | Checking out 1 guest transitions reservation to `CheckedOut`, unit to `Dirty`, appends cleaning task, and emits `GuestCheckedOut` event. |
| FR-035 | Rooms accumulate wear and trigger `OutOfService` / `OutOfOrder` maintenance tickets; an emergency paid instant-repair option exists if no technician is hired. | MVP | Proposed | After threshold stays, room spawns maintenance ticket; `OutOfOrder` removes room from availability until repaired by tech or emergency fee (`€250`). |
| FR-036 | Each check-out computes Stay Satisfaction (0–100), updates Hotel Reputation EMA, updates Star Rating (1.0–5.0), and logs a templated review. | MVP | Proposed | Check-out adds a review entry reflecting top/bottom satisfaction factors and shifts Reputation per GDD §7 formula. |

### E. Pricing & Marketing

| ID | Requirement | Pri | Status | Testable Acceptance Criterion |
|---|---|---|---|---|
| FR-040 | Player can set nightly rate per Room Type within configured slider bounds (0.5×–2.0× base). | MVP | Proposed | Changing Standard Double rate updates price for new bookings immediately without modifying already-confirmed reservations' locked price. |
| FR-041 | Player can activate/deactivate one marketing tier campaign at a time, billed daily. | MVP | Proposed | Turning on Local Listings posts €50/day expense at Night Audit and applies `1.15×` demand multiplier while active. |

### F. Finance, Dashboards, Loans & Fail State

| ID | Requirement | Pri | Status | Testable Acceptance Criterion |
|---|---|---|---|---|
| FR-050 | Every cash-affecting event writes an immutable entry to an append-only local ledger. | MVP | Confirmed | Sum of all ledger entries equals current Cash Balance exactly after every day and after build/loan/refund actions. |
| FR-051 | Night Audit (00:00) posts room revenue, utilities, marketing, and daily P&L snapshot, computing Occupancy %, ADR, and RevPAR. | MVP | Proposed | Given 6 available rooms, 3 sold at €100, Night Audit reports Occupancy 50%, ADR €100, RevPAR €50. |
| FR-052 | Always-visible KPI bar + Finance/P&L dashboard displays Cash, Star Rating, Occupancy %, ADR, RevPAR, Operating Profit, CapEx, Debt Service, and Cash Runway. | MVP | Confirmed | All metrics update within 1 day tick and reconcile 1:1 with the append-only ledger. |
| FR-053 | Player can borrow unlocked loans (Starter from Day 1; Growth/Expansion per GDD §8) and make early repayments with zero penalty. | MVP | Proposed | Taking Starter Loan credits €25,000, adds liability record, and charges monthly principal + declining-balance interest on day 30; early repayment reduces balance identically. |
| FR-054 | Monthly cycle (every 30 days) settles accrued staff payroll and loan installments. | MVP | Proposed | On Day 30, Cash drops by exact sum of active salaries + scheduled loan payments and posts corresponding ledger entries. |
| FR-055 | Cash `< €0` triggers persistent amber overdraft warning; Cash `< -€5,000` OR `< €0` for 14 consecutive days with no eligible loan triggers Bankruptcy Game Over screen. | MVP | Proposed | Automated tests trigger both bankruptcy branches and confirm Game Over displays run stats plus Load Autosave / Restart / Menu actions. |

### G. Time, Progression & Persistence

| ID | Requirement | Pri | Status | Testable Acceptance Criterion |
|---|---|---|---|---|
| FR-060 | Player can switch simulation speed between `Pause (0×)`, `1×`, `2×`, and `4×` (plus Spacebar pause toggle). | MVP | Confirmed | At `Pause`, clock freezes while build/UI works; `2×` and `4×` complete an in-game day in ~60s and ~30s (±10%) respectively. |
| FR-061 | Progression Tier milestones (Tier 1–3) automatically unlock room blueprints, loan tiers, marketing tiers, and grid expansion when criteria are met. | MVP | Proposed | Meeting Tier 2 criteria (8 rooms, Rep ≥ 55, 1 profitable month) fires notification and unlocks Deluxe Room, Growth Loan, and City Ads. |
| FR-062 | Game supports manual save, multiple save slots, and automatic daily/monthly autosave to versioned atomic local JSON files. | MVP | Confirmed | Saving writes complete domain state (property, grid, rooms, staff, guests, reservations, ledger, loans, RNG seed, clock, pending events) with no GameObject references. |
| FR-063 | Loading a save reconstructs the isometric grid, room states, staff positions/tasks, KPIs, and RNG stream identically. | MVP | Confirmed | Saving at Day 10, continuing to Day 20, reloading Day 10, and re-running to Day 20 produces identical cash balance and ledger count. |

### H. Post-MVP Placeholders

| ID | Requirement | Pri | Status |
|---|---|---|---|
| FR-070 | Restaurant & F&B room type, Restaurant Staff, and food revenue. | Post | Pending |
| FR-071 | Multi-floor construction and decorative furniture editing. | Post | Pending |
| FR-072 | Multi-property acquisition and portfolio dashboard. | Post | Pending |
| FR-073 | Optional non-authoritative LLM dialogue, complaints, and reviews (with fallback templates when offline). | Post | Pending |

---

## 5. Non-Functional Requirements (`NFR-xxx`)

| ID | Category | Requirement | Status | Verification Method |
|---|---|---|---|---|
| NFR-001 | Architecture | Core domain & simulation run completely headless with zero Unity Engine references. | Confirmed | Compile & execute NUnit simulation suite outside Unity Player loop. |
| NFR-002 | Determinism | Given identical save state, random seed, and player command log, simulation outputs identical state & ledger hash. | Confirmed | Replay unit test comparing serialized ledger hash across 2 runs of 30 days. |
| NFR-003 | Performance | Target ≥ 60 FPS at 1080p on mid-range Windows PC with 50 rooms and 100 active agents; 30-day headless sim finishes in < 2 seconds. | Proposed | Unity Profiler capture + benchmark unit test timer. |
| NFR-004 | Offline Resilience | After initial property import, gameplay launches and runs indefinitely with network disabled. | Confirmed | Launch build with offline firewall/no network; complete 7-day cycle + save/load. |
| NFR-005 | Security & Privacy | Zero API keys/credentials committed to Git or saved unencrypted in save files; zero real guest PII imported or persisted. | Confirmed | Repo scan + save-file inspection + code review. |
| NFR-006 | Save Integrity | Saves carry a schema version header, write atomically (temp + rename), and recover via latest valid autosave on corruption. | Proposed | Corrupt primary save test verifies clean fallback prompt to last valid autosave; round-trip < 1s. |
| NFR-007 | Provider Isolation | Domain and Simulation layers contain zero references to Apaleo OpenAPI/DTO classes or HTTP clients. | Confirmed | Unity asmdef dependency graph check + static import scan. |
| NFR-008 | Readability & UX | Every invalid build placement, disconnected room, low-morale risk, dirty delay, or overdraft displays a distinct icon/tooltip within 1 click. | Proposed | Manual vertical-slice playtest checklist covering each warning type. |
| NFR-009 | API Governance | Apaleo calls respect pagination and rate limits (HTTP 429 backoff); commercial use awaits terms/licensing sign-off. | Pending | Mocked 429 retry integration test + `01-discovery/03-data-source-analysis.md` sign-off. |
| NFR-010 | Configurability | All balance constants (GDD §12) load from external JSON files; domain/simulation rules achieve unit test coverage on invariants (pricing, overlap, connectivity, ledger, bankruptcy). | Proposed | Automated CI test run + verify modifying JSON changes runtime starting cash without recompile. |
