using System;
using System.Globalization;

namespace Hotelium.Domain.Common
{
    /// <summary>
    /// Time of day in minutes (0..1439). Replaces TimeOnly on netstandard2.1.
    /// </summary>
    public readonly struct GameTime : IEquatable<GameTime>, IComparable<GameTime>
    {
        public const int MaxMinuteOfDay = 1439;

        public int MinuteOfDay { get; }
        public int Hour => MinuteOfDay / 60;
        public int Minute => MinuteOfDay % 60;

        public GameTime(int minuteOfDay)
        {
            if (minuteOfDay < 0 || minuteOfDay > MaxMinuteOfDay)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(minuteOfDay),
                    minuteOfDay,
                    $"MinuteOfDay must be in [0, {MaxMinuteOfDay}].");
            }

            MinuteOfDay = minuteOfDay;
        }

        public static GameTime FromHoursMinutes(int hour, int minute)
        {
            if (hour < 0 || hour > 23)
            {
                throw new ArgumentOutOfRangeException(nameof(hour), hour, "Hour must be in [0, 23].");
            }

            if (minute < 0 || minute > 59)
            {
                throw new ArgumentOutOfRangeException(nameof(minute), minute, "Minute must be in [0, 59].");
            }

            return new GameTime(hour * 60 + minute);
        }

        public static GameTime FromTotalGameMinutes(long totalGameMinutes)
        {
            if (totalGameMinutes < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(totalGameMinutes), totalGameMinutes, "TotalGameMinutes cannot be negative.");
            }

            return new GameTime((int)(totalGameMinutes % GameDate.MinutesPerDay));
        }

        public static GameTime DefaultCheckIn => FromHoursMinutes(15, 0);
        public static GameTime DefaultCheckOut => FromHoursMinutes(11, 0);
        public static GameTime Midnight => new GameTime(0);

        public bool Equals(GameTime other) => MinuteOfDay == other.MinuteOfDay;
        public override bool Equals(object? obj) => obj is GameTime other && Equals(other);
        public override int GetHashCode() => MinuteOfDay;
        public int CompareTo(GameTime other) => MinuteOfDay.CompareTo(other.MinuteOfDay);
        public override string ToString()
            => string.Format(CultureInfo.InvariantCulture, "{0:00}:{1:00}", Hour, Minute);

        public static bool operator ==(GameTime left, GameTime right) => left.MinuteOfDay == right.MinuteOfDay;
        public static bool operator !=(GameTime left, GameTime right) => left.MinuteOfDay != right.MinuteOfDay;
        public static bool operator <(GameTime left, GameTime right) => left.MinuteOfDay < right.MinuteOfDay;
        public static bool operator <=(GameTime left, GameTime right) => left.MinuteOfDay <= right.MinuteOfDay;
        public static bool operator >(GameTime left, GameTime right) => left.MinuteOfDay > right.MinuteOfDay;
        public static bool operator >=(GameTime left, GameTime right) => left.MinuteOfDay >= right.MinuteOfDay;
    }
}
