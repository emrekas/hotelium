# Unity 6 URP Visual Techniques for a Charming Low-Poly Isometric Tycoon Diorama

> Research notes for Hotelium: how to achieve the warm, readable, "charming miniature" look of games like **Mad Games Tycoon 2**, **Two Point Campus / Museum**, and the clean diorama framing of **Monument Valley**, using **Unity 6 + Universal Render Pipeline**.
>
> Every section below ends with a concrete Unity 6 URP recipe tuned for Hotelium (isometric tycoon, rooms, furniture, guest crowds). Sources are inline with URLs.

---

## 1. Cutaway Walls: Hiding / Transparency for Isometric Rooms

The single most important readability technique for a tycoon game. Two dominant approaches:

### 1.1 Wall "ducking" (scale-down) — preferred for tycoon games
Instead of fading walls to transparent, **shrink them to a stub** (The Sims approach). The wall stays fully opaque: no transparent sorting, no second material, no overdraw, and the floor plan still reads.

- An instanced wall is ducked by rewriting its matrix as `full * Scale(1, y, 1)`; the piece's pivot must sit at its base. A wall is only rewritten while its duck amount is changing.
- Lower every wall that hides the action **plus a 1–2 tile radius around it**, otherwise the opening jumps around as characters walk (jumping holes break the miniature illusion).
- Source: https://gamecrew.ai/techniques/unity/isometric-camera-wall-fade-light-pool and https://tilebasedworlds.com/tutorial/a-tilted-world/seeing-behind-walls

### 1.2 Dithered / stencil see-through walls
When you want a "ghost" look rather than ducking:

- **Stencil cutter**: a shader writes a stencil ID in a `Queue=Geometry-1` pass; two URP Renderer Features (a Cutter pass and a SeeThrough pass) then apply transparency only to walls marked in the stencil buffer. Walls stay opaque by default and flip via layer switching in a small C# script comparing camera/player position against wall collider bounds. Source: https://sstyles93.github.io/blogs/unitytips_wallcutter
- **Dithered cutout hole**: raycast camera→character each frame; walls hit get (screenPos, holeSize, falloff). The wall shader discards pixels inside a smoothstepped circle using a 4×4 Bayer threshold — no transparency, no sorting problems. Gotchas: (a) reset walls the ray stops hitting; (b) aim at the chest bone, not the feet pivot; (c) **the cut must run in every pass that writes depth (depth prepass + color pass) or SSAO/depth-priming will still see a solid wall inside the hole.** Source: https://vidar.games/posts/occlusion-cutout
- **Capsule SDF cutout** (glowing window through walls): stretch a capsule from camera to character chest; assign only to occluder materials (walls/pillars), keep the floor on a normal shader; pull the capsule end back by `radius` so back walls are never cut. Source: https://www.billthedev.com/lab/shader-dissolve-transition-urp-en
- Shader Graph alpha-clip wall cutout tutorial (opaque + Alpha Clip Threshold): https://danielilett.com/2021-03-19-tut5-15-wall-cutout

### Hotelium recipe
1. Group each room's 4 walls + roof under one `RoomCutaway` controller with colliders on all occluders.
2. Implement **ducking first** (scale Y to ~12% via smoothstep ease) because it is opaque-safe and works with GPU instancing; add a **dither ghost pass** later for "inspect room" zoom-in moments.
3. Walls that duck must pivot at their base; keep wall meshes instanced by material (see §8).
4. If using any dither/cutout shader, duplicate the clip logic into `DepthOnly` and `DepthNormals` passes — SSAO will otherwise punch through the hole as a solid wall.

---

## 2. Stylized Shading: URP Lit vs Toon / Cel

### 2.1 The decision
- **URP Lit (physically-based)** with careful albedo/roughness values reads best for the **Mad Games Tycoon 2 / Two Point** look: soft, rounded, toy-like. It keeps shadows, AO, and light probes working for free.
- **Full toon/cel shading** (hard light bands) suits Monument Valley-flavored flat art but fights SSAO ("skip AO on toon styles — it fights the bands") and makes soft contact shadows look wrong.
- Recommended for Hotelium: **URP Lit as the workhorse + a light "ramp-flavored" tint** (a subtle 2-band step mixed into diffuse) rather than full cel. Unity's own guidance: toon shaders ramp the output of a URP-compatible lighting model rather than replacing it wholesale. Source: https://unity.com/blog/engine-platform/12-recipes-for-popular-visual-effects-using-universal-render-pipeline

### 2.2 Toon implementation notes (if pursued)
- Shader Graph's **Lit target does lighting internally**, so toon = **Unlit graph with a Custom Function node** calling URP's `GetMainLight()` and stepping/ramping `N·L`. Received shadows need shadow keywords added to the graph. Source: https://devforgeunity.com/unity-toon-shader-outline-urp
- Ramp texture: small wide gradient, Clamp wrap, point filtering for razor bands (bilinear for painted looks). A gentle midtone band keeps curved low-poly forms readable. Test on assets at ramp edges — smooth normals hide jagged terminators better. Source: https://nhancestudio.com/articles/unity-shader-graph-toon-ramp
- Unity Toon Shader package (Built-in/URP/HDRP compatible, shadow + ramp maps + outline): https://github.com/Unity-Technologies/com.unity.toonshader
- Full from-scratch Unity 6 URP toon (ramp, shadows, specular, rim, inverted-hull outline): https://www.billthedev.com/lab/shader-toon-urp-en
- BotW-style stepped 3-band lighting reference: https://vidar.games/posts/toon-shader-botw
- Free URP toon shader with shadow receive, rim, inverted hull, SRP-batcher-compatible: https://scriptsforunity.com/shaders/toon-lit

### Hotelium recipe
- Keep **URP Lit** for architecture/furniture. Set material smoothness ~0.2–0.4, albedo slightly desaturated, no metallic except accent fixtures.
- If adding stylization, do it via **lighting + post** (§4) and a **subtle two-tone ambient** (§3.2), not a full toon shader — Two Point's charm comes from soft PBR-ish shading with saturated palette, not cel bands.
- Any custom shader must be **SRP Batcher compatible** (CBUFFER layout) to survive the batching strategy in §8.

---

## 3. Shadows, AO, and Grounding

### 3.1 Shadows in URP 6
- URP Asset → Lighting → Shadows: **Soft Shadows** on. Quality: Low = 4 PCF taps (mobile), **Medium = 5×5 tent (default, desktop)**, High = 7×7. Source: https://docs.unity.com/en-us/engine/6000.7/manual/render-pipelines/universal-render-pipeline/urp-reference/universalrp-asset
- **Shadow Max Distance**: for a fixed isometric camera use a *small* distance (30–40 units) for crisp shadows; halving distance roughly doubles sharpness. Default 50 is too far for a diorama. Shadow resolution 2048 default; 2–4 cascades. Source: https://devforgeunity.com/unity-urp-shadows-not-showing-blurry/
- Depth/Slope bias + Normal Bias to kill acne on flat low-poly surfaces.

### 3.2 Ambient occlusion: GTAO is the default in URP 6.7
- Enable via **Screen Space Ambient Occlusion Renderer Feature** on the Universal Renderer + a **Screen Space Ambient Occlusion Volume Override** in a Global Volume. URP ignores a property until its checkbox is enabled; Intensity 0 / Radius 0 / Falloff 0 disables the effect. Source: https://docs.unity.com/en-us/engine/6000.7/manual/lighting-overview/lighting/shadows-in-urp/post-processing-ssao/add-ssao-renderer-feature-to-renderer
- **Modes**: SSAO (faster, noisier) vs **GTAO (default, more accurate contact shadows, less over-darkening)**. GTAO adds **Minimum Radius (Pixels)** so distant small props keep visible occlusion. Source: https://docs.unity.com/en-us/engine/6000.7/manual/lighting-overview/lighting/shadows-in-urp/post-processing-ssao/ambient-occlusion-modes
- Volume Override reference (Intensity default 0.4, Radius default 0.3 world units, Falloff Distance default 100, After Opaque for mobile tile-based, Direct Lighting Strength 0.25): https://docs.unity.com/en-us/engine/6000.7/manual/lighting-overview/lighting/shadows-in-urp/post-processing-ssao/ssao-renderer-feature-reference
- **Radius tuning by scene scale**: interiors 0.3–0.8 m; dioramas/corridors 0.6–1.2 m. "Radius doesn't make it more atmospheric, it makes it foggy" — if the image goes gray, suspect radius first, not intensity. Samples <8 = visible grain; 8–16 is the sweet spot. Prefer more samples over more bias; bias flattens real contact shadows. Source: https://xmohe.com/techie/special/unity-urp/09-urp-ssao-implementation-tradeoffs
- GTAO announcement (contact-shadow quality + temporal/spatial denoise): https://discussions.unity.com/t/preview-of-urp-ground-truth-ambient-occlusion-gtao/1724061

### 3.3 Ambient light is the "half everyone skips"
- Environment Lighting → **Gradient**: sky = cool tint from the palette, equator = neutral mid, ground = dark warm. This keeps shadow sides alive instead of dead gray and provides the "bounce" the ramp can't. Source: https://github.com/Unity-Technologies/unity-agent-plugin/blob/main/skills/using-unity/references/craft-game-floors/references/scene-lighting.md

### Hotelium recipe
- Renderer Feature: SSAO on, Mode **GTAO**, Intensity 0.4–0.6, Radius ~0.5 (room scale), Falloff ~40, Minimum Radius (Pixels) ~8 so tiny props still ground.
- Shadows: Max Distance 35, resolution 2048, Soft Medium (High on desktop-only builds), Normal Bias small.
- Gradient ambient: cool sky (#A8C4E0-ish), warm ground bounce; pair with §4 warm key light.

---

## 4. Warm/Cool Lighting, Color Grading, Bloom, Vignette

### 4.1 Key light rules (cozy diorama)
- One directional light, **warm-tinted from the palette** (e.g. toward `#FFF2DC` / `#FFE8C8`, never pure white), intensity ~1.1–1.3, elevation 35–50°, azimuth angled across the play axis so faces get light/shadow variation (never straight down, never straight behind camera). Soft shadows on, shadow distance sized to the playable space. Source: https://github.com/Unity-Technologies/unity-agent-plugin/blob/main/skills/using-unity/references/craft-game-floors/references/scene-lighting.md
- Rim/back light: a cool grazing light on subject edges reads beautifully when the key is warm; narrow spot, modest intensity, subtle not glowing. Source: https://www.helloworldv2.com/tutorials/beautiful-lighting-in-unity-urp-a-15-minute-checklist.html

### 4.2 Volume overrides baseline
| Override | Start value | Why |
|---|---|---|
| Tonemapping | **ACES** (Neutral for flat toon looks) | free depth and rolloff |
| Bloom | intensity 0.25–0.4, threshold 1.1 (HDR on) | glow on accents/pickups only |
| Vignette | 0.2–0.25 | frames the diorama |
| Color Adjustments | saturation +8, contrast +5 | counters engine-default flatness |

Source: scene-lighting.md (URL above). Tonemapping mode reference: https://docs.unity.com/en-us/engine/6000.7/manual/post-processing-and-full-screen-effects/urp/effect-list/tonemapping — **Neutral** when you want heavy grading without hue shifts; **ACES** for cinematic contrast; **Ag X** for a predictable neutral start. Bloom reference (Threshold default 0.9, Scatter, Tint, Clamp): https://docs.unity.com/en-us/engine/6000.7/manual/post-processing-and-full-screen-effects/urp/effect-list/bloom
- Grading toolkit: Color Adjustments (Post Exposure, Contrast, Color Filter, Hue Shift, Saturation) plus White Balance, Split Toning, Channel Mixer, Curves, LUTs. Warm-for-sunset / cool-for-night via Color Filter. Source: https://soft-rime.com/unity6-urp-post-processing-volume and helloworldv2.com checklist (URLs above).
- Warm interior mood: key `#FFE8C8` @ 1.15, elev 38°, ACES, bloom 0.3 @ 1.1, vignette 0.25, sat +8 / contrast +5, White Balance temp +10, faint palette-tinted fog for interior depth. (Per-mood table, scene-lighting.md.)
- Static diorama lighting workflow (tonemap → sky exposure → bloom to signal "how bright" the scene is): https://aubreypullman.com/static-diorama-lighting-with-unity

### Hotelium recipe
- Global Volume with: ACES tonemap, Bloom (thresh 1.1, intensity 0.3, scatter 0.6, warm tint), Vignette 0.22 rounded, Color Adjustments sat +8 / contrast +5, Split Toning warm highlights / cool shadows.
- Two-tier light rig: warm directional key + cool gradient ambient + optional cool rim spot on the currently-inspected room.
- Emissive materials (lamps, screens, signage) should be the *only* bloom sources — set their HDR intensity > 1.1 so bloom threshold stays selective.

---

## 5. Texturing: Palette Atlases, Vertex Colors, Procedurals

### 5.1 The palette-texture workflow (recommended)
For stylized low-poly, **stop painting textures**: use **one small palette texture shared by every asset**; UVs sit on flat color blocks and gradient strips; one material covers the whole scene. Setup takes minutes, recolors take seconds, imports cleanly into Unity. (Saved Pixel workflow: https://savedpixel.com/blog/texture-low-poly-game-assets-fast)

Key steps:
1. Author one 128×128 palette: horizontal strips of flat blocks (wood, stone, metal, foliage, skin…) + vertical gradient strips for shading flow.
2. Assign colors by **placing UV islands onto strips** (flat: shrink island into block; gradient: stretch island along the strip in the shading direction). Unwrap quality doesn't matter — only which block each face lands on. (Fulcrum method: https://gamedevelopment.tutsplus.com/articles/go-beyond-retro-pixel-art-with-flat-shaded-3d-in-unity--gamedev-12259)
3. **One material for everything** → batching: static/dynamic batching + SRP Batcher all work; whole environment = one texture bind. Verify with Frame Debugger: long runs of batched draws.

Unity-specific import settings: Max Size = palette size, **disable compression** (block compression bands small gradients), disable mipmaps or author padding between strips, Filter Mode **Point** (or bilinear — corners sample block centers safely). Sources: savedpixel.com (above), https://polymason.com/guides/flat-shading-unity, https://polymason.com/guides/low-poly-materials-unity

### 5.2 Vertex colors
- Unity's **Standard and Lit shaders ignore vertex colors** — you need a shader/graph that reads them (Shader Graph: Vertex Color node → Base Color). OBJ can't carry them; FBX/glTF can. Source: polymason.com/guides/low-poly-materials-unity (above).
- Precedent: *Dino Frontier* used a single 128×128 swatch texture for almost everything instead of vertex colors — better consistency, post-hoc recoloring, and mid-face multi-color transitions. https://discussions.unity.com/t/using-one-material-for-nearly-the-whole-world/682877
- Creative trick: pack per-face UV/coords into vertex colors to drive procedural noise aligned with faces. https://itooh.itch.io/sound-horizons/devlog/696127/devlog-9-shader-recipe-for-low-poly-mountains-in-unity

### 5.3 Atlases & batch caveats
- Texture atlases enable batching of static objects sharing atlas + material → fewer draw calls when CPU-bound. https://learn.unity.com/course/textures/tutorial/texture-atlases-7428?version=2019.4
- Atlas limits: max texture size, no UV tiling outside 0–1 unless computed in pixel shader, no classic texture streaming on atlases. https://discussions.unity.com/t/how-do-i-have-a-single-texture-for-every-object/923547

### Hotelium recipe
- One **Hotelium palette texture** (128–256px): blocks for wall paints, carpet variants, wood, metal, glass, foliage; gradients for shading flow on tall props.
- All hotel furniture/architecture prefabs share **one URP Lit material** with Point filtering, compression off, mipmaps off.
- Reserve a second material only for emissive/accent props (bloom sources).

---

## 6. Isometric Camera: Framing & FOV

- **Orthographic** removes perspective; "mostly useful for making isometric or 2D games." True iso games historically use ortho. Caveat: fog renders uniformly in ortho (post-perspective Z is used for fog depth). Sources: https://docs.unity.com/en-us/engine/6000.3/manual/cameras/overview, https://learn.unity.com/article/2d-in-unity-tech-art-essentials
- **Isometric framing**: raised diagonal angle; objects don't shrink with distance; player sees top + two sides — "suits games about managing, building, and directing" (strategy/city-building/simulation = tycoon genre fit). Source: https://unity.com/blog/video-game-camera-perspectives
- Perspective + low FOV (a common "faux-iso" trick): keep projection Perspective with FOV ~15–30° at long distance for a *slight* parallax that makes dioramas feel miniature (Monument Valley uses ortho; Mad Games Tycoon 2 and Two Point use near-ortho perspective). Unity FOV is vertical-axis, default 60°. Source: https://learn.unity.com/pathway/creative-core/unit/creative-core-cameras/tutorial/select-your-camera-projection-type
- Classic iso angles: rotate camera Y=45°, X≈30–35° (true iso 30°, "2:1" pixel-art style ≈ 26.57°); Two Point-type games use ~35–45° elevation.

### Hotelium recipe
- Start: Perspective camera, **FOV 20**, rotation (35°, 45°, 0), distance ~25–35 units, slight damped lead toward cursor. Ortho Size fallback if we want zero perspective.
- Keep FOV small so room proportions stay readable at all zoom levels; zoom = ortho size / camera distance interpolation.
- Culling: set camera far clip just past the diorama bounds; shadows Max Distance §3 matched to it.

---

## 7. Environmental Storytelling & Diorama Framing

- The isometric view + cutaway rooms already do 80% of the work: readable floor plans, props that imply narrative (room state, cleanliness, guest activity).
- Warm-cool contrast (§4) + selective bloom on emissives draws the eye to "what matters now" (task markers, dirty rooms, VIP guests).
- Vignette 0.2–0.25 "frames the action" like a museum display case — reinforces the *diorama* metaphor. (scene-lighting.md, helloworldv2 checklist, URLs above.)
- Faint palette-tinted fog inside long corridors adds depth without haze washing out the palette. (scene-lighting.md.)
- Prop density: palette-texture workflow (§5) makes hundreds of props nearly free, so over-detail the set with small story props (suitcases, room-service trays, arcade cabinets) — they are the Two Point charm engine.

### Hotelium recipe
- Budget: 1 hero accent light per room + emissive props; keep global bloom selective so player attention flows to interactive rooms.
- Add a subtle "display base" (thick ground slab with side walls painted in palette gradient) so the hotel reads as a collectible figurine on a shelf.

---

## 8. Performance: GPU Instancing, Batching, Crowds & Furniture

### 8.1 What Unity 6 URP actually recommends (2026 docs)
Draw-call optimization method matrix (URP): https://docs.unity.com/en-us/engine/6000.6/manual/analysis/graphics-performance-profiling/reduce-draw-calls/optimizing-draw-calls-choose-method

| Feature | URP recommendation |
|---|---|
| **SRP Batcher** | **Enable** (reduces render-state updates; needs compatible shaders) |
| **GPU Resident Drawer** | **Enable** (BatchRendererGroup + hardware instancing, multithreaded) |
| BatchRendererGroup API | Use GPU Resident Drawer instead, except advanced cases |
| GPU Instancing material checkbox | **Disable** (avoids extra shader variants — GPU Resident Drawer supersedes it) |
| Static batching | **Disable** (incompatible with BRG / GPU Resident Drawer) |

- GPU Resident Drawer setup: Forward+ path, compute-shader-capable APIs (not GLES3); set **BatchRendererGroup Variants = Keep All** in Shader Stripping; enable SRP Batcher in URP Asset; set **GPU Resident Drawer = Instanced Drawing**. Source: https://docs.unity3d.com/6000.3/Documentation/Manual/urp/gpu-resident-drawer.html
- GPU instancing basics (same mesh+material in one draw call; per-instance color via material properties; works on moving objects, unlike static batching): https://docs.unity.com/en-us/engine/6000.3/manual/analysis/graphics-performance-profiling/reduce-draw-calls/gpuinstancing/gpuinstancing and https://unity.com/blog/rendering-at-scale-efficient-strategies-for-massive-object-counts
- Backyard Baseball precedent: foliage GPU-instanced with per-tree color variation via material parameters. (unity.com scale blog, URL above.)
- SRP Batcher guidance: use as many materials as needed but restrict to a small number of compatible shaders (URP Lit/Unlit); material data stays persistent in GPU memory. https://unity.com/how-to/gpu-optimization

### 8.2 Crowds & furniture strategy for Hotelium
1. **Architecture + furniture**: palette-texture single material (§5) → SRP Batcher batches everything; with GPU Resident Drawer on, moving furniture/debris instances too.
2. **Guest crowds**: identical guest meshes share mesh+material → GPU instancing path. Per-guest variation (shirt color) via per-instance material property (instanced color) rather than new materials. Avoid `Renderer.enabled=false` per-frame hacks (churns batching); prefer ducking/cutout shaders (§1) which keep draws batched.
3. **Keep shader count tiny**: 1× URP Lit (props), 1× emissive accent, 1× cutaway wall shader. Every extra shader variant costs memory and breaks batching runs.
4. Verify with **Frame Debugger**: expect long batched draw runs once the shared material is in place (savedpixel.com) and GPU Resident Drawer reports instanced draws.

### Hotelium recipe (concrete)
- URP Asset: SRP Batcher ✔, GPU Resident Drawer = Instanced Drawing, Forward+ (desktop) / Forward (mobile fallback), shadows per §3.
- Renderer: SSAO Renderer Feature (GTAO) ✔ + any cutaway Renderer Features (§1).
- All static hotel geometry: mark static only if GPU Resident Drawer is off for that platform; otherwise rely on batching — do **not** enable static batching alongside BRG.
- Material list capped at 3 shaders; palette material shared scene-wide.

---

## 9. Quick-Start Checklist (Hotelium)

1. Camera: Perspective FOV 20, rot (35°,45°,0), damped follow. — §6
2. Light rig: warm key `#FFE8C8` 1.15 @ elev 38° + cool gradient ambient + cool rim. — §3.3, §4.1
3. Renderer: GTAO (intensity 0.5, radius 0.5), shadows 2048 / max 35 / soft medium. — §3
4. Volume: ACES, bloom 0.3@1.1 warm tint, vignette 0.22, sat +8 / contrast +5, split-tone warm/cool. — §4.2
5. Materials: one 128px palette texture, Point filter, no compression/mips, one URP Lit material; emissive accent material. — §5
6. Walls: ducking cutaway (scale-to-stub, radius 2 tiles) with instanced-matrix rewrite; dither pass later. — §1
7. Perf: SRP Batcher + GPU Resident Drawer instanced; static batching off; 3-shader cap; Frame Debugger check. — §8

## Source Index

- Wall ducking / cutaway: gamecrew.ai/techniques/unity/isometric-camera-wall-fade-light-pool · tilebasedworlds.com/tutorial/a-tilted-world/seeing-behind-walls
- See-through walls: sstyles93.github.io/blogs/unitytips_wallcutter · vidar.games/posts/occlusion-cutout · billthedev.com/lab/shader-dissolve-transition-urp-en · danielilett.com/2021-03-19-tut5-15-wall-cutout · chrisrolfs.com/public/hide-objects-blocking-player-view
- Toon shading: devforgeunity.com/unity-toon-shader-outline-urp · nhancestudio.com/articles/unity-shader-graph-toon-ramp · billthedev.com/lab/shader-toon-urp-en · vidar.games/posts/toon-shader-botw · scriptsforunity.com/shaders/toon-lit · github.com/Unity-Technologies/com.unity.toonshader · unity.com/blog/engine-platform/12-recipes-for-popular-visual-effects-using-universal-render-pipeline
- Shadows/AO: docs.unity.com URP manual (universalrp-asset, ssao pages 6000.6/6000.7) · devforgeunity.com/unity-urp-shadows-not-showing-blurry · xmohe.com URP SSAO tradeoffs · discussions.unity.com GTAO preview
- Lighting/post: github.com/Unity-Technologies/unity-agent-plugin scene-lighting.md · helloworldv2.com URP lighting checklist · aubreypullman.com/static-diorama-lighting-with-unity · docs.unity.com tonemapping/bloom references · soft-rime.com URP post-processing
- Texturing: savedpixel.com/blog/texture-low-poly-game-assets-fast · polymason.com/guides/flat-shading-unity · polymason.com/guides/low-poly-materials-unity · gamedevelopment.tutsplus.com flat-shaded-3d-in-unity · discussions.unity.com swatch-texture threads · learn.unity.com texture atlases
- Camera: docs.unity.com/en-us/engine/6000.3/manual/cameras/overview · unity.com/blog/video-game-camera-perspectives · learn.unity.com projection-type tutorial
- Perf/batching: docs.unity.com/en-us/engine/6000.6/.../optimizing-draw-calls-choose-method · docs.unity3d.com/6000.3 gpu-resident-drawer · docs.unity.com gpuinstancing · unity.com/blog/rendering-at-scale · unity.com/how-to/gpu-optimization
