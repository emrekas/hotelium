# Mad Games Tycoon 2 — Mechanics & UX Research

**Document type:** External-game research report
**Status:** Complete
**Version:** 1.0
**Last updated:** 2026-12-24
**Purpose:** Extract concrete mechanics and UX lessons from Mad Games Tycoon 2 (MGT2, Eggcode, EA 2021 → full release 2023-05-31) and map them onto Hotelium (Unity 6, C#, grid-based low-poly hotel management sim).
**Related:** [03-game-design-document.md](../00-project-management/03-game-design-document.md), [04-scope-and-requirements.md](../00-project-management/04-scope-and-requirements.md)

---

## 1. Core Loop

MGT2's loop (per the pinned Basic Gameplay Tutorial and Steam guides):

1. **Build a room** (Development / Research / etc.) on a grid, furnish it via a category menu.
2. **Assign staff** (manual assignment or AI auto-assign) → they produce **development points** (gameplay, graphics, sound, tech) per tick.
3. **Pick a game project**: genre + subgenre + topic, slider settings, engine, platforms, features.
4. **Watch the four rating categories** (review score inputs) fill in during development; fix bugs when they appear.
5. **Release**: choose price, marketing campaign, (optionally) publisher contract.
6. **Collect sales revenue** over weeks; scores/fame feed back into better genres, topics, publishers, and platforms.
7. **Reinvest** in bigger buildings, more departments, employee training, and research.

Key loop properties worth copying:

- **Every tick is legible.** Development progress shows an expected quality estimate, so the player can course-correct mid-project.
- **Failure is feedback, not a dead end.** Bad reviews say *why* (wrong sliders, wrong genre/topic combo, missing features) via the Game Report from the QA department.
- **Time is the pacing resource**: pause / 1x / 2x / 3x speed (hotkeys 1/2/3) lets players skim boring stretches.

Sources: https://steamcommunity.com/app/1342330/discussions/0/3101264555060626929 (pinned tutorial), https://guideworlds.com/guides/mad-games-tycoon-2-complete-guide

---

## 2. Room Building & Environment Needs

### 2.1 Rooms & furniture

- Rooms are built on a grid from category menus: work desks for each department type, plus amenity objects (coffee maker, water dispenser, trash can, medkit, radio, rugs, heaters, arcade machines, plants/art).
- Each room type lists which employee kinds "can work here"; the player clicks the room → staff icon to see who is welcome (https://steamcommunity.com/app/1342330/discussions/0/3040481180142749588).
- **Overcrowding** has a per-room limit; exceeding it drains motivation unless employees have the "overcrowding" trait.
- A **"Auto-place furniture"** checkbox fills a room automatically — but players consistently complain it is dumb (e.g. over-fills desks: "Overcrowded with 10 desks" room filled with 18 desks) and that room price includes furniture regardless of the checkbox, so auto-placement is pure loss. Lesson: if Hotelium offers auto-furnish, it must be *good* and *priced correctly* (https://steamcommunity.com/app/1342330/discussions/0/599667545349407551).

### 2.2 The two need filters (quality & temperature)

- Two toggles at the bottom-right of the screen: **quality (star icon)** and **temperature (thermometer icon)** heat-map overlays. Tints go *darker green* as needs are fulfilled; **dark green = satisfied**, and adding more objects then does nothing (https://gameplay.tips/guides/mad-games-tycoon-2-employee-happiness.html).
- Dev confirmed (in a support thread) the intended usage: "use the heat map (temp gauge icon, bottom right) to see if rooms aren't getting enough heat. One heater isn't always enough. If you don't heat corridors they get cold when employees exit rooms too" (https://steamcommunity.com/app/1342330/discussions/0/5625537320597701492).
- More hotkey overlays: **7** = quality view, **8** = pollution/dirt view, **0** = show/hide walls, **6** = toggle room labels (https://www.magicgameworld.com/mad-games-tycoon-2-controls-hotkeys).

### 2.3 Heat, dirt, cleanliness

- **Heating must cover everything employees walk through** — lounges, bathrooms, corridors. "People WILL quit on the toilet and en route to places" if those spaces are cold (https://steamcommunity.com/app/1342330/discussions/0/3058492406517208479).
- **Dirt**: only cleaning robots can clean (employees don't); dirt drains motivation the longer it sits. Long robot travel distances are a real failure mode: "if your robots have to run for miles to get to dirt, you'll be wrecking your employees' motivation" (https://steamcommunity.com/app/1342330/discussions/0/3812913565888873050).
- **Ratios players converged on** (community consensus, useful as baseline tuning values):
  - 1 coffee maker per 3 employees; 1 water dispenser + 1 trash can per 10; 1 medical cabinet per 3 employees.
  - Corridors only need to be 2 tiles wide.
  - 3x3 lounge ≈ 6 arcade machines ≈ serves ~10 people; 3x5 bathroom fits 10 people (3 stalls + 3 sinks + 3 dryers).
  - A minimal 5-person work room: 5 desks + 1 dispenser + medkit + trash + radio + rugs + heaters → both filters dark green.
  - Awards (Game of the Year, gold records) are 5-star objects: 1 per room is good.
  - Source: https://steamcommunity.com/sharedfiles/filedetails?id=2543446055 ("Power Tips" guide) and the QA thread https://steamcommunity.com/app/1342330/discussions/0/4034727291135746253

---

## 3. Employees

### 3.1 Traits, skills, motivation

- Employees come from a **premade name pool** with random skills: **programming, game design, graphic, sound, office work, working speed** — plus one favored **Game Genre** and one **Feature/Technology specialty**. Player can rename any worker (https://mad-games-tycoon-2.fandom.com/wiki/Employees).
- **Traits ("perks")** are per-employee modifiers, some positive ("Efficient" = all tasks slightly faster, "Talented" = learn faster, "Sporty" = move faster, "Medical Miracle" = ignores sick debuff, "Loyal" = never quits), some negative (flaws, "Untalented", "Stress Averse", "Unlucky"). Community verdict on traits:
  - **"Crowd perks" are traps**: perks that need a whole room to have them (e.g. ignoring equipment quality) inflate salary while doing nothing if one coworker lacks them (https://steamcommunity.com/app/1342330/discussions/0/4034727291135746253).
  - Hiring advice: early game, avoid flawed employees and "Legendary" hires — they cost more than they return at low skill.
- **Skill training**: a Training room trains a specialized skill to 100; other skills cap at 60 unless the employee has "Talented". Employees above ~70 skill are near max work speed regardless of further training if motivation is kept at 100%.
- **Motivation** decays naturally and from: cold rooms, dirty rooms, overcrowding, walking outside (temperature/quality = 0 outdoors), too few breaks, too much pressure/crunch. **Motivation only recovers from lounge-exclusive furniture** (arcade machines have the best space-to-recovery ratio). Below ~50 motivation, **quitting becomes an RNG check each tick, weighted by difficulty** — a "quitter conga line" can wipe a staff.
- **Boredom is a quit reason**: idle employees ("I am bored, I quit!") must be kept busy — devs deliberately park idle staff in Research/Training rooms to stop them quitting (https://steamcommunity.com/sharedfiles/filedetails?id=2543446055).

### 3.2 Employee policy settings (the "automation dials")

F3 → Employee settings exposes four global sliders the player tunes once, then forgets:

| Setting | Community-optimal value | Effect |
|---|---|---|
| Motivation recharge from: | all the way right | which furniture counts for recovery |
| Number of breaks | "many breaks" | too few → faster motivation decay |
| Pressure | "exert little pressure" | high pressure burns motivation |
| Crunch time slider | right (≥80%) | <80% is "too low"; crunch boosts output but risks quits |

(https://gameplay.tips/guides/mad-games-tycoon-2-employee-happiness.html, https://steamcommunity.com/app/1342330/discussions/0/3812913565888873050)

### 3.3 Employee AI

- Dev explanation of auto-assign AI: "employees will automatically run from room to room and complete the tasks" — only needed if you don't want to assign them manually (https://steamcommunity.com/app/1342330/discussions/0/3079873089690886002).
- **Rooms can be locked**: employees in a locked room are never AI-moved (same thread) — manual override coexists with automation.
- Pathfinding patches: "employees now prefer objects in their own building" (2021 patch), "A.I. for employees improved — smarter decisions when fulfilling needs, pathfinding improved (ongoing)" (2024 patch notes, https://store.steampowered.com/oldnews?appgroupname=Mad%20Games%20Tycoon%202&appids=1342330).
- Employees lacking a desired object work at **50% speed for a time**; skilled employees **request salary raises** via negotiation as they improve.
- Missing furniture in a work room is punished by slow work, not by hard failure — the failure surfaces as slow progress and eventual quits.

---

## 4. UI / HUD Layout

### 4.1 Screen organization

- **Bottom menu bar**: F1 Build Rooms, F2 Buy Items, F3 Employees, F4 Management, F5 Distribution, F6 Statistics — every major screen is one hotkey (https://www.magicgameworld.com/mad-games-tycoon-2-pc-keyboard-controls-shortcuts).
- **Right side**: scrollable **tab stack** (game list, employee list, etc.) — tabs were made scrollable in an early patch; the released-game list later got **tabs and filters** (highly requested) (https://store.steampowered.com/news/app/1342330/view/3017942887425922409, https://gamehypes.com/news/steam-achievements-upcoming-features-a-game-giveaway-and-more).
- **Bottom-right corner**: the two heat-map filter buttons (quality star, temperature thermometer) + pollution view — the "read the world" controls live in one fixed spot.
- Camera: WASD + edge-scroll + scroll-zoom + X/Y rotate (edge-scroll camera was added in patch 2021.01.26B).
- Time controls: 1 pause / 2 normal / 3 high speed.
- UI overview video: https://www.youtube.com/watch?v=fbPMom5yDlk ; full guide series with "Building your first office" and "Furniture and room setup" chapters: https://www.youtube.com/watch?v=Rvtxc3K_fG0

### 4.2 Known UI problems (from patch notes & reviews)

- Support-room arrow **mispositioned when GUI size was changed** (scaling bug) — patch fixed it.
- Tabs overflowing without scroll early on; sort function not persisted between menus (both later patched).
- Steam review themes: "clunky UI and learning curve" (14/77 in a 77-review helpfulness sample), "outdated or counterintuitive", no comprehensive tutorial (https://steamstat.io/app/1342330).
- Switch/handheld reviewers note the UI is "designed for large screens and mouse" — dense menus, symbols and numbers don't scale down (https://www.spielemagazin.de/spiele/reviews/mad-games-tycoon-2/43246).
- Localization: translation quality complaints were a top-5 negative theme (https://niklasnotes.com/dashboard/game/183966/mad_games_tycoon_2).

### 4.3 Notification patterns

- News/events appear as a stream; the player is expected to triage (publisher offers, employee salary requests, review results).
- In-game feedback loops are mostly **passive reads on the world** (heat maps, motivation bars) rather than pop-ups — devs answered "check the filters" as the primary diagnostic tool.

---

## 5. Progression

- **1976 start** in a tiny office; four genres available at start (Adventure, Skill, Puzzle, Racing) with per-genre popularity % and the player's own genre-experience stars shown when picking a genre (tutorial).
- **Research tree**: genres, topics, engine features, departments (QA, MoCap, consoles), licenses. Research staff (scientists) do the work; you manually queue topics — auto-research discouraged because idle researchers quit.
- **Genre/topic matching is a discoverable puzzle**: Game Reports (from QA staff) tell you which combos are green (good) or red (bad) *before* you ship — a diegetic hint system.
- **Engine & platform tech levels**: engines have a tech level (purple arrow + number); platforms also have tech levels — you cannot release a tech-8-engine game on a tech-2 platform. Platforms have **market share** that fluctuates; you must periodically buy dev kits.
- **Consoles**: late-game you can design a console, fund it, ship launch exclusives, and compete on hardware sales vs. software supply.
- **Publisher relations**: reputation unlocks publishing contracts at relationship level via a management option (green phone icon, bottom bar); contracts pay better per copy than self-publishing early on.
- **"Bored Fans" penalty**: releasing 3 of the same main genre within your last 5 games applies a sales penalty — an anti-spam rule that pushes genre variety (https://steamcommunity.com/sharedfiles/filedetails?id=2543446055).
- Difficulty setup: very easy / easy / normal / hard / legendary + game speed + "Adjust Work Speed" toggle at new-game time.

---

## 6. Steam Reviews — What Players Praise & Criticize

Aggregates: ~7.4–8.1k reviews, **93–94% positive ("Very Positive")**; English reviews 93% positive of 2,254 (store page). 73 achievements.

### Praise

| Theme | Frequency (sampled) |
|---|---|
| Extensive management depth / granularity (engine dev, console mfg, MMO servers) | 28/77 |
| Highly addictive loop / time-sink | 22/77 |
| Clear improvement over MGT1 & Game Dev Tycoon | 16/77 |
| Variety in strategy (publisher, acquisitions, genre specialist) | 13/77 |

Sources: https://steamstat.io/app/1342330, https://bestof.games/en/games-like/mad-games-tycoon-2, https://www.weloveeverygame.com/games/1342330-mad-games-tycoon-2.html, https://niklasnotes.com/dashboard/game/183966/mad_games_tycoon_2

### Criticism

| Theme | Frequency (sampled) | Detail |
|---|---|---|
| "Same as MGT1 / hardly a paid update" | top negative theme | Appears across dozens of most-helpful negatives; one 28-vote review |
| Repetitive late-game slog | 18/77 | Post-success = waiting for tech, spamming sequels |
| Clunky UI + learning curve | 14/77 | No comprehensive tutorial; counterintuitive menus |
| Excessive micro-management | 9/77 | Too many clicks for repetitive room/employee tasks |
| Formulaic "one right slider answer" | recurring | Once optimal slider combos are known, decisions become a checklist, killing creativity |
| Early-access roughness, tech issues, translation | recurring | Crashes, save bugs, settings resetting, localization |
| Multiplayer-only achievement | niche | 10.8% of players got it; only 2.0% completed full 4-player games vs 27.7% median completion (steamstat) |

Sources: https://playwanderer.online/game-reviews/mad-games-tycoon-2, https://steamstat.io/app/1342330, https://niklasnotes.com/dashboard/game/183966/mad_games_tycoon_2, https://hitpointreviews.com/reviews/1342330/mad-games-tycoon-2

---

## 7. Mapping to Hotelium

Hotelium is a hotel-management sim (Unity 6, C#, grid-based low-poly) per `Documentation/00-project-management/03-game-design-document.md`. Lessons mapped:

### 7.1 Core loop

1. **Legible tick feedback**: MGT2 shows an expected-quality estimate during development. → Hotelium should show projected occupancy/ADR/RevPAR impact *while* building or pricing, not only after the day ends.
2. **Failure as feedback, not dead end**: MGT2's Game Report explains *why* a game scored badly. → Hotelium's guest reviews and daily P&L should name causes ("Room Dirty at check-in window", "Staff fatigue high") instead of a bare score.
3. **Speed controls**: MGT2's 1/2/3 pause/normal/high is the genre minimum. GDD already specifies Pause/1x/2x/4x — keep it, and let 4x be genuinely safe (no missed deadlines at 4x).

### 7.2 Build mode & environment

4. **Two heat-map overlays, one fixed screen corner**: MGT2's star (quality) + thermometer (temperature) toggles bottom-right are the single best UX idea to steal. → Hotelium: implement **cleanliness overlay** and **staff-fatigue/comfort overlay** as world-space heat tints toggled from one corner of the HUD; dark-green = satisfied, over-provisioning does nothing (prevents completionist micromanagement).
5. **Needs coverage must include circulation space**: MGT2 players learn that heating corridors and toilets matters ("people quit on the toilet"). → In Hotelium, corridor/cleaning-route quality should affect staff speed — cleaning robots running "miles" is a documented failure mode; keep Housekeeping Room placement meaningful and show the walk-distance problem via the overlay.
6. **Concrete amenity ratios as starting balance values**: MGT2 community ratios (1 coffee per 3 staff, corridor width 2, 3x3 lounge serves 10) are exactly the kind of numbers the GDD's "Proposed balance table" needs. → Derive Hotelium furniture ratios from the same shape: e.g. 1 supply station per N housekeepers, 1 staff-room bench per N staff, and verify with sandbox builds.
7. **Auto-place furniture must be good and priced honestly**: MGT2's auto-furnish is derided (18 desks in a 10-desk room; furniture charged either way). → If Hotelium adds auto-furnish, (a) charge only for placed items, (b) never exceed room capacity, (c) treat it as convenience, not optimum.
8. **Over-provisioning caps out**: "dark green = no more benefit" is a clean anti-grind rule. → Hotelium comfort/amenity bonuses should saturate per room, not stack infinitely.

### 7.3 Staff

9. **Global policy dials, set once then forgotten**: motivation-recharge source, break count, pressure, crunch. → Hotelium should expose a small "Staff Policy" panel (breaks, overtime allowance, task priority) instead of per-employee micromanagement — this directly answers the "excessive micro-management" criticism.
10. **Traits as room-level risks**: "crowd perks" are traps when one employee lacks them. → Hotelium staff traits should be individually meaningful (e.g. fast housekeeper, night-shift tolerant) and avoid whole-room synergies that silently break.
11. **Boredom/idleness as a soft failure**: idle staff quitting is MGT2's main early punishment. → Hotelium staff without assigned tasks should show a visible "idle → fatigue/morale drift" state with an affordance (reassign, rest), not silently degrade.
12. **Manual override of automation**: MGT2 lets you lock a room so AI never moves its staff. → Hotelium staff AI should support per-room locking ("keep these staff here") alongside auto-task-assignment.
13. **Salary negotiation as progression**: skilled employees requesting raises is a living-world touch. → Optional later feature; strong candidate for guest-facing equivalents (long-stay discount requests).

### 7.4 UI / HUD

14. **One hotkey per major screen (F1–F6 pattern)**: → Hotelium main screens (Build, Staff, Finance/KPI, Loans, Settings) each get a dedicated key and a bottom-bar button; never bury them two menus deep.
15. **Right-side scrollable tab stack for long lists** (games, staff): → Hotelium staff list and reservation list should use the same pattern; make tabs scrollable from day one (MGT2 shipped unscrollable tabs and had to patch it).
16. **Sort/filter persistence**: MGT2 patched "sort function saved per menu" and added filters to the released-game list after player demand. → Persist list sorting/filtering across sessions in Hotelium.
17. **UI scaling discipline**: MGT2's support-arrow bug when GUI size changed, plus Switch reviewers noting the UI wants a mouse and a big screen. → Hotelium: anchor all world-anchored markers (task arrows, room labels) to canvas scaling tests; support at least two UI scale steps and controller/gamepad navigation if targeting consoles.
18. **Diegetic hint system**: Game Reports teach genre/topic combos in-fiction. → Hotelium can teach economy lessons via in-fiction artifacts (guest feedback letters, morning newspaper, accountant notes) instead of tutorial pop-ups.
19. **Localization budget**: translation complaints were a top-5 negative theme. → Keep all user-facing strings in a single localization table from the start; avoid hard-coded strings in prefabs.

### 7.5 Progression

20. **Anti-spam rules with discoverable logic**: "Bored Fans" penalty for 3 same-genre games in 5. → Hotelium equivalent: repeat-guest fatigue or same-amenity monotony penalty — but make the rule *legible* in the UI before it bites, since MGT2 players only learned it from guides.
21. **Tech-level gating as a soft constraint** (engine tech vs platform tech): → Hotelium room-tier vs guest-expectation gating should always show *both* sides of the mismatch in the build/pricing UI (e.g. "Suite tier 2 guests expect tier 3 amenities").
22. **Difficulty presets that include pace knobs** (very easy…legendary + game speed + work-speed adjust): → Hotelium new-game screen should offer difficulty presets *and* independent speed/work-rate adjustments, as the GDD's balance table assumes.

### 7.6 Review-mined anti-goals (things NOT to copy)

- No unscrollable tab lists, no un-saved filters.
- No "single optimal answer" meta with no variety — every Hotelium build plan should have at least two viable layouts.
- No multiplayer-gated achievements unless the feature is core.
- No late-game "waiting sim" — MGT2's most-cited late-game complaint is repetitive waiting for tech/sales; Hotelium's day cycle must keep producing decisions (events, groups, weather, seasonal demand) at all scales.

---

## 8. Source Index

| Topic | URL |
|---|---|
| Pinned Basic Gameplay Tutorial | https://steamcommunity.com/app/1342330/discussions/0/3101264555060626929 |
| Employee Happiness guide | https://gameplay.tips/guides/mad-games-tycoon-2-employee-happiness.html |
| Beginners guide (room sizes) | https://gameplay.tips/guides/mad-games-tycoon-2-beginners-guide.html |
| Employees wiki (skills, names, genre specialty) | https://mad-games-tycoon-2.fandom.com/wiki/Employees |
| Power Tips guide (ratios, bored fans, busy-work) | https://steamcommunity.com/sharedfiles/filedetails?id=2543446055 |
| Employee handling guide (heating corridors, ratios) | https://steamcommunity.com/app/1342330/discussions/0/3058492406517208479 |
| QA / hiring flaws & crowd perks | https://steamcommunity.com/app/1342330/discussions/0/4034727291135746253 |
| Suggestions & feedback (motivation decay causes, quit RNG) | https://steamcommunity.com/app/1342330/discussions/0/3812913565888873050 |
| Cold employees / dev answer on heat maps | https://steamcommunity.com/app/1342330/discussions/0/5625537320597701492 |
| Auto-place furniture complaints | https://steamcommunity.com/app/1342330/discussions/0/599667545349407551 |
| Employee AI / room locking (dev answer) | https://steamcommunity.com/app/1342330/discussions/0/3079873089690886002 |
| Perks discussion | https://steamcommunity.com/app/1342330/discussions/0/4140565152679537541 |
| Controls & hotkeys | https://www.magicgameworld.com/mad-games-tycoon-2-pc-keyboard-controls-shortcuts |
| Patchnotes 2021.01.22C–26B (UI fixes, pathfinding) | https://store.steampowered.com/news/app/1342330/view/3017942887425922409 |
| News archive (AI improvements, salary negotiations) | https://store.steampowered.com/oldnews?appgroupname=Mad%20Games%20Tycoon%202&appids=1342330&feed=steam_community_announcements |
| Features & tabs/filters update notes | https://gamehypes.com/news/steam-achievements-upcoming-features-a-game-giveaway-and-more |
| Complete guide (1976 → console empire) | https://guideworlds.com/guides/mad-games-tycoon-2-complete-guide |
| Slider reference (design priority/focus) | https://gamingroute.com/mad-games-tycoon-2-best-sliders |
| Steam store page | https://store.steampowered.com/app/1342330 |
| Review stats aggregation | https://steamstat.io/app/1342330 |
| Review theme analysis (MGT1 comparison) | https://playwanderer.online/game-reviews/mad-games-tycoon-2 |
| Review theme dashboard | https://niklasnotes.com/dashboard/game/183966/mad_games_tycoon_2 |
| Review breakdown (value/replay/gameplay) | https://hitpointreviews.com/reviews/1342330/mad-games-tycoon-2 |
| Similar-games review summary | https://bestof.games/en/games-like/mad-games-tycoon-2 |
| Praise/critique summary | https://www.weloveeverygame.com/games/1342330-mad-games-tycoon-2.html |
| UI overview video | https://www.youtube.com/watch?v=fbPMom5yDlk |
| Full guide series video | https://www.youtube.com/watch?v=Rvtxc3K_fG0 |
| Switch UI critique (German) | https://www.spielemagazin.de/spiele/reviews/mad-games-tycoon-2/43246 |