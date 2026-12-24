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
    public sealed class FilePropertySnapshotCache : IPropertySnapshotCache
    {
        private readonly IStoragePaths _storagePaths;

        public FilePropertySnapshotCache(IStoragePaths storagePaths)
        {
            _storagePaths = storagePaths ?? throw new ArgumentNullException(nameof(storagePaths));
        }

        public Task<SaveOperationResult> SaveAsync(
            PropertySnapshot snapshot,
            CancellationToken cancellationToken = default)
        {
            if (snapshot == null)
            {
                return Task.FromResult(SaveOperationResult.Fail("INVALID_SNAPSHOT", "Property snapshot cannot be null."));
            }

            if (string.IsNullOrWhiteSpace(snapshot.ProviderName))
            {
                return Task.FromResult(SaveOperationResult.Fail("INVALID_PROVIDER", "ProviderName cannot be empty."));
            }

            if (string.IsNullOrWhiteSpace(snapshot.ExternalPropertyId))
            {
                return Task.FromResult(SaveOperationResult.Fail("INVALID_PROPERTY_ID", "ExternalPropertyId cannot be empty."));
            }

            cancellationToken.ThrowIfCancellationRequested();

            try
            {
                Directory.CreateDirectory(_storagePaths.PropertyCacheDirectory);
                string path = GetSnapshotPath(snapshot.ProviderName, snapshot.ExternalPropertyId);
                string json = JsonConvert.SerializeObject(snapshot, HoteliumJsonSettings.CreateSerializerSettings(Formatting.Indented));
                byte[] bytes = HoteliumJsonSettings.Utf8NoBom.GetBytes(json);

                AtomicFileWriter.WriteAllBytesAtomic(path, bytes, rotateBackup: false);
                return Task.FromResult(SaveOperationResult.Ok());
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException || ex is JsonException)
            {
                return Task.FromResult(SaveOperationResult.Fail("CACHE_WRITE_FAILED", ex.Message));
            }
        }

        public Task<CacheLoadResult> LoadAsync(
            string providerName,
            string externalPropertyId,
            CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(providerName) || string.IsNullOrWhiteSpace(externalPropertyId))
            {
                return Task.FromResult(CacheLoadResult.Failed("ProviderName and ExternalPropertyId are required."));
            }

            cancellationToken.ThrowIfCancellationRequested();

            string path = GetSnapshotPath(providerName, externalPropertyId);
            if (!File.Exists(path))
            {
                return Task.FromResult(CacheLoadResult.NotFound(
                    $"Cached snapshot not found for '{providerName}' / '{externalPropertyId}'."));
            }

            try
            {
                string json = File.ReadAllText(path, HoteliumJsonSettings.Utf8NoBom);
                JObject root = HoteliumJsonSettings.ParseJObject(json);

                JToken? versionToken = root["snapshotSchemaVersion"];
                if (versionToken == null || versionToken.Type != JTokenType.Integer)
                {
                    return Task.FromResult(CacheLoadResult.Corrupted("Cached snapshot is missing a valid snapshotSchemaVersion."));
                }

                int schemaVersion = versionToken.Value<int>();
                if (schemaVersion <= 0)
                {
                    return Task.FromResult(CacheLoadResult.Corrupted($"Cached snapshot has invalid schema version {schemaVersion}."));
                }

                if (schemaVersion > PropertySnapshot.CurrentSnapshotSchemaVersion)
                {
                    return Task.FromResult(CacheLoadResult.Failed(
                        $"Cached snapshot schema version {schemaVersion} is newer than supported version {PropertySnapshot.CurrentSnapshotSchemaVersion}."));
                }

                JsonSerializer serializer = JsonSerializer.Create(HoteliumJsonSettings.CreateSerializerSettings());
                PropertySnapshot? snapshot;
                using (JsonReader reader = root.CreateReader())
                {
                    snapshot = serializer.Deserialize<PropertySnapshot>(reader);
                }

                if (snapshot == null ||
                    string.IsNullOrWhiteSpace(snapshot.ProviderName) ||
                    string.IsNullOrWhiteSpace(snapshot.ExternalPropertyId))
                {
                    return Task.FromResult(CacheLoadResult.Corrupted("Cached snapshot is missing required provider or property identifiers."));
                }

                return Task.FromResult(CacheLoadResult.Ok(snapshot));
            }
            catch (JsonException ex)
            {
                return Task.FromResult(CacheLoadResult.Corrupted($"Cached snapshot JSON is corrupted: {ex.Message}"));
            }
            catch (IOException ex)
            {
                return Task.FromResult(CacheLoadResult.Failed($"Failed to read cached snapshot: {ex.Message}"));
            }
            catch (UnauthorizedAccessException ex)
            {
                return Task.FromResult(CacheLoadResult.Failed($"Access denied reading cached snapshot: {ex.Message}"));
            }
        }

        public IReadOnlyList<CachedPropertySummaryDto> ListCachedProperties()
        {
            var results = new List<CachedPropertySummaryDto>();
            string dir = _storagePaths.PropertyCacheDirectory;
            if (!Directory.Exists(dir))
            {
                return results;
            }

            string[] files = Directory.GetFiles(dir, "*.json", SearchOption.TopDirectoryOnly);
            JsonSerializer serializer = JsonSerializer.Create(HoteliumJsonSettings.CreateSerializerSettings());

            for (int i = 0; i < files.Length; i++)
            {
                string filePath = files[i];
                try
                {
                    string json = File.ReadAllText(filePath, HoteliumJsonSettings.Utf8NoBom);
                    JObject root = HoteliumJsonSettings.ParseJObject(json);

                    JToken? versionToken = root["snapshotSchemaVersion"];
                    if (versionToken == null || versionToken.Type != JTokenType.Integer)
                    {
                        continue;
                    }

                    int schemaVersion = versionToken.Value<int>();
                    if (schemaVersion <= 0 || schemaVersion > PropertySnapshot.CurrentSnapshotSchemaVersion)
                    {
                        continue;
                    }

                    PropertySnapshot? snapshot;
                    using (JsonReader reader = root.CreateReader())
                    {
                        snapshot = serializer.Deserialize<PropertySnapshot>(reader);
                    }

                    if (snapshot == null ||
                        string.IsNullOrWhiteSpace(snapshot.ProviderName) ||
                        string.IsNullOrWhiteSpace(snapshot.ExternalPropertyId))
                    {
                        continue;
                    }

                    results.Add(new CachedPropertySummaryDto
                    {
                        CacheKey = SnapshotCacheKeyHelper.BuildKey(snapshot.ProviderName, snapshot.ExternalPropertyId),
                        ProviderName = snapshot.ProviderName,
                        ExternalPropertyId = snapshot.ExternalPropertyId,
                        ExternalCode = snapshot.ExternalCode,
                        Name = snapshot.Name,
                        City = snapshot.Location?.City ?? string.Empty,
                        CountryCode = snapshot.Location?.CountryCode ?? string.Empty,
                        CurrencyCode = snapshot.CurrencyCode,
                        IsTestProperty = snapshot.IsTestProperty,
                        RoomTypeCount = snapshot.RoomTypes?.Count ?? 0,
                        UnitCount = snapshot.Units?.Count ?? 0,
                        ImportedAtUtc = snapshot.ImportedAtUtc
                    });
                }
                catch (JsonException)
                {
                    // Skip corrupted cache files so offline listing remains resilient.
                }
                catch (IOException)
                {
                }
                catch (UnauthorizedAccessException)
                {
                }
            }

            return results
                .OrderBy(x => x.Name, StringComparer.OrdinalIgnoreCase)
                .ThenBy(x => x.CacheKey, StringComparer.Ordinal)
                .ToList();
        }

        public bool Exists(string providerName, string externalPropertyId)
        {
            if (string.IsNullOrWhiteSpace(providerName) || string.IsNullOrWhiteSpace(externalPropertyId))
            {
                return false;
            }

            return File.Exists(GetSnapshotPath(providerName, externalPropertyId));
        }

        public Task<SaveOperationResult> DeleteAsync(
            string providerName,
            string externalPropertyId,
            CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(providerName) || string.IsNullOrWhiteSpace(externalPropertyId))
            {
                return Task.FromResult(SaveOperationResult.Fail("INVALID_KEY", "ProviderName and ExternalPropertyId are required."));
            }

            cancellationToken.ThrowIfCancellationRequested();

            try
            {
                string path = GetSnapshotPath(providerName, externalPropertyId);
                if (File.Exists(path))
                {
                    File.Delete(path);
                }

                return Task.FromResult(SaveOperationResult.Ok());
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
                return Task.FromResult(SaveOperationResult.Fail("CACHE_DELETE_FAILED", ex.Message));
            }
        }

        public string GetSnapshotPath(string providerName, string externalPropertyId)
        {
            string key = SnapshotCacheKeyHelper.BuildKey(providerName, externalPropertyId);
            return Path.Combine(_storagePaths.PropertyCacheDirectory, key + ".json");
        }
    }
}
