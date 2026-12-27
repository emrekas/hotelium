# Suggested Commands & Checklist

## .NET (disable build servers for named-pipe hangs)
- Build: `& "C:\Program Files\dotnet\dotnet.exe" build Hotelium.sln -c Release --no-restore --disable-build-servers -m:1 -nodeReuse:false -p:UseSharedCompilation=false`
- Test: `& "C:\Program Files\dotnet\dotnet.exe" test Hotelium.sln -c Release --no-build --no-restore -m:1 -nodeReuse:false` (live Apaleo skips without env vars)
- Sync: `powershell -NoProfile -ExecutionPolicy Bypass -File tools/sync-unity-libs.ps1 -Configuration Release -NoRestore -SkipBuild` (+ copy `config/calendar.json` -> `Unity/Assets/StreamingAssets/Config/` if changed)

## Unity (`Start-Process -Wait -PassThru`; `BypassSandbox: true` for IPC `LicenseClient-emre`)
- Exe: `"C:\Program Files\Unity\Hub\Editor\6000.7.1f1\Editor\Unity.exe"` (standalone `Hotelium.exe` runs sandboxed)
- Stop: `Stop-Process -Name Hotelium -Force -ErrorAction SilentlyContinue`
- URP: `-batchmode -nographics -quit -projectPath "<repo>\Unity" -executeMethod Hotelium.Editor.UrpSetupUtility.ConfigureUrpAndPostProcessing -logFile "<log>"`
- Scene: `-batchmode -nographics -quit -projectPath "<repo>\Unity" -executeMethod Hotelium.Editor.SceneSetupUtility.CreateMainScene -logFile "<log>"`
- Captures (no `-nographics`): `-batchmode -quit -projectPath "<repo>\Unity" -executeMethod Hotelium.Editor.ScreenshotCaptureUtility.CaptureGameplayFrames -logFile "<log>"`
- WinBuild: `-batchmode -nographics -quit -projectPath "<repo>\Unity" -executeMethod Hotelium.Editor.WindowsBuildUtility.BuildWindows -logFile "<log>"`
- Live exe: `Hotelium.exe -logFile "<log>" -screen-fullscreen 0 -screen-width 1600 -screen-height 900`

## Apaleo & Downloads
- `tools/spec services | list <svc> | search <term> | op|schema <id> [--brief] [--depth N] | uses|needs|path ...`
- Rebuild: `python tools/build_api_docs.py`
- Downloads: use `curl.exe -fsSL` (PS 5.1 TLS fails on GitHub raw); verify magic bytes.

## Verification Checklist
- `.NET`: Build (0 warn/err) -> Test (green) -> Sync (+ `calendar.json` if changed).
- Unity: URP (if URP/mats changed) -> Scene (exit 0, 0 CS warn/err/exc) -> Captures (if world/light/cam changed; inspect `01_gameplay_ne`, `02_gameplay_nw`, `03_closeup`, `04_evening`) -> WinBuild (0 warn; copy local creds if present).
- UI/font/shader/render: run Live exe; verify `RenderDiag` = `Universal Render Pipeline/Lit`, `UI Font resolved` `usable=True`, 0 exc, inspect live pixels.
- Git: confirm staged diff excludes `Captures/`, `.solomd-sync/`, local creds (`mem:core`).
