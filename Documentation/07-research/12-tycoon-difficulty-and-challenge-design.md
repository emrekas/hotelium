# 12 — Tycoon Difficulty & Challenge Design Research

**Why tycoon/management games feel challenging, tense, and rewarding instead of "too easy"** — research for the Hotelium Challenge Overhaul.

Researched via web search on Dec 24, 2026. Sources: Mad Games Tycoon 2, Big Ambitions, Frostpunk, Two Point Hospital, Hotel Architect, RollerCoaster Tycoon, Planet Coaster, plus genre-design writeups (GDC-adjacent blogs, dev interviews).

---

## 1. Cash-flow crunch & fixed-cost traps

The single most cited lever: **players don't go bankrupt from lack of profit — they go bankrupt from lack of cash at the wrong moment.**

### Key findings

- **Sources vs. sinks balance.** Every economy is a list of faucets (contracts, rent, tolls) and sinks (wages, upkeep, interest, materials). If sinks outpace sources, it's a survival struggle; if sources outpace sinks, decisions lose meaning. **Upkeep is the designer's most useful tool** — it turns every purchase into "will this earn more than it costs?" Without upkeep, free growth is boring. (temidasoft.com, city-builder economy design)
- **Negative balance rules create tension, not despair.** A well-designed strict-but-predictable model: below zero you pay ~1% interest/day; after 14 days in the red insolvency begins with a 15-day recovery window (bank loan, sell machines/shares/property) before bankruptcy. Strict but predictable — it teaches players to keep a reserve and makes failure possible but never hopeless. (temidasoft.com)
- **Loan covenant pressure.** Frostpunk-style and Parkitect-style loan systems: taking two loans at once, four competing lenders, fee payments dragging the economy down — players spend real mental time in the loan menu "desperately trying to repay as fast as possible so loan fees don't drag the park economy down." (Vice, Parkitect predatory lending)
- **Fixed-cost traps on a demand cycle.** Classic business-sim design (the BANKRUPT strategy game paper): demand necessarily cycles up/down; teams that expand facilities to meet high demand carry fixed costs they can't cover when demand dips. Negative cash at quarter end after income = bankrupt and out. "Good play almost sure to beat poor play" — the economy punishes overexpansion at the wrong phase of the cycle. (absel-ojs-ttu.tdl.org)
- **Escalating tax on oversized operations.** Anno 1800's royal tax penalizes oversized cities per-class-per-island by population, pushing players to spread out; bankruptcy (negative balance twice, first time NPC-rescued) is a central extrinsic hurdle. Sandbox mode cancels costs — proof that money pressure is the core challenge in these games. (donau-uni.ac.at paper)
- **Visible cash flow is the fix, not more punishment.** When a tycoon economy spirals into bankruptcy from upkeep, the cure is: model net cash flow per game-day, show it to the player, stagger upkeep against income ramps, and add a debt buffer with soft fail (temporary negative balance + interest instead of an instant game-over). (bugnet.io)
- **Tuning spreadsheets.** Classic tuning workflow (Gamasutra "How to Tune a Simulation Game"): a master spreadsheet where all numbers stay around zero = balanced; red/green highlights flag over/under-tuned subsystems; campaign difficulty scales by increasing sinks and consumption as the player progresses. Too generous = surplus and easy; too hard = death spiral where the economy collapses. (gamedeveloper.com)
- **Big Ambitions concrete knobs.** Difficulty in custom mode controls exactly five numbers: starting cash, tax rate, employee salary, cost of goods, and loan interest rate. Late tax payments now carry a 10% fee with partial-payment relief; taxes shown in the Econoview panel with next-year estimate. (biggerambitions.com FAQ, bigambitionsdb.com, Steam news)
- **Debt as a line of credit, not a death sentence.** Designer-notes case study: a transparent debt system (unlimited line of credit, visible debt level, repayable later) converted an early-game death sentence into a strategic choice — but note the exploit: "debt diving," where high-cash/high-debt dominates identical net-worth players. (designer-notes.com)
- **Interest-rate escalation.** Model economy research: repeated borrowing raises a trust rating that increases interest rate +10% per borrow, and intervals between survival loans decrease non-linearly — a self-tightening spiral if you lean on debt. (pcgworkshop.com)

### Design rules extracted

1. Make net cash-flow-per-day visible in the UI; never hide the burn rate.
2. Every purchase must carry an ongoing cost (upkeep) so growth is never free.
3. Negative balance = interest + deadline + recovery options (sell assets, loan), never instant game over.
4. Fixed costs (rent, taxes, wages) must scale with footprint so expansion at the wrong demand phase is punished.
5. Loans should have choice (lenders, terms, fees) and covenants (interest escalates if abused).

---

## 2. Active AI competitors & dynamic price wars / market share stealing

### Key findings

- **Big Ambitions rivals (EA 0.5+).** Four named special rivals each dominate a neighborhood. When the player takes up space, rivals target them with: **Rent Refusal** (won't rent buildings to you), **Price Manipulation** (cut selling prices below market, forcing you to follow or lose customers), **Market Manipulation** (open similar stores, lowering demand and your customer flow). Attack frequency scales with game difficulty. Player counterattacks: price cuts force rivals to drop prices, similar stores cut rival demand, and **Employee Poaching** — steal a rival's employee and they must replace them with an inferior one, cutting their satisfaction and traffic. Weakened rivals have falling business valuation → you can buy them out. (Steam announcement, EA 0.5 "The Rivalry Begins")
- **Big Ambitions rival attack ladder (concrete numbers).** Rivals run a fixed ladder; a rung fires when *both* triggers are met: that many of your businesses in their neighborhood, AND your weekly income there at that % of theirs. Price war rungs: Low −45% for 5 days, Medium −55% for 6 days, High −65% for 8 days. Rivals never go below their own wholesale cost (a floor), so a price war is affordable for both sides for a bounded time — "a reckless citywide price war can bankrupt you first, so attack one profitable part of the rival while your other locations fund the campaign." (bizman.info rivals guide)
- **MGT2 competition setting.** At the highest level ("Tough") you must play strategically to avoid oversaturating the market with the same game types and losing significant sales — and NPC competitor quality is tunable (easy = NPCs ship top-tier games; legendary = weaker competitors). Up to 100 competing companies; once you get the upper hand you can buy them or shut them down. (MGT2 Steam news, Feb 2024; MGT2 Steam store page)
- **Bored-fans / saturation debuff.** Releasing three games with the same main genre within five releases triggers a heavy debuff: −50% sales and no fans generated — one of the heaviest debuffs in MGT2, avoidable only through attention. This is market-share-stealing expressed as a self-inflicted saturation penalty. (Steam discussion, Kyouko Tsukino)
- **Corporate Warfare (Tallmove) difficulty model.** Rivals follow the *same rules, prices and information* as the player — no hidden bonuses. Difficulty changes only how aggressive and sharp rivals are: Easy = no rival fights for share in your markets; Standard = only cost-leader/consolidator/vulture archetypes do; Hard = every rival does. Named rivals have temperaments and remember provocations; a rival losing money for 24 straight weeks may replace its CEO (25% chance after 52 weeks served). (docs.lakesidegames.net)
- **Classic precedent.** Railroad Tycoon: rival barons start rate wars when you track into their stations (halves revenue there), council votes on cargo delivered/carried, loser's track torn up; Transport Tycoon splits cargo by rating; Capitalism II AI "aggressively marks down products to undersell you… will even try to buy control of your company if you get too careless with stock offerings." Capitalism Lab exposes explicit knobs: `AI Expansion Aggressiveness`, `AI Pricing Aggressiveness`, `AI Expertise Level`, `Competence of Local Competitors` (Very Low…Very High). (simgrammar.com, compendium.tallmove.com, GameSpot reviews, capitalismlab.com)
- **Legible strategies matter.** Rivals must pursue strategies players can read and counter (undercutting, cornering supply, overextending); victory becomes *relative*, which gives the sandbox a scoreboard. Price wars drive margins to zero until one firm exits, then prices rebound — market leaders gain compounding economies of scale. (simgrammar.com)

### Design rules extracted

1. Competitors must follow the same economics as the player (no hidden bonuses) — difficulty comes from aggression, not cheating.
2. Rival attacks should be triggered by observable player actions (market presence, income share) with a visible ladder and bounded durations.
3. Price wars need a floor (never below rival's cost) and a clock, so they're a decision, not a death sentence.
4. Allow counterattacks (poach staff, undercut, buy weakened businesses) — competition is two-way.
5. Saturation/trend fatigue as a self-inflicted penalty rewards diversification.

---

## 3. Escalating guest expectations & star-tier unforgivingness

### Key findings

- **Two Point Hospital reputation is king.** Reputation governs patient attraction; failed treatments and deaths tank it and cut patient flow — a negative feedback loop that starves income when you're already struggling. "The only way to lose a level is to stay in the red for a full year." Patients rage-quit after ~150 days if needs (food, toilet, entertainment) go unmet, and a poorly optimized layout means wasted time with no cure payoff → repeated failures → reputation spiral → money runs out → lose the level. (scientificgamer.com)
- **Reputation rises with success — which makes success dangerous.** "As a hospital's reputation increases… more patients will start to appear" — the bottleneck pressure scales *because* you succeeded. Turning patients away tanks reputation, so there's constant pressure to invest in more expensive facilities, but you can't go whole-hog on pricey unsafe equipment. (PC Gamer, TPH tips)
- **Star missions are unforgiving combo-checks.** Getting three-star ratings requires simultaneous success on cure rate, attractiveness, and objectives; failing too many patients stops you from getting quality staff and rich patients. (PC Gamer TPH review)
- **Hotel Architect guest requests & expectations.** Guests create "Requests" when they encounter something they dislike — with a timer to fix it before it becomes a negative "Experience" that hits reviews. Guest "Expectations" are a checklist (achieve things during their stay) that heavily affects the review calculation. Financial ruin can result if the hotel expands too quickly. (Crytivo update 7; NoobFeed review)
- **Staff mood compounds guest pressure.** In Hotel Architect, mood drops if salary doesn't meet expectations or staff have the "ruled by fear" trait; a firing cascade can drag new hires' mood down too. (Steam discussion)
- **Star tiers scale expectations.** Two Point: as the hospital grows, the *range of management* widens and keeping a good reputation gets harder; low staff morale is a hidden 3-star blocker. RCT: park rating 0–1000 reflects guests' impression of design, layout, tidiness and value; a crash damages it; scenarios demand e.g. ≥600 rating with 250 guests by October. Zoo Tycoon: seven weighted rating factors with fixed shares/thresholds set arrivals together with admission price. (automaton-media interview; compendium.tallmove.com operation ratings)
- **Grand Hotel Tycoon VIP failure.** VIP guests arrive with high expectations and real consequences: impress them = win condition, disappoint them = run ends early. Scenarios like "Spring Break (Hard)" guarantee chaos every night. (wildgamestudio itch.io)

### Design rules extracted

1. Reputation must be a two-edged sword: rising reputation raises volume, which stresses capacity.
2. Guest expectations should be visible checklists with fix-windows (requests with timers), not invisible mood drift.
3. Star-tier goals are multi-constraint puzzles (cure rate + attractiveness + objectives at once), never single-metric.
4. Rage-quit/departure timers create legible loss windows the player can plan around.

---

## 4. Cascading crises, staff turnover/poaching & operational bottlenecks

### Key findings

- **The spiral-failure cascade.** Sim games fail in chains: broken equipment → fire → reputation → patient flow → money → can't repair → more breakage. TPH: equipment breaks with use, ignored breakage causes fires, which damage reputation, which starves income. Cascades are "both" fun and dangerous — the key is striking a balance between dramatic spirals and recovery opportunities. (automaton-media; gamedeveloper.com "The Art of the Spiral")
- **RimWorld's mitigation pattern.** Dynamically adjust expectations based on colony events: during recovery from a disaster, minor mood effects don't trigger chain-reaction tantrums — preventing unrecoverable cascades. (gamedeveloper.com)
- **Reception-first bottleneck truth.** Patients flow reception → GP → diagnosis → treatment; "the earliest choke point starves everything behind it: if your reception queue is thirty deep, building more treatment rooms changes nothing." Fix one bottleneck at a time. (overbaked.studio; PC Gamer TPH)
- **Crisis interruption is a tool.** A well-built sim auto-pauses and raises an alert when a raid lands / reactor overheats, yanking the clock back to a stop precisely when a decision is required — the player experiences the sim as a stream of decisions with dead air removed. Let a disaster resolve during fast-forward the player couldn't react to and it becomes the genre's most frustrating failure. (gamedesign.gg)
- **Staff turnover is a cascading system.** TPH: fed-up staff with stacked negative happiness buffs threaten to resign within a 90-day countdown, visible in the info bar; firing/hiring and pay below expectation propagates mood (Hotel Architect: firing one receptionist dragged the replacement's mood down too). Poaching works *both ways*: rivals can steal your staff, and you can steal theirs (Big Ambitions). (GameFAQs staff guides; Steam discussions)
- **Frostpunk's dual meters.** You rarely lose to an empty coal pile — you lose when Hope hits zero or Discontent maxes out; both measure how people *feel*, and citizens vote with their feet (discontent spikes → resignations/exit). Difficulty sliders change People's Needs (sickness probability, food filling), Economy (gathering rates), Weather (cold frequency), and Society's attitude (hope/discontent reaction). (overbaked.studio; pwrdown.com; dotesports Frostpunk 2)
- **Weather/event cascades.** Grand Hotel Tycoon: five weather types change spawn rates, outdoor revenue, and breakdown risk; a 3-day forecast lets planning; mid-night incidents (burst pipes, kitchen fires, noise complaints) resolve in a night report or drag reputation down. Emergency generators mitigate storm breakdowns. (itch.io)

### Design rules extracted

1. Cascades must be *legible* (each link visible) and *dampable* (recovery windows, event-based expectation shifts).
2. Auto-pause + alert on crisis onset; never let a crisis resolve off-screen.
3. Staff morale is a system, not a stat: stacking negatives with a visible resignation countdown.
4. Hope/discontent-style aggregate meters measure the human cost of policy, giving failure a face.
5. Forecasts (weather, demand, rival moves) convert chaos into planning.

---

## 5. Difficulty presets & exact numeric tuning knobs

### Key findings

- **Big Ambitions: five knobs total.** Difficulty in custom mode = starting cash, tax rate, employee salary, cost of goods, loan interest rate. Nothing else changes — a minimal, honest preset set. (biggerambitions.com FAQ; bigambitionsdb.com)
- **Planet Coaster 2 sandbox presets.** Three presets (Default / Creative / Challenge) across six aspects: cash & economy (Challenge: $100k Easy / $50k Medium-Hard), research, power management, water management, staff management (Challenge: 125% Fair Pay mod Easy/Medium, harder on Hard), guest management (1.25% needs mod Hard). Guest knobs include capacity limits (0–6000, resets daily) and guest moods affecting reputation. (thegamer.com)
- **Frostpunk sliders.** Four independent axes: People's Needs, Economy, Weather, Society's attitude — preset Easy drags all down, Hard raises all, but players can mix per-axis. Frostpunk 2 adds Frostland + Survivor mode (no active pause, save-by-exit only). (pwrdown.com; dotesports.com)
- **MGT2 sandbox: ~50 knobs.** Difficulty presets gate debuffs ("some debuffs aren't around in Medium — things you did in Medium with no consequence now have consequences"); Legendary "wants you to lose." Tunable: review randomness (±3/6/9/12%), platform popularity variance (±25/50/75/100%), NPC competitor quality, max staff applications, competition level (Tough = market saturation penalties), starting debt, game speed vs. work speed separation. Players use sandbox to *construct* their own difficulty (reduce sales, raise salaries, start in debt). (gameplay.tips guides; Steam news Feb 2024; Steam discussions)
- **Corporate Warfare difficulty = rival aggression only.** Easy: no rival fights for share in your markets. Standard: only cost-leader/consolidator/vulture archetypes do. Hard: every rival does. Peaceful moves identical on every difficulty — no hidden economics. (docs.lakesidegames.net)
- **Planet Coaster 1 Challenge mode.** Easy/Medium/Hard/Harder: limited funds ($100k-ish tiers), research gating, 125% fair-pay staff mod on hardest; older rides (5–20 years) lose appeal — reputation decay as a late-game sink. (Wikipedia; Steam community guide; apptrigger.com)
- **What presets should NOT do.** Apptrigger's PC review: difficulty that "increases in tediousness more than difficulty" with no time limits and no pressure to reach goals is weak challenge — the genre's best challenge is *time pressure + real consequences*, not friction. (apptrigger.com)

### Design rules extracted

1. Presets should flip a *small* set of honest knobs (starting cash, cost ratios, salary, interest, rival aggression) — Big Ambitions' five is the clean model.
2. Higher difficulty = debuffs activate and rival aggression rises, not hidden stat bonuses.
3. Per-axis sliders for players who want mixed difficulty (needs/economy/weather/society pattern).
4. Time pressure and visible deadlines beat friction as a difficulty source.

---

# Hotelium Challenge Overhaul Spec

Concrete, config-driven challenge system for Hotelium. All knobs live in a single `challenge.json` so designers can tune without code changes. Philosophy per research: **strict but predictable, legible, recoverable — failure possible, never hopeless.**

## A. Difficulty presets (Big Ambitions' 5-knob model + rival aggression)

| Knob | Relaxed | Normal | Hard | Tycoon |
|---|---|---|---|---|
| `startingCash` | 150,000 | 100,000 | 60,000 | 40,000 |
| `taxRate` | 0.10 | 0.15 | 0.20 | 0.25 |
| `staffSalaryMultiplier` | 0.85 | 1.00 | 1.15 | 1.30 |
| `costOfGoodsMultiplier` | 0.90 | 1.00 | 1.10 | 1.25 |
| `loanInterestRate` | 0.04 | 0.06 | 0.09 | 0.12 |
| `rivalAggression` | none (no share fights) | passive (only archetypes fight) | every rival fights | every rival fights + attacks |
| `debuffsEnabled` | false | false | true | true |
| `startingDebt` | 0 | 0 | 10,000 | 25,000 |

- Per-axis advanced sliders (Frostpunk pattern): `economyAxis`, `guestNeedsAxis`, `rivalAxis`, `crisisAxis` — each 0–3, override preset values.
- No hidden bonuses on any setting (Corporate Warfare rule): rivals use the same prices, rules, and information as the player.

## B. Cash-flow & fixed-cost traps

1. **Visible net cash flow per game-day** in the top bar + a 30-day burn forecast panel (temidasoft/bugnet rule).
2. **Upkeep on every asset**: rent per owned property (escalates +5% per 30 days), utility bills scaled by room count and star tier, marketing spend, loan fees. No free growth.
3. **Insolvency ladder (strict but predictable):**
   - Balance < 0 → 1% interest/day accrues immediately.
   - 14 consecutive days in the red → insolvency warning (auto-pause + 15-day countdown).
   - Recovery options during countdown: emergency loan (if covenant allows), sell furniture/assets, fire staff, cut services.
   - Countdown expires → bankruptcy = run over, with a full "post-mortem" report of the fatal cost line.
4. **Loans with choice + covenants:** 3–4 lender offers (amount, rate, fee, term). Two concurrent loans max. Interest rate +10% per additional borrowing event within 90 days (trust-rating spiral). Late tax payment: 10% fee, partial payments allowed (Big Ambitions pattern).
5. **Quarterly property tax** on all owned buildings, visible in Econoview-style panel with next-year estimate.

## C. Competitor model (Big Ambitions ladder + Corporate Warfare archetypes)

- **3–5 rival hoteliers**, each with a named persona, temperament, and archetype (cost-leader / consolidator / vulture), owning neighborhoods.
- **Attack ladder** — a rung fires when BOTH triggers are met: (a) N of your hotels in their neighborhood, (b) your weekly income there ≥ X% of theirs. Each rung fires once, with a 10–40 min reaction window then auto-pause:
  - *Price war:* rival cuts room prices −45% (5 days) / −55% (6 days) / −65% (8 days) by difficulty; floor = rival's own cost; you may match (affordability check) or eat the demand loss.
  - *Rent refusal:* rival blocks your purchase/lease in their district for a bounded period.
  - *Market manipulation:* rival opens similar hotels, lowering your demand share.
  - *Staff poaching:* rival poaches a named employee → replacement is weaker → satisfaction dip. Player can pre-empt by paying above-market salary (retention bonus knob).
- **Counterattacks:** undercut a rival's segment, open competing hotels in their districts, poach their staff (they replace with inferior staff → satisfaction/traffic drop), and buy their weakened properties (valuation falls with their weekly income).
- **Saturation debuff (MGT2 pattern):** releasing same-themed hotels 3× within 5 in the same district → −50% demand + no fan/referral generation until diversified.

## D. Guest expectations & star tiers

- **Guest Requests with fix-windows:** unmet expectation → icon above guest + warnings menu → timer (in-game hours) to fix → fail = negative "Experience" hit to review score. Legible, never invisible mood drift.
- **Expectations checklist** per guest archetype (business, family, luxury, VIP): each item visibly weighted in the review calculation.
- **Star tier = multi-constraint puzzles:** 1→5 stars gated on *simultaneous* review score, cleanliness, cure/service rate, and amenity coverage — never a single metric.
- **Rising-reputation volume pressure:** higher star rating raises guest arrival rate, which stresses capacity (queues, staff) — success itself generates the next bottleneck.
- **Rage-quit timer:** unmet needs → guest leaves after a visible countdown (e.g., 150 in-game days scaled to hours), wasting their reservation revenue — a slope you can see coming, not a cliff.
- **VIP hard-fail scenarios:** named VIP guests whose disappointment ends the run early (optional scenario modifier).

## E. Cascading crises & staff systems

- **Event chains with legible links:** equipment neglect → breakdown → (if ignored) fire → cleanliness/reputation hit → guest flow drop → income drop → can't afford repairs. Each link readable in a "crisis chain" UI.
- **Damping rule (RimWorld pattern):** during a declared recovery period (e.g., 7 in-game days after a crisis), minor mood/experience effects are suppressed so cascades can't chain unrecoverably.
- **Auto-pause + alert** on every crisis onset (burst pipe, kitchen fire, staff collapse, rival attack landing); never let a crisis resolve during fast-forward.
- **Staff morale as a system:** stacking negative buffs (low salary vs. expectation, bad break rooms, overwork, "ruled by fear" trait) → threat to resign with a visible 90-day countdown → resignation if unresolved. Firing propagates mood to remaining/replacement staff (keep the Hotel Architect cascade, but surface the cause).
- **Hope/Discontent-style aggregate meters:** hotel-wide "Guest Spirit" and "Staff Spirit" meters that measure how people feel about your policies; Discontent maxed = mass walkout event.
- **3-day forecast** panel: demand waves, weather, rival actions — converts chaos into planning.

## F. Fairness checklist (applies to every knob)

1. Failure must be *possible but never hopeless*: every dead-end has a documented escape (loan, asset sale, deadline).
2. Every punishment is *foreshadowed* by a visible metric before it fires.
3. Time pressure beats friction: deadlines and countdowns, not tedium.
4. Rivals never cheat: same economics, aggression-only scaling.
5. Sandbox-style knobs (~10 exposed in `challenge.json`) let players build their own difficulty — including starting debt and reduced-sales modes (MGT2 pattern).

## Source URLs (verified)

- https://www.temidasoft.com/en/blog/city-builder-economy-design
- https://bugnet.io/blog/how-to-fix-tycoon-economy-spiraling-into-bankruptcy-from-upkeep
- https://absel-ojs-ttu.tdl.org/absel/en/article/download/2294/2263 (BANKRUPT: a business strategy game)
- https://www.gamedeveloper.com/design/how-to-tune-a-simulation-game
- http://kolibrigames.com/blog/lets-build-a-restaurant
- https://www.vice.com/en/article/parkitect-loan-predatory-lending
- https://pcgworkshop.com/archive/leijnen2015generating.pdf (MoneyMaker Deluxe economy)
- http://www.designer-notes.com/otc-designer-notes-5-debt
- https://door.donau-uni.ac.at/api/object/o%3A4935/download (Anno 1800 economies)
- https://steamcommunity.com/games/1331550/announcements/detail/4152954628630933321 (Big Ambitions EA 0.5 Rivals)
- http://big-ambitions.com/wiki/guides/big-ambitions-how-to-beat-rivals
- https://docs.lakesidegames.net/g/corporate-warfare/systems/rivals.html
- https://simgrammar.com/mechanic/rival-firms/
- https://compendium.tallmove.com/systems/rival-companies
- https://www.bizman.info/hu/guides/rivals (Big Ambitions rival attack numbers)
- https://www.capitalismlab.com/scripts/script-competitors
- https://support.sega.com/hc/en-us/articles/360000328577 (Two Point Hospital tips)
- https://www.pcgamer.com/two-point-hospital-review/
- https://scientificgamer.com/thoughts-two-point-hospital
- https://gamefaqs.gamespot.com/pc/230622-two-point-hospital/faqs/76595/staff-happiness-and-staff-threats
- https://gameinformer.com/review/two-point-hospital/a-bittersweet-pill
- https://steamcommunity.com/app/1602000/discussions/0/729154798597842914 (Hotel Architect staff quitting)
- https://www.pcgamer.com/two-point-hospital-tips-and-how-to-beat-duckworth-upon-bilge
- https://compendium.tallmove.com/mechanics/operation-ratings
- https://gameplay.tips/guides/mad-games-tycoon-2-how-to-play-on-any-difficulty.html
- https://gameplay.tips/guides/mad-games-tycoon-2-how-to-beat-very-hard-legendary.html
- https://steamcommunity.com/app/1342330/discussions/0/4204742074619842896 (MGT2 Legendary)
- https://store.steampowered.com/oldnews?appgroupname=Mad%20Games%20Tycoon%202&appids=1342330 (MGT2 sandbox knobs)
- https://store.steampowered.com/app/1342330 (MGT2 store — competition, IPs, 100 companies)
- https://biggerambitions.com/faq.php (difficulty knobs)
- https://bigambitionsdb.com/en/guides/faq.html
- https://store.steampowered.com/news/app/1331550/view/693137779588071504 (Big Ambitions taxes rebalance)
- https://www.thegamer.com/planet-coaster-2-sandbox-customization-settings-guide
- https://en.wikipedia.org/wiki/Planet_Coaster
- https://apptrigger.com/2016/11/24/planet-coaster-review-put-creativity-cap
- https://www.pwrdown.com/gaming/frostpunk-how-to-change-the-difficulty-setting
- https://dotesports.com/frostpunk/news/can-you-change-the-difficulty-in-frostpunk-2
- http://crytivo.com/en/hotel-magnate-news/update-7-v0-8-7-experiences-moods-requests-bankruptcy-amp-more
- https://www.pcgamesn.com/hotel-architect/steam-management-game
- https://www.noobfeed.com/reviews/hotel-architect-review
- https://wildgamestudio.itch.io/grand-hotel-tycoon
- https://overbaked.studio/blog/what-makes-a-management-sim-fun
- https://overbaked.studio/blog/management-simulation-game-tips
- https://www.gamedeveloper.com/design/the-art-of-the-spiral-failure-cascades-in-simulation-games
- http://gamedesign.gg/articles/simulation-game-design
