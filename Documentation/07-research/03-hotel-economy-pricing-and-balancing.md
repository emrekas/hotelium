# Hotel Economy, Pricing & Tycoon Balancing — Research Notes

> Research brief: real-world hotel economics (occupancy, ADR, RevPAR, GOPPAR, TRevPAR, elasticity,
> seasonality, distribution costs, F&B/spa share, payroll, debt service) mapped to early/mid/late
> tycoon pacing and anti-snowball balancing for **Hotelium**.
>
> Sources are live web research (STR/CoStar, CBRE, HotStats, academic RM literature, hospitality
> finance, game-economy design). Retrieved: December 2026. All figures are cited inline; URLs in
> [Sources](#sources) at the end.

---

## 1. Core KPI formulas (STR/CoStar canonical)

| KPI | Formula | What it measures |
| --- | --- | --- |
| **Occupancy (Occ)** | Rooms sold ÷ rooms available | Capacity utilization |
| **ADR** | Room revenue ÷ rooms sold | Price realized per sold room |
| **RevPAR** | Room revenue ÷ rooms available = Occ × ADR | Room sales performance |
| **TRevPAR** | Total revenue (rooms + F&B + other) ÷ rooms available | All revenue per room |
| **GOPPAR** | Gross operating profit ÷ rooms available | Operating profit per room |
| **GOP margin** | GOP ÷ total revenue | Cost efficiency |
| **RGI / RevPAR Index** | Your RevPAR ÷ compset RevPAR × 100 | Share vs competitors |
| **MPI** | Your occupancy ÷ compset occupancy | Occupancy share |
| **GOP flow-through** | ΔGOP ÷ ΔRevenue (on revenue change) | How much revenue growth converts to profit |

GOP = total revenue − (total departmental expenses + undistributed expenses).
Undistributed = A&G, sales & marketing, utilities, P&O maintenance, IT.

**Game translation:** Occupancy is the fill-rate lever; ADR is the pricing lever; RevPAR is the
player-facing "did I price right?" score; TRevPAR/GOPPAR reward ancillary (F&B/spa/parking)
investment; GOP margin rewards cost/schedule management.

Sources: [2](#sources) [3](#sources) [4](#sources)

---

## 2. Benchmark tables (2025–2026 real-world)

### 2.1 Market-level Occ / ADR / RevPAR

| Market / segment | Occ | ADR | RevPAR | Period |
| --- | --- | --- | --- | --- |
| US all hotels (CoStar) | 62.3% | $160.54 | $100.02 | FY2025 |
| US all hotels (CoStar) | 69.7% | $171.74 | $119.77 | Jul 2026 |
| New York City | 84.1% | $333.71 | $280.71 | FY2025 |
| San Francisco | n/a | $225.82 | $155.84 | FY2025 |
| Las Vegas | n/a | $199.79 | $149.13 | FY2025 |
| France all hotels | 66.2% | €126.9 | €84.0 | FY2025 |
| Paris | 82% | €239 | €195 | FY2025 |
| Choice Hotels system (economy/mid) | 55.6% | $95.05 | $52.85 | FY2025 |
| Apple Hospitality REIT (comp set) | 74.1% | $159.09 | $117.95 | FY2025 |
| Host Hotels & Resorts (comp set) | 70.0% | $327.54 | $229.24 | FY2025 |
| Hilton systemwide | 75.8% | — | $124.70 | Q3 2026 |
| Marriott US&Canada comparable | 74.0% | — | $150.10 | Q2 2026 |

**Takeaway for Hotelium:** a "healthy" city hotel runs ~65–80% occupancy and ~$150–300 ADR;
economy/limited-service runs ~55–70% occupancy and lower ADR. RevPAR ≈ $50–300 depending on tier.
A hotel that is *always* at 100% occupancy in-game is over-full; a hotel below ~50% is failing.

### 2.2 Profitability benchmarks

| Metric | Value | Source |
| --- | --- | --- |
| GOPPAR (Europe, 2,000+ hotels) | €69.3 (+2.1% YoY) | Cushman & Wakefield / HotStats FY2025 |
| GOP margin (Europe) | 35.7% (HotStats Jan–Nov 2025: 37.0%) | C&W / HotStats |
| GOP flow-through (Europe) | 23.5% | C&W FY2025 |
| GOP margin (Italy, R12) | 42.8% | HotStats |
| US GOPPAR growth | +7.8% vs TRevPAR +5.2% (Jan–Jul 2026) | HotStats |
| GOP margin (industry range) | 35–45% of total revenue | BusinessDojo |
| EBITDA margin (well-managed) | 16–20% | BusinessDojo |
| ROI (annual) | 6–12% | BusinessDojo |

**Takeaway:** target GOP margins ~30–45% in-game; ~20–25% GOP *flow-through* on incremental
revenue is the realistic conversion of extra demand into profit. Flow-through below ~15% means
costs are eating growth — a good "inefficient hotel" signal for management-skill gameplay.

### 2.3 Revenue mix (rooms vs F&B vs other)

| Hotel type | Rooms revenue % | F&B revenue % |
| --- | --- | --- |
| Limited-service / extended-stay | 97%+ | 0–3% |
| Full-service (city/convention) | 60–70% | 25–35% |
| Resort | ~52% | 30–40% |
| Full-service industry average | ~68% | ~29–32% |
| All-industry average (STR) | ~68% rooms / 32% other | — |

Ancillary revenue (non-room) claims: 10–30% of total revenue (Lighthouse), 20–30% (Stayntouch),
80/20 rule of thumb; CBRE: spa = **3.4% of total revenue** average (4.2% luxury, 3.5% resort);
resort fees = 3.3% of revenue at hotels charging them. Wellness-heavy hotels: ancillary = 56%
of TRevPAR (HotStats/RLA).

**Takeaway for Hotelium:** rooms should dominate (60–70% of revenue) for most player hotels;
F&B 15–30% once restaurants are built; spa a small but high-margin adder (~3–5%); parking/events
miscellaneous. Full-service hotels unlock ~30% non-room revenue — a mid-game progression reward.

### 2.4 Payroll / labor benchmarks

| Segment | Labor % of total revenue |
| --- | --- |
| Economy | 22–28% |
| Midscale (limited service) | 24–30% |
| Upper midscale | 28–34% |
| Upscale (full service) | 32–38% |
| Upper upscale | 36–42% |
| Luxury | 40–48% |
| Resort (all-inclusive) | 35–45% |
| **CBRE US all-hotels benchmark** | **32.4%** (2024: 34.4%; long-run avg ~31%) |

Departmental labor as % of department revenue (midpoints): F&B ~45%, Rooms ~28%, Spa/other ~38%,
A&G/overhead ~24%. Labor is the **largest controllable cost** (>50% of operating costs).
Demand-matched scheduling recovers 6–12% of it.

**Takeaway:** payroll ≈ 30–35% of revenue is the realistic in-game default; full-service/luxury
hotels higher. Schedule-to-demand mechanics are a meaningful profit lever, not a rounding error.

---

## 3. Price elasticity of hotel demand

Empirical estimates (log-log regressions, daily data):

- **Prague (103 hotels, 2011–2018):** own-price elasticity fell from −0.485 (2011) to −0.02
  (2018) — demand became increasingly *inelastic*. Weekday elasticity was consistently more
  elastic (−0.08 to −0.48) than weekend; low season elastic (−0.3 to −1.05), high season near
  inelastic. [Source](https://doi.org/10.3390/su12229452)
- **US panel (2,500+ hotels, 2018–2021):** lodging demand "relatively inelastic"; ADR +1% →
  demand −0.069% to −0.165% (cross-price vs submarket ADR ≈ +0.05%).
  [Source](https://journals.sagepub.com/doi/full/10.1177/19389655231184475),
  [PMC](https://pmc.ncbi.nlm.nih.gov/articles/PMC10323521)
- **Ifo/CESifo (German hotels):** demand semi-elasticities ~−2.5 to −4.2 pp per rate change;
  city hotel varies little by season; resort strongly seasonal (inelastic in winter/high season).
  [Source](https://www.ifo.de/DocDL/cesifo1_wp9127.pdf)
- **Tenerife/Spanish resorts:** high season demand *elastic*; central location, refurbishments,
  half-board, couples segment make demand inelastic; demand more elastic close to arrival;
  more local competitors → lower prices.
  [Source](https://www.emerald.com/jhtt/article/14/2/137/432262/)

**Rules of thumb for Hotelium:**
- Baseline own-price elasticity **−0.5 to −1.5** for transient/leisure (mid-game demand model);
  high season & business/weekday demand push toward **−0.2**; low season toward **−1.5 to −2.5**.
- A 10% rate cut should lift room-nights sold ~5–15% at mid elasticity; revenue *falls* above
  ~|ε|<1 only if occupancy is already capped — with a capacity ceiling, cutting price when
  occupancy < 70% usually *reduces* RevPAR unless the elasticity is strong.
- Cross-elasticity with compset prices small positive (+0.05): compset ADR moves barely affect
  your demand — compset should affect occupancy share, not just price wars.

**Revenue-management simulation:** dynamic pricing with segmented elastic demand lifted hotel
revenue ~6% vs fixed-price policy
([Springer, J. Heuristics](https://link.springer.com/article/10.1007/s10732-021-09480-2)) —
a good target for the value of an in-game "revenue manager" staff role.

---

## 4. Weekday vs weekend & seasonality

- US retail demand is **stronger Fri/Sat** than weekdays (ANOVA-verified), but *total* occupancy
  is higher weekdays due to business/contract demand
  ([Springer RPM](https://link.springer.com/article/10.1057/rpm.2009.8)).
- Saudi study: weekend occupancy 75.0% vs weekday 57.7%; weekend daily sales +41%
  ([IJLTEMAS](https://www.ijltemas.in/submission/online/article/view/5405/7407)).
- Weekend elasticity near zero or *positive* in some years (Prague) — weekend leisure demand is
  inelastic: **don't discount weekends, charge a premium**.
- Resort demand inelastic in winter/high season, elastic off-season
  ([Ifo](https://www.ifo.de/DocDL/cesifo1_wp9127.pdf)).

**Hotelium pattern:** weekday/weekend occupancy multipliers per location archetype:

| Archetype | Weekday occ mult | Weekend occ mult | ADR mult | Elasticity |
| --- | --- | --- | --- | --- |
| Business/city | 1.15–1.30 | 0.70–0.85 | weekend +10–20% (event) / −10% | weekday −0.3, weekend −1.0 |
| Resort/leisure | 0.80–0.90 | 1.25–1.40 | weekend +25–40% | high season −0.1, off-season −1.5 |
| Airport/stopover | ~1.0 flat | 1.05 | flat | −0.8 |
| Mixed/urban | 1.10 | 1.15 | +15% | −0.6 |

Seasonality: 2–4 season bands (high/shoulder/low) with occupancy ±20–30 pp and ADR ±15–30%
around annual mean; events (festivals, conferences) as temporary +15–30% demand shocks that
decay (scarcity peaks then eases — see §7).

---

## 5. Distribution economics: OTA vs direct

| Channel | Typical cost | Notes |
| --- | --- | --- |
| Booking.com | 10–25%, often ~15%; Preferred Partner programs +3 pts | % of *total* booking incl. fees; invoiced post-stay or netted |
| Expedia | 15–30% (18–22 typical); Accelerator +4 pts | per-market contract |
| Agoda | 15–20% | % of sell rate or markup |
| GDS/travel agent | 10% + ~$10 transaction fee | corporate flow |
| Direct via metasearch | ~18% fully loaded (11% CPA ads + engine + card + fixed) | only cheaper if CPA kept < ~13% |
| Direct via paid search | ~14% fully loaded (7% CPA) | |
| Direct organic/repeat | **~7% fully loaded** | engine $5 + card 3% + fixed share |
| Direct all-in estimate | 5–15% | booking engine 2–5%, card 2.5–3.5%, marketing 3–10% |

- OTAs deliver ~30% of bookings at 15–25% commission; direct all-in 5–12%
  ([Kurums](https://kurums.com/hotel-distribution-otas-direct-bookings-commissions),
  [Rategain](https://rategain.com/blog/hotel-direct-booking-vs-ota)).
- OTA bookings cancel 30–50% on flexible plans vs 15–25% direct
  ([Rategain](https://rategain.com/blog/hotel-direct-booking-vs-ota)).
- Moving 10 points of mix from OTA→direct via owned channels on a $200 ADR hotel ≈ **+$73k/yr**
  per 100 rooms; via metasearch only +$15k (marketing eats the saving)
  ([HospitalityOS](https://www.hospitalityos.tech/research/hotel-direct-booking-true-cost-vs-ota-commission)).
- OTA participation raises top line but drags profitability (15–30% commissions)
  ([SAGE 2025](https://journals.sagepub.com/doi/full/10.1177/19389655251318185)).

**Hotelium pattern:** each booking channel gets a commission tax: OTA 15–25% (fast volume,
no guest data/loyalty), direct 6–10% (unlocks with marketing spend + brand/reputation),
walk-in 0% (capped by local demand). OTA share of bookings should *decay* as player reputation/
loyalty grows — a mid-game economy sink (marketing spend) that converts commission into margin.

---

## 6. Debt service & financing benchmarks

| Program | LTV/LTC | DSCR floor | Debt yield | Rate | Term |
| --- | --- | --- | --- | --- | --- |
| Bank/conventional | 50–65% | 1.25–1.50x | 10–12%+ | 6.8–8.5% | 5–10 yr |
| CMBS | 55–65% | 1.25–1.50x | 9–13.5% | 6.8–7.3% fixed | 5–10 yr |
| SBA 7(a) | up to 90% | 1.15–1.25x | cash-flow sized | ≤10% | 25 yr amort |
| SBA 504 | 80–85% | 1.15x | — | 6.97% fixed | 25 yr |
| Bridge/debt fund | 60–75% | n/a (I/O) | — | SOFR+350–600 (8–10%) | 12–36 mo |
| Construction | 55–70% LTC | 1.40x+ stabilized | ≥12% | 8–10% (2026) | 24–36 mo |
| Mezz/preferred equity | to 80–85% | — | — | 11.5–14.5% | 3–5 yr |
| Segment floors (DSCR) | LST 65–70% LTV / 1.35x; FS 55–65% / 1.45x; resort 50–60% / 1.50x | | | | |

Median permanent-loan pool (2026): fixed 6.75%, floating 7.60%, LTV 65%, DSCR 1.30x
([Lev](https://www.lev.com/blog/hospitality-permanent-loans-nationally),
[Bridge](https://www.bridge.co/post/hotel-financing-2026),
[RealEstateJournal](https://realestatejournal.net/commercial/hotels-hospitality/hotel-financing-commercial-loans-sba)).

**Key ratio:** DSCR = NOI ÷ annual debt service; lenders want ≥1.30–1.50x. Underwriting deducts
a 4% FF&E reserve and 3–3.5% management fee from NOI first.

**Hotelium pattern:** loans with (a) interest rate ~6–10%, (b) amortization or balloon, (c) a
DSCR-style covenant: if trailing-12-month NOI ÷ debt service < 1.2x, lender seizes/repossesses
or forces a fire-sale/refi at a penalty. FF&E reserve (3–5% of revenue) as a recurring sink keeps
buildings from depreciating into obsolescence. Cap leverage at 60–75% LTC so an over-leveraged
player *can* go bust but must mismanage severely — matches real 1.35–1.55x DSCR cushion logic.

---

## 7. Tycoon pacing: anti-snowball & progression curves

From tycoon/city-builder economy design literature:

1. **The snowball problem:** revenue → more hires → more revenue → infinite loop; game is won by
   spamming "hire". Fix: **non-linear costs** (e.g., wage/mult scaling 1.0x → 1.3x → 1.6x → 2.0x
   → 2.5x per level) creating a hiring "sweet spot"
   ([Soamee](https://soamee.com/en/blog/en-game-economy-design)).
2. **Sources vs sinks balance:** faucets (revenue) must stay matched by drains (wages, upkeep,
   interest, marketing). If sources outrun sinks, "every decision loses meaning"; if drains win,
   it's a survival struggle. Keep them in *moving* balance: each tier brings both new income and
   new spend ([Temidasoft](https://www.temidasoft.com/en/blog/city-builder-economy-design),
   [Tyrbo](https://www.tyrbo.ai/game-economy-design)).
3. **Campaign progression:** increase sinks and consumption as the player advances — pressure to
   produce more while handing them more money
   ([Gamedeveloper, How to Tune a Simulation Game](https://www.gamedeveloper.com/design/how-to-tune-a-simulation-game)).
4. **Curve shape:** linear bores; exponential makes late gold meaningless; sweet spot is
   **logarithmic** — rapid early rise, steady mid, slowing late refreshed by new objectives
   ([Althera](https://altheragames.com/en/blog/simulation-game-economy-design)).
5. **Demand laws:** `DemandGrowsFastThenFlattens` — a boom with an end, so early winners can't
   coast; `ScarcityPeaksInTheShortageAndEasesAfterwards` — shocks are temporary
   ([pcworkman](https://pcworkman.dev/guides/tycoon-game-economy)).
6. **Price in minutes of play:** set each purchase's price from income at that stage
   (e.g., 2nd building ≈ 4 min of income, 10th ≈ 40 min); repeat purchases cost +7–15% per copy;
   favor **recurring** sinks (upkeep, marketing, staff) over one-time sinks
   ([Tyrbo](https://www.tyrbo.ai/game-economy-design)).
7. **Inflation traps:** explicit inflation (prices rise) vs implicit (key resources scarce).
   Use inflation as a "system pump" that looks like opportunity, not punishment; at least three
   sink types: growth (money→power), status (money→beauty), maintenance (money→survival)
   ([Xmohe](https://xmohe.com/techie/special/management-sim-game/01-economy-loop)).
8. **Cadence:** currency reserves should oscillate — save toward big purchases, spend, repeat;
   purchase spikes tied to progression milestones
   ([GamesIndustry.biz](https://www.gamesindustry.biz/push-and-pull-how-to-build-an-in-game-economy)).
9. **Pacing discipline:** set explicit progression-speed goals and monitor for too-fast (content
   exhaustion/churn) or too-slow (frustration); don't add artificial blockers as punishment
   ([Meta developer docs](https://developers.meta.com/horizon-worlds/learn/documentation/create-for-web-and-mobile/growth-insights-series/designing-a-mobile-game-economy-balancing-and-progression)).

---

## 8. Revenue-management controls worth simulating

| Control | Real-world rule | Hotelium mapping |
| --- | --- | --- |
| BAR / rack | Lowest unrestricted public rate; other rates derived (e.g., non-refundable −10%, breakfast +supplement) | Base dynamic rate per night; rate plans are % offsets |
| MinLOS | 2–3 night minimum over peak dates to avoid gaps | Restriction toggle on peak nights |
| MaxLOS / CTA / CTD | Cap discounted multi-night stays crossing sold-out period | Protects high-rate nights |
| Overbooking | Accept extra bookings per no-show/cancel history; walk cost > empty-room cost; risk-based beats deterministic (higher RGI) | Optional mechanic; walking costs reputation |
| Group displacement | Take group only if contribution > transient it displaces | Group offers vs transient yield comparison |
| Rate fences | Advance purchase, membership, packages segment price-sensitive demand | Discount rate plans with conditions |
| Parity | OTA rates can't undercut direct meaningfully | Direct must stay cheapest; OTA discounts capped |

Sources: [Glion](https://www.glion.edu/magazine/revenue-management-in-hotels),
[eCornell](https://ecornell-impact.cornell.edu/the-dos-and-donts-of-length-of-stay),
[Kurums RM](https://kurums.com/hotel-revenue-management-pricing-strategy),
[ScienceDirect overbooking](https://www.sciencedirect.com/science/article/abs/pii/S027843192500115X),
[NetSuite stay controls](https://www.netsuite.com/portal/resource/articles/accounting/hotel-stay-contols.shtml),
[HostMerchant](https://hostmerchantservices.com/articles/revenue-management-for-hotels).

---

## 9. Hotelium tuning recommendations

### 9.1 Demand model (per night, per hotel)

```
demand = baseDemand(segment, location, season)
       × weekdayFactor(day)
       × eventShock(day)            // decaying, temporary
       × (1 + elasticity × (price/benchmarkADR − 1))   // clipped ≥ 0
       × reputationFactor
       × compsetPressure            // small negative cross effect
roomsSold = min(demand, roomsAvailable)   // capacity ceiling
RevPAR = roomsSold × ADR / roomsAvailable
```

- **Elasticity by segment/season:** business/weekday −0.2…−0.4; leisure/weekend −0.6…−1.0;
  off-season −1.2…−2.0; events temporarily stiffen demand.
- **Weekday/weekend multipliers** per §4 archetype table; resorts flip the curve vs city hotels.
- **Seasonality:** 3 bands, occupancy ±20–30 pp, ADR ±15–30%; event shocks +15–30% decaying over
  days (`ScarcityPeaksInTheShortageAndEasesAfterwards`).

### 9.2 P&L defaults (as % of total revenue)

| Line | Default | Range by tier |
| --- | --- | --- |
| Rooms revenue | 65–70% | 97% (budget) → 52% (resort) |
| F&B revenue (if restaurant built) | 20–30% | 0–3% limited-service → 35–40% resort |
| Spa (if built) | 3–5% | luxury 4.2% |
| Payroll | 32% | 22–28% economy → 40–48% luxury |
| F&B cost of sales | 40–50% of F&B revenue | food 30–40%, beverage 20–30% |
| GOP margin target | 35–40% | 35–45% industry band |
| FF&E reserve | 3–5% | recurring depreciation sink |
| Management fee (if hired) | 3–3.5% | real-world underwriting |

### 9.3 Distribution

- OTA commission **15–25%** (Booking 15 typical, Expedia 18–22); OTA share of bookings starts
  ~40–60%, decays as reputation/loyalty/marketing grows; direct target 6–10% all-in
  (organic/repeat ~7%); walk-ins 0% but capped by local demand pool.
- OTA cancellations 30–50% flexible vs 15–25% direct → OTA bookings carry a no-show/cancel
  risk tax in the demand model.
- Marketing spend = the sink that converts commission cost into direct-channel margin;
  ROI-positive only when mix shift ≥ ~10 points on $150+ ADR hotels (see §5).

### 9.4 Debt

- Interest 6–10% (bank 6.75–7.5%; aggressive funds 8–10%); leverage cap 55–75% LTC;
  DSCR covenant floor **1.25–1.50x** (trailing NOI after FF&E reserve & mgmt fee ÷ debt service);
  breach → forced refi/sale penalty, not instant death.
- Construction/reno loans: interest-only during build, takeout refi at stabilization
  (mirrors real 24–36 mo bridge structure).

### 9.5 Pacing (anti-snowball)

1. **Early:** single hotel, tight cash, every $ feels huge; 2nd property ≈ 4–8 min of income;
   teach loop: price → fill → profit → reinvest.
2. **Mid:** non-linear cost scaling (wages/upkeep ×1.3–×2.5 per tier) creates hiring sweet spots;
   recurring sinks (marketing, FF&E, payroll growth) outrun one-time building purchases;
   demand for a mature hotel *flattens* — growth must come from new properties/segments, not
   spamming the same lever.
3. **Late:** logarithmic money curve; new objectives (brands, luxury tier, resorts) refresh the
   loop; inflation-as-pump (rising labor/land costs) re-creates pressure without punishing;
   at least three sink families active: growth, status, maintenance.
4. **Monitor:** balance-to-next-purchase ratio at minutes 5/15/30/60 of a session; if balance
   grows faster than prices, add a recurring sink or steepen cost growth before players notice.
5. **Difficulty spread:** tune the master economy sheet, then scale sinks per city/level
   (campaign) — verified approach from shipped tycoon tuning practice.

---

## Sources

1. Hotel KPIs & 2026 benchmarks — hotelsoftwarecompared.com/en/hotel-kpis
2. RevPAR/ADR/Occ "what is a good number" — matthewshotelmarkets.com/hotel-industry/revpar-adr-occupancy
3. CoStar STR glossary & ADR/GOPPAR explainers — costar.com/products/str-benchmark/resources/
4. Kurums hotel KPIs — kurums.com/hotel-kpis-revpar-adr-occupancy-goppar
5. CBRE Trends in the Hotel Industry 2026 (PDF) — mediaassets.cbre.com
6. Prague elasticity study — doi.org/10.3390/su12229452
7. Ifo/CESifo demand estimation — ifo.de/DocDL/cesifo1_wp9127.pdf
8. Spanish resort elasticity — emerald.com/jhtt/article/14/2/137/432262
9. US elasticity pandemic study — journals.sagepub.com/doi/full/10.1177/19389655231184475; PMC10323521
10. Dynamic pricing +6% revenue — link.springer.com/article/10.1007/s10732-021-09480-2
11. Weekday/weekend US demand — link.springer.com/article/10.1057/rpm.2009.8
12. Saudi weekday/weekend study — ijltemas.in (view/5405/7407)
13. OTA commissions — socavi.co/blog/ota-commission-rates; marginstay.com; rategain.com/blog/hotel-direct-booking-vs-ota
14. Direct vs OTA true cost — hospitalityos.tech/research/hotel-direct-booking-true-cost-vs-ota-commission; rankhotelier.com
15. Distribution/commission ranges — kurums.com/hotel-distribution-otas-direct-bookings-commissions; partner.booking.com
16. OTA participation & profitability — journals.sagepub.com/doi/full/10.1177/19389655251318185
17. Spa share — cbre.com/insights/articles/the-role-of-hotel-spa-departments
18. Labor benchmarks — innrly.com/blog/hotel-labor-cost-percentage; hotelcadence.com; lodgingmagazine.com/examining-hotel-labor-costs; stackrows.com
19. Revenue mix — str.com/data-insights-blog (total revenue management); stackrows.com; dojobusiness.com
20. Ancillary revenue — destinationcommerce.ai/hotel-ancillary-revenue
21. Hotel financing — lev.com/blog/hospitality-permanent-loans-nationally; bridge.co/post/hotel-financing-2026; realestatejournal.net; cornovuscapital.com; skylatus.com; thornecre.com; largo capital
22. RM controls — glion.edu; ecornell-impact.cornell.edu; kurums.com/hotel-revenue-management-pricing-strategy; sciencedirect.com (overbooking S027843192500115X); netsuite.com; hostmerchantservices.com
23. Tycoon balancing — gamedeveloper.com/design/how-to-tune-a-simulation-game; soamee.com; altheragames.com; temidasoft.com; pcworkman.dev/guides/tycoon-game-economy; tyrbo.ai; gamesindustry.biz; developers.meta.com; xmohe.com; paradoxinteractive.com (CS2 economy)