using System;
using System.Collections.Generic;
using Newtonsoft.Json.Linq;

namespace Hotelium.Infrastructure.Persistence
{
    public enum SaveMigrationStatus
    {
        Success = 0,
        VersionTooNew = 1,
        MissingMigration = 2,
        Failed = 3
    }

    public sealed class SaveMigrationResult
    {
        public SaveMigrationStatus Status { get; }
        public string? ErrorCode { get; }
        public string? ErrorMessage { get; }
        public int OriginalVersion { get; }
        public bool WasMigrated { get; }
        public JObject? Envelope { get; }

        public bool IsSuccess => Status == SaveMigrationStatus.Success && Envelope != null;

        private SaveMigrationResult(
            SaveMigrationStatus status,
            string? errorCode,
            string? errorMessage,
            int originalVersion,
            bool wasMigrated,
            JObject? envelope)
        {
            Status = status;
            ErrorCode = errorCode;
            ErrorMessage = errorMessage;
            OriginalVersion = originalVersion;
            WasMigrated = wasMigrated;
            Envelope = envelope;
        }

        public static SaveMigrationResult Ok(JObject envelope, int originalVersion, bool wasMigrated)
            => new SaveMigrationResult(SaveMigrationStatus.Success, null, null, originalVersion, wasMigrated, envelope);

        public static SaveMigrationResult VersionTooNew(int foundVersion, int supportedVersion)
            => new SaveMigrationResult(
                SaveMigrationStatus.VersionTooNew,
                "SAVE_VERSION_TOO_NEW",
                $"Save schema version {foundVersion} is newer than supported version {supportedVersion}.",
                foundVersion,
                false,
                null);

        public static SaveMigrationResult MissingMigration(int fromVersion, int targetVersion)
            => new SaveMigrationResult(
                SaveMigrationStatus.MissingMigration,
                "SAVE_MIGRATION_MISSING",
                $"No save migration registered from schema version {fromVersion} toward target version {targetVersion}.",
                fromVersion,
                false,
                null);

        public static SaveMigrationResult Fail(int originalVersion, string errorCode, string errorMessage)
            => new SaveMigrationResult(
                SaveMigrationStatus.Failed,
                errorCode,
                errorMessage,
                originalVersion,
                false,
                null);
    }

    public sealed class SaveMigrator
    {
        private readonly Dictionary<int, ISaveMigration> _migrationsByFromVersion;

        public int CurrentSchemaVersion { get; }

        public SaveMigrator(int currentSchemaVersion, IEnumerable<ISaveMigration>? migrations = null)
        {
            if (currentSchemaVersion < 1)
            {
                throw new ArgumentOutOfRangeException(nameof(currentSchemaVersion), "Current schema version must be >= 1.");
            }

            CurrentSchemaVersion = currentSchemaVersion;
            _migrationsByFromVersion = new Dictionary<int, ISaveMigration>();

            if (migrations != null)
            {
                foreach (ISaveMigration migration in migrations)
                {
                    if (migration == null)
                    {
                        throw new ArgumentException("Migration entry cannot be null.", nameof(migrations));
                    }

                    if (migration.ToVersion <= migration.FromVersion)
                    {
                        throw new ArgumentException(
                            $"Migration {migration.FromVersion} -> {migration.ToVersion} must strictly increase schema version.",
                            nameof(migrations));
                    }

                    if (_migrationsByFromVersion.ContainsKey(migration.FromVersion))
                    {
                        throw new ArgumentException(
                            $"Duplicate migration registered for FromVersion {migration.FromVersion}.",
                            nameof(migrations));
                    }

                    _migrationsByFromVersion.Add(migration.FromVersion, migration);
                }
            }
        }

        public static SaveMigrator CreateDefault()
        {
            return new SaveMigrator(
                SaveGameEnvelope.DefaultCurrentSchemaVersion,
                new ISaveMigration[] { new V0ToV1SaveMigration() });
        }

        public SaveMigrationResult Migrate(JObject rootEnvelope)
        {
            if (rootEnvelope == null)
            {
                throw new ArgumentNullException(nameof(rootEnvelope));
            }

            if (!TryReadSchemaVersion(rootEnvelope, out int originalVersion))
            {
                return SaveMigrationResult.Fail(
                    0,
                    "SAVE_SCHEMA_MISSING",
                    "Save envelope is missing a valid integer schemaVersion.");
            }

            if (originalVersion < 0)
            {
                return SaveMigrationResult.Fail(
                    originalVersion,
                    "SAVE_SCHEMA_INVALID",
                    $"Save schema version {originalVersion} is invalid.");
            }

            if (originalVersion > CurrentSchemaVersion)
            {
                return SaveMigrationResult.VersionTooNew(originalVersion, CurrentSchemaVersion);
            }

            if (originalVersion == CurrentSchemaVersion)
            {
                return SaveMigrationResult.Ok((JObject)rootEnvelope.DeepClone(), originalVersion, wasMigrated: false);
            }

            JObject working = (JObject)rootEnvelope.DeepClone();
            int version = originalVersion;
            var visited = new HashSet<int> { version };

            while (version < CurrentSchemaVersion)
            {
                if (!_migrationsByFromVersion.TryGetValue(version, out ISaveMigration? migration))
                {
                    return SaveMigrationResult.MissingMigration(version, CurrentSchemaVersion);
                }

                if (migration.ToVersion <= version ||
                    migration.ToVersion > CurrentSchemaVersion ||
                    visited.Contains(migration.ToVersion))
                {
                    return SaveMigrationResult.Fail(
                        originalVersion,
                        "SAVE_MIGRATION_INVALID",
                        $"Migration {migration.FromVersion} -> {migration.ToVersion} produces an invalid transition for target version {CurrentSchemaVersion}.");
                }

                try
                {
                    JObject migrated = migration.Migrate(working);
                    if (migrated == null)
                    {
                        return SaveMigrationResult.Fail(
                            originalVersion,
                            "SAVE_MIGRATION_FAILED",
                            $"Migration {migration.FromVersion} -> {migration.ToVersion} returned null.");
                    }

                    migrated["schemaVersion"] = migration.ToVersion;
                    working = migrated;
                }
                catch (Exception ex)
                {
                    return SaveMigrationResult.Fail(
                        originalVersion,
                        "SAVE_MIGRATION_FAILED",
                        $"Migration {migration.FromVersion} -> {migration.ToVersion} failed: {ex.Message}");
                }

                version = migration.ToVersion;
                visited.Add(version);
            }

            return SaveMigrationResult.Ok(working, originalVersion, wasMigrated: true);
        }

        internal static bool TryReadSchemaVersion(JObject rootEnvelope, out int version)
        {
            version = 0;

            JToken? token = rootEnvelope["schemaVersion"];
            if (token == null && rootEnvelope["version"] != null)
            {
                token = rootEnvelope["version"];
            }

            if (token == null || token.Type != JTokenType.Integer)
            {
                return false;
            }

            try
            {
                version = token.Value<int>();
                return true;
            }
            catch (OverflowException)
            {
                return false;
            }
        }
    }
}
