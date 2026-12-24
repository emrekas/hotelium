using System;
using Hotelium.Domain.Common;

namespace Hotelium.Domain.Market
{
    /// <summary>
    /// Deterministic weekly macroeconomic state machine with lagging demand index (Capital Dominion pattern).
    /// </summary>
    public sealed class MacroEconomyState
    {
        public EconomicPhase Phase { get; private set; }
        public float LaggedDemandIndex { get; private set; }
        public int WeeksInPhase { get; private set; }
        public int LastUpdatedWeekIndex { get; private set; }

        public float TargetDemandIndex => GetTargetDemandIndex(Phase);
        public float PhaseWageMultiplier => GetWageMultiplier(Phase);

        public string ForecastSummary
        {
            get
            {
                switch (Phase)
                {
                    case EconomicPhase.Boom: return "Peak tourism boom — watch for overheating and wage pressure.";
                    case EconomicPhase.Prosperity: return "Strong demand growth — steady expansion conditions.";
                    case EconomicPhase.Normal: return "Balanced lodging market with stable demand.";
                    case EconomicPhase.Recession: return "Demand cooling — protect cash reserves and trim variable costs.";
                    case EconomicPhase.Depression: return "Severe slump — conserve liquidity until recovery begins.";
                    default: return "Stable market conditions.";
                }
            }
        }

        public MacroEconomyState(EconomicPhase initialPhase = EconomicPhase.Normal, float laggedDemandIndex = 1.0f)
        {
            Phase = initialPhase;
            LaggedDemandIndex = Clamp(laggedDemandIndex, 0.35f, 1.50f);
        }

        public static MacroEconomyState Rehydrate(
            EconomicPhase phase,
            float laggedDemandIndex,
            int weeksInPhase,
            int lastUpdatedWeekIndex)
        {
            return new MacroEconomyState(phase, laggedDemandIndex)
            {
                WeeksInPhase = Math.Max(0, weeksInPhase),
                LastUpdatedWeekIndex = Math.Max(0, lastUpdatedWeekIndex)
            };
        }

        /// <summary>
        /// Advances macro economy by one week using deterministic RNG rolls.
        /// Returns true if the economic phase changed.
        /// </summary>
        public bool TickWeekly(
            int currentWeekIndex,
            double transitionRoll,
            double directionRoll,
            int minWeeksInPhase = 4,
            float weeklyChance = 0.12f,
            float lagRate = 0.05f)
        {
            if (currentWeekIndex <= LastUpdatedWeekIndex)
            {
                return false;
            }

            LastUpdatedWeekIndex = currentWeekIndex;
            WeeksInPhase++;

            bool phaseChanged = false;
            if (WeeksInPhase >= Math.Max(1, minWeeksInPhase) && transitionRoll < Clamp(weeklyChance, 0f, 1f))
            {
                EconomicPhase next = ResolveNextPhase(Phase, directionRoll);
                if (next != Phase)
                {
                    Phase = next;
                    WeeksInPhase = 0;
                    phaseChanged = true;
                }
            }

            float clampedLag = Clamp(lagRate, 0.01f, 0.50f);
            float target = GetTargetDemandIndex(Phase);
            LaggedDemandIndex = Clamp(LaggedDemandIndex + (clampedLag * (target - LaggedDemandIndex)), 0.35f, 1.50f);
            return phaseChanged;
        }

        public static float GetTargetDemandIndex(EconomicPhase phase)
        {
            switch (phase)
            {
                case EconomicPhase.Boom: return 1.30f;
                case EconomicPhase.Prosperity: return 1.15f;
                case EconomicPhase.Normal: return 1.00f;
                case EconomicPhase.Recession: return 0.70f;
                case EconomicPhase.Depression: return 0.40f;
                default: return 1.00f;
            }
        }

        public static float GetWageMultiplier(EconomicPhase phase)
        {
            switch (phase)
            {
                case EconomicPhase.Boom: return 1.12f;
                case EconomicPhase.Prosperity: return 1.05f;
                case EconomicPhase.Normal: return 1.00f;
                case EconomicPhase.Recession: return 0.94f;
                case EconomicPhase.Depression: return 0.88f;
                default: return 1.00f;
            }
        }

        private static EconomicPhase ResolveNextPhase(EconomicPhase current, double directionRoll)
        {
            switch (current)
            {
                case EconomicPhase.Depression:
                    return EconomicPhase.Recession;
                case EconomicPhase.Recession:
                    return directionRoll < 0.60 ? EconomicPhase.Normal : EconomicPhase.Depression;
                case EconomicPhase.Normal:
                    return directionRoll < 0.50 ? EconomicPhase.Prosperity : EconomicPhase.Recession;
                case EconomicPhase.Prosperity:
                    return directionRoll < 0.40 ? EconomicPhase.Boom : EconomicPhase.Normal;
                case EconomicPhase.Boom:
                    return directionRoll < 0.25 ? EconomicPhase.Recession : EconomicPhase.Prosperity;
                default:
                    return EconomicPhase.Normal;
            }
        }

        private static float Clamp(float value, float min, float max)
        {
            if (float.IsNaN(value) || float.IsInfinity(value)) return min;
            if (value < min) return min;
            if (value > max) return max;
            return value;
        }
    }
}
