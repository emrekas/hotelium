# Tycoon Depth Overhaul — Day Pacing, R&D Tree, Multi-Floor F1–F5 & World Map

**Status:** Active design spec & brainstorm reference (Tycoon Depth Overhaul wave).
**Cross-refs:** [03-game-design-document.md](../00-project-management/03-game-design-document.md) · [00-active-roadmap.md](./00-active-roadmap.md) · [02-economy-balance-reference.md](./02-economy-balance-reference.md) · [03-wave-lm-tech-ux-reference.md](./03-wave-lm-tech-ux-reference.md).

---

## 1. Day-by-Day Tycoon Time Model

### Why Day-by-Day Beats Minute-Watching
Traditional real-time hotel sims (120 s/day) force players into passive waiting between check-out (11:00), turnover, and check-in (15:00). Tycoon players make decisions at **daily and weekly horizons** (pricing, R&D completion, staffing, CapEx, executive contracts, night-audit P&L). Compressing a game day into seconds turns every minute of real play into meaningful progression while keeping the deterministic simulation engine intact.

### Speed Presets & Controls
| Preset | Wall-Clock Duration / Day | Hotkey | Intended Use |
|---|---|---|---|
| `Paused` | Frozen (`0×`) | `Space` | Floorplate zoning, elevator planning, R&D & contract decisions |
| `Normal1x` | `6.0 s / day` | `1` | Active play, watching cashflow ticks, guest turnover & decisions |
| `Fast2x` | `3.0 s / day` | `2` | Waiting out R&D nodes, branch ramp-up, seasonal pushes |
| `VeryFast4x` | `1.5 s / day` | `3` | Endgame empire dividend accumulation & multi-month audits |
| Manual Step | `+1 Day` instant step | `N` / HUD button | Turn-based precision during tight cashflow or construction sprints |

### Calendar HUD & Calm Daylight Lighting
- **Calendar readout:** `Day N · Weekday · Month D` (e.g., `Day 14 · Sun · Jan 14`) anchors weekly business/tourist swings, R&D ETAs, payroll cycles, and decision expiry.
- **Anti-strobe lighting policy:** At `1.5–6.0 s / day`, cycling sun angle, color temperature, and emissive windows every tick creates exhausting flicker. Lighting holds a **calm, readable daylight state** (subtle warmth/mood shifts reserved for season/weather changes and pause inspection), preserving diorama legibility at every speed.

### Preserving Deterministic 1-Minute MinHeap Scheduling
- Day-by-day pacing is a **clock-rate & presentation shift**, not a coarse daily approximation.
- The headless core still executes the **1-minute deterministic MinHeap event queue** (arrivals, check-outs, cleaning/repair jobs, fatigue/morale ticks, weather rolls, Night Audit at `00:00`).
- Fast speeds and `+1 Day` simply drain the exact same scheduled minute events and PCG32 streams in order, guaranteeing save/load hash parity regardless of whether a day elapsed at `1×`, `4×`, or via manual step.

---

## 2. Research & Development Tree (Hard-Gated Progression)

Progression is **hard-gated** by an 18-node R&D tree organized into **5 specialized tracks**. Floors, elevators, hotel concepts, Restaurant/Spa rooms, automation systems, and international country licenses remain locked until their corresponding research node completes.

### Progression Rules
- **Single active project** advancing **1 research day per Night Audit** after upfront CapEx payment.
- **Quality accelerator:** Maintaining **≥ 3.5 stars** grants **+1 bonus research day every 4 days** (rewards hospitality excellence with faster tech tempo without trivializing early gates).
- **Hard-gating contract:** Locked build tools, floor buttons, concept switches, and world-map countries remain visible with their required node ID and ETA/cost tooltip so players always see *what* to aim for next.

### Track 1 — Architecture & Verticality (4 nodes)
| Node ID | Cost | Duration | Prerequisite | Unlock / Effect |
|---|---:|---:|---|---|
| `arch_floor_2` | €12,000 | 5d | — | Unlocks **Floor 2 (`F2`)** construction & **`RoomCategory.Elevator`** shaft |
| `arch_floor_3` | €28,000 | 8d | `arch_floor_2` | Unlocks **Floor 3 (`F3`)** construction |
| `arch_floor_4_5` | €65,000 | 12d | `arch_floor_3` | Unlocks **Floors 4 & 5 (`F4–F5`)** high-rise construction |
| `arch_modular_grid` | €15,000 | 6d | — | Reduces room/floor construction CapEx & speeds build planning efficiency |

### Track 2 — Hotel Concepts & Types (5 nodes)
| Node ID | Cost | Duration | Prerequisite | Unlock / Effect |
|---|---:|---:|---|---|
| `concept_boutique` | €10,000 | 5d | — | Unlocks **Boutique Art** hotel concept |
| `concept_capsule` | €14,000 | 6d | — | Unlocks **Urban Capsule** high-density concept |
| `concept_business` | €18,000 | 7d | `concept_boutique` | Unlocks **Business Hub** corporate concept |
| `concept_resort` | €35,000 | 10d | `concept_boutique` | Unlocks **Wellness Resort** leisure concept |
| `concept_flagship` | €75,000 | 14d | `concept_resort` & `arch_floor_3` | Unlocks **Grand Flagship** prestige concept |

### Track 3 — Amenities & Guest Experience (3 nodes)
| Node ID | Cost | Duration | Prerequisite | Unlock / Effect |
|---|---:|---:|---|---|
| `amenity_restaurant` | €9,000 | 4d | — | Unlocks **`Restaurant`** room category & F&B ancillary revenue |
| `amenity_spa` | €22,000 | 7d | `amenity_restaurant` | Unlocks **`Spa`** room category & high-margin wellness revenue |
| `amenity_vip_concierge` | €25,000 | 8d | `concept_boutique` | Unlocks VIP concierge service tier, boosting luxury satisfaction & ADR tolerance |

### Track 4 — Operations & Automation (3 nodes)
| Node ID | Cost | Duration | Prerequisite | Unlock / Effect |
|---|---:|---:|---|---|
| `ops_keyless` | €11,000 | 5d | — | Unlocks keyless mobile check-in, relieving Reception queue bottlenecks |
| `ops_green_hotel` | €16,000 | 6d | — | Unlocks green energy/water standards, cutting recurring utility OpEx & boosting eco appeal |
| `ops_yield_ai` | €20,000 | 7d | `ops_keyless` | Unlocks automated dynamic yield-pricing assistance |

### Track 5 — Global Expansion Licenses (3 nodes)
| Node ID | Cost | Duration | Prerequisite | Unlock / Effect |
|---|---:|---:|---|---|
| `global_eu_license` | €25,000 | 7d | `concept_boutique` | Unlocks European expansion tier (`FR`, `IT`, `UK`) |
| `global_americas_alps` | €55,000 | 10d | `global_eu_license` & `arch_floor_2` | Unlocks Alpine & North American expansion tier (`CH`, `US`) |
| `global_asia_gulf` | €110,000 | 14d | `global_americas_alps` & `concept_resort` | Unlocks Asia-Pacific & Gulf flagship tier (`JP`, `AE`) |

### Suggested R&D Dependency Spine
```mermaid
flowchart LR
    B[concept_boutique] --> BUS[concept_business]
    B --> RES[concept_resort]
    B --> VIP[amenity_vip_concierge]
    B --> EU[global_eu_license]
    F2[arch_floor_2] --> F3[arch_floor_3] --> F45[arch_floor_4_5]
    F2 --> AA[global_americas_alps]
    EU --> AA
    RES --> AG[global_asia_gulf]
    AA --> AG
    RES --> FLAG[concept_flagship]
    F3 --> FLAG
    REST[amenity_restaurant] --> SPA[amenity_spa]
    KL[ops_keyless] --> YAI[ops_yield_ai]
```

---

## 3. Multi-Floor Vertical Building (Floors 1–5)

### Structural & Visual Architecture
- **Floor height:** `FloorHeight = 3.2 m` per story, forming a crisp isometric cutaway stack (`F1` ground lobby through `F5` high-rise).
- **Floor switcher HUD:** Compact vertical stack control `▲ / F1..F5 / ▼` plus **`[+ FN]`** purchase trigger for the next unlocked story. Inactive upper floors peel away or dim cleanly so active zoning and agent movement remain unobstructed.
- **Elevator shafts (`RoomCategory.Elevator`):** Vertical circulation core unlocked with `arch_floor_2`. When a player constructs a new floor (`F2`–`F5`), **existing elevator shafts auto-extend upward onto the new floor for free** to guarantee shaft continuity without tedious manual alignment.

### 3D Floor-Aware BFS Connectivity
Connectivity expands from 2D grid checks to a **3D floor-aware BFS**:
`Entrance (F1) -> Reception (F1) -> Corridor (F1) / Elevator Shaft (F1↔FN) -> Corridor (FN) -> Room Doors (FN)`.
- Rooms on `F2–F5` without a path to an active elevator shaft linked back to `F1` Reception are flagged **unreachable** and excluded from bookable inventory until connected.
- Staff routing reuses the same vertical links so Housekeepers and Maintenance Techs travel seamlessly between floors.

### Escalating Floor CapEx
| Floor | Required R&D | Construction CapEx | Strategic Role |
|---|---|---:|---|
| `F1` (Ground) | Unlocked Day 1 | Included | Entrance, Reception, early guest rooms, Housekeeping, Staff Room, initial Restaurant |
| `F2` | `arch_floor_2` | €18,000 | First vertical expansion; quiet standard/deluxe wing or Spa floor |
| `F3` | `arch_floor_3` | €32,000 | High-margin Suites & Business floors; required for `concept_flagship` |
| `F4` | `arch_floor_4_5` | €50,000 | Scale capacity for high-ADR metros (`UK`, `US`, `JP`, `AE`) |
| `F5` | `arch_floor_4_5` | €75,000 | Crown-jewel penthouse/flagship tier; maximizes RevPAR per footprint |

### Upper-Floor Expansion Strategy
- **Keep `F1` operational & social:** Anchor Reception, Entrance, Restaurant, and high-traffic back-of-house on `F1` to minimize guest check-in friction.
- **Stack rooms around the core:** Place elevator shafts centrally to minimize worst-case corridor distance on every floor above `F1`.
- **Gate vertical CapEx behind occupancy:** Adding `F2+` too early spikes fixed utility/tax/wear overhead; expand vertically when sustained occupancy exceeds ~75–85% or when targeting higher-tier concepts/flagships.

---

## 4. World Map & Global Hotel Empire

### 8 Iconic Countries & Regional Profiles
Once global licenses are researched, players grow beyond their Munich starter into an 8-country portfolio. Each country applies distinct **demand, ADR, wage, and CapEx multipliers**, a signature **regional challenge**, and **3 country-specific AI rival hotel chains**.

| Code | Hub City | License Gate | Demand | ADR | Wage | CapEx | Regional Challenge | 3 AI Rival Chains (Archetype) |
|---|---|---|---:|---:|---:|---:|---|---|
| `DE` | **Munich** *(starter)* | Unlocked Day 1 | 1.00× | 1.00× | 1.00× | 1.00× | Balanced baseline; sharp trade-fair / Oktoberfest demand spikes | Bavarian Heritage Inn · Isar Business Suites · Alpside Budget Stay |
| `FR` | **Paris** | `global_eu_license` | 1.15× | 1.25× | 1.15× | 1.20× | High aesthetics & service expectations; strict boutique charm bar | Maison Lumière · Seine Grand Hôtel · Rive Gauche Pod |
| `IT` | **Amalfi Coast** | `global_eu_license` | 1.10× | 1.30× | 0.90× | 1.15× | Strong seasonal summer-vs-winter swings; coastal maintenance wear | Villa Soleado · Costiera Palace · Positano Retreat |
| `UK` | **London** | `global_eu_license` | 1.20× | 1.35× | 1.25× | 1.30× | High fixed real-estate & wage burn; weekday corporate dependency | Thames Crown · Mayfair Executive · Soho Compact |
| `CH` | **Zermatt Alps** | `global_americas_alps` | 1.05× | 1.55× | 1.45× | 1.40× | Extreme alpine labor cost & winter peak concentration; luxury-biased guests | Matterhorn Peak Lodge · Glacier Wellness Spa · Edelweiss Chalet |
| `US` | **New York** | `global_americas_alps` | 1.30× | 1.45× | 1.30× | 1.45× | Intense rival price wars; relentless high-volume turnover pressure | Midtown Skyline · Hudson Boutique · Empire Metro Pods |
| `JP` | **Tokyo** | `global_asia_gulf` | 1.25× | 1.20× | 1.10× | 1.35× | Zero-tolerance cleanliness & efficiency bar; compact footprint rewards vertical/capsule play | Ginza Imperial · Shibuya Capsule Lab · Edo Garden Ryokan |
| `AE` | **Dubai** | `global_asia_gulf` | 1.20× | 1.60× | 1.05× | 1.65× | Massive upfront CapEx & flagship expectation; heat/cooling utility load | Marina Mirage · Crescent Tower · Desert Oasis Resort |

*(Multiplier figures are design baselines; live authoritative values stay synchronized with config/simulation data.)*

### 6 Hotel Concepts (Specialization System)
Players assign a concept to each property (subject to R&D unlock), shaping ADR, occupancy, guest segment mix, CapEx, and satisfaction weighting:

| Concept | Required R&D | Strategic Identity |
|---|---|---|
| **Standard City** | Unlocked Day 1 | Balanced starter profile; forgiving mix across Business/Tourist/Budget |
| **Boutique Art** | `concept_boutique` | Higher ADR ceiling & aesthetic appeal; pairs with Paris/Amalfi & VIP concierge |
| **Urban Capsule** | `concept_capsule` | High room density & low per-stay rate; shines in Tokyo/London/NYC land crunch |
| **Business Hub** | `concept_business` | Strong Mon–Thu corporate demand & stable low-elasticity rates |
| **Wellness Resort** | `concept_resort` | High satisfaction & Spa/Restaurant synergy; ideal for Amalfi & Zermatt |
| **Grand Flagship** | `concept_flagship` | Prestige endgame icon; max ADR & dividend multiplier, requires `F3+` scale |

### Multi-Branch Operations & Lossless 3D Switching
- **Passive background branch P&L:** Inactive properties continue accruing simulated daily revenue, OpEx, and net **dividend transfers** into the central empire treasury without demanding constant micro.
- **Branch level upgrades (`Lv 1 → Lv 5`):** Capital upgrades scale room efficiency, brand prestige, marketing pull, and dividend yield for owned branches on the World Map.
- **Lossless active 3D property switching:** Clicking any owned country swaps the active live 3D hotel scene while **persisting the outgoing property's exact grid, rooms, floors, staff, and queues** with zero data loss or reset.

---

## 5. Active Player Agency & Depth Brainstorm ("Never Just Stare at the Screen")

### Shipped in This Wave
1. **Executive Decision Cards (12 handcrafted dilemmas/opportunities, spawning from Day 2 onward):**
   Periodic meaningful choices that trade cash, reputation, staff morale, or capacity for strategic upside — turning waiting days into engaging executive calls:
   - **Corporate Group Contract** — guaranteed multi-day block revenue vs reduced retail availability & service load.
   - **Travel Influencer Visit** — hosted suite comp for potential viral reputation/demand boost vs risk if cleanliness slips.
   - **Luxury Linen Clearance** — discounted bulk linen upgrade boosting room quality vs upfront cash hit.
   - **Hospitality Academy Workshop** — staff training fee for permanent skill/efficiency gains vs temporary downtime.
   - **District Festival Sponsorship** — marketing outlay driving citywide event demand surge and local goodwill.
   - **Municipal R&D Grant** — co-funded boost accelerating the active research track in exchange for compliance/eco targets.
   - **VIP Diplomatic Delegation** — high-ADR prestige booking with strict security/quality expectations.
   - **Eco-Tourism Audit Grant** — cash rebate and reputation bonus contingent on green standards or sustainability outlay.
   - **OTA Featured Placement** — short-term visibility burst boosting occupancy at the cost of commission margin.
   - **Culinary Pop-Up Night** — temporary Restaurant activation boosting ancillary F&B spend and local buzz.
   - **Executive Headhunter Deal** — paid shortcut to recruit a top-skill specialist without waiting for refresh cycles.
   - **Bulk Renovation Rebate** — limited-window discount encouraging proactive maintenance/refresh before faults cascade.
2. **Restaurant & Spa Ancillary Revenue:** Unlockable via `amenity_restaurant` and `amenity_spa`; converts in-house guests into non-room F&B and wellness spend, lifting RevPAR-adjacent total revenue per occupied room (TRevPAR).
3. **Hotel Concept Specializations:** Choosing and upgrading concepts gives each property a distinct economic shape rather than reskinning identical boxes.

### Future Roadmap Brainstorm (Waves N–P)
- **Dynamic Hotel Awards & Star Ceremonies:** Annual regional/global galas awarding trophies (Best Boutique, Green Leader, Fastest Turnaround) with prestige multipliers and press buzz.
- **Franchise Licensing & Regional Managers:** License mature brand concepts to AI operators for recurring royalty streams; appoint regional directors to auto-tune pricing and CapEx thresholds across branches.
- **Rival Buyouts / Hostile Takeovers:** Track rival occupancy/valuation under market downturns; acquire distressed country competitors to absorb their share or rebrand their floorplates.
- **Rooftop Bars & Penthouse Suites:** Crown-floor `F5` specialty zones maximizing late-night ancillary revenue and ultra-luxury ADR.
- **Custom Brand Identity & Loyalty Program:** Player-named hotel chain, emblem/palette trade dress, and tiered guest points driving repeat direct bookings (cutting OTA commissions).
- **Stock Market / IPO Endgame:** Go public once portfolio valuation clears milestone thresholds; manage quarterly analyst guidance, dividend policy, and share-price volatility.
- **Seasonal City Mega-Events:** Multi-week flagship calendars (Olympics, Expo, World Summit, Film Festival) triggering coordinated multi-floor prep, dynamic surge pricing, and cross-branch capacity surges.
