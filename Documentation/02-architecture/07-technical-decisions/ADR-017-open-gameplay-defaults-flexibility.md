# ADR-017 — Working Defaults & Config Hooks for Open Gameplay Questions

- **Status:** **Proposed — Requires User Approval**
- **Date:** 2026-12-24
- **Related:** [03-game-design-document.md](../../00-project-management/03-game-design-document.md) (§13), [02-domain-model.md](../02-domain-model.md), [05-data-architecture.md](../05-data-architecture.md)

## Context
Three gameplay questions remain open in GDD §13 and must not block Wave 1–2 architecture or core simulation work:
1. **New-game floor layout:** Empty build-from-scratch grid vs. auto-placed imported rooms.
2. **Non-EUR currency handling:** 1:1 display using imported `currencyCode` symbol vs. FX conversion.
3. **Housekeeping inspection step:** Skip `CleanToBeInspected` (`Dirty` → `Clean`) vs. require inspection pass.

## Decision
Adopt the GDD's recommended defaults as **configurable working assumptions** (not hardcoded constraints), allowing the user to flip any decision later with zero architecture rewrite:

1. **Start layout (`PropertyStartMode`):** Default **`EmptyGridWithStarterStub`** (empty grid + fixed `EntranceTile`), paired with a first-class **`AutoPlaceImportedRoomsCommand`** button so either play style is supported immediately.
2. **Currency (`Money` + `CurrencyDisplayMode`):** Every monetary value carries `(decimal Amount, string CurrencyCode)` with mismatch guards (`INV-03`). Vertical slice uses **`OneToOne`** (raw GDD balance numbers displayed with imported `currencyCode` symbol, e.g., `€`/`£`/`$`). A future FX scaling step plugs cleanly into `BalanceConfig` initialization without altering ledger invariants.
3. **Housekeeping inspection (`UnitCondition` + `BalanceConfig.EnableInspectionStep`):** `UnitCondition` enum includes `Clean`, `CleanToBeInspected`, and `Dirty` to match Apaleo `UnitStatusModel` cleanly in saves and mapping. Vertical slice sets **`EnableInspectionStep = false`** (`Dirty` → `Clean` directly); enabling `true` later routes cleaning completions through an inspection task.

## Consequences
- **Positive:** Unblocks Wave 1–2 parallel engineering immediately; saves and mappings remain forward-compatible regardless of final user preference.
- **Negative:** Slight extra config enum/flag surface (`~3` small options).
