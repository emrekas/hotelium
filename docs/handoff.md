# Handoff: Main Menu & ESC Pause / Settings Menu

## Goal
Add a classic Main Menu on launch (over an orbiting 3D hotel diorama) and an in-game ESC Pause & Settings Menu in Unity uGUI matching Hotelium's Obsidian-Glass programmatic UI (`UiFactory`, `UiTheme`, `UiIcons`). No `.NET` (`src/` / `tests/`) changes needed.

## Done (Steps 1–7 of 7; visual screenshot pass remaining)
1. Added procedural 64x64 SDF `Settings` (gear) and `Menu` (bars) icons to `UiIcons.cs`.
2. Created `GameSettingsService.cs` (`PlayerPrefs`-backed Display, VSync, FPS, Quality, Camera Pan/Zoom/Ortho, Walls/Labels/Cutaway + Audio reset; skips Display overrides when CLI `-batchmode`/`-screen-*` flags are present).
3. Wired input blocking, menu orbit, settings hooks, and single-owner ESC dispatch across Camera, Overlay, SimulationHost, BuildToolController, and GameBootstrap.
4. Created `MainMenuView.cs` (left 410px Obsidian-Glass hero panel: Continue card when valid save exists, New Game, Load Game, Settings, Credits, Quit to Desktop + footer version/mute toggle over orbiting 3D diorama).
5. Created `PauseSettingsModal.cs` (dual-mode: `OpenAsPauseMenu` 900x600 with left Pause rail + right 4-tab Settings [Audio, Display, Gameplay, Controls] + Reset Defaults; `OpenAsSettingsOnly` 680x580 for Main Menu).
6. Updated `SaveLoadModal.cs`, `PropertyBrowserModal.cs`, `TopKpiBarView.cs`, `GameOverModal.cs`, and `HoteliumUiRoot.cs` (`_gameplayHudRoot`, single-priority `HandleEscapePressed`, pause/resume speed restore via `KpiSummaryDto.SimulationSpeed`, input blocking sync, toast/hotkey/GameOver suppression in Main Menu).
7. Installed .NET 10 LTS SDK (`10.0.405`), verified Serena C# LSP working, rebuilt `Main.unity` (`EXIT=0`, 0 errors/warnings), built Windows x64 `Hotelium.exe` (`108767647` bytes, `0` warnings), and smoke-launched `Hotelium.exe` with clean `player.log` (`RenderDiag` OK, `Inter-Regular`/`Inter-Bold` usable, 0 exceptions).

## Files Changed / Added
- `Unity/Assets/Hotelium/Presentation/UI/UiIcons.cs`
- `Unity/Assets/Hotelium/Presentation/Bootstrap/GameSettingsService.cs` *(new)*
- `Unity/Assets/Hotelium/Presentation/Camera/IsometricCameraController.cs`
- `Unity/Assets/Hotelium/Presentation/World/OverlayController.cs`
- `Unity/Assets/Hotelium/Presentation/Bootstrap/SimulationHost.cs`
- `Unity/Assets/Hotelium/Presentation/Build/BuildToolController.cs`
- `Unity/Assets/Hotelium/Presentation/Bootstrap/GameBootstrap.cs`
- `Unity/Assets/Hotelium/Presentation/UI/MainMenuView.cs` *(new)*
- `Unity/Assets/Hotelium/Presentation/UI/PauseSettingsModal.cs` *(new)*
- `Unity/Assets/Hotelium/Presentation/UI/SaveLoadModal.cs`
- `Unity/Assets/Hotelium/Presentation/UI/PropertyBrowserModal.cs`
- `Unity/Assets/Hotelium/Presentation/UI/TopKpiBarView.cs`
- `Unity/Assets/Hotelium/Presentation/UI/GameOverModal.cs`
- `Unity/Assets/Hotelium/Presentation/UI/HoteliumUiRoot.cs`
- `Unity/Assets/Hotelium/Scenes/Main.unity` *(rebuilt)*

## What's Left
- Visual/interactive check in `Hotelium.exe -screen-fullscreen 0 -screen-width 1600 -screen-height 900`: inspect Main Menu layout over the orbiting diorama, Continue/New/Load/Settings flows, Pause + 4-tab Settings modal layout, and Game Over `Main Menu` button.

## Notes
- `HoteliumAudioManager.EnsureInstance()` is `private` (`[RuntimeInitializeOnLoadMethod]`), so `MainMenuView` and `PauseSettingsModal` use `HoteliumAudioManager.Instance` with null checks (matching `TopKpiBarView`).
- `IGameApplicationService` has no `CurrentSpeed` property; `HoteliumUiRoot.OpenPauseMenu()` reads `Game.GetKpiSummary()?.SimulationSpeed`.
- Unity batchmode (`SceneSetupUtility.CreateMainScene`, `WindowsBuildUtility.BuildWindows`) must run outside the sandbox due to Unity Licensing IPC named pipe.
