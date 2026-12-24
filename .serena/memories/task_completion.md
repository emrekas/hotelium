# Task Completion Checklist

## `.NET` (`src/`, `tests/`, `config/`)
1. Run Release build with `--disable-build-servers -m:1 -nodeReuse:false -p:UseSharedCompilation=false` (must be `0` warnings, `0` errors).
2. Run Release tests with `--no-build --no-restore -m:1 -nodeReuse:false` (all non-live tests green).
3. Run `tools/sync-unity-libs.ps1 -Configuration Release -NoRestore -SkipBuild` (and copy `config/calendar.json` if touched) before Unity verification.

## Unity (`Unity/Assets/Hotelium/**`, `Resources/`, `Rendering/`)
1. Run `UrpSetupUtility.ConfigureUrpAndPostProcessing` if URP assets, `Resources/Materials/`, or `GraphicsSettings.asset` changed.
2. Run `SceneSetupUtility.CreateMainScene` (`-nographics`) — check log for exit `0`, zero `error CS`, zero `warning CS`, zero exceptions.
3. Run `ScreenshotCaptureUtility.CaptureGameplayFrames` (with GPU, no `-nographics`) when world/lighting/camera changed; inspect all 4 PNGs under `Unity/Assets/Captures/` (`01_gameplay_ne`, `02_gameplay_nw`, `03_closeup`, `04_evening`).
4. Run `WindowsBuildUtility.BuildWindows` (`-nographics`) — confirm `0` warnings and copy gitignored `apaleo.local.json` to `Unity/Builds/Windows/apaleo.local.json` if present.
5. **Mandatory standalone check** for UI, font, shader, or rendering changes: launch `Unity/Builds/Windows/Hotelium.exe -logFile <log> -screen-fullscreen 0 -screen-width 1600 -screen-height 900`, verify `RenderDiag` shows `Universal Render Pipeline/Lit` (not `Sprites/Default`), `UI Font resolved` shows `usable=True`, zero exceptions, and capture + visually inspect the actual live window pixels (Editor captures do not catch shader stripping or overlay Canvas layout bugs).

## Git Safety
- Before commit: verify `git diff --cached --name-only` contains zero `apaleo.local.json`, `Captures/`, or `.solomd-sync/`.
