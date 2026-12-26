# Overnight Visual & UI Polish Notes

Completed autonomous 4-pass overhaul on `hotelium` while away. All Unity captures and the Windows x64 standalone build succeeded with **0 compiler errors** and **0 build warnings**.

## Summary of Changes

### Pass 1 — 3D Assets, Architecture & Lighting
- **URP Rendering (`Unity/Assets/Hotelium/Editor/UrpSetupUtility.cs`)**:
  - Enabled `ScreenSpaceAmbientOcclusion` (DepthNormals, Intensity `0.48`, Radius `0.36`).
  - Upgraded directional shadows to `2048px`, `4` cascades, `High` soft shadows.
  - Tuned ACES VolumeProfile (`saturation -8`, `contrast +6`, `bloom 0.18`, `vignette 0.14`, `postExposure +0.06`).
- **PBR Materials & Asset Pipeline (`Unity/Assets/Hotelium/Editor/HoteliumAssetSetupUtility.cs`)**:
  - Built 10 URP PBR materials from CC0 ambientCG & Poly Haven sets (`WoodFloor`, `LobbyMarble`, `CorridorCarpet`, `StaffCarpet`, `InteriorPlaster`, `ExteriorBrick`, `ExteriorConcrete`, `Asphalt`, `Sidewalk`, `LotConcrete`).
  - Converted `glTFast` shader graphs directly to `Universal Render Pipeline/Lit` and stripped Godot `*-colonly` helper meshes (eliminating all magenta boxes).
  - Normalized **43+ prefabs** under `Unity/Assets/Resources/Visuals/`:
    - **Characters (MIT, Microsoft Rocketbox)**: 10 rigged Humanoid avatars (compacted from ~1.07 GB raw TGAs down to ~54 MB total) + 10 core animations + shared `HoteliumCharacterAnimator.controller`.
    - **Vehicles (CC0, Grab3D)**: `TaxiPrefab`, `CarSedan`, `CarSuv`, `CarCompact`, `CarHatchback`.
    - **Furniture (Greanapple Interior Kit v1)**: `BedDouble`, `Sofa3Seat`, `Armchair`, `CoffeeTable`, `Bookshelf`, `FloorLamp`, `Rug`, `DiningTable`, `DiningChair`, `OfficeDesk`, `OfficeChair`, `Fridge`, `KitchenCounter`, `DoorInterior`, `WindowFramed`.
    - **Furniture Mega Pack – Free (`dlgames`)**: pruned unused categories (`1,738.3 MB` -> `106.9 MB`, saved `1,631.4 MB`, verified `0` cross-folder texture references). Built `FmpBedSingle`, `FmpBedKing`, `FmpNightstand`, `FmpWardrobe`, `FmpCabinet`, `FmpStove`, `FmpFridge`, `FmpKitchenSink`, `FmpMicrowave`.
    - **NYC City & Street Props (Greanapple Downtown City Kit)**: 7 buildings (`BldgApartments5st`, `BldgBank3st`, `BldgCorner4st`, `BldgShopBrick2st/3st/6st`, `BldgShopStone4st`) + `StreetTree`, `Streetlight`, `Bench`, `TrashCan`, `FireHydrant`, `BusStop`, `ParkingMeter`, `StreetSign`.
- **World View Upgrades**:
  - `RoomBlockView.cs`: `1.18m` walls, warm painted plaster interiors, real Greanapple & `Fmp*` furniture across all 5 room types, `BedDouble` rotated 180° (headboard flush against north wall), sleek `KitchenCounter`, soft feathered dust decals (replaced rectangular quads), slimmer `0.12m` warning beacon, crisp dark-walnut framed windows (`WindowFramed` was recessed inside wall thickness so restored protruding walnut mullions + glowing dusk glass).
  - `DoorView.cs`: wired real Greanapple oak `DoorInterior` prefab over connectivity threshold.
  - `ExteriorEnvironmentBuilder.cs`: replaced neon grass & red/white awning with urban concrete plane, NYC brick/concrete buildings with `DayNightController`-registered glowing evening windows, modern matte-charcoal/brass `HOTEL` marquee, real leaf-cluster street trees in concrete pits, **organic alpha-clipped planter shrubs** (zero smooth green spheres), benches clear of planters, trash cans, parking meters, hydrant, street sign, bus stop, zebra crosswalk, and 4 parked 1990s CC0 cars.
  - `TaxiShuttleView.cs`, `AgentProxyView.cs`, `GuestProxyView.cs`: wired real taxi & Humanoid Rocketbox characters with procedural fallbacks.
  - `IsometricCameraController.cs`: tightened default perspective FOV to `32°` for grounded architectural depth.

### Pass 2 — Visual Verification & Critique Loop
- Verified `0` magenta materials, `0` T-poses, natural Rocketbox idle poses, grounded shadows, clean hair alpha-cutout, and warm evening lighting.
- Caught and fixed: `glTFast` `*-colonly` boxes, `BedDouble` 180° rotation, `FmpKitchenSink` -> `KitchenCounter`, `Bench`/planter overlap, `WindowFramed` Z-depth burial, and `ExteriorEnvironmentBuilder` local variable shadow (`mats` -> `rMats`).

### Pass 3 — Live UI Bug Fixes
- `Unity/Assets/Hotelium/Presentation/UI/RoomInspectorPanel.cs`: raised inspector panel height (`480f` -> `548f`), tightened spacing (`4f`), capped `ShopScroll` layout (`minHeight 88f, prefHeight 132f`), and set explicit footer row heights (`SaveTemplateRow` `28f`, `Actions` `30f`) so bottom shop items no longer overlap footer buttons.
- `Unity/Assets/Hotelium/Presentation/UI/FinancePanel.cs`: rebuilt `RangeCapsule` (`7d` / `14d` / `30d`) with a clean pill container (`128f` width, `flexWidth 1f` equal pills) so `14d`/`30d` no longer clip or overflow past the right drawer edge.
- `Unity/Assets/Hotelium/Presentation/UI/LiveSidebarView.cs`: upgraded `ACTIVE TASKS` empty state from faint dark text to a subtle `BgCardAlt` card (`"All caught up — hotel running smoothly."`).

### Pass 4 — Build & Verification
- **Unity Captures (`HoteliumAssetSetupUtility.RebuildVisualsAndCapture`)**: `EXIT_CODE=0` (14s).
  - [01_gameplay_ne.png](file:///c:/Users/emre/Documents/GitHub/hotelium/Unity/Assets/Captures/01_gameplay_ne.png)
  - [03_closeup.png](file:///c:/Users/emre/Documents/GitHub/hotelium/Unity/Assets/Captures/03_closeup.png)
  - [04_evening.png](file:///c:/Users/emre/Documents/GitHub/hotelium/Unity/Assets/Captures/04_evening.png)
  - [05_characters_check.png](file:///c:/Users/emre/Documents/GitHub/hotelium/Unity/Assets/Captures/05_characters_check.png)
  - [06_showcase_day.png](file:///c:/Users/emre/Documents/GitHub/hotelium/Unity/Assets/Captures/06_showcase_day.png)
  - [07_showcase_closeup.png](file:///c:/Users/emre/Documents/GitHub/hotelium/Unity/Assets/Captures/07_showcase_closeup.png)
  - [08_showcase_evening.png](file:///c:/Users/emre/Documents/GitHub/hotelium/Unity/Assets/Captures/08_showcase_evening.png)
- **Windows x64 Standalone Build (`WindowsBuildUtility.BuildWindows`)**: **SUCCEEDED** (`0` warnings, `118.2s`, `548,959,450` bytes) -> `Unity/Builds/Windows/Hotelium.exe`.
- **Attribution**: Updated [CREDITS.md](file:///c:/Users/emre/Documents/GitHub/hotelium/CREDITS.md) for Rocketbox (MIT), ambientCG (CC0), Poly Haven (CC0), Grab3D (CC0), Greanapple Games (Royalty-free), CrazyDrPants (CC BY 4.0), and dlgames (Asset Store EULA).
- **`.NET` Unit Tests (`dotnet test Hotelium.sln --no-restore`)**: `dotnet` hung with zero output inside sandbox (both with and without `--no-restore`); cancelled cleanly. Zero edits were made to `src/` or `tests/`. Run `dotnet test Hotelium.sln --no-restore` directly in your terminal to confirm.

## Questions / Decisions for Morning Review
1. **Unused Backup Asset**: Keep or delete `Unity/Assets/ThirdParty/StreetProps/Street Props Pack.fbx` (`42.6 MB`, CC BY 4.0)? It is currently unused because Greanapple Downtown City Kit already provides matching benches, trash cans, fire hydrant, bus stop, parking meters, streetlights, and street signs.
2. **Housekeeper Uniform**: Right now housekeepers reuse Rocketbox `Chef_Female_01` / `Business_Female_02`. Want a custom teal/navy uniform texture repaint on one Rocketbox avatar?
3. **Exterior Roof / Multi-Story Shell**: Want a toggleable roof + brick exterior hotel shell when zoomed far out (like *Big Ambitions*)?
4. **Live Playtest**: Launch `Unity/Builds/Windows/Hotelium.exe` (or Play Mode in Unity) and verify:
   - `RoomInspectorPanel` shop scroll + footer spacing (zero overlap).
   - `FinancePanel` `7d` / `14d` / `30d` pills aligned inside right drawer edge.
   - `LiveSidebarView` empty-state card readability.
   - Real Rocketbox staff/guest animations & door scale across a multi-room hotel.
   - Note: `01_gameplay_ne.png` shows the starter 1-room lobby from `Main.unity` demo seed, whereas `06`–`08_showcase_*.png` render a multi-room preview of every room type, furniture piece, character, and evening lighting.
5. **Cleanup Note**: `Unity/Assets/ThirdParty/VinishDev/` holds empty subfolders from the earlier probe; safe to delete anytime.
