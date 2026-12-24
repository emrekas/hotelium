# Conventions & Gotchas

## C# / .NET Core
- `src/` targets `netstandard2.1` + C# `9.0` with `TreatWarningsAsErrors=true`: no C# 10+ syntax (`file`-scoped namespaces, `global using`, `required`, collection expressions, raw strings).
- `IsExternalInit.cs` exists in `Hotelium.Domain/Common/` for `init` accessors.
- `BalanceConfig` / `ChallengeConfig` / `CalendarConfig` JSON models use parameterless constructors + public setters.
- Use `decimal` for money, integer game minutes/days for time, PCG32 streams for all randomness.
- Update `SimulationSnapshot`, `SimulationStateHasher`, `SaveDtos`, and `SavePayloadMapper` together whenever adding persisted simulation state.
- Apaleo OAuth uses `SendExplicitScopes = false` to avoid `HTTP 400 invalid_scope` on live sandbox.

## Unity 6000.7 & Presentation
- Avoid obsolete CS0618 APIs: use `FindAnyObjectByType<T>()` (never `FindFirstObjectByType`), `FindObjectsByType<T>()` (never `FindObjectsSortMode`), and never set `Camera.useOcclusionCulling`.
- Standalone shader stripping trap: `Main.unity` builds meshes procedurally at runtime, so keep 4 serialized template materials under `Unity/Assets/Resources/Materials/` (`HoteliumLitOpaque`, `HoteliumLitEmissive`, `HoteliumLitTransparent`, `HoteliumUnlitTransparent`) AND keep `URP/Lit`, `URP/Unlit`, `URP/Particles/Unlit`, `Skybox/Procedural`, `UI/Default` in `GraphicsSettings.asset` `m_AlwaysIncludedShaders`. `RoomPalette` must clone those templates — never silently fall back to `Sprites/Default` for opaque 3D meshes (`ZWrite Off` breaks depth sorting).
- Font guard: `UiTheme.IsFontUsable(Font)` verifies glyph advance via `RequestCharactersInTexture` + `GetCharacterInfo` before accepting `Resources.Load<Font>`, preventing blank UI if a `.ttf` is malformed. Set `VerticalWrapMode.Overflow` on tight HUD text so Inter ascenders never truncate.
- Cutaway walls use pure camera yaw dot-product (`WallDuckDotThreshold`, min scale `0.32f`) — no radius pop or `SetActive(false)` on walls. Pause-safe animations (`PlayBuildBounce`, camera, UI) use `Time.unscaledDeltaTime`.
- Do not commit `Unity/Assets/Captures/`, `.solomd-sync/`, `apaleo.local.json`, or `Unity/Builds/`.
