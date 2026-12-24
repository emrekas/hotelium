using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Hotelium.Application.Abstractions;
using Newtonsoft.Json;

namespace Hotelium.Infrastructure.Apaleo
{
    public interface IOAuthTokenProvider
    {
        Task<ProviderResult<string>> GetAccessTokenAsync(
            bool forceRefresh = false,
            CancellationToken cancellationToken = default);
    }

    public sealed class ApaleoTokenException : Exception
    {
        public ProviderErrorKind ErrorKind { get; }
        public int? HttpStatusCode { get; }

        public ApaleoTokenException(ProviderErrorKind errorKind, string message, int? httpStatusCode = null)
            : base(message)
        {
            ErrorKind = errorKind;
            HttpStatusCode = httpStatusCode;
        }
    }

    /// <summary>
    /// Thread-safe OAuth 2.0 client_credentials token provider using a dedicated HttpClient
    /// isolated from <see cref="ReadOnlyGuardHandler"/>. Tokens are held in memory only.
    /// </summary>
    public sealed class OAuthClientCredentialsTokenProvider : IOAuthTokenProvider, IDisposable
    {
        private readonly ApaleoOptions _options;
        private readonly ICredentialProvider _credentialProvider;
        private readonly HttpClient _httpClient;
        private readonly bool _disposeHttpClient;
        private readonly Func<DateTimeOffset> _utcNow;
        private readonly SemaphoreSlim _refreshLock = new SemaphoreSlim(1, 1);

        private string? _cachedToken;
        private DateTimeOffset _expiresAtUtc = DateTimeOffset.MinValue;
        private bool _disposed;

        public OAuthClientCredentialsTokenProvider(
            ApaleoOptions options,
            ICredentialProvider credentialProvider,
            HttpMessageHandler? tokenHttpHandler = null,
            Func<DateTimeOffset>? utcNow = null)
        {
            _options = options ?? throw new ArgumentNullException(nameof(options));
            _credentialProvider = credentialProvider ?? throw new ArgumentNullException(nameof(credentialProvider));
            _utcNow = utcNow ?? (() => DateTimeOffset.UtcNow);

            if (tokenHttpHandler != null)
            {
                _httpClient = new HttpClient(tokenHttpHandler, disposeHandler: false)
                {
                    Timeout = _options.RequestTimeout
                };
            }
            else
            {
                _httpClient = new HttpClient
                {
                    Timeout = _options.RequestTimeout
                };
            }

            _disposeHttpClient = true;
        }

        public async Task<ProviderResult<string>> GetAccessTokenAsync(
            bool forceRefresh = false,
            CancellationToken cancellationToken = default)
        {
            if (_disposed)
            {
                throw new ObjectDisposedException(nameof(OAuthClientCredentialsTokenProvider));
            }

            if (!forceRefresh && TryGetCachedToken(out string cached))
            {
                return ProviderResult<string>.Ok(cached);
            }

            await _refreshLock.WaitAsync(cancellationToken).ConfigureAwait(false);
            try
            {
                if (!forceRefresh && TryGetCachedToken(out cached))
                {
                    return ProviderResult<string>.Ok(cached);
                }

                ProviderCredentials? credentials = _credentialProvider.GetCredentials();
                if (credentials == null || !credentials.HasClientCredentials)
                {
                    ClearCachedToken();
                    return ProviderResult<string>.Fail(
                        ProviderErrorKind.InvalidConfiguration,
                        "Apaleo client credentials are not configured.");
                }

                string tokenUrlCandidate = _options.ResolveTokenUrlCandidate(credentials);
                if (!ApaleoOptions.TryResolveTokenUrl(tokenUrlCandidate, out Uri? tokenUri) || tokenUri == null)
                {
                    ClearCachedToken();
                    return ProviderResult<string>.Fail(
                        ProviderErrorKind.InvalidConfiguration,
                        "Apaleo OAuth2 tokenUrl is missing or still set to PENDING_VERIFICATION.");
                }

                var form = new List<KeyValuePair<string, string>>
                {
                    new KeyValuePair<string, string>("grant_type", "client_credentials"),
                    new KeyValuePair<string, string>("client_id", credentials.ClientId),
                    new KeyValuePair<string, string>("client_secret", credentials.ClientSecret)
                };

                string scope = _options.BuildScopeString();
                if (!string.IsNullOrWhiteSpace(scope))
                {
                    form.Add(new KeyValuePair<string, string>("scope", scope));
                }

                using var request = new HttpRequestMessage(HttpMethod.Post, tokenUri)
                {
                    Content = new FormUrlEncodedContent(form)
                };

                HttpResponseMessage response;
                try
                {
                    response = await _httpClient.SendAsync(request, cancellationToken).ConfigureAwait(false);
                }
                catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
                {
                    throw;
                }
                catch (Exception ex) when (ex is HttpRequestException || ex is TaskCanceledException)
                {
                    return ProviderResult<string>.Fail(
                        ProviderErrorKind.NetworkUnavailable,
                        $"Unable to reach Apaleo token endpoint: {ex.Message}",
                        isRetryable: true);
                }

                using (response)
                {
                    if (!response.IsSuccessStatusCode)
                    {
                        return MapTokenError(response.StatusCode);
                    }

                    string body = await response.Content.ReadAsStringAsync().ConfigureAwait(false);
                    TokenResponseDto? payload;
                    try
                    {
                        payload = JsonConvert.DeserializeObject<TokenResponseDto>(body);
                    }
                    catch (JsonException)
                    {
                        ClearCachedToken();
                        return ProviderResult<string>.Fail(
                            ProviderErrorKind.UnexpectedPayload,
                            "Apaleo token endpoint returned malformed JSON.",
                            (int)response.StatusCode);
                    }

                    if (payload == null || string.IsNullOrWhiteSpace(payload.AccessToken))
                    {
                        ClearCachedToken();
                        return ProviderResult<string>.Fail(
                            ProviderErrorKind.UnexpectedPayload,
                            "Apaleo token endpoint response did not contain access_token.",
                            (int)response.StatusCode);
                    }

                    int expiresInSeconds = payload.ExpiresIn.HasValue && payload.ExpiresIn.Value > 0
                        ? payload.ExpiresIn.Value
                        : 300;

                    _cachedToken = payload.AccessToken;
                    _expiresAtUtc = _utcNow().AddSeconds(expiresInSeconds);

                    return ProviderResult<string>.Ok(_cachedToken!);
                }
            }
            finally
            {
                _refreshLock.Release();
            }
        }

        public void Dispose()
        {
            if (_disposed)
            {
                return;
            }

            _disposed = true;
            ClearCachedToken();
            if (_disposeHttpClient)
            {
                _httpClient.Dispose();
            }

            _refreshLock.Dispose();
        }

        private bool TryGetCachedToken(out string token)
        {
            string? current = _cachedToken;
            if (!string.IsNullOrEmpty(current) && _utcNow() < _expiresAtUtc - _options.TokenExpiryMargin)
            {
                token = current!;
                return true;
            }

            token = string.Empty;
            return false;
        }

        private void ClearCachedToken()
        {
            _cachedToken = null;
            _expiresAtUtc = DateTimeOffset.MinValue;
        }

        private static ProviderResult<string> MapTokenError(HttpStatusCode statusCode)
        {
            int code = (int)statusCode;
            if (statusCode == HttpStatusCode.BadRequest || statusCode == HttpStatusCode.Unauthorized)
            {
                return ProviderResult<string>.Fail(
                    ProviderErrorKind.Unauthorized,
                    $"Apaleo token request rejected with HTTP {code}. Verify client credentials and scopes.",
                    code);
            }

            if (statusCode == HttpStatusCode.Forbidden)
            {
                return ProviderResult<string>.Fail(
                    ProviderErrorKind.Forbidden,
                    $"Apaleo token request forbidden (HTTP {code}). Client lacks requested read-only scopes.",
                    code);
            }

            if (code == 429)
            {
                return ProviderResult<string>.Fail(
                    ProviderErrorKind.RateLimited,
                    "Apaleo token endpoint rate limited the request (HTTP 429).",
                    code,
                    isRetryable: true);
            }

            if (statusCode == HttpStatusCode.InternalServerError || statusCode == HttpStatusCode.ServiceUnavailable)
            {
                return ProviderResult<string>.Fail(
                    ProviderErrorKind.TransientServerError,
                    $"Apaleo token endpoint temporarily unavailable (HTTP {code}).",
                    code,
                    isRetryable: true);
            }

            return ProviderResult<string>.Fail(
                ProviderErrorKind.UnexpectedPayload,
                $"Apaleo token request failed with unexpected HTTP {code}.",
                code);
        }

        private sealed class TokenResponseDto
        {
            [JsonProperty("access_token")]
            public string? AccessToken { get; set; }

            [JsonProperty("expires_in")]
            public int? ExpiresIn { get; set; }

            [JsonProperty("token_type")]
            public string? TokenType { get; set; }
        }
    }
}
