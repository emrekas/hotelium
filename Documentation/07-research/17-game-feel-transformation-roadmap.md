# Game-Feel Transformation Roadmap (Waves J–M)

**Document type:** Implementation roadmap & wave specification
**Status:** Proposed (Wave J in active execution)
**Version:** 1.0
**Last updated:** 2026-12-25
**Purpose:** Transform Hotelium from a passive PMS dashboard into an active, tactile tycoon game by combining Big Ambitions progression, Apaleo Events active projects, and Mad Games Tycoon 2 spatial craft & world juice.
**Related:** [00-action-plan-and-priorities.md](00-action-plan-and-priorities.md), [01-mad-games-tycoon-2-mechanics-and-ux.md](01-mad-games-tycoon-2-mechanics-and-ux.md), [15-big-ambitions-mechanics-and-ux.md](15-big-ambitions-mechanics-and-ux.md), [16-apaleo-events-and-group-blocks-design.md](16-apaleo-events-and-group-blocks-design.md)

---

## 1. Diagnosis — Why Hotelium Needed Waves J–M

Prior waves (A–I) delivered deep simulation systems (rivals, macro cycles, inspections, incidents, reviews, loans, URP diorama visuals, UI overhaul). Yet minute-to-minute play felt passive:

1. Players dropped into an already-working 6-room hotel (no rags-to-riches hook or mentor pull).
2. No active project loop comparable to MGT2's *Craft -> Risk -> Reveal*.
3. Furniture bought as text rows in `RoomInspectorPanel` rather than placed/rotated on floor tiles.
4. Operational friction (consumables, shift gaps) either abstracted to flat cash deductions or solved before play began.

---

## 2. Wave Overview

| Wave | Name | Primary Inspiration | Player-Facing Payoff | Status |
|---|---|---|---|---|
| **J** | Empty-Shell Start & Mentor Mission Chain | Big Ambitions (Uncle Fred) | Start from scratch; always-visible Bronze/Silver/Gold goal card with tips, quick-jumps, and click-to-claim cash + prestige rewards | In progress |
| **K** | Apaleo Events & Group Blocks | Apaleo PMS + MGT2 Projects | `MeetingRoom`/`EventSpace` + `DayUse` slots; incoming Event RFPs; `Tentative`/`Optional`/`Definite` blocks; Event Day rush; 4-score Reveal modal | Planned |
| **L** | Tactile Tile Furniture Placement & World Juice | MGT2 + Big Ambitions Interior Designer | Place/rotate props directly on room tiles; live green heatmap shifts; dynamic guest bed/seat anchoring; loud world-space pops & thought bubbles | Planned |
| **M** | Supplies, Weekly Shift Grid & Earned HQ Automation | Big Ambitions (`BizMan` & HQ) | Consumable stock (linens, toiletries, catering) in `HousekeepingRoom`; visual shift coverage grid with red gaps/demands; unlock `BackOffice` + Purchasing/HR Managers | Planned |

---

## 3. Detailed Wave Specifications

### Wave J — Empty-Shell Start & Mentor Mission Chain
- **Default start mode:** Change `GameBootstrap._defaultStartMode` and `PropertyBrowserModal` fallback to `PropertyStartMode.EmptyGridWithStarterStub` ("Start From Scratch (Recommended)"), keeping `AutoPlaceImportedRooms` available as "Pre-Built Hotel (Sandbox)".
- **Domain (`src/Hotelium.Domain/Operations/MentorMissionState.cs`):**
  - 10 sequential missions across Bronze (4), Silver (4), Gold (2) covering first room -> 3 rooms -> front desk/cleaning hires -> first check-in -> 3 props -> Housekeeping -> Staff Room -> 5 check-outs -> 65 reputation -> 8 rooms.
  - Explicit **click-to-claim** payout (`TransactionCategory.MissionReward`) + Prestige points so simulation economics never mutate silently on existing determinism/E2E tests.
- **Simulation & Persistence:** `MentorMissionSystem`, cumulative check-in/check-out/incident counters on `MentorMissionState`, immediate pause-responsive evaluation on player commands, full parity in `SimulationSnapshot`, `SimulationStateHasher`, `SaveDtos` (nullable `MentorMissions?` for legacy saves), and `SavePayloadMapper`.
- **Unity UI:** Top-left collapsible `MentorMissionCardView` with tier badge, progress bar, mentor tip, action shortcut, and gold `"CLAIM"` button wired to `HoteliumUiRoot` events & audio cues.
- **Acceptance tests (`WaveJMentorMissionTests.cs`):** Empty start initializes `M01`, pause-time room place flips ready-to-claim, claim pays exact cash/prestige and advances to `M02`, double/premature claim rejected, save/load preserves state & deterministic hash, legacy save (`MentorMissions == null`) loads cleanly.

### Wave K — Apaleo Events & Group Blocks
- **Seams:** `RoomCategory`, `BalanceConfig.RoomCategoryCosts`, `ApaleoToSnapshotMapper` (stop filtering out non-`BedRoom` groups), `EventAndBlockSystem`, `GuestAgentSystem` multi-attendee event routing, `BottomBuildBarView`, new `EventsPanel` + `EventRevealModal`.
- **Core features:** `MeetingRoom` & `EventSpace` build tools, `DayUse` morning/afternoon/evening slices, `Tentative -> Optional (cutoff) -> Definite -> Wash / Release / Cancel` block lifecycle, `Included` vs `Additional` catering/AV services, Event Day rush & mini-incidents, animated 4-score reveal (Venue / Service / Catering / Value).
- **Acceptance tests:** Block inventory deduction & cutoff expiry, `AutoRelease` vs `DoNothing`, `Wash` attrition freeing unpicked rooms, Event Day attendee surge & scorecard payout, deterministic save/load hash.
- **Key risk:** Keep event attendees decoupled from 1:1 bedroom `Reservation <-> Unit` invariants.

### Wave L — Tactile Tile Furniture Placement & World Juice
- **Seams:** `PlacedRoom.InstalledFurnitureKeys` (migrate to `PlacedFurnitureItem(ItemKey, TileX, TileY, Rotation)` with legacy key migration), `BuildToolController` (`PlaceFurniture` tile cursor + `R` rotate), `RoomBlockView.BuildFurnitureProps`, `GuestProxyView.ApplyPose`, `OverlayController`, `WorldFeedbackSystem`.
- **Core features:** Direct in-room tile placement & rotation with valid/blocked ghost preview, live Quality/Comfort/Noise heatmap shifting toward green as props drop, dynamic guest sleep/sit anchor positions tied to placed furniture transforms (eliminating hardcoded bed offsets), richer world-space floating `+$` / `+Quality` / thought icons & progress rings.
- **Acceptance tests:** Bounds/collision/doorway-clearance validation on tile placement, undo/redo restoring exact tile & rotation, legacy `InstalledFurnitureKeys` save migration, zero guest-clipping when beds move.
- **Key risk:** Do not block doorways or trap staff pathfinding; validate connectivity/walkability on every furniture edit.

### Wave M — Supplies, Weekly Shift Grid & Earned HQ Automation
- **Seams:** `EmployeeAiAndTaskSystem.CompleteTaskSideEffects` (replace flat cash deduction with consumable inventory decrement), `HousekeepingRoom` storage capacity, `Employee` (`ShiftStartMinuteOfDay`, `ShiftDurationMinutes`, new shift preference/demand traits), `StaffPanel` (`ShiftCoverageView`), new `BackOffice` `RoomCategory` + workstation requirement.
- **Core features:** Linens, toiletries, and breakfast/event catering stock levels with manual reorder deliveries + low-stock alerts; interactive weekly shift coverage grid highlighting red understaffed hours & employee demand violations; unlockable `BackOffice` HQ room where seated **Purchasing Agent** (min-stock auto-reorder) and **HR Manager** (auto-hire & fill gaps) automate early-game pain.
- **Acceptance tests:** Stock depletion blocking/slowing cleaning until restocked, min-stock threshold triggering auto-purchase only when Purchasing Agent is on shift in `BackOffice`, shift-gap detection, deterministic save/load parity.
- **Key risk:** Avoid Big Ambitions menu fatigue—include bulk "Copy Day" / "Auto-Fill" helpers once unlocked, and never add personal eat/sleep chores.

---

## 4. Sequencing & Verification Policy

- Execute one wave at a time with full vertical slice (Domain -> Simulation -> Application -> Persistence -> Unity UI -> Tests).
- Every wave must pass `dotnet build -c Release` (0 warnings/errors), full `dotnet test -c Release`, `tools/sync-unity-libs.ps1`, and preserve backward compatibility for older v1 JSON saves via nullable payload sections.
