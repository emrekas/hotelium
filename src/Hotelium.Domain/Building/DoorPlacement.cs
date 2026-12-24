using System;

namespace Hotelium.Domain.Building
{
    /// <summary>
    /// Door connecting an interior edge tile of a room to an orthogonally adjacent Corridor (or Entrance for Reception).
    /// </summary>
    public readonly struct DoorPlacement : IEquatable<DoorPlacement>
    {
        public GridCoord RoomEdgeTile { get; }
        public GridCoord AdjacentTile { get; }

        public DoorPlacement(GridCoord roomEdgeTile, GridCoord adjacentTile)
        {
            if (!roomEdgeTile.IsOrthogonallyAdjacentTo(adjacentTile))
            {
                throw new ArgumentException(
                    $"Door tiles {roomEdgeTile} and {adjacentTile} must be orthogonally adjacent.");
            }

            RoomEdgeTile = roomEdgeTile;
            AdjacentTile = adjacentTile;
        }

        public bool Equals(DoorPlacement other)
            => RoomEdgeTile == other.RoomEdgeTile && AdjacentTile == other.AdjacentTile;

        public override bool Equals(object? obj) => obj is DoorPlacement other && Equals(other);

        public override int GetHashCode()
        {
            unchecked
            {
                return (RoomEdgeTile.GetHashCode() * 397) ^ AdjacentTile.GetHashCode();
            }
        }

        public override string ToString() => $"{RoomEdgeTile}->{AdjacentTile}";
        public static bool operator ==(DoorPlacement left, DoorPlacement right) => left.Equals(right);
        public static bool operator !=(DoorPlacement left, DoorPlacement right) => !left.Equals(right);
    }
}
