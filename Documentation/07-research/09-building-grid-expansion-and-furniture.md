# Research 09 — Building Grid, Expansion & Furniture UX (Tycoon Best-in-Class)

Research date: 2026-12-24. Sources: web research on Two Point Hospital, Mad Games Tycoon 2, Software Inc., The Sims 3, Factorio, and adjacent tower-builders.

## 1. Room Blueprints & Auto-Furnish

| Game | What it does | Lesson for Hotelium |
|---|---|---|
| Two Point Hospital — Room Templates | Save any finished room as a named template from its info panel; re-place the template in any hospital with full furniture; overwrite/rename/delete supported | Ship "Save Room Template" on the room info panel + a Templates tab in the build catalog; templates carry equipment, decor and prestige layout |
| Factorio — copy/cut/paste | Ctrl+C / Ctrl+X activates a selection tool; paste re-activates any time (Ctrl+V), Q discards; clipboard editable like a blueprint; copy-paste was cheap to build by wiring existing tools together | Blueprint = a first-class persisted entity (clipboard history, named slots), not a transient tool; reuse selection/deconstruct machinery to get paste nearly free |
| The Sims 3 — Build/Buy blueprints | Fully furnished room blueprints place with visible footprint, snap to ground, then stay editable ("blueprints act as suggestions") | Placed template must remain editable afterwards (swap furniture/wallpaper), not a black box |
| Mad Games Tycoon 2 — auto-furnish | "Auto-place furniture" checkbox; community backlash: placement is non-optimal (e.g., 18 desks where 10 needed), price charged regardless of checkbox, no blueprint/copy-paste | Auto-furnish is a *fallback*, not the headline: make it respect room capacity rules, charge only for placed items, and offer copy-paste templates alongside |
| Software Inc. | Rect-select or right-click "select all furniture in room" → duplicate; whole-floor copy/paste works; items that don't fit in the target room are silently skipped | Rectangular drag-select + whole-floor duplicate; graceful skip of unfitting items instead of blocking the paste |

**Hotelium upgrades**
- Room template system: save / rename / overwrite / delete, accessible from both room panel and build menu; templates persist across saves and hotels.
- Ctrl+C/Ctrl+V rectangular copy-paste of furniture, rooms, and whole floors; paste auto-offsets; items that don't fit are skipped, not errored.
- Auto-furnish v2: capacity-aware placement (never over/under-supplies desks/beds), cost reflects only actually-placed items, and a "fit to room" validation pass.

## 2. Undo/Redo, Drag-to-Build, Snap, Rotation & Door Validation

- **Undo/redo (Sims 3, Factorio, tower-builders):** Ctrl+Z / Ctrl+Y / Ctrl+Shift+Z with no penalty inside build mode (Sims 3); deep undo stacks (100 actions) covering foundations, walls, doors, windows, paint, furniture; undo jumps the camera to the affected floor (Quasar Store shell creator). Undo/redo should be **commands/patches**, not sprite removals — a patch must revert occupancy, cost and resource deltas together (PlumePHP city-builder notes).
- **Drag-to-build:** CAD-style wall runs — LMB anchors, drag previews a tiled wall run, second LMB commits, runs chain end-to-end (A New World); dragging places rows of rooms, stairs dragged diagonally, furniture drag-supported (HavenCraft, 144-piece drags in playtest); horizontal drag places a whole row of rooms (browser-sim-tower).
- **Snap & rotation:** grid snap by default with an opt-in freeform/precision toggle (TPH "one button lets you place with satisfying precision"; Sims 3 hold-A freeform placement & free rotation); R = quarter-turn rotation with 0..3 rotation state; rotate-size swap for odd footprints (devforgeunity ghost controller); snap-size selector for free rotation (1°–90° steps).
- **Placement validation:** ghost preview green/red with the *reason* shown, layered specifically ("A ruin is in the way: clear it with the Hammer" beats "something is there"); pull ghost to nearest valid cell within ~10 cells for placement errors only, not for cost/tier errors (RoClicks); AABB overlap check shrunk 5 cm so face-adjacent blocks stay valid (A New World).
- **Door validation:** doors/walls are placement-checked against overlaps and terrain angles before commit; preview color encodes accepted build angles.

**Hotelium upgrades**
- Command-pattern undo/redo stack (100+ actions) spanning walls, doors, floors, furniture and paint; one patch = occupancy + cost + entity changes; camera pans to the undone change's floor.
- Drag-to-build for walls (anchored runs), room rows, and furniture; Shift or sticky-repeat placement for rapid wall chains.
- Green/red ghost with specific, human-readable failure reasons and a "nearest valid cell" snap search (~10 cells).
- Quarter-turn rotation (R) with correct footprint swap; optional precision/freeform toggle per the TPH model.
- Door placement validation: reject doors that overlap furniture, land on non-wall cells, or break room enclosure; explain the reason in the ghost label.

## 3. Multi-Floor: Elevators, Stairs, Camera Floor-Slicing

- **Camera floor slicing:** "Cut the tower in half and see every floor at once, the SimTower way" (Yume Tower); slice any floor out as an exploded drawing / cut the tower open (Building to the Sky); floors rendered with walls lifted away for inspection.
- **Elevator design as gameplay:** per-bank configuration — cars, speed, served floors (drag shaft ends to change range), dispatch schedules (morning rush / lunch / evening), zoned vs destination dispatch (Building to the Sky); SCAN demand-driven dispatch toward waiting floors (Verticopolis); elevator wait time drives satisfaction → tenants leave / hotel books drop (browser-sim-tower); red ⚠ on rooms with no reachable route — they stay vacant (browser-sim-tower, 2D tower).
- **Stairs limits:** stairs work for short hops (people climb ≤ 4 flights); escalators suit retail floors (browser-sim-tower).
- **Connectivity validation:** rooms without a walkable elevator/stair route are flagged and earn nothing — build-time connectivity check as a first-class rule.
- Free camera (WASD fly, wheel speed) for inspection without enabling building; building disabled in free-cam mode to avoid input conflicts (Building to the Sky).

**Hotelium upgrades**
- Floor-slice camera modes: full-building, floor-isolated (hide/ghost floors above), and cutaway/exploded view; one-click "focus floor".
- Elevator/stair placement by vertical drag with served-floor range editing; per-bank car count, speed, and stop schedule.
- Build-time reachability check: any room with no valid path from lobby/elevator gets a persistent warning icon and blocks guest assignment.
- Stairs capped to a flight limit (e.g., ≤4 floors) with UI hint; escalators recommended for adjacent service floors.

## 4. Decor Synergy, Prestige / Comfort / Noise / Heating

- **Room prestige (TPH):** score = room size + decor objects placed; levels 1–5; staff happiness buff +5/+10/+20/+30% at L2–L5, patients +5/9/14/17/20% (Steam guide 3164354699, GameFAQs). Rooms can be maxed at small sizes with the right item mix (Gold Star awards, rugs, posters) — size alone is not required.
- **Attractiveness (TPH):** hospital-wide decor metric; some items degrade it when neglected (unwatered plants); plants vs. low-maintenance items is a real trade-off.
- **Item synergy flags:** posters give prestige *and* training speed +1; medicine cabinets give +1% diagnosis power per unit (stackable-ish); bookcases reduce boredom + prestige. Decor items that double as functional items are the pattern players exploit.
- **Noise:** 1-wide corridors hurt patient health via crowding/proximity; separate comfort needs (food, drink, seating) feed prestige — don't cram.
- **Heating radius:** radiators/AC have explicit area-of-effect sizes; small units for 3×3/4×4 rooms, large units for big wards; temperature varies *within* one room (gamepressure); overlay tools show heat map; ice sculptures = zero-maintenance cooling alternative. Items show their radius effect from the item menu, not the room builder (TPH gap).
- **Mad Games Tycoon 2 link:** furnishing quality feeds staff motivation; auto-furnish failing the "required amenities" check tanks motivation — decor/furniture must be validated against room function rules.

**Hotelium upgrades**
- Per-item metadata schema: `prestige`, `attractiveness`, `noise`, `heatingRadius`, `maintenanceNeeded`, `synergy` (e.g., poster → training/inspection speed).
- Room panel shows live prestige level + the happiness bonus it grants, plus a "what's missing" hint (cheap path to L3–L5).
- Overlay filters for heating/temperature, noise and comfort (TPH's temperature overlay is player-beloved; its radius preview in the builder is a known gap — show heating/AC radius circles *while placing*).
- Noise/crowding model: narrow corridors and overlapping needs (no seating, no drinks) reduce guest satisfaction and room prestige — surface it as an actionable warning, not a hidden stat.
- Balance lever: small-room prestige viability (item mix beats room size) so early hotels aren't punished for small footprints.

## Key Sources

- Factorio construction tools / copy-paste: https://www.factorio.com/blog/post/fff-255
- TPH Room Templates deep dive: https://community.twopointcounty.com/two-point-studios/two-point-hospital/blogs/9-room-templates-deep-dive
- TPH templates walkthrough: https://gamefaqs.gamespot.com/pc/230622-two-point-hospital/faqs/76595/room-templates
- Sims 3 blueprints: http://primagames.com/eguides/the-sims-3-seasons-eguide/essentials/buildbuy-mode-blueprints/buildbuy-mode-blueprints
- Sims 3 build basics (undo, freeform): https://primagames.com/eguides/the-sims-3-eguide/essentials/creating-a-house/building-basics
- MGT2 auto-furnish criticism: https://steamcommunity.com/app/1342330/discussions/0/599667545349407551
- Software Inc. copy/floor duplication: https://steamcommunity.com/app/362620/discussions/0/603026769788839239
- TPH grid snap + precision toggle: https://www.pcgamer.com/two-point-hospital-hands-on-theme-hospital-fans-are-getting-the-exact-game-they-want-with-a-few-twists
- Ghost UX / failure reasons / snap search: http://roclicks.gg/resources/building/building-ux
- Undo patch discipline & conflict messaging: https://www.plumephp.com/phaser-city-builder-placement-grid-2026
- Placement ghost controller (rotation, validity): https://devforgeunity.com/unity-grid-building-placement
- Drag-to-build playtest: https://havencraft.dionicsoftware.com/devlog/3
- Undo stack w/ floor jump: https://www.quasar-store.com/docs/shell-creator/usage
- Rotation keys/snap selector: https://a-new-world.com/docs/interaction
- Elevator design & floor slicing: https://buildingtotheskygame.com/features
- Yume Tower SimTower-style cutaway: https://yumetower.com/
- Elevator/wait-time satisfaction loop: https://github.com/gordonmurray/browser-sim-tower
- Verticopolis (SCAN dispatch, undo): https://githubhelp.com/jasonpaulso/verticopolis
- TPH prestige buffs table: https://steamcommunity.com/sharedfiles/filedetails?id=3164354699
- TPH prestige levels: https://gamefaqs.gamespot.com/switch/310817-two-point-hospital-jumbo-edition/faqs/76595/room-prestige
- TPH heating radius: https://www.gamepressure.com/two-point-hospital/hospital-parameters/z0b491
- TPH item synergy list: https://psnprofiles.com/guide/10146-two-point-hospital-trophy-guide
- TPH rooms/prestige wiki: https://two-point-hospital.fandom.com/wiki/Rooms