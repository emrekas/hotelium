# ADR-001 — Use Unity 6000.7.1f1 as Game Engine

- **Status:** Accepted (Confirmed by user; carries Foundation `ADR-001` & reconciles Lifecycle `ADR-001`)
- **Date:** 2026-12-24
- **Related:** `Foundation §3`, `Foundation §19`, [02-product-vision.md](../../00-project-management/02-product-vision.md)

## Context
Hotelium is a single-player Windows PC isometric god-view hotel tycoon with low-poly/primitive 3D visuals, grid-based building, management dashboards, and a C# headless simulation core.

## Considered Alternatives
1. **Unity 6000.7.1f1 (C#)** — native C# ecosystem, strong 3D isometric + UI tooling, seamless Windows Steam builds, easy `.netstandard2.1` library consumption.
2. **Godot 4 (.NET/C#)** — lightweight open source, but smaller enterprise UI/asset ecosystem and not the user's selected baseline.
3. **Unreal Engine (C++/Blueprints)** — unnecessary photorealism overhead for a low-poly management tycoon; does not align with pure C# simulation reuse.

## Decision
Use **Unity 6000.7.1f1** with C# strictly as the **Presentation Layer** on Windows PC, keeping all simulation and business logic outside Unity in pure `.NET` class libraries (`ADR-014`).

## Consequences
- **Positive:** Matches confirmed toolchain; rich UI Toolkit / uGUI ecosystem for *Big Ambitions*-style dashboards; straight Steam Windows packaging.
- **Negative:** Enforces **C# 9** language ceiling and **`.NET Standard 2.1`** API profile on shared libraries; avoids Unity-specific types in core logic.
