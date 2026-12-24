# Guest AI: Emergent Stories & Reviews — Research for Hotelium

Scope: guest simulation (traits, needs, satisfaction), undercover critics / VIPs / star inspections, grounded review generation from stay events, and emergent incidents with recovery. Sourced from public web research (numbered refs → source list); C# patterns are recommendations for Hotelium.

---

## 1. Guest traits, need hierarchies & satisfaction drivers

- **Needs-based action selection** [1]: agents hold competing needs; the world holds objects that satisfy needs at some cost; action = pick the object that most reduces the dominant need, weighted by distance. The Sims borrows Maslow, but a hotel game should pick its own context-specific motivation set.
- **RollerCoaster Tycoon loop** [2,3]: guests carry *happiness* and a *happiness target*; happiness drifts toward the target each tick; the target is recomputed from per-guest tolerances (intensity, price sensitivity). Rejected experiences create named "thoughts".
- **Concrete stat sets** (OpenRCT2-derived) [3]: happiness, energy, hunger, thirst, toilet, nausea + tolerances, money. Low energy → slow walking, propensity to leave; overfull nausea → incident lowering rating until cleaned.
- **Planet Coaster "guest brain"** [4]: facilities are *goals*; the brain weighs needs against goals, filtered by group taste and distance, re-judging while walking.
- **Hotel-tycoon personas** [5,6]: *Grand Hotel Tycoon* archetypes — Budget Traveller, Standard, Luxury Seeker, Family, High Roller, Wellness Seeker — with distinct wants/spending; player tunes nightly mix via targeting sliders. *Hotel Magnate* models "Expectations" (stay goals driving the review) and "Requests" (fix-it-within-time; failure → negative Experience).
- **Trait × mood × behavior layering** is manageable even as a mod [7]: ~11 traits, 14 moods, 13 behavior states per guest.
- **MMORPG Tycoon 2** [7]: abstract needs *decay* when satisfied, not one-shot reset.

### C# patterns

```csharp
// Need stocks with drift + satisfaction-driven decay [1,2,7]
public sealed class GuestNeeds {
    public NeedStock Rest;         // satisfied by bed quality
    public NeedStock Cleanliness;  // by housekeeping cadence
    public NeedStock Food;         // by restaurant / room service
    public NeedStock Social;       // by concierge talk, events
    public NeedStock Novelty;      // by unused amenities
}

// Persona = sampled trait vector, not an enum, so guests are unique
public readonly record struct GuestTraits(
    int Patience, int PriceSensitivity, int CleanlinessExpectancy,
    int SocialNeed, int Adventurousness, int Foodie);

// RCT happiness-target drift: events recompute the target; each tick nudge
// current toward it. Event-driven but smoothed — gives staff time to react.
public void TickGuest(Guest g, float dt) {
    foreach (var n in g.Needs.All) n.Drift(dt);
    g.Happiness += (g.RecomputeHappinessTarget() - g.Happiness)
                   * g.Responsiveness * dt;
}

// Expectations: a small legible per-booking goal list; review weight is
// dominated by fulfillment, incidents are modifiers (Hotel Magnate) [6].
public sealed class StayExpectation {
    public ExpectationKind Kind; // SpaVisit, FineDinner, EarlyCheckin...
    public bool Fulfilled;
    public int ReviewWeight;
}

// Goal brain: score = needPressure * taste / distance; re-judge while walking [4].
public IGoal SelectGoal(Guest g, WorldGrid grid) { ... }
```

**Recommendation:** few needs (4–6), rich traits (sampled vectors, 6–10 dimensions). The target/drift split makes satisfaction changes attributable to specific events — which is what makes reviews feel fair.

---

## 2. Undercover critics, VIPs & hotel star inspections

- **AAA Diamond inspections** are unscheduled and objective-scored. AAA contrasts with stars: "Star reviews are subjective opinions… Diamonds hold hotels to a standard" [8,9].
- **Forbes Travel Guide / SLH** inspectors grade "up to 900 objective standards", testing every touchpoint in one stay — reservation call, dining, bar, pool — plus trap requests (forgotten toiletry, jacket pressing) [10,11].
- **Coyle Hospitality** uses part-time ordinary guests as inspectors (~4/property/year) [12].
- **Star systems formally include mystery guesting**: Germany's Hotelstars Union (2025–2030) awards 5 points (criterion 232) for a documented third-party inspection; Austria requires quality evidence for 3S–5S via an official Mystery Guest Pool. Inspections begin *before arrival* (reservation call is scored) [13,14].
- **Stay-stage checklists**: booking → check-in → room → turndown → requests/concierge → dining → pool/spa → departure & bill → follow-up. A request is judged on: acknowledged? timed? delivered on time? owned end-to-end? [15].
- **In games**: *Hotel Architect*'s critic grants or removes the star, which unlocks new areas; *Grand Hotel Tycoon* uses named VIPs: "impress them for a win condition, disappoint them and the run ends early" [5,16].

### C# patterns

```csharp
// Inspector = GuestAgent with hidden persona; reuse the normal guest
// pipeline, only the evaluation differs.
public sealed class InspectorPersona : GuestPersona {
    public InspectorTier Tier;   // MagazineCritic, DiamondAuditor, BrandVip
    public ChecklistPhase[] Checkpoints;
}

public enum ChecklistPhase {
    ReservationCall,  // scored BEFORE arrival
    ArrivalCheckIn,   // speed, greeting, room-assignment accuracy
    RoomQuality,      // cleanliness, linen, amenities
    TrapRequests,     // toiletry / laundry rush / late checkout probes
    Dining,           // restaurant + room service + bar
    HousekeepingTurn, // turndown / midday clean responsiveness
    DepartureAndBill, // billing accuracy, farewell, follow-up
}

// Scored observations, not opinions: each checkpoint emits an observation
// linked back to the simulated event that caused it, so inspection results
// are deterministic and "why did I lose the star?" is answerable.
public readonly record struct InspectionObservation(
    ChecklistPhase Phase, CheckItem Item,
    ObservedOutcome Outcome,   // Passed / Degraded / Failed
    int Severity,              // 1..5, drives star impact
    StayEventId EvidenceEvent);

// Star award = objective gates + service quality weighting (Diamond model) [9].
public StarRating Evaluate(InspectorRun run) {
    var gates = run.Observations.Count(o => o.Outcome == ObservedOutcome.Failed
                                            && o.Severity >= 4);
    return StarRating.Compute(gates, WeightedServiceQuality(run.Observations));
}

// VIPs: named arrivals, elevated Expectations, scenario consequence hook [5].
public interface IVipOutcomeHandler {
    void OnVipImpressed(VipGuest v);
    void OnVipDisappointed(VipGuest v);
}
```

**Recommendation:** run inspectors through the *same* guest simulation so the player can't game them separately; every scored checkpoint must point at a real event ID.

---

## 3. Grounded review generators from real stay events (no hallucinated text)

- **Established pipeline**: event logs → filter for *significant* events → semantic/grammar encoding → surface realization. Done for years without LLMs:
  - *Bardic* (AIIDE): game logs → logic-based story → discourse plan → text realizer [17].
  - *Prom Week*: play traces → semantic encodings → surface realizer [17].
  - *Chroniqueur* (FDG): simulation-based, "events are causal, not randomly picked"; generative descriptions from authorable grammars [18].
  - *Amorphous Interpretations* (2025): sifts logs for significant events → grammar → quality-diversity search [18].
- **LLM variants keep world state authoritative**: CHI 2023 maps knowledge-graph elements onto templates via CFG, LLM only for fluent dialogue retaining graph elements; *WhatELSE* generates plots as executable action sequences first; *PANGeA* validates free-form output against the narrative [19].
- **Genre precedent**: Hotel Magnate reviews come from actual stay experiences ("I had a great meal", "My bed wasn't high enough quality") [6].
- **No-hallucination rule**: generator may only reference entities/times/outcomes in the event log; unfilled slots are dropped, never invented.

### C# patterns

```csharp
// 1. Every stay emits typed, attributable events — single source of truth.
public readonly record struct StayEvent(
    StayEventId Id, GuestId GuestId,
    StayEventKind Kind,  // CheckInDelay, NoHotWater, MealExcellent,
                         // ToiletNotFound, RoomDirty...
    double Salience,     // signed -5..+5
    object[] Payload,    // room, staff, amenity ids, timestamps
    TimeSpan AtStayTime);

// 2. Salience filter: reviews see top-K salient events.
public IEnumerable<StayEvent> SelectSalient(IReadOnlyList<StayEvent> log, int k) {...}

// 3. Grammar realization: kind -> template variants with slot fillers
//    from payload; skip a clause if a slot can't be filled.
public sealed class ReviewSentenceGrammar {
    public string Realize(StayEvent e, GuestVoice voice) {...}
}

// 4. Voice layer: guest traits pick template variants and vocabulary
//    register, so two guests with the same event leave different reviews.

// 5. Score and prose are decoupled: rating = f(need deltas, expectation
//    fulfillment, incident severities); text is evidence for the score.

// 6. LLM add-on: validate output against allowed entity IDs (PANGeA).
public interface IReviewValidator {
    bool Validate(GeneratedReview r, IReadOnlySet<StayEventId> allowed);
}
```

**Recommendation:** ship the deterministic grammar generator first (Hotel Magnate proves it in-genre); review sentences are a projection of the stay's event log.

---

## 4. Emergent incidents & recovery mechanics

- **2003 Northeast blackout study** [20]: hotels averaged ~16h without power; ~90% lost A/C and guestroom lighting; elevators, phones, hot water and bathrooms affected in 2/3; check-in computers, cooking, refrigeration and key encoders failed. Dissatisfaction came almost entirely from *facility failures*, not staff interaction; empathetic staff recovered most hotels, sometimes achieving the **service recovery paradox**.
- **Recovery speed** [21]: joint recovery within **30 minutes** had the greatest positive effect; 30-min beat 2-hour across three strategies.
- **Compensation thresholds** [21]: the paradox emerges at ~**80% of the price paid**; <42% insufficient; >116% is overcompensation.
- **Whose recovery counts** [22]: an *unaffiliated* recovering firm is rated higher; tangible goodwill beats a bare apology.
- **Cascading failure design** (EMCE: City Blackout) [23]: a *cascade board* of failure domains (power → water → heating → communications…) with explicit dependency rules; restoration propagates by adjacency. Sim-game studies: escalation depends more on *early-response quality* than on the initial disruption [23].
- **Genre incident menus** [5]: *Grand Hotel Tycoon* fires 8 mid-night incidents (burst pipes, locked-out guests, kitchen fires, noise complaints) via Night Report cards; weather changes spawn rates and *breakdown risk*; an Emergency Generator cuts stormy breakdown risk 60%.
- **Demand-side events**: festivals/seasonal spikes are standard tycoon knobs; combine with guest-targeting sliders.

### C# patterns

```csharp
// 1. Incident = timed entity with countdown + recovery contract.
public sealed class Incident {
    public IncidentKind Kind;      // PowerOutage, NoHotWater, Noise,
    public InfrastructureNode Node;// Overbooking, FestivalSurge, Fire...
    public TimeSpan TimeToEscalate;// ~30 game-min window (research)
    public RecoveryAction[] KnownRecoveries;
    public EscalationTier Escalation; // unhandled -> severity grows
}

// 2. Dependency graph, not isolated incidents: PowerOutage cascades to
//    Elevators, HotWater, Refrigeration, KeyEncoders, Locks [20]. EMCE
//    pattern: explicit edges + adjacency-ordered restoration (generator
//    first, then floors) [23].
public sealed class InfrastructureGraph {
    public IReadOnlyList<DependencyEdge> Edges;
    public void PropagateFailure(InfrastructureNode source, FailureSeed seed);
}

// 3. Research-calibrated resolution [21]: resolve within 30 game-minutes
//    => satisfaction floor preserved; severe failure: ~80% room-rate
//    compensation triggers paradox; <40% insufficient, >115% wasted.
public RecoveryOutcome Resolve(Incident i, RecoveryAction a, TimeSinceDetected t) {...}

// 4. Paradox hook: a well-recovered severe incident can END with higher
//    delight than a flawless stay, but only if the guest SAW effort (staff
//    time, compensation). Bonus multiplier on the event score, never free.

// 5. World-event scheduler: festivals, weather, booking surges are
//    data-driven CalendarEvents that raise demand, raise breakdown risk,
//    and create scarcity incidents (overbooking when bookings > rooms).

// 6. Night Report: unresolved incidents become resolution cards — proven
//    in-genre UI; doubles as the away-time digest.
```

**Recommendation:** an explicit dependency graph with escalation timers turns "power out" from nuisance into a systemic, readable puzzle; tune windows/compensation with the 30-min / 80% findings.

---

## 5. Cross-cutting summary

| System | Core model | Key numbers |
|---|---|---|
| Guest AI | need stocks + sampled trait vectors + happiness-target drift | 4–6 needs, 6–10 traits |
| Reviews | event-log projection through grammar templates | top-K salient events |
| Inspectors | same guest sim, hidden persona, scored checkpoint trace | 7 stay-stage checkpoints |
| Incidents | dependency-graph cascade + escalation window | 30-min window; 80% comp → paradox |
| VIPs | named arrivals, elevated expectations, scenario hooks | win/fail consequence |

**Sources:**
1. https://robert.zubek.net/publications/Needs-based-AI-draft.pdf
2. https://arxiv.org/pdf/2105.04342 · https://simgrammar.com/mechanic/crowd-preferences/
3. https://github.com/tilework-tech/opencoaster/blob/main/docs/mechanics/guests.md
4. https://github.com/depuschm/procedural-generation-guidelines/blob/main/examples/planet-coaster/README.md
5. https://wildgamestudio.itch.io/grand-hotel-tycoon
6. https://hotel-magnate.com/blog/2022/10/19/update-7-v0-8-7-experiences-moods-requests-bankruptcy-more
7. https://github.com/StixsmasterHD4k/guest-personality-expander · https://blog.mmorpgtycoon.com/post/aisystems
8. https://aaa.com/diamonds
9. https://newsroom.aaa.com/wp-content/uploads/2019/06/diamond_rating_guidelines_lodging.pdf
10. https://nymag.com/intelligencer/article/what-its-like-to-be-an-undercover-luxury-hotel-inspector.html
11. https://www.newyorker.com/business/currency/a-persnickety-spy-for-luxury-hotels
12. https://www.businessinsider.com/how-secret-shopper-firm-coyle-hospitality-reviews-luxury-hotels-2022-7
13. https://www.eingecheckt.de/en/mystery-guesting-hotel-stars
14. https://www.eingecheckt.de/en/what-is-a-mystery-guest-hotel
15. https://thepatronmeasure.com/guides/hotel-mystery-shopper-checklist
16. http://vgtimes.com/game-reviews/155992-hotel-architect-review.html
17. https://cdn.aaai.org/ojs/12987/12987-52-16504-1-2-20201228.pdf (Bardic) · http://pcgworkshop.com/archive/antoun2015generating.pdf (Prom Week)
18. https://dl.acm.org/doi/fullHtml/10.1145/3555858.3555909 (Chroniqueur) · https://ceur-ws.org/Vol-4090/paper14.pdf (Amorphous)
19. https://dl.acm.org/doi/full/10.1145/3544548.3581441 · https://arxiv.org/html/2502.18641 · https://ojs.aaai.org/index.php/AIIDE/article/download/31876/34043
20. https://ecommons.cornell.edu/server/api/core/bitstreams/b3b164ab-41d0-4b5f-9ef7-7db0f7b94431/content · https://www.tandfonline.com/doi/full/10.1300/J150v14n02_03
21. https://www.sciencedirect.com/science/article/abs/pii/S1447677018302912 · https://www.emerald.com/jstp/article/32/7/1/255019/Where-service-recovery-meets-its-paradox
22. https://www.polyu.edu.hk/shtm/news-and-events/news/2023/20230217_getting-back-on-track_service-recovery-in-a-networked-world
23. https://www.captrs.org/publications/papers/2026-08-iaem-bulletin-captrs-article-dpgn4g0c.pdf (EMCE) · http://critis2019.on.liu.se/papers/Tuesday-24-sep-afternoon/Mitigating_escalation_of_cascading_effects_of_a_payment_disruption_across_other_CI.pdf