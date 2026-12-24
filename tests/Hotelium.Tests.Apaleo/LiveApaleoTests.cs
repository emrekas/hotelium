using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Hotelium.Application.Abstractions;
using Hotelium.Infrastructure.Apaleo;
using Hotelium.Infrastructure.Persistence;
using Newtonsoft.Json.Linq;
using NUnit.Framework;

namespace Hotelium.Tests.Apaleo
{
    /// <summary>
    /// Opt-in live read-only verification against Apaleo using local credentials
    /// from environment variables or gitignored repo-root <c>apaleo.local.json</c>.
    /// Never prints secrets, tokens, auth headers, legal fields, or PII.
    /// </summary>
    [TestFixture]
    [Explicit("Requires live Apaleo credentials in environment variables or repo-root apaleo.local.json.")]
    [Category("LiveApaleo")]
    public sealed class LiveApaleoTests
    {
        private static readonly HashSet<string> SafeOAuthErrorCodes = new HashSet<string>(StringComparer.Ordinal)
        {
            "invalid_request",
            "invalid_client",
            "invalid_grant",
            "unauthorized_client",
            "unsupported_grant_type",
            "invalid_scope",
            "server_error",
            "temporarily_unavailable"
        };

        private static readonly string[] ForbiddenSnapshotKeys =
        {
            "companyName",
            "managingDirectors",
            "commercialRegisterEntry",
            "taxId",
            "bankAccount",
            "iban",
            "bic",
            "paymentTerms",
            "primaryGuest",
            "additionalGuests",
            "booker",
            "paymentAccount",
            "registeredCard"
        };

        [Test]
        public async Task LiveSandbox_TestConnection_Browse_ImportSnapshot_AndCacheOfflineReload()
        {
            var credentialProvider = CreateRepoCredentialProvider();
            ProviderCredentials? creds = credentialProvider.GetCredentials();
            if (creds == null || !creds.HasClientCredentials)
            {
                Assert.Ignore("No Apaleo credentials configured via environment variables or repo-root apaleo.local.json.");
                return;
            }

            var options = new ApaleoOptions { IncludeUnitAttributes = true };
            bool hasBaseUrlOverride = !string.IsNullOrWhiteSpace(creds.BaseUrl);
            bool hasTokenUrlOverride = !string.IsNullOrWhiteSpace(creds.TokenUrl);
            TestContext.Progress.WriteLine(
                $"CredentialsSource={creds.SourceDescription}, HasBaseUrlOverride={hasBaseUrlOverride}, HasTokenUrlOverride={hasTokenUrlOverride}");
            TestContext.Progress.WriteLine(
                $"EffectiveDefaults: BaseUrl={options.BaseUrl}, TokenUrl={options.TokenUrl}");

            using var rawApiHandler = new HttpClientHandler();
            using var apiDiagHandler = new SafeDiagnosticHandler(rawApiHandler, "API", inspectTokenError: false);
            using var rawTokenHandler = new HttpClientHandler();
            using var tokenDiagHandler = new SafeDiagnosticHandler(rawTokenHandler, "TOKEN", inspectTokenError: true);

            using var provider = new ApaleoHotelDataProvider(
                options,
                credentialProvider,
                apiDiagHandler,
                tokenDiagHandler);

            try
            {
            // 1. TestConnectionAsync
            ProviderResult<ProviderConnectionStatus> connection = await provider.TestConnectionAsync();
            TestContext.Progress.WriteLine(
                $"TestConnection: Success={connection.IsSuccess}, ErrorKind={connection.ErrorKind}, Status={connection.HttpStatusCode}, DefaultLanguage={connection.Value?.DefaultLanguage ?? "(null)"}");
            Assert.That(connection.IsSuccess, Is.True, $"TestConnectionAsync failed: {connection.ErrorKind} (HTTP {connection.HttpStatusCode})");
            Assert.That(connection.Value?.IsConnected, Is.True);

            // 2. BrowsePropertiesAsync (include test properties for sandbox inspection)
            ProviderResult<IReadOnlyList<PropertySummaryDto>> browseAll = await provider.BrowsePropertiesAsync(
                new PropertyBrowserFilter { IncludeTestProperties = true, IncludeArchived = false });
            TestContext.Progress.WriteLine(
                $"BrowseProperties(all): Success={browseAll.IsSuccess}, ErrorKind={browseAll.ErrorKind}, Status={browseAll.HttpStatusCode}, Count={browseAll.Value?.Count ?? 0}");
            Assert.That(browseAll.IsSuccess, Is.True, $"BrowsePropertiesAsync failed: {browseAll.ErrorKind} (HTTP {browseAll.HttpStatusCode})");
            Assert.That(browseAll.Value, Is.Not.Null.And.Not.Empty, "Apaleo account returned zero non-archived properties.");

            IReadOnlyList<PropertySummaryDto> properties = browseAll.Value!;
            int testCount = properties.Count(p => p.IsTestProperty);
            int liveCount = properties.Count - testCount;
            string countries = string.Join(",", properties.Select(p => p.CountryCode).Where(c => !string.IsNullOrEmpty(c)).Distinct(StringComparer.OrdinalIgnoreCase).OrderBy(c => c));
            string currencies = string.Join(",", properties.Select(p => p.CurrencyCode).Where(c => !string.IsNullOrEmpty(c)).Distinct(StringComparer.OrdinalIgnoreCase).OrderBy(c => c));
            TestContext.Progress.WriteLine(
                $"PropertiesSummary: Total={properties.Count}, Live={liveCount}, Test={testCount}, Countries=[{countries}], Currencies=[{currencies}]");

            PropertySummaryDto firstProperty = properties[0];

            // 3. GetPropertySnapshotAsync (including optional read-only endpoints to observe 200/204/403/404 behavior)
            var importOptions = new PropertyImportOptions
            {
                PreferredLanguage = "en",
                IncludeTimeSliceDefinitions = true,
                IncludeOptionalServices = true,
                IncludeScheduledMaintenances = true,
                RateSampleWindowDays = 14
            };
            ProviderResult<PropertySnapshot> snapshotResult = await provider.GetPropertySnapshotAsync(
                firstProperty.ExternalPropertyId,
                importOptions);

            TestContext.Progress.WriteLine(
                $"GetPropertySnapshot: Success={snapshotResult.IsSuccess}, ErrorKind={snapshotResult.ErrorKind}, Status={snapshotResult.HttpStatusCode}");
            if (!snapshotResult.IsSuccess)
            {
                TestContext.Progress.WriteLine($"SnapshotError: {SanitizeMessage(snapshotResult.Message)}");
            }

            Assert.That(snapshotResult.IsSuccess, Is.True, $"GetPropertySnapshotAsync failed: {snapshotResult.ErrorKind} (HTTP {snapshotResult.HttpStatusCode})");
            PropertySnapshot snapshot = snapshotResult.Value!;

            int ratesPopulated = snapshot.RoomTypes.Count(rt => rt.BasePriceAmount.HasValue);
            int floorHintsPopulated = snapshot.Units.Count(u => u.FloorHint.HasValue);
            int unitsWithAttributes = snapshot.Units.Count(u => u.AttributeTags.Count > 0);
            int dirtyUnits = snapshot.Units.Count(u => u.InitialCondition == Hotelium.Domain.Common.UnitCondition.Dirty);
            int maintenanceUnits = snapshot.Units.Count(u => u.InitialMaintenance != Hotelium.Domain.Common.MaintenanceState.None);

            TestContext.Progress.WriteLine(
                $"SnapshotSummary: SchemaVersion={snapshot.SnapshotSchemaVersion}, Country={snapshot.Location.CountryCode}, Currency={snapshot.CurrencyCode}, " +
                $"TimeZone={snapshot.TimeZone}, IsTest={snapshot.IsTestProperty}, CheckInMin={snapshot.CheckInMinuteOfDay}, CheckOutMin={snapshot.CheckOutMinuteOfDay}, " +
                $"RoomTypes={snapshot.RoomTypes.Count}, Units={snapshot.Units.Count}, Warnings={snapshot.Warnings.Count}, " +
                $"RatesPopulated={ratesPopulated}/{snapshot.RoomTypes.Count}, AnyRatesPopulated={ratesPopulated > 0}, " +
                $"FloorHints={floorHintsPopulated}/{snapshot.Units.Count}, UnitsWithAttrs={unitsWithAttributes}/{snapshot.Units.Count}, " +
                $"DirtyUnits={dirtyUnits}, MaintenanceUnits={maintenanceUnits}");

            for (int i = 0; i < snapshot.Warnings.Count; i++)
            {
                TestContext.Progress.WriteLine($"Warning[{i}]: {ClassifyWarning(snapshot.Warnings[i])}");
            }

            // 3b. Check rate population across remaining properties (safe counts only, no IDs/names)
            int propertiesWithAnyRates = ratesPopulated > 0 ? 1 : 0;
            for (int p = 1; p < properties.Count; p++)
            {
                ProviderResult<PropertySnapshot> otherResult = await provider.GetPropertySnapshotAsync(
                    properties[p].ExternalPropertyId,
                    new PropertyImportOptions { IncludeTimeSliceDefinitions = false, IncludeOptionalServices = false, IncludeScheduledMaintenances = false, RateSampleWindowDays = 14 });
                if (otherResult.IsSuccess && otherResult.Value != null)
                {
                    int otherRates = otherResult.Value.RoomTypes.Count(rt => rt.BasePriceAmount.HasValue);
                    if (otherRates > 0) propertiesWithAnyRates++;
                    TestContext.Progress.WriteLine(
                        $"OtherProperty[{p}]: Country={otherResult.Value.Location.CountryCode}, Currency={otherResult.Value.CurrencyCode}, " +
                        $"RoomTypes={otherResult.Value.RoomTypes.Count}, Units={otherResult.Value.Units.Count}, RatesPopulated={otherRates}/{otherResult.Value.RoomTypes.Count}");
                }
                else
                {
                    TestContext.Progress.WriteLine(
                        $"OtherProperty[{p}]: Success=False, ErrorKind={otherResult.ErrorKind}, Status={otherResult.HttpStatusCode}");
                }
            }
            TestContext.Progress.WriteLine($"SandboxRatesCoverage: PropertiesWithAnyRates={propertiesWithAnyRates}/{properties.Count}");

            // 4. Cache snapshot to temp directory and verify offline reload
            string tempRoot = Path.Combine(Path.GetTempPath(), "hotelium-live-apaleo-" + Guid.NewGuid().ToString("N"));
            try
            {
                var cache = new FilePropertySnapshotCache(new DefaultStoragePaths(tempRoot));
                SaveOperationResult saveResult = await cache.SaveAsync(snapshot);
                Assert.That(saveResult.IsSuccess, Is.True, $"Cache SaveAsync failed: {saveResult.ErrorCode} {saveResult.ErrorMessage}");

                string cachedPath = cache.GetSnapshotPath(snapshot.ProviderName, snapshot.ExternalPropertyId);
                string cachedJson = File.ReadAllText(cachedPath);
                JObject root = JObject.Parse(cachedJson);
                var forbiddenHits = FindForbiddenKeys(root);
                TestContext.Progress.WriteLine($"ForbiddenKeyCheck: Matches={forbiddenHits.Count}");
                Assert.That(forbiddenHits, Is.Empty, $"Cached snapshot contained forbidden keys: {string.Join(", ", forbiddenHits)}");

                // Reload offline with a fresh cache instance (no Apaleo provider involved)
                var offlineCache = new FilePropertySnapshotCache(new DefaultStoragePaths(tempRoot));
                Assert.That(offlineCache.Exists(snapshot.ProviderName, snapshot.ExternalPropertyId), Is.True);
                CacheLoadResult reload = await offlineCache.LoadAsync(snapshot.ProviderName, snapshot.ExternalPropertyId);
                Assert.That(reload.IsSuccess, Is.True, $"Offline reload failed: {reload.Status} {reload.ErrorMessage}");

                PropertySnapshot reloaded = reload.Snapshot!;
                Assert.That(reloaded.SnapshotSchemaVersion, Is.EqualTo(snapshot.SnapshotSchemaVersion));
                Assert.That(reloaded.Location.CountryCode, Is.EqualTo(snapshot.Location.CountryCode));
                Assert.That(reloaded.CurrencyCode, Is.EqualTo(snapshot.CurrencyCode));
                Assert.That(reloaded.CheckInMinuteOfDay, Is.EqualTo(snapshot.CheckInMinuteOfDay));
                Assert.That(reloaded.CheckOutMinuteOfDay, Is.EqualTo(snapshot.CheckOutMinuteOfDay));
                Assert.That(reloaded.RoomTypes.Count, Is.EqualTo(snapshot.RoomTypes.Count));
                Assert.That(reloaded.Units.Count, Is.EqualTo(snapshot.Units.Count));
                Assert.That(reloaded.Warnings.Count, Is.EqualTo(snapshot.Warnings.Count));
                Assert.That(reloaded.RoomTypes.Count(rt => rt.BasePriceAmount.HasValue), Is.EqualTo(ratesPopulated));

                TestContext.Progress.WriteLine("OfflineCacheReload: OK");
            }
            finally
            {
                if (Directory.Exists(tempRoot))
                {
                    Directory.Delete(tempRoot, recursive: true);
                }
            }

            // 5. Print safe HTTP call diagnostics (GET-only verification, status codes, rate-limit headers)
            }
            finally
            {
                foreach (DiagnosticRecord rec in tokenDiagHandler.Records.Concat(apiDiagHandler.Records))
                {
                    string headers = rec.InterestingHeaders.Count > 0
                        ? string.Join("; ", rec.InterestingHeaders)
                        : "(none)";
                    string oauthErr = rec.OAuthErrorCode != null ? $", OAuthError={rec.OAuthErrorCode}" : string.Empty;
                    string detail = rec.SafeDetail != null ? $", {rec.SafeDetail}" : string.Empty;
                    TestContext.Progress.WriteLine(
                        $"HTTP [{rec.Channel}] {rec.Method} {rec.SafeTarget} -> {rec.StatusCode} ({rec.ContentType}){oauthErr}{detail} | RateLimitHeaders: {headers}");
                }
            }

            Assert.That(apiDiagHandler.Records.All(r => r.Method == "GET"), Is.True, "API handler observed non-GET call.");
        }

        private static EnvironmentAndFileCredentialProvider CreateRepoCredentialProvider()
        {
            var paths = new List<string>();
            string? repoRoot = FindRepoRoot(AppContext.BaseDirectory) ?? FindRepoRoot(Directory.GetCurrentDirectory());
            if (!string.IsNullOrWhiteSpace(repoRoot))
            {
                paths.Add(Path.Combine(repoRoot!, EnvironmentAndFileCredentialProvider.DefaultLocalFileName));
            }

            string cwdCandidate = Path.Combine(Directory.GetCurrentDirectory(), EnvironmentAndFileCredentialProvider.DefaultLocalFileName);
            if (!paths.Any(p => string.Equals(p, cwdCandidate, StringComparison.OrdinalIgnoreCase)))
            {
                paths.Add(cwdCandidate);
            }

            return new EnvironmentAndFileCredentialProvider(Environment.GetEnvironmentVariable, paths);
        }

        private static string? FindRepoRoot(string startPath)
        {
            var dir = new DirectoryInfo(startPath);
            while (dir != null)
            {
                if (File.Exists(Path.Combine(dir.FullName, "Hotelium.sln")))
                {
                    return dir.FullName;
                }

                dir = dir.Parent;
            }

            return null;
        }

        private static List<string> FindForbiddenKeys(JToken token)
        {
            var hits = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            CollectForbiddenKeys(token, hits);
            return hits.OrderBy(k => k, StringComparer.OrdinalIgnoreCase).ToList();
        }

        private static void CollectForbiddenKeys(JToken token, HashSet<string> hits)
        {
            if (token is JObject obj)
            {
                foreach (JProperty prop in obj.Properties())
                {
                    if (ForbiddenSnapshotKeys.Any(f => string.Equals(f, prop.Name, StringComparison.OrdinalIgnoreCase)))
                    {
                        hits.Add(prop.Name);
                    }

                    CollectForbiddenKeys(prop.Value, hits);
                }
            }
            else if (token is JArray arr)
            {
                for (int i = 0; i < arr.Count; i++)
                {
                    CollectForbiddenKeys(arr[i], hits);
                }
            }
        }

        private static string ClassifyWarning(string warning)
        {
            if (warning.Contains("time-slice-definitions")) return "optional-time-slice-definitions-fallback";
            if (warning.Contains("unit-attributes")) return "optional-unit-attributes-fallback";
            if (warning.Contains("services endpoint") || warning.Contains("services lookup")) return "optional-services-fallback";
            if (warning.Contains("Observed") && warning.Contains("service(s)")) return "optional-services-observed-count-only";
            if (warning.Contains("maintenances")) return "optional-maintenances-fallback";
            if (warning.Contains("Account context")) return "account-context-403-fallback";
            if (warning.Contains("no public OverNight rate plan")) return "roomtype-no-public-overnight-rate-plan";
            if (warning.Contains("no initialized prices")) return "roomtype-uninitialized-prices";
            if (warning.Contains("non-BedRoom unit group(s) skipped")) return "skipped-non-bedroom-units";
            if (warning.Contains("non-BedRoom unit group")) return "skipped-non-bedroom-unit-groups";
            if (warning.Contains("archived unit")) return "skipped-archived-units";
            if (warning.Contains("unassigned unit")) return "skipped-unassigned-units";
            return "other-warning";
        }

        private static string SanitizeMessage(string? message)
        {
            if (string.IsNullOrWhiteSpace(message)) return "(empty)";
            // Avoid echoing arbitrary IDs or payloads; keep high-level classification only.
            if (message!.Contains("Failed to parse JSON")) return "json-deserialization-error";
            if (message.Contains("rate limited")) return "rate-limited";
            if (message.Contains("authentication failed")) return "unauthorized";
            if (message.Contains("denied access")) return "forbidden";
            if (message.Contains("not found")) return "not-found";
            if (message.Contains("validation failed")) return "validation-error-422";
            return "provider-error";
        }

        private sealed class DiagnosticRecord
        {
            public string Channel { get; set; } = string.Empty;
            public string Method { get; set; } = string.Empty;
            public string SafeTarget { get; set; } = string.Empty;
            public int StatusCode { get; set; }
            public string ContentType { get; set; } = string.Empty;
            public List<string> InterestingHeaders { get; } = new List<string>();
            public string? OAuthErrorCode { get; set; }
            public string? SafeDetail { get; set; }
        }

        private sealed class SafeDiagnosticHandler : DelegatingHandler
        {
            private readonly string _channel;
            private readonly bool _inspectTokenError;

            public List<DiagnosticRecord> Records { get; } = new List<DiagnosticRecord>();

            public SafeDiagnosticHandler(HttpMessageHandler innerHandler, string channel, bool inspectTokenError)
                : base(innerHandler)
            {
                _channel = channel;
                _inspectTokenError = inspectTokenError;
            }

            protected override async Task<HttpResponseMessage> SendAsync(
                HttpRequestMessage request,
                CancellationToken cancellationToken)
            {
                HttpResponseMessage response = await base.SendAsync(request, cancellationToken).ConfigureAwait(false);

                Uri? uri = request.RequestUri;
                string safePath = uri == null ? "(null)" : SanitizePath(uri.AbsolutePath);
                var record = new DiagnosticRecord
                {
                    Channel = _channel,
                    Method = request.Method.Method,
                    SafeTarget = safePath,
                    StatusCode = (int)response.StatusCode,
                    ContentType = response.Content?.Headers?.ContentType?.MediaType ?? "(none)"
                };

                CollectSafeHeaders(response.Headers, record.InterestingHeaders);
                if (response.Content?.Headers != null)
                {
                    CollectSafeHeaders(response.Content.Headers, record.InterestingHeaders);
                }

                if (response.Content != null &&
                    !_inspectTokenError &&
                    safePath.EndsWith("/rates", StringComparison.OrdinalIgnoreCase) &&
                    response.IsSuccessStatusCode &&
                    (int)response.StatusCode == 200)
                {
                    try
                    {
                        string body = await response.Content.ReadAsStringAsync().ConfigureAwait(false);
                        JObject obj = JObject.Parse(body);
                        var itemKeys = new HashSet<string>(StringComparer.Ordinal);
                        int itemCount = 0;
                        if (obj["rates"] is JArray ratesArr)
                        {
                            itemCount = ratesArr.Count;
                            foreach (JToken item in ratesArr)
                            {
                                if (item is JObject rateObj)
                                {
                                    foreach (JProperty prop in rateObj.Properties())
                                    {
                                        itemKeys.Add(prop.Name);
                                    }
                                }
                            }
                        }

                        record.SafeDetail = $"RateItems={itemCount},Keys=[{string.Join(",", itemKeys.OrderBy(k => k))}]";
                    }
                    catch
                    {
                    }
                }

                if (_inspectTokenError && !response.IsSuccessStatusCode && response.Content != null)
                {
                    try
                    {
                        string body = await response.Content.ReadAsStringAsync().ConfigureAwait(false);
                        JObject obj = JObject.Parse(body);
                        string? error = obj.Value<string>("error");
                        if (error != null && SafeOAuthErrorCodes.Contains(error))
                        {
                            record.OAuthErrorCode = error;
                        }
                    }
                    catch
                    {
                        // Ignore unparseable error bodies; never print raw body.
                    }
                }

                Records.Add(record);
                return response;
            }

            private static string SanitizePath(string absolutePath)
            {
                // Replace property / rate-plan IDs in dynamic path segments with {id} so IDs are not logged.
                string[] parts = absolutePath.Split('/');
                for (int i = 0; i < parts.Length; i++)
                {
                    if (i > 0 &&
                        (string.Equals(parts[i - 1], "properties", StringComparison.OrdinalIgnoreCase) ||
                         string.Equals(parts[i - 1], "rate-plans", StringComparison.OrdinalIgnoreCase)))
                    {
                        parts[i] = "{id}";
                    }
                }

                return string.Join("/", parts);
            }

            private static void CollectSafeHeaders(System.Net.Http.Headers.HttpHeaders headers, List<string> target)
            {
                foreach (KeyValuePair<string, IEnumerable<string>> header in headers)
                {
                    string name = header.Key;
                    if (name.IndexOf("ratelimit", StringComparison.OrdinalIgnoreCase) >= 0 ||
                        name.IndexOf("rate-limit", StringComparison.OrdinalIgnoreCase) >= 0 ||
                        name.IndexOf("quota", StringComparison.OrdinalIgnoreCase) >= 0 ||
                        string.Equals(name, "Retry-After", StringComparison.OrdinalIgnoreCase))
                    {
                        target.Add($"{name}={string.Join(",", header.Value)}");
                    }
                }
            }
        }
    }
}
