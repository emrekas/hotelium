# Domain Model — Hotelium

**Document type:** Domain architecture  
**Status:** Proposed (confirmed business rules labeled inline)  
**Version:** 0.1  
**Last updated:** 2026-12-24  
**Authoritative for:** Entities, value objects, aggregates, domain invariants, domain events, and FR traceability inside `Hotelium.Domain`.  
**Related:** [03-game-design-document.md](../00-project-management/03-game-design-document.md) · [04-scope-and-requirements.md](../00-project-management/04-scope-and-requirements.md) · [05-glossary.md](../00-project-management/05-glossary.md) · [01-system-architecture.md](./01-system-architecture.md)

> **Naming safety:** `OperationalTask` is used instead of `Task` to avoid colliding with `System.Threading.Tasks.Task`. All identifiers use typed value wrappers (`Guid`- or `string`-backed structs) where helpful to prevent mixing `RoomId`, `RoomTypeId`, and `ReservationId`.

---

## 1. Domain Context Map (`Hotelium.Domain`)

| Namespace | Aggregate Root(s) | Core Responsibility |
|---|---|---|
| `Hotelium.Domain.Common` | — | `EntityId` wrappers, `Money`, `GameDate`, `GameTime`, `IDomainEvent`, `DomainResult`, `BalanceConfig` |
| `Hotelium.Domain.Properties` | `Hotel` | Real-property metadata baseline + mutable game extensions (reputation tie-in, tier, overdraft, start mode) |
| `Hotelium.Domain.Building` | `FloorGrid` | Single-floor grid bounds, `PlacedRoom`, doors, entrance, reachability/connectivity validation |
| `Hotelium.Domain.Rooms` | `RoomType`, `Unit` | Room categories/blueprints, physical units, condition, maintenance state, wear, bookability |
| `Hotelium.Domain.Guests` | `Guest` | Fictional 7-segment guest profiles, preferences, price sensitivity |
| `Hotelium.Domain.Reservations` | `Reservation`, `Stay` | Local booking lifecycle, room assignment, overlap prevention, check-in/out folio, satisfaction |
| `Hotelium.Domain.Operations` | `Employee`, `OperationalTask` | Staff roles, stats, shifts, candidate pool, task queue and progress |
| `Hotelium.Domain.Economy` | `Ledger`, `Loan`, `MarketingState` | Append-only transactions, daily P&L/KPI snapshots, debt schedules, marketing tiers |
| `Hotelium.Domain.Market` | `ReputationState`, `MarketEvent` | EMA reputation, star rating, templated `GuestReview`, future event modifiers |

---

## 2. Core Value Objects

| Value Object | Fields / Representation | Rules / Notes |
|---|---|---|
| `HotelId`, `RoomTypeId`, `UnitId`, `PlacedRoomId`, `GuestId`, `ReservationId`, `StayId`, `EmployeeId`, `TaskId`, `LoanId`, `TransactionId`, `ReviewId`, `EventId` | `readonly struct` wrapping `Guid` | Strong typing prevents mismatched ID arguments. |
| `Money` | `decimal Amount`, `string CurrencyCode` (ISO 4217) | Addition/subtraction requires matching `CurrencyCode` (guard throws on mismatch). Vertical slice defaults to 1:1 imported currency (`ADR-017`). Rounded to 2 decimal places (`MidpointRounding.AwayFromZero`). |
| `GameDate` | `int DayIndex` (`0` = Day 1) | Replaces .NET 6 `DateOnly` for `netstandard2.1`. Supports `AddDays(int)`, `DayOfWeek` (Monday=0 default). |
| `GameTime` | `int MinuteOfDay` (`0..1439`) | Replaces .NET 6 `TimeOnly`. E.g. `15:00` = `900`, `11:00` = `660`. |
| `GridCoord` | `int X`, `int Y` | 0-indexed tile coordinate; `(0, 0)` front-left corner. |
| `RoomRect` | `int X`, `int Y`, `int Width`, `int Height` | `Width >= 1`, `Height >= 1`; provides `Area`, `Contains(GridCoord)`, `Intersects(RoomRect)`. |
| `DoorPlacement` | `GridCoord RoomEdgeTile`, `GridCoord AdjacentTile` | Points from inside the room onto an orthogonally adjacent `Corridor` (or `Entrance` for Reception). |
| `AddressInfo` | `Line1`, `Line2?`, `PostalCode`, `City`, `RegionCode?`, `CountryCode` | Read-only imported location metadata (no PII / legal entity data). |
| `SatisfactionBreakdown` | `Cleanliness`, `RoomQuality`, `CheckInService`, `ValueForMoney`, `Facilities` (`0..100` floats) | Weighted total: `0.30 / 0.20 / 0.20 / 0.20 / 0.10` (`GDD §7`). |
| `UnitExternalRef` | `string ProviderName`, `string ExternalId`, `string? ExternalCode` | Links local entities back to Apaleo IDs without coupling to Apaleo SDK types. |

---

## 3. Aggregates & Entities

### 3.1 `Hotel` (Aggregate Root — `Properties`)

Separates **immutable imported real-property baseline** from **mutable local game extensions** (`FR-006`).

- **Identity:** `HotelId Id`, `UnitExternalRef? ExternalRef` (`ProviderName`: `"Apaleo"` or `"LocalDemo"`).
- **Read-only imported baseline:**
  - `string Name`, `string Description`
  - `AddressInfo Location`
  - `string TimeZone` (IANA)
  - `string CurrencyCode` (ISO 4217)
  - `GameTime CheckInTime` (from `OverNight` `TimeSliceDefinitionModel`, fallback `15:00`)
  - `GameTime CheckOutTime` (fallback `11:00`)
  - `bool IsTestProperty` (surfaced from Apaleo `status == Test`)
  - `DateTimeOffset ImportedAtUtc`
  - *(Excluded permanently: `companyName`, `managingDirectors`, `commercialRegisterEntry`, `taxId`, `bankAccount`, `paymentTerms`.)*
- **Mutable local game extensions:**
  - `ProgressionTier CurrentTier` (`Tier1Startup`..`Tier5Flagship`; starts `Tier1Startup`)
  - `int ProfitableMonthsCount`
  - `int ConsecutiveOverdraftDays` (triggers bankruptcy at `14` days if no eligible loan)
  - `bool IsBankrupt`, `BankruptcyReason? BankruptcyCause` (`OverdraftLimitExceeded | GracePeriodExpired`)
  - `int TurnedAwayTodayCount`, `int TotalTurnedAwayCount`
  - `long LastCandidateRefreshDay`
  - `PropertyStartMode StartMode` (`EmptyGridWithStarterStub` default | `AutoPlaceImportedRooms` — `ADR-017`)

### 3.2 `FloorGrid` & `PlacedRoom` (Aggregate Root — `Building`)

- **`FloorGrid`:**
  - `int Width` (default `20`), `int Height` (default `16`), `int ExpansionCount` (`+8 × +4` at Tier 3 — `FR-016`).
  - `GridCoord EntranceTile` (fixed on front boundary, e.g., `(10, 0)`).
  - `IReadOnlyList<PlacedRoom> Rooms`
  - `IReadOnlyDictionary<GridCoord, PlacedRoomId> TileIndex` (derived spatial index, rebuilt on load/edit).
  - `int TopologyVersion` (increments on place/demolish/expand; invalidates cached BFS distance matrix).
- **`PlacedRoom` (Entity):**
  - `PlacedRoomId Id`
  - `RoomCategory Category` (`Reception | Corridor | GuestRoom | HousekeepingRoom | StaffRoom` | future `Restaurant`)
  - `RoomTypeId? RoomTypeId` (required when `Category == GuestRoom`)
  - `UnitId? LinkedUnitId` (1:1 link to physical `Unit` when `Category == GuestRoom`)
  - `RoomRect Bounds`
  - `IReadOnlyList<DoorPlacement> Doors` (`Corridor` tiles need no door; all other categories require `>= 1` valid door)
  - `Money BuildCostPaid` (persisted so demolish refund is exact `50%` of cost actually paid — `FR-014`)
  - `bool IsConnectedToReception` (computed by BFS reachability from `EntranceTile` → `Reception` → `Corridor` → room door)
  - `bool IsConnectedToEntrance` (for `Reception`)
  - `GridCoord WorkAnchorTile` (tile staff walk to — e.g., center or desk tile)

### 3.3 `RoomType` (Aggregate Root — `Rooms`)

- `RoomTypeId Id`, `UnitExternalRef? ExternalRef`
- `string Code`, `string Name`, `string Description`
- `RoomArchetype Archetype` (`StandardSingle | StandardDouble | Family | Deluxe | Suite`)
- `int MaxOccupancy` (from `UnitGroup.maxPersons` or archetype default)
- `int? Rank` (from `UnitGroup.rank`, informs quality tier)
- `RoomSizeSpec MinSize` (`Width`, `Height`)
- `Money CostPerTile`, `Money FixtureKitCost` (from `BalanceConfig`)
- `Money BaseNightlyPrice` (imported median initialized rate, or fallback archetype base price)
- `Money PlayerNightlyRate` (clamped `[0.5 × BaseNightlyPrice, 2.0 × BaseNightlyPrice]` — `FR-040`)
- `float BaseQuality` (`0..100`)
- `ProgressionTier UnlockTier` (`Tier1` for Single/Double, `Tier2` for Deluxe/Family, `Tier3` for Suite)
- `bool IsUnlocked`
- `int ImportedUnitCount` (informational slot reference)

### 3.4 `Unit` (Physical Room Aggregate Root — `Rooms`)

Separates physical rentable inventory from blueprint (`RoomType`) and spatial box (`PlacedRoom`).

- `UnitId Id`, `UnitExternalRef? ExternalRef` (null for fictional expansion units `"Expansion Room #N"`)
- `string UnitNumber` (e.g., `"101"`, `"EXP-01"`)
- `RoomTypeId RoomTypeId`
- `PlacedRoomId? PlacedRoomId` (`null` = imported slot not yet built on the floor grid!)
- `int MaxOccupancy`
- `IReadOnlyList<string> AttributeTags` (imported `Unit.attributes[].name`)
- `UnitCondition Condition` (`Clean | CleanToBeInspected | Dirty`) — **Note:** `CleanToBeInspected` is defined in the enum to match Apaleo `UnitStatusModel`, but skipped in vertical slice when `BalanceConfig.EnableInspectionStep == false` (`ADR-017`).
- `MaintenanceState Maintenance` (`None | OutOfService | OutOfOrder | OutOfInventory`)
- `float WearLevel` (`0..100`; crosses thresholds to trigger `OutOfService` / `OutOfOrder`)
- `bool IsOccupied`
- `ReservationId? CurrentReservationId`
- `bool IsConnected` (synced from `PlacedRoom.IsConnectedToReception`)
- `bool IsBookable` *(derived invariant)*:
  `PlacedRoomId != null && IsConnected && Maintenance != OutOfOrder && Maintenance != OutOfInventory`
- `bool IsReadyForCheckIn` *(derived)*:
  `IsBookable && !IsOccupied && Condition == UnitCondition.Clean`

### 3.5 `Guest` (Entity — `Guests`)

- `GuestId Id`
- `string DisplayName` (fictional generated name — never real PII)
- `GuestSegment Segment` (`Business | Tourist | Family | EventVisitor | Luxury | Budget | LongStay`)
- `int PartySize` (`1..4`)
- `int DesiredStayNights`
- `Money FairPriceBudget` (per night, derived from segment & room archetype)
- `float PriceSensitivity` (`0..1`)
- `float ServiceExpectation` (`0..1`)
- `IReadOnlyList<string> Preferences` (e.g., `"Quiet"`, `"Balcony"`)

### 3.6 `Reservation` & `Stay` (Aggregate Root — `Reservations`)

- **`Reservation`:**
  - `ReservationId Id`
  - `GuestId GuestId`
  - `RoomTypeId RoomTypeId`
  - `UnitId? AssignedUnitId`
  - `GameDate CheckInDate`, `GameDate CheckOutDate` (`CheckOutDate.DayIndex > CheckInDate.DayIndex`)
  - `int PartySize`
  - `Money LockedNightlyRate` (immutable once `Confirmed` — `FR-040`)
  - `Money TotalExpectedRevenue` (`LockedNightlyRate * Nights`)
  - `ReservationStatus Status` (`Confirmed | InHouse | CheckedOut | Canceled | NoShow`)
  - `long BookedAtGameMinute`
  - `LocalFolio Folio` (owned value/entity list of `FolioLineItem`: `NightlyCharge`, `ServiceCharge`, `Discount`, `TotalPosted`, `TotalPaid`, `Status: Open | Closed`)
- **`Stay` (Entity created at check-in, finalized at check-out):**
  - `StayId Id`, `ReservationId ReservationId`, `UnitId UnitId`
  - `long ActualCheckInMinute`, `long? ActualCheckOutMinute`
  - `int CheckInWaitMinutes` (drives Check-in Service satisfaction penalty)
  - `bool ExperiencedUnreadyRoomDelay`
  - `UnitCondition ConditionAtCheckIn`
  - `float? FinalSatisfactionScore` (`0..100`)
  - `SatisfactionBreakdown? Breakdown`

### 3.7 `Employee` & `OperationalTask` (Aggregates — `Operations`)

- **`Employee`:**
  - `EmployeeId Id`, `string DisplayName`
  - `EmployeeRole Role` (`Receptionist | Housekeeper | MaintenanceTechnician`; post-MVP: `HotelManager`, `RestaurantStaff`, `Security`, `Accountant`)
  - `int Skill` (`1..100`; Speed multiplier = `0.6f + 0.008f * Skill`)
  - `float Morale` (`0..100`)
  - `float Fatigue` (`0..100`)
  - `Money MonthlySalary`, `Money DailySalaryAccrual` (`MonthlySalary / 30m`)
  - `int ConsecutiveLowMoraleDays` (warning at `3`, resignation at `7` — `FR-024`)
  - `bool LowMoraleWarningIssued`
  - `int ShiftStartMinuteOfDay`, `int ShiftDurationMinutes` (default auto-managed 8h rotation)
  - `EmployeeState State` (`OffShift | Idle | Walking | Working | Resting | Resigned`)
  - `GridCoord CurrentTile`, `float MoveProgress` (0..1 within current tile step)
  - `TaskId? CurrentTaskId`
- **`EmployeeCandidate` (Value/Entity in candidate pool):**
  - `Guid CandidateId`, `string DisplayName`, `EmployeeRole Role`, `int Skill`, `Money MonthlySalary` (3 per role, refreshed every 7 days or €100 fee)
- **`OperationalTask`:**
  - `TaskId Id`
  - `OperationalTaskType Type` (`CheckIn | CheckOut | Cleaning | MinorRepair | OutOfOrderRepair | Rest`)
  - `EmployeeRole RequiredRole` (`Receptionist | Housekeeper | MaintenanceTechnician`)
  - `int Priority` (higher runs first: `CheckIn` > `CheckOut` > `OutOfOrderRepair` > `Cleaning` > `MinorRepair`)
  - `PlacedRoomId? TargetPlacedRoomId`, `UnitId? TargetUnitId`, `ReservationId? TargetReservationId`
  - `EmployeeId? AssignedEmployeeId`
  - `float BaseDurationMinutes`, `float RemainingWorkMinutes`
  - `OperationalTaskStatus Status` (`Pending | Assigned | InProgress | Completed | Cancelled`)
  - `long CreatedAtGameMinute`, `long? CompletedAtGameMinute`

### 3.8 `Ledger`, `Loan`, `MarketingState` (Aggregates — `Economy`)

- **`Ledger` (Append-Only Aggregate Root):**
  - `string CurrencyCode`
  - `Money CurrentBalance` *(invariant: strictly equals sum of all `Transactions`)*
  - `IReadOnlyList<FinancialTransaction> Transactions` *(immutable append-only; no delete/update methods!)*
  - `IReadOnlyList<DailyFinancialSnapshot> DailySnapshots` (one written every Night Audit at 00:00)
- **`FinancialTransaction` (Immutable Entity):**
  - `TransactionId Id`, `long GameMinute`, `GameDate BusinessDay`
  - `TransactionCategory Category`:
    - Revenue: `RoomRevenue`
    - OpEx: `Utilities`, `CleaningSupplies`, `MaintenanceRepair`, `EmergencyRepair`, `MarketingSpend`, `Payroll`, `RecruitingFee`
    - Debt Service: `LoanInterest`, `LoanPrincipal`
    - Financing: `LoanDraw`, `LoanRepayment`
    - CapEx: `ConstructionCapEx`, `ExpansionCapEx`, `DemolishRefund`
  - `Money SignedAmount` (`+` inflow, `-` outflow)
  - `string Description`
  - `Guid? ReferenceId` (reservation/loan/room/employee ID)
- **`DailyFinancialSnapshot` (Immutable Record for P&L / KPIs):**
  - `GameDate Day`, `int HouseCount`, `int OutOfOrderCount`, `int AvailableRooms`, `int SoldRooms`
  - `Money RoomRevenue`, `Money OperatingExpenses` (includes accrued daily payroll for P&L!), `Money OperatingProfit` (`RoomRevenue - OpEx`)
  - `Money CapExNet`, `Money DebtService`, `Money NetCashFlow`
  - `float OccupancyPercent`, `Money Adr`, `Money RevPar`, `Money EndingCash`, `float CashRunwayDays`
- **`Loan` (Entity):**
  - `LoanId Id`, `LoanTier Tier` (`Starter | Growth | Expansion`)
  - `Money OriginalPrincipal`, `Money RemainingPrincipal`
  - `decimal MonthlyInterestRate` (e.g., `0.01m`, `0.0085m`, `0.007m`)
  - `int TermMonths`, `int RemainingMonths`
  - `GameDate OriginatedOnDay`
  - `Money ScheduledMonthlyPrincipal` (`OriginalPrincipal / TermMonths`, final installment settles exact remainder)
  - `bool IsPaidOff`
- **`MarketingState` (Owned by `Hotel` / Economy):**
  - `MarketingTier ActiveTier` (`None | LocalListings | CityAds | TravelCampaigns`) — max 1 active in vertical slice (`FR-041`).

### 3.9 `ReputationState`, `GuestReview`, `MarketEvent` (`Market`)

- **`ReputationState`:**
  - `float Score` (`0..100`, starts at `50`) — EMA: `0.92f * old + 0.08f * stayScore`.
  - `float StarRating` (`1.0f + 4.0f * Score / 100f`).
  - `IReadOnlyList<GuestReview> Reviews` (capped ring/history or full list persisted, latest 100 surfaced).
- **`GuestReview` (Immutable):**
  - `ReviewId Id`, `ReservationId ReservationId`, `GameDate Day`, `GuestSegment Segment`
  - `float OverallScore`, `SatisfactionBreakdown Breakdown`
  - `string Headline`, `string BodyTemplateKey`, `string BodyRendered` (deterministic templates; future optional LLM text stored separately as flavor).
- **`MarketEvent` (Post-MVP Hook):**
  - `EventId Id`, `string Name`, `GameDate StartDate`, `GameDate EndDate`, `float DemandMultiplier`, `IReadOnlyList<GuestSegment> AffectedSegments` (list empty in vertical slice, `SeasonMult = 1.0f`).

---

## 4. Domain Invariants

| ID | Invariant | Enforced By | FR |
|---|---|---|---|
| **INV-01** | No two active (`Confirmed` or `InHouse`) reservations assigned to the same `UnitId` may have overlapping `[CheckInDate, CheckOutDate)` ranges. | `Reservation` assignment service | FR-032 |
| **INV-02** | `Ledger.CurrentBalance.Amount == sum(t.SignedAmount.Amount for t in Ledger.Transactions)` at all times; transactions are never mutated or deleted. | `Ledger.Append(...)` | FR-050 |
| **INV-03** | All `Money` arithmetic requires identical `CurrencyCode`. | `Money` operators | FR-003, ADR-017 |
| **INV-04** | A `PlacedRoom` cannot overlap any existing `PlacedRoom` or fall outside `[0, Width) × [0, Height)` or below `MinSize`. | `FloorGrid.ValidatePlacement` | FR-011, FR-012 |
| **INV-05** | Non-corridor rooms require `>= 1` `DoorPlacement` facing a `Corridor` (or `EntranceTile` for `Reception`). | `FloorGrid.ValidatePlacement` | FR-013 |
| **INV-06** | A `Unit` is `IsBookable` iff placed on grid, connected via `Corridor` to `Reception`+`Entrance`, and `Maintenance` is neither `OutOfOrder` nor `OutOfInventory`. | `Unit.RecomputeBookability` | FR-013, FR-035 |
| **INV-07** | An occupied `Unit` (or one with `InHouse` guest) cannot be demolished. | `FloorGrid` + demolish handler | FR-014 |
| **INV-08** | `PlayerNightlyRate` is clamped to `[0.5 * BaseNightlyPrice, 2.0 * BaseNightlyPrice]`; changing it never alters existing `Confirmed`/`InHouse` `LockedNightlyRate`. | `RoomType.SetRate` | FR-040 |
| **INV-09** | Max `2` concurrent unpaid loans (vertical slice unlocks Starter + Growth); early repayment cannot exceed `RemainingPrincipal`. | `Loan` / Economy service | FR-053 |
| **INV-10** | Employee `Morale` and `Fatigue` stay clamped `[0, 100]`; `Skill` stays `[1, 100]`. | `Employee` mutators | FR-021 |
| **INV-11** | Only `1` marketing campaign tier is active at once in vertical slice; tier must be unlocked. | `MarketingState.Activate` | FR-041 |
| **INV-12** | Check-out strictly produces `Unit.Condition = Dirty`, closes `Folio`, appends a `Cleaning` task, records `Stay` satisfaction, updates `Reputation`, and appends `GuestReview`. | `ReservationLifecycleSystem` | FR-034, FR-036 |
| **INV-13** | Bankruptcy triggers strictly when `Cash < -5000` (configured overdraft limit) OR `ConsecutiveOverdraftDays >= 14` with no eligible unlocked loan remaining. | `ReputationAndProgressionSystem` | FR-055 |
| **INV-14** | Imported real-property baseline fields are immutable after initialization; zero PII or legal/banking fields enter any entity. | `Hotel` constructor + mapper | FR-006, NFR-005 |

---

## 5. Domain Events

All events implement `IDomainEvent` (`long OccurredAtGameMinute`, `Guid EventId`). Dispatched internally after state changes within a tick so systems remain decoupled (`Foundation §12.3`).

| Event | Trigger | Consumers |
|---|---|---|
| `PropertyImported` | Snapshot initialized into new `Hotel` | Application/UI, Persistence autosave |
| `RoomPlaced` / `RoomDemolished` / `GridExpanded` | `FloorGrid` mutation | Pathfinding cache, Unit bookability, UI grid renderer |
| `RoomConnectivityChanged` | Reachability BFS toggles `IsConnected` | Unit bookability, UI warning overlays |
| `ReservationCreated` / `ReservationCanceled` / `ReservationNoShow` | Demand roll or lifecycle | Availability, Turned-Away/Market dashboard |
| `DemandTurnedAway` | Inquiry finds zero matching bookable unit | `Hotel.TurnedAwayTodayCount`, Market dashboard |
| `GuestCheckedIn` | Reception completes `CheckIn` task | Unit (`IsOccupied=true`), Stay created, UI guest proxy |
| `GuestCheckedOut` | Reception completes `CheckOut` task | Unit (`Dirty`), spawns `Cleaning` task, Satisfaction/Reputation, Review |
| `RoomConditionChanged` | `Dirty`→`Clean` or `CleanToBeInspected` | Availability, UI room overlay |
| `RoomMaintenanceChanged` | Wear triggers `OutOfService`/`OutOfOrder` or repaired | Bookability, task queue, UI warning |
| `EmployeeHired` / `EmployeeFired` / `EmployeeResigned` | Roster change or 7-day morale < 20 | Payroll, task re-queueing, UI staff panel |
| `EmployeeLowMoraleWarning` | Morale < 20 for 3 consecutive days | UI warning notification |
| `TaskCreated` / `TaskCompleted` | Queue lifecycle | Employee AI, UI task indicator |
| `TransactionRecorded` | Entry appended to `Ledger` | KPI bar, Finance dashboard |
| `NightAuditCompleted` | `00:00` rollover | `DailyFinancialSnapshot`, autosave trigger, UI charts |
| `MonthlyCycleCompleted` | Every 30 days | Payroll settlement, loan installments, progression check, autosave |
| `TierUnlocked` | Tier criteria satisfied | Unlocks rooms/loans/marketing/expansion, UI banner |
| `OverdraftWarningChanged` | Cash crosses `0` | UI amber banner |
| `BankruptcyTriggered` | `INV-13` met | Freezes clock, Game Over screen |

---

## 6. Traceability Matrix (GDD FR → Domain)

| FR Group | Requirement IDs | Domain Entities / Services |
|---|---|---|
| Apaleo & Import | FR-001–FR-006 | `Hotel`, `UnitExternalRef`, `RoomType`, `Unit` (read-only baseline separation) |
| Build & Grid | FR-010–FR-016 | `FloorGrid`, `PlacedRoom`, `GridCoord`, `RoomRect`, `DoorPlacement`, `Unit.IsConnected` |
| Staff | FR-020–FR-024 | `Employee`, `EmployeeCandidate`, `OperationalTask` |
| Guests & Reservations | FR-030–FR-036 | `Guest`, `Reservation`, `Stay`, `LocalFolio`, `Unit`, `ReputationState`, `GuestReview` |
| Pricing & Marketing | FR-040–FR-041 | `RoomType.PlayerNightlyRate`, `MarketingState` |
| Finance & Fail State | FR-050–FR-055 | `Ledger`, `FinancialTransaction`, `DailyFinancialSnapshot`, `Loan`, `Hotel` overdraft/bankruptcy |
| Time, Progression & Saves | FR-060–FR-063 | `GameDate`, `GameTime`, `ProgressionTier`, full aggregate snapshot state |
| Post-MVP | FR-070–FR-073 | `RoomCategory.Restaurant` enum slot, `MarketEvent` hook, future portfolio list |
