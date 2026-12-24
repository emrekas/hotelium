using System;
using System.Collections.Generic;
using Hotelium.Domain.Common;

namespace Hotelium.Domain.Market
{
    public sealed class RivalActionRecord
    {
        public RivalActionKind Kind { get; }
        public int OccurredOnDay { get; }
        public float Magnitude { get; }
        public int DurationDays { get; }
        public Guid? TargetEmployeeId { get; }
        public string PublicDescription { get; }

        public RivalActionRecord(
            RivalActionKind kind,
            int occurredOnDay,
            float magnitude,
            int durationDays,
            string publicDescription,
            Guid? targetEmployeeId = null)
        {
            Kind = kind;
            OccurredOnDay = occurredOnDay;
            Magnitude = magnitude;
            DurationDays = Math.Max(0, durationDays);
            PublicDescription = publicDescription ?? string.Empty;
            TargetEmployeeId = targetEmployeeId;
        }
    }

    /// <summary>
    /// AI rival hotel state following symmetric cost economics (no hidden cheating bonuses).
    /// Difficulty scales aggression, never hidden stat multipliers.
    /// </summary>
    public sealed class RivalHotelState
    {
        private readonly List<RivalActionRecord> _recentActions = new List<RivalActionRecord>();

        public string Id { get; }
        public string Name { get; }
        public RivalArchetype Archetype { get; }
        public float Stars { get; private set; }
        public decimal BaseRate { get; private set; }
        public decimal CurrentRate { get; private set; }
        public decimal OperatingCostFloor { get; private set; }
        public float Occupancy { get; private set; }
        public float MarketShare { get; private set; }
        public float MarketingBudget { get; private set; }
        public float PricingAggressiveness { get; private set; }
        public RivalActionKind ActiveAction { get; private set; }
        public int ActiveActionUntilDay { get; private set; }
        public float ActiveActionMagnitude { get; private set; }
        public int PlayerCounterPromoUntilDay { get; private set; }
        public int? LastMatchedOnDay { get; private set; }
        public int CooldownUntilDay { get; private set; }
        public IReadOnlyList<RivalActionRecord> RecentActions => _recentActions;

        public RivalHotelState(
            string id,
            string name,
            RivalArchetype archetype,
            float stars,
            decimal baseRate,
            decimal operatingCostFloor,
            float marketingBudget,
            float pricingAggressiveness)
        {
            if (string.IsNullOrWhiteSpace(id)) throw new ArgumentException("Rival Id cannot be empty.", nameof(id));
            if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("Rival Name cannot be empty.", nameof(name));

            Id = id.Trim();
            Name = name.Trim();
            Archetype = archetype;
            Stars = Clamp(stars, 1f, 5f);
            BaseRate = Math.Max(1m, decimal.Round(baseRate, 2, MidpointRounding.AwayFromZero));
            OperatingCostFloor = Math.Max(1m, Math.Min(BaseRate, decimal.Round(operatingCostFloor, 2, MidpointRounding.AwayFromZero)));
            CurrentRate = BaseRate;
            Occupancy = 0.65f;
            MarketShare = 0.25f;
            MarketingBudget = Math.Max(0.1f, marketingBudget);
            PricingAggressiveness = Clamp(pricingAggressiveness, 0f, 1f);
            ActiveAction = RivalActionKind.None;
        }

        public static RivalHotelState Rehydrate(
            string id,
            string name,
            RivalArchetype archetype,
            float stars,
            decimal baseRate,
            decimal currentRate,
            decimal operatingCostFloor,
            float occupancy,
            float marketShare,
            float marketingBudget,
            float pricingAggressiveness,
            RivalActionKind activeAction,
            int activeActionUntilDay,
            float activeActionMagnitude,
            int playerCounterPromoUntilDay,
            int? lastMatchedOnDay,
            int cooldownUntilDay,
            IEnumerable<RivalActionRecord>? recentActions = null)
        {
            var r = new RivalHotelState(id, name, archetype, stars, baseRate, operatingCostFloor, marketingBudget, pricingAggressiveness)
            {
                CurrentRate = Math.Max(operatingCostFloor, decimal.Round(currentRate, 2, MidpointRounding.AwayFromZero)),
                Occupancy = Clamp(occupancy, 0f, 1f),
                MarketShare = Clamp(marketShare, 0f, 1f),
                ActiveAction = activeAction,
                ActiveActionUntilDay = Math.Max(0, activeActionUntilDay),
                ActiveActionMagnitude = activeActionMagnitude,
                PlayerCounterPromoUntilDay = Math.Max(0, playerCounterPromoUntilDay),
                LastMatchedOnDay = lastMatchedOnDay,
                CooldownUntilDay = Math.Max(0, cooldownUntilDay)
            };

            if (recentActions != null)
            {
                r._recentActions.AddRange(recentActions);
            }

            return r;
        }

        public void StartRateUndercut(int currentDay, float discountFraction, int durationDays, int cooldownDays = 5)
        {
            float clamped = Clamp(discountFraction, 0.05f, 0.65f);
            decimal targetRate = decimal.Round(BaseRate * (1m - (decimal)clamped), 2, MidpointRounding.AwayFromZero);
            if (targetRate < OperatingCostFloor)
            {
                targetRate = OperatingCostFloor;
            }

            CurrentRate = targetRate;
            ActiveAction = RivalActionKind.TargetedRateUndercut;
            ActiveActionUntilDay = currentDay + Math.Max(1, durationDays);
            ActiveActionMagnitude = clamped;
            CooldownUntilDay = ActiveActionUntilDay + Math.Max(1, cooldownDays);

            decimal pct = BaseRate > 0m ? decimal.Round((1m - (CurrentRate / BaseRate)) * 100m, 0) : 0m;
            AddActionRecord(new RivalActionRecord(
                RivalActionKind.TargetedRateUndercut,
                currentDay,
                clamped,
                durationDays,
                $"{Name} cut rates by {pct:0}% to {CurrentRate:0.##} for {durationDays} days."));
        }

        public void StartMarketingBlitz(int currentDay, float boostMultiplier, int durationDays, int cooldownDays = 6)
        {
            float clamped = Clamp(boostMultiplier, 1.1f, 2.5f);
            ActiveAction = RivalActionKind.MarketingBlitz;
            ActiveActionUntilDay = currentDay + Math.Max(1, durationDays);
            ActiveActionMagnitude = clamped;
            CooldownUntilDay = ActiveActionUntilDay + Math.Max(1, cooldownDays);

            AddActionRecord(new RivalActionRecord(
                RivalActionKind.MarketingBlitz,
                currentDay,
                clamped,
                durationDays,
                $"{Name} launched a {durationDays}-day marketing blitz."));
        }

        public void RecordPoachAttempt(int currentDay, Guid employeeId, string employeeName, decimal offerSalary, int warningDays, int cooldownDays = 8)
        {
            ActiveAction = RivalActionKind.StaffPoachAttempt;
            ActiveActionUntilDay = currentDay + Math.Max(1, warningDays);
            ActiveActionMagnitude = (float)offerSalary;
            CooldownUntilDay = ActiveActionUntilDay + Math.Max(1, cooldownDays);

            AddActionRecord(new RivalActionRecord(
                RivalActionKind.StaffPoachAttempt,
                currentDay,
                (float)offerSalary,
                warningDays,
                $"{Name} approached {employeeName} with a {offerSalary:0.##}/mo offer ({warningDays} days to respond).",
                employeeId));
        }

        public void ClearExpiredAction(int currentDay)
        {
            if (ActiveAction != RivalActionKind.None && currentDay >= ActiveActionUntilDay)
            {
                ActiveAction = RivalActionKind.None;
                ActiveActionMagnitude = 0f;
                CurrentRate = BaseRate;
            }
        }

        public void ApplyCounterPromo(int currentDay, int durationDays)
        {
            PlayerCounterPromoUntilDay = Math.Max(PlayerCounterPromoUntilDay, currentDay + Math.Max(1, durationDays));
        }

        public void RecordRateMatched(int currentDay)
        {
            LastMatchedOnDay = currentDay;
        }

        public void UpdateMetrics(float marketShare, float occupancy)
        {
            MarketShare = Clamp(marketShare, 0f, 1f);
            Occupancy = Clamp(occupancy, 0f, 1f);
        }

        public float GetEffectiveMarketingWeight(int currentDay)
        {
            float baseMkt = Math.Max(0.1f, MarketingBudget);
            if (ActiveAction == RivalActionKind.MarketingBlitz && currentDay < ActiveActionUntilDay)
            {
                baseMkt *= Math.Max(1.0f, ActiveActionMagnitude);
            }

            return baseMkt;
        }

        private void AddActionRecord(RivalActionRecord record)
        {
            _recentActions.Add(record);
            while (_recentActions.Count > 12)
            {
                _recentActions.RemoveAt(0);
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

    public readonly struct MarketShareResult
    {
        public readonly float PlayerShare;
        public readonly float DemandShareMultiplier;
        public readonly float[] RivalShares;

        public MarketShareResult(float playerShare, float demandShareMultiplier, float[] rivalShares)
        {
            PlayerShare = playerShare;
            DemandShareMultiplier = demandShareMultiplier;
            RivalShares = rivalShares;
        }
    }

    /// <summary>
    /// Multiplicative market share model (ABSL / Endurance literature) with loyal demand reserve.
    /// Zero NaN, zero negative, zero divide-by-zero guarantees.
    /// </summary>
    public static class MarketShareModel
    {
        public static MarketShareResult Compute(
            decimal playerAvgRate,
            float playerStars,
            float playerMarketingFactor,
            IReadOnlyList<RivalHotelState> rivals,
            int currentDay,
            float priceElasticity = -2.0f,
            float qualityElasticity = 0.45f,
            float marketingElasticity = 0.35f,
            float loyalDemandReserve = 0.40f,
            float counterPromoBoost = 0.35f)
        {
            int rivalCount = rivals?.Count ?? 0;
            if (rivalCount == 0)
            {
                return new MarketShareResult(1.0f, 1.0f, Array.Empty<float>());
            }

            int totalFirms = 1 + rivalCount;
            float baselineShare = 1.0f / totalFirms;
            float reserve = Clamp(loyalDemandReserve, 0f, 0.85f);
            float contestedPool = 1.0f - reserve;

            double pRate = Math.Max(1.0, (double)playerAvgRate);
            double sumRate = pRate;
            for (int i = 0; i < rivalCount; i++)
            {
                sumRate += Math.Max(1.0, (double)rivals![i].CurrentRate);
            }
            double avgMarketRate = Math.Max(1.0, sumRate / totalFirms);

            double absPriceElast = Math.Max(0.1, Math.Abs((double)priceElasticity));
            double qualElast = Math.Max(0.0, (double)qualityElasticity);
            double mktElast = Math.Max(0.0, (double)marketingElasticity);

            double pStars = Clamp(playerStars, 1f, 5f);
            double pMkt = Math.Max(0.1, (double)playerMarketingFactor);
            bool hasActiveCounterPromo = false;
            for (int i = 0; i < rivalCount; i++)
            {
                if (currentDay < rivals![i].PlayerCounterPromoUntilDay)
                {
                    hasActiveCounterPromo = true;
                    break;
                }
            }
            if (hasActiveCounterPromo)
            {
                pMkt *= (1.0 + Math.Max(0.0, (double)counterPromoBoost));
            }

            double playerWeight = SafeWeight(pRate / avgMarketRate, absPriceElast, pStars / 3.0, qualElast, pMkt, mktElast);
            var rivalWeights = new double[rivalCount];
            double totalWeight = playerWeight;

            for (int i = 0; i < rivalCount; i++)
            {
                RivalHotelState r = rivals![i];
                double rRate = Math.Max(1.0, (double)r.CurrentRate);
                double rStars = Clamp(r.Stars, 1f, 5f);
                double rMkt = Math.Max(0.1, (double)r.GetEffectiveMarketingWeight(currentDay));
                double w = SafeWeight(rRate / avgMarketRate, absPriceElast, rStars / 3.0, qualElast, rMkt, mktElast);
                rivalWeights[i] = w;
                totalWeight += w;
            }

            float playerShare;
            var rivalShares = new float[rivalCount];
            if (totalWeight <= 0.0 || double.IsNaN(totalWeight) || double.IsInfinity(totalWeight))
            {
                playerShare = baselineShare;
                for (int i = 0; i < rivalCount; i++) rivalShares[i] = baselineShare;
            }
            else
            {
                float loyalPerFirm = reserve * baselineShare;
                playerShare = Clamp((float)(loyalPerFirm + (contestedPool * (playerWeight / totalWeight))), 0.01f, 0.99f);
                for (int i = 0; i < rivalCount; i++)
                {
                    rivalShares[i] = Clamp((float)(loyalPerFirm + (contestedPool * (rivalWeights[i] / totalWeight))), 0.01f, 0.99f);
                }
            }

            float demandMult = Clamp(playerShare / baselineShare, 0.35f, 2.25f);
            return new MarketShareResult(playerShare, demandMult, rivalShares);
        }

        private static double SafeWeight(
            double relativePrice,
            double absPriceElast,
            double relativeStars,
            double qualElast,
            double mktFactor,
            double mktElast)
        {
            double clampedRelPrice = Math.Max(0.25, Math.Min(4.0, relativePrice));
            double priceTerm = Math.Pow(clampedRelPrice, -absPriceElast);
            double qualTerm = Math.Pow(Math.Max(0.25, relativeStars), qualElast);
            double mktTerm = Math.Pow(Math.Max(0.1, mktFactor), mktElast);
            double w = priceTerm * qualTerm * mktTerm;
            if (double.IsNaN(w) || double.IsInfinity(w) || w < 0.0001) return 0.0001;
            return Math.Min(1000.0, w);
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
