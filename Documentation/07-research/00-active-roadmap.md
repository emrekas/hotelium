# Active Roadmap, Ship Gates & Open Todos

**Status:** Active source of truth (replaces archived research `00`–`18`). Waves A–J + Tycoon Depth Overhaul documented; Waves K–M active/planned; Waves N–P brainstormed.
**Cross-refs:** `01-wave-k-apaleo-events.md`, `02-economy-balance-reference.md`, `03-wave-lm-tech-ux-reference.md`, `04-tycoon-depth-research-floors-worldmap.md`, `docs/api/index.md`.

---

## 1. Wave Status (A–P)

| Wave | Scope | Status |
|---|---|---|
| **A–I** | Starter agents, MGT2 exterior/props/HUD, URP diorama, procedural audio, rounded skin, rivals, macro cycles, inspections, incidents, reviews, loans | Shipped |
| **J** | Empty-shell start (`EmptyGridWithStarterStub`), 10-step Bronze/Silver/Gold `MentorMissionState` (4/4/2), click-to-claim `MissionReward` cash+prestige, `MentorMissionCardView` | Shipped |
| **Tycoon Depth** | Day-by-day pacing (`6s/3s/1.5s/day` + `+1 Day`/`N`, calm daylight), 18-node hard-gated R&D tree (5 tracks), F1–F5 multi-floor + `Elevator` + 3D BFS, 8-country World Map & 6 concepts, 12 Executive Decision Cards, Restaurant/Spa (`04-tycoon-depth-research-floors-worldmap.md`) | Active / Spec |
| **K** | Apaleo Events & Group Blocks (`MeetingRoom`, `EventSpace`, `DayUse` slices, RFP → Prepare → Event Day → 4-score reveal) | Active / Next |
| **L** | Tactile Tile Furniture Placement & World Juice (`PlacedFurnitureItem`, `R` rotate, live heatmaps, dynamic guest anchors, world pops) | Planned |
| **M** | Supplies, Weekly Shift Grid & HQ Automation (`HousekeepingRoom` stock, red coverage gaps, `BackOffice` Purchasing/HR managers) | Planned |
| **N–P** | Brainstormed endgame & empire layer: Hotel Awards & Star Ceremonies, Franchise Licensing & Regional Managers, Rival Buyouts / Hostile Takeovers, Rooftop Bars & Penthouse Suites, Custom Brand Identity & Loyalty Program, Stock Market / IPO Endgame, Seasonal City Mega-Events | Brainstorm |

---

## 2. Active Wave Contracts (K–M)

### Wave K — Apaleo Events & Group Blocks
- **Full spec:** `01-wave-k-apaleo-events.md`.
- **Vertical slice:** `RoomCategory` + `BalanceConfig.RoomCategoryCosts` + `ApaleoToSnapshotMapper` (stop filtering non-`BedRoom` groups) → `EventAndBlockSystem` → `GuestAgentSystem` multi-attendee routing → `BottomBuildBarView` + `EventsPanel` + `EventRevealModal`.
- **Core features:** `MeetingRoom`/`EventSpace` build tools, `DayUse` morning/afternoon/evening slices, `Tentative -> Optional (cutoff) -> Definite -> Wash / Release / Cancel` block lifecycle, `Included` vs `Additional` catering/AV services, Event Day rush + mini-incidents, animated 4-score reveal (Venue / Service / Catering / Value).
- **Acceptance tests:**
  1. Block inventory deduction & optional cutoff expiry.
  2. `AutoRelease` vs `DoNothing` cutoff behavior.
  3. `Wash` attrition freeing unpicked rooms for retail sale.
  4. Event Day attendee surge & scorecard payout.
  5. Deterministic save/load hash parity.
- **Guardrail:** Decouple event attendees from 1:1 bedroom `Reservation <-> Unit` invariants.

### Wave L — Tactile Tile Furniture Placement & World Juice
- **Tech/UX spec:** `03-wave-lm-tech-ux-reference.md`.
- **Seams:** Migrate `PlacedRoom.InstalledFurnitureKeys` → `PlacedFurnitureItem(ItemKey, TileX, TileY, Rotation)` (with legacy migration); `BuildToolController` (`PlaceFurniture` cursor + `R` rotate); `RoomBlockView.BuildFurnitureProps`; `GuestProxyView.ApplyPose`; `OverlayController`; `WorldFeedbackSystem`.
- **Core features:** Direct in-room tile placement & rotation with green/red ghost + failure reason; live Quality/Comfort/Noise heatmap updates; dynamic guest sleep/sit anchors bound to placed furniture transforms; floating `+$` / `+Quality` / thought icons & progress rings.
- **Acceptance tests:**
  1. Bounds, collision, and doorway-clearance validation on placement.
  2. Undo/redo restoring exact tile & rotation.
  3. Legacy `InstalledFurnitureKeys` v1 save migration.
  4. Zero guest clipping when beds move.
- **Guardrail:** Validate connectivity/walkability on every furniture edit; never block doorways or trap staff.

### Wave M — Supplies, Weekly Shift Grid & Earned HQ Automation
- **Tech/UX spec:** `03-wave-lm-tech-ux-reference.md`.
- **Seams:** `EmployeeAiAndTaskSystem.CompleteTaskSideEffects` (replace flat cash deduction with consumable decrement); `HousekeepingRoom` storage cap; `Employee` (`ShiftStartMinuteOfDay`, `ShiftDurationMinutes`, preference/demand traits); `StaffPanel` (`ShiftCoverageView`); new `BackOffice` `RoomCategory` + desk/chair/PC workstation.
- **Core features:** Linens, toiletries, and breakfast/event catering stock levels with manual reorder + low-stock alerts; weekly shift coverage grid flagging red understaffed hours & employee demand violations; unlockable `BackOffice` where seated, on-shift **Purchasing Agent** (min-stock auto-reorder) and **HR Manager** (auto-hire & fill gaps) automate ops.
- **Acceptance tests:**
  1. Stock depletion blocks/slows cleaning until restocked.
  2. Min-stock threshold triggers auto-purchase **only** when Purchasing Agent is seated & on shift in `BackOffice`.
  3. Shift-gap detection & mid-week edit red flags.
  4. Deterministic save/load hash parity.
- **Guardrail:** Include bulk `Copy Day` / `Auto-Fill` helpers post-unlock; never add personal eat/sleep/shower chores.

### Wave N–P — Endgame Empire & Agency Brainstorm
- **Full spec:** `04-tycoon-depth-research-floors-worldmap.md` (Section 5).
- **Candidate features:** Dynamic Hotel Awards & Star Ceremonies · Franchise Licensing & Regional Managers · Rival Buyouts / Hostile Takeovers · Rooftop Bars & Penthouse Suites (`F5`) · Custom Brand Identity & Loyalty Program · Stock Market / IPO Endgame · Seasonal City Mega-Events.

---

## 3. Save-Compat & Verification Policy

- Execute **one wave per vertical slice**: Domain → Simulation → Application → Persistence → Unity UI → Tests.
- **Build & test gate:** `dotnet build -c Release` (0 warnings/errors), full `dotnet test -c Release`, `tools/sync-unity-libs.ps1`.
- **v1 JSON save compatibility:** Add new payload sections as **nullable** fields (`MentorMissions?`, etc.) in `SaveDtos` / `SavePayloadMapper` / `SimulationSnapshot`; legacy saves with `null` must load cleanly and re-hash deterministically.
- **Determinism:** PCG32-seeded sim; `SimulationStateHasher` parity required for every new aggregate.

---

## 4. Top-10 Steam Pitfalls (Review-Backed)

| # | Pitfall | Evidence | Mitigation |
|---|---|---|---|
| 1 | Inert guests with no visible wants | Bear and Breakfast | Needs-based AI + visible thought bubbles |
| 2 | Autosave/crash progress loss (#1 killer) | Hotel Magnate | Deterministic saves + autosave regression tests |
| 3 | Waiting-gated idle progression | Hotel Magnate, MGT2 | Active RFPs, templates, blueprints, night reports |
| 4 | Item-spam prestige meta | Two Point Hospital | Cap prestige per room; synergy + condition over count |
| 5 | Positioning/depth mismatch | Bear and Breakfast | Match store framing to real sim depth before EA |
| 6 | Complexity-wall onboarding | Software Inc. | F1–F6 hotkeys + pinned mentor checklist, no forced tour |
| 7 | Dishonest auto-furnish (over-fills, still charges) | MGT2 | Charge only placed items; enforce room capacity |
| 8 | Modal popup floods for routine events | Big Ambitions, CS2 | Bottom-left grouped (`×N`) notification queue |
| 9 | Facility edits silently unassign/lock staff | Hotel Architect, Hotel Magnate | Preserve assignments; reassignment preview + confirm |
| 10 | Hardcoded strings / localization debt | MGT2 (top-5 negative) | String table from day 1; zero UI literals |

---

## 5. Commercial-Safety, License Traps & Attribution Checklist

### License Traps
- **Quaternius (QAL v1.0):** Free for commercial games, no credit required, **no raw-asset resale/redistribution** as packs/templates. Commit only used meshes/materials.
- **KayKit / Kenney (CC0):** Commercial OK, no attribution required; same no-raw-resale rule applies to KayKit. (`city-kit-commercial` is CC0; standard City Kit is separate.)
- **Sonniss GDC (custom royalty-free):** Unlimited projects, lifetime, no credit required; **no redistribution as sound library/templates** and **no AI training**.
- **Freesound:** **CC0 only.** Log item URL + creator + `"Creative Commons 0"` on download; skip CC-BY-NC.
- **Fonts (Inter / Plus Jakarta Sans / DM Sans, SIL OFL 1.1):** Bundle `OFL.txt` beside each `.ttf`; never sell standalone or rename with Reserved Font Name.
- **Icons (Lucide ISC / Tabler MIT):** Commercial OK; SVG→PNG for Unity uGUI.
- **External data:** Open-Meteo ERA5 (**CC BY 4.0** — credit `"Weather data by Open-Meteo.com"`), Nager.Date (**MIT**), OpenHolidays (**ODbL** — credit + share-alike on DB), OSM if used (**ODbL**).

### 7-Item Ship Checklist
1. Ship `CREDITS.md` + in-game Credits screen listing all asset/font/audio/data licenses.
2. Never redistribute raw asset packs; re-import only used meshes/materials/audio.
3. Log Freesound item URL + CC0 license for every downloaded sound (skip non-CC0).
4. Bundle `OFL.txt` alongside every `.ttf` OFL font in the build.
5. Verify license files inside each zip on first import.
6. **Trademark / IP hygiene:** Invent fictional hotel/city names & original trade dress; no real hotel brands, logos, seals, or copied photos.
7. **Offline-first data:** Bake Open-Meteo ERA5 / Nager.Date / OpenHolidays into static developer-refreshed snapshots at ship time — **zero live API calls**, **zero PII**, read-only integrations only.

---

## 6. Carried-Over Open Todos (from Handoff & Overnight Polish Notes)

1. **Main Menu / ESC Pause visual playtest:** Launch `Hotelium.exe -screen-fullscreen 0 -screen-width 1600 -screen-height 900` and verify Main Menu over orbiting 3D diorama, Continue/New/Load/Settings flows, Pause + 4-tab `PauseSettingsModal`, Game Over `Main Menu` button, plus `RoomInspectorPanel` scroll/footer spacing, `FinancePanel` `7d`/`14d`/`30d` pills, `LiveSidebarView` empty-state card, and Rocketbox animations across a multi-room hotel.
2. **Unused backup asset (`42.6 MB`):** Decide keep vs delete `Unity/Assets/ThirdParty/StreetProps/Street Props Pack.fbx` (CC BY 4.0; replaced by Greanapple Downtown City Kit).
3. **Empty probe folder:** Delete empty subfolders under `Unity/Assets/ThirdParty/VinishDev/`.
4. **Staff uniform decision:** Housekeepers currently reuse Rocketbox `Chef_Female_01` / `Business_Female_02` — decide whether to repaint a custom teal/navy uniform texture on one avatar.
