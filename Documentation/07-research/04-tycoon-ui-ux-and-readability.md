# Tycoon UI/UX Patterns & Readability Research

**Document type:** External-game research report
**Status:** Complete
**Version:** 1.0
**Last updated:** 2026-12-24
**Purpose:** Extract the best-in-class UI/UX patterns from tycoon / management-simulation / city-builder games (Big Ambitions, Mad Games Tycoon 2, Two Point Hospital & Campus, Cities: Skylines / CS2, Frostpunk 1–2) and convert them into concrete, prioritized UI upgrades for Hotelium (Unity 6 uGUI, grid-based hotel management sim).
**Related:** [01-mad-games-tycoon-2-mechanics-and-ux.md](01-mad-games-tycoon-2-mechanics-and-ux.md), [02-hotel-tycoon-competitors.md](02-hotel-tycoon-competitors.md), [03-hotel-economy-pricing-and-balancing.md](03-hotel-economy-pricing-and-balancing.md)

---

## 1. The Central Design Problem: Information Layering

Every mature management sim converges on the same insight: the UI problem is never "too much information" — it is **information that has not been layered**. The solution is a visual hierarchy separating *what to watch constantly* from *what to check on demand* — a three-layer architecture (Overview / Detail / Action) echoed across Anno, Frostpunk and Two Point dev blogs:

| Layer | Always visible? | Contents | Design rule |
|---|---|---|---|
| **Overview** | Yes, always | 1–3 KPIs: money, date/time, guest satisfaction | "3-second judgment" — a glance must answer *is my hotel okay?* |
| **Detail** | On demand | Full entity data: staff stats, room breakdowns, item stocks | Dense is fine here — the player *came looking* |
| **Action** | Context-triggered | Build, assign, price, priority controls | Appear where the need is; minimize cross-panel travel |

Practical checklist:

- **≤ 7 always-visible indicators.** Anything else sinks to the detail layer.
- **Every alert is one click from its subject** (camera jump, not a hunt).
- **Information value correlates with query frequency** — rank UI elements by use frequency.
- **Third-party UI mods are free user research** — when top mods all fix the same thing (batch ops, list sorting, icon legibility), that is the official UI's blind spot; build those in from day one.

Sources: https://xmohe.com/techie/special/rimworld-like/20-ui-ux-design-evolution , https://usertack.com/blog/strategy-game-ui-design

---

## 2. HUD Hierarchy & Screen Layout

### 2.1 What the best games do

**Anno (Anno Union dev blog)** — the *permanent* HUD uses dark, muted colors so it never competes with the world; *pop-ups/notifications* use brighter colors so they pop when they matter. If everything is bright, nothing is.
Source: https://www.anno-union.com/devblog-user-interface-2

**Usertack strategy-HUD guide** — a layout that works for most strategy/tycoon games:

1. **Top edge:** global resources (money, population/guests, time/day). Only what changes the next decision.
2. **Bottom or side:** actions (build, staff, price), grouped by frequency; most-used closest to cursor/thumb.
3. **Contextual panel:** selection details — appears on select, disappears on deselect.
4. **Notifications: a queue, not a stream.** Events stack in one reviewable place instead of popping over the map.
5. **Corners:** system controls (pause, speed, settings) — out of the way but always reachable.

**Thumb Zone Lab (mobile tycoon lesson):** primary actions belong in the *bottom corners* (thumb reach), top-center for glanceable things (maps, timers, scores); a "thumb dead zone" across screen-middle holds no primary buttons. Minimum target 44×44pt, text ≥ 18pt, philosophy = **"contextual minimalism"** — show only what the current mode needs.
Sources: https://thumbzonelab.com/posts/before-and-after-fixing-a-tycoon-ui-for-mobile-players , https://dev.epicgames.com/documentation/fortnite/designing-for-mobile-in-fortnite

**Big Ambitions** — the phone is effectively *the* HUD; most management happens in phone-app screens. Clean world view, but list-heavy navigation; no official Steam Deck support. Lesson: a "phone/inbox" metaphor suits *secondary* systems, but primary KPIs and the build loop must stay on the main HUD.
Sources: https://big-ambitions.wiki/guides/controls , https://steamcommunity.com/app/1331550/discussions/0/6918175214324925726

**Two Point Hospital** — their redesign case study (vividfax.github.io): draw an *interaction diagram* of a minute of play → wireframe → **cull repeated information** and **move the dismiss button to the right** to cut mouse travel. Small, measurable wins.
Source: https://vividfax.github.io/two-point-hospital

**Two Point Campus** — a dedicated **Management View** mode: an overlay that highlights staff and guests with low needs or unresolved issues across the whole facility, instead of the player clicking every character. HUD icons are few, and the management layer is a *toggle*, not a permanent clutter.
Source: https://gamefaqs.gamespot.com/pc/323032-two-point-campus/faqs/82357/game-interface-grand-tour

### 2.2 Recommended Hotelium HUD layout

- **Top strip:** day/season, cash + net/day, guest count (≤5 KPIs), speed controls (⏸ 1x/2x/3x) at top-right. Dark/muted background; bright only for alerts (Anno rule).
- **World:** ≥70% of screen, no permanent UI over it.
- **Bottom-left:** notification queue (collapsible). **Bottom-center:** action modes (Build / Staff / Pricing). **Bottom-right:** overlay toggles (mirrors MGT2's bottom-right heatmap toggles).
- **Selection panel** slides in from the right; dismiss is always the same button, always in the same place (Frostpunk rule, §5).

---

## 3. Heatmaps & Overlays

### 3.1 Patterns that work

**Mad Games Tycoon 2** (doc 01 + community guides): two always-available overlay toggles bottom-right — **quality (star)** and **temperature (thermometer)**; tint goes *darker green* as a need is satisfied (**dark green = done**); hotkeys **7** quality, **8** dirt, **0** hide walls, **6** labels. Dev-confirmed: heat the *whole walking path* — corridors and lounges count.

**Two Point Campus Management View** — an entity-level overlay (not zone-level): instantly shows *who* has a problem, which is more actionable than *where* a zone is bad.

**Cities: Skylines** — the canonical city-builder overlay suite (electricity/water/polls/traffic), each toggleable, each with a legend. CS2's execution was criticized, but the pattern (one toggle per question, mutually exclusive overlays, legend chip) is stable.

### 3.2 Rules for Hotelium overlays

1. **One question per overlay.** Temperature answers "is it warm enough here?"; dirt answers "who needs cleaning?"; demand answers "which rooms sell?". Never stack two overlays into one color ramp.
2. **Toggle + hotkey + persistent legend chip** while active.
3. **Green = satisfied, red = broken** must be consistent with the rest of the UI (MGT2's dark-green convention is community-beloved; keep it).
4. **Never require color alone** — add shape/icon redundancy (▼/▲ arrows, distinct glyphs per state). Required for colorblind accessibility and it also reads faster (Slg-tsukurikata, §7).
5. Overlays dim/desaturate the world slightly so the ramp is legible against the low-poly art.

---

## 4. Tooltips & "Why" Explanations

### 4.1 Three levels of tooltip

**Two Point Hospital** (dev interview, PCGamesN) deliberately built **three tooltip depths**: (1) hover = quick interactive tooltip ("how bored/tired is this guest?"); (2) hover the tooltip = expanded data; (3) click = full detail panel. Their philosophy: depth *without* overload — "as much as possible, depending how deep you drill in" — and the world should look like "a little animated world," "not blotted by lots of UI poking above their heads."

**Big Ambitions** — the opposite failure; its players' QOL demands (forum threads): **one-line tooltips on every purchasable item** (capacity, decorative vs functional, requirements — players guess today); **tooltips must link to the F1 help entry**; **transparent tooltips must block clicks on what's underneath**.
Source: http://forum.bigambitionsgame.com/t/a-list-of-requested-qol-improvements-post-0-5-3/5602

**MGT2** (doc 01): failure is feedback, not a dead end — bad reviews *say why* (wrong sliders, wrong genre combo, missing features). This "explain the outcome" pattern is the single most cited reason a tycoon game feels fair.

### 4.2 Rules for Hotelium

- Every number the player can click has a **"why" affordance**: revenue per night → click → breakdown (base rate × occupancy × modifiers). "Why am I always broke?" is the canonical currency-UI failure (aigamedev).
- Tooltip depth: hover = name + 1-line summary; click = full panel with the causal chain (price, demand, staff coverage, condition).
- Tooltips are **modal to interaction**: while a tooltip is open, world clicks go to it, not through it.
- Every tooltip states **prerequisites and effects** in one line before purchase (decorative vs functional, capacity, upkeep).
- Tooltips never cover the thing they describe; anchor them offset from the cursor/entity.

---

## 5. Notifications: Ticker vs Modal

### 5.1 The tier system (consensus across sources)

Three tiers, each with a fixed home on screen (N-hance notification-UI guide + RimWorld-like analysis):

| Tier | Examples | Behavior |
|---|---|---|
| **Critical** | fire, guest walking out, staff quitting, bankruptcy imminent | edge flash / center toast + optional auto-pause; always visible |
| **Major** | milestone reached, room 5-star, big booking | short celebratory moment, top-center |
| **Routine** | item delivered, small reputation tick, day summary | quiet corner feed entry only |

Rules that recur everywhere:

- **Notifications are a queue, not a stream** (Usertack) — events stack in one reviewable place; they never pop over the world.
- **Locatable:** every notification one-clicks to its subject (camera jump + selection).
- **Fatigue-proof:** identical alerts merge (×N badge), can be muted and threshold-configured; repeated identical alerts train players to ignore *all* alerts.
- **Consistent iconography** keeps related concepts linked (Endless Space analysis): the turn-start stack shows *all* pending actions, glanceable by icon; the criticized contrast (GC3) shows 30 identical non-stacking icons.

### 5.2 What Big Ambitions got wrong (and fixed)

EA launch complaints (Steam, Jul 2024): pop-ups for everything blocking activity; pop-ups covering the tiny green "subway" action button; notification floods (one alert per appliance for an out-of-stock product). Their 0.6 patch (SteamDB #16068407) response: **streamlined, less-intrusive overlays/popups, keyboard/proximity-triggered, employee names at desks instead of floating popups** — the canonical "ship → complain → consolidate" story to copy proactively.

### 5.3 Recommended Hotelium notification design

- **Bottom-left queue** (collapsible, max ~5 visible, click to expand) for routine/major.
- **Top-center banner with auto-pause option** for critical only.
- **Grouping rule:** N identical events → one notification with "×N" and a list. Out-of-stock across 12 fridges = 1 notification, not 12.
- Every notification has: icon (shape-differentiated per type), title, one-line cause, and a **jump-to** button.
- Settings: duration, sound volume, disable routine tier, per-category mute.

---

## 6. Keyboard Shortcuts

### 6.1 Patterns

- **MGT2:** 1/2/3 = game speed; 6 = room labels; 7 = quality view; 8 = dirt view; 0 = hide walls. Full list: https://www.magicgameworld.com/mad-games-tycoon-2-controls-hotkeys
- **Frostpunk (console port, Gamasutra):** two menu axes — **Command Radial (LT): "I want to *do* X"** and **Shortcuts Menu (RT): "I want to *know* / contextual X"** — plus *one button to always close, one to always confirm*. Source: https://www.gamedeveloper.com/design/the-simple-most-difficult-challenge-of-bringing-frostpunk-to-consoles
- **Apple game-controls HIG:** prioritize **single-key commands** (I = inventory, M = map), map the main action to Space, keep related actions on adjacent keys, and **let players customize bindings**. Source: https://developer.apple.com/design/human-interface-guidelines/game-controls
- **Big Ambitions:** EA 0.6 made pop-ups keyboard/proximity-triggerable, but many actions remain mouse-only (no Steam Deck support). Source: https://big-ambitions.wiki/guides/controls

### 6.2 Recommended Hotelium key map

| Key | Action |
|---|---|
| Space | pause/resume |
| 1 / 2 / 3 | speed 1x / 2x / 3x |
| B | build mode |
| S | staff panel |
| P | pricing panel |
| T / Y / U | overlays: temperature / dirt / demand |
| H | hide walls (MGT2 convention) |
| L | room labels |
| F | notification queue |
| F1 | help (and every tooltip links here) |
| Esc | always close (one button, one behavior) |
| Tab | cycle selectable entities (keyboard alternative to clicking) |

Plus a rebindable action map (Apple HIG) and on-screen hint chips showing the key next to every action button.

---

## 7. Onboarding, Tutorials & Checklists

### 7.1 What players hate

- **Cities: Skylines 2** — forced "guided tour" word-bubble tutorials that interrupt the current task are among the most-cited complaints (TapTap post 6454531); tours that block flow train players to skip everything.
- **General management-sim pain points** (Polden community survey): >3 nested menus; unskippable tutorial popups during crises; metrics hidden behind hover states.
- **MGT2** — its pinned Basic Gameplay Tutorial is *opt-in* and skippable, so the community treats it as a resource, not an obstacle.

### 7.2 What works

- **Teach one system at a time through play** (Usertack), with a permanent reference (F1 help) available afterward — the reference is what makes tutorial-light onboarding safe.
- **Big Ambitions 0.6:** contextual, proximity/keyboard-triggered help instead of interrupting modal popups.
- **Endless Space pattern:** the turn-start stack doubles as a tutorial — the game shows *what needs attention this turn* rather than telling you via popup.
- **A persistent objective checklist** (city-builders' "goals" panel pattern) beats scripted tours: the player self-selects when to read.

### 7.3 Recommended Hotelium onboarding

1. **No forced tours.** A **Checklist panel** (collapsible, top-right) with 5–7 objectives ("Build 3 rooms", "Hire a cleaner", "Set a room price", "Reach 4.0★"), each with a *Show me* button that highlights the relevant UI.
2. First-time hints appear as **ghost highlights on the real button** (not a modal), dismissible, never re-shown.
3. F1 help is complete and searchable from day one; every tooltip links to it.
4. Critical alerts never stack tutorial popups on top (the "unskippable popup during crisis" anti-pattern).

---

## 8. Financial Charts & Money UI

### 8.1 Chart-type selection (Slg-tsukurikata + aigamedev currency-UI guide)

| Question | Chart | Notes |
|---|---|---|
| How is cash trending? | **Line** (time series) | daily net cash, occupancy over time |
| Compare categories? | **Bar** | revenue by room type, cost by department |
| Where does money go? | **Pie / stacked bar** | cost breakdown — collapsible, low priority |
| Is this number good? | **KPI + delta** | cash big & top; ±% vs yesterday |

Hard rules from the sources:

- **Limit always-visible KPIs to 1–2** (cash + one secondary like net/day or occupancy). Everything else lives in the finance panel.
- **Color-code with redundancy:** green/red for sign, but also ▼/▲ glyphs and text labels — never color alone (colorblind + speed).
- **Grouping & proximity:** related numbers sit together; ≥ 44×44px spacing between interactive elements to prevent mis-taps.
- **"Why am I always broke?"** — the currency-UI failure mode is showing the balance without the *cause*. Hotelium's cash display should always carry a net/day delta and be clickable to the breakdown (§4).
- Sprawling graphs hide behind a menu; only decision-affecting values stay on the HUD (Hailing From the Edge).

### 8.2 Recommended Hotelium finance panel

- Top HUD: **Cash** (large) + **net/day** (small, ▲/▼ colored + glyph).
- Finance panel (P): line chart of cash & occupancy (last 30 days), bar chart revenue-vs-cost by category, collapsible cost-breakdown pie; every chart element clickable → filters the list below.
- All numbers formatted with thousands separators and consistent 2-decimal currency; never mix formats.

---

## 9. Click-Card Ergonomics & Selection

### 9.1 Selection is a UI problem

**Big Ambitions** launch frustrations (Steam): clicking selects the *wrong* building (overlapping hitboxes, no wall-minimize); cursor interacts with objects *behind* transparent popups; the subway's tiny green action button gets covered. **Item Level review:** "You will often find yourself selecting the wrong thing due to popup windows overlapping each other" — selection accuracy is the #1 feel-killer in 3D tycoons.
Sources: https://steamcommunity.com/app/1331550/discussions/0/6918175214324925726 , https://itemlevel.net/big-ambitions-review-build-your-business-empire

### 9.2 Rules for Hotelium

1. **Selection panel = the click-card.** Click a room/guest/staff → right-side panel with portrait/icon, 3–5 key stats, and the primary actions (rename, assign, price). Panel is compact; "more" expands in place (Two Point's drill-depth philosophy).
2. **Hitbox hygiene:** raycast priority order = UI panel > tooltip > interactive entity > building shell > ground. Transparent overlays must never swallow clicks intended for the world, and world clicks must never pass through an open tooltip (§4).
3. **Cursor affordance:** hover highlight (outline, Two Point/Frostpunk accessibility convention — "outline interactive elements") + cursor change; the selected entity gets a persistent outline while its panel is open.
4. **Target sizes ≥ 44×44px** for all clickable world UI (subway-button lesson) and panel buttons (thumb-zone + Slg rules); spacing ≥ 8px between them.
5. **Tab cycles entities** so keyboard players are not dependent on pixel-precise clicking.
6. Deselect = Esc or click empty ground; the panel's close button is always top-right of the panel (Frostpunk: one close button, always).

---

## 10. Anti-Patterns Players Hate (Checklist)

Consolidated from every source; use as a review gate for every new UI feature:

1. **Modal popups for routine events** — they block the task they're about (Big Ambitions #1 complaint).
2. **Notification floods** — one alert per sub-event instead of a grouped ×N (Big Ambitions out-of-stock thread).
3. **Color-only state signaling** — unreadable for colorblind players and slower for everyone.
4. **>3 nested menus** to reach anything (Polden survey).
5. **Metrics hidden behind hover with no click alternative** (Polden; also breaks touch).
6. **Forced, unskippable tutorial tours that interrupt the current task** (CS2).
7. **Bright, flashy permanent HUD** — tires the eyes and steals attention from the world (Anno).
8. **Inconsistent iconography** — same icon for different things, different icons for the same thing (GC3/Endless Space analysis).
9. **No UI scaling / no HUD scale option** (Frostpunk 2 "UI is atrocious" thread: tiny icons, no scaling, hard-to-find resource transfers, bright-white Council panel hurting readability).
10. **"Connect-the-dots" minigames** inserted into routine management (Frostpunk 2 complaint).
11. **Tooltips you can click through** (Big Ambitions QOL list).
12. **Auto-features that are silently bad** (MGT2 auto-furnish: over-fills desks and still charges full price — doc 01 §2.1). If Hotelium ships auto-assign/auto-build, it must be *good* and *priced honestly*.

Frostpunk 2 critique thread (all points above in one place): https://steamcommunity.com/app/1601580/discussions/0/4699035966525967575

---

## 11. Accessibility Baseline (Cheap Wins)

From Family Gaming Database audits (Two Point Hospital: 14 features; Frostpunk: 8) and accessiblegamedesign.com:

- **HUD scale slider** (whole-HUD scaling is an accepted alternative to per-element customization).
- **Outline/highlight interactive elements** — also answers "what can I click?" for everyone.
- **Audio cues for visual events** and vice versa (Two Point has both).
- **Adjustable speed + difficulty** at any time; **remappable keys**; no simultaneous/hold/rapid-press requirements.
- Text contrast ≥ 4.5:1; ≥ 18pt effective text size (Google playable-certification guideline).

Sources: https://www.familygamingdatabase.com/accessibility/Two+Point+Hospital , https://accessiblegamedesign.com/guidelines/HUD.html , https://developers.google.com/youtube/gaming/playables/certification/best_practices_design

---

## 12. Prioritized Recommendations for Hotelium

Ranked by (impact ÷ effort) for a Unity 6 uGUI project; suggested order: 3 → 4 → 6 (cheap legibility), then 1 → 2 (structural), then 5 → 7 → 8 → 9.

| # | Upgrade | Source pattern | Effort |
|---|---|---|---|
| 1 | **Notification queue** (grouped ×N, jump-to, tiered, bottom-left) replacing modal popups | §5 | M |
| 2 | **Selection panel** with click-card + hover outline + hitbox priority fix | §9 | M |
| 3 | **Overlay toggles** (temperature/dirt/demand) with hotkeys, legend chips, green=good | §3 | S |
| 4 | **KPI top strip**: cash + net/day with ▲/▼ redundancy; ≤5 items; dark muted style | §2, §8 | S |
| 5 | **Three-depth tooltips** + "why" chains on every number + F1 links | §4 | M |
| 6 | **Keyboard map** (§6.2) + rebindable + on-screen key chips | §6 | S |
| 7 | **Checklist onboarding** with *Show me* highlights; zero forced tours | §7 | S |
| 8 | **Finance panel** with line/bar/collapsible-pie per §8 chart rules | §8 | M |
| 9 | **HUD scale slider** + outline-interactive-elements accessibility pass | §11 | S |
| 10 | **Anti-pattern review gate** (§10 checklist) in the UI definition-of-done | §10 | XS |

