using System;
using System.Collections.Generic;
using Hotelium.Application.Abstractions;

namespace Hotelium.Infrastructure.Apaleo
{
    /// <summary>
    /// Configuration options for the strictly read-only Apaleo adapter.
    /// Defaults use the verified Apaleo production/sandbox API and OAuth2 token URLs.
    /// </summary>
    public sealed class ApaleoOptions
    {
        /// <summary>
        /// Verified Apaleo API base URL.
        /// Override via configuration, <see cref="ProviderCredentials.BaseUrl"/>, or HOTELIUM_APALEO_BASE_URL.
        /// </summary>
        public const string DefaultBaseUrl = "https://api.apaleo.com";

        /// <summary>
        /// Verified Apaleo OAuth2 token endpoint URL.
        /// Override via configuration, <see cref="ProviderCredentials.TokenUrl"/>, or HOTELIUM_APALEO_TOKEN_URL.
        /// </summary>
        public const string DefaultTokenUrl = "https://identity.apaleo.com/connect/token";

        /// <summary>
        /// Legacy placeholder sentinel rejected by URL validation when explicitly supplied.
        /// </summary>
        public const string PendingBaseUrlPlaceholder = "https://PENDING_VERIFICATION";

        /// <summary>
        /// Legacy placeholder sentinel rejected by URL validation when explicitly supplied.
        /// </summary>
        public const string PendingTokenUrlPlaceholder = "https://PENDING_VERIFICATION";

        public const int DefaultPageSize = 500;
        public const int MaxPageSize = 500;

        public static readonly IReadOnlyList<string> CoreReadOnlyScopes = new[]
        {
            "unitgroups.read",
            "units.read",
            "rateplans.read",
            "rates.read"
        };

        /// <summary>
        /// Apaleo API base URL. Defaults to <see cref="DefaultBaseUrl"/>.
        /// </summary>
        public string BaseUrl { get; set; } = DefaultBaseUrl;

        /// <summary>
        /// OAuth2 client-credentials token endpoint URL. Defaults to <see cref="DefaultTokenUrl"/>.
        /// </summary>
        public string TokenUrl { get; set; } = DefaultTokenUrl;

        /// <summary>
        /// Items per page requested on paginated GET endpoints (1..500, default 500).
        /// </summary>
        public int PageSize { get; set; } = DefaultPageSize;

        /// <summary>
        /// Per-request HTTP timeout.
        /// </summary>
        public TimeSpan RequestTimeout { get; set; } = TimeSpan.FromSeconds(30);

        /// <summary>
        /// Maximum retry attempts after an initial transient failure (HTTP 429, 500, or 503).
        /// Default 2 means up to 3 total attempts.
        /// </summary>
        public int MaxRetryAttempts { get; set; } = 2;

        /// <summary>
        /// Base exponential backoff delay when Retry-After header is absent.
        /// </summary>
        public TimeSpan InitialRetryDelay { get; set; } = TimeSpan.FromMilliseconds(250);

        /// <summary>
        /// Upper bound for backoff or Retry-After wait durations.
        /// </summary>
        public TimeSpan MaxRetryDelay { get; set; } = TimeSpan.FromSeconds(10);

        /// <summary>
        /// Proactive refresh margin subtracted from OAuth2 token expiration time.
        /// </summary>
        public TimeSpan TokenExpiryMargin { get; set; } = TimeSpan.FromSeconds(60);

        /// <summary>
        /// Optional toggle to fetch GET /inventory/v1/unit-attributes during snapshot import.
        /// </summary>
        public bool IncludeUnitAttributes { get; set; } = false;

        /// <summary>
        /// Whether to send an explicit <c>scope</c> parameter on OAuth2 client_credentials token requests.
        /// Defaults to <c>false</c> because Apaleo Identity Connect issues pre-configured client scopes
        /// (and fine-grained clients reject explicit API scopes with <c>invalid_scope</c>).
        /// </summary>
        public bool SendExplicitScopes { get; set; } = false;

        /// <summary>
        /// Optional toggle to include read-only optional scopes when <see cref="SendExplicitScopes"/> is <c>true</c>.
        /// </summary>
        public bool RequestOptionalReadScopes { get; set; } = false;

        public int GetEffectivePageSize()
        {
            if (PageSize < 1) return 1;
            if (PageSize > MaxPageSize) return MaxPageSize;
            return PageSize;
        }

        public string BuildScopeString()
        {
            if (!SendExplicitScopes)
            {
                return string.Empty;
            }

            if (!RequestOptionalReadScopes)
            {
                return string.Join(" ", CoreReadOnlyScopes);
            }

            return string.Join(" ", new[]
            {
                "unitgroups.read",
                "units.read",
                "rateplans.read",
                "rates.read",
                "settings.read",
                "unitattributes.read",
                "services.read",
                "maintenances.read"
            });
        }

        public static bool TryResolveAbsoluteUrl(string? candidate, out Uri? uri)
        {
            uri = null;
            if (string.IsNullOrWhiteSpace(candidate))
            {
                return false;
            }

            string trimmed = candidate!.Trim();
            if (trimmed.IndexOf("PENDING_VERIFICATION", StringComparison.OrdinalIgnoreCase) >= 0)
            {
                return false;
            }

            if (!Uri.TryCreate(trimmed, UriKind.Absolute, out Uri? parsed))
            {
                return false;
            }

            if (!string.Equals(parsed.Scheme, Uri.UriSchemeHttp, StringComparison.OrdinalIgnoreCase) &&
                !string.Equals(parsed.Scheme, Uri.UriSchemeHttps, StringComparison.OrdinalIgnoreCase))
            {
                return false;
            }

            uri = EnsureTrailingSlash(parsed);
            return true;
        }

        public static bool TryResolveTokenUrl(string? candidate, out Uri? uri)
        {
            uri = null;
            if (string.IsNullOrWhiteSpace(candidate))
            {
                return false;
            }

            string trimmed = candidate!.Trim();
            if (trimmed.IndexOf("PENDING_VERIFICATION", StringComparison.OrdinalIgnoreCase) >= 0)
            {
                return false;
            }

            if (!Uri.TryCreate(trimmed, UriKind.Absolute, out Uri? parsed))
            {
                return false;
            }

            if (!string.Equals(parsed.Scheme, Uri.UriSchemeHttp, StringComparison.OrdinalIgnoreCase) &&
                !string.Equals(parsed.Scheme, Uri.UriSchemeHttps, StringComparison.OrdinalIgnoreCase))
            {
                return false;
            }

            uri = parsed;
            return true;
        }

        public string ResolveBaseUrlCandidate(ProviderCredentials? credentials)
            => !string.IsNullOrWhiteSpace(credentials?.BaseUrl) ? credentials!.BaseUrl! : BaseUrl;

        public string ResolveTokenUrlCandidate(ProviderCredentials? credentials)
            => !string.IsNullOrWhiteSpace(credentials?.TokenUrl) ? credentials!.TokenUrl! : TokenUrl;

        private static Uri EnsureTrailingSlash(Uri uri)
        {
            string value = uri.AbsoluteUri;
            return value.EndsWith("/", StringComparison.Ordinal)
                ? uri
                : new Uri(value + "/", UriKind.Absolute);
        }
    }
}
