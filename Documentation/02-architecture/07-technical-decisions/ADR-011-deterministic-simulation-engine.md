# ADR-011 — Deterministic Fixed-Tick Simulation Engine

- **Status:** Proposed *(principle Accepted in Foundation `ADR-011`; reconciles Lifecycle `ADR-004`)*
- **Date:** 2026-12-24
- **Related:** [06-simulation-architecture.md](../06-simulation-architecture.md), `FR-060`, `FR-063`, `NFR-001`, `NFR-002`, `NFR-003`

## Context
Hotelium must run identically in headless NUnit tests (`net8.0`) and inside Unity 6000.7.1f1 (Mono/IL2CPP) at `Pause`, `1×`, `2×`, and `4×` speeds, and reproduce identical ledger hashes after mid-day save/reload. Relying on Unity frame deltas, `DateTime.Now`, or `System.Random` breaks determinism across frame rates and .NET runtimes. Furthermore, `netstandard2.1` omits .NET 6's `PriorityQueue<T, P>`.

## Considered Alternatives
1. **Unity `Update()`/`Coroutine`-driven simulation using `System.Random`** — fast to prototype, impossible to unit-test headlessly or replay deterministically.
2. **Fixed-tick `1 game-minute` engine with `System.Random` + `SortedSet` scheduler** — closer, but `System.Random` implementation is not guaranteed stable across Mono/CoreCLR and `SortedSet` carries extra overhead.
3. **Fixed-tick `1 game-minute` engine with pure-C# `Pcg32RandomStream` named streams + custom `MinHeapPriorityQueue` keyed by `(ExecuteAtGameMinute, SequenceId)`.**

## Decision
Build `Hotelium.Simulation` around:
- Integer `long TotalGameMinutes` clock (`1 tick = 1 game minute`), driven by `Advance(float deltaRealSeconds)` with clamped real delta (`0.25s`) and frame tick cap (`120`), plus `AdvanceTicks(int)` for headless tests.
- Pure-C# **PCG32** named independent RNG streams (`demand`, `guest`, `staff`, `maintenance`, `event`) saving exact `(ulong State, ulong Increment)` strings.
- Custom **`MinHeapPriorityQueue`** with deterministic FIFO `SequenceId` tie-breaking.
- Fixed 8-system ordered pipeline iterating entities in deterministic ID order.

## Consequences
- **Positive:** 100% reproducible saves, replays, and CI tests; immune to frame-rate spikes; isolating RNG streams keeps UI/candidate actions from perturbing demand; zero `PriorityQueue` / `DateOnly` `netstandard2.1` gaps.
- **Negative:** Requires discipline forbidding `DateTime.Now`, `System.Random`, and unsorted dictionary iteration inside `Hotelium.Simulation` (verified via tests/review).
