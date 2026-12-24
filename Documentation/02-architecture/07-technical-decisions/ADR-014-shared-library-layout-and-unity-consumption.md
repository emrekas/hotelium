# ADR-014 — Shared `netstandard2.1` Library Layout & Built-DLL Sync into Unity

- **Status:** **Proposed — Requires User Approval**
- **Date:** 2026-12-24
- **Related:** [01-system-architecture.md](../01-system-architecture.md), [02-project-structure.md](../../04-implementation/02-project-structure.md), `NFR-001`, `NFR-007`

## Context
Hotelium must support **both** fast plain-.NET development/testing (`dotnet build` / `dotnet test` with NUnit, ideal for parallel AI agents without launching Unity) **and** Unity 6000.7.1f1 Windows builds. Unity supports `.NET Standard 2.1` assemblies compiled with **C# 9**.

## Considered Alternatives
1. **Everything inside `Unity/Assets/` with `.asmdef` only** — requires Unity installation/editor/meta generation for every PR; brittle for headless parallel agents.
2. **Source files in `src/` symlinked/junctioned into `Unity/Assets/` with dual `.csproj` + `.asmdef`** — fragile Windows symlinks, duplicate build manifests, heavy Unity `.meta` churn on parallel branches, manual NuGet DLL management anyway.
3. **Pure `netstandard2.1` C# libraries in `src/` (`<LangVersion>9.0</LangVersion>`) compiled via `dotnet build` and synced as DLLs (+ portable `.pdb`) into `Unity/Assets/Plugins/Hotelium/` via `tools/sync-unity-libs.ps1`.**

## Decision
Adopt **Option 3**:
- Five `src/` libraries targeting `netstandard2.1`, `LangVersion 9.0`, `Nullable=enable`:
  `Hotelium.Domain`, `Hotelium.Simulation`, `Hotelium.Application`, `Hotelium.Infrastructure.Apaleo`, `Hotelium.Infrastructure.Persistence`.
- Four `tests/` projects targeting `net8.0` using NUnit.
- `Unity/` consumes **built DLLs + portable PDBs** copied into `Unity/Assets/Plugins/Hotelium/` by `tools/sync-unity-libs.ps1` (DLLs/PDBs gitignored, built locally and in CI).
- Note: Unity-supplied assemblies (specifically `Newtonsoft.Json.dll` from `com.unity.nuget.newtonsoft-json`) are excluded by the sync script to prevent duplicate type errors.

## Consequences
- **Positive:** Single `.csproj` source of truth; hard compile-time guarantee of zero Unity references and C# 9 compatibility; zero `.meta` merge conflicts across parallel Wave 2 agents; faster Unity domain reloads; full PDB stepping in Rider/VS.
- **Negative:** Requires running `tools/sync-unity-libs.ps1` after changing `src/` libraries before opening/testing in Unity (mitigated by one-line script / CI step).
