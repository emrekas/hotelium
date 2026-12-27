# Economy, Difficulty, Competitors & Balance Reference

Consolidated concrete formulas, tables, thresholds, and tuning knobs for Hotelium simulation & balance.

---

## 1. Core Hospitality KPIs (STR/CoStar)

| KPI | Formula | Role |
|---|---|---|
| **Occ** | `roomsSold / roomsAvailable` | Capacity fill (healthy city: 65–80%; economy: 55–70%; <50% failing) |
| **ADR** | `roomRevenue / roomsSold` | Realized rate per sold room |
| **RevPAR** | `roomRevenue / roomsAvailable = Occ * ADR` | Primary pricing score |
| **TRevPAR** | `totalRevenue / roomsAvailable` | Rewards F&B/spa/event/ancillary spend |
| **GOPPAR** | `GOP / roomsAvailable` | Operating profit per room (`GOP = totalRev - deptExp - undistExp`) |
| **GOP margin** | `GOP / totalRevenue` | Cost efficiency (target 35–40%; industry 35–45%) |
| **GOP flow-through** | `deltaGOP / deltaRevenue` | Growth conversion (Europe FY25: 23.5%; <15% signals cost leak) |
| **RGI / MPI** | `yourRevPAR / compsetRevPAR * 100`; `yourOcc / compsetOcc` | Competitive share |

---

## 2. 2025–26 Benchmarks: P&L, Payroll & Distribution

| P&L Line | Default | Tier Range |
|---|---|---|
| Rooms revenue | 65–70% | 97%+ (limited-service) → 52% (resort) |
| F&B revenue | 20–30% | 0–3% (limited) → 30–40% (resort); avg 29–32% |
| F&B cost of sales | 40–50% of F&B | Food 30–40%, beverage 20–30% |
| Spa / wellness | 3–5% | Avg 3.4%, luxury 4.2%, resort 3.5% |
| Resort fees | 3.3% | Where charged |
| Payroll (% total rev) | 32% (CBRE: 32.4%) | Economy 22–28%, Mid 24–30%, Upper-Mid 28–34%, Upscale 32–38%, Upper-Upscale 36–42%, Luxury 40–48%, Resort 35–45% |
| Dept labor (% dept rev) | — | F&B ~45%, Rooms ~28%, Spa ~38%, A&G ~24% |
| GOP margin / EBITDA / ROI | 35–40% GOP | EBITDA 16–20%; annual ROI 6–12% |
| FF&E reserve / Mgmt fee | 3–5% / 3–3.5% | Recurring depreciation & underwriting sinks |

| Channel | Commission / All-In Cost | Flexible Cancel Rate | Notes |
|---|---|---|---|
| Booking.com | 10–25% (~15%; +3 pt Pref.) | 30–50% | Post-stay/netted |
| Expedia | 15–30% (18–22%; +4 pt Accel.) | 30–50% | Market contract |
| Agoda | 15–20% | 30–50% | — |
| GDS / Agent | 10% + $10 fee | — | Corporate |
| Direct metasearch / paid search | ~18% (11% CPA) / ~14% (7% CPA) | 15–25% | Only cheaper if CPA < ~13% |
| Direct organic / repeat | ~7% (5–12% band) | 15–25% | Engine $5 + card 3% |
| Walk-in | 0% | — | Capped by local demand |

- Schedule-to-demand labor tuning recovers **6–12%** of payroll.
- Mix shift +10 pts OTA→Direct on $200 ADR / 100 rooms ≈ **+$73k/yr** owned vs **+$15k/yr** metasearch.
- Market anchors: US FY25 Occ 62.3% / ADR $160.54 / RevPAR $100.02; NYC 84.1% / $333.71 / $280.71; Paris 82% / €239 / €195.

---

## 3. Demand, Elasticity & Rate Restrictions

### 3.1 Nightly Demand Formula (§9.1)
```text
demand = baseDemand(segment, location, season)
       * weekdayFactor(day)
       * eventShock(day)                                // +15–30%, decaying
       * (1 + elasticity * (price / benchmarkADR - 1))  // clamped >= 0
       * reputationFactor
       * compsetPressure                                // small cross effect ~+0.05
roomsSold = min(demand, roomsAvailable)
RevPAR = roomsSold * ADR / roomsAvailable
```

| Location Archetype | Weekday Occ Mult | Weekend Occ Mult | ADR Mult | Elasticity |
|---|---|---|---|---|
| Business / City | 1.15–1.30 | 0.70–0.85 | +10–20% event / −10% | wd −0.3, we −1.0 |
| Resort / Leisure | 0.80–0.90 | 1.25–1.40 | +25–40% weekend | high −0.1, off −1.5 |
| Airport / Stopover | ~1.0 | 1.05 | flat | −0.8 |
| Mixed / Urban | 1.10 | 1.15 | +15% | −0.6 |

- General bands: business/high season `−0.2..−0.4`; transient/leisure `−0.5..−1.5`; low season `−1.2..−2.5`. Dynamic pricing ≈ **+6% revenue** vs fixed rate.
- Seasonality: 3 bands (high/shoulder/low), Occ ±20–30 pp, ADR ±15–30%.
- **Demand laws:** `DemandGrowsFastThenFlattens` + `ScarcityPeaksInTheShortageAndEasesAfterwards`.

### 3.2 Dynamic Rate Restrictions & Upsells (Apaleo)
- Per-date rate windows: `from`/`to`, `minLengthOfStay` (2–3n over peak), `maxLengthOfStay`, `closed`, `closedOnArrival` (CTA), `closedOnDeparture` (CTD), city tax, market segment.
- **Rate plans:** derived % offsets off BAR (e.g., non-ref −10%, breakfast +supplement); keep parity (direct cheapest).
- **Upsell services:** `Included` (bundled) vs `Additional` (line item) priced `Room` or `Person`, availability `Arrival | Departure | Daily` + quota `quantity` + `daysOfWeek[]` (early check-in, late check-out, cleaning, catering, AV).

---

## 4. Debt Service & Financing

| Program | LTV / LTC | DSCR Floor | Rate | Term |
|---|---|---|---|---|
| Bank / Conventional | 50–65% | **1.25–1.50x** | 6.8–8.5% | 5–10 yr |
| CMBS | 55–65% | 1.25–1.50x | 6.8–7.3% fixed | 5–10 yr |
| SBA 7(a) / 504 | ≤90% / 80–85% | 1.15–1.25x / 1.15x | ≤10% / 6.97% | 25 yr |
| Bridge / Construction | 60–75% / 55–70% LTC | I/O / 1.40x stab. | 8–10% | 12–36 mo |
| Mezz / Pref Equity | 80–85% | — | 11.5–14.5% | 3–5 yr |

- **DSCR covenant:** `trailing12MoNOI / annualDebtService` (deduct 4% FF&E + 3–3.5% mgmt fee first). Breach (<1.2x–1.25x) triggers forced refi/sale penalty, not instant death.
- **Game caps:** 55–75% LTC leverage (late-game sink variant: 40% valuation cap); max 2 concurrent loans; **+10% interest rate per extra borrow within 90 days**; late tax fee **10%** (partial payments OK).
- **Anti-snowball pacing:** 2nd property ≈ 4–8 min income; non-linear wage/upkeep scaling `1.0x -> 1.3x -> 1.6x -> 2.0x -> 2.5x`; repeat purchase cost +7–15%; logarithmic cash curve; check balance-to-next-purchase at 5/15/30/60 min.

---

## 5. Difficulty & `challenge.json` Presets

| Knob | Relaxed | Normal | Hard | Tycoon |
|---|---|---|---|---|
| `startingCash` | 150,000 | 100,000 | 60,000 | 40,000 |
| `taxRate` | 0.10 | 0.15 | 0.20 | 0.25 |
| `staffSalaryMultiplier` | 0.85 | 1.00 | 1.15 | 1.30 |
| `costOfGoodsMultiplier` | 0.90 | 1.00 | 1.10 | 1.25 |
| `loanInterestRate` | 0.04 | 0.06 | 0.09 | 0.12 |
| `rivalAggression` | none | passive (archetypes) | all fight | all fight + attacks |
| `debuffsEnabled` | false | false | true | true |
| `startingDebt` | 0 | 0 | 10,000 | 25,000 |

- Per-axis sliders (`0–3`): `economyAxis`, `guestNeedsAxis`, `rivalAxis`, `crisisAxis`.
- **Insolvency ladder:** cash < 0 → **1%/day interest** immediately → **14 consecutive days in the red** triggers auto-pause warning + **15-day countdown** (recovery: emergency loan, sell assets, fire staff, cut services) → expired = bankruptcy + post-mortem report.
- **Crisis damping (RimWorld rule):** for **7 in-game days** after a major crisis, suppress minor mood/experience penalties to prevent unrecoverable cascades. Auto-pause on every crisis onset.
- **Upkeep & saturation:** property rent escalates +5% per 30 days; same-theme saturation **3× within 5** in one district → **−50% demand** + 0 referrals (MGT2 rule).
- **Staff quit countdown:** stacked morale hits → visible **90-day resignation countdown**.

---

## 6. AI Competitors & Price Wars

### 6.1 Multiplicative Market-Share Formula
```text
Demand_firm = IndustryDemand
            * (priceWeight_firm / sum(priceWeight))
            * (marketingWeight_firm / sum(marketingWeight))
            * (qualityWeight_firm / sum(qualityWeight))
```
- **Defaults:** `PriceElasticity = -2.2m` (calibration range `-0.85..-6.0`), `MarketingElasticity = 0.3m` (`0.05..1.5`), `QualityElasticity = 0.3m`, **`LoyalDemandReserve = 0.4m`** (40% of demand immune to undercutting, split by loyalty score).
- **Empirical anchor:** Undercutting lifts occupancy but *hurts* RevPAR; price reaction grows from 1.5% early to 3.5%+ near arrival.

### 6.2 Three Rival Archetypes
| Archetype | Goal Function | Signature Behavior |
|---|---|---|
| `BudgetUndercutter` | Maximize market share | Cuts below comp set; burns margin (floor = wholesale/unit cost) |
| `BoutiqueQuality` | Maximize RevPAR & rate premium | Amenity/star differentiation; avoids price wars |
| `CorporateChain` | Maximize portfolio scale | Multi-property, mergers, buyouts, exclusives |

### 6.3 Big Ambitions Rival Attack Ladder
- Fires only when **both** triggers met: `N` player venues in district AND weekly income ≥ `X%` of rival's (10–40 min react window → auto-pause).
- **Price-war rungs (bounded, floor = rival cost):** Low **−45% / 5d**, Medium **−55% / 6d**, High **−65% / 8d**.
- Other rungs: Rent Refusal, Market Manipulation (competing opening), Staff Poaching (`offer >= 1.15 * wage` & `burnout > 0.4`). Counterplays: match/undercut selectively, counter-marketing, poach back, weaken valuation & buy out.
- **Anti-rubber-banding transparency rule:** Same economics/rules/info for AI and player; difficulty scales **aggression only**, never hidden bonuses or secret catch-up. Surface all `RivalDifficultySettings` and log every action with target + magnitude.

---

## 7. Late-Game Sinks, Macro Cycles & Inspections

### 7.1 5-Phase Macro Cycle (Capital Dominion pattern)
- **Timing:** `WeeksInPhase >= 20` before rolling **1/40 weekly chance** to transition; hidden `LaggedDemandIndex` moves **5%/week** toward target (effects lag ~1 quarter).
- **Target multipliers & distribution:**

| Phase | Target Mult | Approx Share | Transition Note |
|---|---|---|---|
| `Boom` | **1.30** | ~10% | Always down (25% panic → `Recession`) |
| `Prosperity` | **1.15** | ~25% | Steps ±1 |
| `Normal` | **1.00** | ~30% | Baseline |
| `Recession` | **0.70** | ~25% | 60% recover up |
| `Depression` | **0.40** | ~10% | Always up |

### 7.2 Compliance Inspections & Fees
- **Alabama cadence:** score **≥ 85** → annual (**365d**); **< 85** → re-inspect every **90d** + legal notice.
- **Florida risk frequency:** `Clamp(1 + (unresolved>=3 ? 2 : 0) + (rep<50 ? 1 : 0), 1, 4)` unannounced visits/year.
- **Iowa daily fine:** `sum(severity * dailyRate)` accruing per day open.
- **MN fire-code upgrade cost:** `435 + rooms * (rooms >= 100 ? 8 : 7)` (capped ~$7k real-world scale).
- Failed inspection hits **demand (lost trade)** harder than direct fine.

### 7.3 Late-Game Sinks, Wage Inflation & Burnout
- **Wage inflation:** `BaseWage(role) * (1 + 0.04 * year) * PhaseWageMultiplier` (**+4%/yr**).
- **Burnout loop:** `workload += 0.1 * vacancyPressure`; `burnout += 0.05 * workload - 0.03 * (wage / marketIndex)`; `burnout > 0.8` → quits regardless of pay (overload beats pay; wage-burnout ρ=.422). Poachable at `offer >= 1.15 * wage && burnout > 0.4`.
- **Quadratic star upkeep:** `stars * stars * 100m`.
- **Renovation quote:** `sum(wear.repairCost) * (1 + 0.1m * ageYears)`.
- **Debt/bankruptcy alt rule:** 3 weeks in red (Hotel Director strict preset); borrowing cap 40% valuation.

---

## 8. Guest Tier Gates, Inspectors & Reviews

### 8.1 Hotel Architect 6 Guest-Tier Gates
| Guest Type | Rating Gate | Required Facility | Min Size / Value / Demands |
|---|---|---|---|
| Backpacker | any | none | cheap bed, minimal |
| Sporty | **2★** | gym | basic |
| Sunbather | **3★** | tanning / sunbathing | 12+ size, $12.5k+ value, window |
| Business | **3★** | Conference Room | 12+ size, ironing board, minibar (no window needed) |
| Brat | **4★** | bar | 15+ size, $21.5k+ value, premium bed/wardrobe |
| Upper Crust | **5★** | spa | 30+ size, $50k+ value, luxury bedroom/bath |

### 8.2 Inspectors, Grounded Reviews & Service Recovery
- **7-phase inspector checklist** (hidden persona in normal guest sim; every item linked to `StayEventId`):
  1. `ReservationCall` (pre-arrival) · 2. `ArrivalCheckIn` · 3. `RoomQuality` · 4. `TrapRequests` · 5. `Dining` · 6. `HousekeepingTurn` · 7. `DepartureAndBill`.
- **Event-log salience grammar (no-hallucination rule):** `StayEvent(Id, GuestId, Kind, Salience -5..+5, Payload, AtStayTime)` → select top-K salient → realize via voice templates. Drop clause if slot missing; **decouple numeric score from prose**; validate LLM add-ons against allowed `StayEventId` set (`IReviewValidator`).
- **Incident cascade & recovery thresholds:** dependency graph (PowerOutage → Elevators/HotWater/Locks/KeyEncoders); resolve within **30 game-minutes** (beats 2h). **Service-recovery paradox** triggers at **~80% room-rate compensation** (<42% insufficient, >116% overcompensation).
