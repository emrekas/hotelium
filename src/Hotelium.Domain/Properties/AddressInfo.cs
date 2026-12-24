using System;

namespace Hotelium.Domain.Properties
{
    /// <summary>
    /// Immutable location metadata imported from a property provider (no PII / legal entity data).
    /// </summary>
    public sealed class AddressInfo : IEquatable<AddressInfo>
    {
        public string Line1 { get; }
        public string? Line2 { get; }
        public string PostalCode { get; }
        public string City { get; }
        public string? RegionCode { get; }
        public string CountryCode { get; }

        public AddressInfo(
            string line1,
            string? line2,
            string postalCode,
            string city,
            string? regionCode,
            string countryCode)
        {
            Line1 = line1 ?? string.Empty;
            Line2 = line2;
            PostalCode = postalCode ?? string.Empty;
            City = city ?? string.Empty;
            RegionCode = regionCode;
            CountryCode = string.IsNullOrWhiteSpace(countryCode) ? string.Empty : countryCode.Trim().ToUpperInvariant();
        }

        public bool Equals(AddressInfo? other)
        {
            if (other is null) return false;
            if (ReferenceEquals(this, other)) return true;
            return Line1 == other.Line1 &&
                   Line2 == other.Line2 &&
                   PostalCode == other.PostalCode &&
                   City == other.City &&
                   RegionCode == other.RegionCode &&
                   CountryCode == other.CountryCode;
        }

        public override bool Equals(object? obj) => Equals(obj as AddressInfo);

        public override int GetHashCode()
        {
            unchecked
            {
                int hash = 17;
                hash = (hash * 31) + StringComparer.Ordinal.GetHashCode(Line1);
                hash = (hash * 31) + StringComparer.Ordinal.GetHashCode(Line2 ?? string.Empty);
                hash = (hash * 31) + StringComparer.Ordinal.GetHashCode(PostalCode);
                hash = (hash * 31) + StringComparer.Ordinal.GetHashCode(City);
                hash = (hash * 31) + StringComparer.Ordinal.GetHashCode(RegionCode ?? string.Empty);
                hash = (hash * 31) + StringComparer.Ordinal.GetHashCode(CountryCode);
                return hash;
            }
        }
    }
}
