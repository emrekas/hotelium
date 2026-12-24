using System;
using System.Collections.Generic;
using Hotelium.Domain.Common;

namespace Hotelium.Domain.Building
{
    /// <summary>
    /// Single-floor grid aggregate root enforcing INV-04 (bounds/overlap/min-size),
    /// INV-05 (door adjacency), and deterministic reachability connectivity.
    /// </summary>
    public sealed class FloorGrid
    {
        private static readonly GridCoord[] CardinalOffsets = new GridCoord[]
        {
            new GridCoord(1, 0),
            new GridCoord(-1, 0),
            new GridCoord(0, 1),
            new GridCoord(0, -1)
        };

        private readonly List<PlacedRoom> _rooms = new List<PlacedRoom>();
        private readonly Dictionary<GridCoord, PlacedRoomId> _tileIndex = new Dictionary<GridCoord, PlacedRoomId>();

        public int Width { get; private set; }
        public int Height { get; private set; }
        public int ExpansionCount { get; private set; }
        public GridCoord EntranceTile { get; }
        public int TopologyVersion { get; private set; }

        public IReadOnlyList<PlacedRoom> Rooms => _rooms;
        public IReadOnlyDictionary<GridCoord, PlacedRoomId> TileIndex => _tileIndex;

        public FloorGrid(int width, int height, GridCoord entranceTile)
        {
            if (width < 4 || height < 4)
            {
                throw new ArgumentOutOfRangeException(nameof(width), "FloorGrid must be at least 4x4.");
            }

            if (entranceTile.X < 0 || entranceTile.X >= width ||
                entranceTile.Y < 0 || entranceTile.Y >= height)
            {
                throw new ArgumentOutOfRangeException(nameof(entranceTile), entranceTile, "EntranceTile must be inside grid bounds.");
            }

            Width = width;
            Height = height;
            EntranceTile = entranceTile;
            TopologyVersion = 1;
        }

        public static FloorGrid Rehydrate(
            int width,
            int height,
            int expansionCount,
            GridCoord entranceTile,
            int topologyVersion,
            IEnumerable<PlacedRoom> rooms)
        {
            if (rooms is null) throw new ArgumentNullException(nameof(rooms));

            var grid = new FloorGrid(width, height, entranceTile)
            {
                ExpansionCount = Math.Max(0, expansionCount),
                TopologyVersion = Math.Max(1, topologyVersion)
            };

            foreach (PlacedRoom room in rooms)
            {
                grid._rooms.Add(room);
            }

            grid.RebuildTileIndex();
            grid.RecomputeConnectivity();
            return grid;
        }

        public bool IsInBounds(GridCoord coord)
            => coord.X >= 0 && coord.X < Width && coord.Y >= 0 && coord.Y < Height;

        public PlacedRoom? GetRoomById(PlacedRoomId id)
        {
            for (int i = 0; i < _rooms.Count; i++)
            {
                if (_rooms[i].Id == id)
                {
                    return _rooms[i];
                }
            }

            return null;
        }

        public PlacedRoom? GetRoomAt(GridCoord coord)
        {
            if (_tileIndex.TryGetValue(coord, out PlacedRoomId id))
            {
                return GetRoomById(id);
            }

            return null;
        }

        public bool HasRoomOfCategory(RoomCategory category)
        {
            for (int i = 0; i < _rooms.Count; i++)
            {
                if (_rooms[i].Category == category)
                {
                    return true;
                }
            }

            return false;
        }

        public bool HasConnectedRoomOfCategory(RoomCategory category)
        {
            for (int i = 0; i < _rooms.Count; i++)
            {
                PlacedRoom room = _rooms[i];
                if (room.Category == category && room.IsConnectedToReception)
                {
                    return true;
                }
            }

            return false;
        }

        /// <summary>
        /// Validates INV-04 (bounds, overlap, minimum size) and INV-05 (door adjacency).
        /// </summary>
        public DomainResult ValidatePlacement(
            RoomCategory category,
            RoomRect bounds,
            RoomSizeSpec minSize,
            IReadOnlyList<DoorPlacement> doors,
            RoomTypeId? roomTypeId = null)
        {
            if (doors is null)
            {
                throw new ArgumentNullException(nameof(doors));
            }

            if (!bounds.IsWithinBounds(Width, Height))
            {
                return DomainResult.Fail(
                    "BUILD_OUT_OF_BOUNDS",
                    $"Room bounds {bounds} fall outside the {Width}x{Height} floor grid.");
            }

            if (!minSize.SatisfiedBy(bounds))
            {
                return DomainResult.Fail(
                    "BUILD_TOO_SMALL",
                    $"{category} requires at least {minSize} tiles (got {bounds.Width}x{bounds.Height}).");
            }

            if (category == RoomCategory.GuestRoom && (!roomTypeId.HasValue || roomTypeId.Value.IsEmpty))
            {
                return DomainResult.Fail("BUILD_MISSING_ROOM_TYPE", "Guest rooms must specify a valid RoomTypeId.");
            }

            for (int i = 0; i < _rooms.Count; i++)
            {
                if (_rooms[i].Bounds.Intersects(bounds))
                {
                    return DomainResult.Fail(
                        "BUILD_OVERLAP",
                        $"Room bounds {bounds} overlap an existing {_rooms[i].Category} at {_rooms[i].Bounds}.");
                }
            }

            if (category != RoomCategory.Corridor)
            {
                if (doors.Count == 0)
                {
                    return DomainResult.Fail(
                        "BUILD_DOOR_REQUIRED",
                        $"{category} requires at least one door facing a Corridor" +
                        (category == RoomCategory.Reception ? " or the Entrance." : "."));
                }

                int validConnectedDoors = 0;
                for (int i = 0; i < doors.Count; i++)
                {
                    DoorPlacement door = doors[i];
                    if (!bounds.IsOnInteriorEdge(door.RoomEdgeTile))
                    {
                        return DomainResult.Fail(
                            "BUILD_DOOR_INVALID_EDGE",
                            $"Door interior tile {door.RoomEdgeTile} must lie on an edge of {bounds}.");
                    }

                    if (bounds.Contains(door.AdjacentTile))
                    {
                        return DomainResult.Fail(
                            "BUILD_DOOR_INVALID_TARGET",
                            $"Door adjacent tile {door.AdjacentTile} must lie outside {bounds}.");
                    }

                    if (!IsInBounds(door.AdjacentTile))
                    {
                        return DomainResult.Fail(
                            "BUILD_DOOR_OUT_OF_BOUNDS",
                            $"Door adjacent tile {door.AdjacentTile} lies outside the grid.");
                    }

                    bool isEntrance = door.AdjacentTile == EntranceTile;
                    PlacedRoom? adjacentRoom = GetRoomAt(door.AdjacentTile);
                    bool isCorridor = adjacentRoom != null && adjacentRoom.Category == RoomCategory.Corridor;

                    if (adjacentRoom != null && !isCorridor)
                    {
                        return DomainResult.Fail(
                            "BUILD_DOOR_INVALID_TARGET",
                            $"{category} door at {door.AdjacentTile} cannot open directly into {adjacentRoom.Category}.");
                    }

                    if (isCorridor || (category == RoomCategory.Reception && isEntrance))
                    {
                        validConnectedDoors++;
                    }
                }

                if (validConnectedDoors == 0)
                {
                    return DomainResult.Fail(
                        "BUILD_DOOR_INVALID_TARGET",
                        category == RoomCategory.Reception
                            ? "Reception requires at least one door facing the Entrance tile or a Corridor."
                            : $"{category} requires at least one door facing a Corridor tile.");
                }
            }

            return DomainResult.Ok();
        }

        public DomainResult<PlacedRoom> PlaceRoom(
            PlacedRoomId id,
            RoomCategory category,
            RoomRect bounds,
            RoomSizeSpec minSize,
            IReadOnlyList<DoorPlacement> doors,
            Money buildCostPaid,
            RoomTypeId? roomTypeId = null,
            UnitId? linkedUnitId = null,
            GridCoord? workAnchorTile = null)
        {
            DomainResult validation = ValidatePlacement(category, bounds, minSize, doors, roomTypeId);
            if (!validation.IsSuccess)
            {
                return DomainResult<PlacedRoom>.Fail(validation.ErrorCode!, validation.ErrorMessage!);
            }

            var room = new PlacedRoom(id, category, roomTypeId, linkedUnitId, bounds, doors, buildCostPaid, workAnchorTile);
            _rooms.Add(room);
            foreach (GridCoord tile in bounds.EnumerateTiles())
            {
                _tileIndex[tile] = room.Id;
            }

            TopologyVersion++;
            RecomputeConnectivity();
            return DomainResult<PlacedRoom>.Ok(room);
        }

        public DomainResult<PlacedRoom> DemolishRoom(PlacedRoomId roomId, bool isLinkedUnitOccupied = false)
        {
            if (isLinkedUnitOccupied)
            {
                return DomainResult<PlacedRoom>.Fail(
                    "DEMOLISH_OCCUPIED",
                    "Cannot demolish a room while a guest is occupying it.");
            }

            int index = -1;
            for (int i = 0; i < _rooms.Count; i++)
            {
                if (_rooms[i].Id == roomId)
                {
                    index = i;
                    break;
                }
            }

            if (index < 0)
            {
                return DomainResult<PlacedRoom>.Fail("ROOM_NOT_FOUND", $"Placed room '{roomId}' was not found.");
            }

            PlacedRoom removed = _rooms[index];
            _rooms.RemoveAt(index);

            foreach (GridCoord tile in removed.Bounds.EnumerateTiles())
            {
                _tileIndex.Remove(tile);
            }

            TopologyVersion++;
            RecomputeConnectivity();
            return DomainResult<PlacedRoom>.Ok(removed);
        }

        public void Expand(int addWidth, int addHeight)
        {
            if (addWidth < 0 || addHeight < 0 || (addWidth == 0 && addHeight == 0))
            {
                throw new ArgumentException("Expansion dimensions must be non-negative with at least one positive value.");
            }

            Width += addWidth;
            Height += addHeight;
            ExpansionCount++;
            TopologyVersion++;
        }

        public void RebuildTileIndex()
        {
            _tileIndex.Clear();
            for (int i = 0; i < _rooms.Count; i++)
            {
                PlacedRoom room = _rooms[i];
                foreach (GridCoord tile in room.Bounds.EnumerateTiles())
                {
                    _tileIndex[tile] = room.Id;
                }
            }
        }

        /// <summary>
        /// Deterministic BFS computing reachability from EntranceTile through Corridor tiles
        /// and Reception rooms (FR-013, INV-06).
        /// </summary>
        public IReadOnlyList<PlacedRoomId> RecomputeConnectivity()
        {
            var changedRooms = new List<PlacedRoomId>();
            var visitedWalkableTiles = new HashSet<GridCoord>();
            var queue = new Queue<GridCoord>();

            // Seed BFS at EntranceTile if walkable (Reception door or Corridor covers/touches it).
            if (IsInBounds(EntranceTile))
            {
                PlacedRoom? entranceRoom = GetRoomAt(EntranceTile);
                if (entranceRoom != null && (entranceRoom.Category == RoomCategory.Corridor || entranceRoom.Category == RoomCategory.Reception))
                {
                    visitedWalkableTiles.Add(EntranceTile);
                    queue.Enqueue(EntranceTile);
                }
                else
                {
                    // Check rooms whose doors face EntranceTile, or orthogonal adjacent Corridor tiles.
                    for (int i = 0; i < CardinalOffsets.Length; i++)
                    {
                        GridCoord next = EntranceTile.Offset(CardinalOffsets[i].X, CardinalOffsets[i].Y);
                        if (!IsInBounds(next)) continue;

                        PlacedRoom? neighbor = GetRoomAt(next);
                        if (neighbor == null) continue;

                        if (neighbor.Category == RoomCategory.Corridor && visitedWalkableTiles.Add(next))
                        {
                            queue.Enqueue(next);
                        }
                        else if (neighbor.Category == RoomCategory.Reception && HasDoorBetween(neighbor, next, EntranceTile))
                        {
                            if (visitedWalkableTiles.Add(next))
                            {
                                queue.Enqueue(next);
                            }
                        }
                    }
                }
            }

            // First pass: flood reachable Corridor/Reception tiles from EntranceTile.
            while (queue.Count > 0)
            {
                GridCoord current = queue.Dequeue();
                PlacedRoom? currentRoom = GetRoomAt(current);

                for (int i = 0; i < CardinalOffsets.Length; i++)
                {
                    GridCoord next = current.Offset(CardinalOffsets[i].X, CardinalOffsets[i].Y);
                    if (!IsInBounds(next) || visitedWalkableTiles.Contains(next))
                    {
                        continue;
                    }

                    PlacedRoom? nextRoom = GetRoomAt(next);
                    if (nextRoom == null) continue;

                    bool canStep = false;
                    if (currentRoom != null && currentRoom.Id == nextRoom.Id)
                    {
                        // Moving inside same Corridor or Reception room.
                        canStep = currentRoom.Category == RoomCategory.Corridor || currentRoom.Category == RoomCategory.Reception;
                    }
                    else if (nextRoom.Category == RoomCategory.Corridor)
                    {
                        if (currentRoom != null && currentRoom.Category == RoomCategory.Corridor)
                        {
                            canStep = true;
                        }
                        else if (currentRoom != null && currentRoom.Category == RoomCategory.Reception && HasDoorBetween(currentRoom, current, next))
                        {
                            canStep = true;
                        }
                        else if (current == EntranceTile)
                        {
                            canStep = true;
                        }
                    }
                    else if (nextRoom.Category == RoomCategory.Reception && HasDoorBetween(nextRoom, next, current))
                    {
                        canStep = true;
                    }

                    if (canStep)
                    {
                        visitedWalkableTiles.Add(next);
                        queue.Enqueue(next);
                    }
                }
            }

            // Determine whether any Reception room is reachable from the Entrance.
            bool anyReceptionConnected = false;
            var receptionConnected = new Dictionary<PlacedRoomId, bool>();
            for (int i = 0; i < _rooms.Count; i++)
            {
                PlacedRoom room = _rooms[i];
                if (room.Category == RoomCategory.Reception)
                {
                    bool toEntrance = IsRoomReachableByTiles(room, visitedWalkableTiles, allowEntranceDirect: true);
                    receptionConnected[room.Id] = toEntrance;
                    if (toEntrance)
                    {
                        anyReceptionConnected = true;
                    }
                }
            }

            // Update connectivity flags on all rooms.
            for (int i = 0; i < _rooms.Count; i++)
            {
                PlacedRoom room = _rooms[i];
                bool prevToEntrance = room.IsConnectedToEntrance;
                bool prevToReception = room.IsConnectedToReception;

                bool toEntrance;
                bool toReception;

                if (room.Category == RoomCategory.Reception)
                {
                    toEntrance = receptionConnected[room.Id];
                    toReception = toEntrance;
                }
                else if (room.Category == RoomCategory.Corridor)
                {
                    toEntrance = false;
                    foreach (GridCoord tile in room.Bounds.EnumerateTiles())
                    {
                        if (visitedWalkableTiles.Contains(tile))
                        {
                            toEntrance = true;
                            break;
                        }
                    }
                    toReception = toEntrance && anyReceptionConnected;
                }
                else
                {
                    toEntrance = IsRoomReachableByTiles(room, visitedWalkableTiles, allowEntranceDirect: false);
                    toReception = toEntrance && anyReceptionConnected;
                }

                if (prevToEntrance != toEntrance || prevToReception != toReception)
                {
                    room.SetConnectivity(toEntrance, toReception);
                    changedRooms.Add(room.Id);
                }
            }

            return changedRooms;
        }

        private bool IsRoomReachableByTiles(PlacedRoom room, HashSet<GridCoord> visitedWalkableTiles, bool allowEntranceDirect)
        {
            for (int d = 0; d < room.Doors.Count; d++)
            {
                DoorPlacement door = room.Doors[d];
                if (allowEntranceDirect && door.AdjacentTile == EntranceTile)
                {
                    return true;
                }

                if (visitedWalkableTiles.Contains(door.AdjacentTile))
                {
                    return true;
                }
            }

            return false;
        }

        private static bool HasDoorBetween(PlacedRoom room, GridCoord interiorTile, GridCoord exteriorTile)
        {
            for (int d = 0; d < room.Doors.Count; d++)
            {
                if (room.Doors[d].RoomEdgeTile == interiorTile && room.Doors[d].AdjacentTile == exteriorTile)
                {
                    return true;
                }
            }

            return false;
        }
    }
}
