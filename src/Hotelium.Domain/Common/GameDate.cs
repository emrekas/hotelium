using System;

namespace Hotelium.Domain.Common
{
    /// <summary>
    /// Integer business day (0 = Day 1). Replaces DateOnly on netstandard2.1.
    /// </summary>
    public readonly struct GameDate : IEquatable<GameDate>, IComparable<GameDate>
    {
        public const int MinutesPerDay = 1440;

        public int DayIndex { get; }

        /// <summary>1-based day number for player display.</summary>
        public int DayNumber => DayIndex + 1;

        /// <summary>0 = Monday .. 6 = Sunday.</summary>
        public int DayOfWeek => ((DayIndex % 7) + 7) % 7;

        public bool IsFridayOrSaturday => DayOfWeek == 4 || DayOfWeek == 5;

        public GameDate(int dayIndex)
        {
            if (dayIndex < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(dayIndex), dayIndex, "DayIndex cannot be negative.");
            }

            DayIndex = dayIndex;
        }

        public static GameDate Day1 => new GameDate(0);

        public static GameDate FromTotalGameMinutes(long totalGameMinutes)
        {
            if (totalGameMinutes < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(totalGameMinutes), totalGameMinutes, "TotalGameMinutes cannot be negative.");
            }

            return new GameDate((int)(totalGameMinutes / MinutesPerDay));
        }

        public GameDate AddDays(int days) => new GameDate(checked(DayIndex + days));

        public long ToMidnightGameMinute() => (long)DayIndex * MinutesPerDay;

        public long CombineWith(GameTime time) => ToMidnightGameMinute() + time.MinuteOfDay;

        public bool Equals(GameDate other) => DayIndex == other.DayIndex;
        public override bool Equals(object? obj) => obj is GameDate other && Equals(other);
        public override int GetHashCode() => DayIndex;
        public int CompareTo(GameDate other) => DayIndex.CompareTo(other.DayIndex);
        public override string ToString() => $"Day {DayNumber}";

        public static int operator -(GameDate left, GameDate right) => left.DayIndex - right.DayIndex;
        public static bool operator ==(GameDate left, GameDate right) => left.DayIndex == right.DayIndex;
        public static bool operator !=(GameDate left, GameDate right) => left.DayIndex != right.DayIndex;
        public static bool operator <(GameDate left, GameDate right) => left.DayIndex < right.DayIndex;
        public static bool operator <=(GameDate left, GameDate right) => left.DayIndex <= right.DayIndex;
        public static bool operator >(GameDate left, GameDate right) => left.DayIndex > right.DayIndex;
        public static bool operator >=(GameDate left, GameDate right) => left.DayIndex >= right.DayIndex;
    }
}
