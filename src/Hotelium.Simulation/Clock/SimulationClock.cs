using System;
using System.Collections.Generic;
using Hotelium.Domain.Common;

namespace Hotelium.Simulation.Clock
{
    /// <summary>
    /// Simulation speed options matching GDD §9 (Pause / 1x / 2x / 4x).
    /// </summary>
    public enum SimulationSpeed
    {
        Paused = 0,
        Normal1x = 1,
        Fast2x = 2,
        VeryFast4x = 4
    }

    /// <summary>
    /// Result returned by <see cref="SimulationEngine.Advance"/>, <see cref="SimulationEngine.AdvanceTicks"/>,
    /// and <see cref="SimulationEngine.AdvanceDays"/>.
    /// </summary>
    public sealed class TickBatchResult
    {
        public int TicksExecuted { get; }
        public long TotalGameMinutes { get; }
        public bool StoppedDueToBankruptcy { get; }
        public IReadOnlyList<IDomainEvent> Events { get; }

        public TickBatchResult(
            int ticksExecuted,
            long totalGameMinutes,
            bool stoppedDueToBankruptcy,
            IReadOnlyList<IDomainEvent> events)
        {
            TicksExecuted = ticksExecuted;
            TotalGameMinutes = totalGameMinutes;
            StoppedDueToBankruptcy = stoppedDueToBankruptcy;
            Events = events ?? Array.Empty<IDomainEvent>();
        }
    }

    /// <summary>
    /// Fixed-timestep discrete clock (1 tick = 1 game minute).
    /// Uses zero wall-clock APIs (NFR-001, NFR-002).
    /// </summary>
    public sealed class SimulationClock
    {
        public const int MinutesPerDay = GameDate.MinutesPerDay; // 1440
        public const double Normal1xRealSecondsPerDay = 120.0;
        public const double Fast2xRealSecondsPerDay = 60.0;
        public const double VeryFast4xRealSecondsPerDay = 30.0;
        public const double MaxRealDeltaSeconds = 0.25;
        public const int MaxTicksPerAdvanceCall = 120;

        private double _realTimeAccumulator;

        public long TotalGameMinutes { get; private set; }
        public SimulationSpeed Speed { get; private set; }

        public GameDate CurrentDate => GameDate.FromTotalGameMinutes(TotalGameMinutes);
        public GameTime CurrentTime => GameTime.FromTotalGameMinutes(TotalGameMinutes);
        public int DayIndex => (int)(TotalGameMinutes / MinutesPerDay);
        public int DayNumber => DayIndex + 1;
        public int MinuteOfDay => (int)(TotalGameMinutes % MinutesPerDay);
        public int DayOfWeek => ((DayIndex % 7) + 7) % 7;

        public double RealTimeAccumulator => _realTimeAccumulator;

        /// <summary>Interpolation factor in [0, 1) between discrete ticks for smooth presentation rendering.</summary>
        public double MoveInterpolationAlpha
        {
            get
            {
                double tickDuration = GetRealSecondsPerTick(Speed);
                if (tickDuration <= 0.0)
                {
                    return 0.0;
                }

                double alpha = _realTimeAccumulator / tickDuration;
                if (alpha < 0.0) return 0.0;
                if (alpha >= 1.0) return 0.999999;
                return alpha;
            }
        }

        public SimulationClock(long initialTotalGameMinutes = 420, SimulationSpeed initialSpeed = SimulationSpeed.Normal1x)
        {
            if (initialTotalGameMinutes < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(initialTotalGameMinutes), "TotalGameMinutes cannot be negative.");
            }

            TotalGameMinutes = initialTotalGameMinutes;
            Speed = initialSpeed;
        }

        public static double GetGameMinutesPerRealSecond(SimulationSpeed speed)
        {
            switch (speed)
            {
                case SimulationSpeed.Paused:
                    return 0.0;
                case SimulationSpeed.Normal1x:
                    return MinutesPerDay / Normal1xRealSecondsPerDay; // 12
                case SimulationSpeed.Fast2x:
                    return MinutesPerDay / Fast2xRealSecondsPerDay; // 24
                case SimulationSpeed.VeryFast4x:
                    return MinutesPerDay / VeryFast4xRealSecondsPerDay; // 48
                default:
                    throw new ArgumentOutOfRangeException(nameof(speed), speed, "Unsupported simulation speed.");
            }
        }

        public static double GetRealSecondsPerTick(SimulationSpeed speed)
        {
            double rate = GetGameMinutesPerRealSecond(speed);
            return rate <= 0.0 ? 0.0 : 1.0 / rate;
        }

        public void SetSpeed(SimulationSpeed speed)
        {
            if (!Enum.IsDefined(typeof(SimulationSpeed), speed))
            {
                throw new ArgumentOutOfRangeException(nameof(speed), speed, "Unsupported simulation speed.");
            }

            Speed = speed;
            if (speed == SimulationSpeed.Paused)
            {
                _realTimeAccumulator = 0.0;
            }
        }

        public void ResetAccumulator()
        {
            _realTimeAccumulator = 0.0;
        }

        public void Restore(long totalGameMinutes, SimulationSpeed speed)
        {
            if (totalGameMinutes < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(totalGameMinutes), "TotalGameMinutes cannot be negative.");
            }

            TotalGameMinutes = totalGameMinutes;
            SetSpeed(speed);
            _realTimeAccumulator = 0.0;
        }

        /// <summary>
        /// Accumulates clamped real time and returns how many discrete 1-minute ticks should execute this frame.
        /// </summary>
        public int ConsumeRealDelta(double realDeltaSeconds, bool isFrozen)
        {
            if (isFrozen || Speed == SimulationSpeed.Paused)
            {
                _realTimeAccumulator = 0.0;
                return 0;
            }

            if (double.IsNaN(realDeltaSeconds) || double.IsInfinity(realDeltaSeconds) || realDeltaSeconds <= 0.0)
            {
                return 0;
            }

            double clamped = realDeltaSeconds > MaxRealDeltaSeconds ? MaxRealDeltaSeconds : realDeltaSeconds;
            double tickDuration = GetRealSecondsPerTick(Speed);
            _realTimeAccumulator += clamped;

            int ticks = 0;
            while (_realTimeAccumulator >= tickDuration && ticks < MaxTicksPerAdvanceCall)
            {
                _realTimeAccumulator -= tickDuration;
                ticks++;
            }

            // Prevent unbounded backlog accumulation across sustained frame hitches.
            if (ticks == MaxTicksPerAdvanceCall && _realTimeAccumulator > tickDuration)
            {
                _realTimeAccumulator = 0.0;
            }

            return ticks;
        }

        public long StepOneMinute()
        {
            TotalGameMinutes = checked(TotalGameMinutes + 1);
            return TotalGameMinutes;
        }
    }
}
