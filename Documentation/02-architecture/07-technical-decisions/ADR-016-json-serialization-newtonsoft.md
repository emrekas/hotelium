# ADR-016 — Use `Newtonsoft.Json` for Serialization Across .NET & Unity

- **Status:** Proposed
- **Date:** 2026-12-24
- **Related:** [01-system-architecture.md](../01-system-architecture.md), [05-data-architecture.md](../05-data-architecture.md), [ADR-014](./ADR-014-shared-library-layout-and-unity-consumption.md)

## Context
Both `Hotelium.Infrastructure.Apaleo` and `Hotelium.Infrastructure.Persistence` target `netstandard2.1` and run inside **Unity 6000.7.1f1** as well as `net8.0` NUnit tests. `System.Text.Json` is **not** built into `netstandard2.1` or Unity; bundling it requires copying multiple transitive NuGet DLLs (`System.Text.Encodings.Web`, `System.Memory`, `Microsoft.Bcl.AsyncInterfaces`, etc.) that frequently collide with Unity's internal runtime assemblies.

## Considered Alternatives
1. **`System.Text.Json` (NuGet)** — slightly faster on .NET 8, but causes painful transitive DLL conflicts in Unity `netstandard2.1` and lacks simple dynamic `JObject` schema migration helpers.
2. **`Newtonsoft.Json` 13.0.x** — officially supported by Unity via `com.unity.nuget.newtonsoft-json`, single assembly targeting `netstandard2.0`+, rich `JObject` API for sequential `SaveMigrator` (`v1 -> v2 -> ...`), exact `decimal` support, mature polymorphic/converter controls.
3. **`UnityEngine.JsonUtility`** — unusable outside Unity (`NFR-001`) and cannot serialize dictionaries, `decimal`, or `Nullable<T>`.

## Decision
Use **`Newtonsoft.Json` (13.0.x)** in `Hotelium.Infrastructure.Apaleo` and `Hotelium.Infrastructure.Persistence` (version aligned with Unity's `com.unity.nuget.newtonsoft-json` package via `Directory.Packages.props`). `tools/sync-unity-libs.ps1` excludes `Newtonsoft.Json.dll` so Unity loads the single official package copy.

## Consequences
- **Positive:** Zero Unity transitive DLL hell; `JObject` makes versioned save migrations trivial and testable; exact `decimal` fidelity for ledger currency.
- **Negative:** Must keep `src/` NuGet version compatible with Unity's package version (verify exact version in `WP-07`), and serialize PCG32 `ulong` RNG states as strings to avoid precision issues.
