using System;

namespace Hotelium.Domain.Building
{
    public readonly struct RoomSizeSpec : IEquatable<RoomSizeSpec>
    {
        public int Width { get; }
        public int Height { get; }

        public RoomSizeSpec(int width, int height)
        {
            if (width < 1) throw new ArgumentOutOfRangeException(nameof(width), width, "Min width must be >= 1.");
            if (height < 1) throw new ArgumentOutOfRangeException(nameof(height), height, "Min height must be >= 1.");
            Width = width;
            Height = height;
        }

        /// <summary>Supports 90-degree rotated room placement.</summary>
        public bool SatisfiedBy(RoomRect rect)
            => (rect.Width >= Width && rect.Height >= Height) ||
               (rect.Width >= Height && rect.Height >= Width);

        public bool Equals(RoomSizeSpec other) => Width == other.Width && Height == other.Height;
        public override bool Equals(object? obj) => obj is RoomSizeSpec other && Equals(other);

        public override int GetHashCode()
        {
            unchecked
            {
                return (Width * 397) ^ Height;
            }
        }

        public override string ToString() => $"{Width}x{Height}";
        public static bool operator ==(RoomSizeSpec left, RoomSizeSpec right) => left.Equals(right);
        public static bool operator !=(RoomSizeSpec left, RoomSizeSpec right) => !left.Equals(right);
    }
}
