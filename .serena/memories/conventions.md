# Conventions & Gotchas

## C# / .NET
- `src/` rules (`mem:tech_stack`): no C# 10+ syntax (`file`-scoped ns, `global using`, `required`, collection exprs, raw strings).
- `IsExternalInit.cs` (`Hotelium.Domain/Common/`) enables `init`.
- Config JSON models (`BalanceConfig`, `ChallengeConfig`, `CalendarConfig`): parameterless ctors + public setters.
- `decimal` money, int minutes/days, PCG32 RNG.
- New persisted state: update `SimulationSnapshot`, `SimulationStateHasher`, `SaveDtos`, `SavePayloadMapper` together.
- Apaleo OAuth: `SendExplicitScopes = false` (avoids `HTTP 400 invalid_scope`).

## Unity & Presentation
- No obsolete CS0618 APIs: `FindAnyObjectByType<T>()`, `FindObjectsByType<T>()` (no `FindObjectsSortMode`), no `Camera.useOcclusionCulling`.
- Shader stripping: keep 4 templates in `Unity/Assets/Resources/Materials/` (`HoteliumLitOpaque`, `HoteliumLitEmissive`, `HoteliumLitTransparent`, `HoteliumUnlitTransparent`) + `URP/Lit`, `URP/Unlit`, `URP/Particles/Unlit`, `Skybox/Procedural`, `UI/Default` in `GraphicsSettings.asset` `m_AlwaysIncludedShaders`. `RoomPalette` clones templates (never `Sprites/Default` fallback for opaque 3D).
- Fonts: `UiTheme.IsFontUsable(Font)` checks glyph advance; `VerticalWrapMode.Overflow` on tight HUD text.
- Cutaway walls: camera yaw dot-product (`WallDuckDotThreshold`, min `0.32f`), no radius pop/`SetActive(false)`. Pause-safe anims: `Time.unscaledDeltaTime`.
- Never commit `Unity/Assets/Captures/`, `.solomd-sync/`, `Unity/Builds/` (creds: `mem:core`).
