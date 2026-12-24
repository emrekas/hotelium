using System;

namespace Hotelium.Domain.Building
{
    public readonly struct GridCoord : IEquatable<GridCoord>, IComparable<GridCoord>
    {
        public int X { get; }
        public int Y { get; }

        public GridCoord(int x, int y)
        {
            X = x;
            Y = y;
        }

        public int ManhattanDistanceTo(GridCoord other)
            => Math.Abs(X - other.X) + Math.Abs(Y - other.Y);

        public bool IsOrthogonallyAdjacentTo(GridCoord other)
            => ManhattanDistanceTo(other) == 1;

        public GridCoord Offset(int dx, int dy) => new GridCoord(X + dx, Y + dy);

        public bool Equals(GridCoord other) => X == other.X && Y == other.Y;
        public override bool Equals(object? obj) => obj is GridCoord other && Equals(other);

        public override int GetHashCode()
        {
            unchecked
            {
                return (X * 397) ^ Y;
            }
        }

        public int CompareTo(GridCoord other)
        {
            int cmpY = Y.CompareTo(other.Y);
            return cmpY != 0 ? cmpY : X.CompareTo(other.X);
        }

        public override string ToString() => $"({X}, {Y})";

        public static bool operator ==(GridCoord left, GridCoord right) => left.Equals(right);
        public static bool operator !=(GridCoord left, GridCoord right) => !left.Equals(right);
    }
}
