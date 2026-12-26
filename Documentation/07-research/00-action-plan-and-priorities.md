# Hotelium Research Synthesis & Action Plan

**Document type:** Research synthesis & action plan
**Status:** Complete
**Version:** 1.0
**Last updated:** 2026-12-24
**Purpose:** Master synthesis of the 11 research reports in this folder (01–11) into a single actionable plan: quick wins, next implementation waves, pitfalls to avoid, and a commercial-safe free asset upgrade stack.
**Related:** [01-development-roadmap.md](../05-planning/01-development-roadmap.md), [02-project-structure.md](../04-implementation/02-project-structure.md), [03-game-design-document.md](../00-project-management/03-game-design-document.md)

---

## 1. Research Index — What Each Report Covers

| # | Report | One-line summary |
|---|--------|------------------|
| 01 | [Mad Games Tycoon 2 — Mechanics & UX](01-mad-games-tycoon-2-mechanics-and-ux.md) | The dev-sim tycoon template: legible loop ticks, expected-quality estimates, failures that explain *why* (QA reports), global staff dials, hotkeys, and the localization-quality lesson from MGT2's Steam reviews. |
| 02 | [Hotel Tycoon Competitors](02-hotel-tycoon-competitors.md) | Market map anchored on Hotel Architect (Pathos/Wired, ~95% positive of 1,068 English reviews as of 2026-12-24) plus Hotel Magnate, Bear and Breakfast, Two Point Hospital, and Software Inc., with a method: beloved mechanics, review sentiment, visual polish, satisfaction loop, expansion. |
| 03 | [Hotel Economy, Pricing & Balancing](03-hotel-economy-pricing-and-balancing.md) | Real-world hospitality KPIs (Occ, ADR, RevPAR, TRevPAR, GOPPAR, GOP margin, RGI, MPI) and the GOP cost flow; early/mid/late pacing with explicit anti-snowball design. |
| 04 | [Tycoon UI/UX & Readability](04-tycoon-ui-ux-and-readability.md) | Three-layer IA (Overview/Detail/Action), ≤7 always-visible indicators, "3-second judgment", notification queue instead of modals, shape/color redundancy, hitbox priority, ≥44×44px touch targets — each backed by a named game. |
| 05 | [Unity URP Low-Poly Diorama Visuals](05-unity-urp-low-poly-diorama-visuals.md) | Camera, lighting, and interior-visibility techniques: wall ducking via instance-matrix scaling (pivot at base) preferred over transparency, stencil cutter + two URP Renderer Features as the alternative, warm directional light recipe. |
| 06 | [Procedural Audio & Game Feel](06-procedural-audio-and-game-feel.md) | Sound as positive reward, not neutral expiry: combo pitch escalation, one-frame anims need one-frame sounds, material rock-paper-scissors (softest wins), priority ducking for milestones, anti-fatigue at 2×–4× speed. |
| 07 | [Guest AI, Emergent Stories & Reviews](07-guest-ai-emergent-stories-and-reviews.md) | Needs-based action selection (Sims), happiness-target drift with per-guest tolerances, RCT happiness/OpenRCT2 guest stats, Planet Coaster goals-vs-needs brain, 6 guest archetypes, event-log-grounded review generation, undercover inspectors, incident cascades. |
| 08 | [Staff AI, Schedules & Automation](08-staff-ai-schedules-and-automation.md) | TPH room×staff toggle grid with tunable break thresholds (~40% TPM default is too low per Steam), PA2 Regime/Permissions/Room-Labour split, changes applied between jobs never mid-task, scheduler deadlock fix via stable-ID ordering, Cornell ~13–14 rooms per attendant. |
| 09 | [Building Grid, Expansion & Furniture](09-building-grid-expansion-and-furniture.md) | Room templates (TPH), blueprint-as-first-class-entity with Ctrl+C/X/V (Factorio) and post-placement editability (Sims 3), room-wide select-all/duplicate (Software Inc.), and the auto-furnish backlash lesson. |
| 10 | [Free Commercial-Safe Asset Catalog](10-free-cc0-assets-and-tools-catalog.md) | Verified CC0/OFL/ISC asset stacks (Kenney, Quaternius, KayKit, Lucide/Tabler, Sonniss) for 3D, characters, UI, fonts, and audio, with commercial-safety rules and attribution practice. |
| 11 | [Apaleo & Real-World Data Opportunities](11-apaleo-real-world-data-opportunities.md) | PMS vocabulary (unit groups, OverNight/DayUse time slices, rate plans, services-as-extras), Open-Meteo ERA5 climate + Nager.Date holiday demand signals — offline-first, zero PII, baked snapshots, with trademark caution. |
| 15 | [Big Ambitions — Mechanics & UX](15-big-ambitions-mechanics-and-ux.md) | Empty-shell start, Uncle Fred Bronze/Silver/Gold mission chain, `BizMan` shift grid & demands, HQ manager automation, Interior Designer bottleneck UX, and Steam review anti-goals. |
| 16 | [Apaleo Events & Group Blocks — Game Design](16-apaleo-events-and-group-blocks-design.md) | Verified `MeetingRoom`/`EventSpace`, `DayUse` slices, `Groups`/`Blocks` state machine, and `Services` turned into an active MGT2-style RFP -> Prepare -> Event Day -> 4-Score Reveal loop. |
| 17 | [Game-Feel Transformation Roadmap (Waves J–M)](17-game-feel-transformation-roadmap.md) | Master phased plan across Wave J (Empty Start + Mentor Missions), Wave K (Apaleo Events), Wave L (Tile Furniture + World Juice), and Wave M (Supplies, Shift Grid & HQ Automation). |
| 18 | [Mad Games Tycoon 2 — Binary Architecture Teardown (REA)](18-mad-games-tycoon-2-binary-architecture-teardown.md) | Static REA teardown of MGT2's `Assembly-CSharp.dll` and `Extern/Text/DATA` covering `mainScript`, `mapScript` heatmaps, `copyRoomScript`, `autoInventarScript`, `objectScript` ghost fallbacks, `characterScript` dual-timer pops, and Hotelium UX mappings. |

---

## 2. Top 10 Quick Wins

High impact, low cost, presentation/UI only. No new simulation systems required.

| # | Quick win | Source | Why it's cheap |
|---|-----------|--------|----------------|
| 1 | **Notification queue instead of modal popups** for routine events (booking, check-in, incident) — a scrolling feed with click-to-focus | 04 (Big Ambitions top complaint) | UI only; replace/stack existing toasts |
| 2 | **F1–F6 hotkeys + bottom action bar** for the 6 core management verbs (build, staff, price, marketing, finance, night report) | 01 (MGT2) | Input mapping + existing panels |
| 3 | **Shape/icon redundancy on every status color** (▼/▲ arrows, distinct glyphs per status) so color-blind players never lose information | 04 | Add glyphs next to existing colored indicators |
| 4 | **Hitbox priority order enforced**: UI panel > tooltip > entity > shell > ground | 04 | Raycast ordering pass in the existing picker |
| 5 | **44×44px minimum hit targets with ≥8px spacing** across panels and toolbar | 04 | Layout constants pass |
| 6 | **Wall ducking** — scale interior-facing walls down via instance matrix `full * Scale(1, y, 1)` with pivot at base, radius 1–2 tiles around camera focus | 05 | Renderer change only; no geometry edits |
| 7 | **Warm-tinted directional light** (#FFF2DC–#FFE8C8, elevation 35–50°) for diorama readability | 05 | One-line lighting setting |
| 8 | **Sound = reward, not expiry**: confirmations with pitch-escalating combos, one-frame sounds paired to one-frame anims, milestone cues duck everything else | 06 | Audio event wiring only |
| 9 | **Global staff policy dials** (break count, pressure, crunch, motivation recharge) replacing per-employee micromanagement | 01, 08 | Expose existing staff stats as 3–4 sliders |
| 10 | **CREDITS.md + in-game attribution/credits screen** shipped with the first build | 10, 11 | Documentation + one static scene/panel |

---

## 3. High-Impact Waves F, G, H

Waves A–E are shipped (starter team/guest agents → MGT2 exterior/living guests/16 props/HUD → URP/procedural audio/rounded UI skin/icons). The roadmap's `WP-01`…`WP-10` work packages ([01-development-roadmap.md](../05-planning/01-development-roadmap.md)) supply sequencing; the lettered waves below are the next implementation increments. Each wave is presentational or systemic but self-contained, with dependencies noted.

### Wave F — Feel & Readability (presentation)

Goal: the hotel *reads* at a glance and *responds* to every player action.

- Three-layer information architecture: Overview / Detail / Action panels; ≤7 always-visible indicators; "3-second judgment" pass over every screen (04).
- Notification queue with Night Report digest; remove modal popups for routine events (04).
- Wall ducking + interior visibility (Renderer Feature path if ducking alone is insufficient) (05).
- Procedural audio feedback layer: reward-on-confirm, combo escalation, priority ducking for milestones (06).
- F1–F6 hotkeys, 44px targets, color-redundancy pass (01, 04).
- **Dependencies:** none beyond shipped presentation stack; unblocks all later waves' UI surfaces.

### Wave G — Living Hotel (simulation core)

Goal: guests and staff feel alive, and the hotel's state machine is legible.

- Guest model: 4–6 needs with stocks, 6–10 trait vectors, happiness-target drift with per-guest tolerances; 6 archetypes (Budget Traveller, Standard, Luxury Seeker, Family, High Roller, Wellness Seeker) with targeting sliders (07).
- Review generator grounded in an event log with a salience filter; prose and score decoupled so reviews explain *why* (07, 01).
- Staff chain: fatigue → happiness → effectiveness, break-frequency policy, resignation escalation; changes apply between jobs, never mid-task (08).
- Room state machine: dirty → cleaning → inspect → ready, ~2h service-level agreement, Cornell coverage ratio (~13–14 rooms per attendant) as a soft constraint (08).
- Scheduler hardening: mutual-reservation deadlock fix via global stable-ID acquisition order (08).
- **Dependencies:** Wave F UI surfaces (detail panels, notification queue) for feedback and debugging.

### Wave H — Systemic Depth & Real-World Data (endgame systems)

Goal: depth and authenticity that competitors lack, without scope creep.

- Incident cascade with ~30-minute escalation window and the 80%-compensation service-recovery paradox (07).
- Inspectors/VIP guests as hidden personas (undercover critics, star inspections) (07).
- Rate plan builder: unit groups = room tiers; time slices (OverNight/DayUse); inclusions vs. bookable extra services; min-stay and closed restrictions; city tax (11, 03).
- Demand model: Open-Meteo ERA5 climate snapshot + Nager.Date holidays baked offline at ship time (11); anti-snowball pacing and KPI instrumentation (Occ/ADR/RevPAR/GOP flow-through) per (03).
- Building tools: room templates, Ctrl+C/X/V blueprints with post-placement editability, command-pattern undo/redo, floor-slicing camera, connectivity validation (09).
- Prestige/decor synergy overlays and economy balance pass (03, 09).
- Free asset upgrade pass (§5) applied room-by-room as templates stabilize.
- **Dependencies:** Waves F + G complete; rate-plan economy needs Wave G guest archetypes to be meaningful.

### 3.1 Next Transformation Waves (J–M)

See [17-game-feel-transformation-roadmap.md](17-game-feel-transformation-roadmap.md) for the active-game transformation following Waves A–I: **Wave J** (Empty-Shell Start + Mentor Mission Chain), **Wave K** (Apaleo Events & Group Blocks), **Wave L** (Tactile Tile Furniture Placement & World Juice), and **Wave M** (Supplies, Weekly Shift Grid & Earned HQ Automation).

---

## 4. Top 10 Pitfalls to Avoid (Steam-Review-Backed)

| # | Pitfall | Evidence | Mitigation |
|---|---------|----------|------------|
| 1 | **Inert guests** who stand still with no visible wants | Bear and Breakfast (negative reviews) | Wave G needs-based AI with visible thought bubbles (07) |
| 2 | **Autosave/crash reliability** — progress loss is the #1 review driver | Hotel Magnate | Deterministic save serialization + autosave tests from Wave G on (02) |
| 3 | **Waiting-gated progression** — idle time between unlock tiers | Hotel Magnate, MGT2 late game | Always-available action: templates, blueprints, night report (01, 02) |
| 4 | **Item-spam prestige meta** — players game aesthetics with cheap decor floods | Two Point Hospital | Prestige from synergy + condition, not raw item count (03, 09) |
| 5 | **Positioning/depth mismatch** — looks deep, plays shallow | Bear and Breakfast | Ship Wave G's full guest/staff chain before EA (02) |
| 6 | **Complexity-wall onboarding** — first hour teaches nothing legible | Software Inc. | F1–F6 hotkeys + tutorialized first build (01, 04) |
| 7 | **Dishonest auto-furnish** — charged regardless of checkbox; capacity overflow (18 desks where 10 needed) | MGT2 auto-furnish backlash | Charge only placed items; validate capacity on paste (01, 09) |
| 8 | **Modal popup floods** for routine events | Big Ambitions, CS2 forced tour | Notification queue (Wave F quick win #1) (04) |
| 9 | **Facility edits silently unassign staff** | Hotel Architect | Reassignment preview + confirm on room edits (02, 08) |
| 10 | **Hardcoded strings / localization debt** — top-5 negative theme for MGT2 | MGT2 Steam reviews | String-table from day one; no hardcoded literals in UI code (01) |

---

## 5. Recommended Free Asset Upgrades (Commercial-Safe)

Full verified catalog: [10-free-cc0-assets-and-tools-catalog.md](10-free-cc0-assets-and-tools-catalog.md). Recommended stack per category, all usable on a paid Steam release:

| Category | Primary (QAL/CC0) | Fallback | Notes |
|---|---|---|---|
| Interiors & furniture | Quaternius *Ultimate House Interior*; KayKit *Furniture Bits* | Kenney *Furniture Kit* (140 assets, CC0) | Low-poly matches diorama style |
| Characters | Kenney *Mini Characters* (40 animated, 384 anims, incl. wheelchairs) | Quaternius *Modular Men*; Kenney *Blocky Characters* | Accessibility variants included |
| Hotel shell / city | Kenney *City Kit (Commercial)*; Kenney *Building Kit* (80 animated) | KayKit modular walls | Building Kit animations suit construction feedback |
| UI | Kenney *UI Pack* (430) or *UI Pack Adventure* (130) | — | Sprites only; keeps rounded skin coherent |
| Fonts | Inter / Plus Jakarta Sans (OFL 1.1) | — | Bundle `OFL.txt` beside each `.ttf` |
| Icons | Lucide (ISC), Tabler (MIT) | — | Shape-redundancy glyphs from pitfall table |
| Audio | Kenney *Interface Sounds* (100), *UI Audio* (50), *Impact Sounds* (130), *Music Jingles* (85) | Sonniss GDC (custom royalty-free); Freesound **CC0 only** | Freesound CC-BY items must be logged or skipped |

**Commercial-safety checklist** (from docs 10 & 11):

1. Ship `CREDITS.md` regardless of whether attribution is legally required; add an in-game credits screen (quick win #10).
2. Never redistribute raw asset packs — re-import and commit only meshes/materials actually used.
3. Log Freesound item URL + license for every sound; skip anything not CC0.
4. Bundle `OFL.txt` beside every OFL font file.
5. Verify license files on first import of any new pack.
6. Trademark caution: invent hotel names/trade dress; never copy real hotels' branding (doc 11).
7. Real-world data (Open-Meteo ERA5, Nager.Date) must be baked into offline snapshots at ship time — no live API calls in the shipping build; keep zero PII and read-only integrations.