using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace Hotelium.Application.Abstractions
{
    public enum ProviderErrorKind
    {
        None = 0,
        InvalidConfiguration = 1,
        Unauthorized = 2,
        Forbidden = 3,
        NotFound = 4,
        ValidationError = 5,
        RateLimited = 6,
        TransientServerError = 7,
        NetworkUnavailable = 8,
        UnexpectedPayload = 9
    }

    public sealed class ProviderResult<T>
    {
        public bool IsSuccess { get; }
        public T? Value { get; }
        public ProviderErrorKind ErrorKind { get; }
        public int? HttpStatusCode { get; }
        public string? Message { get; }
        public bool IsRetryable { get; }

        private ProviderResult(
            bool isSuccess,
            T? value,
            ProviderErrorKind errorKind,
            int? httpStatusCode,
            string? message,
            bool isRetryable)
        {
            IsSuccess = isSuccess;
            Value = value;
            ErrorKind = errorKind;
            HttpStatusCode = httpStatusCode;
            Message = message;
            IsRetryable = isRetryable;
        }

        public static ProviderResult<T> Ok(T value)
            => new ProviderResult<T>(true, value, ProviderErrorKind.None, null, null, false);

        public static ProviderResult<T> Fail(
            ProviderErrorKind errorKind,
            string message,
            int? httpStatusCode = null,
            bool isRetryable = false)
            => new ProviderResult<T>(false, default, errorKind, httpStatusCode, message, isRetryable);
    }

    public sealed class ProviderConnectionStatus
    {
        public bool IsConnected { get; set; }
        public string ProviderName { get; set; } = string.Empty;
        public string? AccountCode { get; set; }
        public string? DefaultLanguage { get; set; }
        public string? Message { get; set; }
    }

    public sealed class PropertySummaryDto
    {
        public string ProviderName { get; set; } = string.Empty;
        public string ExternalPropertyId { get; set; } = string.Empty;
        public string ExternalCode { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string City { get; set; } = string.Empty;
        public string CountryCode { get; set; } = string.Empty;
        public string CurrencyCode { get; set; } = string.Empty;
        public string TimeZone { get; set; } = "UTC";
        public bool IsTestProperty { get; set; }
        public bool IsArchived { get; set; }
        public int? UnitCountHint { get; set; }
    }

    public sealed class PropertyBrowserFilter
    {
        public bool IncludeTestProperties { get; set; } = true;
        public bool IncludeArchived { get; set; } = false;
        public string? CountryCode { get; set; }
        public string? PreferredLanguage { get; set; } = "en";
    }

    public sealed class PropertyImportOptions
    {
        public string PreferredLanguage { get; set; } = "en";
        public bool IncludeOptionalServices { get; set; } = false;
        public bool IncludeTimeSliceDefinitions { get; set; } = true;
        public bool IncludeScheduledMaintenances { get; set; } = false;
        public int RateSampleWindowDays { get; set; } = 14;
    }

    /// <summary>
    /// Strictly read-only external property discovery and snapshot import port (ADR-005, ADR-015).
    /// Implementations must never call write endpoints or export PII/legal/banking data.
    /// </summary>
    public interface IHotelDataProvider
    {
        string ProviderName { get; }

        Task<ProviderResult<ProviderConnectionStatus>> TestConnectionAsync(
            CancellationToken cancellationToken = default);

        Task<ProviderResult<IReadOnlyList<PropertySummaryDto>>> BrowsePropertiesAsync(
            PropertyBrowserFilter filter,
            CancellationToken cancellationToken = default);

        Task<ProviderResult<PropertySnapshot>> GetPropertySnapshotAsync(
            string externalPropertyId,
            PropertyImportOptions options,
            CancellationToken cancellationToken = default);
    }
}
