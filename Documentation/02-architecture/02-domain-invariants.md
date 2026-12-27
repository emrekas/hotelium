# Domain Model & Invariants

Links: [Requirements](../00-project-management/04-scope-and-requirements.md) · [System & Application](./01-system-and-application.md) · [Simulation](./03-simulation.md) · [Integration & Data](./04-integration-and-data.md)

## Naming & Value Objects

- `OperationalTask` avoids `System.Threading.Tasks.Task` collision. Typed `readonly struct` IDs (`EntityIds.cs`): `HotelId`, `RoomTypeId`, `UnitId`, `PlacedRoomId`, `GuestId`, `ReservationId`, `StayId`, `EmployeeId`, `TaskId`, `LoanId`, `TransactionId`, `ReviewId`, `EventId`.
- VOs: `Money` (`decimal`, ISO 4217, 2dp `AwayFromZero`), `GameDate(DayIndex)`, `GameTime(0..1439)`, `GridCoord(X,Y)`, `RoomRect`, `DoorPlacement`, `AddressInfo`, `SatisfactionBreakdown` (`0.30` Clean / `0.20` Quality / `0.20` CheckIn / `0.20` Value / `0.10` Facilities), `UnitExternalRef`.

## Aggregate Ownership Boundaries

| Namespace | Aggregates / Entities | Baseline (RO) vs Mutable |
|---|---|---|
| `Properties` | `Hotel` | **RO:** name, desc, `AddressInfo`, TZ, currency, check-in/out, `IsTestProperty`, `ImportedAtUtc`. **Mut:** tier, profitable months, overdraft days, bankruptcy cause, turned-away counts, `LastCandidateRefreshDay`, `StartMode`. |
| `Building` | `FloorGrid`, `PlacedRoom`, `RoomBlueprint` | Local grid (`20×16`, `+8×+4` Tier 3), `EntranceTile`, `TileIndex`, `TopologyVersion`, `BuildCostPaid` (50% refund base), `IsConnectedToReception`. |
| `Rooms` | `RoomType`, `Unit` | Blueprint (`Code`, `Archetype`, `MaxOccupancy`, `Rank`, `BaseNightlyPrice`, `PlayerNightlyRate`, `UnlockTier`) vs physical unit (`PlacedRoomId?`, `Condition`, `Maintenance`, `WearLevel`, `IsOccupied`, derived `IsBookable`/`IsReadyForCheckIn`). |
| `Guests` | `Guest` | Fictional 7 segments (`Business`, `Tourist`, `Family`, `EventVisitor`, `Luxury`, `Budget`, `LongStay`), budget, sensitivities, prefs. Zero PII. |
| `Reservations` | `Reservation`, `Stay`, `LocalFolio`, `StayEventRecord` | Local bookings, `ReservationConflictChecker`, locked rate, folio lines, wait/condition history, satisfaction. |
| `Operations` | `Employee`, `EmployeeCandidate`, `OperationalTask`, `StaffPolicySettings`, `HotelIncident`, `ComplianceState`, `MentorMissionState` | Staff stats/shifts/morale/fatigue, task queue, policies, incidents, compliance/inspections, mentor missions. |
| `Economy` | `Ledger`, `Loan`, `MarketingState`, `NightReportRecord` | Append-only txns, daily snapshots, night reports, declining-balance loans, active marketing tier. |
| `Market` | `ReputationState`, `GuestReview`, `MarketEvent`, `RivalHotel`, `MacroEconomyState` | EMA rep (`0.92*old+0.08*stay`, stars `1+4*score/100`), reviews, event hooks, AI rivals, macro state. |
| `Common` | `BalanceConfig`, `CalendarConfig`, `DomainResult`, `IDomainEvent` | `config/balance.json` tuning; `config/calendar.json` offline weather/holidays. |

## Domain Invariants (`INV-01`..`INV-14`)

| ID | Rule | Enforcer | FR |
|---|---|---|---|
| **INV-01** | No two active (`Confirmed`/`InHouse`) reservations on same `UnitId` overlap `[CheckInDate, CheckOutDate)`. | `ReservationConflictChecker` | FR-032 |
| **INV-02** | `Ledger.CurrentBalance == sum(Transactions.SignedAmount)`; append-only, never mutated/deleted. | `Ledger.Append` | FR-050 |
| **INV-03** | `Money` arithmetic requires identical `CurrencyCode`. | `Money` ops | FR-003, ADR-017 |
| **INV-04** | `PlacedRoom` cannot overlap, exit `[0,W)×[0,H)`, or fall below `MinSize`. | `FloorGrid.ValidatePlacement` | FR-011, FR-012 |
| **INV-05** | Non-corridor rooms require `>=1` `DoorPlacement` facing `Corridor` (or `EntranceTile` for `Reception`). | `FloorGrid.ValidatePlacement` | FR-013 |
| **INV-06** | `Unit.IsBookable` iff placed, connected via `Corridor` to `Reception`+`Entrance`, and not `OutOfOrder`/`OutOfInventory`. | `Unit.RecomputeBookability` | FR-013, FR-035 |
| **INV-07** | Occupied/`InHouse` `Unit` cannot be demolished. | `FloorGrid` + demolish handler | FR-014 |
| **INV-08** | `PlayerNightlyRate` clamped `[0.5x, 2.0x]` base; never alters existing `LockedNightlyRate`. | `RoomType.SetRate` | FR-040 |
| **INV-09** | Max `2` concurrent unpaid loans; early repay `<= RemainingPrincipal`. | `Loan` / Economy | FR-053 |
| **INV-10** | Employee `Morale`/`Fatigue` in `[0,100]`; `Skill` in `[1,100]`. | `Employee` mutators | FR-021 |
| **INV-11** | Only `1` active marketing tier in vertical slice; must be unlocked. | `MarketingState.Activate` | FR-041 |
| **INV-12** | Check-out sets `Dirty`, closes `Folio`, adds `Cleaning` task, records `Stay` satisfaction, updates `Reputation`, appends `GuestReview`. | `ReservationLifecycleSystem` | FR-034, FR-036 |
| **INV-13** | Bankruptcy iff `Cash < -5000` (configured) OR `ConsecutiveOverdraftDays >= 14` with no eligible loan. | `ReputationAndProgressionSystem` | FR-055 |
| **INV-14** | Imported baseline fields immutable post-init; zero PII/legal/bank fields enter any entity. | `Hotel` ctor + mapper | FR-006, NFR-005 |

## State Transitions & Domain Events

- **Unit:** `Dirty` -> `Clean` (`CleanToBeInspected` kept in enum, skipped when `EnableInspectionStep=false`, `ADR-017`); `Maintenance`: `None` <-> `OutOfService`/`OutOfOrder`/`OutOfInventory`.
- **Reservation:** `Confirmed` -> `InHouse` -> `CheckedOut` (`INV-12`); `23:30` unarrived -> `NoShow`; cancelled -> `Canceled`.
- **Employee:** `OffShift` <-> `Idle` <-> `Walking` <-> `Working` <-> `Resting`; morale `<20` warns D3, `Resigned` D7.
- **Sync:** `CalendarConfig` (weather/holidays) + `MacroEconomyState` + `RivalHotel` modulate demand; `ComplianceState`/`HotelIncident` drive risk, tasks, penalties.
- **Events (`IDomainEvent`, FIFO via `DomainEventDispatchSystem`):** `PropertyImported`, `RoomPlaced`/`Demolished`, `GridExpanded`, `RoomConnectivityChanged`, `RoomConditionChanged`, `RoomMaintenanceChanged`, `ReservationCreated`/`Canceled`/`NoShow`, `DemandTurnedAway`, `GuestCheckedIn`/`Out`, `EmployeeHired`/`Fired`/`Resigned`/`LowMoraleWarning`, `TaskCreated`/`Completed`, `TransactionRecorded`, `NightAuditCompleted`, `MonthlyCycleCompleted`, `TierUnlocked`, `OverdraftWarningChanged`, `BankruptcyTriggered`, plus extended events in `DomainEvents.cs` for rivals, macro, compliance, incidents, and mentor missions.
