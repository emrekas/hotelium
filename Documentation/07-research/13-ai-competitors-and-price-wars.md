# AI Competitors & Price Wars — Research for Hotelium

Research notes (5 focused web searches) on how rival hotels/competitors work in management
tycoon games, market-share elasticity models, price-war dynamics, reputation/staff
poaching, and player counter-strategies. Sources are linked inline; no local files were
consulted.

---

## 1. Rival archetypes

Three archetypes recur across the genre and map cleanly onto hotel competition:

### Budget Undercutter
- Cheap cost basis, low quality, aggressive pricing. In *Big Ambitions*, minor rivals and
  special rivals "price manipulate" by cutting prices below market value to pull customers;
  the player must match or lose demand
  (https://steamcommunity.com/games/1331550/announcements/detail/4152954628630933321).
- Real-world analogue: hotels discounting relative to the competitive set gain occupancy
  but *lose* RevPAR — undercutters win share while burning margin
  (https://ecommons.cornell.edu/entities/publication/255fe223-b2c3-42fb-a752-ae284cc6dfb3).

### Boutique Quality Rival
- High reputation, differentiated amenities, premium pricing. In *Hotel Magnate*,
  reputation becomes famous for specific things (parties, business excellence, fitness)
  and attracts matching guest types
  (https://steamdb.info/patchnotes/11457015). In *Grand Hotel Tycoon*, reviews drive
  reputation, which drives demand; overpricing hurts reviews
  (https://wildgamestudio.itch.io/grand-hotel-tycoon).
- Research analogue: hotels that charge *above* their competitive set get lower occupancy
  but higher RevPAR — quality rivals thrive without winning share
  (https://journals.sagepub.com/doi/10.1177/1938965509338550).

### Corporate Chain
- Deep pockets, multi-property, mergers and strategy changes. *Capitalism Lab* exposes
  explicit knobs: `AI Expansion Aggressiveness`, `AI Pricing Aggressiveness`,
  `AI Expertise Level`, `AI Friendly Merger`, `AI May Change Strategy`
  (https://www.capitalismlab.com/scripts/script-competitors).
- Chain/independent hotels are empirically interdependent in price decisions
  (https://www.sciencedirect.com/science/article/pii/S026151771830061X).
- Historically, *Capitalism* (1995) let players set rival competence and managerial style
  from aggressive to conservative; being bought out was a loss condition
  (https://simgrammar.com/mechanic/rival-firms/).

**Design note:** give each archetype a distinct goal function — undercutter maximizes
share, quality rival maximizes RevPAR/price premium, chain maximizes portfolio scale and
may attempt mergers/buyouts of the player (see *Mad Games Tycoon 2*, where you can buy
rivals or have them buy you: https://gamehypes.com/news/company-acquisitions).

---

## 2. Visible rival actions & player counterplays

### Rival actions observed in the genre
| Action | Example game | Notes |
|---|---|---|
| Price manipulation / targeted undercut | Big Ambitions | Rivals cut below market value; player must match or lose customers (Steam EA 0.5 notes) |
| Market manipulation (open competing store near you) | Big Ambitions | Similar stores lower demand for your category and cut customer flow |
| Rent refusal / property denial | Big Ambitions | Rival landlords can refuse to rent you a building |
| Employee poaching | Big Ambitions, Software Inc. | Rivals offer raises/bonuses; poaching can be mutual (Software Inc. lets you poach lead designers: https://swinc.net/) |
| Competitor buyouts / exclusives | Mad Games Tycoon 2 | Up to 100 competing companies; buy them, direct their output, or take their IPs and shut them down; console exclusivity incentives (Steam: https://store.steampowered.com/app/1342330) |
| Rate wars / stock-market attacks | Railroad Tycoon (1990) | Classic rival barons driving player out via rate wars (https://simgrammar.com/mechanic/rival-firms/) |

### Player counterplays
- **Targeted rate undercut (defensive match):** temporarily match or undercut until demand
  stabilizes, then gradually restore margin; automate with a pricing manager at scale —
  manual price wars don't survive more than two stores
  (https://www.bigambitionswiki.live/rivals).
- **Selective engagement:** don't panic-mirror every cut. Check your own numbers first:
  if flow is fine, do nothing; only cut when flow drops; use data (MarketInsider-style
  price/demand/provider tables) to decide whether matching is worth it
  (https://www.bigambitionswiki.live/rivals,
  https://bigambitionsguide.wiki/guides/rivals-guide,
  https://www.bigambitionshq.wiki/rivals-pricing-strategy).
- **Marketing & promotions over price cuts:** empirical hotel research finds managers rank
  sales promotion above tariff changes when reacting to new competition
  (https://www.sciencedirect.com/science/article/abs/pii/0278431986900198).
- **Loyalty perks as a poach shield:** employee satisfaction (training, demands, fitting
  roles) plus one-time bonus payouts makes staff almost never accept rival offers; a
  parallel design reserves ~40% of demand as "loyal-type" customers split by loyalty score,
  so steady pricing under undercutting pressure earns loyalty that protects share
  (https://www.bigambitionswiki.live/rivals,
  https://ahousedividedgame.com/wiki/brand-loyalty).
- **Amenities / quality as durable defense:** quality rivals escape price wars by
  differentiating on attributes rather than rates; over-reaction triggers wars,
  under-reaction bleeds demand
  (https://academic.oup.com/jrsssa/article/187/1/132/7233171,
  https://support.sas.com/resources/papers/proceedings12/379-2012.pdf).
- **Attack the flank:** open a cheap competing property in the rival's territory with your
  own low-cost supply chain; poach *their* staff (they replace with weaker ones);
  block them by pre-renting available properties
  (https://www.bigambitionswiki.live/rivals,
  https://steamcommunity.com/app/1331550/discussions/0/4357872216491604185).
- **Weaken then acquire:** attacks lower rival weekly income → business valuation falls →
  buy out cheaply. A controlled campaign beats a citywide war: your other properties fund
  the fight (https://bigambitionsgame.wiki/game-systems/beat-rivals,
  http://big-ambitions.com/wiki/guides/big-ambitions-how-to-beat-rivals).
- **Exclusives / contracts:** Mad Games Tycoon 2 lets AI accept financial incentives for
  console exclusives; the player can also direct subsidiary studios or cancel their
  projects — an in-game "exclusivity war" mechanic worth mirroring as OTA/contract
  exclusions in a hotel game (https://store.steampowered.com/app/1342330,
  https://store.steampowered.com/oldnews?appgroupname=Mad%20Games%20Tycoon%202&appids=1342330&feed=steam_community_announcements).

---

## 3. Market-share elasticity formula & fair rubber-banding

### Demand/market-share models in business simulations
The classic multiplicative model (from the ABSL simulation literature):

```
Demand_firm = IndustryDemand × (priceWeight_firm / Σ priceWeight) × (marketingWeight_firm / Σ marketingWeight)
```

- *Endurance* uses harmonic mean of competitor prices and min-quality for demand; price
  rises are instant while cuts are smoothed; market share = competitive price weight ×
  competitive marketing weight, normalized
  (https://absel-ojs-ttu.tdl.org/absel/article/download/291/257).
- Constant-elasticity price term: `d1 = p^(−α)`; diminishing-returns marketing:
  `d2 = ln(A + ς)` (https://swoba.hhs.se/hastba/papers/hastba2002_008.pdf).
- Elasticity calibration: pick two (price, elasticity) anchor points and solve constants
  for `Q = f(P, Pc, Y, M, R)`; non-price elasticities >1 imply runaway returns
  (https://absel-ojs-ttu.tdl.org/absel/article/download/2260/2229,
  https://absel-ojs-ttu.tdl.org/absel/article/download/1790/1759).
- Published elasticity ranges from business sims: firm-level price elasticity ≈ −0.85 to
  −6.0, marketing ≈ 0.05–1.5, R&D ≈ 0.05–1.02
  (https://absel-ojs-ttu.tdl.org/absel/article/download/523/492).
- Attractive hotel-specific model: multinomial logit / choice-based conjoint share
  functions — hotels with different attributes sustain different prices in equilibrium
  (https://sciencedirect.com/science/article/pii/S0261517715000837).

### Hotel price-war empirical anchors (for calibrating elasticity)
- Undercutting the comp set gains share but *not* RevPAR; holding rates yields higher
  RevPAR with lower occupancy — implies **local lodging demand is fairly price-inelastic**
  at the hotel level (https://journals.sagepub.com/doi/10.1177/1938965509338550,
  https://ecommons.cornell.edu/entities/publication/255fe223-b2c3-42fb-a752-ae284cc6dfb3).
- Smaller hotels follow price cuts of larger hotels; newer hotels discount when older
  competitors cut (asymmetric follower behavior):
  https://www.sciencedirect.com/science/article/pii/S026151771830061X.
- Best response is price-following with proportional undercutting, except when near
  sell-out (then raise price instead); non-busy days behave like Bertrand competition
  (https://economics.sas.upenn.edu/system/files/2018-04/hp_final_update.pdf).
- Reaction strength grows as the arrival date nears (1.5% early booking → 3.5%+
  last-minute) and decays geometrically with distance (agglomeration):
  https://academic.oup.com/jrsssa/article/187/1/132/7233171,
  https://www.sciencedirect.com/science/article/pii/S0261517718302632.

### Avoiding unfair rubber-banding
- Rubber-banding = dynamically adjusting AI to the player's performance to "keep things
  competitive." It can be legitimate when it *is* the product, but players read invisible
  catch-up as unfair (https://www.gamedeveloper.com/design/rubber-banding-as-a-design-requirement).
- Fair alternatives seen in the genre:
  - Expose competitor parameters to the player as *visible settings* (Capitalism Lab's
    `AI Pricing Aggressiveness`, `Competence of Local Competitors` — the AI is hard
    because the player chose so, not because it cheats:
    https://www.capitalismlab.com/scripts/script-competitors).
  - Make rivals *react* to player actions with published rules (Big Ambitions: player
    price cuts force neighborhood rivals to react; player opening similar stores cuts
    rival demand — symmetric, observable mechanics:
    https://steamcommunity.com/games/1331550/announcements/detail/4152954628630933321).
  - Let rivals win for *visible* reasons: they poach your staff, deny you rents, buy you
    out — the player can see the cause and the counterplay, which reads as fair
    (https://simgrammar.com/mechanic/rival-firms/).
  - Avoid hidden loyalty/difficulty meters that silently scale demand toward the leader;
    if loyalty exists, make its rules public (the A House Divided model makes the
    earn/lose rules explicit per turn:
    https://ahousedividedgame.com/wiki/brand-loyalty).

---

## 4. Suggested C# data structures & UI rival comparison card

```csharp
public enum RivalArchetype
{
    BudgetUndercutter,   // maximizes market share; cuts rates below comp set
    BoutiqueQuality,     // maximizes reputation & rate premium; avoids price wars
    CorporateChain       // maximizes portfolio; can merge, buy out, sign exclusives
}

public enum RivalActionKind
{
    TargetedRateUndercut,
    MarketingBlitz,
    CompetingPropertyOpened,
    RentDenial,
    StaffPoach,
    AmenityInvestment,
    ExclusiveContractSigned,
    BuyoutOffer
}

public enum CounterplayKind
{
    None,
    RateMatch,
    RateUndercut,
    HoldRatesAndDifferentiate,
    LoyaltyBoost,
    AmenityUpgrade,
    CounterMarketing,
    PoachBack,
    BuyOut
}

/// A single AI-run hotel competing in the market.
public sealed class Rival
{
    public string Id { get; init; } = "";
    public string Name { get; init; } = "";
    public RivalArchetype Archetype { get; set; }

    // Visible market state (player can inspect via comparison card)
    public int Stars { get; set; }              // 1..5 reputation
    public decimal Rate { get; set; }           // ADR
    public decimal Occupancy { get; set; }      // 0..1
    public decimal MarketShare { get; set; }    // 0..1
    public decimal MarketingBudget { get; set; }
    public int[] AmenityLevels { get; set; }

    // Behavior
    public decimal PricingAggressiveness { get; set; }   // 0..1
    public decimal ExpansionAggressiveness { get; set; } // 0..1
    public bool MayAttemptPoach { get; set; }
    public bool MayAttemptBuyout { get; set; }

    public IReadOnlyList<RivalAction> RecentActions { get; }
}

public sealed class RivalAction
{
    public RivalActionKind Kind { get; init; }
    public RivalSource Rival { get; init; } = null!;
    public int Turn { get; init; }
    public string TargetPropertyId { get; init; } = "";
    public decimal Magnitude { get; init; }      // e.g. % rate cut
    public string PublicDescription { get; init; } = ""; // shown in log/UI
}

/// Demand engine input: share = f(price weight, quality weight, marketing weight).
public sealed class MarketShareModel
{
    public decimal PriceElasticity { get; init; } = -2.2m;   // calibrate: -0.85..-6 typical
    public decimal MarketingElasticity { get; init; } = 0.3m;
    public decimal QualityElasticity { get; init; } = 0.3m;
    public decimal LoyalDemandReserve { get; init; } = 0.4m; // share immune to undercut

    public decimal ComputeShare(Rival r, PlayerHotel p, MarketContext ctx)
    {
        // multiplicative weights, normalized across all hotels (player + rivals)
        // price weight ~ r.Rate^-PriceElasticity, etc.; clamp to [0,1]
        throw new System.NotImplementedException();
    }
}

/// Rubber-band guard: difficulty comes from settings, never hidden catch-up.
public sealed class RivalDifficultySettings
{
    public int CompetitorCount { get; set; }
    public RivalArchetype[] ActiveArchetypes { get; set; } = Array.Empty<RivalArchetype>();
    public decimal PricingAggressiveness { get; set; }
    public bool MayChangeStrategy { get; set; }
    // All fields surfaced in the options UI so players see the rules.
}
```

### Rival comparison card (UI)
A compact card per rival, shown in a "Rivals" tab:

```
┌─────────────────────────────────────────────┐
│  THE GRAND MERIDIAN        [Corporate Chain]│
│  ★★★★★ Reputation 4.6    ADR $189           │
│  Occupancy 82%   Market share 24%   ↘ -3%   │
│  Amenities: Spa●●○  Gym●●●  Pool●○○          │
│  Aggression: Pricing ●●●○  Expansion ●●○○    │
│  Last move: Targeted rate undercut (-8%)     │
│  vs. you:  ADR $171 | Stars 4.4 | Share 19%  │
│  [ Counterplays: Rate match / Hold & diff. ] │
└─────────────────────────────────────────────┘
```

Rules for the card:
- Only show *observable* state (rate, stars, share, visible amenities, recent public
  actions) — mirrors Big Ambitions' Rivals app, which lists rival businesses, products,
  neighborhood and property ownership before you engage
  (http://big-ambitions.com/wiki/guides/big-ambitions-how-to-beat-rivals).
- Include a "vs. you" delta row so elasticity consequences (share up, RevPAR down) are
  visible — the empirical finding that undercutting wins occupancy but loses RevPAR is
  the player's key decision input
  (https://ecommons.cornell.edu/entities/publication/255fe223-b2c3-42fb-a752-ae284cc6dfb3).
- Action log entries must name the target and magnitude (targeted undercut on which
  property, which staff member is being poached), enabling the visible-cause/fair
  rubber-band pattern from §3.

---

## Key sources (all verified via search)

1. Big Ambitions Steam EA 0.5 "The Rivalry Begins" — rival attacks & counterattacks:
   https://steamcommunity.com/games/1331550/announcements/detail/4152954628630933321
2. Big Ambitions wiki — rivals, pricing wars, poaching defense:
   https://www.bigambitionswiki.live/rivals
3. Big Ambitions guide — how to beat rivals (controlled campaign):
   http://big-ambitions.com/wiki/guides/big-ambitions-how-to-beat-rivals
4. Big Ambitions player strategies thread (undercut-to-valuation strategy, rent blocking):
   https://steamcommunity.com/app/1331550/discussions/0/4357872216491604185
5. Mad Games Tycoon 2 Steam page (competitor buyouts, exclusives, up to 100 companies):
   https://store.steampowered.com/app/1342330
6. Mad Games Tycoon 2 — company acquisitions devlog:
   https://gamehypes.com/news/company-acquisitions
7. Capitalism Lab — competitor script settings (AI aggression, mergers, expertise):
   https://www.capitalismlab.com/scripts/script-competitors
8. SimGrammar — rival firms across Railroad Tycoon, Capitalism, Transport Tycoon:
   https://simgrammar.com/mechanic/rival-firms/
9. Endurance (ABSL) — multiplicative price/marketing weight market share model:
   https://absel-ojs-ttu.tdl.org/absel/article/download/291/257
10. "The anatomy of a business game" — constant-elasticity demand terms:
    http://swoba.hhs.se/hastba/papers/hastba2002_008.pdf
11. Non-price elasticities in business sims:
    https://absel-ojs-ttu.tdl.org/absel/article/download/2260/2229
12. Demand equations with product attributes (elasticity calibration):
    https://absel-ojs-ttu.tdl.org/absel/article/download/1790/1759
13. Published elasticity ranges across simulators:
    https://absel-ojs-ttu.tdl.org/absel/article/download/523/492
14. Enz et al. — high-rate hotels get higher RevPAR, lodging demand inelastic:
    https://journals.sagepub.com/doi/10.1177/1938965509338550
15. Cornell HFR — "Why Discounting Doesn't Work" (share vs. RevPAR trade-off):
    https://ecommons.cornell.edu/entities/publication/255fe223-b2c3-42fb-a752-ae284cc6dfb3
16. Competitive price interactions in lodging (size/age asymmetry, chain-independence):
    https://www.sciencedirect.com/science/article/pii/S026151771830061X
17. Hotel managers' reactions to new competition (promotion > tariff changes):
    https://www.sciencedirect.com/science/article/abs/pii/0278431986900198
18. Online accommodation competition networks (distance decay, last-minute reaction):
    https://www.sciencedirect.com/science/article/pii/S0261517718302632
19. Venice hotels competition networks (reaction strength vs. booking horizon):
    https://academic.oup.com/jrsssa/article/187/1/132/7233171
20. SAS paper — price wars: over- vs. under-reaction to competitor pricing:
    https://support.sas.com/resources/papers/proceedings12/379-2012.pdf
21. Penn — price-following with proportional undercutting; Bertrand on non-busy days:
    https://economics.sas.upenn.edu/system/files/2018-04/hp_final_update.pdf
22. Game-theoretic hotel pricing via conjoint/logit market share functions:
    https://sciencedirect.com/science/article/pii/S0261517715000837
23. Game Developer — rubber-banding as a design requirement:
    https://www.gamedeveloper.com/design/rubber-banding-as-a-design-requirement
24. A House Divided — transparent brand-loyalty rules (loyal demand reserve):
    https://ahousedividedgame.com/wiki/brand-loyalty
25. Software Inc. — staff poaching and simulated market:
    https://swinc.net/
26. Hotel Magnate — reputation types & attraction mechanics:
    https://steamdb.info/patchnotes/11457015
27. Grand Hotel Tycoon — reviews → reputation → demand loop:
    https://wildgamestudio.itch.io/grand-hotel-tycoon
28. Game Mechanic Compendium — ratings/reputation mechanics survey (RCT, Theme Hospital):
    https://compendium.tallmove.com/mechanics/operation-ratings