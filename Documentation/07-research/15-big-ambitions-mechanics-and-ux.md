# Big Ambitions — Mechanics & UX Research

**Document type:** External-game research report
**Status:** Complete
**Version:** 1.0
**Last updated:** 2026-12-25
**Purpose:** Extract concrete mechanics, onboarding structure, automation loops, and UX lessons from Big Ambitions (Hovgaard Games, Steam app `1331550`) and map them onto Hotelium.
**Related:** [01-mad-games-tycoon-2-mechanics-and-ux.md](01-mad-games-tycoon-2-mechanics-and-ux.md), [17-game-feel-transformation-roadmap.md](17-game-feel-transformation-roadmap.md), [00-action-plan-and-priorities.md](00-action-plan-and-priorities.md)

---

## 1. Core Loop & Steam Guide `2956335422`

Reference guide: *"A Little Guidance for your Big Ambitions"* (https://steamcommunity.com/sharedfiles/filedetails/?id=2956335422) — covers early-access fundamentals including 60-day taxes, happiness, employee demand rules, HQ supply chains, and spreadsheet planning.

Big Ambitions' macro loop turns survival into earned empire automation:

1. **Empty Start & Day Job:** Start broke in a rented apartment with zero operating business.
2. **First Loan & Small Venue:** Borrow starter capital (e.g., \$15k), lease a small space (`<= 75m²`), buy fixtures and opening stock.
3. **Manual Operations:** Run the first shift yourself—feel every bottleneck (stockouts, queues, dirt, shift gaps).
4. **Hire & Schedule Staff:** Take a management course, recruit workers, assign weekly shifts in `BizMan`.
5. **Multi-Unit Growth:** Open additional venues, hit cash thresholds, replace ad-hoc work with repeatable templates.
6. **HQ & Logistics Automation:** Unlock Headquarters, build desk+chair+PC workstations, hire HQ managers (HR, Purchasing, Logistics) with **Minimum Stock Amount** thresholds.

Key lesson for Hotelium: **automation only feels rewarding if players first touch the problem manually.** Dropping players into an already-running, fully staffed hotel skips the entire emotional arc.

---

## 2. Uncle Fred Mission Chain (Pacing Hook)

Uncle Fred's narrative checklist prevents "sandbox paralysis" by keeping one clear next carrot pinned at all times, grouped into Bronze / Silver / Gold milestones:

| Phase | Big Ambitions Milestone | Pacing Role |
|---|---|---|
| P1 (Survival) | Rent apt -> sleep -> groceries -> work shift (\$300) | Teach basic interaction & cash flow |
| P2 (First Shop) | \$15k loan -> lease tiny shop -> buy fixtures & stock -> open | Create ownership & first profit spike |
| P3 (Delegation) | Management course -> recruit -> schedule cashier -> add cleaning/drinks | Teach staffing, maintenance, and ops bottlenecks |
| P4 (Scale) | Cash targets -> bigger venues -> warehouse & HQ setup | Bridge small-shop survival to corporate automation |

Design takeaway: **Show one active objective at a time with a short mentor tip, live `current / target` bar, quick-jump button, and click-to-claim reward.** Claiming cash + prestige immediately unlocks the next step (and lets already-met steps chain smoothly).

---

## 3. `BizMan` UI Patterns

- **Weekly Shift Schedule Grid:** Configure opening hours per location and assign staff to workstations in weekly blocks. Mid-week hour/contract edits raise **red warning flags** until Monday reset so players immediately spot broken coverage.
- **Employee Trait Demands & Training:** Traits enforce real scheduling constraints (part-time vs full-time, 4/5-day week, free weekends, no morning/evening/night/cleaning shifts, minimum owner/cleanliness/morale thresholds). Training lifts skill (0–100%) but **unassigns the worker**; idle post-training staff lose morale rapidly.
- **Stock & Insights:** 7-day sales history, red/orange pricing demand warnings, capacity/satisfaction breakdown ("Insights"), and proactive low-stock alerts.

---

## 4. HQ Managers & Earned Automation

- **Unlock Gate:** Business School HQ course -> lease office -> designate type `Headquarters` -> place Computer Workstations (Office Desk + Chair + PC/Laptop). Staff must be seated and on shift for rules to execute.
- **Manager Pipeline:**
  - **HR Manager:** auto-hires and replaces resigning/missing shift workers.
  - **Purchasing Agent:** places recurring importer-to-warehouse restock orders.
  - **Logistics Manager:** runs overnight warehouse-to-store deliveries using **Minimum Stock Amount** rules (restock whenever venue stock `<= threshold`, sized to 3–7 days of sales), backed by assigned drivers/trucks.

---

## 5. Interior Furnishing & Bottleneck UX

- **Controls:** Dedicated Interior Designer mode with `RMB` rotate (45°/90°), `ALT` smooth free-placement, and `RMB` recolor on placed items.
- **Bottleneck Capacity Rule:** Hourly customer throughput is capped by the **lowest-capacity essential fixture** (e.g., registers, check-in desks, shelves, seating). Adding beds means nothing if reception or housekeeping chokes.
- **Interior Score Blend:** Visual walls/floors + ambient music/speakers + staff uniforms + cleanliness + required utility props (bins, seating, amenities).
- **Scaling Tools:** Blueprints (Steam Workshop: https://steamcommunity.com/app/1331550/workshop/) and overnight **Interior Installation Firms** (e.g., Kingdom Office, Kristian Badhood) convert manual decorating into fast mid/late-game expansion.

---

## 6. Steam Review Lessons — Copy vs. Avoid

Source: https://store.steampowered.com/app/1331550

| Copy | Avoid |
|---|---|
| Hands-on-to-delegation arc (manual pain -> earned automation) | Tedious early box-hauling, driving, and parking chores |
| Blueprints and overnight install firms for late-game scaling | Intrusive eat/sleep/shower personal life-sim meters |
| Clear `BizMan` analytics, coverage alerts, and Insights breakdowns | Menu fatigue lacking bulk actions (mass pricing / scheduling) |
| Transparent bottleneck limits tying fixtures directly to throughput | Opaque supply-chain breaks that silently halt revenue |
| Pinned mentor objectives removing early-game dead air | Repetitive manual cleaning micromanagement |

---

## 7. Direct Mapping to Hotelium

| Big Ambitions Idea | Hotelium Wave | Concrete Implementation |
|---|---|---|
| Empty start + Uncle Fred Bronze/Silver/Gold mission chain | **Wave J** | Default to `EmptyGridWithStarterStub`; pinned 10-step `MentorMissionCardView` with live progress, action shortcut, and click-to-claim cash + prestige rewards |
| Interior Designer tile placement + rotate + bottleneck readability | **Wave L** | Tile-coordinate `PlacedFurnitureItem` on `PlacedRoom`, `BuildToolController.PlaceFurniture` ghost cursor with `R` rotate, live room heatmap updates, dynamic guest anchor offsets |
| Weekly shift grid, trait demands, stock alerts | **Wave M** | Consumable linens/toiletries/catering stock in `HousekeepingRoom`, interactive weekly shift coverage grid with red understaffed warnings & demands |
| HQ room + Purchasing / HR Manager automation | **Wave M** | Unlockable `BackOffice` room (desk+chair+PC workstation); hire Purchasing Agent (`MinStock` auto-reorder) & HR Manager (auto-fill open shifts) |
| Multi-building / district progression | Post-Wave M | Move from small side-street motel to business/leisure hotel districts |

---

## 8. Source Index

- Steam Guide `2956335422` ("A Little Guidance for your Big Ambitions"): https://steamcommunity.com/sharedfiles/filedetails/?id=2956335422
- Big Ambitions Steam Store & Reviews: https://store.steampowered.com/app/1331550
- Big Ambitions Steam Workshop (Blueprints): https://steamcommunity.com/app/1331550/workshop/
