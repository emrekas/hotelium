# Tech Stack

- OS/Shell: Windows PS 5.1 (no `&&`/`||`; use `;`, check `$LASTEXITCODE`).
- `src/` (`src/Directory.Build.props`): `netstandard2.1`, C# `9.0`, `Nullable=enable`, `ImplicitUsings=disable`, `TreatWarningsAsErrors=true`, `Deterministic=true`, XML docs (`NoWarn 1591`).
- `tests/`: `net8.0`, C# `12.0`, `Nullable=enable`, `TreatWarningsAsErrors=true`, NUnit `3.14.0`, Adapter `4.6.0`, Test.Sdk `17.11.1`.
- Packages: `Newtonsoft.Json` `13.0.3` (no `System.Text.Json` in `src/`).
- Unity: `6000.7.1f1` (`C:\Program Files\Unity\Hub\Editor\6000.7.1f1\Editor\Unity.exe`).
- Unity pkgs: URP `17.7.0`, `ugui` `2.7.0`, `newtonsoft-json` `3.2.2`.
- Rendering: URP Forward+ (`m_RenderingMode: 2`, `m_DepthPrimingMode: 0`, HDR, MSAA 4x, ACES/Bloom/Vignette/ColorAdjustments/WhiteBalance).
- Fonts: `Unity/Assets/Resources/Fonts/Inter-{Regular,Bold}.ttf` (OFL, `00 01 00 00`, has `€`, no `★`).
- Exe: `Unity/Builds/Windows/Hotelium.exe` (x64).
