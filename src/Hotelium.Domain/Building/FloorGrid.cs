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
        public const int MaxFloors = 5;

        private static readonly GridCoord[] CardinalOffsets =
        {
            new GridCoord(0, 1),
            new GridCoord(1, 0),
            new GridCoord(0, -1),
            new GridCoord(-1, 0)
        };

        private readonly List<PlacedRoom> _rooms = new List<PlacedRoom>();
        private readonly Dictionary<long, PlacedRoomId> _tileIndex = new Dictionary<long, PlacedRoomId>();
        private readonly Dictionary<GridCoord, PlacedRoomId> _floor0TileIndex = new Dictionary<GridCoord, PlacedRoomId>();

        public int Width { get; private set; }
        public int Height { get; private set; }
        public int ExpansionCount { get; private set; }
        public int UnlockedFloors { get; private set; }
        public GridCoord EntranceTile { get; }
        public int TopologyVersion { get; private set; }

        public IReadOnlyList<PlacedRoom> Rooms => _rooms;
        public IReadOnlyDictionary<GridCoord, PlacedRoomId> TileIndex => _floor0TileIndex;

        public FloorGrid(int width, int height, GridCoord entranceTile, int unlockedFloors = 1)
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
            UnlockedFloors = Math.Max(1, Math.Min(MaxFloors, unlockedFloors));
            TopologyVersion = 1;
        }

        public static long PackTileKey(int floorIndex, GridCoord coord)
        {
            return ((long)floorIndex << 32) | ((long)(ushort)coord.X << 16) | (ushort)coord.Y;
        }

        public static FloorGrid Rehydrate(
            int width,
            int height,
            int expansionCount,
            GridCoord entranceTile,
            int topologyVersion,
            IEnumerable<PlacedRoom> rooms,
            int unlockedFloors = 1)
        {
            if (rooms is null) throw new ArgumentNullException(nameof(rooms));

            var grid = new FloorGrid(width, height, entranceTile, unlockedFloors)
            {
                ExpansionCount = Math.Max(0, expansionCount),
                TopologyVersion = Math.Max(1, topologyVersion)
            };

            foreach (PlacedRoom room in rooms)
            {
                grid._rooms.Add(room);
                if (room.FloorIndex + 1 > grid.UnlockedFloors && room.FloorIndex + 1 <= MaxFloors)
                {
                    grid.UnlockedFloors = room.FloorIndex + 1;
                }
            }

            grid.RebuildTileIndex();
            grid.RecomputeConnectivity();
            return grid;
        }

        public DomainResult UnlockNextFloor()
        {
            if (UnlockedFloors >= MaxFloors)
            {
                return DomainResult.Fail("MAX_FLOORS_REACHED", $"Maximum of {MaxFloors} floors is already unlocked.");
            }

            UnlockedFloors++;
            TopologyVersion++;
            return DomainResult.Ok();
        }

        public bool IsInBounds(GridCoord coord) =>
            coord.X >= 0 && coord.X < Width && coord.Y >= 0 && coord.Y < Height;

        public PlacedRoom? GetRoomById(PlacedRoomId roomId)
        {
            for (int i = 0; i < _rooms.Count; i++)
            {
                if (_rooms[i].Id == roomId)
                {
                    return _rooms[i];
                }
            }

            return null;
        }

        public PlacedRoom? GetRoomAt(GridCoord coord)
        {
            return GetRoomAt(0, coord);
        }

        public PlacedRoom? GetRoomAt(int floorIndex, GridCoord coord)
        {
            if (_tileIndex.TryGetValue(PackTileKey(floorIndex, coord), out PlacedRoomId id))
            {
                return GetRoomById(id);
            }

            return null;
        }

        public bool HasRoomOfCategory(RoomCategory category, int floorIndex = -1)
        {
            for (int i = 0; i < _rooms.Count; i++)
            {
                if (_rooms[i].Category == category && (floorIndex < 0 || _rooms[i].FloorIndex == floorIndex))
                {
                    return true;
                }
            }

            return false;
        }

        public bool HasConnectedRoomOfCategory(RoomCategory category, int floorIndex = -1)
        {
            for (int i = 0; i < _rooms.Count; i++)
            {
                PlacedRoom room = _rooms[i];
                if (room.Category == category && room.IsConnectedToReception && (floorIndex < 0 || room.FloorIndex == floorIndex))
                {
                    return true;
                }
            }

            return false;
        }

        /// <summary>
        /// Validates placement rules (bounds, min size, overlaps, doors) without mutating the grid.
        /// </summary>
        public DomainResult ValidatePlacement(
            RoomCategory category,
            RoomRect bounds,
            RoomSizeSpec minSize,
            IReadOnlyList<DoorPlacement> doors,
            RoomTypeId? roomTypeId = null,
            int floorIndex = 0)
        {
            if (doors is null)
            {
                throw new ArgumentNullException(nameof(doors));
            }

            if (floorIndex < 0 || floorIndex >= UnlockedFloors)
            {
                return DomainResult.Fail(
                    "BUILD_FLOOR_LOCKED",
                    $"Floor {floorIndex + 1} is not unlocked (currently {UnlockedFloors} floor(s) unlocked).");
            }

            if (category == RoomCategory.Reception && floorIndex != 0)
            {
                return DomainResult.Fail(
                    "BUILD_RECEPTION_GROUND_ONLY",
                    "Reception can only be placed on the ground floor.");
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
                if (_rooms[i].FloorIndex == floorIndex && _rooms[i].Bounds.Intersects(bounds))
                {
                    return DomainResult.Fail(
                        "BUILD_OVERLAP",
                        $"Room bounds {bounds} overlap an existing {_rooms[i].Category} at {_rooms[i].Bounds} on floor {floorIndex + 1}.");
                }
            }

            if (category == RoomCategory.Corridor)
            {
                return DomainResult.Ok();
            }

            if (category == RoomCategory.Elevator)
            {
                if (doors.Count == 0)
                {
                    if (floorIndex > 0)
                    {
                        return DomainResult.Ok();
                    }

                    return DomainResult.Fail(
                        "BUILD_DOOR_REQUIRED",
                        "Elevator on ground floor requires at least one door facing a Corridor or Reception.");
                }

                int validElevatorDoors = 0;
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

                    PlacedRoom? adjacentRoom = GetRoomAt(floorIndex, door.AdjacentTile);
                    bool isWalkable = adjacentRoom != null &&
                                      (adjacentRoom.Category == RoomCategory.Corridor ||
                                       adjacentRoom.Category == RoomCategory.Reception ||
                                       adjacentRoom.Category == RoomCategory.Elevator);

                    if (adjacentRoom != null && !isWalkable)
                    {
                        return DomainResult.Fail(
                            "BUILD_DOOR_INVALID_TARGET",
                            $"Elevator door at {door.AdjacentTile} cannot open directly into {adjacentRoom.Category}.");
                    }

                    if (isWalkable)
                    {
                        validElevatorDoors++;
                    }
                }

                if (floorIndex == 0 && validElevatorDoors == 0)
                {
                    return DomainResult.Fail(
                        "BUILD_DOOR_INVALID_TARGET",
                        "Elevator on ground floor requires at least one door facing a Corridor or Reception.");
                }

                return DomainResult.Ok();
            }

            if (doors.Count == 0)
            {
                return DomainResult.Fail(
                    "BUILD_DOOR_REQUIRED",
                    $"{category} requires at least one door facing a Corridor" +
                    (category == RoomCategory.Reception ? " or the Entrance." : (floorIndex > 0 ? " or Elevator." : ".")));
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

                bool isEntrance = floorIndex == 0 && door.AdjacentTile == EntranceTile;
                PlacedRoom? adjacentRoom = GetRoomAt(floorIndex, door.AdjacentTile);
                bool isCorridor = adjacentRoom != null && adjacentRoom.Category == RoomCategory.Corridor;
                bool isElevator = adjacentRoom != null && adjacentRoom.Category == RoomCategory.Elevator;

                if (adjacentRoom != null && !isCorridor && !isElevator)
                {
                    return DomainResult.Fail(
                        "BUILD_DOOR_INVALID_TARGET",
                        $"{category} door at {door.AdjacentTile} cannot open directly into {adjacentRoom.Category}.");
                }

                if (isCorridor || isElevator || (category == RoomCategory.Reception && isEntrance))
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
                        : (floorIndex > 0
                            ? $"{category} requires at least one door facing a Corridor or Elevator tile."
                            : $"{category} requires at least one door facing a Corridor tile."));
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
            GridCoord? workAnchorTile = null,
            int floorIndex = 0)
        {
            DomainResult validation = ValidatePlacement(category, bounds, minSize, doors, roomTypeId, floorIndex);
            if (!validation.IsSuccess)
            {
                return DomainResult<PlacedRoom>.Fail(validation.ErrorCode!, validation.ErrorMessage!);
            }

            var room = new PlacedRoom(id, category, roomTypeId, linkedUnitId, bounds, doors, buildCostPaid, workAnchorTile, installedFurnitureKeys: null, floorIndex: floorIndex);
            _rooms.Add(room);
            foreach (GridCoord tile in bounds.EnumerateTiles())
            {
                _tileIndex[PackTileKey(floorIndex, tile)] = room.Id;
                if (floorIndex == 0)
                {
                    _floor0TileIndex[tile] = room.Id;
                }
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
                _tileIndex.Remove(PackTileKey(removed.FloorIndex, tile));
                if (removed.FloorIndex == 0)
                {
                    _floor0TileIndex.Remove(tile);
                }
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
            _floor0TileIndex.Clear();
            for (int i = 0; i < _rooms.Count; i++)
            {
                PlacedRoom room = _rooms[i];
                foreach (GridCoord tile in room.Bounds.EnumerateTiles())
                {
                    _tileIndex[PackTileKey(room.FloorIndex, tile)] = room.Id;
                    if (room.FloorIndex == 0)
                    {
                        _floor0TileIndex[tile] = room.Id;
                    }
                }
            }
        }

        /// <summary>
        /// Deterministic multi-floor BFS computing reachability from (0, EntranceTile) through Corridor,
        /// Reception, and vertical Elevator shafts (FR-013, INV-06).
        /// </summary>
        public IReadOnlyList<PlacedRoomId> RecomputeConnectivity()
        {
            var changedRooms = new List<PlacedRoomId>();
            var visitedWalkableTiles = new HashSet<long>();
            var queue = new Queue<FloorTileNode>();

            // Seed BFS at floor 0 EntranceTile if walkable (Reception door, Corridor, or Elevator).
            if (IsInBounds(EntranceTile))
            {
                PlacedRoom? entranceRoom = GetRoomAt(0, EntranceTile);
                if (entranceRoom != null && IsWalkableCategory(entranceRoom.Category))
                {
                    long key = PackTileKey(0, EntranceTile);
                    visitedWalkableTiles.Add(key);
                    queue.Enqueue(new FloorTileNode(0, EntranceTile));
                }
                else
                {
                    for (int i = 0; i < CardinalOffsets.Length; i++)
                    {
                        GridCoord next = EntranceTile.Offset(CardinalOffsets[i].X, CardinalOffsets[i].Y);
                        if (!IsInBounds(next)) continue;

                        PlacedRoom? neighbor = GetRoomAt(0, next);
                        if (neighbor == null) continue;

                        long nextKey = PackTileKey(0, next);
                        if (neighbor.Category == RoomCategory.Corridor && visitedWalkableTiles.Add(nextKey))
                        {
                            queue.Enqueue(new FloorTileNode(0, next));
                        }
                        else if ((neighbor.Category == RoomCategory.Reception || neighbor.Category == RoomCategory.Elevator) &&
                                 HasDoorBetween(neighbor, next, EntranceTile))
                        {
                            if (visitedWalkableTiles.Add(nextKey))
                            {
                                queue.Enqueue(new FloorTileNode(0, next));
                            }
                        }
                    }
                }
            }

            // Flood reachable Corridor / Reception / Elevator tiles across all unlocked floors.
            while (queue.Count > 0)
            {
                FloorTileNode node = queue.Dequeue();
                int floor = node.Floor;
                GridCoord current = node.Tile;
                PlacedRoom? currentRoom = GetRoomAt(floor, current);

                for (int i = 0; i < CardinalOffsets.Length; i++)
                {
                    GridCoord next = current.Offset(CardinalOffsets[i].X, CardinalOffsets[i].Y);
                    if (!IsInBounds(next))
                    {
                        continue;
                    }

                    long nextKey = PackTileKey(floor, next);
                    if (visitedWalkableTiles.Contains(nextKey))
                    {
                        continue;
                    }

                    PlacedRoom? nextRoom = GetRoomAt(floor, next);
                    if (nextRoom == null || !IsWalkableCategory(nextRoom.Category)) continue;

                    bool canStep = false;
                    if (currentRoom != null && currentRoom.Id == nextRoom.Id)
                    {
                        canStep = IsWalkableCategory(currentRoom.Category);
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
                        else if (currentRoom != null && currentRoom.Category == RoomCategory.Elevator &&
                                 (currentRoom.Doors.Count == 0 || HasDoorBetween(currentRoom, current, next)))
                        {
                            canStep = true;
                        }
                        else if (floor == 0 && current == EntranceTile)
                        {
                            canStep = true;
                        }
                    }
                    else if (nextRoom.Category == RoomCategory.Reception)
                    {
                        if (HasDoorBetween(nextRoom, next, current) ||
                            (currentRoom != null && currentRoom.Category == RoomCategory.Elevator &&
                             (currentRoom.Doors.Count == 0 || HasDoorBetween(currentRoom, current, next))))
                        {
                            canStep = true;
                        }
                    }
                    else if (nextRoom.Category == RoomCategory.Elevator)
                    {
                        if (nextRoom.Doors.Count == 0 || HasDoorBetween(nextRoom, next, current) ||
                            (currentRoom != null && currentRoom.Category == RoomCategory.Reception && HasDoorBetween(currentRoom, current, next)))
                        {
                            canStep = true;
                        }
                    }

                    if (canStep)
                    {
                        visitedWalkableTiles.Add(nextKey);
                        queue.Enqueue(new FloorTileNode(floor, next));
                    }
                }

                // Vertical elevator transitions between adjacent floors sharing the same tile coordinate.
                if (currentRoom != null && currentRoom.Category == RoomCategory.Elevator)
                {
                    for (int df = -1; df <= 1; df += 2)
                    {
                        int nextFloor = floor + df;
                        if (nextFloor < 0 || nextFloor >= UnlockedFloors)
                        {
                            continue;
                        }

                        long verticalKey = PackTileKey(nextFloor, current);
                        if (visitedWalkableTiles.Contains(verticalKey))
                        {
                            continue;
                        }

                        PlacedRoom? verticalRoom = GetRoomAt(nextFloor, current);
                        if (verticalRoom != null && verticalRoom.Category == RoomCategory.Elevator)
                        {
                            visitedWalkableTiles.Add(verticalKey);
                            queue.Enqueue(new FloorTileNode(nextFloor, current));
                        }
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

            // Update connectivity flags on all rooms across all floors.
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
                else if (room.Category == RoomCategory.Corridor || room.Category == RoomCategory.Elevator)
                {
                    toEntrance = false;
                    foreach (GridCoord tile in room.Bounds.EnumerateTiles())
                    {
                        if (visitedWalkableTiles.Contains(PackTileKey(room.FloorIndex, tile)))
                        {
                            toEntrance = true;
                            break;
                        }
                    }
                    if (!toEntrance && room.Category == RoomCategory.Elevator)
                    {
                        toEntrance = IsRoomReachableByTiles(room, visitedWalkableTiles, allowEntranceDirect: false);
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

        private static bool IsWalkableCategory(RoomCategory category)
        {
            return category == RoomCategory.Corridor ||
                   category == RoomCategory.Reception ||
                   category == RoomCategory.Elevator;
        }

        private bool IsRoomReachableByTiles(PlacedRoom room, HashSet<long> visitedWalkableTiles, bool allowEntranceDirect)
        {
            for (int d = 0; d < room.Doors.Count; d++)
            {
                DoorPlacement door = room.Doors[d];
                if (allowEntranceDirect && room.FloorIndex == 0 && door.AdjacentTile == EntranceTile)
                {
                    return true;
                }

                if (visitedWalkableTiles.Contains(PackTileKey(room.FloorIndex, door.AdjacentTile)))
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

        private readonly struct FloorTileNode
        {
            public readonly int Floor;
            public readonly GridCoord Tile;

            public FloorTileNode(int floor, GridCoord tile)
            {
                Floor = floor;
                Tile = tile;
            }
        }
    }
}
