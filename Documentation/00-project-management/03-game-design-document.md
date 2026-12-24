# Game Design Document (GDD) — Hotelium

**Document type:** High-level gameplay specification (thin vertical-slice edition)  
**Status:** Proposed (Confirmed user decisions labeled inline)  
**Version:** 0.1  
**Last updated:** 2026-12-24  
**Authoritative for:** Core loop, player actions, build mode, staff, guests, pricing, reputation, finance, time controls, progression, fail state, and initial balance table.  
**Related:** [02-product-vision.md](./02-product-vision.md) · [04-scope-and-requirements.md](./04-scope-and-requirements.md) · [05-glossary.md](./05-glossary.md)

> Describes what the player experiences — not code or internal APIs. All numbers in §12 are **Proposed** starting values stored in JSON config for tuning.

---

## 1. Core Gameplay Loop

```text
Import Real Property (Apaleo)
        │
        ▼
Build Rooms on Floor Grid ──► Hire Staff & Set Rates ──► (Optional) Loan / Marketing
        │                                                       │
        └──────────────────────► Run Simulation ◄───────────────┘
                                  (Pause / 1x / 2x / 4x)
                                        │
                         Day Cycle: Guests Book → Arrive → Stay
                         → Check-Out → Clean/Maintain → Night Audit
                                        │
                                        ▼
                      Inspect P&L, KPIs & Guest Reviews
                       ├── Profit → Expand Rooms / Upgrade / Unlock
                       └── Deficit → Cut Costs / Retune Price / Borrow (or Bankrupt)
```

### Simulation Cadence (`Proposed`)

| Cadence | What Happens |
|---|---|
| **Continuous / Minute-tick** | Staff walk between tasks, clean dirty rooms, check guests in/out at Reception, repair breakdowns, rest in Staff Room; fatigue and queue wait times tick. Demand generator rolls booking inquiries across the day. |
| **Daily Cycle (Business Day)** | **00:00 Night Audit:** post room revenue charges for in-house stays, daily utilities, maintenance wear, marketing spend, and daily P&L snapshot; update occupancy/ADR/RevPAR metrics; decay/shift daily market demand.<br>**07:00–11:00 Check-out Window:** departing guests check out, settle local folios, leave reviews, and flip rooms to `Dirty` (spawning cleaning tasks).<br>**11:00–15:00 Turnover Window:** housekeepers clean `Dirty` rooms to `Clean` (optional inspection step deferred post-MVP); maintenance handles `OutOfService`/`OutOfOrder` tickets.<br>**15:00–22:00 Check-in Window:** arriving guests queue at Reception, check in to assigned `Clean` rooms (unready rooms cause wait penalties and complaints). |
| **Monthly Cycle (Every 30 Days)** | Charge full employee payroll, deduct loan principal + interest installments, re-evaluate Star Rating tier & unlock thresholds, update seasonal demand modifier, check overdue cash deficit streak. |

*Note:* Check-in/out windows align conceptually with Apaleo `TimeSliceDefinition` defaults (OverNight template). Exact times are configurable per property.

---

## 2. Player Actions

| Category | Vertical-Slice Actions | Post-MVP Actions |
|---|---|---|
| **Property** | Connect Apaleo, browse & pick property, import cached snapshot, start new game | Switch between multiple owned properties |
| **Build** | Select room blueprint, drag rectangle on grid, place door, demolish room (50% refund), toggle floor overlays | Second/multi floors, furniture-by-furniture editing, Restaurant, Conference/Spa, floor expansion |
| **Staff** | Hire from candidate list, fire, inspect skill/morale/fatigue, view assigned task | Custom shift rosters, training courses, promotions, department managers |
| **Pricing & Marketing** | Adjust nightly rate per room type, toggle marketing tier on/off | Per-date rate calendar, promo codes, derived rate plans, OTA commissions |
| **Finance** | Inspect Daily P&L & KPI dashboard, take loan, repay loan early | Tax strategies, vendor contracts, multi-property consolidated P&L |
| **Simulation** | Pause / 1x / 2x / 4x speed, manual save, load save | Event calendar interventions |

---

## 3. Build Mode (`Confirmed` core mechanic; rules `Proposed`)

### Grid & Camera
- **Camera:** God-view isometric 3D camera with WASD/edge pan, scroll zoom, and Q/E 90° rotate. (`Confirmed` style)
- **Floorplate:** Single enclosed rectangular grid sized from imported Apaleo unit count + expansion margin (default **20 × 16 tiles**, expandable later), with 1 fixed **Entrance** tile on the front wall. Low-poly / primitive colored walls, floors, and box-proxy furniture. (`Confirmed` art level / `Proposed` dimensions)
- **Interaction:** Click-and-drag rectangular zoning; right-click cancels. Player places a mandatory **Door** tile facing a Corridor (or Entrance for Reception).

### Room Types

| Room Type | Scope | Min Size (W×H) | Purpose & Rules |
|---|---|---|---|
| **Reception** | Vertical Slice | 3 × 3 | Required (at least 1). Houses front desk. Must connect to Entrance. Processes guest check-in/out queues. |
| **Corridor** | Vertical Slice | 1 × 1 (paint) | Circulation path linking Entrance, Reception, Guest Rooms, Housekeeping, and Staff Room. Zero revenue; mandatory for connectivity. |
| **Guest Rooms (by Type)** | Vertical Slice | See §12 | Rentable units generated from imported Apaleo `UnitGroup` categories (`Standard Single`, `Standard Double`, `Family Room`, `Deluxe Room`, `Suite` fallback mapping). Must connect via Corridor to Reception. |
| **Housekeeping Room** | Vertical Slice | 2 × 3 | Supply closet / base where housekeepers spawn, fetch supplies, and queue between tasks. Required to accept cleaning tasks at normal speed (without one, cleaning takes 2× longer). |
| **Staff Room** | Vertical Slice | 3 × 3 | Break room where fatigued employees recover morale & fatigue. Missing Staff Room causes double fatigue gain and morale decay. |
| **Restaurant** | **Later (Post-MVP)** | 5 × 6 | Generates F&B revenue, adds amenity satisfaction bonus, requires Restaurant Staff. Excluded from vertical slice. |

### Apaleo Import Bridge (`Proposed`)
- Imported Apaleo `UnitGroup` entries register as buildable Guest Room blueprints (mapped to Standard Single / Double / Family / Deluxe / Suite archetypes by `maxPersons`, `rank`, and name keywords).
- Each placed guest room consumes an internal `Unit` slot linked to an imported unit ID when available; building beyond imported count creates fictional expansion units (`Expansion Room #N`).
- **Open Question:** Should a new save start with an **empty floor grid** (pure MGT2 build-from-scratch) or **auto-placed starter rooms** matching imported inventory? Recommended vertical-slice default: **starter Reception + Corridor stub + optional "Auto-place imported rooms" button** (status: `Pending` user confirmation).

### Connectivity & Validation Rules
- A guest room is **Bookable** only if: (1) meets minimum tile dimensions, (2) has a valid Door connecting to a Corridor reachable from Entrance & Reception, (3) is not `OutOfOrder` / `OutOfInventory`.
- Invalid or disconnected rooms show a floating warning icon and are excluded from sellable inventory immediately.
- Demolishing a room refunds **50%** of build cost (`Proposed`). Occupied rooms cannot be demolished until checked out.

---

## 4. Staff System

### Roles

| Role | Scope | Core Duties | Bottleneck If Understaffed |
|---|---|---|---|
| **Receptionist** | Vertical Slice | Check guests in & out at Reception desk; handle walk-in inquiries. | Long check-in queues → satisfaction penalty & reputation loss. |
| **Housekeeper** | Vertical Slice | Walk to `Dirty` rooms, clean to `Clean` (consumes supplies from Housekeeping Room). | Dirty rooms miss 15:00 check-in → delayed check-in / lost bookings. |
| **Maintenance Technician** | Vertical Slice | Repair `OutOfService` wear and `OutOfOrder` breakdowns; preventative checks. | Rooms stuck `OutOfOrder` → reduced sellable inventory & bad reviews. |
| Hotel Manager | Later | Auto-tunes pricing/morale bonuses. | — |
| Restaurant Staff | Later | Serves Restaurant guests. | — |
| Security | Later | Handles noise/incident events. | — |
| Accountant | Later | Reduces loan rates / automates finance alerts. | — |

### Attributes & Mechanics (`Proposed`)
- **Skill (1–100):** Controls task speed and error/quality multiplier (Speed = `0.6 + 0.008 × Skill`, so Skill 50 = `1.0×`, Skill 100 = `1.4×`). Directly scales base salary by ±30% across Skill 20–100.
- **Morale (0–100):** Shifts daily based on wage satisfaction, Staff Room access, fatigue stress, and workload. Morale < 40 cuts task speed by 25%. Morale < 20 for **7 consecutive days** triggers resignation (with advance warning icon at day 3).
- **Fatigue (0–100):** Rises while performing tasks; resets when resting in **Staff Room** or off-shift. Fatigue > 80 forces a break or applies 30% speed penalty.
- **Scheduling (Vertical Slice):** Single auto-managed 8-hour shift rotation per employee (day coverage priority). Manual shift rosters deferred post-MVP.
- **Recruitment:** Hire from a refreshed candidate pool (3 candidates per role, refreshed every 7 days or immediately for a €100 recruiting fee).

---

## 5. Guests & Demand

### Guest Segments (from Foundation §7.2; numbers `Proposed`)

| Segment | Share (Default City Mix) | Party Size | Stay (Nights) | Price Sensitivity | Service Expectation | Preferred Room | Arrival Pattern |
|---|---|---|---|---|---|---|---|
| **Business Traveler** | 25% | 1 | 1–2 | Low (0.35) | High (0.75) | Standard Single / Deluxe | Mon–Thu spike |
| **Tourist** | 30% | 1–2 | 2–3 | Medium (0.55) | Medium (0.55) | Standard Double | Fri–Sun spike |
| **Family** | 15% | 3–4 | 3–5 | High (0.70) | Medium (0.60) | Family / Suite | Weekends & holidays |
| **Event Visitor** | 10% | 1–2 | 1–3 | Low (0.25) | Medium (0.50) | Any available | Spikes during events |
| **Luxury Traveler** | 5% | 1–2 | 2–4 | Very Low (0.15) | Very High (0.90) | Deluxe / Suite | Year-round steady |
| **Budget Traveler** | 10% | 1–2 | 1–2 | Very High (0.90) | Low (0.35) | Standard Single | Price-driven |
| **Long-stay Guest** | 5% | 1 | 7–14 | Medium (0.50) | Medium (0.50) | Standard Single / Double | Low weekday variance |

*Location / event weighting adjusts segment mix once events & seasonality land (post-vertical-slice uses baseline city mix + simple weekday/weekend curve).*

### Demand & Booking Formula (`Proposed`, aligned with Foundation §7.4)
- Daily inquiry volume is drawn deterministically (seeded Poisson distribution) from:  
  `Effective Demand = Base Demand × DayOfWeekMult × ReputationMult × MarketingMult × SeasonMult`
  - `ReputationMult`: `0.5 + (Reputation / 100)` (Reputation 50 = `1.0×`, 100 = `1.5×`, 0 = `0.5×`).
  - `DayOfWeekMult`: `1.0` weekday, `1.2` Fri–Sat (default city profile).
  - `SeasonMult`: `1.0` in vertical slice (dynamic seasonality post-MVP).
- Each arriving inquiry selects a preferred room type matching party size and checks price ratio `r = PlayerRate / SegmentFairPrice`.
  - Conversion probability falls sharply when `r > 1.0` weighted by segment `PriceSensitivity`:  
    `P(book) = clamp(1.0 - PriceSensitivity × (r - 0.85) × 1.8, 0.05, 0.98)`
- If no matching `Clean`/bookable unit exists for the requested dates, the booking is lost and logged as **"Turned Away — Full / Unready"** on the dashboard so players spot capacity bottlenecks.

---

## 6. Pricing

- Player sets **one nightly rate per Room Type** via slider or numeric input (min 0.5× base, max 2.0× base).
- Changing a rate affects **new bookings immediately**; confirmed reservations keep their booked price.
- **Value-for-Money feedback:** guests whose paid price exceeded fair value by > 25% receive a satisfaction penalty; < 85% yields a small bonus.
- *Post-MVP:* per-date rate calendars, corporate/promo codes, dynamic auto-pricing advisor, OTA channel commissions.

---

## 7. Reputation & Satisfaction

- **Guest Satisfaction (0–100)** calculated at check-out from weighted components (`Proposed`):

| Component | Weight | Driven By |
|---|---|---|
| Cleanliness | 30% | Room condition at check-in, cleaning quality/delays |
| Room Quality & Maintenance | 20% | Room tier vs expectation, absence of `OutOfService` issues |
| Check-in Speed & Service | 20% | Reception queue wait time, receptionist skill |
| Value for Money | 20% | Booked rate vs segment fair price & room quality |
| Facilities / Amenities | 10% | Presence of proper Housekeeping/Staff ops (later: Restaurant/Spa) |

- **Hotel Reputation (0–100):** Exponential moving average of recent guest check-out scores (`NewRep = 0.92 × OldRep + 0.08 × StayScore`, starting at **50**).
- **Star Rating Display:** `1.0–5.0` stars (`Stars = 1 + 4 × Reputation / 100`, capped by tier/room quality in progression later).
- **Reviews Feed (Vertical Slice):** 1–2 line templated reviews generated deterministically from the stay's lowest/highest component scores (zero LLM dependency).

---

## 8. Finance, Dashboards & Loans (*Big Ambitions* flavor)

### Accounting Rules
- **Append-only local ledger** (Foundation §10.4): every revenue, cost, loan draw, repayment, build purchase, and demolish refund appends an immutable entry.
- **Revenue:** Room nights posted at Night Audit (plus cancellation/no-show fees when applicable later).
- **Operating Expenses:** Staff payroll (accrued daily on P&L, settled cash on day 30), utilities (base + per-room), housekeeping consumables (per turnover), maintenance repairs, marketing spend (daily), loan interest & principal (day 30).
- **CapEx:** Room construction, fixture upgrades, demolish refunds (50%). Separated from operating P&L so players see both **Operating Profit** and **Net Cash Flow**.

### Business Dashboards (`Confirmed` concept / `Proposed` views)
1. **Overview KPI Bar (Always Visible):** Cash Balance, Star Rating / Reputation, Occupancy %, ADR, RevPAR, Today's Net Operating Profit, Current Day/Time.
2. **Finance & P&L Panel:** Daily / 7-day / 30-day table separating Revenue, OpEx, Operating Profit, CapEx, Debt Service, and Net Cash Flow + Cash Runway (days until €0 at current burn).
3. **Market & Pricing Panel:** Room-type rate sliders, occupancy per type, turned-away count, active marketing campaign toggle.
4. **Loans Panel:** Active debt, remaining balance, next day-30 payment, borrow buttons.

### Loan Tiers (`Proposed`)

| Loan Tier | Amount | Monthly Interest | Term | Monthly Payment (Interest + Principal) | Unlock Requirement |
|---|---|---|---|---|---|
| **Starter Credit** | €25,000 | 1.0% (12% nominal) | 30 months | €833 principal + €250 interest (declining balance) | Available from Day 1 |
| **Growth Loan** | €75,000 | 0.85% | 48 months | €1,563 principal + declining interest | Reputation ≥ 55 (3.2★+) & 1 profitable month |
| **Expansion Loan** | €200,000 | 0.70% | 60 months | €3,333 principal + declining interest | Reputation ≥ 70 (3.8★+) & 3 profitable months |

- **Max concurrent loans:** 2 (vertical slice: Starter + Growth unlocked). Early full/partial repayment allowed with zero penalty.

### Marketing Campaigns (`Proposed`)

| Campaign | Daily Cost | Demand Multiplier | Unlock |
|---|---|---|---|
| **Local Listings** | €50 / day | +15% (`1.15×`) | Day 1 |
| **City Ads** | €120 / day | +35% (`1.35×`) | Reputation ≥ 45 |
| **Travel Campaigns** | €300 / day | +70% (`1.70×`) | Reputation ≥ 65 (post-slice tunable) |

*Only one tier active at a time in vertical slice for clarity (toggle on/off, billed daily).*

---

## 9. Time Controls (`Confirmed` labels; mapping `Proposed`)

| Control | UI Label | Real-Time Mapping (`Proposed`) | Notes |
|---|---|---|---|
| Pause | `Pause` (`0×`) | Clock frozen | Build mode, pricing, hiring, and inspection remain usable while paused. |
| Normal | `1×` | 1 in-game day = 120 real seconds (5s / hour) | Comfortable for watching check-in waves & room cleaning. |
| Fast | `2×` | 1 in-game day = 60 real seconds (2.5s / hour) | Default cruising speed. |
| Very Fast | `4×` | 1 in-game day = 30 real seconds (1.25s / hour) | Fast cash accumulation / month wrap-up. |

*Note:* Replaces Foundation §12.1's draft `1x/10x/60x/240x` labels with the user-confirmed `Pause/1x/2x/4x` player controls (`1x` gameplay speed corresponds to 720× real-world clock rate). Spacebar toggles Pause; keys `1`/`2`/`3` switch speed (`Proposed`).

---

## 10. Progression & Unlocks (`Proposed`)

| Tier | Milestone Criteria | Unlocks | Scope |
|---|---|---|---|
| **Tier 1 — Startup** | Start of game | Reception, Corridor, Standard Single & Double, Housekeeping Room, Staff Room, Starter Loan, Local Listings | Vertical Slice |
| **Tier 2 — Boutique** | 8+ bookable rooms, Reputation ≥ 55, 1 profitable month (Net Op Profit > €0) | Deluxe Room & Family Room (if imported), Growth Loan, City Ads | Vertical Slice |
| **Tier 3 — City Hotel** | 14+ bookable rooms, Reputation ≥ 65, Cash ≥ €100,000 | Suite blueprint, Travel Campaigns, Floor Grid Expansion (+8×4 tiles) | Stretch / Vertical Slice End Goal |
| **Tier 4 — Upscale** | Reputation ≥ 75, 25+ rooms | Restaurant, Second Floor, Dynamic Auto-Pricing | Post-MVP |
| **Tier 5 — Flagship & Group** | Reputation ≥ 85, €500k equity | Multi-property acquisition & portfolio view | Post-MVP |

---

## 11. Fail State — Bankruptcy (`Proposed`)

- **Warning State (Amber Banner):** Cash `< €0` (overdraft zone, down to `-€5,000`). Triggers alert showing exact days remaining and quick links to Loans, Pricing, and Staff Firing.
- **Bankruptcy Trigger (Game Over):** Either condition ends the run:
  1. Cash drops below **`-€5,000`** overdraft limit (e.g., payroll or loan payment pushes deep negative), **OR**
  2. Cash remains `< €0` for **14 consecutive in-game days** with no eligible loan remaining.
- **Game Over Screen:** Shows run summary (Days Survived, Peak Rooms, Total Revenue, Best RevPAR, Peak Reputation, Cause of Failure) and 3 options: **Load Last Autosave**, **Restart Property**, **Return to Main Menu**.

---

## 12. Initial Balance Table (**Proposed**)

> All values use the imported property's currency symbol (`€` shown for EUR demo baseline; see §13 Open Questions on currency scaling). Stored externally in JSON config, never hardcoded.

### 12.1 Core Starting Numbers

| Parameter | Value | Status | Notes |
|---|---|---|---|
| Starting Cash | `€60,000` | Proposed | Covers starter hotel build (~€36,660) + ~€23,340 working capital (~2-month runway at mild loss). |
| Overdraft Limit | `-€5,000` | Proposed | Hard bankruptcy threshold. |
| Grace Period Below €0 | `14 days` | Proposed | Triggers bankruptcy if unpaid & no loan taken. |
| Starting Reputation | `50 / 100` (`3.0★`) | Proposed | Neutral starting brand perception. |
| Floor Grid Size | `20 × 16` tiles | Proposed | Single floor; expandable in Tier 3. |
| Demolish Refund | `50%` | Proposed | Prevents exploit loops while permitting layout fixes. |
| Candidate Refresh Fee | `€100` | Proposed | Auto-refreshes free every 7 days. |
| Base Daily Utilities | `€35 / day` + `€4 / built room / day` | Proposed | Fixed + scaled property overhead. |
| Cleaning Supplies Cost | `€6 / turnover` | Proposed | Charged per completed cleaning task. |
| Maintenance Repair Cost | `€12 / day` avg wear (small repair `€45`, OOO repair `€180`) | Proposed | Triggered by room use & age. |
| Base Demand (Starter City) | `5.5 inquiries / day` | Proposed | Scales up with property size/rep/marketing (~65% occ on 6 rooms). |
| Room Cleaning Base Duration | `45 in-game min` (at Skill 50) | Proposed | Doubled (90 min) without Housekeeping Room. |
| Check-in Base Duration | `10 in-game min` (at Skill 50) | Proposed | Queues accumulate if > 1 guest arrives simultaneously. |
| Payroll Settlement | Every `30 days` | Proposed | Accrued daily on P&L view. |

### 12.2 Room Build Costs & Nightly Base Prices

| Room Type | Min Size (Tiles) | Cost / Tile | Fixture Kit | Total Min Build Cost | Base Nightly Price | Slider Range | Max Guests |
|---|---|---|---|---|---|---|---|
| Corridor | 1 × 1 | €60 | €0 | €60 / tile | — | — | — |
| Reception | 3 × 3 (9) | €120 | €1,200 | €2,280 | — | — | — |
| Housekeeping Room | 2 × 3 (6) | €100 | €800 | €1,400 | — | — | — |
| Staff Room | 3 × 3 (9) | €100 | €1,000 | €1,900 | — | — | — |
| Standard Single | 3 × 4 (12) | €180 | €2,040 | €4,200 | €90 | €45–€180 | 1 |
| Standard Double | 3 × 4 (12) | €200 | €3,000 | €5,400 | €125 | €60–€250 | 2 |
| Family Room | 4 × 4 (16) | €220 | €3,800 | €7,320 | €165 | €80–€330 | 4 |
| Deluxe Room | 4 × 4 (16) | €260 | €4,040 | €8,200 | €195 | €95–€390 | 2 |
| Suite | 4 × 6 (24) | €350 | €5,100 | €13,500 | €310 | €150–€620 | 3–4 |
| Restaurant *(Later)* | 5 × 6 (30) | €250 | €8,000 | €15,500 | — | — | — |

### 12.3 Staff Salaries (at Skill 50, scales ±30% for Skill 20–100)

| Role | Monthly Salary | Daily P&L Accrual | Scope |
|---|---|---|---|
| Receptionist | €2,400 / mo | €80 / day | Vertical Slice |
| Housekeeper | €2,100 / mo | €70 / day | Vertical Slice |
| Maintenance Technician | €2,610 / mo | €87 / day | Vertical Slice |

### 12.4 Starter Hotel Sanity Check (6 Guest Rooms)
- **Starter build:** 1× Reception (€2,280) + 18 Corridor tiles (€1,080) + 1× Housekeeping (€1,400) + 1× Staff Room (€1,900) + 2× Single (€8,400) + 4× Double (€21,600) = **€36,660** (`€23,340` cash remaining).
- **Fixed + variable daily OpEx (1 Rec, 1 HK, 1 Maint, no ads, no loan):** `€80 + €70 + €87` (staff) + `€59` (utilities) + `€24` (cleaning est.) + `€12` (maint est.) ≈ **€332 / day**.
- **At 40% occ:** ~€272 rev → **-€51 / day** (pressure to adjust price / market / expand).
- **At 65% occ:** ~€442 rev → **+€110 / day** (~€3,300 / mo profit).
- **At 85% occ:** ~€578 rev → **+€238 / day** (~€7,140 / mo profit).

---

## 13. Open Questions

| # | Question | Default Proposal | Status |
|---|---|---|---|
| 1 | Should imported Apaleo properties launch on an **empty floor grid** (player builds everything) or **pre-placed starter rooms**? | Empty grid + starter Entrance + optional "Auto-place imported rooms" button | Confirmed (ADR-017) |
| 2 | Should non-EUR properties (USD, GBP, CHF, etc.) display raw game numbers in their currency symbol (1:1) or convert via FX? | Display imported `currencyCode` symbol 1:1 in vertical slice | Confirmed (ADR-017) |
| 3 | Should room cleaning include an intermediate `CleanToBeInspected` state (as in Apaleo `UnitStatusModel`)? | Skip in vertical slice (`Dirty` → `Clean` directly); add inspection post-MVP | Confirmed (ADR-017) |
| 4 | Should `OverNight` check-in/out hours come directly from Apaleo `TimeSliceDefinition` when available? | Use imported check-in/out times if present, else default 15:00 / 11:00 | Pending |
| 5 | What happens when a player hires no Maintenance Technician? | Rooms degrade slower? No — rooms still wear and get stuck `OutOfOrder` until hired or emergency contractor fee paid (`€250` instant fix button — Proposed!) | Pending |
