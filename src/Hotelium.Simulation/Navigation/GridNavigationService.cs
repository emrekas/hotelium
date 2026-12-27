using System;
using System.Collections.Generic;
using Hotelium.Domain.Building;
using Hotelium.Domain.Common;

namespace Hotelium.Simulation.Navigation
{
    /// <summary>
    /// Cached BFS connectivity and shortest-path service over <see cref="FloorGrid"/>.
    /// Invalidates strictly when <see cref="FloorGrid.TopologyVersion"/> changes.
    /// Uses flat array buffers to avoid per-search GC allocations.
    /// </summary>
    public sealed class GridNavigationService
    {
        private readonly struct PathCacheKey : IEquatable<PathCacheKey>
        {
            public readonly GridCoord From;
            public readonly GridCoord To;

            public PathCacheKey(GridCoord from, GridCoord to)
            {
                From = from;
                To = to;
            }

            public bool Equals(PathCacheKey other) => From == other.From && To == other.To;
            public override bool Equals(object? obj) => obj is PathCacheKey other && Equals(other);

            public override int GetHashCode()
            {
                unchecked
                {
                    return (From.GetHashCode() * 397) ^ To.GetHashCode();
                }
            }
        }

        private static readonly int[] Dx = new[] { 1, -1, 0, 0 };
        private static readonly int[] Dy = new[] { 0, 0, 1, -1 };

        private int _cachedTopologyVersion = -1;
        private int _cachedWidth;
        private int _cachedHeight;

        private readonly Dictionary<PathCacheKey, GridCoord[]> _pathCache = new Dictionary<PathCacheKey, GridCoord[]>();
        private readonly Dictionary<PathCacheKey, int> _distanceCache = new Dictionary<PathCacheKey, int>();

        private int[] _visitStamp = Array.Empty<int>();
        private int[] _parentIndex = Array.Empty<int>();
        private int[] _bfsQueue = Array.Empty<int>();
        private PlacedRoom?[] _tileRooms = Array.Empty<PlacedRoom?>();
        private readonly Dictionary<PlacedRoomId, PlacedRoom> _roomsById = new Dictionary<PlacedRoomId, PlacedRoom>();
        private int _currentStamp;

        private static readonly GridCoord[] EmptyPath = Array.Empty<GridCoord>();

        // Cached room flags invalidated on TopologyVersion change
        public bool HasConnectedHousekeepingRoom { get; private set; }
        public bool HasConnectedStaffRoom { get; private set; }
        public PlacedRoom? PrimaryReception { get; private set; }
        public PlacedRoom? PrimaryHousekeepingRoom { get; private set; }
        public PlacedRoom? PrimaryStaffRoom { get; private set; }
        public int BuiltGuestRoomCount { get; private set; }

        public int CachedTopologyVersion => _cachedTopologyVersion;

        public PlacedRoom? GetRoomByIdCached(FloorGrid grid, PlacedRoomId id)
        {
            EnsureCacheValid(grid);
            return _roomsById.TryGetValue(id, out PlacedRoom? room) ? room : null;
        }

        public void EnsureCacheValid(FloorGrid grid)
        {
            if (grid is null) throw new ArgumentNullException(nameof(grid));

            if (_cachedTopologyVersion == grid.TopologyVersion &&
                _cachedWidth == grid.Width &&
                _cachedHeight == grid.Height)
            {
                return;
            }

            Invalidate(grid);
        }

        public void Invalidate(FloorGrid grid)
        {
            if (grid is null) throw new ArgumentNullException(nameof(grid));

            _pathCache.Clear();
            _distanceCache.Clear();
            _roomsById.Clear();

            int tileCount = grid.Width * grid.Height;
            if (_visitStamp.Length < tileCount)
            {
                _visitStamp = new int[tileCount];
                _parentIndex = new int[tileCount];
                _bfsQueue = new int[tileCount];
                _currentStamp = 0;
            }

            if (_tileRooms.Length < tileCount)
            {
                _tileRooms = new PlacedRoom?[tileCount];
            }
            else
            {
                Array.Clear(_tileRooms, 0, tileCount);
            }

            _cachedWidth = grid.Width;
            _cachedHeight = grid.Height;
            _cachedTopologyVersion = grid.TopologyVersion;

            // Refresh room summary flags and O(1) lookup tables in deterministic room order.
            HasConnectedHousekeepingRoom = false;
            HasConnectedStaffRoom = false;
            PrimaryReception = null;
            PrimaryHousekeepingRoom = null;
            PrimaryStaffRoom = null;
            BuiltGuestRoomCount = 0;

            int width = grid.Width;
            IReadOnlyList<PlacedRoom> rooms = grid.Rooms;
            for (int i = 0; i < rooms.Count; i++)
            {
                PlacedRoom room = rooms[i];
                _roomsById[room.Id] = room;

                if (room.FloorIndex == 0)
                {
                    RoomRect b = room.Bounds;
                    for (int ty = b.Y; ty < b.Top; ty++)
                    {
                        int rowOffset = ty * width;
                        for (int tx = b.X; tx < b.Right; tx++)
                        {
                            _tileRooms[rowOffset + tx] = room;
                        }
                    }
                }

                if (room.Category == RoomCategory.GuestRoom)
                {
                    BuiltGuestRoomCount++;
                }
                else if (room.Category == RoomCategory.HousekeepingRoom && room.IsConnectedToReception)
                {
                    HasConnectedHousekeepingRoom = true;
                    if (PrimaryHousekeepingRoom == null) PrimaryHousekeepingRoom = room;
                }
                else if (room.Category == RoomCategory.StaffRoom && room.IsConnectedToReception)
                {
                    HasConnectedStaffRoom = true;
                    if (PrimaryStaffRoom == null) PrimaryStaffRoom = room;
                }
                else if (room.Category == RoomCategory.Reception && room.IsConnectedToEntrance && PrimaryReception == null)
                {
                    PrimaryReception = room;
                }
            }
        }

        public void ForceClear()
        {
            _cachedTopologyVersion = -1;
            _pathCache.Clear();
            _distanceCache.Clear();
        }

        /// <summary>
        /// Recomputes grid connectivity and returns IDs of placed rooms whose connectivity changed.
        /// </summary>
        public IReadOnlyList<PlacedRoomId> RecomputeConnectivity(FloorGrid grid)
        {
            if (grid is null) throw new ArgumentNullException(nameof(grid));
            IReadOnlyList<PlacedRoomId> changed = grid.RecomputeConnectivity();
            Invalidate(grid);
            return changed;
        }

        /// <summary>
        /// Returns cached shortest walkable path excluding <paramref name="from"/> (first element is next step).
        /// Returns empty path and false if unreachable.
        /// </summary>
        public bool TryFindPath(FloorGrid grid, GridCoord from, GridCoord to, out IReadOnlyList<GridCoord> path)
        {
            EnsureCacheValid(grid);

            if (!grid.IsInBounds(from) || !grid.IsInBounds(to))
            {
                path = EmptyPath;
                return false;
            }

            if (from == to)
            {
                path = EmptyPath;
                return true;
            }

            var key = new PathCacheKey(from, to);
            if (_pathCache.TryGetValue(key, out GridCoord[]? cached))
            {
                path = cached;
                return cached.Length > 0;
            }

            GridCoord[] computed = ComputePathBfs(grid, from, to);
            _pathCache[key] = computed;
            _distanceCache[key] = computed.Length > 0 ? computed.Length : -1;
            path = computed;
            return computed.Length > 0;
        }

        /// <summary>
        /// Returns shortest walkable tile distance, or -1 if unreachable.
        /// </summary>
        public int GetDistance(FloorGrid grid, GridCoord from, GridCoord to)
        {
            EnsureCacheValid(grid);

            if (from == to) return 0;
            var key = new PathCacheKey(from, to);
            if (_distanceCache.TryGetValue(key, out int cached))
            {
                return cached;
            }

            TryFindPath(grid, from, to, out _);
            return _distanceCache.TryGetValue(key, out int dist) ? dist : -1;
        }

        public int GetRoomDistance(FloorGrid grid, PlacedRoom fromRoom, PlacedRoom toRoom)
        {
            if (fromRoom is null) throw new ArgumentNullException(nameof(fromRoom));
            if (toRoom is null) throw new ArgumentNullException(nameof(toRoom));

            if (fromRoom.FloorIndex == toRoom.FloorIndex)
            {
                if (fromRoom.FloorIndex == 0)
                {
                    return GetDistance(grid, fromRoom.WorkAnchorTile, toRoom.WorkAnchorTile);
                }

                // Approximate intra-floor Manhattan distance when upper-floor corridors aren't cached in flat array.
                return Math.Abs(fromRoom.WorkAnchorTile.X - toRoom.WorkAnchorTile.X)
                     + Math.Abs(fromRoom.WorkAnchorTile.Y - toRoom.WorkAnchorTile.Y);
            }

            int floorDiff = Math.Abs(fromRoom.FloorIndex - toRoom.FloorIndex);
            int horizontal = Math.Abs(fromRoom.WorkAnchorTile.X - toRoom.WorkAnchorTile.X)
                           + Math.Abs(fromRoom.WorkAnchorTile.Y - toRoom.WorkAnchorTile.Y);
            return horizontal + (floorDiff * 4);
        }

        private GridCoord[] ComputePathBfs(FloorGrid grid, GridCoord from, GridCoord to)
        {
            int width = grid.Width;
            int height = grid.Height;
            int tileCount = width * height;

            _currentStamp++;
            if (_currentStamp == int.MaxValue)
            {
                Array.Clear(_visitStamp, 0, tileCount);
                _currentStamp = 1;
            }

            int stamp = _currentStamp;
            int startIdx = (from.Y * width) + from.X;
            int goalIdx = (to.Y * width) + to.X;

            int head = 0;
            int tail = 0;
            _bfsQueue[tail++] = startIdx;
            _visitStamp[startIdx] = stamp;
            _parentIndex[startIdx] = -1;

            bool found = false;
            while (head < tail)
            {
                int currentIdx = _bfsQueue[head++];
                if (currentIdx == goalIdx)
                {
                    found = true;
                    break;
                }

                int cx = currentIdx % width;
                int cy = currentIdx / width;
                GridCoord current = new GridCoord(cx, cy);
                PlacedRoom? currentRoom = _tileRooms[currentIdx];

                for (int dir = 0; dir < 4; dir++)
                {
                    int nx = cx + Dx[dir];
                    int ny = cy + Dy[dir];
                    if (nx < 0 || nx >= width || ny < 0 || ny >= height)
                    {
                        continue;
                    }

                    int nextIdx = (ny * width) + nx;
                    if (_visitStamp[nextIdx] == stamp)
                    {
                        continue;
                    }

                    GridCoord next = new GridCoord(nx, ny);
                    PlacedRoom? nextRoom = _tileRooms[nextIdx];

                    if (!CanStep(grid, current, currentRoom, next, nextRoom))
                    {
                        continue;
                    }

                    _visitStamp[nextIdx] = stamp;
                    _parentIndex[nextIdx] = currentIdx;
                    _bfsQueue[tail++] = nextIdx;
                }
            }

            if (!found)
            {
                return EmptyPath;
            }

            // Reconstruct path length excluding start tile.
            int length = 0;
            int trace = goalIdx;
            while (trace != startIdx)
            {
                length++;
                trace = _parentIndex[trace];
            }

            var result = new GridCoord[length];
            trace = goalIdx;
            for (int i = length - 1; i >= 0; i--)
            {
                result[i] = new GridCoord(trace % width, trace / width);
                trace = _parentIndex[trace];
            }

            return result;
        }

        private static bool CanStep(
            FloorGrid grid,
            GridCoord current,
            PlacedRoom? currentRoom,
            GridCoord next,
            PlacedRoom? nextRoom)
        {
            bool currentIsEntrance = current == grid.EntranceTile;
            bool nextIsEntrance = next == grid.EntranceTile;

            // Moving within the exact same placed room is always walkable.
            if (currentRoom != null && nextRoom != null && currentRoom.Id == nextRoom.Id)
            {
                return true;
            }

            // Leaving current room to corridor or entrance requires a valid door.
            if (currentRoom != null && currentRoom.Category != RoomCategory.Corridor)
            {
                if (!HasDoor(currentRoom, current, next))
                {
                    return false;
                }

                return nextIsEntrance || (nextRoom != null && nextRoom.Category == RoomCategory.Corridor);
            }

            // Stepping from corridor/entrance into a corridor or entrance.
            if (nextIsEntrance)
            {
                return currentIsEntrance || (currentRoom != null && currentRoom.Category == RoomCategory.Corridor);
            }

            if (nextRoom == null)
            {
                return false;
            }

            if (nextRoom.Category == RoomCategory.Corridor)
            {
                return currentIsEntrance || (currentRoom != null && currentRoom.Category == RoomCategory.Corridor);
            }

            // Stepping from corridor/entrance into a non-corridor room requires a door on that room facing current.
            if (currentIsEntrance || (currentRoom != null && currentRoom.Category == RoomCategory.Corridor))
            {
                return HasDoor(nextRoom, next, current);
            }

            return false;
        }

        private static bool HasDoor(PlacedRoom room, GridCoord interiorTile, GridCoord exteriorTile)
        {
            IReadOnlyList<DoorPlacement> doors = room.Doors;
            for (int i = 0; i < doors.Count; i++)
            {
                DoorPlacement door = doors[i];
                if (door.RoomEdgeTile == interiorTile && door.AdjacentTile == exteriorTile)
                {
                    return true;
                }
            }

            return false;
        }
    }
}
