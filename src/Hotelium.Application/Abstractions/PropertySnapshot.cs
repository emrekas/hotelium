using System;
using System.Collections.Generic;
using System.Text;
using Hotelium.Domain.Common;
using Hotelium.Domain.Properties;

namespace Hotelium.Application.Abstractions
{
    /// <summary>
    /// Provider-agnostic imported property snapshot persisted offline by IPropertySnapshotCache.
    /// Contains zero PII, legal entity, tax, or banking fields (FR-006, NFR-005, R-06).
    /// </summary>
    public sealed class PropertySnapshot
    {
        public const int CurrentSnapshotSchemaVersion = 1;

        public int SnapshotSchemaVersion { get; set; } = CurrentSnapshotSchemaVersion;
        public string ProviderName { get; set; } = string.Empty;
        public string ExternalPropertyId { get; set; } = string.Empty;
        public string ExternalCode { get; set; } = string.Empty;
        public DateTimeOffset ImportedAtUtc { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public bool IsTestProperty { get; set; }
        public AddressSnapshot Location { get; set; } = new AddressSnapshot();
        public string TimeZone { get; set; } = "UTC";
        public string CurrencyCode { get; set; } = "EUR";
        public int CheckInMinuteOfDay { get; set; } = 900;   // 15:00 fallback
        public int CheckOutMinuteOfDay { get; set; } = 660;  // 11:00 fallback
        public List<RoomTypeSnapshot> RoomTypes { get; set; } = new List<RoomTypeSnapshot>();
        public List<UnitSnapshot> Units { get; set; } = new List<UnitSnapshot>();
        public List<string> Warnings { get; set; } = new List<string>();
    }

    public sealed class AddressSnapshot
    {
        public string Line1 { get; set; } = string.Empty;
        public string? Line2 { get; set; }
        public string PostalCode { get; set; } = string.Empty;
        public string City { get; set; } = string.Empty;
        public string? RegionCode { get; set; }
        public string CountryCode { get; set; } = string.Empty;

        public AddressInfo ToDomain()
            => new AddressInfo(Line1, Line2, PostalCode, City, RegionCode, CountryCode);

        public static AddressSnapshot FromDomain(AddressInfo info)
            => new AddressSnapshot
            {
                Line1 = info.Line1,
                Line2 = info.Line2,
                PostalCode = info.PostalCode,
                City = info.City,
                RegionCode = info.RegionCode,
                CountryCode = info.CountryCode
            };
    }

    public sealed class RoomTypeSnapshot
    {
        public string ExternalId { get; set; } = string.Empty;
        public string Code { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public int MaxPersons { get; set; } = 2;
        public int? Rank { get; set; }
        public int MemberCount { get; set; }
        public RoomArchetype SuggestedArchetype { get; set; } = RoomArchetype.StandardDouble;
        public decimal? BasePriceAmount { get; set; }
        public string BasePriceSourceNote { get; set; } = string.Empty;
        public List<string> AttributeTags { get; set; } = new List<string>();
    }

    public sealed class UnitSnapshot
    {
        public string ExternalId { get; set; } = string.Empty;
        public string UnitNumber { get; set; } = string.Empty;
        public string? ExternalRoomTypeId { get; set; }
        public int MaxPersons { get; set; } = 2;
        public List<string> AttributeTags { get; set; } = new List<string>();
        public UnitCondition InitialCondition { get; set; } = UnitCondition.Clean;
        public MaintenanceState InitialMaintenance { get; set; } = MaintenanceState.None;
        public int? FloorHint { get; set; }
    }

    public sealed class CachedPropertySummaryDto
    {
        public string CacheKey { get; set; } = string.Empty;
        public string ProviderName { get; set; } = string.Empty;
        public string ExternalPropertyId { get; set; } = string.Empty;
        public string ExternalCode { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string City { get; set; } = string.Empty;
        public string CountryCode { get; set; } = string.Empty;
        public string CurrencyCode { get; set; } = "EUR";
        public bool IsTestProperty { get; set; }
        public int RoomTypeCount { get; set; }
        public int UnitCount { get; set; }
        public DateTimeOffset ImportedAtUtc { get; set; }
    }

    public static class SnapshotCacheKeyHelper
    {
        public static string BuildKey(string providerName, string externalPropertyId)
        {
            return $"{Sanitize(providerName)}_{Sanitize(externalPropertyId)}";
        }

        public static string Sanitize(string raw)
        {
            if (string.IsNullOrWhiteSpace(raw))
            {
                return "unknown";
            }

            var sb = new StringBuilder(raw.Length);
            string trimmed = raw.Trim();
            for (int i = 0; i < trimmed.Length; i++)
            {
                char c = trimmed[i];
                if ((c >= 'a' && c <= 'z') || (c >= 'A' && c <= 'Z') ||
                    (c >= '0' && c <= '9') || c == '-' || c == '_')
                {
                    sb.Append(c);
                }
                else
                {
                    sb.Append('_');
                }
            }

            return sb.ToString();
        }
    }
}
