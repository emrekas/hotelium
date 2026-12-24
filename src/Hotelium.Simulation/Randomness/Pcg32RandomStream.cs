using System;
using System.Collections.Generic;
using System.Globalization;

namespace Hotelium.Simulation.Randomness
{
    public readonly struct RngStreamState : IEquatable<RngStreamState>
    {
        public ulong State { get; }
        public ulong Increment { get; }

        public RngStreamState(ulong state, ulong increment)
        {
            State = state;
            Increment = increment;
        }

        public string StateDecimalString => State.ToString(CultureInfo.InvariantCulture);
        public string IncrementDecimalString => Increment.ToString(CultureInfo.InvariantCulture);

        public static RngStreamState FromDecimalStrings(string state, string increment)
        {
            if (!ulong.TryParse(state, NumberStyles.Integer, CultureInfo.InvariantCulture, out ulong parsedState))
            {
                throw new FormatException($"Invalid unsigned 64-bit RNG state '{state}'.");
            }

            if (!ulong.TryParse(increment, NumberStyles.Integer, CultureInfo.InvariantCulture, out ulong parsedInc))
            {
                throw new FormatException($"Invalid unsigned 64-bit RNG increment '{increment}'.");
            }

            return new RngStreamState(parsedState, parsedInc);
        }

        public bool Equals(RngStreamState other) => State == other.State && Increment == other.Increment;
        public override bool Equals(object? obj) => obj is RngStreamState other && Equals(other);

        public override int GetHashCode()
        {
            unchecked
            {
                return (State.GetHashCode() * 397) ^ Increment.GetHashCode();
            }
        }

        public static bool operator ==(RngStreamState left, RngStreamState right) => left.Equals(right);
        public static bool operator !=(RngStreamState left, RngStreamState right) => !left.Equals(right);
    }

    public interface IRandomStream
    {
        uint NextUInt32();
        int NextInt(int minInclusive, int maxExclusive);
        double NextDouble();
        int NextPoisson(double lambda);
        Guid NextDeterministicGuid();
        RngStreamState CaptureState();
        void RestoreState(RngStreamState state);
    }

    /// <summary>
    /// Cross-runtime deterministic PCG32 pseudo-random generator (06-simulation-architecture.md §4).
    /// Replaces System.Random so Mono, IL2CPP, and CoreCLR produce identical sequences.
    /// </summary>
    public sealed class Pcg32RandomStream : IRandomStream
    {
        private const ulong Multiplier = 6364136223846793005UL;
        private const double DoubleScale = 1.0 / 9007199254740992.0; // 2^53
        private const int MaxPoissonResult = 10000;

        private ulong _state;
        private ulong _inc;

        public Pcg32RandomStream(ulong initState, ulong initSequence)
        {
            Seed(initState, initSequence);
        }

        private Pcg32RandomStream(ulong rawState, ulong rawIncrement, bool raw)
        {
            _ = raw;
            if ((rawIncrement & 1UL) == 0UL)
            {
                throw new ArgumentException("PCG32 increment must be odd.", nameof(rawIncrement));
            }

            _state = rawState;
            _inc = rawIncrement;
        }

        public static Pcg32RandomStream FromState(RngStreamState state)
            => new Pcg32RandomStream(state.State, state.Increment, raw: true);

        public void Seed(ulong initState, ulong initSequence)
        {
            _state = 0UL;
            _inc = unchecked((initSequence << 1) | 1UL);
            NextUInt32();
            _state = unchecked(_state + initState);
            NextUInt32();
        }

        public uint NextUInt32()
        {
            ulong oldState = _state;
            _state = unchecked((oldState * Multiplier) + _inc);
            uint xorShifted = (uint)(((oldState >> 18) ^ oldState) >> 27);
            int rot = (int)(oldState >> 59);
            return (xorShifted >> rot) | (xorShifted << ((-rot) & 31));
        }

        public int NextInt(int minInclusive, int maxExclusive)
        {
            if (maxExclusive <= minInclusive)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(maxExclusive),
                    $"maxExclusive ({maxExclusive}) must be greater than minInclusive ({minInclusive}).");
            }

            uint bound = (uint)((long)maxExclusive - minInclusive);
            uint threshold = unchecked((0u - bound) % bound);
            while (true)
            {
                uint r = NextUInt32();
                if (r >= threshold)
                {
                    return (int)(minInclusive + (long)(r % bound));
                }
            }
        }

        /// <summary>Returns uniformly distributed double in [0.0, 1.0) with 53-bit precision.</summary>
        public double NextDouble()
        {
            ulong high = NextUInt32() >> 6; // 26 bits
            ulong low = NextUInt32() >> 5;  // 27 bits
            return ((high << 27) + low) * DoubleScale;
        }

        /// <summary>
        /// Deterministic Knuth Poisson sampler; splits lambda > 20 additively to avoid Math.Exp underflow.
        /// </summary>
        public int NextPoisson(double lambda)
        {
            if (lambda <= 0.0 || double.IsNaN(lambda))
            {
                return 0;
            }

            int total = 0;
            double remaining = lambda;
            while (remaining > 0.0 && total < MaxPoissonResult)
            {
                double chunk = remaining > 20.0 ? 20.0 : remaining;
                remaining -= chunk;
                total += SampleKnuthChunk(chunk);
            }

            return total > MaxPoissonResult ? MaxPoissonResult : total;
        }

        /// <summary>
        /// Generates a deterministic 128-bit GUID purely from PCG32 output (avoids Guid.NewGuid in sim loops).
        /// </summary>
        public Guid NextDeterministicGuid()
        {
            uint a = NextUInt32();
            uint b = NextUInt32();
            uint c = NextUInt32();
            uint d = NextUInt32();

            // RFC 4122 v4-shaped deterministic bit packing (little-endian layout).
            int data1 = unchecked((int)a);
            short data2 = unchecked((short)(b & 0xFFFFu));
            short data3 = unchecked((short)(((b >> 16) & 0x0FFFu) | 0x4000u));
            byte d0 = (byte)((c & 0x3Fu) | 0x80u);
            byte d1 = (byte)((c >> 8) & 0xFFu);
            byte d2 = (byte)((c >> 16) & 0xFFu);
            byte d3 = (byte)((c >> 24) & 0xFFu);
            byte d4 = (byte)(d & 0xFFu);
            byte d5 = (byte)((d >> 8) & 0xFFu);
            byte d6 = (byte)((d >> 16) & 0xFFu);
            byte d7 = (byte)((d >> 24) & 0xFFu);
            return new Guid(data1, data2, data3, d0, d1, d2, d3, d4, d5, d6, d7);
        }

        public RngStreamState CaptureState() => new RngStreamState(_state, _inc);

        public void RestoreState(RngStreamState state)
        {
            if ((state.Increment & 1UL) == 0UL)
            {
                throw new ArgumentException("PCG32 increment must be odd.", nameof(state));
            }

            _state = state.State;
            _inc = state.Increment;
        }

        private int SampleKnuthChunk(double lambda)
        {
            double limit = Math.Exp(-lambda);
            int k = 0;
            double p = 1.0;

            do
            {
                k++;
                p *= NextDouble();
            }
            while (p > limit && k < MaxPoissonResult);

            return k - 1;
        }
    }

    public static class SimulationRngNames
    {
        public const string Demand = "demand";
        public const string Guest = "guest";
        public const string Staff = "staff";
        public const string Maintenance = "maintenance";
        public const string Event = "event";

        public static readonly string[] AllOrdered = new[]
        {
            Demand,
            Guest,
            Staff,
            Maintenance,
            Event
        };
    }

    /// <summary>
    /// Five isolated PCG32 streams derived from a master seed via SplitMix64
    /// (matching 06-simulation-architecture.md §4 and 05-data-architecture.md §4).
    /// </summary>
    public sealed class SimulationRandomStreams
    {
        public Pcg32RandomStream Demand { get; }
        public Pcg32RandomStream Guest { get; }
        public Pcg32RandomStream Staff { get; }
        public Pcg32RandomStream Maintenance { get; }
        public Pcg32RandomStream Event { get; }

        public SimulationRandomStreams(
            Pcg32RandomStream demand,
            Pcg32RandomStream guest,
            Pcg32RandomStream staff,
            Pcg32RandomStream maintenance,
            Pcg32RandomStream eventStream)
        {
            Demand = demand ?? throw new ArgumentNullException(nameof(demand));
            Guest = guest ?? throw new ArgumentNullException(nameof(guest));
            Staff = staff ?? throw new ArgumentNullException(nameof(staff));
            Maintenance = maintenance ?? throw new ArgumentNullException(nameof(maintenance));
            Event = eventStream ?? throw new ArgumentNullException(nameof(eventStream));
        }

        public static SimulationRandomStreams FromMasterSeed(ulong masterSeed)
        {
            return new SimulationRandomStreams(
                CreateDerived(masterSeed, 0x9E3779B97F4A7C15UL, 1UL),
                CreateDerived(masterSeed, 0xBF58476D1CE4E5B9UL, 2UL),
                CreateDerived(masterSeed, 0x94D049BB133111EBUL, 3UL),
                CreateDerived(masterSeed, 0xD6E8FEB86659FD93UL, 4UL),
                CreateDerived(masterSeed, 0xA0761D6478BD642FUL, 5UL));
        }

        public Dictionary<string, RngStreamState> CaptureAll()
        {
            return new Dictionary<string, RngStreamState>(5, StringComparer.Ordinal)
            {
                [SimulationRngNames.Demand] = Demand.CaptureState(),
                [SimulationRngNames.Guest] = Guest.CaptureState(),
                [SimulationRngNames.Staff] = Staff.CaptureState(),
                [SimulationRngNames.Maintenance] = Maintenance.CaptureState(),
                [SimulationRngNames.Event] = Event.CaptureState()
            };
        }

        public void RestoreAll(IReadOnlyDictionary<string, RngStreamState> states)
        {
            if (states is null) throw new ArgumentNullException(nameof(states));

            Demand.RestoreState(Require(states, SimulationRngNames.Demand));
            Guest.RestoreState(Require(states, SimulationRngNames.Guest));
            Staff.RestoreState(Require(states, SimulationRngNames.Staff));
            Maintenance.RestoreState(Require(states, SimulationRngNames.Maintenance));
            Event.RestoreState(Require(states, SimulationRngNames.Event));
        }

        private static Pcg32RandomStream CreateDerived(ulong masterSeed, ulong salt, ulong streamSeq)
        {
            ulong derivedState = SplitMix64(unchecked(masterSeed + salt));
            ulong derivedSeq = SplitMix64(unchecked(masterSeed ^ (salt * 0x517CC1B727220A95UL) ^ streamSeq));
            return new Pcg32RandomStream(derivedState, derivedSeq);
        }

        private static ulong SplitMix64(ulong x)
        {
            ulong z = unchecked(x + 0x9E3779B97F4A7C15UL);
            z = unchecked((z ^ (z >> 30)) * 0xBF58476D1CE4E5B9UL);
            z = unchecked((z ^ (z >> 27)) * 0x94D049BB133111EBUL);
            return z ^ (z >> 31);
        }

        private static RngStreamState Require(IReadOnlyDictionary<string, RngStreamState> states, string name)
        {
            if (!states.TryGetValue(name, out RngStreamState state))
            {
                throw new KeyNotFoundException($"Missing RNG stream state '{name}'.");
            }

            return state;
        }
    }
}
