# Wave K — Apaleo Events & Group Blocks Spec

**Goal:** Turn verified Apaleo PMS primitives (`docs/api/`, never `./specs/`) into an active MGT2-style **RFP → Prepare → Event Day → 4-Score Reveal** project loop. Webhooks deferred; all gameplay RFPs are offline-first and deterministic (PCG32).

---

## 1. Verified Apaleo Schemas (`docs/api/`)

### 1.1 `inventory/UnitGroupModel`
- **`type` enum:** `BedRoom | MeetingRoom | EventSpace | ParkingLot` (plus `Other` on read).
- **Key fields:** `id`, `code`, `maxPersons`, `memberCount`, `rank`, `connectedUnitGroups[]` (`memberCount`, `maxPersons`).
- **Gameplay mapping:** Match RFP demand to sleeping inventory (`BedRoom`), daytime sessions (`MeetingRoom` / `EventSpace`), guest parking (`ParkingLot`), and combinable/divisible ballrooms (`connectedUnitGroups`).

### 1.2 `booking/GroupModel` & `BlockModel`
- **`CreateGroupModel` (`POST /booking/v1/groups`):** `name`, `booker` (`BookerModel`: `lastName` req, `company`), `propertyIds[]`, `paymentAccount` / `registeredCard`. Read `GroupModel` adds `from`, `to`, `blocks[]`, `hasActivePaymentAccount`.
- **`CreateBlockModel` (`POST /booking/v1/blocks`):** `groupId`, `ratePlanId`, `from`, `to`, `grossDailyRate` (`MonetaryValueModel`), `timeSlices[]` (`CreateBlockTimeSliceModel.blockedUnits`), `marketSegmentId`, `promoCode` / `corporateCode`.
- **`BlockModel`:** `status` enum (`Tentative | Definite | Canceled | Optional`), `pickedReservations`, `timeSlices[]` (`blockedUnits`, `pickedUnits`, `baseAmount`, `totalGrossAmount`), `optionalCutoff`, `optionalCutoffBehavior` (`DoNothing | AutoRelease`), `isOptionalDeductingInventory`, `actions[]` (`ActionModel` + `NotAllowedBlockActionReason`).
- **`PickUpReservationsModel` (`POST /booking/v1/groups/{id}/reservations`):** Picks individual reservations from a `Definite` block using `blockId`, `arrival`, `departure`, `adults`, `services[]`, `primaryGuest`.

### 1.3 `settings/TimeSliceDefinitionModel`
- **Key fields:** `id`, `name`, `template` enum (`DayUse | OverNight`), `checkInTime`, `checkOutTime`, `isUsed`. Bound via `RatePlan.timeSliceDefinitionId`.
- **`DayUse` slots:** Custom non-overlapping Morning / Afternoon / Evening slices let one `MeetingRoom` or `EventSpace` earn revenue across multiple sessions per day. `OverNight` governs lodging blocks.

### 1.4 `rateplan/ServiceModel` & `RatePlanModel`
- **`ServiceModel`:** `defaultGrossPrice`, `pricingUnit` (`Room | Person`), `postNextDay`, `availability` (`mode`: `Arrival | Departure | Daily`, `quantity` quota, `daysOfWeek[]`), `accountingConfigs[]` (`serviceType`: `Other | Accommodation | FoodAndBeverages`), `channelCodes[]`.
- **`RatePlanModel.includedServices[]` (`RatePlanServiceModel`):** `serviceId`, `grossPrice`, `pricingMode` enum (`Included | Additional`).
- **Gameplay mapping:** Catering/breakfast (`FoodAndBeverages`, `Person`, `Daily`), limited AV/staging (`Other`, `Room`, `availability.quantity`), bundled DDR packages (`Included`) vs optional pickup upsells (`Additional`).

---

## 2. Block Lifecycle State Machine

```mermaid
stateDiagram-v2
    [*] --> Tentative: Create Block (non-deducting inquiry)
    Tentative --> Definite: confirm (deducts inventory, unlocks pickup)
    Tentative --> Optional: set-to-optional (hold + cutoff date)
    Optional --> Tentative: cutoff-optional (AutoRelease)
    Definite --> Tentative: release (requires 0 picked)
    Definite --> Definite: wash (drop unpicked attrition) / amend
    Tentative --> Canceled: cancel
    Definite --> Canceled: cancel (requires 0 active res)
```

| State | Deducts Inventory? | Key Transition Rules |
|---|---|---|
| `Tentative` | No | Inquiry/draft; can `confirm`, `set-to-optional`, or `cancel`. |
| `Optional` | Only if `isOptionalDeductingInventory == true` | Carries `optionalCutoff` countdown; at cutoff executes `AutoRelease` → `Tentative` or `DoNothing`. |
| `Definite` | Yes (atomic) | Unlocks `PickUpReservationsModel`; `wash` frees unpicked attrition rooms for retail; `release` requires 0 picked; `cancel` requires 0 active reservations. |
| `Canceled` | No | Terminal; inventory restored. |

---

## 3. Core Playable Loop

1. **Incoming RFP (Offer Phase):** `Group` = client deal (`TechConf Europe`, `Miller-Chen Wedding`, `Nordic Sales Retreat`); `Block` = space + bedroom allotment (`Tentative` or `Optional` with visible cutoff timer).

| Archetype | Slices / Rooms | Bundled Services | Risk / Multiplier |
|---|---|---|---|
| Tech Workshop | `DayUse` Morning/Afternoon, `MeetingRoom` | AV + coffee (`Included`) | Low risk, steady cash |
| Corporate Retreat | `OverNight` 3-night `BedRoom` block + `MeetingRoom` | Catering + AV | Wash / attrition risk |
| Wedding Banquet | `EventSpace` + 6 blocked `BedRoom`s | Catering | High payout, **noise spillover** to adjacent bedrooms |
| VIP Product Launch | `EventSpace` Evening slice | Full AV/staging | High prestige mult, zero-tolerance service bar |

2. **Negotiate & Prepare:** Accept (`Confirm` → `Definite`), Counter-Rate, Hold `Optional` (buy time before cutoff), Decline, or `Wash` unpicked rooms later. Configure `Included` vs `Additional` services (catering, AV projector, parking). Build/upgrade `MeetingRoom`/`EventSpace`, place seating/buffet/AV props, verify corridor connectivity & staff coverage.
3. **Event Day Rush:** Attendees burst-spawn for the active `DayUse` slice; live world gauge ticks Venue / Service / Catering / Value. Mini-incidents fire: projector failure, coffee/catering low, adjacent-room noise complaint.
4. **Post-Event 4-Score Reveal:** Animated modal scores **Venue / Service / Catering / Value** one-by-one with causal evidence lines (e.g., `"Spotless AV setup"`, `"Catering ran short"`, `"Adjacent room heard banquet noise"`). Awards contract payout + performance bonus + prestige + **Repeat Client Relationship Tier** (unlocks larger RFPs).

---

## 4. `src/` Integration Seam Table (Wave K)

| Area | Existing Seam | Required Change |
|---|---|---|
| Domain enums & costs | `RoomCategory` (`DomainEnums.cs`), `BalanceConfig.RoomCategoryCosts`, `RoomSizeSpec.SatisfiedBy` | Add `MeetingRoom`, `EventSpace` (reserve `BackOffice` for Wave M); add costs, min dims, capacity |
| Apaleo import | `ApaleoToSnapshotMapper.MapSnapshot` | Remove hard filter `Type == "BedRoom"`; retain `MeetingRoom`, `EventSpace`, `ParkingLot`, and `services` metadata |
| Floor grid & routing | `FloorGrid.ValidatePlacement` / `RecomputeConnectivity` | Reuse corridor-door connectivity rule for new non-Corridor/non-Reception categories |
| Group/Block state | `SimulationWorld`, `MarketAndDemandSystem` (`EventVisitor`) | Add `EventGroupBlock`, `EventRfp`, `DayUseSlice`, `EventServiceSelection` + deterministic save (`nullable` v1 JSON) / hash parity |
| Simulation execution | `SimulationEngine._systems` | Add `EventAndBlockSystem` (RFP generation, optional cutoff expiry, wash/release, Event Day execution, 4-score emission) |
| Guest routing | `ReservationLifecycleSystem`, `GuestAgentSystem` | Spawn multi-guest attendees into `MeetingRoom`/`EventSpace` via separate pool (keep 1:1 bedroom `Reservation <-> Unit` invariant) |
| UI & Feedback | `BottomBuildBarView`, `HoteliumUiRoot`, `WorldFeedbackSystem` | Add event-room build buttons, `EventsPanel` (RFP inbox, Block state controls, `DayUse` calendar), `EventRevealModal` (4-score reveal) |

---

## 5. Risks & Guardrails

- **Offline-first:** Zero live Apaleo API calls; PCG32 deterministic RFPs.
- **No double-booking:** Atomic inventory deduction on `Definite` (and `Optional` when `isOptionalDeductingInventory == true`).
- **Protect retail stays:** Separate event-attendee pool from bedroom `ReservationLifecycleSystem`.
- **Noise legibility:** Warn on RFP acceptance and show heatmap spillover if `EventSpace` abuts guest bedrooms without buffer corridors/soundproofing.
