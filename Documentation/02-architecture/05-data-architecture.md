# Data Architecture — Hotelium

**Document type:** Persistence, save-game schema, and data ownership design  
**Status:** Proposed (**Requires user approval on JSON vs. SQLite — see ADR-010**)  
**Version:** 0.1  
**Last updated:** 2026-12-24  
**Authoritative for:** Save-game format decision, storage layout, versioning/migration pipeline, atomic writes & recovery, data ownership, and external JSON balance config.  
**Related:** [04-scope-and-requirements.md](../00-project-management/04-scope-and-requirements.md) · [ADR-010](./07-technical-decisions/ADR-010-local-persistence-versioned-json.md) · [ADR-016](./07-technical-decisions/ADR-016-json-serialization-newtonsoft.md)

---

## 1. Storage Format Evaluation: SQLite vs. Versioned JSON

Foundation `ADR-010` marked SQLite as **`Proposed`**, not accepted. Evaluating both options specifically for **Unity 6000.7.1f1 (Windows) + headless `.NET 8` tests + single-hotel vertical slice**:

| Criterion | SQLite (`sqlite-net-pcl` / `Microsoft.Data.Sqlite`) | Versioned Atomic JSON (`Newtonsoft.Json`) |
|---|---|---|
| Unity 6000.7.1f1 native plugin overhead | **High** — requires native `e_sqlite3.dll` / `sqlite3.dll`, platform plugin importer setup, IL2CPP marshaling testing | **Zero** — pure managed IL; `com.unity.nuget.newtonsoft-json` is officially supported by Unity |
| Cross-env CI / `dotnet test` | Medium — native runtime copy issues across OS/arch | **Trivial** — identical serializer on `net8.0` and Unity |
| Save payload size (1 hotel, 30–365 game days) | ~100–600 KB | ~50–500 KB uncompressed (`~15–80 KB` if gzipped later) |
| Save/load latency (`NFR-006`: `< 1s`) | ~20–80 ms | **~5–35 ms** |
| Diffability & agent debugging | Low (binary `.db` file) | **High** (human-readable JSON; easy determinism/ledger inspection) |
| Atomic write & corruption recovery | WAL / journal mode + backup copy | **Simple & rock-solid** (`.tmp` write + flush + checksum + `.bak` rotate + `File.Replace`) |
| Partial append / ad-hoc SQL queries | **Strong** (best for 100k+ ledger rows / multi-property portfolios) | Weak (full snapshot rewrite; mitigate by archiving old ledger lines into daily snapshots if ever huge) |
| Schema migrations | `ALTER TABLE` scripts + `PRAGMA user_version` | **Simple** `JObject` step-by-step migrators (`v1 -> v2 -> ...`) tested directly against fixture JSON files |

### Recommendation (`Proposed` — [ADR-010](./07-technical-decisions/ADR-010-local-persistence-versioned-json.md))

**Use Versioned Atomic JSON Saves behind `ISaveRepository` for the vertical slice**, using `Newtonsoft.Json` (`ADR-016`).

- Satisfies `FR-062`, `FR-063`, `NFR-002`, `NFR-006` with zero native-plugin risk in Unity 6000.7.1f1.
- Keeps the door wide open for **SQLite post-MVP**: `Hotelium.Application` depends strictly on `ISaveRepository`; if multi-property portfolios (`FR-072`) or multi-year ledgers exceed ~5 MB / 50k ledger entries, a `SqliteSaveRepository` can replace `JsonSaveRepository` with zero `Domain`/`Simulation`/`Unity` changes.
- **Note:** Requires user approval to update `FR-062` / Foundation `ADR-010` wording from SQLite to Versioned JSON (flagged in summary).

---

## 2. Data Ownership Matrix

| Data Category | Authoritative Owner | Mutability | Persistence Location | Included in Save Slot? |
|---|---|---|---|---|
| Real property metadata (ID, code, name, city, currency, TZ, unit groups, units) | Apaleo (or `LocalDemo`) | Read-only baseline | `Cache/Properties/*.json` (copied into save at game start) | Yes (immutable baseline block) |
| Game balance parameters (GDD §12 costs, salaries, loan tiers, elasticities) | External JSON config | Designer-tuned, read-only at runtime | `Config/balance.v1.json` | Version hash recorded in save |
| Active hotel game state (grid, rooms, units, guests, reservations, stays, staff, tasks, ledger, loans, marketing, rep, reviews, progression, clock, RNG state, scheduled events) | Local `Hotelium.Domain` / `Simulation` | Mutable by commands/ticks | `Saves/<slotId>.json` | **Yes (full snapshot)** |
| Apaleo OAuth credentials & bearer token | User env / local secret | External | Env vars or gitignored `apaleo.local.json` / memory | **Never (`NFR-005`)** |
| Real guest PII / legal/bank fields | Prohibited | Never imported | Nowhere | **Never (`NFR-005`)** |
| Presentation preferences (volume, keybinds, UI scale) | Unity PlayerPrefs / `settings.json` | User-mutable | `<UserDataRoot>/settings.json` | No (global) |

---

## 3. Directory Layout (`IStoragePaths`)

Production (Unity on Windows): `<Application.persistentDataPath>/` (typically `%USERPROFILE%\AppData\LocalLow\<Company>\Hotelium\`).  
Headless tests: isolated `Path.GetTempPath()/hotelium-tests-<guid>/`.

```text
<UserDataRoot>/
├── Saves/
│   ├── slot_01.json                  # Manual save slot
│   ├── slot_01.json.bak              # Previous valid write (auto-rotated)
│   ├── slot_02.json
│   ├── autosave_daily.json           # Written after Night Audit (00:00)
│   ├── autosave_daily.json.bak
│   ├── autosave_monthly.json         # Written after Day-30 monthly cycle
│   └── autosave_monthly.json.bak
├── Cache/
│   └── Properties/
│       ├── Apaleo_<sanitizedId>.json
│       └── LocalDemo_DEMO-MUC.json
└── Logs/                             # Optional rotating diagnostic log (no secrets/PII)

<RepoRoot or Unity/Assets/StreamingAssets>/
└── Config/
    └── balance.json                  # External GDD §12 balance table (NFR-010)
```

---

## 4. Save Envelope & Payload Schema (`schemaVersion: 1`)

```json
{
  "schemaVersion": 1,
  "saveId": "b6d8f21e-4b3e-46f7-9fd3-8f30239c5f12",
  "slotId": "slot_01",
  "displayName": "Hotel Isarblick — Day 12",
  "savedAtUtc": "2026-12-24T17:10:00Z",
  "gameVersion": "0.1.0",
  "balanceConfigVersion": "1.0.0",
  "contentChecksumSha256": "<hex-sha256-of-canonical-payload-json>",
  "summary": {
    "hotelName": "Hotel Isarblick Munich",
    "currencyCode": "EUR",
    "dayNumber": 12,
    "cashBalance": 48215.50,
    "starRating": 3.1,
    "roomCount": 8,
    "isBankrupt": false
  },
  "payload": {
    "hotel": { "...immutable baseline + mutable game extensions..." },
    "floorGrid": { "width": 20, "height": 16, "expansionCount": 0, "entranceTile": {"x":10,"y":0}, "rooms": [] },
    "roomTypes": [],
    "units": [],
    "guests": [],
    "reservations": [],
    "stays": [],
    "employees": [],
    "candidatePool": [],
    "tasks": [],
    "ledger": { "currencyCode": "EUR", "transactions": [], "dailySnapshots": [] },
    "loans": [],
    "marketing": { "activeTier": "None" },
    "reputation": { "score": 52.4, "reviews": [] },
    "marketEvents": [],
    "simulation": {
      "totalGameMinutes": 16320,
      "speed": "Fast2x",
      "nextEventSequenceId": 482,
      "rngStreams": {
        "demand": { "state": "1234567890123456789", "inc": "1442695040888963407" },
        "guest":  { "state": "...", "inc": "..." },
        "staff":  { "state": "...", "inc": "..." },
        "maintenance": { "state": "...", "inc": "..." },
        "event":  { "state": "...", "inc": "..." }
      },
      "scheduledEvents": []
    }
  }
}
```

### Key Serialization Rules
- **Canonical checksum:** Computed as SHA-256 over UTF-8 bytes of `payload` serialized with deterministic key order (`Formatting.None`, `CultureInfo.InvariantCulture`).
- **`decimal` safety:** Serialized accurately (no `float`/`double` rounding drift on `Money` ledger amounts!).
- **No Unity types:** Zero `Vector3`, `Color`, `GameObject`, or scene references (`Foundation §14.3`, `FR-062`).
- **Fast slot listing:** `ListSaveSlots()` reads only header metadata (`summary`, `savedAtUtc`, `schemaVersion`) without instantiating simulation state.
- **RNG preservation:** Exact 64-bit PCG state + increment serialized as decimal/hex strings (prevents JSON `double` precision truncation on `ulong` > `2^53`!).

---

## 5. Atomic Write & Corruption Recovery Protocol (`NFR-006`)

### Write Sequence (`JsonSaveRepository.SaveAsync`)
1. Serialize `SaveGameEnvelope` (with SHA-256 checksum) in memory to UTF-8 bytes.
2. Write bytes to `<target>.tmp` inside the same `Saves/` directory; call `Flush(flushToDisk: true)`.
3. Verify `.tmp` is non-empty and matches byte length written.
4. If `<target>` exists, atomically replace `<target>` while moving the previous valid save to `<target>.bak` (`File.Replace(tmp, target, bak, ignoreMetadataErrors: true)` on Windows; fallback move sequence if target doesn't exist yet).
5. Clean up orphaned `.tmp` files on startup.

### Load & Recovery Sequence (`JsonSaveRepository.LoadAsync`)
1. Read `<target>` JSON; verify `schemaVersion` exists and `<= CurrentSchemaVersion` (if newer than supported, fail cleanly with `"SAVE_VERSION_TOO_NEW"`).
2. Run `SaveMigrator` if `schemaVersion < CurrentSchemaVersion` (writing a pre-migration backup `<target>.v{old}.bak` before upgrading in memory).
3. Recompute SHA-256 over canonical `payload` and compare against `contentChecksumSha256`.
4. If primary file is missing/unparseable/checksum-invalid:
   - Return `SaveLoadResult.Corrupted(backupAvailable, latestAutosaveSlotId)`.
   - Never silently wipe or overwrite the corrupted file!
   - UI prompts the player to restore `<target>.bak` or the latest valid `autosave_daily`/`autosave_monthly` (`FR-005`, `NFR-006`).
5. Rehydrate `Hotel`, `FloorGrid` (rebuild `TileIndex` + BFS cache), `Ledger` (re-verify `INV-02` sum == balance!), `SimulationEngine`, and RNG streams.

---

## 6. Schema Versioning & Migration Pipeline

```csharp
public interface ISaveMigration
{
    int FromVersion { get; }
    int ToVersion { get; }
    JObject Migrate(JObject rootEnvelope);
}

public sealed class SaveMigrator
{
    // Applies ordered migrations: 1 -> 2 -> 3 -> ... -> CurrentSchemaVersion
    // Rejects gaps, loops, or rootVersion > CurrentSchemaVersion
}
```

- Every breaking save-field rename, addition requiring backfill, or enum refactor bumps `CurrentSchemaVersion` and ships a corresponding `ISaveMigration` + fixture JSON unit test.
- Migrations operate on `Newtonsoft.Json.Linq.JObject`, avoiding maintenance of legacy C# DTO clones for every historical schema version.

---

## 7. External Balance Configuration (`config/balance.json`)

To satisfy `NFR-010`, all GDD §12 tuning numbers load at startup via `IGameConfigLoader` (`JsonBalanceConfigLoader`):
- `startingCash`, `overdraftLimit`, `overdraftGraceDays`, `startingReputation`
- `defaultGridWidth`, `defaultGridHeight`, `tier3ExpandWidth`, `tier3ExpandHeight`, `tier3ExpandCost`
- `demolishRefundRatio`, `candidateRefreshFee`, `candidateRefreshDays`, `emergencyRepairCost`
- `baseDailyUtilities`, `utilitiesPerRoom`, `cleaningSuppliesCost`, `baseCleaningMinutes`, `baseCheckInMinutes`
- `enableInspectionStep` (`false` in vertical slice — `ADR-017`)
- `currencyDisplayMode` (`"OneToOne"` — `ADR-017`)
- Room archetype costs, min sizes, base prices, slider bounds, max occupancy
- Staff role base salaries, skill scaling factors, morale/fatigue thresholds
- Guest segment weights, fair-price bands, price sensitivities, LOS ranges, day-of-week multipliers
- Loan tiers, marketing campaign tiers, progression tier unlock thresholds

Modifying `config/balance.json` changes starting cash, prices, and demand behavior **without recompiling** (`NFR-010`).

---

## 8. Future SQLite Re-evaluation Trigger

Revisit migrating `ISaveRepository` to SQLite if any of the following occur post-vertical-slice:
- Multi-property saves (`FR-072`) push uncompressed JSON saves past **5 MB** or save latency past **250 ms**.
- Analytical queries across > **50,000 ledger rows** require indexed SQL aggregation instead of in-memory daily snapshots.
- Incremental mid-day autosave streaming becomes desirable.
