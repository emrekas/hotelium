using System;
using System.Globalization;
using Hotelium.Domain.Common;
using Hotelium.Domain.Events;
using Hotelium.Domain.Operations;
using Hotelium.Domain.Research;
using Hotelium.Domain.World;

namespace Hotelium.Simulation.Systems
{
    public sealed class ResearchAndEmpireSystem : ISimulationSystem
    {
        public string Name => nameof(ResearchAndEmpireSystem);

        public void Tick(SimulationContext context)
        {
            if (!context.NightAuditTriggeredThisTick)
            {
                return;
            }

            var world = context.World;
            int dayIndex = context.NightAuditDay.DayIndex;

            // 1. Advance active research project by 1 day (+1 bonus day every 4 days if StarRating >= 3.5).
            if (!string.IsNullOrEmpty(world.Research.ActiveNodeId))
            {
                int bonusDays = (world.Reputation.StarRating >= 3.5f && dayIndex > 0 && (dayIndex % 4 == 0)) ? 1 : 0;
                string? completedId = world.Research.AccelerateDays(1 + bonusDays);
                if (!string.IsNullOrEmpty(completedId))
                {
                    ResearchNodeDefinition? def = ResearchCatalog.GetById(completedId);
                    context.Emit(new ResearchCompletedEvent(
                        context.CurrentGameMinute,
                        completedId!,
                        def?.Name ?? completedId!,
                        def?.UnlockSummary ?? string.Empty));
                }
            }

            // 2. Sync active branch stats & simulate background empire branches.
            EmpireState empire = world.Empire;
            empire.EnsureStarterBranch(world.Hotel.Name);

            int activeBookableRooms = world.CountBookableUnits();
            decimal lastDayProfit = 0m;
            decimal lastDayRevenue = 0m;
            if (world.Ledger.DailySnapshots.Count > 0)
            {
                var snap = world.Ledger.DailySnapshots[world.Ledger.DailySnapshots.Count - 1];
                lastDayRevenue = snap.RoomRevenue.Amount + snap.AncillaryRevenue.Amount;
                lastDayProfit = snap.OperatingProfit.Amount;
            }

            OwnedHotelBranch? activeBranch = empire.GetBranch(empire.ActiveBranchId);
            if (activeBranch != null)
            {
                activeBranch.HotelName = world.Hotel.Name;
                activeBranch.CountryCode = empire.ActiveCountryCode;
                activeBranch.Concept = empire.ActiveConcept;
                activeBranch.RoomCount = activeBookableRooms;
                activeBranch.UnlockedFloors = world.FloorGrid.UnlockedFloors;
                activeBranch.StarRating = world.Reputation.StarRating;
                activeBranch.EstimatedDailyRevenue = lastDayRevenue;
                activeBranch.EstimatedDailyProfit = lastDayProfit;
                if (world.Rivals.Count > 0)
                {
                    var share = RivalCompetitionSystem.ComputeCurrentMarketShare(world, context.Config, dayIndex);
                    activeBranch.MarketSharePercent = share.PlayerShare * 100f;
                }
            }

            decimal backgroundNetProfit = 0m;
            string currency = world.Hotel.CurrencyCode;
            for (int i = 0; i < empire.Branches.Count; i++)
            {
                OwnedHotelBranch branch = empire.Branches[i];
                if (string.Equals(branch.BranchId, empire.ActiveBranchId, StringComparison.Ordinal))
                {
                    continue;
                }

                CountryDefinition country = CountryMarketCatalog.GetOrDefault(branch.CountryCode);
                HotelConceptDefinition concept = HotelConceptCatalog.Get(branch.Concept);
                int effectiveRooms = Math.Max(4, branch.RoomCount > 0 ? branch.RoomCount : (4 + (branch.Level * 3)));
                float occupancy = Math.Min(0.92f, 0.48f + (0.06f * branch.Level) + (0.05f * country.DemandMultiplier * concept.DemandMultiplier));
                decimal adr = decimal.Round(115m * (decimal)country.AdrMultiplier * (decimal)concept.AdrMultiplier * (1m + (0.08m * (branch.Level - 1))), 2, MidpointRounding.AwayFromZero);
                decimal revenue = decimal.Round(effectiveRooms * (decimal)occupancy * adr, 2, MidpointRounding.AwayFromZero);
                decimal costRatio = (decimal)(0.54f * country.WageMultiplier * concept.UpkeepMultiplier);
                if (costRatio < 0.35m) costRatio = 0.35m;
                if (costRatio > 0.85m) costRatio = 0.85m;
                decimal profit = decimal.Round(revenue * (1m - costRatio), 2, MidpointRounding.AwayFromZero);

                branch.EstimatedDailyRevenue = revenue;
                branch.EstimatedDailyProfit = profit;
                branch.RoomCount = effectiveRooms;
                branch.MarketSharePercent = Math.Min(65f, 18f + (branch.Level * 7f));
                backgroundNetProfit += profit;
            }

            if (backgroundNetProfit != 0m)
            {
                TransactionCategory category = backgroundNetProfit > 0m
                    ? TransactionCategory.AncillaryRevenue
                    : TransactionCategory.PrestigeUpkeep;
                EconomyAndAuditSystem.PostTransaction(
                    context,
                    category,
                    Money.Of(backgroundNetProfit, currency),
                    "Empire branches daily net");
            }

            empire.TotalEmpireDailyProfitLastDay = lastDayProfit + backgroundNetProfit;

            // 3. Expire stale executive decisions & clear expired demand boost.
            ExecutiveDecisionState decisions = world.Decisions;
            if (decisions.DemandBoostUntilDay > 0 && dayIndex > decisions.DemandBoostUntilDay)
            {
                decisions.DemandBoostUntilDay = 0;
                decisions.ActiveDemandBoostMultiplier = 1.0f;
            }

            int pendingCount = 0;
            for (int i = decisions.ActiveDecisions.Count - 1; i >= 0; i--)
            {
                ExecutiveDecisionItem item = decisions.ActiveDecisions[i];
                if (item.IsResolved)
                {
                    continue;
                }

                if (dayIndex > item.ExpiresOnDay)
                {
                    item.IsResolved = true;
                }
                else
                {
                    pendingCount++;
                }
            }

            if (dayIndex >= decisions.NextDecisionDay && pendingCount < 2 && ExecutiveDecisionCatalog.All.Count > 0)
            {
                int idx = context.Random.Event.NextInt(0, ExecutiveDecisionCatalog.All.Count);
                ExecutiveDecisionTemplate tpl = ExecutiveDecisionCatalog.All[idx];
                string id = "dec_" + dayIndex.ToString(CultureInfo.InvariantCulture) + "_" + tpl.TemplateId;
                ExecutiveDecisionItem spawned = tpl.Instantiate(id, dayIndex);
                decisions.ActiveDecisions.Add(spawned);
                decisions.NextDecisionDay = dayIndex + 4 + context.Random.Event.NextInt(0, 4);

                context.Emit(new ExecutiveDecisionSpawnedEvent(
                    context.CurrentGameMinute,
                    spawned.Id,
                    spawned.Title,
                    spawned.CategoryTag));
            }
        }
    }
}
