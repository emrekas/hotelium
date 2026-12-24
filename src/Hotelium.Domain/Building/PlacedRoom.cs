using System;
using System.Collections.Generic;
using Hotelium.Domain.Common;

namespace Hotelium.Domain.Building
{
    public sealed class PlacedRoom
    {
        private readonly List<DoorPlacement> _doors;

        public PlacedRoomId Id { get; }
        public RoomCategory Category { get; }
        public RoomTypeId? RoomTypeId { get; }
        public UnitId? LinkedUnitId { get; private set; }
        public RoomRect Bounds { get; }
        public IReadOnlyList<DoorPlacement> Doors => _doors;
        public Money BuildCostPaid { get; }
        public bool IsConnectedToEntrance { get; private set; }
        public bool IsConnectedToReception { get; private set; }
        public GridCoord WorkAnchorTile { get; }

        public PlacedRoom(
            PlacedRoomId id,
            RoomCategory category,
            RoomTypeId? roomTypeId,
            UnitId? linkedUnitId,
            RoomRect bounds,
            IEnumerable<DoorPlacement> doors,
            Money buildCostPaid,
            GridCoord? workAnchorTile = null)
        {
            if (id.IsEmpty) throw new ArgumentException("PlacedRoomId cannot be empty.", nameof(id));
            if (doors is null) throw new ArgumentNullException(nameof(doors));
            if (category == RoomCategory.GuestRoom && (!roomTypeId.HasValue || roomTypeId.Value.IsEmpty))
            {
                throw new ArgumentException("GuestRoom requires a non-empty RoomTypeId.", nameof(roomTypeId));
            }

            Id = id;
            Category = category;
            RoomTypeId = roomTypeId;
            LinkedUnitId = linkedUnitId;
            Bounds = bounds;
            _doors = new List<DoorPlacement>(doors);
            BuildCostPaid = buildCostPaid;
            WorkAnchorTile = workAnchorTile ?? bounds.CenterTile;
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
            GridCoord workAnchorTile)
        {
            var room = new PlacedRoom(id, category, roomTypeId, linkedUnitId, bounds, doors, buildCostPaid, workAnchorTile)
            {
                IsConnectedToEntrance = isConnectedToEntrance,
                IsConnectedToReception = isConnectedToReception
            };
            return room;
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
