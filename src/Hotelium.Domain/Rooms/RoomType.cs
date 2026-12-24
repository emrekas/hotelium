using System;
using System.Collections.Generic;
using Hotelium.Domain.Building;
using Hotelium.Domain.Common;
using Hotelium.Domain.Properties;

namespace Hotelium.Domain.Rooms
{
    /// <summary>
    /// Guest room blueprint / category aggregate root enforcing INV-08 rate clamping.
    /// </summary>
    public sealed class RoomType
    {
        private readonly List<string> _attributeTags;

        public RoomTypeId Id { get; }
        public UnitExternalRef? ExternalRef { get; }
        public string Code { get; }
        public string Name { get; }
        public string Description { get; }
        public RoomArchetype Archetype { get; }
        public int MaxOccupancy { get; }
        public int? Rank { get; }
        public RoomSizeSpec MinSize { get; }
        public Money CostPerTile { get; }
        public Money FixtureKitCost { get; }
        public Money BaseNightlyPrice { get; }
        public Money PlayerNightlyRate { get; private set; }
        public float BaseQuality { get; }
        public ProgressionTier UnlockTier { get; }
        public bool IsUnlocked { get; private set; }
        public int ImportedUnitCount { get; }
        public IReadOnlyList<string> AttributeTags => _attributeTags;

        public RoomType(
            RoomTypeId id,
            UnitExternalRef? externalRef,
            string code,
            string name,
            string description,
            RoomArchetype archetype,
            int maxOccupancy,
            int? rank,
            RoomSizeSpec minSize,
            Money costPerTile,
            Money fixtureKitCost,
            Money baseNightlyPrice,
            float baseQuality,
            ProgressionTier unlockTier,
            bool isUnlocked,
            int importedUnitCount,
            IEnumerable<string>? attributeTags = null)
        {
            if (id.IsEmpty) throw new ArgumentException("RoomTypeId cannot be empty.", nameof(id));
            if (string.IsNullOrWhiteSpace(code)) throw new ArgumentException("RoomType code cannot be empty.", nameof(code));
            if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("RoomType name cannot be empty.", nameof(name));
            if (maxOccupancy < 1) throw new ArgumentOutOfRangeException(nameof(maxOccupancy), maxOccupancy, "MaxOccupancy must be >= 1.");
            if (baseNightlyPrice.Amount <= 0m) throw new ArgumentOutOfRangeException(nameof(baseNightlyPrice), "BaseNightlyPrice must be > 0.");

            costPerTile.EnsureSameCurrency(fixtureKitCost);
            costPerTile.EnsureSameCurrency(baseNightlyPrice);

            Id = id;
            ExternalRef = externalRef;
            Code = code.Trim();
            Name = name.Trim();
            Description = description ?? string.Empty;
            Archetype = archetype;
            MaxOccupancy = maxOccupancy;
            Rank = rank;
            MinSize = minSize;
            CostPerTile = costPerTile;
            FixtureKitCost = fixtureKitCost;
            BaseNightlyPrice = baseNightlyPrice;
            PlayerNightlyRate = baseNightlyPrice;
            BaseQuality = Math.Max(0f, Math.Min(100f, baseQuality));
            UnlockTier = unlockTier;
            IsUnlocked = isUnlocked;
            ImportedUnitCount = Math.Max(0, importedUnitCount);
            _attributeTags = attributeTags != null ? new List<string>(attributeTags) : new List<string>();
        }

        public static RoomType Rehydrate(
            RoomTypeId id,
            UnitExternalRef? externalRef,
            string code,
            string name,
            string description,
            RoomArchetype archetype,
            int maxOccupancy,
            int? rank,
            RoomSizeSpec minSize,
            Money costPerTile,
            Money fixtureKitCost,
            Money baseNightlyPrice,
            Money playerNightlyRate,
            float baseQuality,
            ProgressionTier unlockTier,
            bool isUnlocked,
            int importedUnitCount,
            IEnumerable<string>? attributeTags = null)
        {
            baseNightlyPrice.EnsureSameCurrency(playerNightlyRate);

            var rt = new RoomType(
                id,
                externalRef,
                code,
                name,
                description,
                archetype,
                maxOccupancy,
                rank,
                minSize,
                costPerTile,
                fixtureKitCost,
                baseNightlyPrice,
                baseQuality,
                unlockTier,
                isUnlocked,
                importedUnitCount,
                attributeTags)
            {
                PlayerNightlyRate = playerNightlyRate
            };
            return rt;
        }

        public Money CalculateBuildCost(RoomRect bounds)
            => (CostPerTile * bounds.Area) + FixtureKitCost;

        public Money GetMinAllowedRate(decimal minMultiplier = 0.50m)
            => BaseNightlyPrice * minMultiplier;

        public Money GetMaxAllowedRate(decimal maxMultiplier = 2.00m)
            => BaseNightlyPrice * maxMultiplier;

        /// <summary>
        /// Updates PlayerNightlyRate clamped to [minMultiplier * Base, maxMultiplier * Base] (INV-08, FR-040).
        /// Does not alter already-confirmed reservations' LockedNightlyRate.
        /// </summary>
        public Money SetRate(decimal nightlyAmount, decimal minMultiplier = 0.50m, decimal maxMultiplier = 2.00m)
        {
            if (minMultiplier <= 0m || maxMultiplier < minMultiplier)
            {
                throw new ArgumentException("Rate multipliers must satisfy 0 < minMultiplier <= maxMultiplier.");
            }

            Money min = GetMinAllowedRate(minMultiplier);
            Money max = GetMaxAllowedRate(maxMultiplier);
            Money candidate = new Money(nightlyAmount, BaseNightlyPrice.CurrencyCode);
            PlayerNightlyRate = candidate.Clamp(min, max);
            return PlayerNightlyRate;
        }

        public void Unlock()
        {
            IsUnlocked = true;
        }
    }
}
