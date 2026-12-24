using System;
using System.Collections.Generic;
using Hotelium.Domain.Common;

namespace Hotelium.Domain.Guests
{
    /// <summary>
    /// Fictional generated guest entity (never real guest PII — NFR-005).
    /// </summary>
    public sealed class Guest
    {
        private readonly List<string> _preferences;
        private readonly List<GuestTrait> _traits;

        public GuestId Id { get; }
        public string DisplayName { get; }
        public GuestSegment Segment { get; }
        public int PartySize { get; }
        public int DesiredStayNights { get; }
        public Money FairPriceBudget { get; }
        public float PriceSensitivity { get; }
        public float ServiceExpectation { get; }
        public IReadOnlyList<string> Preferences => _preferences;
        public IReadOnlyList<GuestTrait> Traits => _traits;

        public Guest(
            GuestId id,
            string displayName,
            GuestSegment segment,
            int partySize,
            int desiredStayNights,
            Money fairPriceBudget,
            float priceSensitivity,
            float serviceExpectation,
            IEnumerable<string>? preferences = null,
            IEnumerable<GuestTrait>? traits = null)
        {
            if (id.IsEmpty) throw new ArgumentException("GuestId cannot be empty.", nameof(id));
            if (string.IsNullOrWhiteSpace(displayName)) throw new ArgumentException("DisplayName cannot be empty.", nameof(displayName));
            if (partySize < 1) throw new ArgumentOutOfRangeException(nameof(partySize), partySize, "PartySize must be >= 1.");
            if (desiredStayNights < 1) throw new ArgumentOutOfRangeException(nameof(desiredStayNights), desiredStayNights, "DesiredStayNights must be >= 1.");

            Id = id;
            DisplayName = displayName.Trim();
            Segment = segment;
            PartySize = partySize;
            DesiredStayNights = desiredStayNights;
            FairPriceBudget = fairPriceBudget;
            PriceSensitivity = Clamp01(priceSensitivity);
            ServiceExpectation = Clamp01(serviceExpectation);
            _preferences = preferences != null ? new List<string>(preferences) : new List<string>();
            _traits = traits != null ? new List<GuestTrait>(traits) : new List<GuestTrait>();
        }

        public bool HasTrait(GuestTrait trait)
        {
            for (int i = 0; i < _traits.Count; i++)
            {
                if (_traits[i] == trait) return true;
            }

            return false;
        }

        private static float Clamp01(float value)
        {
            if (value < 0f) return 0f;
            if (value > 1f) return 1f;
            return value;
        }
    }
}
