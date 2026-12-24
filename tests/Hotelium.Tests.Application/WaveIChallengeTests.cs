using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Hotelium.Application.Commands;
using Hotelium.Application.Services;
using Hotelium.Domain.Common;
using Hotelium.Domain.Events;
using Hotelium.Domain.Guests;
using Hotelium.Domain.Market;
using Hotelium.Domain.Operations;
using Hotelium.Infrastructure.Persistence;
using Hotelium.Tests.Application.Fixtures;
using Newtonsoft.Json.Linq;
using NUnit.Framework;

namespace Hotelium.Tests.Application
{
    [TestFixture]
    public sealed class WaveIChallengeTests
    {
        [Test]
        public async Task DifficultyPresets_ApplyExactConfiguredKnobs_AcrossAllFourTiers()
        {
            using var harness = new TestHarness(enableAutosave: false);
            var snap = (await harness.Facade.ImportPropertyAsync(new ImportPropertyCommand("DEMO-MUC"))).Value!;
            var cfg = harness.LoadConfig();

            Assert.That(cfg.DifficultyPresets.Count, Is.EqualTo(4));

            var expected = new[]
            {
                (DifficultyPreset.Relaxed, 120000m, 0m, 0.10m, 0.85m, 0.90m, 0.70m, 0.0f, false, 0.60f),
                (DifficultyPreset.Normal, 60000m, 0m, 0.15m, 1.00m, 1.00m, 1.00m, 0.35f, false, 1.00f),
                (DifficultyPreset.Hard, 40000m, 10000m, 0.20m, 1.15m, 1.12m, 1.40m, 0.70f, true, 1.35f),
                (DifficultyPreset.Tycoon, 28000m, 25000m, 0.25m, 1.30m, 1.25m, 1.80m, 1.00f, true, 1.75f)
            };

            decimal normalPayroll = 0m;
            decimal tycoonPayroll = 0m;

            foreach (var spec in expected)
            {
                var p = cfg.GetDifficultyPreset(spec.Item1);
                Assert.That(p.StartingCash, Is.EqualTo(spec.Item2));
                Assert.That(p.StartingDebt, Is.EqualTo(spec.Item3));
                Assert.That(p.TaxRate, Is.EqualTo(spec.Item4));
                Assert.That(p.StaffSalaryMultiplier, Is.EqualTo(spec.Item5));
                Assert.That(p.CostOfGoodsMultiplier, Is.EqualTo(spec.Item6));
                Assert.That(p.LoanInterestRateMultiplier, Is.EqualTo(spec.Item7));
                Assert.That(p.RivalAggression, Is.EqualTo(spec.Item8));
                Assert.That(p.DebuffsEnabled, Is.EqualTo(spec.Item9));
                Assert.That(p.WearAndIncidentMultiplier, Is.EqualTo(spec.Item10));

                var start = harness.Facade.StartNewGameFromSnapshot(
                    snap, seed: 700UL, PropertyStartMode.EmptyGridWithStarterStub, difficulty: spec.Item1);
                Assert.That(start.IsSuccess, Is.True, start.ErrorMessage);
                Assert.That(harness.Facade.GetKpiSummary().Difficulty, Is.EqualTo(spec.Item1));
                Assert.That(harness.Facade.GetKpiSummary().CashBalance, Is.EqualTo(spec.Item2));
                Assert.That(harness.Facade.GetLoansView().TotalRemainingDebt, Is.EqualTo(spec.Item3));

                var hired = harness.Facade.HireEmployee(new HireEmployeeCommand("Staff Probe", EmployeeRole.Housekeeper, skill: 50));
                Assert.That(hired.IsSuccess, Is.True);
                decimal salary = harness.Facade.GetStaffView().TotalMonthlyPayroll;
                if (spec.Item1 == DifficultyPreset.Normal) normalPayroll = salary;
                if (spec.Item1 == DifficultyPreset.Tycoon) tycoonPayroll = salary;
            }

            Assert.That(tycoonPayroll, Is.EqualTo(decimal.Round(normalPayroll * 1.30m, 2, MidpointRounding.AwayFromZero)));
        }

        [Test]
        public async Task InsolvencyLadder_ChargesOverdraftInterest_WarnsDay14_ClearsOnRecovery_AndBankruptsAfterCountdown()
        {
            using var harness = new TestHarness(enableAutosave: false);
            var cfg = harness.LoadConfig();
            cfg.BaseDemandInquiriesPerDay = 0f;
            cfg.BaseDailyUtilities = 0m;
            cfg.UtilitiesPerRoom = 0m;
            cfg.Challenge.BaseDailyRent = 0m;
            cfg.Challenge.RentPerGridTile = 0m;
            cfg.Challenge.StarPrestigeUpkeepBase = 0m;
            cfg.StartingCash = 100m;
            harness.Facade.SetActiveConfig(cfg);

            var snap = (await harness.Facade.ImportPropertyAsync(new ImportPropertyCommand("DEMO-MUC"))).Value!;
            var engine = GameSessionFactory.CreateFromSnapshot(
                snap, cfg, 111UL, PropertyStartMode.EmptyGridWithStarterStub, includeStarterTeam: false, seedOpeningArrivals: false);
            // Burn balance to -200 EUR immediately.
            engine.PostLedgerEntry(TransactionCategory.Utilities, Money.Of(-300m, "EUR"), "Forced overdraft");
            Assert.That(engine.World.Ledger.CurrentBalance.Amount, Is.EqualTo(-200m));

            // Day 1 accrues 1%/day overdraft interest (-2.00 EUR).
            engine.AdvanceDays(1);
            Assert.That(engine.World.Ledger.Transactions.Any(t => t.Category == TransactionCategory.OverdraftInterest && t.SignedAmount.Amount == -2.00m), Is.True);
            Assert.That(engine.World.Hotel.ConsecutiveOverdraftDays, Is.EqualTo(1));
            Assert.That(engine.World.Hotel.IsInsolvencyWarning, Is.False);

            // Advance to Day 14 -> Insolvency Warning triggers with 15-day countdown (no bankruptcy yet).
            var day14Batch = engine.AdvanceDays(13);
            Assert.That(engine.World.Hotel.IsBankrupt, Is.False);
            Assert.That(engine.World.Hotel.IsInsolvencyWarning, Is.True);
            Assert.That(engine.World.Hotel.InsolvencyRecoveryDaysRemaining, Is.EqualTo(15));
            Assert.That(day14Batch.Events.OfType<InsolvencyWarningEvent>().Any(e => e.RequiresAutoPause), Is.True);

            // Cash recovery clears warning & countdown.
            engine.PostLedgerEntry(TransactionCategory.RoomRevenue, Money.Of(500m, "EUR"), "Emergency inflow");
            var clearBatch = engine.AdvanceDays(1);
            Assert.That(engine.World.Hotel.IsInsolvencyWarning, Is.False);
            Assert.That(engine.World.Hotel.InsolvencyRecoveryDaysRemaining, Is.EqualTo(0));
            Assert.That(clearBatch.Events.OfType<InsolvencyClearedEvent>().Count(), Is.EqualTo(1));

            // Drive negative again for 14 + 15 = 29 days -> InsolvencyCountdownExpired bankruptcy.
            engine.PostLedgerEntry(TransactionCategory.Utilities, Money.Of(-(engine.World.Ledger.CurrentBalance.Amount + 100m), "EUR"), "Relapse");
            engine.AdvanceDays(14);
            Assert.That(engine.World.Hotel.IsInsolvencyWarning, Is.True);
            var fatal = engine.AdvanceDays(15);
            Assert.That(engine.World.Hotel.IsBankrupt, Is.True);
            Assert.That(engine.World.Hotel.BankruptcyCause, Is.EqualTo(BankruptcyReason.InsolvencyCountdownExpired));
            Assert.That(fatal.StoppedDueToBankruptcy, Is.True);
        }

        [Test]
        public async Task LoanCovenantSurcharge_Adds10PercentRelativePerRecentLoanWithin90Days()
        {
            using var harness = new TestHarness(enableAutosave: false);
            var cfg = harness.LoadConfig();
            var snap = (await harness.Facade.ImportPropertyAsync(new ImportPropertyCommand("DEMO-MUC"))).Value!;
            var engine = GameSessionFactory.CreateFromSnapshot(
                snap, cfg, 222UL, PropertyStartMode.AutoPlaceImportedRooms, includeStarterTeam: false, seedOpeningArrivals: false);

            // Unlock Growth tier so two loans can be taken cleanly.
            engine.World.Hotel.TryAdvanceTier(ProgressionTier.Tier2Boutique);
            engine.World.Hotel.RecordProfitableMonth();
            engine.World.Reputation.ApplyDirectDelta(15f);

            decimal starterBaseRate = cfg.GetLoanTierConfig(LoanTier.Starter).MonthlyInterestRate;
            decimal growthBaseRate = cfg.GetLoanTierConfig(LoanTier.Growth).MonthlyInterestRate;

            var firstLoan = engine.TakeLoan(LoanTier.Starter).Value!;
            Assert.That(firstLoan.MonthlyInterestRate, Is.EqualTo(starterBaseRate));

            var secondLoan = engine.TakeLoan(LoanTier.Growth).Value!;
            decimal expectedSurchargedRate = decimal.Round(growthBaseRate * 1.10m, 6, MidpointRounding.AwayFromZero);
            Assert.That(secondLoan.MonthlyInterestRate, Is.EqualTo(expectedSurchargedRate),
                "Second loan within 90 days must carry +10% relative covenant surcharge.");
        }

        [Test]
        public async Task RivalCompetition_PriceWarRespectsFloor_MarketShareIsMultiplicative_AndCounterplaysWork()
        {
            using var harness = new TestHarness(enableAutosave: false);
            var snap = (await harness.Facade.ImportPropertyAsync(new ImportPropertyCommand("DEMO-MUC"))).Value!;
            var cfg = harness.LoadConfig();

            Assert.That(harness.Facade.StartNewGameFromSnapshot(snap, seed: 333UL, PropertyStartMode.AutoPlaceImportedRooms, difficulty: DifficultyPreset.Hard).IsSuccess, Is.True);
            var rivals = harness.Facade.GetRivalsView();
            Assert.That(rivals.Count, Is.EqualTo(3));

            var sparInn = rivals.First(r => r.Archetype == RivalArchetype.BudgetUndercutter);
            var engine = GameSessionFactory.CreateFromSnapshot(
                snap, cfg, 333UL, PropertyStartMode.AutoPlaceImportedRooms, difficulty: DifficultyPreset.Hard);
            var rState = engine.World.GetRival(sparInn.Id)!;

            // Price war respects operating cost floor & bounded duration.
            float baselinePlayerShare = MarketShareModel.Compute(110m, 3.0f, 1.0f, engine.World.Rivals, 5).PlayerShare;
            rState.StartRateUndercut(currentDay: 5, discountFraction: 0.65f, durationDays: 6);
            Assert.That(rState.CurrentRate, Is.GreaterThanOrEqualTo(rState.OperatingCostFloor));
            Assert.That(rState.ActiveAction, Is.EqualTo(RivalActionKind.TargetedRateUndercut));
            Assert.That(rState.ActiveActionUntilDay, Is.EqualTo(11));

            float warPlayerShare = MarketShareModel.Compute(110m, 3.0f, 1.0f, engine.World.Rivals, 6).PlayerShare;
            Assert.That(warPlayerShare, Is.LessThan(baselinePlayerShare), "Rival undercut must pull share from player.");
            Assert.That(warPlayerShare, Is.GreaterThanOrEqualTo(0.40f / 4f), "Loyal demand reserve (0.40) must protect baseline share.");
            Assert.That(float.IsNaN(warPlayerShare), Is.False);

            // Counterplay: Counter promo boosts share back (Day 5 is within active [0, 6) promo window).
            decimal cashBeforePromo = engine.World.Ledger.CurrentBalance.Amount;
            Assert.That(engine.LaunchCounterPromo(rState.Id).IsSuccess, Is.True);
            Assert.That(engine.World.Ledger.CurrentBalance.Amount, Is.LessThan(cashBeforePromo));
            float promoShare = MarketShareModel.Compute(110m, 3.0f, 1.0f, engine.World.Rivals, 5).PlayerShare;
            Assert.That(promoShare, Is.GreaterThan(warPlayerShare));

            // Counterplay: MatchRivalRate brings player unlocked rates toward rival rate.
            Assert.That(engine.MatchRivalRate(rState.Id).IsSuccess, Is.True);
            Assert.That(rState.LastMatchedOnDay, Is.EqualTo(engine.Clock.DayIndex));

            // Counterplay: Retention bonus clears poach risk and protects employee.
            var emp = engine.World.SortedEmployees[0];
            emp.FlagPoachRisk(rState.Id, emp.MonthlySalary.Amount * 1.15m, engine.Clock.DayIndex + 4);
            Assert.That(emp.PoachRiskActive, Is.True);
            Assert.That(engine.PayRetentionBonus(emp.Id).IsSuccess, Is.True);
            Assert.That(emp.PoachRiskActive, Is.False);
            Assert.That(emp.RetentionProtectedUntilDay, Is.EqualTo(engine.Clock.DayIndex + 30));

            // Price war expires cleanly after duration.
            rState.ClearExpiredAction(11);
            Assert.That(rState.ActiveAction, Is.EqualTo(RivalActionKind.None));
            Assert.That(rState.CurrentRate, Is.EqualTo(rState.BaseRate));
        }

        [Test]
        public void MacroEconomy_PhaseTransitionsDeterministically_AndMovesLaggedDemandIndex()
        {
            var macroA = new MacroEconomyState(EconomicPhase.Normal, 1.0f);
            var macroB = new MacroEconomyState(EconomicPhase.Normal, 1.0f);

            // Advance 4 weeks so minWeeksInPhase threshold passes, then force transition to Recession (directionRoll = 0.80).
            for (int w = 1; w <= 3; w++)
            {
                Assert.That(macroA.TickWeekly(w, transitionRoll: 0.0, directionRoll: 0.80, minWeeksInPhase: 4, weeklyChance: 0.5f, lagRate: 0.05f), Is.False);
                macroB.TickWeekly(w, transitionRoll: 0.0, directionRoll: 0.80, minWeeksInPhase: 4, weeklyChance: 0.5f, lagRate: 0.05f);
            }

            Assert.That(macroA.TickWeekly(4, transitionRoll: 0.01, directionRoll: 0.80, minWeeksInPhase: 4, weeklyChance: 0.5f, lagRate: 0.05f), Is.True);
            macroB.TickWeekly(4, transitionRoll: 0.01, directionRoll: 0.80, minWeeksInPhase: 4, weeklyChance: 0.5f, lagRate: 0.05f);

            Assert.That(macroA.Phase, Is.EqualTo(EconomicPhase.Recession));
            Assert.That(macroA.LaggedDemandIndex, Is.EqualTo(macroB.LaggedDemandIndex));
            Assert.That(macroA.LaggedDemandIndex, Is.LessThan(1.0f), "Lagged demand index must drift 5%/week toward Recession target (0.70).");
            Assert.That(macroA.PhaseWageMultiplier, Is.LessThan(1.0f));
        }

        [Test]
        public async Task MunicipalInspection_PassAndFail_ChargesDailyFine_AndRemediationClearsViolation()
        {
            using var harness = new TestHarness(enableAutosave: false);
            var snap = (await harness.Facade.ImportPropertyAsync(new ImportPropertyCommand("DEMO-MUC"))).Value!;
            var cfg = harness.LoadConfig();
            cfg.Challenge.FirstInspectionDay = 2;

            // Passing run: clean connected rooms + starter team.
            var passEng = GameSessionFactory.CreateFromSnapshot(
                snap, cfg, 444UL, PropertyStartMode.AutoPlaceImportedRooms, includeStarterTeam: true, seedOpeningArrivals: false);
            passEng.AdvanceDays(4);
            Assert.That(passEng.World.Compliance.LastInspectionScore, Is.GreaterThanOrEqualTo(85));
            Assert.That(passEng.World.Compliance.UnresolvedViolationCount, Is.EqualTo(0));

            // Failing run: dirty worn rooms + no staff -> score < 85 -> violation + daily fine + auto-pause alert!
            var failEng = GameSessionFactory.CreateFromSnapshot(
                snap, cfg, 445UL, PropertyStartMode.AutoPlaceImportedRooms, includeStarterTeam: false, seedOpeningArrivals: false);
            foreach (var u in failEng.World.SortedUnits.Where(u => u.PlacedRoomId.HasValue))
            {
                u.SetCondition(UnitCondition.Dirty);
                u.AddWear(75f);
                u.SetMaintenance(MaintenanceState.OutOfOrder);
            }

            var failBatch = failEng.AdvanceDays(4);
            Assert.That(failEng.World.Compliance.LastInspectionScore, Is.LessThan(85));
            Assert.That(failEng.World.Compliance.UnresolvedViolationCount, Is.EqualTo(1));
            var inspEvent = failBatch.Events.OfType<InspectionCompletedEvent>().First();
            Assert.That(inspEvent.Passed, Is.False);
            Assert.That(inspEvent.RequiresAutoPause, Is.True);

            // Daily violation fine accrued on subsequent night audit.
            failEng.AdvanceDays(1);
            Assert.That(failEng.World.Ledger.Transactions.Any(t => t.Category == TransactionCategory.InspectionFine), Is.True);

            // Remediation clears violation and restores room standards.
            var violation = failEng.World.Compliance.Violations.First(v => !v.IsResolved);
            decimal cashBeforeFix = failEng.World.Ledger.CurrentBalance.Amount;
            Assert.That(failEng.ResolveInspectionViolation(violation.Id).IsSuccess, Is.True);
            Assert.That(violation.IsResolved, Is.True);
            Assert.That(failEng.World.Ledger.CurrentBalance.Amount, Is.LessThan(cashBeforeFix));
        }

        [Test]
        public async Task RenovateRoom_RestoresConditionChargesCapEx_AndBoostsQuality()
        {
            using var harness = new TestHarness(enableAutosave: false);
            var snap = (await harness.Facade.ImportPropertyAsync(new ImportPropertyCommand("DEMO-MUC"))).Value!;
            Assert.That(harness.Facade.StartNewGameFromSnapshot(snap, seed: 555UL, PropertyStartMode.AutoPlaceImportedRooms, seedOpeningArrivals: false).IsSuccess, Is.True);

            var cfg = harness.LoadConfig();
            var engine = GameSessionFactory.CreateFromSnapshot(
                snap, cfg, 555UL, PropertyStartMode.AutoPlaceImportedRooms, includeStarterTeam: false, seedOpeningArrivals: false);
            var room = engine.World.FloorGrid.Rooms.First(r => r.Category == RoomCategory.GuestRoom);
            var unit = engine.World.GetUnit(room.LinkedUnitId!.Value)!;
            unit.AddWear(80f);
            unit.SetMaintenance(MaintenanceState.OutOfOrder);
            Assert.That(unit.ConditionScore, Is.EqualTo(20f).Within(0.01f));

            decimal cashBefore = engine.World.Ledger.CurrentBalance.Amount;
            var res = engine.RenovateRoom(room.Id);
            Assert.That(res.IsSuccess, Is.True, res.ErrorMessage);
            Assert.That(res.Value.Amount, Is.GreaterThan(0m));
            Assert.That(unit.WearLevel, Is.EqualTo(0f));
            Assert.That(unit.ConditionScore, Is.EqualTo(100f));
            Assert.That(unit.Maintenance, Is.EqualTo(MaintenanceState.None));
            Assert.That(unit.RenovatedUntilDay, Is.EqualTo(engine.Clock.DayIndex + cfg.Challenge.RenovationBoostDays));
            Assert.That(engine.World.Hotel.TotalRenovationSpend, Is.EqualTo(res.Value.Amount));
            Assert.That(engine.World.Ledger.CurrentBalance.Amount, Is.EqualTo(cashBefore - res.Value.Amount));
        }

        [Test]
        public async Task SaveLoad_WaveI_RoundTripsMatchingStateHash_AndLegacySaveDefaultsCleanly()
        {
            using var hA = new TestHarness(enableAutosave: false);
            using var hB = new TestHarness(enableAutosave: false);
            var snap = (await hA.Facade.ImportPropertyAsync(new ImportPropertyCommand("DEMO-MUC"))).Value!;

            Assert.That(hA.Facade.StartNewGameFromSnapshot(snap, seed: 8080UL, PropertyStartMode.AutoPlaceImportedRooms, difficulty: DifficultyPreset.Hard).IsSuccess, Is.True);
            Assert.That(hB.Facade.StartNewGameFromSnapshot(snap, seed: 8080UL, PropertyStartMode.AutoPlaceImportedRooms, difficulty: DifficultyPreset.Hard).IsSuccess, Is.True);

            hA.Facade.AdvanceDays(28);
            string expectedHash = hA.Facade.ComputeStateHash();

            hB.Facade.AdvanceDays(12);
            Assert.That((await hB.Facade.SaveGameAsync("wave_i_d12", "Wave I Day 12")).IsSuccess, Is.True);
            Assert.That((await hB.Facade.LoadGameAsync("wave_i_d12")).IsSuccess, Is.True);
            hB.Facade.AdvanceDays(16);

            Assert.That(hB.Facade.ComputeStateHash(), Is.EqualTo(expectedHash));
            Assert.That(hB.Facade.GetKpiSummary().Difficulty, Is.EqualTo(DifficultyPreset.Hard));

            // Strip Wave I fields from saved JSON to prove backward compatibility with pre-Wave-I v1 saves.
            string path = hB.SaveRepository.GetSlotFilePath("wave_i_d12");
            JObject root = JObject.Parse(File.ReadAllText(path));
            JObject payload = (JObject)root["payload"]!;
            payload.Remove("rivals");
            payload.Remove("macroEconomy");
            payload.Remove("compliance");
            JObject hotel = (JObject)payload["hotel"]!;
            hotel.Remove("difficulty");
            hotel.Remove("isInsolvencyWarning");
            hotel.Remove("insolvencyRecoveryDaysRemaining");
            hotel.Remove("crisisRecoveryUntilDay");
            hotel.Remove("totalRenovationSpend");

            JObject canonical = HoteliumJsonSettings.ToCanonicalPayloadObject(payload);
            root["payload"] = canonical;
            root["contentChecksumSha256"] = HoteliumJsonSettings.ComputeCanonicalSha256(canonical);
            File.WriteAllText(path, root.ToString());

            var legacyLoad = await hB.Facade.LoadGameAsync("wave_i_d12");
            Assert.That(legacyLoad.IsSuccess, Is.True, legacyLoad.ErrorMessage);
            Assert.That(hB.Facade.GetKpiSummary().Difficulty, Is.EqualTo(DifficultyPreset.Normal));
            Assert.That(hB.Facade.GetRivalsView().Count, Is.EqualTo(3));
        }

        [Test]
        public async Task TycoonMismanagement_DrivesNegativeCashFlow_AndBankruptcy()
        {
            using var harness = new TestHarness(enableAutosave: false);
            var snap = (await harness.Facade.ImportPropertyAsync(new ImportPropertyCommand("DEMO-MUC"))).Value!;
            Assert.That(harness.Facade.StartNewGameFromSnapshot(snap, seed: 909UL, PropertyStartMode.AutoPlaceImportedRooms, includeStarterTeam: false, seedOpeningArrivals: false, difficulty: DifficultyPreset.Tycoon).IsSuccess, Is.True);

            // Hire 8 expensive staff and price rooms at maximum (driving away bookings while carrying high wages & debt).
            foreach (var rt in harness.Facade.GetRoomTypesView())
            {
                harness.Facade.SetRoomTypeRate(rt.Id, rt.MaxAllowedRate);
            }
            for (int i = 0; i < 8; i++)
            {
                harness.Facade.HireEmployee(new HireEmployeeCommand($"Expensive {i}", EmployeeRole.Receptionist, skill: 95));
            }

            var tickRes = harness.Facade.AdvanceDays(65);
            Assert.That(tickRes.StoppedDueToBankruptcy, Is.True, $"Severe mismanagement on Tycoon must drive bankruptcy (final cash={harness.Facade.GetKpiSummary().CashBalance}, staff={harness.Facade.GetStaffView().Employees.Count}, days={harness.Facade.GetKpiSummary().DayNumber}).");
            Assert.That(harness.Facade.GetBankruptcySummary(), Is.Not.Null);
        }
    }
}
