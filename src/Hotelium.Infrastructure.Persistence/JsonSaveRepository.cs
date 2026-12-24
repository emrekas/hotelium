using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Hotelium.Application.Abstractions;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace Hotelium.Infrastructure.Persistence
{
    public sealed class JsonSaveRepository : ISaveRepository
    {
        private static readonly string[] KnownAutosaveSlots = { "autosave_daily", "autosave_monthly" };

        private readonly IStoragePaths _storagePaths;
        private readonly SaveMigrator _migrator;

        public int CurrentSchemaVersion => _migrator.CurrentSchemaVersion;

        public JsonSaveRepository(IStoragePaths storagePaths)
            : this(storagePaths, SaveMigrator.CreateDefault())
        {
        }

        public JsonSaveRepository(IStoragePaths storagePaths, SaveMigrator migrator)
        {
            _storagePaths = storagePaths ?? throw new ArgumentNullException(nameof(storagePaths));
            _migrator = migrator ?? throw new ArgumentNullException(nameof(migrator));
        }

        public void CleanupOrphanTempFiles()
        {
            AtomicFileWriter.CleanupOrphanTempFiles(_storagePaths.SavesDirectory);
        }

        public Task<SaveOperationResult> SaveAsync(
            SaveWriteRequest request,
            CancellationToken cancellationToken = default)
        {
            if (request == null)
            {
                return Task.FromResult(SaveOperationResult.Fail("INVALID_REQUEST", "Save request cannot be null."));
            }

            if (!IsValidSlotId(request.SlotId))
            {
                return Task.FromResult(SaveOperationResult.Fail("INVALID_SLOT_ID", $"Invalid save slot identifier '{request.SlotId}'."));
            }

            if (request.Payload == null)
            {
                return Task.FromResult(SaveOperationResult.Fail("INVALID_PAYLOAD", "Save payload cannot be null."));
            }

            if (request.Summary == null)
            {
                return Task.FromResult(SaveOperationResult.Fail("INVALID_SUMMARY", "Save summary cannot be null."));
            }

            cancellationToken.ThrowIfCancellationRequested();

            try
            {
                Directory.CreateDirectory(_storagePaths.SavesDirectory);
                AtomicFileWriter.CleanupOrphanTempFiles(_storagePaths.SavesDirectory);

                JsonSerializer canonicalSerializer = JsonSerializer.Create(HoteliumJsonSettings.CreateCanonicalSettings());
                JObject payloadObject = HoteliumJsonSettings.ToCanonicalPayloadObject(request.Payload);
                string checksum = HoteliumJsonSettings.ComputeCanonicalSha256(payloadObject);

                var envelopeHeader = new JObject
                {
                    ["schemaVersion"] = CurrentSchemaVersion,
                    ["saveId"] = Guid.NewGuid().ToString(),
                    ["slotId"] = request.SlotId,
                    ["displayName"] = string.IsNullOrWhiteSpace(request.DisplayName) ? request.SlotId : request.DisplayName,
                    ["savedAtUtc"] = request.SavedAtUtc,
                    ["gameVersion"] = request.GameVersion ?? string.Empty,
                    ["balanceConfigVersion"] = request.BalanceConfigVersion ?? string.Empty,
                    ["contentChecksumSha256"] = checksum,
                    ["summary"] = JObject.FromObject(request.Summary, canonicalSerializer),
                    ["payload"] = payloadObject
                };

                string json = envelopeHeader.ToString(Formatting.Indented);
                byte[] bytes = HoteliumJsonSettings.Utf8NoBom.GetBytes(json);
                string targetPath = GetSlotFilePath(request.SlotId);

                AtomicFileWriter.WriteAllBytesAtomic(targetPath, bytes, rotateBackup: true);
                return Task.FromResult(SaveOperationResult.Ok());
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException || ex is JsonException)
            {
                return Task.FromResult(SaveOperationResult.Fail("SAVE_WRITE_FAILED", ex.Message));
            }
        }

        public Task<SaveLoadResult> LoadAsync(
            string slotId,
            bool useBackup = false,
            CancellationToken cancellationToken = default)
        {
            if (!IsValidSlotId(slotId))
            {
                return Task.FromResult(SaveLoadResult.Failed("INVALID_SLOT_ID", $"Invalid save slot identifier '{slotId}'."));
            }

            cancellationToken.ThrowIfCancellationRequested();

            string primaryPath = GetSlotFilePath(slotId);
            string backupPath = GetBackupFilePath(slotId);
            string pathToRead = useBackup ? backupPath : primaryPath;

            if (!File.Exists(pathToRead))
            {
                return Task.FromResult(SaveLoadResult.NotFound(useBackup ? $"{slotId}.bak" : slotId));
            }

            bool backupAvailable = !useBackup && File.Exists(backupPath);

            try
            {
                string json = File.ReadAllText(pathToRead, HoteliumJsonSettings.Utf8NoBom);
                JObject root = HoteliumJsonSettings.ParseJObject(json);

                if (!SaveMigrator.TryReadSchemaVersion(root, out int foundVersion) || foundVersion < 0)
                {
                    return Task.FromResult(SaveLoadResult.Corrupted(
                        "Save file is missing a valid schemaVersion.",
                        backupAvailable,
                        FindLatestValidAutosave(slotId, useBackup)));
                }

                if (foundVersion > CurrentSchemaVersion)
                {
                    return Task.FromResult(SaveLoadResult.VersionTooNew(foundVersion, CurrentSchemaVersion));
                }

                JObject effectiveEnvelope = root;
                if (foundVersion < CurrentSchemaVersion)
                {
                    // Verify checksum prior to migration only if a checksum field was present in the legacy save.
                    string? preMigrationChecksum = root["contentChecksumSha256"]?.ToString();
                    if (!string.IsNullOrWhiteSpace(preMigrationChecksum))
                    {
                        if (root["payload"] is not JObject legacyPayload ||
                            !IsChecksumMatch(legacyPayload, preMigrationChecksum!))
                        {
                            return Task.FromResult(SaveLoadResult.Corrupted(
                                "Pre-migration save payload checksum mismatch.",
                                backupAvailable,
                                FindLatestValidAutosave(slotId, useBackup)));
                        }
                    }

                    if (!useBackup)
                    {
                        TryWritePreMigrationBackup(primaryPath, foundVersion, json);
                    }

                    SaveMigrationResult migrationResult = _migrator.Migrate(root);
                    if (migrationResult.Status == SaveMigrationStatus.VersionTooNew)
                    {
                        return Task.FromResult(SaveLoadResult.VersionTooNew(migrationResult.OriginalVersion, CurrentSchemaVersion));
                    }

                    if (!migrationResult.IsSuccess || migrationResult.Envelope == null)
                    {
                        return Task.FromResult(SaveLoadResult.Failed(
                            migrationResult.ErrorCode ?? "SAVE_MIGRATION_FAILED",
                            migrationResult.ErrorMessage ?? "Save migration failed."));
                    }

                    effectiveEnvelope = migrationResult.Envelope;
                }
                else
                {
                    if (effectiveEnvelope["payload"] is not JObject payloadForCheck)
                    {
                        return Task.FromResult(SaveLoadResult.Corrupted(
                            "Save file is missing payload object.",
                            backupAvailable,
                            FindLatestValidAutosave(slotId, useBackup)));
                    }

                    string? expectedChecksum = effectiveEnvelope["contentChecksumSha256"]?.ToString();
                    if (string.IsNullOrWhiteSpace(expectedChecksum) ||
                        !IsChecksumMatch(payloadForCheck, expectedChecksum!))
                    {
                        return Task.FromResult(SaveLoadResult.Corrupted(
                            "Save payload checksum mismatch.",
                            backupAvailable,
                            FindLatestValidAutosave(slotId, useBackup)));
                    }
                }

                if (effectiveEnvelope["payload"] is not JObject payloadObj)
                {
                    return Task.FromResult(SaveLoadResult.Corrupted(
                        "Migrated save envelope is missing payload object.",
                        backupAvailable,
                        FindLatestValidAutosave(slotId, useBackup)));
                }

                JsonSerializer serializer = JsonSerializer.Create(HoteliumJsonSettings.CreateSerializerSettings());
                SaveSummaryData? summary = effectiveEnvelope["summary"] is JObject summaryObj
                    ? DeserializeObject<SaveSummaryData>(summaryObj, serializer)
                    : new SaveSummaryData();
                GameSavePayload? payload = DeserializeObject<GameSavePayload>(payloadObj, serializer);

                if (summary == null || payload == null)
                {
                    return Task.FromResult(SaveLoadResult.Corrupted(
                        "Save envelope could not be deserialized into domain save DTOs.",
                        backupAvailable,
                        FindLatestValidAutosave(slotId, useBackup)));
                }

                int effectiveSchemaVersion = effectiveEnvelope["schemaVersion"]?.Value<int>() ?? CurrentSchemaVersion;
                string balanceConfigVersion = effectiveEnvelope["balanceConfigVersion"]?.ToString() ?? string.Empty;

                return Task.FromResult(SaveLoadResult.Ok(effectiveSchemaVersion, balanceConfigVersion, summary, payload));
            }
            catch (JsonException ex)
            {
                return Task.FromResult(SaveLoadResult.Corrupted(
                    $"Save file JSON is corrupted: {ex.Message}",
                    backupAvailable,
                    FindLatestValidAutosave(slotId, useBackup)));
            }
            catch (IOException ex)
            {
                return Task.FromResult(SaveLoadResult.Failed("SAVE_READ_FAILED", ex.Message));
            }
            catch (UnauthorizedAccessException ex)
            {
                return Task.FromResult(SaveLoadResult.Failed("SAVE_READ_FAILED", ex.Message));
            }
        }

        public IReadOnlyList<SaveSlotSummaryDto> ListSaveSlots()
        {
            var results = new List<SaveSlotSummaryDto>();
            string savesDir = _storagePaths.SavesDirectory;
            if (!Directory.Exists(savesDir))
            {
                return results;
            }

            string[] files = Directory.GetFiles(savesDir, "*.json", SearchOption.TopDirectoryOnly);
            for (int i = 0; i < files.Length; i++)
            {
                string filePath = files[i];
                results.Add(ReadSlotSummaryHeaderOnly(filePath));
            }

            return results
                .OrderByDescending(x => x.SavedAtUtc)
                .ThenBy(x => x.SlotId, StringComparer.Ordinal)
                .ToList();
        }

        public Task<SaveOperationResult> DeleteSlotAsync(
            string slotId,
            CancellationToken cancellationToken = default)
        {
            if (!IsValidSlotId(slotId))
            {
                return Task.FromResult(SaveOperationResult.Fail("INVALID_SLOT_ID", $"Invalid save slot identifier '{slotId}'."));
            }

            cancellationToken.ThrowIfCancellationRequested();

            try
            {
                string primaryPath = GetSlotFilePath(slotId);
                string backupPath = GetBackupFilePath(slotId);
                string tempPath = primaryPath + ".tmp";

                if (File.Exists(primaryPath))
                {
                    File.Delete(primaryPath);
                }

                if (File.Exists(backupPath))
                {
                    File.Delete(backupPath);
                }

                if (File.Exists(tempPath))
                {
                    File.Delete(tempPath);
                }

                return Task.FromResult(SaveOperationResult.Ok());
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
                return Task.FromResult(SaveOperationResult.Fail("SAVE_DELETE_FAILED", ex.Message));
            }
        }

        public string GetSlotFilePath(string slotId)
        {
            return Path.Combine(_storagePaths.SavesDirectory, slotId + ".json");
        }

        public string GetBackupFilePath(string slotId)
        {
            return GetSlotFilePath(slotId) + ".bak";
        }

        private SaveSlotSummaryDto ReadSlotSummaryHeaderOnly(string filePath)
        {
            string fallbackSlotId = Path.GetFileNameWithoutExtension(filePath);
            bool backupAvailable = File.Exists(filePath + ".bak");

            var dto = new SaveSlotSummaryDto
            {
                SlotId = fallbackSlotId,
                DisplayName = fallbackSlotId,
                BackupAvailable = backupAvailable,
                Summary = new SaveSummaryData()
            };

            try
            {
                using var stream = new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.Read);
                using var streamReader = new StreamReader(stream, HoteliumJsonSettings.Utf8NoBom);
                using JsonTextReader reader = HoteliumJsonSettings.CreateReader(streamReader);

                if (!reader.Read() || reader.TokenType != JsonToken.StartObject)
                {
                    dto.IsCorrupted = true;
                    return dto;
                }

                JsonSerializer serializer = JsonSerializer.Create(HoteliumJsonSettings.CreateSerializerSettings());
                bool sawSchemaVersion = false;

                while (reader.Read())
                {
                    if (reader.TokenType == JsonToken.EndObject)
                    {
                        break;
                    }

                    if (reader.TokenType != JsonToken.PropertyName)
                    {
                        dto.IsCorrupted = true;
                        return dto;
                    }

                    string propertyName = (string)reader.Value!;
                    if (!reader.Read())
                    {
                        dto.IsCorrupted = true;
                        return dto;
                    }

                    switch (propertyName)
                    {
                        case "schemaVersion":
                        case "version":
                            if (reader.TokenType == JsonToken.Integer)
                            {
                                dto.SchemaVersion = Convert.ToInt32(reader.Value);
                                sawSchemaVersion = true;
                            }
                            else
                            {
                                reader.Skip();
                            }
                            break;

                        case "slotId":
                            if (reader.TokenType == JsonToken.String)
                            {
                                string? parsedSlotId = reader.Value as string;
                                if (!string.IsNullOrWhiteSpace(parsedSlotId))
                                {
                                    dto.SlotId = parsedSlotId!;
                                }
                            }
                            else
                            {
                                reader.Skip();
                            }
                            break;

                        case "displayName":
                            if (reader.TokenType == JsonToken.String)
                            {
                                dto.DisplayName = (reader.Value as string) ?? fallbackSlotId;
                            }
                            else
                            {
                                reader.Skip();
                            }
                            break;

                        case "savedAtUtc":
                        case "savedAt":
                            if (reader.TokenType == JsonToken.String &&
                                DateTimeOffset.TryParse(
                                    reader.Value as string,
                                    System.Globalization.CultureInfo.InvariantCulture,
                                    System.Globalization.DateTimeStyles.RoundtripKind,
                                    out DateTimeOffset savedAt))
                            {
                                dto.SavedAtUtc = savedAt;
                            }
                            else
                            {
                                reader.Skip();
                            }
                            break;

                        case "gameVersion":
                            if (reader.TokenType == JsonToken.String)
                            {
                                dto.GameVersion = (reader.Value as string) ?? string.Empty;
                            }
                            else
                            {
                                reader.Skip();
                            }
                            break;

                        case "balanceConfigVersion":
                            if (reader.TokenType == JsonToken.String)
                            {
                                dto.BalanceConfigVersion = (reader.Value as string) ?? string.Empty;
                            }
                            else
                            {
                                reader.Skip();
                            }
                            break;

                        case "summary":
                            if (reader.TokenType == JsonToken.StartObject)
                            {
                                SaveSummaryData? summary = serializer.Deserialize<SaveSummaryData>(reader);
                                if (summary != null)
                                {
                                    dto.Summary = summary;
                                }
                            }
                            else
                            {
                                reader.Skip();
                            }
                            break;

                        case "payload":
                        default:
                            // Skip full payload without allocating DTOs or JObjects.
                            reader.Skip();
                            break;
                    }
                }

                if (!sawSchemaVersion)
                {
                    dto.IsCorrupted = true;
                }

                return dto;
            }
            catch (JsonException)
            {
                dto.IsCorrupted = true;
                return dto;
            }
            catch (IOException)
            {
                dto.IsCorrupted = true;
                return dto;
            }
            catch (UnauthorizedAccessException)
            {
                dto.IsCorrupted = true;
                return dto;
            }
        }

        private string? FindLatestValidAutosave(string excludingSlotId, bool loadingBackup)
        {
            string? bestSlot = null;
            DateTimeOffset bestTimestamp = DateTimeOffset.MinValue;

            for (int i = 0; i < KnownAutosaveSlots.Length; i++)
            {
                string candidateSlot = KnownAutosaveSlots[i];
                if (!loadingBackup && string.Equals(candidateSlot, excludingSlotId, StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }

                string candidatePath = GetSlotFilePath(candidateSlot);
                if (!File.Exists(candidatePath))
                {
                    continue;
                }

                try
                {
                    string json = File.ReadAllText(candidatePath, HoteliumJsonSettings.Utf8NoBom);
                    JObject root = HoteliumJsonSettings.ParseJObject(json);
                    if (!SaveMigrator.TryReadSchemaVersion(root, out int ver) || ver < 0 || ver > CurrentSchemaVersion)
                    {
                        continue;
                    }

                    if (ver == CurrentSchemaVersion)
                    {
                        string? checksum = root["contentChecksumSha256"]?.ToString();
                        if (root["payload"] is not JObject payloadObj ||
                            string.IsNullOrWhiteSpace(checksum) ||
                            !IsChecksumMatch(payloadObj, checksum!))
                        {
                            continue;
                        }
                    }

                    DateTimeOffset savedAt = DateTimeOffset.MinValue;
                    string? savedAtRaw = root["savedAtUtc"]?.ToString();
                    if (!string.IsNullOrWhiteSpace(savedAtRaw))
                    {
                        DateTimeOffset.TryParse(
                            savedAtRaw,
                            System.Globalization.CultureInfo.InvariantCulture,
                            System.Globalization.DateTimeStyles.RoundtripKind,
                            out savedAt);
                    }

                    if (bestSlot == null || savedAt > bestTimestamp)
                    {
                        bestSlot = candidateSlot;
                        bestTimestamp = savedAt;
                    }
                }
                catch (JsonException)
                {
                }
                catch (IOException)
                {
                }
                catch (UnauthorizedAccessException)
                {
                }
            }

            return bestSlot;
        }

        private static bool IsChecksumMatch(JObject payloadObject, string expectedHex)
        {
            string actualHex = HoteliumJsonSettings.ComputeCanonicalSha256(payloadObject);
            return string.Equals(actualHex, expectedHex.Trim(), StringComparison.OrdinalIgnoreCase);
        }

        private static T? DeserializeObject<T>(JObject obj, JsonSerializer serializer)
        {
            using JsonReader reader = obj.CreateReader();
            return serializer.Deserialize<T>(reader);
        }

        private static void TryWritePreMigrationBackup(string primaryPath, int oldVersion, string rawJson)
        {
            string backupPath = $"{primaryPath}.v{oldVersion}.bak";
            if (File.Exists(backupPath))
            {
                return;
            }

            try
            {
                byte[] bytes = HoteliumJsonSettings.Utf8NoBom.GetBytes(rawJson);
                AtomicFileWriter.WriteAllBytesAtomic(backupPath, bytes, rotateBackup: false);
            }
            catch (IOException)
            {
            }
            catch (UnauthorizedAccessException)
            {
            }
        }

        private static bool IsValidSlotId(string? slotId)
        {
            if (string.IsNullOrWhiteSpace(slotId))
            {
                return false;
            }

            if (slotId!.Contains("..") || slotId.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0)
            {
                return false;
            }

            return slotId.IndexOf('/') < 0 && slotId.IndexOf('\\') < 0 && slotId.IndexOf(':') < 0;
        }
    }
}
