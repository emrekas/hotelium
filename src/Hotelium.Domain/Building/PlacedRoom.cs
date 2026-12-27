using System;
using System.Collections.Generic;
using Hotelium.Domain.Common;

namespace Hotelium.Domain.Building
{
    public sealed class PlacedRoom
    {
        private readonly List<DoorPlacement> _doors;
        private readonly List<string> _installedFurnitureKeys;

        public PlacedRoomId Id { get; }
        public RoomCategory Category { get; }
        public RoomTypeId? RoomTypeId { get; }
        public UnitId? LinkedUnitId { get; private set; }
        public RoomRect Bounds { get; }
        public IReadOnlyList<DoorPlacement> Doors => _doors;
        public IReadOnlyList<string> InstalledFurnitureKeys => _installedFurnitureKeys;
        public Money BuildCostPaid { get; }
        public bool IsConnectedToEntrance { get; private set; }
        public bool IsConnectedToReception { get; private set; }
        public GridCoord WorkAnchorTile { get; }
        public int FloorIndex { get; private set; }

        public PlacedRoom(
            PlacedRoomId id,
            RoomCategory category,
            RoomTypeId? roomTypeId,
            UnitId? linkedUnitId,
            RoomRect bounds,
            IEnumerable<DoorPlacement> doors,
            Money buildCostPaid,
            GridCoord? workAnchorTile = null,
            IEnumerable<string>? installedFurnitureKeys = null,
            int floorIndex = 0)
        {
            if (id.IsEmpty) throw new ArgumentException("PlacedRoomId cannot be empty.", nameof(id));
            if (doors is null) throw new ArgumentNullException(nameof(doors));
            if (category == RoomCategory.GuestRoom && (!roomTypeId.HasValue || roomTypeId.Value.IsEmpty))
            {
                throw new ArgumentException("GuestRoom requires a non-empty RoomTypeId.", nameof(roomTypeId));
            }
            if (floorIndex < 0) throw new ArgumentOutOfRangeException(nameof(floorIndex), "FloorIndex cannot be negative.");

            Id = id;
            Category = category;
            RoomTypeId = roomTypeId;
            LinkedUnitId = linkedUnitId;
            Bounds = bounds;
            _doors = new List<DoorPlacement>(doors);
            _installedFurnitureKeys = installedFurnitureKeys != null ? new List<string>(installedFurnitureKeys) : new List<string>();
            BuildCostPaid = buildCostPaid;
            WorkAnchorTile = workAnchorTile ?? bounds.CenterTile;
            FloorIndex = floorIndex;
        }

        public static PlacedRoom Rehydrate(
            PlacedRoomId id,
            RoomCategory category,
            RoomTypeId? roomTypeId,
            UnitId? linkedUnitId,
            RoomRect bounds,
            IEnumerable<DoorPlacement> doors,
            Money buildCostPaid,
            bool isConnectedToEntrance,
            bool isConnectedToReception,
            GridCoord workAnchorTile,
            IEnumerable<string>? installedFurnitureKeys = null,
            int floorIndex = 0)
        {
            var room = new PlacedRoom(id, category, roomTypeId, linkedUnitId, bounds, doors, buildCostPaid, workAnchorTile, installedFurnitureKeys, floorIndex)
            {
                IsConnectedToEntrance = isConnectedToEntrance,
                IsConnectedToReception = isConnectedToReception
            };
            return room;
        }

        public int CountFurniture(string itemKey)
        {
            if (string.IsNullOrEmpty(itemKey)) return 0;
            int count = 0;
            for (int i = 0; i < _installedFurnitureKeys.Count; i++)
            {
                if (string.Equals(_installedFurnitureKeys[i], itemKey, StringComparison.Ordinal))
                {
                    count++;
                }
            }

            return count;
        }

        public void AddFurniture(string itemKey)
        {
            if (string.IsNullOrWhiteSpace(itemKey))
            {
                throw new ArgumentException("Furniture item key cannot be empty.", nameof(itemKey));
            }

            _installedFurnitureKeys.Add(itemKey);
        }

        public bool RemoveFurniture(string itemKey)
        {
            if (string.IsNullOrEmpty(itemKey)) return false;
            for (int i = _installedFurnitureKeys.Count - 1; i >= 0; i--)
            {
                if (string.Equals(_installedFurnitureKeys[i], itemKey, StringComparison.Ordinal))
                {
                    _installedFurnitureKeys.RemoveAt(i);
                    return true;
                }
            }

            return false;
        }

        public void SetConnectivity(bool toEntrance, bool toReception)
        {
            IsConnectedToEntrance = toEntrance;
            IsConnectedToReception = toReception;
        }

        public void LinkUnit(UnitId unitId)
        {
            if (unitId.IsEmpty) throw new ArgumentException("UnitId cannot be empty.", nameof(unitId));
            LinkedUnitId = unitId;
        }

        public void UnlinkUnit()
        {
            LinkedUnitId = null;
        }
    }
}
