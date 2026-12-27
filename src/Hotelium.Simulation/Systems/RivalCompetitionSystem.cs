using System;
using System.Collections.Generic;
using Hotelium.Domain.Common;
using Hotelium.Domain.Events;
using Hotelium.Domain.Market;
using Hotelium.Domain.Operations;
using Hotelium.Domain.World;
using Hotelium.Domain.Rooms;

namespace Hotelium.Simulation.Systems
{
    /// <summary>
    /// Simulates 3 named local AI rival hotels using symmetric economics (no hidden bonuses).
    /// Difficulty controls rival aggression; price wars respect operating cost floors and bounded durations.
    /// </summary>
    public sealed class RivalCompetitionSystem : ISimulationSystem
    {
        public const string SparInnId = "rival_sparinn";
        public const string VelvetCornerId = "rival_velvet";
        public const string NordicStayId = "rival_nordic";

        public string Name => "RivalCompetition";

        public void Tick(SimulationContext context)
        {
            if (!context.NightAuditTriggeredThisTick)
            {
                return;
            }

            var world = context.World;
            var cfg = context.Config;
            int dayIndex = context.NightAuditDay.DayIndex;
            DifficultyPresetConfig preset = cfg.GetDifficultyPreset(world.Hotel.Difficulty);

            // 1. Clear expired rival actions & counter-promos.
            for (int i = 0; i < world.Rivals.Count; i++)
            {
                world.Rivals[i].ClearExpiredAction(dayIndex);
            }

            // 2. Check expired staff poach risks (player didn't retain in time).
            for (int i = 0; i < world.SortedEmployees.Count; i++)
            {
                Employee emp = world.SortedEmployees[i];
                if (emp.State == EmployeeState.Resigned || !emp.PoachRiskActive)
                {
                    continue;
                }

                if (dayIndex >= emp.PoachExpiresOnDay)
                {
                    string rivalId = emp.PoachRivalId;
                    EmployeeAiAndTaskSystem.ReleaseEmployeeTask(world, emp);
                    emp.Resign();
                    world.Hotel.ActivateCrisisRecovery(dayIndex, cfg.Challenge.CrisisRecoveryDampingDays);
                    context.Emit(new EmployeePoachedEvent(context.CurrentGameMinute, emp.Id, emp.DisplayName, rivalId));
                }
            }

            if (world.Rivals.Count == 0)
            {
                return;
            }

            // 3. Recompute observable market shares & occupancy for player + rivals.
            MarketShareResult shareResult = ComputeCurrentMarketShare(world, cfg, dayIndex);
            for (int i = 0; i < world.Rivals.Count; i++)
            {
                RivalHotelState r = world.Rivals[i];
                float rShare = i < shareResult.RivalShares.Length ? shareResult.RivalShares[i] : 0.25f;
                float rOcc = Clamp(0.35f + (rShare * 1.45f) * world.MacroEconomy.LaggedDemandIndex, 0.20f, 0.96f);
                r.UpdateMetrics(rShare, rOcc);
            }

            // 4. Trigger bounded rival actions based on DifficultyPreset.RivalAggression and player share.
            if (preset.RivalAggression <= 0f || world.Hotel.IsBankrupt)
            {
                return;
            }

            // Avoid overlapping rival wars in the very first few opening days so players get oriented.
            if (dayIndex < 5)
            {
                return;
            }

            decimal playerAvgRate = GetPlayerAverageRate(world);
            for (int i = 0; i < world.Rivals.Count; i++)
            {
                RivalHotelState rival = world.Rivals[i];
                if (rival.ActiveAction != RivalActionKind.None || dayIndex < rival.CooldownUntilDay)
                {
                    continue;
                }

                bool playerThreatening = shareResult.PlayerShare >= 0.22f || playerAvgRate < rival.CurrentRate * 1.05m;
                if (!playerThreatening)
                {
                    continue;
                }

                // Aggression scales daily chance cleanly (Relaxed 0%, Normal ~4%, Hard ~8%, Tycoon ~12%).
                double triggerChance = 0.12 * preset.RivalAggression * (0.6 + (0.4 * rival.PricingAggressiveness));
                if (context.Random.Event.NextDouble() >= triggerChance)
                {
                    continue;
                }

                ExecuteRivalAction(context, rival, preset, dayIndex);
                break; // At most one new rival crisis per day so player isn't spammed.
            }
        }

        public static void SeedDefaultRivals(State.SimulationWorld world)
        {
            if (world.Rivals.Count > 0)
            {
                return;
            }

            decimal avgBase = GetPlayerAverageBasePrice(world);
            if (avgBase <= 0m)
            {
                avgBase = 110m;
            }

            world.Rivals.Add(new RivalHotelState(
                SparInnId,
                "SparInn Express",
                RivalArchetype.BudgetUndercutter,
                stars: 2.6f,
                baseRate: avgBase * 0.85m,
                operatingCostFloor: avgBase * 0.55m,
                marketingBudget: 0.95f,
                pricingAggressiveness: 0.85f));

            world.Rivals.Add(new RivalHotelState(
                VelvetCornerId,
                "Velvet Corner Boutique",
                RivalArchetype.BoutiqueQuality,
                stars: 4.2f,
                baseRate: avgBase * 1.22m,
                operatingCostFloor: avgBase * 0.78m,
                marketingBudget: 1.05f,
                pricingAggressiveness: 0.45f));

            world.Rivals.Add(new RivalHotelState(
                NordicStayId,
                "NordicStay Group",
                RivalArchetype.CorporateChain,
                stars: 3.5f,
                baseRate: avgBase * 1.02m,
                operatingCostFloor: avgBase * 0.68m,
                marketingBudget: 1.15f,
                pricingAggressiveness: 0.65f));
        }

        public static void SeedRivalsForCountry(State.SimulationWorld world, string countryCode)
        {
            world.Rivals.Clear();
            CountryDefinition country = CountryMarketCatalog.GetOrDefault(countryCode);
            if (country.Rivals.Length == 0)
            {
                SeedDefaultRivals(world);
                return;
            }

            for (int i = 0; i < country.Rivals.Length; i++)
            {
                CountryRivalTemplate rt = country.Rivals[i];
                decimal baseRate = rt.BaseRate > 0m ? rt.BaseRate : 120m;
                world.Rivals.Add(new RivalHotelState(
                    rt.Id,
                    rt.Name,
                    rt.Archetype,
                    stars: rt.QualityScore,
                    baseRate: baseRate,
                    operatingCostFloor: decimal.Round(baseRate * 0.62m, 2, MidpointRounding.AwayFromZero),
                    marketingBudget: rt.Archetype == RivalArchetype.CorporateChain ? 1.15f : 1.00f,
                    pricingAggressiveness: rt.Aggression));
            }
        }

        public static MarketShareResult ComputeCurrentMarketShare(State.SimulationWorld world, BalanceConfig cfg, int dayIndex)
        {
            decimal playerAvgRate = GetPlayerAverageRate(world);
            float playerStars = world.Reputation.StarRating;
            float playerMktFactor = cfg.GetMarketingTierConfig(world.Marketing.ActiveTier).DemandMultiplier;

            ChallengeConfig cc = cfg.Challenge;
            return MarketShareModel.Compute(
                playerAvgRate,
                playerStars,
                playerMktFactor,
                world.Rivals,
                dayIndex,
                cc.PriceShareElasticity,
                cc.QualityShareElasticity,
                cc.MarketingShareElasticity,
                cc.LoyalDemandReserve,
                cc.CounterPromoShareBoost);
        }

        private static void ExecuteRivalAction(
            SimulationContext context,
            RivalHotelState rival,
            DifficultyPresetConfig preset,
            int dayIndex)
        {
            var world = context.World;
            var cc = context.Config.Challenge;
            double roll = context.Random.Event.NextDouble();

            // Check whether a poachable employee exists.
            Employee? poachTarget = FindPoachableEmployee(world, preset, dayIndex);
            bool canPoach = poachTarget != null && preset.RivalAggression >= 0.35f;

            RivalActionKind chosen;
            if (rival.Archetype == RivalArchetype.BudgetUndercutter)
            {
                chosen = roll < 0.65 ? RivalActionKind.TargetedRateUndercut
                       : (canPoach && roll > 0.85 ? RivalActionKind.StaffPoachAttempt : RivalActionKind.MarketingBlitz);
            }
            else if (rival.Archetype == RivalArchetype.BoutiqueQuality)
            {
                chosen = (canPoach && roll < 0.35) ? RivalActionKind.StaffPoachAttempt
                       : (roll < 0.80 ? RivalActionKind.MarketingBlitz : RivalActionKind.TargetedRateUndercut);
            }
            else
            {
                chosen = roll < 0.45 ? RivalActionKind.TargetedRateUndercut
                       : (roll < 0.78 ? RivalActionKind.MarketingBlitz
                       : (canPoach ? RivalActionKind.StaffPoachAttempt : RivalActionKind.MarketingBlitz));
            }

            if (chosen == RivalActionKind.TargetedRateUndercut)
            {
                float discount = preset.RivalAggression >= 0.9f ? 0.40f
                               : preset.RivalAggression >= 0.6f ? 0.32f
                               : 0.22f;
                int duration = preset.RivalAggression >= 0.9f ? 8
                             : preset.RivalAggression >= 0.6f ? 6
                             : 5;
                rival.StartRateUndercut(dayIndex, discount, duration);
                RivalActionRecord last = rival.RecentActions[rival.RecentActions.Count - 1];
                context.Emit(new RivalActionTriggeredEvent(
                    context.CurrentGameMinute, rival.Id, rival.Name, chosen, last.Magnitude, duration, last.PublicDescription));
            }
            else if (chosen == RivalActionKind.MarketingBlitz)
            {
                float boost = 1.35f + (0.45f * preset.RivalAggression);
                int duration = 6;
                rival.StartMarketingBlitz(dayIndex, boost, duration);
                RivalActionRecord last = rival.RecentActions[rival.RecentActions.Count - 1];
                context.Emit(new RivalActionTriggeredEvent(
                    context.CurrentGameMinute, rival.Id, rival.Name, chosen, last.Magnitude, duration, last.PublicDescription));
            }
            else if (chosen == RivalActionKind.StaffPoachAttempt && poachTarget != null)
            {
                decimal offerSalary = decimal.Round(poachTarget.MonthlySalary.Amount * 1.15m, 2, MidpointRounding.AwayFromZero);
                int expiresOnDay = dayIndex + Math.Max(2, cc.PoachWarningDays);
                poachTarget.FlagPoachRisk(rival.Id, offerSalary, expiresOnDay);
                rival.RecordPoachAttempt(dayIndex, poachTarget.Id.Value, poachTarget.DisplayName, offerSalary, cc.PoachWarningDays);
                RivalActionRecord last = rival.RecentActions[rival.RecentActions.Count - 1];

                context.Emit(new EmployeePoachWarningEvent(
                    context.CurrentGameMinute, poachTarget.Id, poachTarget.DisplayName, rival.Id, rival.Name, offerSalary, expiresOnDay + 1));
                context.Emit(new RivalActionTriggeredEvent(
                    context.CurrentGameMinute, rival.Id, rival.Name, chosen, (float)offerSalary, cc.PoachWarningDays, last.PublicDescription));
            }
        }

        private static Employee? FindPoachableEmployee(State.SimulationWorld world, DifficultyPresetConfig preset, int dayIndex)
        {
            int activeCount = 0;
            for (int i = 0; i < world.SortedEmployees.Count; i++)
            {
                if (world.SortedEmployees[i].State != EmployeeState.Resigned) activeCount++;
            }

            // Avoid silently wiping out tiny 1-2 person starter teams on Normal; keep poaching real on Hard/Tycoon or unhappy teams.
            int minTeamSize = preset.RivalAggression >= 0.70f ? 2 : 3;
            if (activeCount < minTeamSize)
            {
                return null;
            }

            if (preset.RivalAggression < 0.70f && world.Stays.Count == 0 && world.ActiveReservations.Count == 0)
            {
                return null;
            }

            Employee? best = null;
            for (int i = 0; i < world.SortedEmployees.Count; i++)
            {
                Employee e = world.SortedEmployees[i];
                if (e.State == EmployeeState.Resigned || e.PoachRiskActive || dayIndex < e.RetentionProtectedUntilDay)
                {
                    continue;
                }

                // On Normal/relaxed-mid aggression, rivals only poach dissatisfied staff (< 75 morale).
                if (preset.RivalAggression < 0.70f && e.Morale >= 75f)
                {
                    continue;
                }

                if (best == null || e.Skill > best.Skill || (e.Skill == best.Skill && e.Morale < best.Morale))
                {
                    best = e;
                }
            }

            return best;
        }

        public static DomainResult MatchRivalRate(SimulationContext context, string rivalId)
        {
            var world = context.World;
            var cfg = context.Config;
            RivalHotelState? rival = world.GetRival(rivalId);
            if (rival == null)
            {
                return DomainResult.Fail("RIVAL_NOT_FOUND", $"Rival '{rivalId}' not found.");
            }

            int updated = 0;
            for (int i = 0; i < world.SortedRoomTypes.Count; i++)
            {
                RoomType rt = world.SortedRoomTypes[i];
                if (!rt.IsUnlocked) continue;
                rt.SetRate(rival.CurrentRate, cfg.MinRateMultiplier, cfg.MaxRateMultiplier);
                updated++;
            }

            rival.RecordRateMatched(context.CurrentDay.DayIndex);
            context.Emit(new RivalCounterplayEvent(
                context.CurrentGameMinute,
                rival.Id,
                "MatchRivalRate",
                $"Matched {rival.Name}'s rate ({rival.CurrentRate:0.##}) across {updated} unlocked room types."));
            return DomainResult.Ok();
        }

        public static DomainResult LaunchCounterPromo(SimulationContext context, string rivalId)
        {
            var world = context.World;
            var cfg = context.Config;
            RivalHotelState? rival = world.GetRival(rivalId);
            if (rival == null)
            {
                return DomainResult.Fail("RIVAL_NOT_FOUND", $"Rival '{rivalId}' not found.");
            }

            DifficultyPresetConfig preset = cfg.GetDifficultyPreset(world.Hotel.Difficulty);
            decimal costAmount = decimal.Round(cfg.Challenge.CounterPromoCost * preset.CostOfGoodsMultiplier, 2, MidpointRounding.AwayFromZero);
            Money cost = Money.Of(costAmount, world.Hotel.CurrencyCode);
            if (world.Ledger.CurrentBalance < cost)
            {
                return DomainResult.Fail("INSUFFICIENT_FUNDS", $"Need {cost} for counter-promotion, have {world.Ledger.CurrentBalance}.");
            }

            EconomyAndAuditSystem.PostTransaction(
                context,
                TransactionCategory.MarketingPromo,
                -cost,
                $"Counter-promo vs {rival.Name}");

            rival.ApplyCounterPromo(context.CurrentDay.DayIndex, cfg.Challenge.CounterPromoDurationDays);
            context.Emit(new RivalCounterplayEvent(
                context.CurrentGameMinute,
                rival.Id,
                "LaunchCounterPromo",
                $"Launched {cfg.Challenge.CounterPromoDurationDays}-day counter-promo against {rival.Name} ({cost.ToDisplayString()})."));
            return DomainResult.Ok();
        }

        public static DomainResult PayRetentionBonus(SimulationContext context, EmployeeId employeeId)
        {
            var world = context.World;
            var cfg = context.Config;
            Employee? emp = world.GetEmployee(employeeId);
            if (emp == null || emp.State == EmployeeState.Resigned)
            {
                return DomainResult.Fail("EMPLOYEE_NOT_FOUND", $"Employee '{employeeId}' not found.");
            }

            decimal bonusAmount = decimal.Round(emp.MonthlySalary.Amount * cfg.Challenge.RetentionBonusRate, 2, MidpointRounding.AwayFromZero);
            Money bonus = Money.Of(bonusAmount, world.Hotel.CurrencyCode);
            if (world.Ledger.CurrentBalance < bonus)
            {
                return DomainResult.Fail("INSUFFICIENT_FUNDS", $"Need {bonus} for retention bonus, have {world.Ledger.CurrentBalance}.");
            }

            if (bonus.Amount > 0m)
            {
                EconomyAndAuditSystem.PostTransaction(
                    context,
                    TransactionCategory.RetentionBonus,
                    -bonus,
                    $"Retention bonus ({emp.DisplayName})",
                    emp.Id.Value);
            }

            string priorRivalId = emp.PoachRivalId;
            emp.ApplyRetentionBonus(cfg.Challenge.RetentionBonusMoraleBoost, context.CurrentDay.DayIndex + 30);
            context.Emit(new RivalCounterplayEvent(
                context.CurrentGameMinute,
                priorRivalId,
                "PayRetentionBonus",
                $"Paid {bonus.ToDisplayString()} retention bonus to keep {emp.DisplayName} (+{cfg.Challenge.RetentionBonusMoraleBoost:0} morale, 30d poach shield)."));
            return DomainResult.Ok();
        }

        public static decimal GetPlayerAverageRate(State.SimulationWorld world)
        {
            decimal sum = 0m;
            int count = 0;
            for (int i = 0; i < world.SortedRoomTypes.Count; i++)
            {
                RoomType rt = world.SortedRoomTypes[i];
                if (rt.IsUnlocked)
                {
                    sum += rt.PlayerNightlyRate.Amount;
                    count++;
                }
            }

            if (count == 0 && world.SortedRoomTypes.Count > 0)
            {
                for (int i = 0; i < world.SortedRoomTypes.Count; i++)
                {
                    sum += world.SortedRoomTypes[i].PlayerNightlyRate.Amount;
                    count++;
                }
            }

            return count > 0 ? sum / count : 110m;
        }

        private static decimal GetPlayerAverageBasePrice(State.SimulationWorld world)
        {
            decimal sum = 0m;
            int count = 0;
            for (int i = 0; i < world.SortedRoomTypes.Count; i++)
            {
                RoomType rt = world.SortedRoomTypes[i];
                if (rt.IsUnlocked)
                {
                    sum += rt.BaseNightlyPrice.Amount;
                    count++;
                }
            }

            if (count == 0 && world.SortedRoomTypes.Count > 0)
            {
                for (int i = 0; i < world.SortedRoomTypes.Count; i++)
                {
                    sum += world.SortedRoomTypes[i].BaseNightlyPrice.Amount;
                    count++;
                }
            }

            return count > 0 ? sum / count : 110m;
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
