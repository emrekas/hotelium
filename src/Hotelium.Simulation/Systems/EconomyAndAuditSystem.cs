using System;
using Hotelium.Domain.Common;
using Hotelium.Domain.Economy;
using Hotelium.Domain.Events;
using Hotelium.Domain.Operations;
using Hotelium.Domain.Reservations;
using Hotelium.Domain.Rooms;
using Hotelium.Domain.World;

namespace Hotelium.Simulation.Systems
{
    /// <summary>
    /// System 6: Posts Night Audit room revenue, daily utilities, marketing spend, and exact KPIs
    /// (Occupancy %, ADR, RevPAR, Cash Runway — FR-050..FR-052), and runs Day-30 Monthly Cycle
    /// (payroll, declining-balance loan installments, profitable-month evaluation — FR-054).
    /// </summary>
    public sealed class EconomyAndAuditSystem : ISimulationSystem
    {
        public string Name => "EconomyAndAudit";

        public void Tick(SimulationContext context)
        {
            if (context.NightAuditTriggeredThisTick)
            {
                RunNightAudit(context, context.NightAuditDay);
            }

            if (context.MonthlyCycleTriggeredThisTick)
            {
                RunMonthlyCycle(context, context.MonthlyCycleIndex);
            }
        }

        public static FinancialTransaction PostTransaction(
            SimulationContext context,
            TransactionCategory category,
            Money signedAmount,
            string description,
            Guid? referenceId = null,
            GameDate? businessDay = null)
        {
            GameDate day = businessDay ?? context.CurrentDay;
            FinancialTransaction tx = context.World.Ledger.Append(
                context.CurrentGameMinute,
                day,
                category,
                signedAmount,
                description,
                referenceId,
                explicitId: context.NextTransactionId());

            context.Emit(new TransactionRecordedEvent(
                context.CurrentGameMinute,
                tx.Id,
                tx.Category,
                tx.SignedAmount,
                context.World.Ledger.CurrentBalance));

            return tx;
        }

        private static void RunNightAudit(SimulationContext context, GameDate auditDay)
        {
            var world = context.World;
            var cfg = context.Config;
            string currency = world.Hotel.CurrencyCode;

            // 1. Post nightly room charges for InHouse stays covering auditDay.
            int soldRooms = 0;
            for (int i = 0; i < world.ActiveReservations.Count; i++)
            {
                Reservation res = world.ActiveReservations[i];
                if (res.Status != ReservationStatus.InHouse)
                {
                    continue;
                }

                if (auditDay < res.CheckInDate || auditDay >= res.CheckOutDate)
                {
                    continue;
                }

                string nightDesc = $"Room night ({auditDay})";
                bool alreadyCharged = false;
                for (int fi = 0; fi < res.Folio.Items.Count; fi++)
                {
                    if (res.Folio.Items[fi].Type == FolioLineItemType.NightlyCharge &&
                        string.Equals(res.Folio.Items[fi].Description, nightDesc, StringComparison.Ordinal))
                    {
                        alreadyCharged = true;
                        break;
                    }
                }

                if (!alreadyCharged)
                {
                    res.Folio.PostLineItem(
                        FolioLineItemType.NightlyCharge,
                        context.CurrentGameMinute,
                        nightDesc,
                        res.LockedNightlyRate,
                        itemId: context.Random.Event.NextDeterministicGuid());

                    PostTransaction(
                        context,
                        TransactionCategory.RoomRevenue,
                        res.LockedNightlyRate,
                        $"Room revenue ({auditDay})",
                        res.Id.Value,
                        auditDay);

                    decimal commRate = MarketAndDemandSystem.GetChannelCommissionRate(res.Channel);
                    decimal commAmount = decimal.Round(res.LockedNightlyRate.Amount * commRate, 2, MidpointRounding.AwayFromZero);
                    if (commAmount > 0m)
                    {
                        PostTransaction(
                            context,
                            TransactionCategory.ChannelCommission,
                            Money.Of(-commAmount, currency),
                            $"{res.Channel} commission ({commRate * 100m:0}%, {auditDay})",
                            res.Id.Value,
                            auditDay);
                    }
                }

                soldRooms++;
            }

            // 1b. Daily amenity revenue from connected Restaurant (F&B) and Spa rooms.
            int connectedRestaurants = 0;
            int connectedSpas = 0;
            for (int i = 0; i < world.FloorGrid.Rooms.Count; i++)
            {
                var pr = world.FloorGrid.Rooms[i];
                if (!pr.IsConnectedToReception) continue;
                if (pr.Category == RoomCategory.Restaurant) connectedRestaurants++;
                else if (pr.Category == RoomCategory.Spa) connectedSpas++;
            }

            CountryDefinition activeCountry = CountryMarketCatalog.GetOrDefault(world.Empire.ActiveCountryCode);
            HotelConceptDefinition activeConcept = HotelConceptCatalog.Get(world.Empire.ActiveConcept);

            if (connectedRestaurants > 0 && soldRooms > 0)
            {
                decimal fnbRevenue = decimal.Round(connectedRestaurants * soldRooms * 28m * (decimal)activeCountry.AdrMultiplier, 2, MidpointRounding.AwayFromZero);
                if (fnbRevenue > 0m)
                {
                    PostTransaction(
                        context,
                        TransactionCategory.AncillaryRevenue,
                        Money.Of(fnbRevenue, currency),
                        $"Restaurant F&B revenue ({connectedRestaurants}x, {soldRooms} occupied)",
                        businessDay: auditDay);
                }
            }

            if (connectedSpas > 0 && soldRooms > 0)
            {
                decimal spaRevenue = decimal.Round(connectedSpas * soldRooms * 42m * (decimal)activeCountry.AdrMultiplier, 2, MidpointRounding.AwayFromZero);
                if (spaRevenue > 0m)
                {
                    PostTransaction(
                        context,
                        TransactionCategory.AncillaryRevenue,
                        Money.Of(spaRevenue, currency),
                        $"Spa wellness revenue ({connectedSpas}x, {soldRooms} occupied)",
                        businessDay: auditDay);
                }
            }

            // 2. Daily utilities (base + per built guest room, scaled by star tier, difficulty, green tech & concept).
            DifficultyPresetConfig preset = cfg.GetDifficultyPreset(world.Hotel.Difficulty);
            int tierIndex = Math.Max(1, (int)world.Hotel.CurrentTier);
            context.Navigation.EnsureCacheValid(world.FloorGrid);
            int builtGuestRooms = context.Navigation.BuiltGuestRoomCount;
            decimal upkeepMult = (decimal)activeConcept.UpkeepMultiplier * (world.Research.IsCompleted("ops_green_hotel") ? 0.75m : 1.00m);
            decimal utilitiesAmount = decimal.Round(ComputeDailyUtilities(cfg, preset, tierIndex, builtGuestRooms) * upkeepMult, 2, MidpointRounding.AwayFromZero);
            if (utilitiesAmount > 0m)
            {
                PostTransaction(
                    context,
                    TransactionCategory.Utilities,
                    Money.Of(-utilitiesAmount, currency),
                    $"Daily utilities ({builtGuestRooms} rooms, Tier {tierIndex})",
                    businessDay: auditDay);
            }

            // 2b. Daily property rent (footprint + tier + gentle age escalation).
            decimal rentAmount = ComputeDailyRent(cfg, preset, tierIndex, world.FloorGrid.Width * world.FloorGrid.Height, auditDay.DayIndex);
            if (rentAmount > 0m)
            {
                PostTransaction(
                    context,
                    TransactionCategory.PropertyRent,
                    Money.Of(-rentAmount, currency),
                    $"Daily property lease ({world.FloorGrid.Width}x{world.FloorGrid.Height}, Tier {tierIndex})",
                    businessDay: auditDay);
            }

            // 2c. Quadratic star-prestige upkeep.
            decimal prestigeUpkeepAmount = decimal.Round(ComputeDailyPrestigeUpkeep(cfg, preset, tierIndex) * upkeepMult, 2, MidpointRounding.AwayFromZero);
            if (prestigeUpkeepAmount > 0m)
            {
                PostTransaction(
                    context,
                    TransactionCategory.PrestigeUpkeep,
                    Money.Of(-prestigeUpkeepAmount, currency),
                    $"Star-tier prestige upkeep (Tier {tierIndex})",
                    businessDay: auditDay);
            }

            // 2d. Daily municipal inspection violation fines.
            decimal dailyFinesAmount = world.Compliance.ComputeDailyFineTotal();
            if (dailyFinesAmount > 0m)
            {
                PostTransaction(
                    context,
                    TransactionCategory.InspectionFine,
                    Money.Of(-dailyFinesAmount, currency),
                    $"Compliance violation fines ({world.Compliance.UnresolvedViolationCount} active)",
                    businessDay: auditDay);
            }

            // 2e. Immediate overdraft daily interest (1%/day when cash < 0).
            decimal overdraftInterestAmount = ComputeDailyOverdraftInterest(cfg, world.Ledger.CurrentBalance.Amount);
            if (overdraftInterestAmount > 0m)
            {
                PostTransaction(
                    context,
                    TransactionCategory.OverdraftInterest,
                    Money.Of(-overdraftInterestAmount, currency),
                    $"Overdraft interest ({cfg.Challenge.OverdraftDailyInterestRate * 100m:0.##}%/day)",
                    businessDay: auditDay);
            }

            // 3. Daily marketing spend (FR-041).
            if (world.Marketing.ActiveTier != MarketingTier.None)
            {
                decimal mktCost = cfg.GetMarketingTierConfig(world.Marketing.ActiveTier).DailyCost;
                if (mktCost > 0m)
                {
                    PostTransaction(
                        context,
                        TransactionCategory.MarketingSpend,
                        Money.Of(-mktCost, currency),
                        $"Marketing ({world.Marketing.ActiveTier})",
                        businessDay: auditDay);
                }
            }

            // 4. Room counts for Occupancy %, ADR, RevPAR (FR-051).
            int houseCount = 0;
            int outOfOrderCount = 0;
            for (int i = 0; i < world.SortedUnits.Count; i++)
            {
                Unit u = world.SortedUnits[i];
                if (!u.PlacedRoomId.HasValue || !u.IsConnected || u.Maintenance == MaintenanceState.OutOfInventory)
                {
                    continue;
                }

                houseCount++;
                if (u.Maintenance == MaintenanceState.OutOfOrder)
                {
                    outOfOrderCount++;
                }
            }

            // 5. Aggregate ledger entries for auditDay (scanning tail backwards for O(daily tx)).
            Money roomRevenue = Money.Zero(currency);
            Money ancillaryRevenue = Money.Zero(currency);
            Money cashOpEx = Money.Zero(currency);
            Money capExNet = Money.Zero(currency);
            Money debtService = Money.Zero(currency);
            Money netCashFlow = Money.Zero(currency);

            var txs = world.Ledger.Transactions;
            for (int i = txs.Count - 1; i >= 0; i--)
            {
                FinancialTransaction tx = txs[i];
                if (tx.BusinessDay < auditDay)
                {
                    break;
                }

                if (tx.BusinessDay != auditDay)
                {
                    continue;
                }

                netCashFlow += tx.SignedAmount;
                switch (tx.Category)
                {
                    case TransactionCategory.RoomRevenue:
                        roomRevenue += tx.SignedAmount;
                        break;

                    case TransactionCategory.AncillaryRevenue:
                        ancillaryRevenue += tx.SignedAmount;
                        break;

                    case TransactionCategory.Utilities:
                    case TransactionCategory.CleaningSupplies:
                    case TransactionCategory.MaintenanceRepair:
                    case TransactionCategory.EmergencyRepair:
                    case TransactionCategory.MarketingSpend:
                    case TransactionCategory.MarketingPromo:
                    case TransactionCategory.RecruitingFee:
                    case TransactionCategory.ServiceRecovery:
                    case TransactionCategory.ChannelCommission:
                    case TransactionCategory.PropertyRent:
                    case TransactionCategory.PropertyTax:
                    case TransactionCategory.PrestigeUpkeep:
                    case TransactionCategory.InspectionFine:
                    case TransactionCategory.RetentionBonus:
                        cashOpEx -= tx.SignedAmount; // outflows are negative
                        break;

                    // Cash payroll is settled monthly; daily P&L accrues payroll below to avoid double-counting.
                    case TransactionCategory.Payroll:
                        break;

                    case TransactionCategory.ConstructionCapEx:
                    case TransactionCategory.ExpansionCapEx:
                    case TransactionCategory.RenovationCapEx:
                    case TransactionCategory.DemolishRefund:
                        capExNet += tx.SignedAmount;
                        break;

                    case TransactionCategory.LoanInterest:
                    case TransactionCategory.LoanPrincipal:
                    case TransactionCategory.LoanRepayment:
                    case TransactionCategory.OverdraftInterest:
                        debtService -= tx.SignedAmount;
                        break;

                    case TransactionCategory.MissionReward:
                        // Non-operating mentor grant: counted in netCashFlow only so ADR/RevPAR/GOPPAR stay accurate.
                        break;
                }
            }

            // Add daily accrued payroll for P&L OperatingExpenses (GDD §8 & §12.4).
            Money dailyPayrollAccrual = Money.Zero(currency);
            for (int i = 0; i < world.SortedEmployees.Count; i++)
            {
                Employee emp = world.SortedEmployees[i];
                if (emp.State != EmployeeState.Resigned)
                {
                    dailyPayrollAccrual += emp.DailySalaryAccrual;
                }
            }

            Money operatingExpenses = cashOpEx + dailyPayrollAccrual;
            Money endingCash = world.Ledger.CurrentBalance;
            float runwayDays = ComputeCashRunwayDays(world.Ledger, roomRevenue - operatingExpenses, endingCash);

            DailyFinancialSnapshot snapshot = DailyFinancialSnapshot.ComputeAndCreate(
                auditDay,
                houseCount,
                outOfOrderCount,
                soldRooms,
                roomRevenue,
                operatingExpenses,
                capExNet,
                debtService,
                netCashFlow,
                endingCash,
                runwayDays,
                ancillaryRevenue);

            world.Ledger.AddDailySnapshot(snapshot);
            world.Hotel.UpdatePeaks(snapshot.AvailableRooms, world.Reputation.Score, snapshot.RevPar.Amount);
            world.Hotel.ResetDailyTurnedAway();

            // Build rolling Night Report digest from today's KPIs and stay/incident accumulators.
            float avgSat = world.SatisfactionCountToday > 0
                ? world.SatisfactionSumToday / world.SatisfactionCountToday
                : 0f;
            string topPos = PickTopDriver(world.PositiveDriverCountsToday);
            string topNeg = PickTopDriver(world.NegativeDriverCountsToday);
            string tip = BuildNightReportTip(snapshot, world, topNeg);
            decimal totalDayRevenue = snapshot.RoomRevenue.Amount + snapshot.AncillaryRevenue.Amount;
            decimal netProfit = totalDayRevenue - snapshot.OperatingExpenses.Amount;

            decimal dailyTaxAccrual = ComputeDailyPropertyTaxAccrual(
                preset,
                snapshot.OperatingProfit.Amount,
                snapshot.AvailableRooms);

            world.RecordNightReport(new NightReportRecord(
                auditDay.DayNumber,
                snapshot.OccupancyPercent,
                snapshot.Adr.Amount,
                snapshot.RevPar.Amount,
                snapshot.Goppar.Amount,
                totalDayRevenue,
                snapshot.OperatingExpenses.Amount,
                netProfit,
                world.CheckInsToday,
                world.CheckOutsToday,
                avgSat,
                world.CriticVisitsToday,
                world.IncidentsResolvedToday,
                world.IncidentsEscalatedToday,
                topPos,
                topNeg,
                tip,
                dailyRent: rentAmount,
                dailyUtilities: utilitiesAmount,
                dailyPropertyTaxAccrual: dailyTaxAccrual,
                dailyInterest: overdraftInterestAmount,
                dailyInspectionFines: dailyFinesAmount,
                insolvencyWarningActive: world.Hotel.IsInsolvencyWarning,
                insolvencyDaysRemaining: world.Hotel.InsolvencyRecoveryDaysRemaining,
                economicPhase: world.MacroEconomy.Phase));
            world.ResetDailyReportCounters();

            context.Emit(new NightAuditCompletedEvent(
                context.CurrentGameMinute,
                auditDay,
                snapshot.OccupancyPercent,
                snapshot.Adr,
                snapshot.RevPar,
                endingCash));
        }

        private static string PickTopDriver(System.Collections.Generic.Dictionary<string, int> counts)
        {
            string best = string.Empty;
            int bestCount = 0;
            foreach (var kvp in counts)
            {
                if (kvp.Value > bestCount ||
                    (kvp.Value == bestCount && string.Compare(kvp.Key, best, StringComparison.Ordinal) < 0))
                {
                    best = kvp.Key;
                    bestCount = kvp.Value;
                }
            }

            return best;
        }

        private static string BuildNightReportTip(
            DailyFinancialSnapshot snapshot,
            State.SimulationWorld world,
            string topNegative)
        {
            if (world.IncidentsEscalatedToday > 0)
            {
                return "Resolve active guest incidents within 30 minutes — 80% compensation turns anger into loyalty.";
            }

            if (snapshot.OccupancyPercent < 45f && world.OtaSharePercent < 70f)
            {
                return "Occupancy is low — try lowering room rates or shifting more channel mix toward OTA for demand.";
            }

            if (!string.IsNullOrEmpty(topNegative))
            {
                return $"Guests flagged '{topNegative}' most often today — prioritize fixing this driver.";
            }

            if (snapshot.OccupancyPercent > 85f)
            {
                return "Demand is surging — test raising ADR slightly or expanding room capacity.";
            }

            return "Steady day! Consider shifting direct share higher to save on 18% OTA commissions.";
        }

        private static void RunMonthlyCycle(SimulationContext context, int monthIndex)
        {
            var world = context.World;
            var cfg = context.Config;
            string currency = world.Hotel.CurrencyCode;

            // 1. Settle monthly staff payroll (FR-054).
            Money totalPayroll = Money.Zero(currency);
            for (int i = 0; i < world.SortedEmployees.Count; i++)
            {
                Employee emp = world.SortedEmployees[i];
                if (emp.State != EmployeeState.Resigned)
                {
                    totalPayroll += emp.MonthlySalary;
                }
            }

            CountryDefinition payrollCountry = CountryMarketCatalog.GetOrDefault(world.Empire.ActiveCountryCode);
            decimal adjustedPayroll = decimal.Round(totalPayroll.Amount * (decimal)payrollCountry.WageMultiplier, 2, MidpointRounding.AwayFromZero);
            totalPayroll = Money.Of(adjustedPayroll, currency);

            if (totalPayroll.Amount > 0m)
            {
                PostTransaction(
                    context,
                    TransactionCategory.Payroll,
                    -totalPayroll,
                    $"Monthly payroll settlement (Month {monthIndex}, {payrollCountry.CountryCode})");
            }

            // 2. Deduct loan installments (declining-balance interest + principal — FR-053, FR-054).
            Money totalLoanPayment = Money.Zero(currency);
            for (int i = 0; i < world.SortedLoans.Count; i++)
            {
                Loan loan = world.SortedLoans[i];
                if (loan.IsPaidOff)
                {
                    continue;
                }

                DomainResult result = loan.ApplyMonthlyInstallment(out Money principalPaid, out Money interestPaid);
                if (!result.IsSuccess)
                {
                    continue;
                }

                if (interestPaid.Amount > 0m)
                {
                    PostTransaction(
                        context,
                        TransactionCategory.LoanInterest,
                        -interestPaid,
                        $"Loan interest ({loan.Tier}, Month {monthIndex})",
                        loan.Id.Value);
                }

                if (principalPaid.Amount > 0m)
                {
                    PostTransaction(
                        context,
                        TransactionCategory.LoanPrincipal,
                        -principalPaid,
                        $"Loan principal ({loan.Tier}, Month {monthIndex})",
                        loan.Id.Value);
                }

                totalLoanPayment += interestPaid + principalPaid;
            }

            // 3. Evaluate profitable month across up to last PayrollCycleDays daily snapshots (GDD §8, §10).
            var snapshots = world.Ledger.DailySnapshots;
            int cycleDays = cfg.PayrollCycleDays > 0 ? cfg.PayrollCycleDays : 30;
            int startIdx = Math.Max(0, snapshots.Count - cycleDays);
            Money monthOpProfit = Money.Zero(currency);
            for (int i = startIdx; i < snapshots.Count; i++)
            {
                monthOpProfit += snapshots[i].OperatingProfit;
            }

            // 3b. Periodic property & corporate tax settlement (scaled by DifficultyPreset.TaxRate).
            DifficultyPresetConfig preset = cfg.GetDifficultyPreset(world.Hotel.Difficulty);
            int bookableRooms = world.CountBookableUnits();
            decimal profitTax = monthOpProfit.Amount > 0m ? monthOpProfit.Amount * preset.TaxRate : 0m;
            decimal footprintTax = bookableRooms * 25m * preset.TaxRate;
            decimal totalTax = decimal.Round(profitTax + footprintTax, 2, MidpointRounding.AwayFromZero);
            if (totalTax > 0m)
            {
                PostTransaction(
                    context,
                    TransactionCategory.PropertyTax,
                    Money.Of(-totalTax, currency),
                    $"Monthly property & corporate tax ({preset.TaxRate * 100m:0}%, Month {monthIndex})");
            }

            bool wasProfitable = snapshots.Count > 0 && monthOpProfit.Amount > 0m;
            if (wasProfitable)
            {
                world.Hotel.RecordProfitableMonth();
            }

            context.Emit(new MonthlyCycleCompletedEvent(
                context.CurrentGameMinute,
                monthIndex,
                wasProfitable,
                totalPayroll,
                totalLoanPayment));
        }

        public static decimal ComputeDailyUtilities(BalanceConfig cfg, DifficultyPresetConfig preset, int tierIndex, int builtGuestRooms)
        {
            decimal baseUtil = cfg.BaseDailyUtilities + (cfg.UtilitiesPerRoom * builtGuestRooms);
            decimal tierMult = 1m + (cfg.Challenge.StarTierUtilityStep * Math.Max(0, tierIndex - 1));
            return decimal.Round(baseUtil * tierMult * preset.CostOfGoodsMultiplier, 2, MidpointRounding.AwayFromZero);
        }

        public static decimal ComputeDailyRent(BalanceConfig cfg, DifficultyPresetConfig preset, int tierIndex, int gridArea, int dayIndex)
        {
            decimal baseRent = cfg.Challenge.BaseDailyRent + (gridArea * cfg.Challenge.RentPerGridTile);
            decimal tierMult = 1m + (0.25m * Math.Max(0, tierIndex - 1));
            int ageMonths = Math.Max(0, dayIndex / 30);
            decimal ageMult = 1m + (cfg.Challenge.RentAgeEscalationPer30Days * ageMonths);
            return decimal.Round(baseRent * tierMult * ageMult * preset.CostOfGoodsMultiplier, 2, MidpointRounding.AwayFromZero);
        }

        public static decimal ComputeDailyPrestigeUpkeep(BalanceConfig cfg, DifficultyPresetConfig preset, int tierIndex)
        {
            int t = Math.Max(1, tierIndex);
            decimal raw = t * t * cfg.Challenge.StarPrestigeUpkeepBase;
            return decimal.Round(raw * preset.CostOfGoodsMultiplier, 2, MidpointRounding.AwayFromZero);
        }

        public static decimal ComputeDailyOverdraftInterest(BalanceConfig cfg, decimal currentBalance)
        {
            if (currentBalance >= 0m) return 0m;
            return decimal.Round(Math.Abs(currentBalance) * cfg.Challenge.OverdraftDailyInterestRate, 2, MidpointRounding.AwayFromZero);
        }

        public static decimal ComputeDailyPropertyTaxAccrual(DifficultyPresetConfig preset, decimal dailyOperatingProfit, int availableRooms)
        {
            decimal profitPart = dailyOperatingProfit > 0m ? dailyOperatingProfit * preset.TaxRate : 0m;
            decimal footprintPart = (availableRooms * 25m * preset.TaxRate) / 30m;
            return decimal.Round(profitPart + footprintPart, 2, MidpointRounding.AwayFromZero);
        }

        private static float ComputeCashRunwayDays(Ledger ledger, Money todayOpProfit, Money endingCash)
        {
            if (endingCash.Amount <= 0m)
            {
                return 0f;
            }

            var snaps = ledger.DailySnapshots;
            int lookback = Math.Min(6, snaps.Count);
            decimal sumOpProfit = todayOpProfit.Amount;
            for (int i = snaps.Count - lookback; i < snaps.Count; i++)
            {
                sumOpProfit += snaps[i].OperatingProfit.Amount;
            }

            decimal avgDailyProfit = sumOpProfit / (lookback + 1);
            if (avgDailyProfit >= 0m)
            {
                return 999f;
            }

            decimal days = endingCash.Amount / Math.Abs(avgDailyProfit);
            return days > 999m ? 999f : (float)days;
        }
    }
}
