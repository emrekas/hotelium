# Procedural Audio & Game Feel — Research Report

Research for Hotelium audio direction. Four questions:
(1) satisfying build/demolish/cash/bell/UI SFX, (2) ambient hotel-lobby and city
soundscapes, (3) preventing audio fatigue at 2x–4x game speed, (4) procedural
synthesis in Unity + squash/stretch/particle timing. All findings carry source
URLs; each section ends with concrete Hotelium recipes.

---

## 1. Satisfying interaction SFX (build / demolish / cash / bell / UI)

### What the evidence says

**Feedback must be immediate and rewarding.** In Empires & Allies'
click-to-collect flow, the building visually "greys out" instantly, a work
sound plays per building type, and rewards land the moment the progress bar
fills. Two rules from that teardown are directly reusable:

- Sound should mostly play as a *positive reward* for the click — not on
  neutral expiry.
- Escalating combo/streak states should *raise pitch* to increase tension.
  Source: https://www.gamedeveloper.com/design/clicking-and-rewards-in-empires-and-allies

**One-frame animations need one-frame sounds.** The Unpacking team notes the
pick-up animation is a single frame, so any "slow" sound feels laggy —
everything was kept tight, short and punchy. Material-interaction sounds were
picked via a rock-paper-scissors scheme that chose the *softest* material as
the winner, and a Wwise dynamic-shake system tracked mouse speed to decide
whether a sound played soft (slow drag = quiet jingle) or aggressive
(flinging the piggy bank = clattering coins).
Source: https://www.gamedeveloper.com/marketing/auditory-tales-from-the-making-of-zen-puzzler-unpacking

**A canonical city-builder SFX palette exists.** Reference shapes: a soft
thump + short bright chime for placing a building (<0.5 s); three quick
hammer taps for construction in progress (~1 s); a rising three-note bell
chime for build-complete (~1 s); filtered noise + low thuds for demolish
(~1 s); a gravelly brush click for laying road (<250 ms); a cascading set of
bright coin clinks for tax/collect (~550 ms).
Source: https://aigamedev.ai/sounds/city-builder-sound-effects

**HexMatch's SFX-01 doc is a masterclass in constraint-based design.** Notable
decisions worth stealing:

- `deny` is "a palm flat on the ledger — two muted knocks a minor second
  apart. Deliberately not a buzzer."
- `demolish` is a 220 ms crumble with three splinters in it.
- `coin` is two coins touching, then the shimmer of the second.
- `star` (victory point) is the *only* sound allowed to ring with a long tail —
  scarcity of long sounds keeps the mix clean.
- No fail horn; defeat is a soft pad under a descending, muted cadence.
- Every sound has a defined frequency signature (e.g. `build` = heavy crate
  set down 98→68 Hz, dust, brass latch; `pave` = trowel ring at 1.18/1.76 kHz).
  Source: https://github.com/rumcan/HexMatch/blob/main/docs/SFX-01-ui-sound.md

**UI sounds should be tactile and diegetic.** Terraformers made every button
sound like a real tactile button (typewriters, light switches) with mild sci-fi
layering, and kept them *reactive* — player-driven feedback instead of many
notification sounds interrupting the player.
Source: https://sonicmindsagency.com/work/asteroid-lab-terraformers

**Consonance = positive, ascending = success.** Harmonically consonant tonal
sounds read as positive; inharmonic sounds read as negative; ascending motion
evokes success/opening. A single button press can even be modularized into
separate press / release / cancel assets.
Source: https://www.audiokinetic.com/en/blog/approaching-ui-audio-ui-design-perspective-2

**Micro-tuning tricks with outsized payoff.** A professional UI-sound writeup:
a 6 dB bell cut at 6 kHz dulls the transient and leaves headroom for dialogue
above it; the "back" action was tuned *down 18 cents* against "accept" so
going backwards sits slightly lower than going forwards — "nobody notices
that consciously, everybody feels it."
Source: https://duskosound.com/how-ui-sounds-are-made

**Pitch-rising combos.** Semitone steps (multiplier ≈ 1.06^N) are the natural
unit for rising sequences; random pitch shifts on every play reduce
repetitiveness and improve feel.
Source: https://www.gamedeveloper.com/audio/the-power-of-pitch-shifting

### Hotelium recipes

| Cue | Recipe | Timing |
|---|---|---|
| Place room/furniture | Soft low thump (90→70 Hz) + bright short chime | <450 ms total |
| Build in progress | 3 quick light hammer taps, slight round-robin | ~1 s, loopable |
| Build complete | Rising 3-note bell (C–E–G or equivalent), consonant | ~1 s, never overlaps itself |
| Demolish | 220 ms filtered-noise crumble + 3 debris splinters + low thud | ≤300 ms |
| Cash collected | 2–3 coin clinks + shimmer tail | ~550 ms, pitch rises +1 semitone per combo step (cap ~6 steps) |
| Bell / doorbell / arrival | Single small bell, long tail — the *only* long-tail cue in the family | 1 shot per event |
| Deny (can't place) | Two muted knocks a minor second apart — no buzzers | <250 ms |
| UI press/release | Tactile typewriter/light-switch source + subtle confirm tone; press and release are separate assets | instant on same frame |
| Back/cancel | Same family tuned −15 to −20 cents lower than "confirm" | — |

Global rule: every interactive sound is trimmed to zero leading silence and
must trigger on the *same frame* as the action.

---

## 2. Ambient hotel-lobby & city soundscapes

### What the evidence says

**Three-tier ambience = aural depth of field.** *Prototype* split its city
ambience into background (distant quadraphonic bed), midground (grouped
layers: pedestrians, vehicles) and foreground (individual honks, dialogue).
The blending from foreground to background prevents any single sound from
standing out awkwardly.
Sources: https://www.gamedeveloper.com/audio/dynamic-game-audio-ambience-bringing-i-prototype-i-s-new-york-city-to-life and
https://www.gamedeveloper.com/game-platforms/feature-dynamic-game-audio-ambience-bringing-i-prototype-i-s-new-york-city-to-life

**Ambience must not mask gameplay.** The LA Noire / Banner Saga audio
director: focus first on *spacing and timing* between sound occurrences, then
EQ the frequencies. Keep some descriptive sounds — if nothing pops out, the
reverb has nothing to bloom on, and the space reads as flat. Every sound
should be at the right distance, right level, right frequency.
Source: https://www.gamedeveloper.com/audio/creating-ambient-audio-for-la-noire-the-banner-saga

**Layer types (bed / texture / events).** A convincing environment is built
from a continuous *bed* (stable, few recognizable one-offs, easy to loop), a
*texture* layer (specific details — ventilation, distant city wash), and
sparse *events*. Every layer needs a purpose so you can prune when the mix
gets crowded. Avoid stacking layers with overlapping frequency content (3
low-frequency wind layers = mud); EQ or choose different spectral zones.
Sources: https://sfxmaker.org/blog/how-to-create-ambient-background-sound-effects-game-scenes.html and
https://www.gameaudiolearning.com/knowledgebase/how-to-make-ambiences-for-games

**Wwise ambience system structure.** 2D stereo beds sit underneath everything
("never any total silence"), with 3D zones/volumes layered on top. Individual
layers should lean subtle — practically silent files with a few creaks are
fine.
Source: https://www.audiokinetic.com/en/blog/designing-ambience-systems-in-wwise

**City streets specifically.** Traffic is the foundation: near vehicles with
Doppler, mid-distance texture, distant scale; rails/trams anchor the era.
Pedestrian detail (footsteps by surface, vendor voices) scales with time of
day. In games: region-based crossfades between zones, speed-based traffic
density, occlusion/obstruction behind walls.
Sources: https://audioscene.org/article/designing-urban-ambience-bringing-city-streets-to-life-in-audio-projects and
https://www.paradoxinteractive.com/games/vampire-the-masquerade-bloodlines-2/news/dev-diary-sounds-of-seattle

**Hotel-specific sound design.** Hotel sound consultancies plan per-zone
acoustics (lobby = calm, even coverage over hard surfaces; lounge = warmer),
set music/levels by time of day, and note that a short melodic loop or sudden
level changes fatigue staff over long shifts — ambience must be designed for
*hours*, not minutes. Moderate background sound actually makes conversation
easier (privacy in an open volume).
Sources: https://www.soundscapedesigner.jp/post/hotel-sound-environment-design and
https://sonicdesignstudios.com/insights/designing-sound-for-hotels-beyond-background-music

### Hotelium recipes

**Lobby bed (always on, −18 to −22 LUFS under SFX):**
- Bed: HVAC hum + room tone, no melodic content, seamless 60–120 s loop with
  crossfaded tail.
- Texture: muffled guest murmur (unintelligible), occasional trolley/closet
  wheel, elevator chime at most every ~30–60 s.
- Keep the whole bed sparse: if a detail pulls attention from gameplay twice
  in a minute, lower its level or reduce its rate.

**City bed (exterior views, menu, map):**
- Tier 1 (background): distant traffic wash + faint wind.
- Tier 2 (midground): pedestrian footstep groups, one tram/honk every 10–20 s.
- Tier 3 (foreground, rare): individual car door slam, siren pass with
  Doppler — max 1 concurrent.
- Crossfade beds by zone (lobby ↔ street ↔ roof) over 1–2 s; apply occlusion
  LPF (≈1.5 kHz) when camera is inside vs. outside.

**Time-of-day rule:** shift bed content, not just volume — morning (birds,
delivery trucks), evening (livelier lobby murmur), night (quieter street,
hum-dominated lobby). This is the cheapest fatigue-killer: the loop never
feels identical twice.

---

## 3. Preventing audio fatigue at 2x–4x speed

### What the evidence says

At high game speed the same cues fire 2–4x more often per real second; every
technique below is drawn from sources that deal with exactly this failure
mode (spam, repetition, comb filtering, clipping).

**Voice caps + cooldown + gain-stealing are the core trio.** Cap each sound
at 3–4 simultaneous copies, steal the oldest, ignore retriggers within ~50 ms,
and play each new copy ~2 dB quieter per copy already playing (FMOD terms:
max instances, stealing, cooldown).
Source: https://aigamedev.ai/tutorials/game-audio-mixing

**Auto-battler voice table** (directly applicable to Hotelium's guest/staff
event density at 4x):

| Sound type | Voices | Cooldown | Why |
|---|---|---|---|
| Ordinary event hit | 3–4 | 40–80 ms | Most frequent, least informative |
| Secondary/faint layer | 2–3 | 50–100 ms | Often a faint layer |
| Critical/important | 2 | 100–150 ms | Should stand out |
| Death/loss event | 2 | 100 ms | Information player cares about |
| Key milestone | 1–2 | none | Always plays, takes priority |

Higher priority steals the voice of the quietest/oldest lower-priority sound.
Source: https://bgm.cotorano.com/blog/auto-battler-audio-many-hits-noise

**Different rules for different event shapes.** Short transients (clicks,
taps) need a brief cooldown or small overlap cap, and rejecting a *new*
instance is often better than cutting off a playing one. Long tails
(explosions, chimes) need simultaneous-instance limits or importance-based
replacement.
Source: https://sfxmaker.org/blog/how-to-implement-sound-prioritization-and-voice-limiting-in-games.html

**Reference-project voice budget:** global cap of ~24 live effect sounds;
per-key minimum gaps (an alert at most 1/second, a big boom at most 1/8 s);
choke (a new swing stops the previous swing of the same layer); other players'
sounds at ~0.7x; never even start sounds beyond audible range.
Source: https://github.com/lihfolk-cy/v2-vault/blob/main/LihFolk%20Vault%20V2/07%20Lighting%20VFX%20and%20Audio/Spatial%20Audio%20and%20Mixing.md

**Pitch/gain jitter parameters:** detune ±C cents → pitch `2^(c/1200)`, gain
`10^(d/20)`; voices stay ≤40 cents (beyond ~60 the "speaker" seems to change
size), impacts/footsteps take up to 100 cents. Round-robin with a no-repeat
window k: take pool `N = ceil(3*r) + 1` clamped to 3–8 for a cue firing r
times/sec. Minimum gap measured in *game time* so behavior is stable under a
faster clock.
Source: https://gamecrew.ai/techniques/unity/sound-variation-pools

**Round-robin + tiny pitch jitter is the single biggest anti-repetition win:**
`source.pitch = Random.Range(0.95f, 1.05f)` plus 1–2 dB volume wobble; for
streaks, *raise* pitch a step each time instead (player hears progress, not
repetition).
Sources: https://gamesfx.dev/guides/stop-repetitive-sound-effects and
https://comfyengine.org/blog/game-audio-basics

**Ducking:** drop music/ambience bus ~6–10 dB over 50 ms when a key cue or
line plays, recover over 300–500 ms. Classic Wwise example: ramp everything
but VO to −9 dB over 500 ms, recover over 1000 ms. Scripted bus tweening is
often easier to tune than sidechain compressors.
Sources: https://www.gamedeveloper.com/audio/the-power-of-pitch-shifting (pitch section),
https://www.gamedeveloper.com/audio/game-audio-theory-ducking,
https://aigamedev.ai/tutorials/game-audio-mixing

**Voice/VO cooldowns:** Wwise voice design lists cooldowns as the standard
mechanism to stop barks spamming, plus dialogue management so characters never
speak over themselves; contextual + performed variation hide repetition.
Source: https://www.audiokinetic.com/en/blog/a-speed-run-through-the-world-of-voice-design

**Layered variation instead of more samples:** Stars Reach's excavator uses 7
layers × ~20 variants each = 1.28 billion combinations, "so your brain
doesn't stick on the exact sameness."
Source: https://starsreach.com/stars-reach-audio-insights-part-two

### Hotelium recipes (2x–4x mode)

1. **Speed-aware cooldown scaling:** when game speed > 1x, multiply every
   per-cue cooldown by the speed factor (40 ms cooldown at 1x → 160 ms at
   4x) — or equivalently measure gaps in game time, never wall time.
2. **Voice budget:** global live-voice cap 24; per-cue caps from the
   auto-battler table above (checkout chime 2, guest arrival 3, ambient one-shot
   1). Steal oldest when full.
3. **Choke groups:** "room complete" chimes choke each other; a new one
   cancels the previous tail.
4. **Jitter:** pitch ±5% on everything except VO/bell (±40 cents max); gain
   ±1.5 dB; new copies −2 dB per active copy.
5. **Ducking:** any priority cue (star guest arrival, milestone, upgrade
   complete) ducks ambience+music −8 dB in 50 ms, back over 400 ms.
6. **Streak escalation:** cash/coin pitch climbs +1 semitone per step,
   capped at +6, reset after 3 s idle.
7. **Long-tail audit:** at 4x, count how many long-tail cues can fire in 1 s;
   keep that number ≤ 3.

---

## 4. Procedural audio in Unity + squash/stretch/particle timing

### What the evidence says

**Unity has no built-in synth API, but `AudioClip.SetData(float[])` accepts
raw samples** — enough for any waveform. A full procedural footstep example
uses three chains: contact transient (white noise × exponential envelope,
0–2 ms attack, 15–25 ms decay), resonant body (surface-specific freq/Q/decay:
grass 800 Hz/Q0.7, wood 180 Hz/Q4, metal 350 Hz/Q8), and a material-specific
tail — with pitch `Random.Range(0.94, 1.06)` baked into generation, so every
fire is a *new waveform*, not a resampled recording.
Source: https://sfxmaker.org/blog/how-to-create-procedural-footstep-sounds-with-code.html

**Real-time synthesis options in Unity:**
- `OnAudioFilterRead` — an access window on the audio stream; the right hook
  for constant procedural streams (the URALi library: envelope, granular, FM,
  additive synths, waveshaper, LFO, noise; aliasing had to be addressed).
  Source: https://www.dafx.de/paper-archive/2023/DAFx23_paper_71.pdf
- **usfxr** (sfxr port) — real-time retro SFX synthesis from short parameter
  strings, editor + runtime, no audio assets stored. Good for UI blips,
  pickups, coins. Source: https://github.com/Argzero/usfxr
- **CsoundUnity** — full Csound middleware; C#-controllable AudioSource
  objects, runtime synthesis driven by gameplay data.
  Source: https://rorywalsh.github.io/CsoundUnity
- **Unity 6.3 AudioPipeline** (`IGeneratorDefinition`) — Burst-compiled
  generators (sine etc.) for chiptune/procedural SE; confirmed to avoid the
  CPU spikes of naive per-sample C# generation.
  Source: https://qiita.com/Cova8bitdot/items/07bf2e0f7ab6fa029e82

**Animation-driven synthesis:** exposing DSP params as MonoBehaviours lets
animation curves drive them directly (e.g. a flame whose noise/cutoff/gain
follow the animation). The general principle: *tightly link animation to
sound so they are always perfectly in sync.*
Source: https://mcvuk.com/development-news/procedural-audio-with-unity

**Granular synthesis for speed-scrubbing:** Wwise Soundseed Grain + RTPC lets
the game engine "scrub" through a sound by driving grain Position 0→1 over an
arbitrary duration — the pattern to copy for time-stretched/pitch-stable
sounds at 2x–4x.
Source: https://www.audiokinetic.com/en/blog/temporal-flexibility-with-soundseed-grain

**Squash & stretch in Unity (game-feel reference):** stretch along movement
on jump, squash on landing; preserve volume via inverse scaling
(`xz = 1/sqrt(y)`); animate the *visual child*, never the collider object;
duration ~0.18 s; amounts 0.15–0.35 for cartoon, subtler for realistic. Two
governing rules: feedback must start on the same frame as input, and feedback
must scale with importance (if everything shakes, nothing feels special).
Source: https://devforgeunity.com/unity-game-feel-juice

**Audio-visual sync:** a sound feels right when its first transient lands on
the frame the action happens (foot hits floor). Trim leading silence, then
trigger from the animation itself via Unity Animation Events.
Source: https://spritefy.com/blog/matching-sfx-to-visual-assets

**Audio completes the visual:** with springs/outlines/squash already in place,
"your brain already has ideas about what it wants to hear" — small whooshes on
cursor enter/exit, plops on drop, clear production-finish noises complete the
loop.
Source: https://onewinter.net/2026/04/19/fun-with-game-juice

### Hotelium recipes

**Synthesis plan (Unity):**
- UI blips/coins/clicks → usfxr-style parametric synth (tiny footprint,
  infinite variation via parameter jitter).
- Room/place/demolish thumps → offline-generated via `AudioClip.SetData`
  with per-fire noise seeds (transient 0–2 ms + 60–90 Hz sine thump +
  20 ms decay), 3 recorded variants × ±5% pitch is enough.
- Ambient beds → recorded/looped samples (procedural loops fatigue the ear
  less when they're *textural*; keep one procedural layer, e.g. a
  `OnAudioFilterRead` HVAC hum with slow LFO, if CPU budget allows).
- If adopting Unity 6.3 AudioPipeline, move any per-sample C# generation
  behind Burst-compiled `IGeneratorDefinition` processors.

**Juice timing spec (per interaction):**

| Frame | Event |
|---|---|
| 0 | Input → sound triggers same frame (trimmed clip); squash/stretch starts on visual child |
| 0–120 ms | Stretch up (amount 0.25, `xz = 1/sqrt(y)`) |
| 120–180 ms | Settle/squash on "land" (amount −0.3) |
| 180 ms | Secondary SFX if any (chime, coin) — transient on the settle frame |
| 180–400 ms | Particle burst (dust/sparkle) spawned at squash frame, not input frame |

Rules: one squash/stretch tween per object at a time (cancel-and-restart);
particle count scales with event importance; never animate the collider.

**Speed-stability:** all timing above is expressed in *game seconds*; at 2x–4x
the same curves compress but the audio min-gap logic (section 3) prevents the
compressed stream from turning into noise.

---

## Source index

1. https://www.gamedeveloper.com/design/clicking-and-rewards-in-empires-and-allies
2. https://aigamedev.ai/sounds/city-builder-sound-effects
3. https://github.com/rumcan/HexMatch/blob/main/docs/SFX-01-ui-sound.md
4. https://onewinter.net/2026/04/19/fun-with-game-juice
5. https://www.gamedeveloper.com/marketing/auditory-tales-from-the-making-of-zen-puzzler-unpacking
6. https://www.audiokinetic.com/en/blog/approaching-ui-audio-ui-design-perspective-2
7. https://starsreach.com/stars-reach-audio-insights-part-two
8. https://www.factorio.com/blog/post/fff-396
9. https://duskosound.com/how-ui-sounds-are-made
10. https://sonicmindsagency.com/work/asteroid-lab-terraformers
11. https://www.soundscapedesigner.jp/post/hotel-sound-environment-design
12. https://audioscene.org/article/designing-urban-ambience-bringing-city-streets-to-life-in-audio-projects
13. https://www.gamedeveloper.com/audio/creating-ambient-audio-for-la-noire-the-banner-saga
14. https://www.gamedeveloper.com/audio/dynamic-game-audio-ambience-bringing-i-prototype-i-s-new-york-city-to-life
15. https://sfxmaker.org/blog/how-to-create-ambient-background-sound-effects-game-scenes.html
16. https://www.gameaudiolearning.com/knowledgebase/how-to-make-ambiences-for-games
17. https://www.paradoxinteractive.com/games/vampire-the-masquerade-bloodlines-2/news/dev-diary-sounds-of-seattle
18. https://sonicdesignstudios.com/insights/designing-sound-for-hotels-beyond-background-music
19. https://www.audiokinetic.com/en/blog/designing-ambience-systems-in-wwise
20. https://aigamedev.ai/tutorials/game-audio-mixing
21. https://gamecrew.ai/techniques/unity/sound-variation-pools
22. https://comfyengine.org/blog/game-audio-basics
23. https://gamesfx.dev/guides/stop-repetitive-sound-effects
24. https://www.gamedeveloper.com/audio/the-power-of-pitch-shifting
25. https://sfxmaker.org/blog/how-to-implement-sound-prioritization-and-voice-limiting-in-games.html
26. https://bgm.cotorano.com/blog/auto-battler-audio-many-hits-noise
27. https://github.com/lihfolk-cy/v2-vault/blob/main/LihFolk%20Vault%20V2/07%20Lighting%20VFX%20and%20Audio/Spatial%20Audio%20and%20Mixing.md
28. https://www.gamedeveloper.com/audio/game-audio-theory-ducking
29. https://www.audiokinetic.com/en/blog/a-speed-run-through-the-world-of-voice-design
30. https://sfxmaker.org/blog/how-to-create-procedural-footstep-sounds-with-code.html
31. https://www.dafx.de/paper-archive/2023/DAFx23_paper_71.pdf
32. https://github.com/Argzero/usfxr
33. https://mcvuk.com/development-news/procedural-audio-with-unity
34. https://qiita.com/Cova8bitdot/items/07bf2e0f7ab6fa029e82
35. https://rorywalsh.github.io/CsoundUnity
36. https://www.audiokinetic.com/en/blog/temporal-flexibility-with-soundseed-grain
37. https://devforgeunity.com/unity-game-feel-juice
38. https://spritefy.com/blog/matching-sfx-to-visual-assets

*Research date: 2026-12-24. No local files were read or modified for this report.*