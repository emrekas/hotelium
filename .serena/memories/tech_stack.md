# Tech Stack

- OS/Shell: Windows, PowerShell 5.1 (no bash `&&`/`||`; chain with `;` and check `$LASTEXITCODE`).
- Core libraries (`src/Directory.Build.props`): `netstandard2.1`, C# `9.0`, `Nullable=enable`, `ImplicitUsings=disable`, `TreatWarningsAsErrors=true`, `Deterministic=true`, XML docs enabled (`NoWarn 1591`).
- Tests (`tests/Directory.Build.props`): `net8.0`, C# `12.0`, `Nullable=enable`, `TreatWarningsAsErrors=true`, NUnit `3.14.0`, NUnit3TestAdapter `4.6.0`, Microsoft.NET.Test.Sdk `17.11.1`.
- Central packages (`Directory.Packages.props`): `Newtonsoft.Json` `13.0.3` (no System.Text.Json dependency in `src/`).
- Unity Editor: `6000.7.1f1` (`C:\Program Files\Unity\Hub\Editor\6000.7.1f1\Editor\Unity.exe`).
- Unity packages (`Unity/Packages/manifest.json`): `com.unity.render-pipelines.universal` `17.7.0`, `com.unity.ugui` `2.7.0`, `com.unity.nuget.newtonsoft-json` `3.2.2`.
- Rendering: URP `17.7.0` **Forward+** (`m_RenderingMode: 2`, `m_DepthPrimingMode: 0`, HDR, MSAA 4x, ACES/Bloom/Vignette/ColorAdjustments/WhiteBalance).
- Typography: static binary SIL OFL `Inter-Regular.ttf` / `Inter-Bold.ttf` under `Unity/Assets/Resources/Fonts/` (verified TrueType magic `00 01 00 00`, includes `€` U+20AC, no `★` U+2605).
- Standalone build output: `Unity/Builds/Windows/Hotelium.exe` (x64, expects optional sibling `apaleo.local.json`).
