# Mad Games Tycoon 2 — Binary Architecture Teardown (REA)

**Document type:** External-game static reverse-engineering dossier
**Status:** Complete (static metadata & CIL member inspection)
**Version:** 1.0
**Last updated:** 2026-12-26
**Purpose:** Record concrete architectural patterns observed inside Mad Games Tycoon 2's shipped `Assembly-CSharp.dll` and external data files via REA, and map them directly onto Hotelium's spatial UX and future waves.
**Related:** [00-action-plan-and-priorities.md](00-action-plan-and-priorities.md), [01-mad-games-tycoon-2-mechanics-and-ux.md](01-mad-games-tycoon-2-mechanics-and-ux.md), [17-game-feel-transformation-roadmap.md](17-game-feel-transformation-roadmap.md)

---

## Evidence Scope & Provenance

- **Target:** `Mad Games Tycoon 2_Data/Managed/Assembly-CSharp.dll` (3,034,624 bytes, PE32 AnyCPU, `v4.0.30319`)
- **SHA-256:** `38e32c3372f9d8d9f1cc472c43b62168f3d4003007ecd13e6a854108d076ea17`
- **Module MVID:** `540f0e40-727e-4ed5-a8b6-1d988c4ec8e4`
- **REA Evidence IDs:**
  - Artifact metadata & classification: `ev_712fa5d7` (parent `ev_79955b18`)
  - Type inventory: `ev_e98434a0` (parent `ev_f93efb3d` — 1,335 TypeDefs, partial metadata cap; targeted inspections below are complete)
  - Grid / Room systems (`mapScript`, `buildRoomScript`, `roomScript`, `roomDataScript`, `copyRoomScript`): `ev_9d055b31` (parent `ev_d0eb21a5`)
  - Agents / Objects / Picking (`characterScript`, `movementScript`, `objectScript`, `pickObjectScript`, `pickCharacterScript`): `ev_39cb6bf9` (parent `ev_60e1de50`)
  - Core / Save / GUI (`mainScript`, `savegameScript`, `GUI_Main`): parent `ev_575e43d1`
  - Camera / Tabs / Games / Publishers (`roomButtonScript`, `GUI_Tabs`, `cameraMovementScript`, `gameScript`, `publisherScript`): `ev_7a16ffc7` (parent `ev_5d2f7881`)
  - Feature inventory (enums & constants): `ev_2e211f48`
  - QoL / Review / Hire / Pop helpers (`autoInventarScript`, `uiRoomMouseOver`, `arbeitsmarkt`, `reviewText`, `moneyPop`): `ev_2cc80f7a` (parent `ev_d3fba7e5`)
- **Limitations:** Static metadata, symbol, field, and member inspection only — **no code was executed and no full C# method bodies were decompiled**. Exact numerical formulas and runtime branch outcomes remain unknown unless separately inspected.

---

## 1. Engine & Package Stack

- **Runtime:** Unity Mono (`v4.0.30319`, AnyCPU, IL-only), solo-developer codebase (Eggcode / Stefan Pohl per `Credits.txt`).
- **Scenes:** 9 bundled scenes (`level0`–`level8`, largest scene `level6` at ~89 MB).
- **Scale (`Assembly-CSharp.dll`):** 1,335 `TypeDef` rows, 14,717 `Field` rows, 11,865 `MethodDef` rows, 2,924 `MemberRef` rows.
- **Third-party packages shipped in `Managed/`:**
  - `AstarPathfindingProject` (tile/grid navigation)
  - `Mirror` + `FizzySteamworks` + `kcp2k` / `Telepathy` / `SimpleWebTransport` (multiplayer via 68 `s_*` server / 31 `c_*` client packet types)
  - `Vectrosity` (3D room-support/link lines)
  - Easy Save 3 (`es3file` field in `savegameScript`)
  - `HBAO.Runtime` + `Unity.Postprocessing.Runtime`
  - `Unity.TextMeshPro`
  - `Whinarn.UnityMeshSimplifier.Runtime` + PolyFew (`BrainFailProductions.PolyFew`)

---

## 2. Core Simulation Architecture (`mainScript`)

- Single god-manager (`mainScript`: 335 fields, 155 methods) owns:
  - Simulation clock (`dayTimer`, `gameSpeed`, `gameSpeedOrg`, `pauseGame`, `UpdateTime`)
  - Economy & credit (`money`, `kredit`, `Pay`, `Earn`, `GetKreditlimit`, `PayBankZinsen`)
  - Global market state (`trendGenre`, `trendAntiGenre`, `trendTheme`, `trendAntiTheme`, `globalEvent`, `globalEventWeeks`)
  - Entity registries (`FindCharacters`, `FindRobots`, `FindMuell`, `FindObjects`, `FindPublishers`, `FindEngines`, `FindPlatforms`, `FindRooms`)
- **Multi-rate tick cadence:**
  - Per-frame `UpdateObjectsAndChars` drives custom `UpdateMe()` methods on staff and objects rather than relying on individual Unity `MonoBehaviour.Update()` overhead.
  - `WochenUpdates` and `MonatlicheUpdates` handle weekly/monthly economy, genre popularity, trend shifts, game pass metrics, bank warnings, and rival AI (`publisherScript`, 85 methods).

---

## 3. Grid, Room Building & Spatial QoL

### `mapScript` (30 fields, 31 methods)
- Parallel 2D structural arrays: `mapRoomID`, `mapRoomScript`, `mapDoors`, `mapWindows`, `mapBlock`, `mapBlockDoor`, `mapBuilding`.
- Parallel layout-preview arrays: `mapRoomID_LAYOUT`, `mapRoomTyp_LAYOUT`, `mapDoors_LAYOUT`, `mapWindows_LAYOUT`.
- Live spatial heatmap arrays feeding `DrawFilter`:
  - `mapMuell` (trash/pollution, refreshed by `UpdateMapMuell`)
  - `mapWaerme` (temperature/heating)
  - `mapAusstattung` (equipment/decor quality)

### `roomDataScript` (17 room types)
- `floor`, `entwicklung`, `forschung`, `qa`, `grafikstudio`, `soundstudio`, `marketing`, `support`, `hardware`, `lager`, `motion`, `wc`, `aufenthalt`, `training`, `produktion`, `server`, `werkstatt` (plus `free`).

### `buildRoomScript` (40 fields, 40 methods)
- Drag-to-build / resize preview (`CreateRoomVorschau`, `ResizeRoom`, `CreateOldRoomLayout`).
- **Largest-inscribed-rectangle badge anchor:** `GetBiggestRoomQuad` -> `QuaderSize` / `QuaderSizeTest` -> `FindUiPosition` centers the room's floating UI badge inside arbitrary L-shaped rooms without clipping walls.
- **Batched navigation updates:** `UpdatePathfindingNextFrame` defers A* rescans so bulk room/object placement only rescans once.

### `copyRoomScript` (33 fields, 17 methods)
- First-class 1-click **Copy Room** (`InitCopyRoom`, `CreateRoom_CopyRoom`) and **Move Room** (`InitMoveRoom`, `CreateRoom_MoveRoom`) operating on tiles, doors, windows, and furniture together.
- Computes combined `GetRoomPrice` + `GetObjectPrice` and validates collision (`CheckRoomCollision`) with material tinting (`SetMaterial`).

### `autoInventarScript` (29 fields, 38 methods)
- Rule-driven layered furniture auto-placement (`FillAutomaticInventar`) using explicit placement constraints:
  - Wall/corner/window filters (`SETTING_NurAnWall`, `SETTING_NichtAnWall_*`, `SETTING_NichtInEcke`, `CheckMapWindows`, `SETTING_Doppelt`).
  - Category passes: `QUALITY_WandObjects`, `QUALITY_BilderKlein`, `QUALITY_Schrank`, `QUALITY_Pflanzen`, `QUALITY_Lampen`, `QUALITY_Tische`, `QUALITY_Teppich`, `SONDER_Heizung`, `SONDER_Misc`.
  - Per-room recipes (`ROOM_Development`, `ROOM_WC`, `ROOM_Aufenthalt`, `ROOM_Server`, etc.).

### `roomScript` (91 fields, 117 methods)
- **Task-as-component:** each room binds one of 28 `task*` script types (`myTaskGame`, `myTaskForschung`, `myTaskBugfixing`, `myTaskTraining`, `myTaskSupport`, `myTaskUnterstuetzen`, `myTaskPolishing`, etc.).
- Draws 3D curved/line links (`DrawRoomLine`, `DrawLine`, `ROOMLINE_cameraPos`) to show support relationships between rooms.
- Tracks capacity & alerts (`arbeitsplaetze`, `lagerplatz`/`lagerplatzUsed`, `serverplatz`/`serverplatzUsed`, `serverDown`, `serverOverheat`, `isCrunchTime`).

---

## 4. Objects & Needs Fallback (`objectScript`)

- Single monolithic `objectScript` (117 fields, 43 methods) avoids deep inheritance hierarchies:
  - **Room-allowance flags:** `canSet_Floor`, `canSet_Development`, `canSet_Research`, `canSet_QA`, `canSet_WC`, `canSet_Aufenthalt`, etc.
  - **Role flags:** `isArbeitsplatz`, `isHeizung`, `isServer`, `isLager`, `isMaschine`, `isMuelleimer`, `isPlant`, `isWC`, `isSink`, `isHandtrockner`, `isMedizinSchrank`, `isFreezer`, `isTV`, `isRadio`, `isArcade`, `isDart`, `isMinigolf`, `isLaufband`, `isPiano`, `isRobotClean`.
  - **Prefab interaction anchors:** `vWaypoint`, `vPointMale`, `vPointFemale`, `vEulerMale`, `vEulerFemale`, `exitPointMale`, `exitPointFemale`, plus occupancy lock (`besetztCharID`, `inUse`).
  - **Consumables & stats:** `qualitaet`, `ausstattung`, `waerme`, `kaelte`, `motivationRegen`, `aufladungenMax` / `aufladungenAkt`, `monatsKosten`.
  - **Ghost-object fallback:** `isGhost`, `isGhostMuelleimer`, `isGhostDrink`, `isGhostWC`, `isGhostSink`, `isGhostPlant`, `isGhostPause1..4` allow `characterScript.GoToGhostObject` to degrade gracefully when real facilities are missing.

---

## 5. Staff, Needs, Perks & Pathfinding

### `characterScript` (115 fields, 100 methods)
- **Dual-timer simulation loop:**
  - `timerUpdateBeduerfnisse` ticks 9 needs (`durst`, `hunger`, `klo`, `waschbecken`, `muell`, `giessen`, `pause`, `freezer`, `krank`).
  - `timerUpdateWork` ticks active `WORK_*` task progress (`WORK_Game`, `WORK_Forschung`, `WORK_Bugfixing`, `WORK_Polishing`, `WORK_Training`, `WORK_Support`, `WORK_Untersteutzen`, etc.).
- **World-space floating pop pool (`ePop_*`):** `ePop_Gameplay`, `ePop_Grafik`, `ePop_Sound`, `ePop_Technik`, `ePop_Bug`, `ePop_BugRemove`, `ePop_Forschung`, `ePop_Marketing`, `ePop_Support`, `ePop_QA`, `ePop_Training`, `ePop_Hype`, `ePop_BeduerfnisErfuellt`, `ePop_BeduerfnisNichtErfuellt`, `ePop_Arzt`, `ePop_Hardware`.
- **Direct status icons:** `uiNoRoom`, `uiSprechblase`, `uiKrank`, `uiLeitenderDesigner`, `uiFrieren`, `uiGarbage`, `uiUeberfuellt`, `uiLowQuality`, `uiWorkProgress_Image`.
- **Direct tactile assignment:** `PickUp` / `DropChar` via `pickCharacterScript`, plus rubber-band group selection (`gummibandScript`, `PickupGroupWithKey`, `SelectGroup`).

### `arbeitsmarkt` (30 perks)
- Positive: `perk_player`, `perk_starDesigner`, `perk_noPause`, `perk_noBugs`, `perk_loyal`, `perk_talent`, `perk_glueck`, `perk_sport`, `perk_sauber`, `perk_naturfreund`, `perk_bescheiden`, `perk_fuehrung`, `perk_allrounder`, `perk_menschenfreund`, `perk_pixelArtist`, `perk_portSpecialist`, `perk_serienDesigner`, `perk_engineExperte`, `perk_noCritic`, `perk_arbeitstier`, `perk_effizient`.
- Negative: `perk_krank`, `perk_frieren`, `perk_klo`, `perk_unordentlich`, `perk_gierig`, `perk_immunschwach`, `perk_unbelastbar`, `perk_unkonzentriert`, `perk_untalentiert`.

### `movementScript` & Performance
- Deferred A* grid scans (`UpdatePathfindingNextFrame`) prevent frame spikes during rapid editing.
- `characterLodScript` + `charAnimationLOD` swap animations at distance; `skinnedMeshCombineScript` trims draw calls.
- `moneyPop` floats world-anchored currency deltas toward the camera (`myPosition`, `camera_`, `myTimer`).

---

## 6. UI, External Data & Save Architecture

- **Flat prefab-driven UI:**
  - 1 central `GUI_Main` hub (81 fields, 222 methods) hosting `TopNews` / `LeftNews` generators, `UpdateBankWarningIcon`, `UpdateSauerBugsIcon`, `UpdateAwardBonusIcon`, `UpdateTrend`.
  - 381 `Menu_*` modal panels (notable density: `Menu_Dev*` 65, `Menu_Stats*` 54, `Menu_W*` 27, `Menu_Statistics*` 15, `Menu_DevGame*` 13).
  - 159 `Item_*` list-row prefabs.
  - World-anchored `roomButtonScript` (87 `BUTTON_*` handlers) acting as the room's contextual action hub + `uiRoomMouseOver` hover sorting.
- **External data-driven content (`Extern/Text/`):**
  - 26 `[TAG]value` files in `DATA/` (`AntiCheat`, `CopyProtect`, `DevLegends`, `EngineFeatures`, `GameplayFeatures`, `Genres`, `Hardware`, `HardwareFeatures`, `Licence`, `Npc*`, `Platforms`, `Publisher`, random name pools).
  - 20 localized language folders (`EN/` has 10 files including `Objects_EN.txt` [189 lines], `Review_EN.txt` [bucketed template blocks like `[GAMEPLAY_10]`..`[END]` parsed by `reviewText`], `Text_EN.txt`, `Tutorial_EN.txt`, `ContractWork_EN.txt`).
  - Runtime PNG loading via `mainScript.LoadPNG` (`CompanyLogos`: 406, `Icons_Platforms`: 272, `Icons_Hardware`: 66, `Icons_Genres`: 38, `Screenshots`: 903).
- **Save architecture (`savegameScript`):**
  - Easy Save 3 (`es3file`) with explicit `saveGameVersion` / `IsSaveGameOutdatet`.
  - Dedicated `Save*` / `Load*` methods per subsystem (`SaveGlobals`, `SaveMitarbeiter`, `SaveObjects`, `SaveRooms`, `SaveTasks`, `SaveGames`, `SavePublisher`, etc.) followed by ID-to-reference rebinding (`SetRoomScripts`).

---

## 7. Actionable Mapping to Hotelium

### Immediate Spatial UX Upgrades (Shipped alongside this dossier)
1. **1-Click Room Clone (`copyRoomScript` pattern):** `BuildToolMode.CloneRoom`, `RoomInspectorPanel` `Clone` button, and `Ctrl+D` shortcut let players stamp identical rooms + furniture without saving a named blueprint first.
2. **Spatial Overlay Readouts, Continuous Condition Gradient & Legend Pill (`DrawFilter` pattern):** `OverlayController` continuous `ConditionScore` gradient + ASCII per-room numeric readouts (`Q84 4*`, `72% DIRTY`, `OCC`, `LINK`, `OOO`) rendered on `RoomBlockView.OverlayReadout`, plus a compact top-right Legend Pill in `TopKpiBarView` with quick-clear `X`.
3. **World Delta Pops & Staff/Guest Action Clarity (`moneyPop` / `ePop_*` pattern):** `WorldFeedbackSystem` pops item stat bonuses (`+Comfort`, `+% Clean`, etc.) and `-€Cost` on furniture/room placement; `AgentProxyView` displays active/en-route task tags (`DESK`, `CLEAN`, `FIX`, `INSP`, `HELP`, `->CLN`) and `TIRED` / `! MORALE` alerts; `GuestProxyView` highlights impatient queues and `PAY+` happy checkouts.

### Future Wave Alignment
- **Wave L (Tile Furniture Placement):** Follow MGT2's `objectScript` prefab anchors (`vPointMale`/`exitPoint*`) and `autoInventarScript`'s layered wall/corner/window constraints when moving from flat `InstalledFurnitureKeys` to tile-placed `PlacedFurnitureItem`s.
- **Wave M (Supplies & Automation):** Mirror MGT2's `aufladungenMax`/`aufladungenAkt` consumable pattern for `HousekeepingRoom` stock (linens, toiletries, catering) and deferred nav-grid rebuilds on bulk edits.
