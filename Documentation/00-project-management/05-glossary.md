# Glossary — Hotelium

Links: [03-game-design-document.md](./03-game-design-document.md) · [04-scope-and-requirements.md](./04-scope-and-requirements.md) · [04-integration-and-data.md](../02-architecture/04-integration-and-data.md).

> **ADR disambiguation:** *Average Daily Rate* in KPI/gameplay dashboards vs *Architecture Decision Record* in engineering docs.

## Apaleo → Hotelium Mappings

| Apaleo (`docs/api/`) | Hotelium | Notes |
|---|---|---|
| `PropertyModel` | Property / Hotel | Read-only seed (`id`, `code`, `name`, `location`, `timeZone`, `currencyCode`, `Test\|Live`). Legal/bank stripped. |
| `UnitGroupModel` (`BedRoom`) | Room Type | Blueprint (`Single`, `Double`, `Family`, `Deluxe`, `Suite`); non-`BedRoom` filtered out. |
| `UnitModel` | Unit / Room | Physical rentable room; extra built rooms = fictional expansion units. |
| *(none)* | Operational Room | Non-rentable local space: Reception, Corridor, Housekeeping, Staff Room (Restaurant future). |
| `RatePlanModel` (`OverNight`) | Room Rate | 1 nightly slider per Room Type (`0.5×–2.0×`); derived/per-date deferred. |
| `TimeSliceDefinitionModel` | Check-in/out Window | `OverNight` times (default `15:00`/`11:00`). |
| `ReservationModel` | Reservation | Local fictional stay (`Confirmed\|InHouse\|CheckedOut\|Canceled\|NoShow`). Real reservations never fetched. |
| `FolioModel` | Local Folio | Itemized local bill (charges, allowances, city tax, balance). |
| `UnitStatusModel.condition` | Unit Condition | `Clean`, `CleanToBeInspected`, `Dirty`. |
| `UnitMaintenanceModel.type` | Maintenance Type | `OutOfService` (sellable), `OutOfOrder` (unsellable, in House Count), `OutOfInventory` (excluded). |
| `houseCount` | House Count | Total physical units excluding `OutOfInventory`. |
| `OperationsNight-auditPut` | Night Audit | 00:00 rollover posting charges, expenses, KPI snapshots. |
| `channelCode` | Channel Code | Source (`Direct`, `BookingCom`, etc.); OTA commissions deferred. |

## KPIs & Core Formulas

| Term | Formula / Meaning |
|---|---|
| **Occupancy %** | `soldCount / (houseCount - outOfOrderCount) × 100` |
| **ADR** | `Room Revenue / Sold Room Nights` (Apaleo splits `grossAdr`/`netAdr`). |
| **RevPAR** | `Room Revenue / Available Rooms` = `ADR × Occupancy / 100`. |
| **OpEx / CapEx** | Recurring ops (payroll, utilities, supplies, repairs, ads) / One-time builds & expansions (less 50% refunds). |
| **Operating Profit** | `Total Revenue - OpEx` (excludes CapEx & loan principal). |
| **Cash Runway** | Days to `€0` at rolling net daily burn rate. |
| **Overdraft / Bankruptcy** | `<€0` warning; `<-€5,000` or 14 days `<€0` (no loan) = Game Over. |
| **Turned Away / LOS / No-Show / Walk-In** | Lost inquiry (no clean bookable room) · Length of Stay · Unarrived booking · Same-day unbooked arrival. |
| **Turnaround Time** | Elapsed time from `Dirty` check-out back to `Clean`. |

## Gameplay & Architecture Terms

| Term | Meaning |
|---|---|
| **Connectivity** | Door → Corridor → Entrance/Reception required for bookability. |
| **Guest Segment / Elasticity** | 7 archetypes with stay/budget/sensitivity; `P(book)` scales on `PlayerRate / FairPrice`. |
| **Satisfaction / Reputation** | 0–100 stay score (30/20/20/20/10) feeding EMA `0.92/0.08` and `1–5★`. |
| **Skill / Morale / Fatigue** | Task speed+wage (`1–100`), slowdown+resign (`0–100`), wear reset in Staff Room (`0–100`). |
| **Seeded RNG / Determinism** | `Pcg32RandomStream`; identical state+seed+commands = identical hash. |
| **Append-Only Ledger / Headless Sim** | Immutable tx log (`sum == Cash`) · `net8.0` NUnit tests with zero Unity refs. |
| **PII** | Real personal data (names, emails, passports, cards); never imported/stored. |
