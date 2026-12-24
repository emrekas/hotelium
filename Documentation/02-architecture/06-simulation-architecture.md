# Simulation Architecture — Hotelium

**Document type:** Deterministic simulation engine design  
**Status:** Proposed (speed labels & determinism principles Confirmed)  
**Version:** 0.1  
**Last updated:** 2026-12-24  
**Authoritative for:** Game clock, speed controls, event scheduler, seeded RNG streams, per-tick system update order, spatial pathfinding cache, Unity decoupling, and performance budgets in `Hotelium.Simulation`.  
**Related:** [03-game-design-document.md](../00-project-management/03-game-design-document.md) · [02-domain-model.md](./02-domain-model.md) · [ADR-011](./07-technical-decisions/ADR-011-deterministic-simulation-engine.md)

---

## 1. Core Principles

1. **Zero engine/wall-clock coupling (`NFR-001`, `NFR-002`):** `Hotelium.Simulation` never references `UnityEngine`, `Time.deltaTime`, `DateTime.Now`, `Environment.TickCount`, or `System.Random`.
2. **Discrete fixed ticks:** Time advances exclusively in exact integer **1 game-minute ticks**.
3. **Byte-for-byte reproducibility (`FR-063`):** Identical `(SaveState, BalanceConfig, RngStates, CommandLog)` produces identical state, ledger sum, and `SimulationStateHash` across Windows/Linux, `net8.0` CoreCLR, and Unity Mono/IL2CPP.

---

## 2. Simulation Clock & Speed Controls

### Time Representation
- Canonical clock counter: **`long TotalGameMinutes`** (`0` = Day 1, `00:00`).
- Derived calendar helpers (pure arithmetic — no `DateOnly`/`TimeOnly` in `netstandard2.1`):
  - `DayIndex = (int)(TotalGameMinutes / 1440)` (UI displays `Day = DayIndex + 1`).
  - `MinuteOfDay = (int)(TotalGameMinutes % 1440)` (`0..1439`, e.g., `07:00 = 420`, `11:00 = 660`, `15:00 = 900`, `22:00 = 1320`).
  - `DayOfWeek = DayIndex % 7` (`0` = Mon .. `6` = Sun).
  - `New game starts at Day 1, 07:00` (`TotalGameMinutes = 420`) so the player immediately sees the morning operational window (configurable in `BalanceConfig`).

### Speed Mapping (`GDD §9` — labels `Confirmed`, durations `Proposed`)

| Enum Value | UI Label | Real Seconds / Day | Game Minutes / Real Second | Real Seconds / 1-Min Tick |
|---|---|---:|---:|---:|
| `Paused` | `Pause` (`0×`) | Frozen | `0` | — |
| `Normal1x` | `1×` | `120 s` (`5 s / hr`) | `12` | `0.0833 s` |
| `Fast2x` | `2×` | `60 s` (`2.5 s / hr`) | `24` | `0.0417 s` |
| `VeryFast4x` | `4×` | `30 s` (`1.25 s / hr`) | `48` | `0.0208 s` |

### Decoupling from Unity Frame Rate

Unity's `SimulationHost.Update()` calls `Advance(Time.deltaTime)` on `SimulationEngine`:

```csharp
public sealed class SimulationEngine
{
    public const int MinutesPerDay = 1440;
    public const float MaxRealDeltaSeconds = 0.25f;   // clamp alt-tab / window-drag spikes
    public const int MaxTicksPerAdvanceCall = 120;    // frame-hitch protection (Unity mode)

    // Real-time driver (called by Unity Update() or timed test)
    public TickBatchResult Advance(float deltaRealSeconds);

    // Deterministic headless driver (called by NUnit tests / replay harness)
    public TickBatchResult AdvanceTicks(int tickCount);
    public TickBatchResult AdvanceDays(int days) => AdvanceTicks(days * MinutesPerDay);
}
```

- An internal `double _realTimeAccumulator` (clamped on pause/bankruptcy) drains exact tick slices of `1.0 / GameMinutesPerRealSecond`.
- **Rendering interpolation:** Between ticks, Unity presentation smoothly interpolates staff capsules from `CurrentTile` to `NextTile` using `MoveProgress` (`0..1`) + accumulator alpha (`accumulator / tickDuration`), keeping 60+ FPS visual fluidity even at `1×`.
- **Freeze on Bankruptcy / Pause:** If `Speed == Paused` or `Hotel.IsBankrupt`, `Advance(dt)` executes `0` ticks immediately.

---

## 3. Deterministic Event Scheduler (`MinHeapPriorityQueue`)

Because `netstandard2.1` lacks `System.Collections.Generic.PriorityQueue`, `Hotelium.Simulation.Scheduling` implements a compact, allocation-light **`MinHeapPriorityQueue<ScheduledEvent>`**.

- **Ordering key:** `(long ExecuteAtGameMinute, long SequenceId)`.
  - `SequenceId` increments monotonically (`nextEventSequenceId++`) on every enqueue and is saved in JSON.
  - Ties at the same minute **always** fire in exact FIFO insertion order — never unstable heap order!
- **Scheduled Event Types (`ScheduledEventType`):**

| Event | Cadence / Trigger | Payload |
|---|---|---|
| `NightAudit` | Daily at `00:00` (auto-rescheduled `+1440 min`) | `DayIndex` |
| `DailyDemandRoll` | Daily at `06:00` (generates day's inquiry arrival times & schedules `GuestInquiryArrival` events) | `DayIndex` |
| `GuestInquiryArrival` | Spread across `08:00–20:00` via `DemandStream` | `GuestSegment` seed hints |
| `CheckOutWindowStart` | Daily at `property.CheckOutTime - 4h` (default `07:00`) | `DayIndex` |
| `CheckInArrival` | Scheduled on arrival day within `[CheckInTime, 22:00]` | `ReservationId` |
| `ReservationNoShowCheck` | Arrival day `23:30` (if still `Confirmed`, mark `NoShow`) | `ReservationId` |
| `CandidatePoolRefresh` | Every `7` days at `08:00` | `DayIndex` |
| `MonthlyCycle` | Every `30` days (`DayIndex > 0 && DayIndex % 30 == 0`) at `00:05` | `MonthIndex` |

> **Why `00:05` for `MonthlyCycle`?** Guarantees Day 30's `NightAudit` (`00:00`) has already posted Day 30 revenue/expenses before monthly payroll settlement, loan installments, and Tier profitable-month evaluation run!

---

## 4. Seeded RNG Streams (`Pcg32RandomStream`)

`System.Random` is **not guaranteed** to produce identical sequences across .NET runtimes (Mono vs CoreCLR). Therefore `Hotelium.Simulation.Randomness` implements a pure-C# **PCG32** (`ulong state`, `ulong inc`) generator implementing `IRandomStream`:

```csharp
public interface IRandomStream
{
    uint NextUInt32();
    int NextInt(int minInclusive, int maxExclusive);
    double NextDouble();                  // [0.0, 1.0)
    int NextPoisson(double lambda);       // deterministic Knuth algorithm (capped safely)
    RngStreamState CaptureState();        // { ulong State, ulong Increment }
    void RestoreState(RngStreamState s);
}
```

### Independent Named Streams (Derived via `SplitMix64(masterSeed + streamSalt)`)

| Stream | Used By | Why Isolated |
|---|---|---|
| `demand` | Daily inquiry volume (`NextPoisson`), segment selection, booking conversion roll | Recruiting staff or room wear never alters guest arrivals |
| `guest` | Guest display name, party size, LOS, preference tags | Cosmetic/guest variation stays decoupled from demand counts |
| `staff` | Candidate pool names, skill roll, salary variance | Clicking "Refresh Candidates" never perturbs demand or weather |
| `maintenance` | Per-stay wear variance, breakdown rolls | Maintenance tweaks don't shift reservations |
| `event` | Post-MVP dynamic market events / weather | Reserved so future events don't break existing test seeds |

Saving/restoring serializes each stream's exact `(State, Increment)` as decimal strings (`05-data-architecture.md §4`), ensuring mid-day save/reload reproduces exact future rolls (`FR-063`).

---

## 5. System Update Order (Per 1-Minute Tick)

Every `ISimulationSystem` runs in a **fixed deterministic array order** inside `SimulationEngine.StepOneMinute()`:

```text
Tick N (TotalGameMinutes++)
  │
  ├─ 1. ScheduledEventDispatchSystem
  │     Pop & execute all events with ExecuteAtGameMinute <= now (in key order).
  │     Generates NightAudit / MonthlyCycle / CandidateRefresh / Inquiry triggers.
  │
  ├─ 2. MarketAndDemandSystem
  │     Process queued guest inquiries -> compute EffectiveDemand & conversion P(book)
  │     -> select matching Unit -> create Confirmed Reservation (or increment TurnedAway).
  │
  ├─ 3. ReservationLifecycleSystem
  │     Open CheckOut tasks for departing InHouse stays;
  │     Open CheckIn tasks when arriving Confirmed guests reach Reception;
  │     Mark unarrived reservations NoShow at 23:30; track queue wait minutes.
  │
  ├─ 4. RoomMaintenanceSystem
  │     Tick wear accumulation on occupied stays; roll breakdowns;
  │     Transition OutOfService / OutOfOrder; create repair OperationalTasks;
  │     Recompute Unit.IsBookable if grid topology or maintenance changed.
  │
  ├─ 5. EmployeeAiAndTaskSystem
  │     Update active shifts; apply Fatigue/Morale rules (Staff Room bonus / missing penalty);
  │     Assign idle staff via deterministic utility score (priority -> distance -> EmployeeId);
  │     Advance Walking progress along cached grid path;
  │     Advance Working progress (with Skill, Morale<40, Fatigue>80, HK-room modifiers);
  │     Execute task completion side effects (Clean, CheckIn, CheckOut, Repair).
  │
  ├─ 6. EconomyAndAuditSystem
  │     On NightAudit: post room-night charges for InHouse stays, daily utilities,
  │       marketing spend, compute Occ%/ADR/RevPAR/CashRunway, append DailyFinancialSnapshot.
  │     On MonthlyCycle: charge payroll, deduct loan principal + declining-balance interest,
  │       record ProfitableMonth if 30-day OpProfit > 0.
  │
  ├─ 7. ReputationAndProgressionSystem
  │     Process completed Stay check-outs -> StaySatisfaction -> Reputation EMA -> StarRating
  │       -> templated GuestReview;
  │     Track daily employee low-morale streaks (warn Day 3, resign Day 7);
  │     Evaluate Progression Tier 1..3 unlock thresholds;
  │     Evaluate Overdraft grace counter (Day 14) & hard limit (-€5,000) -> Bankruptcy.
  │
  └─ 8. DomainEventDispatchSystem
        Drain accumulated IDomainEvent queue in FIFO order to Application/Presentation bus.
```

> **Tie-breaking rule:** Whenever any system iterates entities (e.g., employees choosing tasks, assigning units, checking resignations), iterate sorted by stable entity ID / creation order — **never** unsorted `Dictionary` enumeration order.

---

## 6. Spatial Grid Pathfinding Cache

- Single-floor starter grid is `20 × 16` (`320` tiles; `28 × 20 = 560` after Tier 3 expansion).
- `GridNavigationService` caches:
  1. **Connectivity mask** (BFS from `EntranceTile` through `Reception` + `Corridor` tiles to every room `DoorPlacement`) — sets `PlacedRoom.IsConnectedToReception` (`FR-013`).
  2. **Shortest path cache** keyed by `(GridCoord from, GridCoord to, int TopologyVersion)` via simple BFS (zero allocations beyond small pooled buffers).
- Cache invalidates strictly when `FloorGrid.TopologyVersion` increments (`PlaceRoom`, `DemolishRoom`, `ExpandGrid`) — **not** every tick!

---

## 7. Performance Budget (`NFR-003`)

Target scenario: **50 built rooms**, **100 active agents** (guests + staff), **30 simulated days = 43,200 ticks**, mid-range Windows PC.

| Metric | Budget | Notes |
|---|---|---|
| Headless 30-day sim (`net8.0`, Release) | **`< 2,000 ms`** (`< 0.046 ms / tick`) | Enforced by benchmark test in `Hotelium.Tests.Simulation` |
| Unity main-thread sim CPU at `4×` (60 FPS) | **`< 0.5 ms / frame`** (avg `0.8` ticks/frame, burst max `4`) | Leaves `> 15 ms` for rendering/UI |
| Steady-state heap allocation per idle tick | **`0`–`256` bytes** | Avoid LINQ closures in hot `StepOneMinute()` loops; reuse scratch lists |
| Grid connectivity + pathfinding rebuild | **`< 1 ms`** on `28 × 20` grid | Runs only on build/demolish/expand |
| Save snapshot capture + JSON serialize | **`< 50 ms`** (`NFR-006`: `< 1,000 ms`) | Full 30-day hotel save typically `< 200 KB` |

---

## 8. Determinism Verification (`SimulationStateHash`)

`SimulationStateHasher` computes a canonical SHA-256 digest over:
- `TotalGameMinutes`, `Ledger.Transactions` (ordered), `Ledger.CurrentBalance`, `Units` (sorted by ID), `Reservations` (sorted by ID), `Employees` (sorted by ID), `Reputation.Score`, and all 5 `RngStreamState` values.

Mandatory CI test (`WP-03`):
1. Run 30 days with seed `42` → record `hashA`.
2. Run 10 days with seed `42`, serialize to JSON, deserialize fresh engine, run 20 more days → record `hashB`.
3. Assert **`hashA == hashB`** and **`Ledger.Transactions.Sum == CashBalance`**.
