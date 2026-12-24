using System;
using System.Collections.Generic;
using System.Globalization;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Hotelium.Application.Abstractions;
using Newtonsoft.Json;

namespace Hotelium.Infrastructure.Apaleo
{
    /// <summary>
    /// Strictly read-only Apaleo adapter implementing <see cref="IHotelDataProvider"/>.
    /// Uses only verified GET endpoints from 02-api-capability-matrix.md and never fetches reservations/guest PII.
    /// </summary>
    public sealed class ApaleoHotelDataProvider : IHotelDataProvider, IDisposable
    {
        private const int MaxPaginationPages = 1000;

        private readonly ApaleoOptions _options;
        private readonly ICredentialProvider _credentialProvider;
        private readonly IOAuthTokenProvider _tokenProvider;
        private readonly bool _ownsTokenProvider;
        private readonly HttpClient _apiHttpClient;
        private readonly Func<DateTimeOffset> _utcNow;
        private bool _disposed;

        public string ProviderName => ApaleoToSnapshotMapper.ProviderName;

        public ApaleoHotelDataProvider(
            ApaleoOptions options,
            ICredentialProvider credentialProvider,
            HttpMessageHandler? apiTransportHandler = null,
            HttpMessageHandler? tokenTransportHandler = null,
            IDelayProvider? delayProvider = null,
            Func<DateTimeOffset>? utcNow = null)
            : this(
                options,
                credentialProvider,
                new OAuthClientCredentialsTokenProvider(options, credentialProvider, tokenTransportHandler, utcNow),
                ownsTokenProvider: true,
                apiTransportHandler,
                delayProvider,
                utcNow)
        {
        }

        public ApaleoHotelDataProvider(
            ApaleoOptions options,
            ICredentialProvider credentialProvider,
            IOAuthTokenProvider tokenProvider,
            HttpMessageHandler? apiTransportHandler = null,
            IDelayProvider? delayProvider = null,
            Func<DateTimeOffset>? utcNow = null)
            : this(
                options,
                credentialProvider,
                tokenProvider ?? throw new ArgumentNullException(nameof(tokenProvider)),
                ownsTokenProvider: false,
                apiTransportHandler,
                delayProvider,
                utcNow)
        {
        }

        private ApaleoHotelDataProvider(
            ApaleoOptions options,
            ICredentialProvider credentialProvider,
            IOAuthTokenProvider tokenProvider,
            bool ownsTokenProvider,
            HttpMessageHandler? apiTransportHandler,
            IDelayProvider? delayProvider,
            Func<DateTimeOffset>? utcNow)
        {
            _options = options ?? throw new ArgumentNullException(nameof(options));
            _credentialProvider = credentialProvider ?? throw new ArgumentNullException(nameof(credentialProvider));
            _tokenProvider = tokenProvider;
            _ownsTokenProvider = ownsTokenProvider;
            _utcNow = utcNow ?? (() => DateTimeOffset.UtcNow);

            HttpMessageHandler terminalHandler = apiTransportHandler != null
                ? (HttpMessageHandler)new NonDisposingHandler(apiTransportHandler)
                : new HttpClientHandler();

            var retryHandler = new RetryBackoffHandler(
                terminalHandler,
                _tokenProvider,
                delayProvider,
                _options.MaxRetryAttempts,
                _options.InitialRetryDelay,
                _options.MaxRetryDelay,
                _utcNow);

            // Outer guard ensures any non-GET request is structurally impossible before touching retry/auth/network.
            var readOnlyGuard = new ReadOnlyGuardHandler(retryHandler);

            _apiHttpClient = new HttpClient(readOnlyGuard, disposeHandler: true)
            {
                Timeout = _options.RequestTimeout
            };
        }

        public async Task<ProviderResult<ProviderConnectionStatus>> TestConnectionAsync(
            CancellationToken cancellationToken = default)
        {
            ProviderResult<Uri> baseUriResult = ResolveBaseUri();
            if (!baseUriResult.IsSuccess || baseUriResult.Value == null)
            {
                return ProviderResult<ProviderConnectionStatus>.Fail(
                    baseUriResult.ErrorKind,
                    baseUriResult.Message ?? "Invalid Apaleo base URL.");
            }

            // GET /account/v1/accounts/current (AccountAccountsCurrentGet)
            ProviderResult<ApaleoAccountDto?> accountResult = await GetOptionalObjectAsync<ApaleoAccountDto>(
                baseUriResult.Value,
                "account/v1/accounts/current",
                cancellationToken).ConfigureAwait(false);

            if (!accountResult.IsSuccess)
            {
                return ProviderResult<ProviderConnectionStatus>.Fail(
                    accountResult.ErrorKind,
                    accountResult.Message ?? "Failed to connect to Apaleo account endpoint.",
                    accountResult.HttpStatusCode,
                    accountResult.IsRetryable);
            }

            ApaleoAccountDto? account = accountResult.Value;
            return ProviderResult<ProviderConnectionStatus>.Ok(new ProviderConnectionStatus
            {
                IsConnected = true,
                ProviderName = ProviderName,
                AccountCode = account?.Code,
                DefaultLanguage = account?.DefaultLanguage,
                Message = account != null
                    ? $"Connected to Apaleo account '{account.Code}'."
                    : "Connected to Apaleo API."
            });
        }

        public async Task<ProviderResult<IReadOnlyList<PropertySummaryDto>>> BrowsePropertiesAsync(
            PropertyBrowserFilter filter,
            CancellationToken cancellationToken = default)
        {
            filter = filter ?? new PropertyBrowserFilter();
            ProviderResult<Uri> baseUriResult = ResolveBaseUri();
            if (!baseUriResult.IsSuccess || baseUriResult.Value == null)
            {
                return ProviderResult<IReadOnlyList<PropertySummaryDto>>.Fail(
                    baseUriResult.ErrorKind,
                    baseUriResult.Message ?? "Invalid Apaleo base URL.");
            }

            var queryParams = new List<KeyValuePair<string, string>>
            {
                new KeyValuePair<string, string>("includeArchived", filter.IncludeArchived ? "true" : "false")
            };

            if (!filter.IncludeTestProperties)
            {
                queryParams.Add(new KeyValuePair<string, string>("status", "Live"));
            }

            if (!string.IsNullOrWhiteSpace(filter.CountryCode))
            {
                queryParams.Add(new KeyValuePair<string, string>("countryCode", filter.CountryCode!.Trim().ToUpperInvariant()));
            }

            // GET /inventory/v1/properties (InventoryPropertiesGet)
            ProviderResult<List<ApaleoPropertyItemDto>> listResult =
                await GetPagedListAsync<ApaleoPropertyListDto, ApaleoPropertyItemDto>(
                    baseUriResult.Value,
                    "inventory/v1/properties",
                    queryParams,
                    dto => dto.Properties,
                    dto => dto.Count,
                    cancellationToken).ConfigureAwait(false);

            if (!listResult.IsSuccess || listResult.Value == null)
            {
                return ProviderResult<IReadOnlyList<PropertySummaryDto>>.Fail(
                    listResult.ErrorKind,
                    listResult.Message ?? "Failed to list Apaleo properties.",
                    listResult.HttpStatusCode,
                    listResult.IsRetryable);
            }

            var summaries = new List<PropertySummaryDto>(listResult.Value.Count);
            for (int i = 0; i < listResult.Value.Count; i++)
            {
                summaries.Add(ApaleoToSnapshotMapper.MapSummary(listResult.Value[i]));
            }

            return ProviderResult<IReadOnlyList<PropertySummaryDto>>.Ok(summaries);
        }

        public async Task<ProviderResult<PropertySnapshot>> GetPropertySnapshotAsync(
            string externalPropertyId,
            PropertyImportOptions options,
            CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(externalPropertyId))
            {
                return ProviderResult<PropertySnapshot>.Fail(
                    ProviderErrorKind.InvalidConfiguration,
                    "externalPropertyId is required.");
            }

            options = options ?? new PropertyImportOptions();
            ProviderResult<Uri> baseUriResult = ResolveBaseUri();
            if (!baseUriResult.IsSuccess || baseUriResult.Value == null)
            {
                return ProviderResult<PropertySnapshot>.Fail(
                    baseUriResult.ErrorKind,
                    baseUriResult.Message ?? "Invalid Apaleo base URL.");
            }

            Uri baseUri = baseUriResult.Value;
            string propertyId = externalPropertyId.Trim();
            string encodedPropertyId = Uri.EscapeDataString(propertyId);
            var warnings = new List<string>();
            DateTimeOffset importedAtUtc = _utcNow();

            // 1. Optional account context for defaultLanguage (AccountAccountsCurrentGet)
            string? accountDefaultLanguage = null;
            ProviderResult<ApaleoAccountDto?> accountResult = await GetOptionalObjectAsync<ApaleoAccountDto>(
                baseUri,
                "account/v1/accounts/current",
                cancellationToken).ConfigureAwait(false);
            if (accountResult.IsSuccess)
            {
                accountDefaultLanguage = accountResult.Value?.DefaultLanguage;
            }
            else if (accountResult.ErrorKind == ProviderErrorKind.Forbidden)
            {
                warnings.Add("Account context endpoint returned 403; falling back to preferred/'en' language.");
            }
            else if (accountResult.ErrorKind == ProviderErrorKind.Unauthorized)
            {
                return FailSnapshot(accountResult);
            }

            // 2. Required property details (InventoryPropertiesByIdGet)
            string propertyPath = BuildPathWithQuery(
                $"inventory/v1/properties/{encodedPropertyId}",
                new[] { new KeyValuePair<string, string>("languages", "all") });
            ProviderResult<ApaleoPropertyDetailDto?> propertyResult = await GetOptionalObjectAsync<ApaleoPropertyDetailDto>(
                baseUri,
                propertyPath,
                cancellationToken).ConfigureAwait(false);
            if (!propertyResult.IsSuccess)
            {
                return FailSnapshot(propertyResult);
            }

            if (propertyResult.Value == null)
            {
                return ProviderResult<PropertySnapshot>.Fail(
                    ProviderErrorKind.NotFound,
                    $"Apaleo property '{propertyId}' returned no content.",
                    (int)HttpStatusCode.NoContent);
            }

            // 3. Required BedRoom unit groups (InventoryUnit-groupsGet)
            ProviderResult<List<ApaleoUnitGroupItemDto>> unitGroupsResult =
                await GetPagedListAsync<ApaleoUnitGroupListDto, ApaleoUnitGroupItemDto>(
                    baseUri,
                    "inventory/v1/unit-groups",
                    new[]
                    {
                        new KeyValuePair<string, string>("propertyId", propertyId),
                        new KeyValuePair<string, string>("unitGroupTypes", "BedRoom")
                    },
                    dto => dto.UnitGroups,
                    dto => dto.Count,
                    cancellationToken).ConfigureAwait(false);
            if (!unitGroupsResult.IsSuccess || unitGroupsResult.Value == null)
            {
                return FailSnapshot(unitGroupsResult);
            }

            // 4. Required active units (InventoryUnitsGet)
            ProviderResult<List<ApaleoUnitItemDto>> unitsResult =
                await GetPagedListAsync<ApaleoUnitListDto, ApaleoUnitItemDto>(
                    baseUri,
                    "inventory/v1/units",
                    new[]
                    {
                        new KeyValuePair<string, string>("propertyId", propertyId),
                        new KeyValuePair<string, string>("status", "Active"),
                        new KeyValuePair<string, string>("expand", "unitGroup")
                    },
                    dto => dto.Units,
                    dto => dto.Count,
                    cancellationToken).ConfigureAwait(false);
            if (!unitsResult.IsSuccess || unitsResult.Value == null)
            {
                return FailSnapshot(unitsResult);
            }

            // 5. Required rate plans (RateplanRate-plansGet)
            ProviderResult<List<ApaleoRatePlanItemDto>> ratePlansResult =
                await GetPagedListAsync<ApaleoRatePlanListDto, ApaleoRatePlanItemDto>(
                    baseUri,
                    "rateplan/v1/rate-plans",
                    new[]
                    {
                        new KeyValuePair<string, string>("propertyId", propertyId),
                        new KeyValuePair<string, string>("unitGroupTypes", "BedRoom"),
                        new KeyValuePair<string, string>("timeSliceTemplate", "OverNight"),
                        new KeyValuePair<string, string>("includeArchived", "false")
                    },
                    dto => dto.RatePlans,
                    dto => dto.Count,
                    cancellationToken).ConfigureAwait(false);
            if (!ratePlansResult.IsSuccess || ratePlansResult.Value == null)
            {
                return FailSnapshot(ratePlansResult);
            }

            // 6. Required nightly rates for selected rate plans (RateplanRate-plansByIdRatesGet)
            List<ApaleoRatePlanItemDto> ratePlans = ratePlansResult.Value;
            var ratePlanIdsToFetch = CollectRatePlanIdsToSample(unitGroupsResult.Value, ratePlans);
            var ratesByRatePlanId = new Dictionary<string, IReadOnlyList<ApaleoRateItemDto>>(StringComparer.OrdinalIgnoreCase);

            int windowDays = options.RateSampleWindowDays > 0 ? options.RateSampleWindowDays : 14;
            string fromDate = importedAtUtc.UtcDateTime.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
            string toDate = importedAtUtc.UtcDateTime.AddDays(windowDays).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

            for (int i = 0; i < ratePlanIdsToFetch.Count; i++)
            {
                string ratePlanId = ratePlanIdsToFetch[i];
                string ratesPath = $"rateplan/v1/rate-plans/{Uri.EscapeDataString(ratePlanId)}/rates";
                ProviderResult<List<ApaleoRateItemDto>> ratesResult =
                    await GetPagedListAsync<ApaleoRateListDto, ApaleoRateItemDto>(
                        baseUri,
                        ratesPath,
                        new[]
                        {
                            new KeyValuePair<string, string>("from", fromDate),
                            new KeyValuePair<string, string>("to", toDate)
                        },
                        dto => dto.Rates,
                        dto => dto.Count,
                        cancellationToken).ConfigureAwait(false);

                if (!ratesResult.IsSuccess || ratesResult.Value == null)
                {
                    if (ratesResult.ErrorKind == ProviderErrorKind.Forbidden)
                    {
                        return ProviderResult<PropertySnapshot>.Fail(
                            ProviderErrorKind.Forbidden,
                            $"Missing required scope 'rates.read' when reading rates for plan '{ratePlanId}'.",
                            ratesResult.HttpStatusCode);
                    }

                    return FailSnapshot(ratesResult);
                }

                ratesByRatePlanId[ratePlanId] = ratesResult.Value;
            }

            // 7. Optional time slice definitions (SettingsPropertiesByPropertyIdTime-slice-definitionsGet)
            IReadOnlyList<ApaleoTimeSliceDefinitionDto>? timeSliceDefinitions = null;
            if (options.IncludeTimeSliceDefinitions)
            {
                ProviderResult<ApaleoTimeSliceDefinitionListDto?> tsResult =
                    await GetOptionalObjectAsync<ApaleoTimeSliceDefinitionListDto>(
                        baseUri,
                        $"settings/v1/properties/{encodedPropertyId}/time-slice-definitions",
                        cancellationToken).ConfigureAwait(false);
                if (tsResult.IsSuccess)
                {
                    timeSliceDefinitions = tsResult.Value?.TimeSliceDefinitions;
                }
                else if (tsResult.ErrorKind == ProviderErrorKind.Forbidden || tsResult.ErrorKind == ProviderErrorKind.NotFound)
                {
                    warnings.Add($"Optional time-slice-definitions endpoint returned HTTP {tsResult.HttpStatusCode}; using default check-in/out times.");
                }
                else if (tsResult.ErrorKind == ProviderErrorKind.Unauthorized)
                {
                    return FailSnapshot(tsResult);
                }
                else
                {
                    warnings.Add($"Optional time-slice-definitions lookup failed ({tsResult.Message}); using default check-in/out times.");
                }
            }

            // 8. Optional unit attributes catalog (InventoryUnit-attributesGet)
            IReadOnlyList<ApaleoUnitAttributeDto>? attributeCatalog = null;
            if (_options.IncludeUnitAttributes)
            {
                ProviderResult<List<ApaleoUnitAttributeDto>> attrResult =
                    await GetPagedListAsync<ApaleoUnitAttributeDefinitionListDto, ApaleoUnitAttributeDto>(
                        baseUri,
                        "inventory/v1/unit-attributes",
                        Array.Empty<KeyValuePair<string, string>>(),
                        dto => dto.UnitAttributes,
                        dto => dto.Count,
                        cancellationToken).ConfigureAwait(false);
                if (attrResult.IsSuccess)
                {
                    attributeCatalog = attrResult.Value;
                }
                else if (attrResult.ErrorKind == ProviderErrorKind.Forbidden || attrResult.ErrorKind == ProviderErrorKind.NotFound)
                {
                    warnings.Add($"Optional unit-attributes endpoint returned HTTP {attrResult.HttpStatusCode}; using inline unit attributes only.");
                }
                else if (attrResult.ErrorKind == ProviderErrorKind.Unauthorized)
                {
                    return FailSnapshot(attrResult);
                }
                else
                {
                    warnings.Add($"Optional unit-attributes lookup failed ({attrResult.Message}); using inline unit attributes only.");
                }
            }

            // 9. Optional services (RateplanServicesGet)
            IReadOnlyList<ApaleoServiceItemDto>? services = null;
            if (options.IncludeOptionalServices)
            {
                ProviderResult<List<ApaleoServiceItemDto>> servicesResult =
                    await GetPagedListAsync<ApaleoServiceListDto, ApaleoServiceItemDto>(
                        baseUri,
                        "rateplan/v1/services",
                        new[] { new KeyValuePair<string, string>("propertyId", propertyId) },
                        dto => dto.Services,
                        dto => dto.Count,
                        cancellationToken).ConfigureAwait(false);
                if (servicesResult.IsSuccess)
                {
                    services = servicesResult.Value;
                }
                else if (servicesResult.ErrorKind == ProviderErrorKind.Forbidden || servicesResult.ErrorKind == ProviderErrorKind.NotFound)
                {
                    warnings.Add($"Optional services endpoint returned HTTP {servicesResult.HttpStatusCode}; continuing without services.");
                }
                else if (servicesResult.ErrorKind == ProviderErrorKind.Unauthorized)
                {
                    return FailSnapshot(servicesResult);
                }
                else
                {
                    warnings.Add($"Optional services lookup failed ({servicesResult.Message}); continuing without services.");
                }
            }

            // 10. Optional scheduled maintenances (OperationsMaintenancesGet)
            IReadOnlyList<ApaleoMaintenanceItemDto>? maintenances = null;
            if (options.IncludeScheduledMaintenances)
            {
                ProviderResult<List<ApaleoMaintenanceItemDto>> maintResult =
                    await GetPagedListAsync<ApaleoMaintenanceListDto, ApaleoMaintenanceItemDto>(
                        baseUri,
                        "operations/v1/maintenances",
                        new[]
                        {
                            new KeyValuePair<string, string>("propertyId", propertyId),
                            new KeyValuePair<string, string>("from", importedAtUtc.ToString("O", CultureInfo.InvariantCulture)),
                            new KeyValuePair<string, string>("to", importedAtUtc.AddDays(1).ToString("O", CultureInfo.InvariantCulture))
                        },
                        dto => dto.Maintenances,
                        dto => dto.Count,
                        cancellationToken).ConfigureAwait(false);
                if (maintResult.IsSuccess)
                {
                    maintenances = maintResult.Value;
                }
                else if (maintResult.ErrorKind == ProviderErrorKind.Forbidden || maintResult.ErrorKind == ProviderErrorKind.NotFound)
                {
                    warnings.Add($"Optional maintenances endpoint returned HTTP {maintResult.HttpStatusCode}; continuing with unit status only.");
                }
                else if (maintResult.ErrorKind == ProviderErrorKind.Unauthorized)
                {
                    return FailSnapshot(maintResult);
                }
                else
                {
                    warnings.Add($"Optional maintenances lookup failed ({maintResult.Message}); continuing with unit status only.");
                }
            }

            PropertySnapshot snapshot = ApaleoToSnapshotMapper.MapSnapshot(
                propertyResult.Value,
                unitGroupsResult.Value,
                unitsResult.Value,
                ratePlans,
                ratesByRatePlanId,
                timeSliceDefinitions,
                attributeCatalog,
                services,
                maintenances,
                options.PreferredLanguage,
                accountDefaultLanguage,
                importedAtUtc,
                warnings);

            return ProviderResult<PropertySnapshot>.Ok(snapshot);
        }

        public void Dispose()
        {
            if (_disposed)
            {
                return;
            }

            _disposed = true;
            _apiHttpClient.Dispose();
            if (_ownsTokenProvider && _tokenProvider is IDisposable disposable)
            {
                disposable.Dispose();
            }
        }

        private ProviderResult<Uri> ResolveBaseUri()
        {
            ProviderCredentials? credentials = _credentialProvider.GetCredentials();
            string candidate = _options.ResolveBaseUrlCandidate(credentials);
            if (!ApaleoOptions.TryResolveAbsoluteUrl(candidate, out Uri? baseUri) || baseUri == null)
            {
                return ProviderResult<Uri>.Fail(
                    ProviderErrorKind.InvalidConfiguration,
                    "Apaleo BaseUrl is missing or still set to PENDING_VERIFICATION.");
            }

            return ProviderResult<Uri>.Ok(baseUri);
        }

        private async Task<ProviderResult<List<TItem>>> GetPagedListAsync<TList, TItem>(
            Uri baseUri,
            string relativePath,
            IReadOnlyList<KeyValuePair<string, string>> baseQueryParams,
            Func<TList, List<TItem>?> itemsSelector,
            Func<TList, long?> countSelector,
            CancellationToken cancellationToken)
            where TList : class
        {
            var collected = new List<TItem>();
            int pageSize = _options.GetEffectivePageSize();

            for (int pageNumber = 1; pageNumber <= MaxPaginationPages; pageNumber++)
            {
                var query = new List<KeyValuePair<string, string>>(baseQueryParams.Count + 2);
                for (int i = 0; i < baseQueryParams.Count; i++)
                {
                    query.Add(baseQueryParams[i]);
                }

                query.Add(new KeyValuePair<string, string>("pageNumber", pageNumber.ToString(CultureInfo.InvariantCulture)));
                query.Add(new KeyValuePair<string, string>("pageSize", pageSize.ToString(CultureInfo.InvariantCulture)));

                string pathWithQuery = BuildPathWithQuery(relativePath, query);
                ProviderResult<TList?> pageResult = await GetOptionalObjectAsync<TList>(
                    baseUri,
                    pathWithQuery,
                    cancellationToken).ConfigureAwait(false);

                if (!pageResult.IsSuccess)
                {
                    return ProviderResult<List<TItem>>.Fail(
                        pageResult.ErrorKind,
                        pageResult.Message ?? $"GET {relativePath} failed.",
                        pageResult.HttpStatusCode,
                        pageResult.IsRetryable);
                }

                // HTTP 204 No Content terminates pagination cleanly (verified Apaleo behavior).
                if (pageResult.Value == null)
                {
                    break;
                }

                List<TItem>? pageItems = itemsSelector(pageResult.Value);
                if (pageItems == null || pageItems.Count == 0)
                {
                    break;
                }

                collected.AddRange(pageItems);

                long? totalCount = countSelector(pageResult.Value);
                if (totalCount.HasValue && collected.Count >= totalCount.Value)
                {
                    break;
                }
            }

            return ProviderResult<List<TItem>>.Ok(collected);
        }

        private async Task<ProviderResult<T?>> GetOptionalObjectAsync<T>(
            Uri baseUri,
            string relativePathAndQuery,
            CancellationToken cancellationToken)
            where T : class
        {
            var requestUri = new Uri(baseUri, relativePathAndQuery);
            using var request = new HttpRequestMessage(HttpMethod.Get, requestUri);

            HttpResponseMessage response;
            try
            {
                response = await _apiHttpClient.SendAsync(request, cancellationToken).ConfigureAwait(false);
            }
            catch (ApaleoTokenException ex)
            {
                return ProviderResult<T?>.Fail(
                    ex.ErrorKind,
                    ex.Message,
                    ex.HttpStatusCode,
                    isRetryable: ex.ErrorKind == ProviderErrorKind.RateLimited ||
                                 ex.ErrorKind == ProviderErrorKind.TransientServerError ||
                                 ex.ErrorKind == ProviderErrorKind.NetworkUnavailable);
            }
            catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
            {
                throw;
            }
            catch (Exception ex) when (ex is HttpRequestException || ex is TaskCanceledException)
            {
                return ProviderResult<T?>.Fail(
                    ProviderErrorKind.NetworkUnavailable,
                    $"Network error calling Apaleo GET '{relativePathAndQuery}': {ex.Message}",
                    isRetryable: true);
            }

            using (response)
            {
                if (response.StatusCode == HttpStatusCode.NoContent)
                {
                    return ProviderResult<T?>.Ok(null);
                }

                if (!response.IsSuccessStatusCode)
                {
                    return await MapHttpErrorAsync<T?>(response, relativePathAndQuery).ConfigureAwait(false);
                }

                string body = await response.Content.ReadAsStringAsync().ConfigureAwait(false);
                if (string.IsNullOrWhiteSpace(body))
                {
                    return ProviderResult<T?>.Ok(null);
                }

                try
                {
                    T? payload = JsonConvert.DeserializeObject<T>(body);
                    return ProviderResult<T?>.Ok(payload);
                }
                catch (JsonException ex)
                {
                    return ProviderResult<T?>.Fail(
                        ProviderErrorKind.UnexpectedPayload,
                        $"Failed to parse JSON response from GET '{relativePathAndQuery}': {ex.Message}",
                        (int)response.StatusCode);
                }
            }
        }

        private static async Task<ProviderResult<T>> MapHttpErrorAsync<T>(
            HttpResponseMessage response,
            string path)
        {
            int statusCode = (int)response.StatusCode;
            switch (response.StatusCode)
            {
                case HttpStatusCode.BadRequest:
                case HttpStatusCode.UnsupportedMediaType:
                    return ProviderResult<T>.Fail(
                        ProviderErrorKind.InvalidConfiguration,
                        $"Apaleo rejected GET '{path}' with HTTP {statusCode}.",
                        statusCode);

                case HttpStatusCode.Unauthorized:
                    return ProviderResult<T>.Fail(
                        ProviderErrorKind.Unauthorized,
                        $"Apaleo authentication failed (HTTP 401) for GET '{path}'.",
                        statusCode);

                case HttpStatusCode.Forbidden:
                    return ProviderResult<T>.Fail(
                        ProviderErrorKind.Forbidden,
                        $"Apaleo denied access (HTTP 403) for GET '{path}'. Verify required read-only scopes/permissions.",
                        statusCode);

                case HttpStatusCode.NotFound:
                    return ProviderResult<T>.Fail(
                        ProviderErrorKind.NotFound,
                        $"Apaleo resource not found (HTTP 404) for GET '{path}'.",
                        statusCode);

                case (HttpStatusCode)422:
                    string validationMessage = await ParseValidationMessagesAsync(response, path).ConfigureAwait(false);
                    return ProviderResult<T>.Fail(
                        ProviderErrorKind.ValidationError,
                        validationMessage,
                        statusCode);

                case (HttpStatusCode)429:
                    return ProviderResult<T>.Fail(
                        ProviderErrorKind.RateLimited,
                        $"Apaleo rate limited GET '{path}' (HTTP 429).",
                        statusCode,
                        isRetryable: true);

                case HttpStatusCode.InternalServerError:
                case HttpStatusCode.ServiceUnavailable:
                    return ProviderResult<T>.Fail(
                        ProviderErrorKind.TransientServerError,
                        $"Apaleo server error (HTTP {statusCode}) for GET '{path}'.",
                        statusCode,
                        isRetryable: true);

                default:
                    return ProviderResult<T>.Fail(
                        ProviderErrorKind.UnexpectedPayload,
                        $"Unexpected Apaleo HTTP {statusCode} for GET '{path}'.",
                        statusCode);
            }
        }

        private static async Task<string> ParseValidationMessagesAsync(HttpResponseMessage response, string path)
        {
            try
            {
                string body = await response.Content.ReadAsStringAsync().ConfigureAwait(false);
                if (!string.IsNullOrWhiteSpace(body))
                {
                    ApaleoMessageItemCollectionDto? dto =
                        JsonConvert.DeserializeObject<ApaleoMessageItemCollectionDto>(body);
                    if (dto?.Messages != null && dto.Messages.Count > 0)
                    {
                        var cleaned = new List<string>(dto.Messages.Count);
                        for (int i = 0; i < dto.Messages.Count; i++)
                        {
                            if (!string.IsNullOrWhiteSpace(dto.Messages[i]))
                            {
                                cleaned.Add(dto.Messages[i].Trim());
                            }
                        }

                        if (cleaned.Count > 0)
                        {
                            return $"Apaleo validation failed for GET '{path}': {string.Join("; ", cleaned)}";
                        }
                    }
                }
            }
            catch
            {
                // Fall through to generic 422 message.
            }

            return $"Apaleo validation failed (HTTP 422) for GET '{path}'.";
        }

        private static List<string> CollectRatePlanIdsToSample(
            IReadOnlyList<ApaleoUnitGroupItemDto> unitGroups,
            IReadOnlyList<ApaleoRatePlanItemDto> ratePlans)
        {
            var ids = new List<string>();
            var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            var ratePlansById = new Dictionary<string, ApaleoRatePlanItemDto>(StringComparer.OrdinalIgnoreCase);

            for (int i = 0; i < ratePlans.Count; i++)
            {
                string? id = ratePlans[i].Id;
                if (!string.IsNullOrWhiteSpace(id))
                {
                    ratePlansById[id!] = ratePlans[i];
                }
            }

            for (int i = 0; i < unitGroups.Count; i++)
            {
                ApaleoUnitGroupItemDto group = unitGroups[i];
                if (!string.Equals(group.Type, "BedRoom", StringComparison.OrdinalIgnoreCase) ||
                    string.IsNullOrWhiteSpace(group.Id))
                {
                    continue;
                }

                ApaleoRatePlanItemDto? selected = ApaleoToSnapshotMapper.SelectRepresentativeRatePlan(group.Id!, ratePlans);
                if (selected == null || string.IsNullOrWhiteSpace(selected.Id))
                {
                    continue;
                }

                if (seen.Add(selected.Id!))
                {
                    ids.Add(selected.Id!);
                }

                // If representative plan is derived, also sample its base rate plan so pricing rule can be resolved.
                string? baseId = selected.PricingRule?.BaseRatePlan?.Id;
                if (selected.IsDerived &&
                    !string.IsNullOrWhiteSpace(baseId) &&
                    ratePlansById.ContainsKey(baseId!) &&
                    seen.Add(baseId!))
                {
                    ids.Add(baseId!);
                }
            }

            return ids;
        }

        private static string BuildPathWithQuery(
            string relativePath,
            IReadOnlyList<KeyValuePair<string, string>> queryParams)
        {
            if (queryParams.Count == 0)
            {
                return relativePath;
            }

            var sb = new StringBuilder(relativePath);
            sb.Append('?');
            for (int i = 0; i < queryParams.Count; i++)
            {
                if (i > 0)
                {
                    sb.Append('&');
                }

                sb.Append(Uri.EscapeDataString(queryParams[i].Key));
                sb.Append('=');
                sb.Append(Uri.EscapeDataString(queryParams[i].Value));
            }

            return sb.ToString();
        }

        private static ProviderResult<PropertySnapshot> FailSnapshot<T>(ProviderResult<T> failed)
            => ProviderResult<PropertySnapshot>.Fail(
                failed.ErrorKind,
                failed.Message ?? "Failed to import property snapshot from Apaleo.",
                failed.HttpStatusCode,
                failed.IsRetryable);

        private sealed class NonDisposingHandler : DelegatingHandler
        {
            public NonDisposingHandler(HttpMessageHandler innerHandler)
                : base(innerHandler)
            {
            }

            protected override void Dispose(bool disposing)
            {
                // Intentionally leave caller-owned transport handler undisposed.
            }
        }
    }
}
