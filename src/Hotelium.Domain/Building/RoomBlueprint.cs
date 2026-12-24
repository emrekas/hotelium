using System;
using System.Collections.Generic;
using Hotelium.Domain.Common;

namespace Hotelium.Domain.Building
{
    public sealed class RoomBlueprint
    {
        private readonly List<string> _installedFurnitureKeys;

        public Guid Id { get; }
        public string Name { get; }
        public RoomCategory Category { get; }
        public RoomTypeId? RoomTypeId { get; }
        public int Width { get; }
        public int Height { get; }
        public IReadOnlyList<string> InstalledFurnitureKeys => _installedFurnitureKeys;
        public decimal EstimatedCost { get; }

        public RoomBlueprint(
            Guid id,
            string name,
            RoomCategory category,
            RoomTypeId? roomTypeId,
            int width,
            int height,
            IEnumerable<string>? installedFurnitureKeys,
            decimal estimatedCost)
        {
            if (id == Guid.Empty) throw new ArgumentException("Blueprint Id cannot be empty.", nameof(id));
            if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("Blueprint Name cannot be empty.", nameof(name));
            if (width < 1 || height < 1) throw new ArgumentOutOfRangeException(nameof(width), "Blueprint dimensions must be >= 1.");

            Id = id;
            Name = name.Trim();
            Category = category;
            RoomTypeId = roomTypeId;
            Width = width;
            Height = height;
            _installedFurnitureKeys = installedFurnitureKeys != null
                ? new List<string>(installedFurnitureKeys)
                : new List<string>();
            EstimatedCost = Math.Max(0m, estimatedCost);
        }
    }
}
