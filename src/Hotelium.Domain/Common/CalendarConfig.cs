using System;
using System.Collections.Generic;

namespace Hotelium.Domain.Common
{
    public sealed class CalendarEventDefinition
    {
        public string Name { get; set; } = string.Empty;
        public int StartDayOfYear { get; set; } = 1;
        public int EndDayOfYear { get; set; } = 1;
        public float DemandMultiplier { get; set; } = 1.0f;
        public string Description { get; set; } = string.Empty;
    }

    /// <summary>
    /// Offline baked deterministic seasonality, climate weather pattern, and city event calendar
    /// (zero live network calls).
    /// </summary>
    public sealed class CalendarConfig
    {
        private static readonly int[] MonthLengths = { 31, 28, 31, 30, 31, 30, 31, 31, 30, 31, 30, 31 };

        public string Version { get; set; } = "1.0.0";
        public float[] MonthlySeasonMultipliers { get; set; } =
        {
            0.80f, 0.85f, 0.95f, 1.00f, 1.05f, 1.15f,
            1.25f, 1.22f, 1.10f, 1.00f, 0.85f, 1.10f
        };

        public Dictionary<string, float> WeatherDemandMultipliers { get; set; } = new Dictionary<string, float>(StringComparer.OrdinalIgnoreCase)
        {
            ["Sunny"] = 1.05f,
            ["Cloudy"] = 1.00f,
            ["Rainy"] = 0.93f,
            ["Stormy"] = 0.82f
        };

        public int[][] MonthWeatherWeights { get; set; } =
        {
            new[] { 20, 40, 28, 12 },
            new[] { 25, 38, 27, 10 },
            new[] { 32, 34, 24, 10 },
            new[] { 38, 30, 24, 8 },
            new[] { 46, 26, 20, 8 },
            new[] { 52, 22, 18, 8 },
            new[] { 58, 20, 14, 8 },
            new[] { 55, 22, 15, 8 },
            new[] { 44, 28, 20, 8 },
            new[] { 34, 34, 24, 8 },
            new[] { 22, 42, 26, 10 },
            new[] { 20, 42, 26, 12 }
        };

        public List<CalendarEventDefinition> Events { get; set; } = new List<CalendarEventDefinition>();

        public static CalendarConfig CreateDefault()
        {
            return new CalendarConfig
            {
                Events = new List<CalendarEventDefinition>
                {
                    new CalendarEventDefinition { Name = "New Year Market", StartDayOfYear = 1, EndDayOfYear = 4, DemandMultiplier = 1.25f, Description = "Winter city-break surge ringing in the new year." },
                    new CalendarEventDefinition { Name = "Trade Fair", StartDayOfYear = 45, EndDayOfYear = 50, DemandMultiplier = 1.35f, Description = "International expo driving high weekday corporate demand." },
                    new CalendarEventDefinition { Name = "Spring Festival", StartDayOfYear = 105, EndDayOfYear = 110, DemandMultiplier = 1.20f, Description = "Regional spring celebration attracting leisure travelers." },
                    new CalendarEventDefinition { Name = "Summer Peak", StartDayOfYear = 185, EndDayOfYear = 220, DemandMultiplier = 1.25f, Description = "Peak summer holiday travel season." },
                    new CalendarEventDefinition { Name = "Oktoberfest", StartDayOfYear = 262, EndDayOfYear = 278, DemandMultiplier = 1.45f, Description = "Major autumn festival with surging occupancy and rates." },
                    new CalendarEventDefinition { Name = "Holiday Market", StartDayOfYear = 335, EndDayOfYear = 358, DemandMultiplier = 1.30f, Description = "Festive December markets boosting weekend and family stays." }
                }
            };
        }

        public static int GetDayOfYear(int dayIndex)
        {
            int mod = ((dayIndex % 365) + 365) % 365;
            return mod + 1;
        }

        public static int GetMonthIndexFromDayOfYear(int dayOfYear)
        {
            int d = ((dayOfYear - 1) % 365 + 365) % 365;
            int accum = 0;
            for (int m = 0; m < 12; m++)
            {
                accum += MonthLengths[m];
                if (d < accum)
                {
                    return m;
                }
            }

            return 11;
        }

        public float GetSeasonMultiplier(int dayIndex)
        {
            int doy = GetDayOfYear(dayIndex);
            int month = GetMonthIndexFromDayOfYear(doy);
            if (MonthlySeasonMultipliers != null && MonthlySeasonMultipliers.Length == 12)
            {
                return MonthlySeasonMultipliers[month];
            }

            return 1.0f;
        }

        public WeatherCondition GetWeatherForDay(int dayIndex)
        {
            int doy = GetDayOfYear(dayIndex);
            int month = GetMonthIndexFromDayOfYear(doy);
            int[] weights = (MonthWeatherWeights != null && MonthWeatherWeights.Length == 12 && MonthWeatherWeights[month] != null && MonthWeatherWeights[month].Length == 4)
                ? MonthWeatherWeights[month]
                : new[] { 40, 30, 20, 10 };

            int total = weights[0] + weights[1] + weights[2] + weights[3];
            if (total <= 0)
            {
                return WeatherCondition.Cloudy;
            }

            // Deterministic integer mix (SplitMix-style) keyed strictly on dayIndex — zero RNG stream impact.
            unchecked
            {
                ulong x = (ulong)(uint)(dayIndex + 1) + 0x9E3779B97F4A7C15UL;
                x = (x ^ (x >> 30)) * 0xBF58476D1CE4E5B9UL;
                x = (x ^ (x >> 27)) * 0x94D049BB133111EBUL;
                x ^= x >> 31;
                int roll = (int)(x % (ulong)total);
                int accum = weights[0];
                if (roll < accum) return WeatherCondition.Sunny;
                accum += weights[1];
                if (roll < accum) return WeatherCondition.Cloudy;
                accum += weights[2];
                if (roll < accum) return WeatherCondition.Rainy;
                return WeatherCondition.Stormy;
            }
        }

        public float GetWeatherDemandMultiplier(WeatherCondition weather)
        {
            if (WeatherDemandMultipliers != null && WeatherDemandMultipliers.TryGetValue(weather.ToString(), out float mult))
            {
                return mult;
            }

            switch (weather)
            {
                case WeatherCondition.Sunny: return 1.05f;
                case WeatherCondition.Rainy: return 0.93f;
                case WeatherCondition.Stormy: return 0.82f;
                default: return 1.00f;
            }
        }

        public CalendarEventDefinition? GetActiveEvent(int dayIndex)
        {
            if (Events == null || Events.Count == 0)
            {
                return null;
            }

            int doy = GetDayOfYear(dayIndex);
            for (int i = 0; i < Events.Count; i++)
            {
                CalendarEventDefinition ev = Events[i];
                if (doy >= ev.StartDayOfYear && doy <= ev.EndDayOfYear)
                {
                    return ev;
                }
            }

            return null;
        }

        public List<(CalendarEventDefinition Event, int DaysUntil)> GetUpcomingEvents(int dayIndex, int lookAheadDays = 90)
        {
            var list = new List<(CalendarEventDefinition, int)>();
            if (Events == null || Events.Count == 0)
            {
                return list;
            }

            int doy = GetDayOfYear(dayIndex);
            for (int i = 0; i < Events.Count; i++)
            {
                CalendarEventDefinition ev = Events[i];
                int daysUntil;
                if (doy >= ev.StartDayOfYear && doy <= ev.EndDayOfYear)
                {
                    daysUntil = 0;
                }
                else if (ev.StartDayOfYear > doy)
                {
                    daysUntil = ev.StartDayOfYear - doy;
                }
                else
                {
                    daysUntil = (365 - doy) + ev.StartDayOfYear;
                }

                if (daysUntil <= lookAheadDays)
                {
                    list.Add((ev, daysUntil));
                }
            }

            list.Sort((a, b) => a.Item2.CompareTo(b.Item2));
            return list;
        }
    }
}
