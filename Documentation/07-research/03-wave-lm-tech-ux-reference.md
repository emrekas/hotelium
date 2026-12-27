# Waves L–M Technical, Audio, Building, AI & UX Reference

Condensed engineering & UX specifications distilled from audio (`06`), staff AI (`08`), building (`09`), Big Ambitions (`15`), MGT2 teardown (`18`/`01`), URP (`05`), and UI DoD (`04`).

---

## 1. Procedural Audio & Game Feel (`06`)

### 1.1 Voice Budget, Cooldowns & Anti-Fatigue (2×–4× Speed)
- **Global live-voice cap:** **24** concurrent SFX; steal oldest/quietest lower-priority voice.
- **Speed-scaled cooldowns:** Multiply per-cue cooldown by game speed (or measure min gaps in **game time**, e.g. 40 ms @ 1× → 160 ms @ 4×). Reject new transient rather than cutting active; choke same-layer chimes (`room complete`).
- **Jitter:** pitch **±5%** (VO/bells **≤ ±40 cents**), gain **±1.5 dB**, **−2 dB per active copy** of same cue; round-robin pool `N = clamp(ceil(3*r) + 1, 3, 8)`.

| Sound Class | Max Voices | Cooldown (1×) | Priority Rule |
|---|---|---|---|
| Ordinary hit / UI tap | 3–4 | 40–80 ms | Lowest; skip when full |
| Secondary / faint layer | 2–3 | 50–100 ms | — |
| Critical / alert | 2 | 100–150 ms | ≤1/sec per alert key |
| Loss / failure | 2 | 100 ms | Never buzzer; descending muted cadence |
| Key milestone / star | 1–2 | none | Highest; **ducks −8 dB** |

- **Ducking:** Priority cue (star guest, milestone, upgrade) ducks ambience+music **−8 dB** in **50 ms**, recovers over **400 ms**.
- **Streak combo:** Cash/coin pitch climbs **+1 semitone** (`1.06^N`) per step, **cap +6**, reset after **3 s idle**.
- **Long-tail audit:** Only 1 cue family (bell/star) gets a long tail; max **≤3** long-tail cues firing per real second at 4×.
- **Timing & micro-tuning:** Zero leading silence, trigger same frame. Place `<450 ms` (90→70 Hz thump + chime), demolish `≤300 ms` (220 ms crumble + 3 splinters), cash `~550 ms` (2–3 clinks), deny `<250 ms` (2 muted knocks minor 2nd apart), cancel tuned **−15 to −20 cents** vs confirm; −6 dB bell cut @ 6 kHz leaves headroom.
- **Ambience:** Lobby bed −18 to −22 LUFS (HVAC/room tone + sparse texture); exterior 3-tier city bed; zone crossfade 1–2 s + 1.5 kHz interior LPF; shift content by time of day.
- **Unity synthesis:** `usfxr` for UI blips; `AudioClip.SetData` offline/seeded thumps; `OnAudioFilterRead` or Burst Unity 6.3 `IGeneratorDefinition` for continuous layers.

### 1.2 Squash & Stretch Timing (Visual Child Only, Never Collider)
Volume-preserving inverse scale: **`xz = 1 / sqrt(y)`** (one tween per object; cancel-and-restart; scale by importance; expressed in game seconds):

| Window | Action |
|---|---|
| **0 ms** | Input → SFX same frame; start squash/stretch on visual child |
| **0–120 ms** | Stretch up (`amount +0.25`, `xz = 1 / sqrt(y)`) |
| **120–180 ms** | Settle / squash on land (`amount -0.30`) |
| **180 ms** | Secondary SFX transient on settle frame (chime/coin) |
| **180–400 ms** | Particle burst (dust/sparkle) spawned at squash frame |

---

## 2. Staff AI, Schedules & Deadlock Checklist (`08`)

### 2.1 Ratios & Roles
- **Cornell housekeeping ratio:** **13–14 guestrooms per attendant/shift** (luxury ~1:1; 100-room limited-service ≈ 15–20 total staff).
- **Room turnover SLA:** checkout 11:00 → `dirty -> cleaning -> inspect -> ready` within **2 h** (full clean ≈ **45 min**, tidy ≈ **20 min**, DECA).
- **Receptionist:** sized to arrival **peaks** (~5 arrivals/shift baseline). Maintenance: reactive tickets (~1/shift). Porter: 0–3 support.
- **Policy split (PA2):** **Regime** (hourly blocks = when) · **Permissions** (zone access = where) · **Room Labour** (staff quota/room = how many) + zone priority. **Rule:** Default = all qualified rooms; schedule/priority changes apply **between jobs**, never mid-task.
- **Morale / fatigue:** TPH break thresholds >40% default (TH tired hurts happiness from 30%; <50% angry/raise; >75% calm; ~10% one-off bonus avoids wage ratchet). Training consumes real staff-time (TPH: 240 TU).

### 2.2 §4 Deadlock & Stall Prevention Checklist
| Failure Mode | Required Fix |
|---|---|
| Stale cached paths | Re-validate 1 tile ahead each step; rebuild occupancy map per tick (no ghost blockers) |
| Endless retry of impossible work | **10 s failure lockout** per item; toil lists with per-step preconditions; release + exp backoff |
| Mutual reservation deadlock | Acquire reservations in **global stable-ID order** (no cycles); final toil always releases |
| Idle NPC with pending work | Invariant test: no idle NPC while reachable, unreserved eligible job exists; reserve item+dest atomically |
| Unreachable allocation | O(1) nav-graph reachability pre-check; pathfind only on new dest / blocked path |
| Wedged agents | Recovery ladder: state fix → behavior restart → full reset (protect held items) |
| Crowded gridlock | MAPD wait-cycle: force one critical unit to diverge locally |
| Ghost tiles from NPCs | Standing NPCs = **path cost 12**, **not blockers**; recompute-on-block every 0.2 s |
| Starvation / >10 staff | Scheduler aging + consequence weights; Hungarian optimizer when >10 staff |
| No urgency | Calendar urgency boosts priority for expiring windows, surfaced in UI |

---

## 3. Building Grid, Multi-Floor & Prestige (`09`)

- **Blueprints & copy-paste:** First-class persisted room templates (save/rename/overwrite/delete) + `Ctrl+C`/`Ctrl+X`/`Ctrl+V` rect/floor paste. **Graceful-skip paste:** skip unfitting items instead of erroring; placed templates remain editable (Sims 3). Auto-furnish is fallback only: capacity-aware, charge **only** placed items.
- **Undo/redo:** **100-action command-patch stack** (`Ctrl+Z`/`Y`/`Shift+Z`) reverting occupancy + cost + entity deltas atomically + **camera jump to affected floor**; no penalty in build mode.
- **Snap, rotation & validation:** Grid snap default + freeform toggle; `R` quarter-turn (`0..3`) with footprint swap; AABB overlap shrunk 5 cm; green/red ghost with specific human-readable failure reason; **~10-cell nearest-valid-cell snap search** (placement errors only, never cost/tier). Validate doors against furniture overlap, wall cell requirement, and enclosure.
- **Multi-floor & reachability:** Floor-slice modes (full / isolated / cutaway). Elevators: vertical drag, car count, speed, SCAN dispatch, wait-time → satisfaction. **Stairs capped ≤ 4 flights** (UI hint; escalators for retail/service). **Build-time reachability check:** red ⚠ badge on unreachable rooms, blocks guest assignment.
- **Decor metadata & TPH L1–L5 prestige buffs:** Schema `prestige`, `attractiveness`, `noise`, `heatingRadius`, `maintenanceNeeded`, `synergy` (show heating/AC radius circle *while placing*).

| Prestige Level | Staff Happiness Buff | Guest / Patient Buff |
|---|---|---|
| L1 | 0% | +5% |
| L2 | +5% | +9% |
| L3 | +10% | +14% |
| L4 | +20% | +17% |
| L5 | **+30%** | **+20%** |

---

## 4. Big Ambitions Operational Rules (`15`)

- **Manual-before-automation:** Touch bottlenecks first (stockouts, queues, shift gaps), then unlock delegation.
- **`BizMan` weekly shift grid:** Configure opening hours + staff blocks; **mid-week hour/contract edits raise red warning flags until Monday reset**. Training unassigns the worker (idle post-training drains morale).
- **Min-stock reorder formula:** Trigger restock when `venueStock <= minStockThreshold`, sized to **3–7 days of sales**.
- **Lowest-capacity fixture bottleneck rule:** Hourly throughput is capped by the **lowest-capacity essential fixture** (check-in desks, registers, housekeeping stations) — adding beds cannot fix reception choke.
- **HQ (`BackOffice`) automation gate:** Requires Desk + Chair + PC workstation; **Purchasing Agent** / **HR Manager** must be **seated and on shift** for rules to fire.

---

## 5. MGT2 Architecture Teardown (`18`) & Baseline Ratios (`01`)

### 5.1 Patterns to Reuse (Waves L–M)
- **`buildRoomScript.GetBiggestRoomQuad`:** Largest inscribed rectangle anchors floating room UI badges cleanly inside L-shaped rooms without clipping walls.
- **`UpdatePathfindingNextFrame`:** Defer A* grid rescans to next frame so bulk room/furniture edits only rescan once.
- **`copyRoomScript`:** 1-click Clone/Move Room copying tiles, doors, windows, furniture with combined price & collision check.
- **`objectScript`:** Flat role flags + prefab anchors (`vWaypoint`, `vPointMale/Female`, `exitPoint*`, `inUse`) + **`isGhost` fallback** (`isGhostDrink`/`WC`/`Sink`/`Pause`) so agents degrade gracefully when real fixtures are missing; **`aufladungenMax`/`Akt`** consumable charge model for Wave M stock.
- **`autoInventarScript` constraints:** `SETTING_NurAnWall`, `SETTING_NichtAnWall_*`, `SETTING_NichtInEcke`, `CheckMapWindows`, `SETTING_Doppelt`; layered passes (wall → art → cabinet → plant → lamp → table → rug → heater → misc).
- **`characterScript` dual timers:** `timerUpdateBeduerfnisse` (needs) separate from `timerUpdateWork` (task progress); pooled `ePop_*` world deltas + `moneyPop` camera-facing floats.

### 5.2 MGT2 Community Baseline Ratios & Hotkeys
- **Ratios:** **1 coffee maker / 3 staff** · **1 water dispenser + 1 trash can / 10 staff** · **1 medical cabinet / 3 staff** · **2-tile corridor width** · **3×3 lounge ≈ 6 machines ≈ 10 people** · **3×5 bathroom ≈ 10 people** (3 stalls + 3 sinks + 3 dryers).
- **Dark-green = satisfied:** Over-provisioning beyond room cap does nothing.
- **Hotkeys:** `F1` Build Rooms · `F2` Buy Items · `F3` Staff · `F4` Management · `F5` Distribution/Pricing · `F6` Stats/Finance · `1/2/3` speed · `6` labels · `7` quality · `8` dirt · `0` hide walls.

---

## 6. URP Visual Guardrails (`05`)

- **Wall ducking (preferred):** Base-pivoted instanced walls scaled via **`full * Scale(1, y, 1)`** (Y → ~0.12 smoothstep), **1–2 tile radius** around focus — opaque, zero sorting/overdraw. If adding dither/cutout shaders, duplicate clip into **`DepthOnly` + `DepthNormals`** passes so SSAO never punches solid holes.
- **Lighting & GTAO:** Warm key `#FFE8C8` @ 1.15, elev 35–50°, cool gradient ambient; **GTAO** (intensity 0.4–0.6, radius 0.3–0.8 m interiors / 0.5 default, falloff 40, min radius 8 px); shadows **2048 px**, max dist **35**, soft Medium/High. Volume: ACES, Bloom 0.25–0.4 @ thresh 1.1 (emissives only), Vignette 0.22, Sat +8 / Contrast +5.
- **Batching & shaders:** **SRP Batcher ON**, **GPU Resident Drawer = Instanced Drawing**, **Static Batching OFF**, Material GPU Instancing OFF, **3-shader cap** (URP Lit, emissive accent, cutaway wall). Shared palette atlas: Point filter, compression OFF, mipmaps OFF. Camera: Perspective FOV **20–32°**, rot `(35°, 45°, 0)`.

---

## 7. UI / UX Definition of Done (`04`)

- **3-layer IA:** Overview (always, **≤7 HUD KPIs**, "3-second judgment", muted dark bg) · Detail (on demand) · Action (context-triggered). World ≥70% clear; dismiss always top-right.
- **Ergonomics:** **≥44×44 px** targets, **≥8 px** spacing; **hitbox priority:** `UI panel > tooltip > interactive entity > building shell > ground`. Hover = outline; `Tab` cycles entities; `Esc` always closes.
- **Readability:** 1 question per overlay + legend chip + green=good + **shape/icon redundancy** (never color alone). **3-depth tooltips** (hover → hover tooltip → click panel) with "why" causal breakdown + F1 link. **Grouped (`×N`) notification queue** bottom-left (routine/major); auto-pause banner critical only. Keys: `Space`, `1/2/3`, `B`/`S`/`P`, `T`/`Y`/`U`, `H`, `L`, `F`, `F1`, `Esc`, `Tab`. Accessibility: HUD scale slider, ≥4.5:1 contrast, ≥18 pt text.
- **12-item anti-pattern DoD (reject any PR failing these):**
  1. Modal popups for routine events · 2. Un-grouped notification floods · 3. Color-only state · 4. >3 nested menus · 5. Hover-only metrics with no click · 6. Forced unskippable tutorials · 7. Bright flashy permanent HUD · 8. Inconsistent icons · 9. Missing UI/HUD scale option · 10. Connect-the-dots minigames · 11. Click-through tooltips · 12. Dishonest/bad auto-features (full price, over-filled).
