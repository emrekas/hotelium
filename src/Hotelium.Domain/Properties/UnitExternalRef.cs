using System;

namespace Hotelium.Domain.Properties
{
    /// <summary>
    /// Provider-agnostic link back to an external property/room-type/unit ID.
    /// </summary>
    public sealed class UnitExternalRef : IEquatable<UnitExternalRef>
    {
        public string ProviderName { get; }
        public string ExternalId { get; }
        public string? ExternalCode { get; }

        public UnitExternalRef(string providerName, string externalId, string? externalCode = null)
        {
            if (string.IsNullOrWhiteSpace(providerName))
            {
                throw new ArgumentException("ProviderName cannot be empty.", nameof(providerName));
            }

            if (string.IsNullOrWhiteSpace(externalId))
            {
                throw new ArgumentException("ExternalId cannot be empty.", nameof(externalId));
            }

            ProviderName = providerName.Trim();
            ExternalId = externalId.Trim();
            ExternalCode = string.IsNullOrWhiteSpace(externalCode) ? null : externalCode!.Trim();
        }

        public bool Equals(UnitExternalRef? other)
        {
            if (other is null) return false;
            if (ReferenceEquals(this, other)) return true;
            return string.Equals(ProviderName, other.ProviderName, StringComparison.Ordinal) &&
                   string.Equals(ExternalId, other.ExternalId, StringComparison.Ordinal) &&
                   string.Equals(ExternalCode, other.ExternalCode, StringComparison.Ordinal);
        }

        public override bool Equals(object? obj) => Equals(obj as UnitExternalRef);

        public override int GetHashCode()
        {
            unchecked
            {
                int hash = 17;
                hash = (hash * 31) + StringComparer.Ordinal.GetHashCode(ProviderName);
                hash = (hash * 31) + StringComparer.Ordinal.GetHashCode(ExternalId);
                hash = (hash * 31) + StringComparer.Ordinal.GetHashCode(ExternalCode ?? string.Empty);
                return hash;
            }
        }

        public override string ToString() => $"{ProviderName}:{ExternalId}";
    }
}
