# Apaleo Events & Group Blocks — Game Design

**Document type:** Feature & systems design specification
**Status:** Proposed
**Version:** 1.0
**Last updated:** 2026-12-25
**Purpose:** Turn Apaleo's real hospitality primitives (`MeetingRoom`, `EventSpace`, `DayUse` time slices, `Groups`, `Blocks`, `Services`) into Hotelium's active Mad-Games-Tycoon-2-style **RFP -> Prepare -> Event Day -> 4-Score Reveal** gameplay loop.
**Related:** [11-apaleo-real-world-data-opportunities.md](11-apaleo-real-world-data-opportunities.md), [01-mad-games-tycoon-2-mechanics-and-ux.md](01-mad-games-tycoon-2-mechanics-and-ux.md), [17-game-feel-transformation-roadmap.md](17-game-feel-transformation-roadmap.md), [docs/api/index.md](../../docs/api/index.md)

> **Scope note:** Webhooks (`webhook.md`) are explicitly deferred for live external Apaleo sync later. This document designs **in-game playable events** grounded in Apaleo's verified schemas under `docs/api/` (never `./specs/`).

---

## 1. Verified Apaleo Primitives (`docs/api/`)

### 1.1 Unit Groups (`inventory/UnitGroupModel`)
- `type` enum: `BedRoom | MeetingRoom | EventSpace | ParkingLot` (plus `Other` on read).
- Key fields: `id`, `code`, `maxPersons`, `memberCount`, `rank`, `connectedUnitGroups[]` (`memberCount`, `maxPersons`).
- **Gameplay mapping:** Match RFP demand to sleeping inventory (`BedRoom`), daytime workshop/plenary spaces (`MeetingRoom` / `EventSpace`), guest parking (`ParkingLot`), and combinable/divisible ballrooms (`connectedUnitGroups`).

### 1.2 Groups & Blocks (`booking/GroupModel`, `BlockModel`)
- **`CreateGroupModel` (`POST /booking/v1/groups`):** `name`, `booker` (`BookerModel`: `lastName` req, `company`), `propertyIds[]`, `paymentAccount` / `registeredCard`. Read model `GroupModel` adds `from`/`to`, `blocks[]`, `hasActivePaymentAccount`.
- **`CreateBlockModel` (`POST /booking/v1/blocks`):** `groupId`, `ratePlanId`, `from`, `to`, `grossDailyRate` (`MonetaryValueModel`), `timeSlices[]` (`CreateBlockTimeSliceModel.blockedUnits`), `marketSegmentId`, `promoCode`/`corporateCode`.
- **`BlockModel`:** `status` enum `Tentative | Definite | Canceled | Optional`, `pickedReservations`, `timeSlices[]` (`blockedUnits`, `pickedUnits`, `baseAmount`, `totalGrossAmount`), `optionalCutoff`, `optionalCutoffBehavior` (`DoNothing | AutoRelease`), `isOptionalDeductingInventory`, `actions[]` (`ActionModel` + `NotAllowedBlockActionReason`).
- **`PickUpReservationsModel` (`POST /booking/v1/groups/{id}/reservations`):** Picks individual reservations from a definite block using `blockId`, `arrival`, `departure`, `adults`, `services[]`, `primaryGuest`.

**Apaleo Block Lifecycle State Machine:**

```mermaid
stateDiagram-v2
    [*] --> Tentative: Create Block (non-deducting inquiry)
    Tentative --> Definite: confirm (deducts inventory, unlocks pickup)
    Tentative --> Optional: set-to-optional (hold + cutoff date)
    Optional --> Tentative: start-optional / cutoff-optional (AutoRelease)
    Definite --> Tentative: release (requires 0 picked)
    Definite --> Definite: wash (drop unpicked attrition) / amend
    Tentative --> Canceled: cancel
    Definite --> Canceled: cancel (requires 0 active res)
```

### 1.3 Time Slices (`settings/TimeSliceDefinitionModel`)
- Key fields: `id`, `name`, `template` enum `DayUse | OverNight`, `checkInTime`, `checkOutTime`, `isUsed`. Bound via `RatePlan.timeSliceDefinitionId`.
- **Gameplay mapping:** `OverNight` governs lodging blocks. Custom `DayUse` slices (Morning / Afternoon / Evening) let one `MeetingRoom` or `EventSpace` earn revenue across multiple non-overlapping sessions per day.

### 1.4 Services & Rate Plans (`rateplan/ServiceModel`, `RatePlanModel`)
- **`ServiceModel`:** `defaultGrossPrice`, `pricingUnit` (`Room | Person`), `postNextDay`, `availability` (`mode`: `Arrival | Departure | Daily`, `quantity` quota, `daysOfWeek[]`), `accountingConfigs[]` (`serviceType`: `Other | Accommodation | FoodAndBeverages`), `channelCodes[]`.
- **`RatePlanModel.includedServices[]` (`RatePlanServiceModel`):** `serviceId`, `grossPrice`, `pricingMode` enum `Included | Additional`.
- **Gameplay mapping:** Catering/breakfast (`FoodAndBeverages`, `Person`, `Daily`), limited AV/staging (`Other`, `Room`, `availability.quantity`), bundled DDR packages (`Included`) vs optional upsells (`Additional` at pickup).

---

## 2. Playable Game Loop (MGT2 Active Project Equivalent)

Hotelium currently lacks MGT2's **"Pick Project -> Watch Build -> Dramatic Reveal"** cadence. Apaleo Events supply that exact rhythm:

1. **Incoming RFP (Offer Phase):**
   - `Group` = corporate/social client deal (`TechConf Europe`, `Miller-Chen Wedding`, `Nordic Sales Retreat`).
   - `Block` = space & bedroom allotment line (`Tentative` or `Optional` with a visible cutoff countdown).
   - **Sample archetypes:**
     - *Tech Workshop* (`DayUse` Morning/Afternoon, `MeetingRoom`, AV + coffee included).
     - *Corporate Retreat* (`OverNight` 3-night `BedRoom` block + `MeetingRoom`, wash/attrition risk).
     - *Wedding Banquet* (`EventSpace` + 6 blocked `BedRoom`s + catering, high payout, **noise spillover risk** to nearby sleeping guests).
     - *VIP Product Launch* (`EventSpace` Evening slice, high prestige multiplier, zero-tolerance service bar).
2. **Negotiate & Prepare:**
   - Choose: **Accept (Confirm -> `Definite`)**, **Counter-Rate**, **Hold `Optional`** (buy time before cutoff expires), **Decline**, or **Wash** unpicked rooms later to sell them to retail guests.
   - Bundle `Included` vs `Additional` services (catering, AV projector, valet/parking) — affects both expected margin and guest satisfaction bar.
   - Build/upgrade `MeetingRoom` / `EventSpace`, place seating/buffet/AV props, ensure connected corridors & staff coverage.
3. **Event Day Rush:**
   - Attendees arrive in bursts for the active `DayUse` slice and fill the event room.
   - Live world-space progress & mood gauge tracks Venue, Service, Catering, and Value ticks.
   - Event-specific mini-incidents pop (projector failure, coffee/catering low, noise complaint in adjacent bedroom).
4. **Post-Event 4-Score Reveal (MGT2 Review Analogue):**
   - Animated modal reveals 4 scores one-by-one: **Venue / Service / Catering / Value** + final verdict citing exact causes (e.g., *"Spotless AV setup"*, *"Catering ran short"*, *"Adjacent room heard banquet noise"*).
   - Awards contract payout + performance bonus + prestige + **Repeat Client Relationship Tier** unlocking larger RFPs.

---

## 3. Codebase Integration Plan (Wave K)

| Area | Existing Seam to Reuse | Required Change |
|---|---|---|
| Domain enums & costs | `RoomCategory` (`DomainEnums.cs`), `BalanceConfig.RoomCategoryCosts`, `RoomSizeSpec.SatisfiedBy` | Add `MeetingRoom`, `EventSpace` (+ optional `BackOffice` reserved for Wave M); add costs, min dimensions, capacity |
| Apaleo import | `ApaleoToSnapshotMapper.MapSnapshot` | Remove hard filter `Type == "BedRoom"`; retain `MeetingRoom`, `EventSpace`, `ParkingLot`, and `services` metadata |
| Floor grid & routing | `FloorGrid.ValidatePlacement` / `RecomputeConnectivity` | Reuse corridor-door connectivity rule for new non-Corridor/non-Reception categories |
| Group/Block state | `SimulationWorld`, `MarketAndDemandSystem` (`EventVisitor`) | Add `EventGroupBlock`, `EventRfp`, `DayUseSlice`, `EventServiceSelection` aggregates + deterministic save/hash parity |
| Simulation execution | `SimulationEngine._systems` | Add `EventAndBlockSystem` (RFP generation, optional cutoff expiry, wash/release, Event Day execution, reveal scorecard emission) |
| Guest routing | `ReservationLifecycleSystem`, `GuestAgentSystem` | Support multi-guest event attendee spawning routed to `MeetingRoom`/`EventSpace` without violating 1:1 bedroom `Reservation <-> Unit` invariant |
| UI & Feedback | `BottomBuildBarView`, `HoteliumUiRoot`, `WorldFeedbackSystem` | Add event-room build buttons, `EventsPanel` (RFP inbox, Block status controls, DayUse calendar), `EventRevealModal` (4-score animated reveal) |

---

## 4. Risks & Guardrails

- **Do NOT force live Apaleo API calls** for gameplay events; keep Event RFPs deterministic via PCG32 and offline-first.
- **Avoid double-booking:** `Definite` blocks deduct inventory atomically from room/slice availability; `Optional` blocks only deduct when `isOptionalDeductingInventory == true`.
- **Keep retail stays intact:** Event attendees use a separate attendee/event-booking pool so existing bedroom `ReservationLifecycleSystem` tests remain stable.
- **Noise spillover is legible:** Warn players on RFP acceptance and in the world heatmap if an `EventSpace` sits adjacent to guest rooms without buffer corridors/soundproofing.
