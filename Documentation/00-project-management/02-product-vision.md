# Product Vision — Hotelium

**Document type:** Product vision  
**Status:** Proposed (individual user decisions marked Confirmed)  
**Version:** 0.1  
**Last updated:** 2026-12-24  
**Authoritative for:** Game concept, target audience, pillars, differentiators, and design principles.  
**Related:** [00-documentation-index.md](./00-documentation-index.md) · [03-game-design-document.md](./03-game-design-document.md) · [04-scope-and-requirements.md](./04-scope-and-requirements.md)

---

## 1. Concept

**Hotelium** is a single-player Windows hotel-management tycoon built in Unity/C#.

It combines **Mad Games Tycoon 2** hands-on spatial management — a god-view isometric camera, grid-based room building, hiring staff, and running daily operations — with **Big Ambitions** business depth: clean KPI dashboards, loans, marketing campaigns, and long-term expansion into additional properties. (**Confirmed**)

Every save begins from **real hotel property data imported from Apaleo** (property identity, location, currency, room categories, and unit inventory), while **all guests, reservations, staff, finances, and operations are fictional and simulated locally**. (**Confirmed**)

Visuals are intentionally **low-poly / primitive** and are **not** a development priority; legibility and tight simulation feedback come first. (**Confirmed**)

---

## 2. Target Audience

| Audience | Profile | What Hooks Them |
|---|---|---|
| **Primary — Systems Tycoon Players** | Play *Mad Games Tycoon 2*, *Big Ambitions*, *Software Inc.*, *Two Point* on Windows PC (Steam target). | Floor-layout optimization, P&L tuning, clear bottlenecks, compounding growth from cash flow and loans. |
| **Secondary — Hospitality Enthusiasts** | Hotel managers, students, or curious travelers. | Authentic hospitality metrics (ADR, RevPAR, Occupancy, Night Audit) anchored to real properties with zero real-world risk. |

*Status: Proposed (aligned with Foundation §1.1 platform target).*

---

## 3. Product Pillars

1. **Real Properties, Fictional Operations** (`Confirmed`)  
   Start from genuine Apaleo hotel inventory and run a risk-free local business simulation. Never write back to real PMS data or process real bookings/payments.
2. **Spatial Tycoon Floorplate** (`Confirmed`)  
   Lay out Reception, Guest Rooms, Corridors, Housekeeping, and Staff Rooms on a grid from an isometric god-view camera. Room adjacency and reachability drive real operational throughput.
3. **Transparent Business Dashboards** (`Confirmed`)  
   Surface real hotel economics — Occupancy, ADR, RevPAR, daily P&L, cash runway, loan obligations, and marketing ROI — cleanly in *Big Ambitions*-style business views.
4. **Deterministic, Local-First Simulation** (`Confirmed`)  
   Seeded, testable simulation independent of rendering and playable offline once property data is cached locally.

---

## 4. Key Differentiators

| Aspect | Generic Hotel Tycoons | Real PMS Software | Hotelium |
|---|---|---|---|
| Starting property | Fictional preset hotels | Real property data | Real Apaleo property seed (`Confirmed`) |
| Spatial building | Decorative or heavy 3D | None | Fast MGT2-style grid layout affecting ops (`Confirmed`) |
| Hospitality metrics | Often arcade money only | Full accounting complexity | Actionable ADR, RevPAR, Occupancy, P&L (`Proposed`) |
| Risk & data safety | Fictional | Live business impact | Fictional local ops; zero PII/writes (`Confirmed`) |
| Offline play | Yes | Rarely | Yes, after initial property import (`Confirmed`) |
| AI flavor (later) | Scripted only | None | Optional non-authoritative LLM dialogue/reviews (`Confirmed` principle; `Pending` post-MVP) |

---

## 5. Visual & UX Direction

- **Camera:** God-view isometric 3D camera (pan, zoom, snap/free rotate). (`Confirmed`)
- **Art bar:** Low-poly / primitive colored blocks with clean room labels and floor icons. Zero investment in photorealism during vertical slice. (`Confirmed`)
- **Information overlays:** Toggleable visual tints for Room State (`Clean`, `Dirty`, `Occupied`, `Out of Order`, `Disconnected`), Staff State, and Foot-Traffic / Cleanliness warnings. (`Proposed`)
- **UI tone:** Crisp management dashboard inspired by *Big Ambitions* — tables, sparklines, KPI cards, and actionable warnings over diegetic clutter. (`Confirmed` feel / `Proposed` layout)

---

## 6. Design Principles

1. **Every room tile matters.** Layout is not cosmetic: unlinked rooms cannot sell, missing housekeeping slows turnaround, missing staff rooms drain morale. (`Proposed`)
2. **Expose the math.** When occupancy drops or cash bleeds, dashboards pinpoint why (price vs value, dirty rooms, low morale, under-staffing). (`Proposed`)
3. **Low-poly speed, high simulation integrity.** Spend effort on deterministic systems and UX clarity before visual polish. (`Confirmed`)
4. **Thin vertical slice first.** Ship a playable end-to-end hotel loop (import → build → hire → run days → borrow/market → profit or go bankrupt) before expanding to restaurants, extra floors, or portfolios. (`Confirmed`)
5. **External services never own game truth.** Apaleo seeds properties; optional future LLMs generate flavor text. Neither can block an active save or alter ledger balances. (`Confirmed`)
6. **Zero real-world side effects.** No booking creation, no payment processing, no personal guest data import. (`Confirmed`)

---

## 7. Non-Goals

- Not a real PMS replacement or operational dashboard for live hoteliers. (`Confirmed`)
- No multiplayer, leaderboards, or online player economy. (`Confirmed`)
- No real-world guest bookings, payment processing, or customer PII. (`Confirmed`)
- No photorealistic interiors, bespoke character rigs, or AAA shaders. (`Confirmed`)
- No autonomous LLM-controlled staff or financial decisions. (`Confirmed`)

---

## 8. Open Decisions

| Question | Status | Owner |
|---|---|---|
| Apaleo terms/licensing for displaying real property data in a commercial Steam release | Pending | Product / Discovery (`01-discovery/03-data-source-analysis.md`) |
| Should imported properties start on an empty floor grid or with pre-placed rooms? | Pending | User (see `03-game-design-document.md` §13) |
| Target retail pricing & early-access roadmap | Pending | User |
