# Game Design Document (GDD) — Hotelium

Single-player Windows hotel tycoon (Unity/C#). Links: [04-scope-and-requirements.md](./04-scope-and-requirements.md) · [05-glossary.md](./05-glossary.md) · [04-integration-and-data.md](../02-architecture/04-integration-and-data.md) · [05-decisions.md](../02-architecture/05-decisions.md) · [00-active-roadmap.md](../07-research/00-active-roadmap.md).

> Authoritative tuning lives in [`config/balance.json`](../../config/balance.json) and [`config/calendar.json`](../../config/calendar.json).

## 1. Vision & Pillars
- **Concept:** *Mad Games Tycoon 2* isometric grid management + *Big Ambitions* business dashboards, loans, marketing, and expansion. Starts from real Apaleo property inventory; guests, reservations, staff, and finances are fictional local simulation.
- **Audience:** Primary — PC/Steam systems tycoon players (*MGT2*, *Big Ambitions*, *Software Inc.*, *Two Point*). Secondary — hospitality managers/students/enthusiasts wanting risk-free real KPIs (ADR, RevPAR, Occupancy, Night Audit).
- **4 Pillars:** (1) Real properties, fictional ops (read-only Apaleo, zero writes/PII); (2) Spatial floorplate (adjacency/connectivity drive throughput); (3) Transparent dashboards (expose math & bottlenecks); (4) Deterministic, local-first sim (headless, seeded, offline after import).
- **Principles:** Every tile matters · Expose the math · Stylized low-poly readability over photorealism · External services never own game truth · Zero real-world side effects.
- **Non-Goals:** Live PMS replacement · Multiplayer/leaderboards · Real bookings, payments, or PII · AAA photorealism · Authoritative LLM control.

## 2. Core Loop & Cadence
`Import Property -> Build/Link Rooms & Floors -> Research Tech & Pick Concept -> Hire Staff & Set Rates (+ Loan/Marketing) -> Run (Pause/1x/2x/4x or +1 Day): Book -> Arrive -> Stay -> Check-Out -> Clean/Inspect/Repair -> Night Audit -> Executive Decisions -> Expand Globally`.
- **Day-by-day pacing (internal 1-min MinHeap preserved):** Tycoon players run at `6.0s/day` (`1×`), `3.0s/day` (`2×`), `1.5s/day` (`4×`), or manual `+1 Day` (`N`), with `Day N · Weekday · Month D` calendar HUD and calm daylight lighting (no strobe cycling). The deterministic 1-minute MinHeap still drives all arrivals, tasks, weather, and Night Audit ticks identically.
- **Daily milestones:** **00:00 Night Audit** (revenue, ancillary F&B/Spa, utilities, wear, marketing, R&D day tick, branch dividends, P&L, Occ/ADR/RevPAR, macro/rival tick) · **07:00–11:00 Check-out** (settle folio, review, `Dirty` + clean task) · **11:00–15:00 Turnover** (clean/inspect/repair) · **15:00–22:00 Check-in** (queue at Reception; unready rooms penalize satisfaction). Check-in/out times use imported `TimeSliceDefinition` (`OverNight`), default `15:00`/`11:00`.
- **Monthly (30 days):** Settle accrued payroll and loan installments; evaluate Star Rating, tiers, seasonal curve, overdraft grace streak.

## 3. Player Actions & Shipped Status
| Area | Shipped (Vertical Slice + Waves A–J) | Upcoming / Deferred |
|---|---|---|
| Property | Apaleo read-only import/cache, `LocalDemo` (`DEMO-MUC`/`DEMO-BRS`), empty-grid + `AutoPlacer` (`ADR-017`), 8-country World Map & lossless 3D branch switching | Franchise licensing, rival buyouts |
| Build | Drag-rect zoning, door placement, 50% demolish refund, templates/undo, Tier 3 expansion, overlays, F1–F5 multi-floor + `Elevator` shafts, `Restaurant`/`Spa` (R&D-gated) | Curved walls, rooftop bars/penthouses; tile furniture juice (Wave L) |
| Staff | 3 roles, skill/morale/fatigue, global policy dials, break/resign loop | Weekly shift grid & HQ managers (Wave M); Manager/Security/Accountant/Restaurant |
| Market | Room-type rate slider, marketing toggle, macro cycles, calendar, AI rivals (3/country), 6 Hotel Concepts, Executive Decision Cards | Per-date rate calendar, OTA commissions, Events/Group Blocks (Wave K) |
| Ops/Feel | Procedural audio + ducking, weather FX/climate/holidays, inspections, incidents, renovation, mentor missions (Waves F–J), 18-node R&D Tree | Steamworks cloud/achievements, optional LLM flavor reviews, IPO/awards |
| Finance | KPI bar, Daily/7d/30d P&L, loans/early repay, bankruptcy modal, `Pause/1x/2x/4x`, atomic JSON saves | Tax strategies, vendor contracts |

## 4. Build Mode & Rooms
- **Camera/Grid:** Isometric god-view (WASD/edge pan, scroll zoom, Q/E 90° rotate). Starter `20×16` grid (`+8×4` at Tier 3) with 1 Entrance, expanding vertically across **Floors `F1–F5`** (`FloorHeight = 3.2m`, cutaway switcher `▲ / F1..F5 / ▼` + `[+ FN]`). Right-click cancels. Mandatory Door facing Corridor/Elevator (or Entrance for Reception).
- **Decisions (`ADR-017`):** Empty floorplate + optional auto-place button; imported `currencyCode` shown 1:1 (no FX conversion).
- **Room Types:** `Reception` (3×3, ≥1, front desk) · `Corridor` (1×1, circulation) · `Elevator` (vertical shaft, R&D `arch_floor_2`, auto-extends onto new floors) · `Guest Rooms` (mapped from `UnitGroup`: Single/Double/Family/Deluxe/Suite; extra builds create fictional expansion units) · `Housekeeping Room` (2×3; missing doubles clean time) · `Staff Room` (3×3; missing doubles fatigue & decays morale) · `Restaurant` (5×6, R&D `amenity_restaurant`) · `Spa` (R&D `amenity_spa`).
- **Bookable:** Min size + Door linked via 3D floor-aware BFS (`Entrance -> Reception -> Corridor/Elevator -> Door`) + not `OutOfOrder`/`OutOfInventory`. Unreachable rooms flag warning and leave inventory. Demolish refunds 50% (occupied blocked).

## 5. Staff System
| Role | Duties | Understaffed Penalty |
|---|---|---|
| Receptionist | Check-in/out, walk-ins | Long queues → service/rep drop |
| Housekeeper | Clean `Dirty` rooms (supplies from HK room) | Missed 15:00 check-in → delays/lost stays |
| Maintenance Tech | Fix `OutOfService`/`OutOfOrder` faults | Rooms stuck unsellable → lost rev/reviews |

- **Skill (1–100):** Speed `0.6 + 0.008 × Skill` (50=`1.0×`, 100=`1.4×`); salary ±30% across 20–100.
- **Morale (0–100):** `<40` cuts speed 25%; `<20` for 7 consecutive days resigns (warning day 3).
- **Fatigue (0–100):** Rises on task, resets in Staff Room/off-shift; `>80` forces break or 30% slowdown.
- **Hiring:** 3 candidates/role, free refresh every 7 days or paid instant refresh (`config/balance.json`). Policy edits apply between jobs.

## 6. Guests, Demand & Pricing
| Segment | Share | Party | Nights | Price Sens. | Expect. | Room Pref. | Pattern |
|---|---|---|---|---|---|---|---|
| Business | 25% | 1 | 1–2 | 0.35 | 0.75 | Single/Deluxe | Mon–Thu |
| Tourist | 30% | 1–2 | 2–3 | 0.55 | 0.55 | Double | Fri–Sun |
| Family | 15% | 3–4 | 3–5 | 0.70 | 0.60 | Family/Suite | Weekends/holidays |
| Event | 10% | 1–2 | 1–3 | 0.25 | 0.50 | Any | Event spikes |
| Luxury | 5% | 1–2 | 2–4 | 0.15 | 0.90 | Deluxe/Suite | Steady |
| Budget | 10% | 1–2 | 1–2 | 0.90 | 0.35 | Single | Price-driven |
| Long-stay | 5% | 1 | 7–14 | 0.50 | 0.50 | Single/Double | Flat |

- **Demand (seeded Poisson):** `BaseDemand × DayOfWeek × Reputation × Marketing × Season × Weather × Macro × Rival` (`Reputation = 0.5 + Rep/100`).
- **Elasticity:** `r = PlayerRate / SegmentFairPrice`; `P(book) = clamp(1.0 - PriceSensitivity × (r - 0.85) × 1.8, 0.05, 0.98)`.
- **Pricing:** 1 slider/room type (`0.5×–2.0×` base). Applies immediately to new bookings; confirmed stays keep locked rate. Paid `>1.25×` fair hurts satisfaction; `<0.85×` adds bonus. Unfulfilled demand logs **Turned Away**.

## 7. Satisfaction, Reputation & Shipped Wave F–I Systems
- **Stay Satisfaction (0–100):** Cleanliness 30% · Room Quality/Maint 20% · Check-in/Service 20% · Value 20% · Facilities 10%.
- **Reputation & Stars:** EMA `NewRep = 0.92 × OldRep + 0.08 × StayScore` (start `50`). Stars = `1 + 4 × Rep / 100` (`1.0–5.0★`). Deterministic templated reviews grounded in top/bottom drivers (zero LLM).
- **Shipped Waves F–I:** Procedural audio + ducking (`Presentation/Audio`) · Weather FX & climate/holiday demand (`WeatherFxController`, `config/calendar.json`) · AI rival hotels (`RivalCompetitionSystem`) · Macro economic cycles & compliance (`MacroAndComplianceSystem`) · Undercover inspections, incidents, recovery & renovation (`IncidentSystem`, `RoomMaintenanceSystem`) · Mentor missions (`MentorMissionSystem`, Wave J).

## 8. Finance, Loans & Marketing
- **Append-only ledger:** `sum(entries) == Cash`. Separates Operating Profit (`Rev - OpEx`), CapEx (builds, upgrades, 50% refunds), and Debt Service.
- **Dashboards:** KPI Bar (Cash, Stars/Rep, Occ %, ADR, RevPAR, Op Profit, Day/Time) · Finance/P&L (Daily/7d/30d + Runway) · Market/Pricing (sliders, turned-away, rivals, marketing) · Loans · Staff · Reviews.
- **Loans** (max 2 concurrent, zero early-repay penalty): **Starter** (Day 1) · **Growth** (Rep ≥ 55, 1 profitable mo) · **Expansion** (Rep ≥ 70, 3 profitable mo).
- **Marketing** (1 active, billed daily): **Local Listings** (Day 1) · **City Ads** (Rep ≥ 45) · **Travel Campaigns** (Rep ≥ 65).

## 9. Speeds, Progression, R&D & Bankruptcy
- **Speeds:** `Pause (0×)` (`Space`) · `1×` (`6.0s/day`) · `2×` (`3.0s/day`) · `4×` (`1.5s/day`) · manual **`+1 Day`** (`N`); keys `1`/`2`/`3`. Calm daylight lighting avoids strobe flicker while preserving 1-minute deterministic MinHeap scheduling.
- **R&D Tree (5 tracks, 18 nodes, hard-gated):** *Architecture & Verticality*, *Hotel Concepts & Types*, *Amenities & Guest Experience*, *Operations & Automation*, and *Global Expansion Licenses*. Advances 1 day/Night Audit (+1 bonus day every 4 days at ≥ 3.5★). Hard-gates `F2–F5` floors, `Elevator`, 6 Hotel Concepts, `Restaurant`/`Spa`, automation ops, and the 8-country World Map (`DE`, `FR`, `IT`, `UK`, `CH`, `US`, `JP`, `AE` with passive branch P&L/dividends and Lv 1–5 upgrades). Full tables: [04-tycoon-depth-research-floors-worldmap.md](../07-research/04-tycoon-depth-research-floors-worldmap.md).
- **Executive Decisions:** 12 handcrafted hotelier dilemma/opportunity cards spawning from Day 2 onward to drive active choices between audits.
- **Tiers:** **T1 Startup** (Day 1: Reception, Corridor, Single/Double, HK, Staff, Starter Loan, Local Listings) · **T2 Boutique** (8+ rooms, Rep ≥ 55, 1 prof. mo: Deluxe/Family, Growth Loan, City Ads) · **T3 City Hotel** (14+ rooms, Rep ≥ 65, €100k: Suite, Travel Campaigns, `+8×4` grid) · **T4 Upscale** (Rep ≥ 75, 25+ rooms + R&D: Restaurant/Spa, multi-floor `F2–F3`, yield AI) · **T5 Flagship** (Rep ≥ 85, €500k + R&D: `F4–F5`, Grand Flagship, global multi-property empire).
- **Bankruptcy:** Amber warning `< €0`. Game Over if `< -€5,000` OR `< €0` for 14 consecutive days with no eligible loan. Options: Load Last Autosave, Restart Property, Main Menu.

## 10. Balance & Open Decisions
- **Config:** [`config/balance.json`](../../config/balance.json) (cash, overdraft, room/fixture costs, prices, salaries, utilities, loans, marketing, demand) and [`config/calendar.json`](../../config/calendar.json) (seasons, holidays, weather). Synced to `Unity/Assets/StreamingAssets/Config/`.
- **Open:** Non-`OverNight` `TimeSliceDefinition` edge cases · Emergency instant-repair fee tuning (`€250` default) · `R-04`/`R-05` commercial/Steam gates ([01-apaleo-feasibility-and-risks.md](../01-discovery/01-apaleo-feasibility-and-risks.md)).
