# Scope & Requirements — Hotelium

Links: [03-game-design-document.md](./03-game-design-document.md) · [05-glossary.md](./05-glossary.md) · [01-apaleo-feasibility-and-risks.md](../01-discovery/01-apaleo-feasibility-and-risks.md) · [00-active-roadmap.md](../07-research/00-active-roadmap.md).

- **Permanent Exclusions:** Zero Apaleo writes · Zero real payments/invoicing/PII · Zero multiplayer/co-op/competitive economy · Zero PMS replacement · Zero authoritative LLM control over finances/demand/sim.
- **Deferred:** Restaurant/F&B, spa, parking, Events/Group Blocks (Wave K) · Multi-floor/curved walls · Multi-property portfolio · Weekly shift grid & HQ/Security/Accountant/Restaurant staff (Wave M) · Per-date rate calendar, OTA commissions, derived rates · Steamworks cloud/achievements, PKCE/auth-broker (`R-05`), optional LLM flavor text.

## Functional Requirements (`FR-001`–`FR-073`)

Statuses: **Verified** (live sandbox 2026-12-24), **Shipped** (implemented/tested), **Post** (deferred).

| ID | Pri | Status | Acceptance Criterion |
|---|---|---|---|
| FR-001 | MVP | Verified | Local creds (`session -> env -> apaleo.local.json`), zero committed secrets, clean invalid-cred error. |
| FR-002 | MVP | Verified | Browse properties (name, location, currency, TZ, test/live flag). |
| FR-003 | MVP | Verified | Read-only import (`BedRoom` groups, active units); `ReadOnlyGuardHandler` blocks non-`GET` API calls. |
| FR-004 | MVP | Verified | Atomic `PropertySnapshot` cache (v1) reloads identically offline. |
| FR-005 | MVP | Shipped | `401`/`403`/`429`/`5xx`/timeout fail gracefully with retry/backoff; saves/cache intact. |
| FR-006 | MVP | Shipped | Prices, reputation, built rooms stay strictly local; zero outbound writes. |
| FR-010 | MVP | Shipped | Isometric camera pan (WASD/edge), zoom (scroll), rotate (Q/E 90°) paused or running. |
| FR-011 | MVP | Shipped | Drag-rect room zoning deducts cost and renders blocks with labels. |
| FR-012 | MVP | Shipped | Supports Reception, Corridor, Guest Rooms, Housekeeping, Staff Room; blocks invalid size/overlap. |
| FR-013 | MVP | Shipped | Door required facing Corridor (or Entrance); disconnecting removes bookability with warning icon. |
| FR-014 | MVP | Shipped | Demolish unoccupied room refunds 50% and frees tiles; occupied blocked. |
| FR-015 | MVP | Shipped | Status overlay tints `Clean`/`Dirty`/`Occupied`/`OutOfOrder`/`Disconnected`. |
| FR-016 | MVP | Shipped | Tier 3 unlocks `+8×4` grid expansion preserving room coords. |
| FR-020 | MVP | Shipped | Hire/fire Receptionist, Housekeeper, Maint Tech; firing re-queues active tasks. |
| FR-021 | MVP | Shipped | Exposes Skill (1–100), Morale (0–100), Fatigue (0–100), skill-scaled Salary. |
| FR-022 | MVP | Shipped | Autonomous Reception, Housekeeping, and Maintenance task execution via pathing. |
| FR-023 | MVP | Shipped | Missing HK doubles clean time; missing Staff Room doubles fatigue/decays morale; fatigue `>80` slows/pauses. |
| FR-024 | MVP | Shipped | Morale `<20` warns day 3 and resigns day 7. |
| FR-030 | MVP | Shipped | 7 guest segments via seeded RNG; same seed = identical arrivals. |
| FR-031 | MVP | Shipped | Demand scales by day-of-week, rep, marketing, elasticity (+ shipped weather, macro, rivals). |
| FR-032 | MVP | Shipped | Zero double-booking overlap invariant per physical unit. |
| FR-033 | MVP | Shipped | Unfulfilled inquiries increment daily "Turned Away" counter. |
| FR-034 | MVP | Shipped | Check-in → Stay → Check-out settles folio, flips `Dirty`, spawns clean task, emits `GuestCheckedOut`. |
| FR-035 | MVP | Shipped | Wear triggers `OutOfService`/`OutOfOrder`; `OutOfOrder` blocks booking until repaired/emergency fee. |
| FR-036 | MVP | Shipped | Check-out computes Satisfaction, updates Reputation EMA & Stars (`1–5`), logs review. |
| FR-040 | MVP | Shipped | Nightly rate slider/type (`0.5×–2.0×`) applies to new bookings only. |
| FR-041 | MVP | Shipped | Single active marketing tier bills daily at Night Audit and applies demand multiplier. |
| FR-050 | MVP | Shipped | Append-only ledger; `sum(entries) == Cash` invariant holds continuously. |
| FR-051 | MVP | Shipped | Night Audit (00:00) posts revenue, utilities, marketing, P&L, Occ %, ADR, RevPAR. |
| FR-052 | MVP | Shipped | KPI bar + Finance/P&L show Cash, Stars, Occ, ADR, RevPAR, Op Profit, CapEx, Debt, Runway. |
| FR-053 | MVP | Shipped | Unlocked loan tiers disburse, schedule day-30 principal + declining interest, penalty-free early repay. |
| FR-054 | MVP | Shipped | Day 30 settles accrued payroll + loan installments into ledger. |
| FR-055 | MVP | Shipped | `<€0` overdraft banner; `<-€5,000` or 14 days `<€0` (no loan) triggers Bankruptcy modal. |
| FR-060 | MVP | Shipped | `Pause (0×)`/`1×`/`2×`/`4×` + Spacebar toggle; build/UI usable paused. |
| FR-061 | MVP | Shipped | Tiers 1–3 auto-unlock blueprints, loans, marketing, grid expansion. |
| FR-062 | MVP | Shipped | Manual slots + daily/monthly autosaves write atomic versioned JSON (zero Unity refs). |
| FR-063 | MVP | Shipped | Reload restores state + RNG stream identically (Day 10 save → Day 30 hash match). |
| FR-070 | Post | Post | Restaurant & F&B room type, Restaurant Staff, food revenue. |
| FR-071 | Post | Post | Multi-floor construction and expanded decorative furniture editing. |
| FR-072 | Post | Post | Multi-property acquisition and portfolio dashboard. |
| FR-073 | Post | Post | Optional non-authoritative LLM dialogue/complaints/reviews (template fallback). |

## Non-Functional Requirements (`NFR-001`–`NFR-010`)

| ID | Category | Status | Requirement & Verification |
|---|---|---|---|
| NFR-001 | Architecture | Shipped | Headless Domain & Simulation (`net8.0` NUnit, zero Unity refs). |
| NFR-002 | Determinism | Shipped | Same save/seed/commands = identical state & ledger hash (`DeterminismAndPerformanceTests`). |
| NFR-003 | Performance | Partial | Target ≥60 FPS @ 1080p (50 rooms, 100 agents), `<2s` 30-day headless sim; Unity Profiler capture open. |
| NFR-004 | Offline | Shipped | Indefinite offline play post-import or via `LocalDemo` presets. |
| NFR-005 | Security/PII | Verified | Zero committed secrets/PII (`0` forbidden keys on live scan). |
| NFR-006 | Save Integrity | Shipped | Schema header, atomic `.tmp->.bak->replace`, SHA-256 checksum, corruption fallback. |
| NFR-007 | Isolation | Shipped | Zero Apaleo DTO/HTTP refs in Domain or Simulation. |
| NFR-008 | Readability | Shipped | Distinct icons/overlays/tooltips for build errors, disconnects, morale, dirty, overdraft. |
| NFR-009 | API Governance | Open (Prod) | Paging/`429` backoff built; sandbox `600/min` observed; prod limits & ToS (`R-04`) open. |
| NFR-010 | Configurability | Shipped | External `config/balance.json` & `config/calendar.json` (no recompile needed). |
