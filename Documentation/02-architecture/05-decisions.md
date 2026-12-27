# Architecture Decision Registry (ADR)

Canonical Foundation IDs `ADR-001`–`ADR-013` + Hotelium `ADR-014`–`ADR-017`. *(ADR = Architecture Decision Record, not Average Daily Rate.)*

| ID | Decision | Lifecycle | Status | Rationale | Revisit Trigger |
|---|---|---|---|---|---|
| **ADR-001** | Unity 6000.7.1f1 engine (Presentation only) | `ADR-001` | Accepted | C# reuse, isometric 3D/UI, Steam Win builds | Engine/perf blocker |
| **ADR-002** | C# primary (`LangVersion 9.0` in `src/`) | — | Accepted | Shared core across `net8.0` & Unity | Unity lifts C# ceiling |
| **ADR-003** | Modular monolith | — | Accepted | Clean inward deps, low ops overhead | Multi-service need |
| **ADR-004** | Apaleo as initial real-property provider | — | Accepted | Verified RO property/inventory/rate API | License/access change |
| **ADR-005** | `IHotelDataProvider` abstraction | `ADR-002` | Accepted / Implemented | Vendor-agnostic Domain/Sim; `LocalDemo` | New PMS source |
| **ADR-006** | Local PMS subset in-process (no HTTP) | — | Accepted / Implemented | Zero local server ops in MVP | External API need |
| **ADR-007** | Fictional reservations local | — | Accepted / Implemented | Real data, fictional ops; no real bookings | Never |
| **ADR-008** | Local payments & append-only ledger (`INV-02`) | — | Accepted / Implemented | Auditability without real payments | Never |
| **ADR-009** | Algorithmic guests (zero real PII) | — | Accepted / Implemented | Privacy/legal safety + deterministic sim | Never |
| **ADR-010** | Versioned atomic JSON saves (`ISaveRepository`) | `ADR-003` | Accepted / Implemented | Zero native DLL risk, `<50 ms`, `.bak`+SHA-256 | `>5 MB`, `>250 ms`, `>50k` rows |
| **ADR-011** | Fixed-tick deterministic sim (`PCG32`+`MinHeap`) | `ADR-004` | Accepted / Implemented | Identical replay across `net8.0`/Unity | Determinism/perf issue |
| **ADR-012** | LLMs for optional flavor only | — | Accepted | Preserves determinism & offline play | Post-MVP opt-in |
| **ADR-013** | Offline play after import via local cache | — | Accepted / Implemented | Outage/429 resilience; zero offline creds | Live-sync feature |
| **ADR-014** | `netstandard2.1` libs synced as DLLs to Unity | — | Accepted / Implemented | Hard zero-Unity/C#9 gate, no `.meta` churn | Iteration bottleneck |
| **ADR-015** | RO `IHotelDataProvider` + `ReadOnlyGuardHandler` + `SendExplicitScopes = false` | — | Accepted / Implemented | Blocks non-`GET`/`HEAD`; omits explicit OAuth `scope` param (least-privilege `.read` scopes configured on Apaleo app registration); allow-list drops PII/legal | Approved write or OAuth policy change |
| **ADR-016** | `Newtonsoft.Json` 13.0.x across `src/` & Unity | — | Accepted / Implemented | Official Unity pkg; `JObject` migrations | Native conflict-free STJ |
| **ADR-017** | Configurable defaults (`StartMode`, `OneToOne` currency, `EnableInspectionStep=false`) | — | Accepted / Implemented | Unblocks core; keeps GDD §13 reversible | User flips preference |
