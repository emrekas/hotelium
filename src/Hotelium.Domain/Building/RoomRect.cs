using System;
using System.Collections.Generic;

namespace Hotelium.Domain.Building
{
    public readonly struct RoomRect : IEquatable<RoomRect>
    {
        public int X { get; }
        public int Y { get; }
        public int Width { get; }
        public int Height { get; }

        public int Right => X + Width;
        public int Top => Y + Height;
        public int Area => Width * Height;

        public RoomRect(int x, int y, int width, int height)
        {
            if (width < 1)
            {
                throw new ArgumentOutOfRangeException(nameof(width), width, "Width must be >= 1.");
            }

            if (height < 1)
            {
                throw new ArgumentOutOfRangeException(nameof(height), height, "Height must be >= 1.");
            }

            X = x;
            Y = y;
            Width = width;
            Height = height;
        }

        public bool Contains(GridCoord coord)
            => coord.X >= X && coord.X < Right && coord.Y >= Y && coord.Y < Top;

        public bool IsOnInteriorEdge(GridCoord coord)
        {
            if (!Contains(coord))
            {
                return false;
            }

            return coord.X == X || coord.X == Right - 1 || coord.Y == Y || coord.Y == Top - 1;
        }

        public bool Intersects(RoomRect other)
            => X < other.Right && Right > other.X && Y < other.Top && Top > other.Y;

        public bool IsWithinBounds(int gridWidth, int gridHeight)
            => X >= 0 && Y >= 0 && Right <= gridWidth && Top <= gridHeight;

        public GridCoord CenterTile => new GridCoord(X + Width / 2, Y + Height / 2);

        public IEnumerable<GridCoord> EnumerateTiles()
        {
            for (int ty = Y; ty < Top; ty++)
            {
                for (int tx = X; tx < Right; tx++)
                {
                    yield return new GridCoord(tx, ty);
                }
            }
        }

        public bool Equals(RoomRect other)
            => X == other.X && Y == other.Y && Width == other.Width && Height == other.Height;

        public override bool Equals(object? obj) => obj is RoomRect other && Equals(other);

        public override int GetHashCode()
        {
            unchecked
            {
                int hash = X;
                hash = (hash * 397) ^ Y;
                hash = (hash * 397) ^ Width;
                hash = (hash * 397) ^ Height;
                return hash;
            }
        }

        public override string ToString() => $"[{X},{Y} {Width}x{Height}]";

        public static bool operator ==(RoomRect left, RoomRect right) => left.Equals(right);
        public static bool operator !=(RoomRect left, RoomRect right) => !left.Equals(right);
    }
}
