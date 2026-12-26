# Suggested Commands (Windows PowerShell 5.1)

## .NET Build & Test (disable build servers to avoid named-pipe hangs)
- Build Release: `& "C:\Program Files\dotnet\dotnet.exe" build Hotelium.sln -c Release --no-restore --disable-build-servers -m:1 -nodeReuse:false -p:UseSharedCompilation=false`
- Test Release: `& "C:\Program Files\dotnet\dotnet.exe" test Hotelium.sln -c Release --no-build --no-restore -m:1 -nodeReuse:false`
  (Live Apaleo sandbox test is skipped unless Apaleo env vars are configured.)

## Sync DLLs & Config into Unity
- `powershell -NoProfile -ExecutionPolicy Bypass -File tools/sync-unity-libs.ps1 -Configuration Release -NoRestore -SkipBuild`
- Also copy `config/calendar.json` -> `Unity/Assets/StreamingAssets/Config/calendar.json` if changed.

## Unity Batchmode (`Start-Process -Wait -PassThru` required — `Unity.exe` is GUI subsystem)
- Unity Editor path: `"C:\Program Files\Unity\Hub\Editor\6000.7.1f1\Editor\Unity.exe"`
- Always run Unity batchmode with `BypassSandbox: true` (Licensing IPC named pipe `LicenseClient-emre` is refused in sandbox, causing 3m47s timeout). Standalone `Hotelium.exe` smoke tests run fine inside sandbox.
- Stop running exe first: `Stop-Process -Name Hotelium -Force -ErrorAction SilentlyContinue`
- URP templates + `GraphicsSettings.asset`: `-batchmode -nographics -quit -projectPath "<repo>\Unity" -executeMethod Hotelium.Editor.UrpSetupUtility.ConfigureUrpAndPostProcessing -logFile "<log>"`
- Rebuild `Main.unity` & compile check: `-batchmode -nographics -quit -projectPath "<repo>\Unity" -executeMethod Hotelium.Editor.SceneSetupUtility.CreateMainScene -logFile "<log>"`
- Editor 4-angle GPU captures (omit `-nographics`!): `-batchmode -quit -projectPath "<repo>\Unity" -executeMethod Hotelium.Editor.ScreenshotCaptureUtility.CaptureGameplayFrames -logFile "<log>"`
- Windows x64 build: `-batchmode -nographics -quit -projectPath "<repo>\Unity" -executeMethod Hotelium.Editor.WindowsBuildUtility.BuildWindows -logFile "<log>"`
- Launch live exe with diagnostics: `Hotelium.exe -logFile "<log>" -screen-fullscreen 0 -screen-width 1600 -screen-height 900`

## Apaleo API Spec Lookups (never open `./specs/`)
- `tools/spec search <term>`
- `tools/spec op <id>` / `tools/spec schema <Name>` (supports `--depth N`)
- `tools/spec uses <Schema>` / `tools/spec needs <opId>` / `tools/spec path <opA> <opB>`
- Rebuild docs if specs change: `python tools/build_api_docs.py`

## Web / Binary Downloads
- PowerShell 5.1 `Invoke-WebRequest` fails TLS on GitHub raw; use `curl.exe -fsSL` and verify binary magic bytes for assets/fonts.
