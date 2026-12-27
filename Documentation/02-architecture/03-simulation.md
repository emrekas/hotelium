# Simulation Architecture

Links: [Domain](./02-domain-invariants.md) · [System & Application](./01-system-and-application.md) · [ADRs](./05-decisions.md)

## Clock & Speed Controls

Discrete `1 tick = 1 game minute` (`long TotalGameMinutes`, `0`=D1 `00:00`, new game D1 `07:00`=`420`). Zero `UnityEngine`, `DateTime.Now`, `Environment.TickCount`, or `System.Random` (`NFR-001`, `NFR-002`). Derived: `DayIndex = t/1440` (UI `Day+1`), `MinuteOfDay = t%1440`, `DayOfWeek = DayIndex%7` (Mon=0).

| `SimulationSpeed` | Label | Real s/Day | Min/Real s | s/Tick |
|---|---|---:|---:|---:|
| `Paused` | `0×` | Frozen | `0` | — |
| `Normal1x` | `1×` | `120 s` | `12` | `0.0833 s` |
| `Fast2x` | `2×` | `60 s` | `24` | `0.0417 s` |
| `VeryFast4x` | `4×` | `30 s` | `48` | `0.0208 s` |

- **Accumulator & clamping:** `SimulationEngine.Advance(dt)` clamps `dt <= 0.25s` (`MaxRealDeltaSeconds`) and caps bursts at **`120` ticks/call** (`MaxTicksPerAdvanceCall`). `double _realTimeAccumulator` drains fixed slices; `0` ticks when paused/bankrupt. Tests call `AdvanceTicks(n)` / `AdvanceDays(d)`.
- **Visual interp:** Presentation interpolates agents via `MoveProgress` (`0..1`) + accumulator alpha.

## 5 Named PCG32 RNG Streams

Pure-C# `Pcg32RandomStream` (`SplitMix64(seed + salt)`), Mono/CoreCLR invariant; saved as decimal strings (`State`, `Increment`) to avoid JSON `double` loss above `2^53`.
- `demand` (Poisson volume, segment, conversion) · `guest` (names, party, LOS, prefs) · `staff` (candidates, skill, salary) · `maintenance` (wear, breakdowns) · `event` (market/weather/reserved).

## Scheduler & Tie-Breaking

`MinHeapPriorityQueue<ScheduledEvent>` keyed by **`(long ExecuteAtGameMinute, long SequenceId)`** (FIFO tie-break, persisted counter). Iterate entities by stable ID/creation order — never unsorted `Dictionary` order.
- `NightAudit` `00:00` daily · `MonthlyCycle` D30 `00:05` (post-audit) · `DailyDemandRoll` `06:00` · `GuestInquiryArrival` `08:00–20:00` · `CheckOutWindowStart` `CheckOut-4h` (`07:00`) · `CheckInArrival` `[CheckIn, 22:00]` · `ReservationNoShowCheck` `23:30` · `CandidatePoolRefresh` 7d `08:00`.

## System Update Order (`src/Hotelium.Simulation/Systems/`)

Baseline 8-step `ISimulationSystem` pipeline:
1. `ScheduledEventDispatchSystem` — pop due events (`<= now`).
2. `MarketAndDemandSystem` — inquiries, `CalendarConfig`/price conversion, assign or turn away.
3. `ReservationLifecycleSystem` — check-in/out tasks, `23:30` no-shows, wait times.
4. `RoomMaintenanceSystem` — wear, breakdowns, repair tasks, bookability sync.
5. `EmployeeAiAndTaskSystem` — shifts, morale/fatigue, task assign (priority->dist->ID), move/work (`FurnitureBonusHelper`).
6. `EconomyAndAuditSystem` — `NightAudit` KPIs/snapshot; `MonthlyCycle` payroll/loans/profitable month.
7. `ReputationAndProgressionSystem` — stay score->EMA->stars->review; morale warn D3/resign D7; tiers; overdraft D14/`-5000` bankruptcy (`INV-13`).
8. `DomainEventDispatchSystem` — drain `IDomainEvent` queue FIFO.

Additional systems in `src/Hotelium.Simulation/Systems/` *(exact slot relative to 1–8 unverified from filename inspection; check `SimulationEngine` via Serena before reordering)*: `GuestAgentSystem`, `RivalCompetitionSystem`, `MacroAndComplianceSystem`, `IncidentSystem`, `MentorMissionSystem`.

## BFS Cache, Perf Budgets & Determinism

- `GridNavigationService`: caches connectivity BFS (`Entrance->Reception->Corridor->door`) & shortest paths keyed by `(from, to, TopologyVersion)`; invalidates only on build/demolish/expand.
- **Budgets (`NFR-003`, 50 rooms, 100 agents, 30d = 43,200 ticks):** headless `< 2,000 ms` (`< 0.046 ms/tick`); Unity `4×` `< 0.5 ms/frame`; idle alloc `0–256 B` (no hot-loop LINQ); BFS rebuild (`28×20`) `< 1 ms`; save serialize `< 50 ms` (`NFR-006`: `< 1,000 ms`).
- **Hash (`SimulationStateHasher`):** SHA-256 over `TotalGameMinutes`, ordered `Ledger` txns/balance, sorted `Units`/`Reservations`/`Employees`, `Reputation.Score`, and 5 `RngStreamState`s. CI invariant: `30d uninterrupted == 10d -> save -> reload -> 20d`.
