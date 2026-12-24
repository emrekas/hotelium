# Staff AI, Scheduling & Automation — Research for Hotelium

Web research (Dec 2026): Two Point Hospital (TPH), Mad Games Tycoon 2 (MGT2), Prison Architect 2 (PA2), Hotel Architect, real-world hotel ops, plus AI-engineering sources.

## 1. Shifts, Zoning & Priorities

| Game | Mechanic | Takeaway |
|---|---|---|
| TPH/TPM | Room×staff toggle grid; new hires default to all qualified rooms; player restricts per role | Grid UI is genre standard; defaults must be smart |
| TPM | Break-threshold setting per staff; default ~40% too low → staff work till miserable (Steam complaints) | Expose tunable break thresholds |
| PA2 | **Regime** = hourly daily blocks (when), **Permissions** = zone access (where), **Room Labour** = staff counts per room (how many) | Split when/where/how-many; inefficient regime order = wasted walking |
| MGT2 | Global dials: break count, pressure, crunch, motivation-recharge source | 3–4 global settings beat per-employee micro |
| TPH community | "Priority work area" ask: staff work highest-priority qualified room first when contested | Per-zone priority ordering |
| Theme Hospital | Policy: Tiredness% before resting (default 60%, best 30–40%) | Rest triggers = tunable policy |
| Hotel Architect | Cleaner priority: normal/mid-clean/repair; applies after current job | Changes take effect at job boundaries |

**Rules:** default = work everywhere qualified, player restricts via matrix; separable axes when/where/how-many/priority; schedule changes apply between jobs, never mid-task.

## 2. Fatigue, Stress, Morale, Raises, Training

| Game | Loop | Numbers |
|---|---|---|
| Theme Hospital | Happiness <50% → angry → asks raise; restore >75% → calms. Tiredness hurts happiness from 30% | Monthly fair-wage check: underpaid = mood loss; ~10% one-off bonus fixes dips without wage ratchet |
| TPH | Morale = avg happiness → effectiveness + longer before breaks. Raise until green face; overpay wastes money. Traits fixed (Grumpy). Promotion letter: modest vs ludicrous raise; cap Rank 5 | Morale gates break frequency → throughput mechanic |
| TPC/TPM | Energy bar; overwork plummets optimism. Quit threat = ~2-min timer overhead. Pay satisfaction 5 bands; "Satisfy All" → Fair | Escalation: unhappy → demand → quit timer → quit; needs visible diagnostics |
| MGT2 | Motivation drains on work; recovers via staff room; environment quality slows drain | Motivation = studio-wide resource |
| Hotel Architect | Endurance (+30% energy), Burnout Prevention (+50% energy, −20% speed), Rapid Breaks, Leadership (+15% aura), Rule by Fear (+15% speed, −7.5% mood), Longevity (freeze retirement) — $200–400 | Skills = automation upgrade track |
| Old-Town-Hotel | Hire a real 2nd housekeeper (wages) or DIY at half speed | "You are the bottleneck" fallback keeps solo play alive |

**Rules:** chain fatigue/stress → happiness → effectiveness+break frequency → throughput → guests; one visible morale scalar + energy bar suffices; raises with green-face bands, one-off bonuses, avoid permanent ratchets; training costs real staff-time (TPH: 240 Training Units ≈ pull a staffer, or hire temp) making it a scheduling decision; quit escalation needs timer + diagnostics.

## 3. Hotel Roles & Staff-to-Room Ratios

**Real-world (Cornell via tumihospitality.com):**
- Housekeeping: **13–14 guestrooms per attendant per shift**; luxury full-service ~1:1 staff:room; limited-service 100 rooms ≈ 15–20 staff.
- Front desk sized to check-in/out **peaks**, not averages.
- Pipeline: checkout 11:00 → clean → inspect → fix → release → next guest; target **ready within 2h of departure**; sim scale 420 rooms @70% occupancy. Full clean ≈45min, tidy ≈20min (DECA).

**Roles:**

| Role | Automates | Pattern |
|---|---|---|
| Receptionist | Check-in queue, ~5 arrivals/shift | Queue-throughput |
| Housekeeper | Room turnover; floor zones w/ return-to-lobby fallback | Coverage-limit |
| Maintenance | Repair tickets (1/shift); easiest to underhire | Reactive |
| Porter/bell | Luggage; 0–3 headcount, shift-switchable | Support |
| Chef/waiter/bar | F&B loop | Optional expansion |

Idle-hotel pattern: each staff = **role definition + efficiency stat (upgradable) + coverage limit** (units before next hire). Sizing: rooms×occupancy÷rooms-per-attendant + public areas + laundry + supervisors + leave headroom.

## 4. Preventing AI Stalls & Pathing Deadlocks

| Failure | Fix (source) |
|---|---|
| Stale cached paths | Re-validate route 1 tile ahead each step; blocked → re-route, never stall; rebuild occupancy map per tick (incremental updates leave ghost blockers) |
| Endless retry of impossible work | Failure lockout (~10s no-retry per item); jobs as **toil lists** with per-step precondition checks; failure releases reservations + exponential backoff to cap |
| Mutual reservation deadlock | Acquire reservations in global stable-ID order (no cycles) or allow higher-priority preemption; never end a job holding a reservation — last toil "releases" |
| Idle NPC w/ work pending | Invariant test: no idle NPC while reachable, unreserved, eligible job exists; reserve item AND destination atomically |
| Unreachable allocation | O(1) nav-graph reachability pre-check; pathfind only on new destination/blocked path, never per-step |
| Wedged agents | Recovery ladder: state correction → behavior restart → full reset; protect held items; redirect repeat-offender containers |
| Crowded gridlock | Independent A* + wait/reservation; on wait-cycle force one "critical unit" to diverge locally (MAPD, ICAPS 2008) |
| Ghost tiles | Standing NPCs = pathfinding cost (e.g. 12), not blockers; recompute-on-block every 0.2s; walker pushes through rather than freezing all |
| Starvation/unfairness | Scheduler aging; task weighting by consequence; venue-wide Hungarian assignment > greedy per-NPC once >10 staff |
| No urgency | Calendar urgency: content-declared time windows boost work-kind priority, shown in UI ("12 days left") |

## 5. Hotelium Upgrades

| # | Upgrade | From | Pri |
|---|---|---|---|
| U1 | Room×staff grid, smart "all qualified" default | TPH | High |
| U2 | Regime hourly blocks + zone permissions + per-room staff quotas | PA2 | High |
| U3 | Coverage limits (receptionist 5 arrivals/shift; housekeeper per Cornell ratio) | seeles/Cornell | High |
| U4 | Energy bar + morale scalar; effectiveness & break freq scale with both; quit-escalation timer | TH/TPH/TPM | High |
| U5 | Room state machine dirty→cleaning→inspect→ready, 2h SLA | cube4tec | High |
| U6 | Scheduler hardening per §4 checklist | deepholm/bugnet | High |
| U7 | Training as staff-time cost + energy skills (Endurance, Rapid Breaks) | TPH/HotelArch | Med |
| U8 | Raise bands w/ green-face feedback; one-off bonuses | TH/TPM | Med |
| U9 | Configurable break thresholds + global dials (pressure, crunch) | MGT2/TPM | Med |
| U10 | Staffing advisor surfacing current bottleneck | HotelArch wiki | Med |
| U11 | Per-floor cleaner zones, lobby fallback | JP hotel game | Low |
| U12 | Late-game assignment optimizer (>10 staff) | Nivalis | Low |

## Sources

- two-point-hospital.fandom.com/wiki/Staff — TPH assignment grid; gamespew.com/2018/09 — room assignment workflow
- paradoxinteractive.com PA2 Feature Highlight #5 — Regime/Permissions/Room Labour; game.lhg100.com Prison Architect guide — sample regime, idling bugs
- steamcommunity.com/app/2185060 (TPM break thresholds); /app/535930 (TPH zoning, priority-work-area ask)
- strategywiki.org/wiki/Theme_Hospital/Staff — happiness/raise/tiredness thresholds; beforeiplay.com Theme Hospital — tiredness 30–40%
- thegamer.com TPH raise/morale guide; vg247.com TPH morale & training (Training Units, promotions); gamerant.com TPM quitting, TPC happiness, TPH training/promote
- gameplay.tips MGT2 Employee Happiness — motivation settings
- gamehypes.com Hotel Architect staff-training feature — skill table/costs; hotelarchitect.wiki staff-roles-guide
- seeles.ai hotel management game hiring/staff roles — role shift-cost table
- anysweb.co.jp hotel-management — floor-based cleaners, training levels, shift switching
- hospitalitytourism.pressbooks.sunycreate.cloud Ch.4 Lodging Ops; tumihospitality.com/how-to-staff-a-hotel — Cornell 13–14 ratio
- cube4tec.com hotel housekeeping simulation — pipeline, 2h SLA, 420 rooms; deca.ca Lui VBC guidebook — clean 45/tidy 20min
- unitysourcecode.hashnode.dev idle hotel tycoon systems — role/efficiency/coverage; github.com/wsq94317/Old-Town-Hotel — headcount-as-decision
- blog.rubenwardy.com/2022/07 game-ai-for-colonists — reservations, lockouts, reachability
- github.com/sterium-ai/deepholm colonist-ai.md — toil lists, backoff, invariants, calendar urgency
- dumbgamelab.com PC Bang customer AI devlog — ghost blockers, NPC-as-cost
- bugnet.io agent task deadlock — ordered reservation/preemption; cdn.aaai.org ICAPS08-047.pdf — MAPD deadlock
- nexusmods.com/schedule1/mods/1474 — recovery ladder; /nivalisnights/mods/141 — Hungarian optimizer