using System;
using Hotelium.Domain.Common;
using Hotelium.Domain.Economy;
using Hotelium.Domain.Market;
using Hotelium.Domain.Operations;
using Hotelium.Domain.Properties;
using Hotelium.Domain.Reservations;
using NUnit.Framework;

namespace Hotelium.Tests.Domain
{
    [TestFixture]
    public sealed class LedgerOperationsAndEconomyTests
    {
        [Test]
        public void Ledger_AppendAndRehydrate_MaintainsExactSumInvariant_Inv02()
        {
            var ledger = new Ledger("EUR");
            ledger.Append(0, GameDate.Day1, TransactionCategory.LoanDraw, Money.Of(60000m, "EUR"), "Starting cash");
            ledger.Append(100, GameDate.Day1, TransactionCategory.ConstructionCapEx, Money.Of(-36660m, "EUR"), "Starter build");
            ledger.Append(1440, GameDate.Day1, TransactionCategory.RoomRevenue, Money.Of(442.50m, "EUR"), "Day 1 rooms");
            ledger.Append(1440, GameDate.Day1, TransactionCategory.Utilities, Money.Of(-59m, "EUR"), "Utilities");

            Assert.IsTrue(ledger.VerifyIntegrity());
            Assert.AreEqual(Money.Of(23723.50m, "EUR"), ledger.CurrentBalance);
            Assert.AreEqual(ledger.CurrentBalance, ledger.ComputeTransactionSum());

            // Currency mismatch rejected.
            Assert.Throws<InvalidOperationException>(() =>
                ledger.Append(1440, GameDate.Day1, TransactionCategory.RoomRevenue, Money.Of(10m, "GBP"), "Bad"));

            // Rehydrate strictly recomputes balance.
            Ledger restored = Ledger.Rehydrate("EUR", ledger.Transactions, ledger.DailySnapshots);
            Assert.AreEqual(ledger.CurrentBalance, restored.CurrentBalance);
            Assert.IsTrue(restored.VerifyIntegrity());
        }

        [Test]
        public void DailyFinancialSnapshot_ComputesExactKpis_Fr051()
        {
            DailyFinancialSnapshot snap = DailyFinancialSnapshot.ComputeAndCreate(
                GameDate.Day1,
                houseCount: 6,
                outOfOrderCount: 0,
                soldRooms: 3,
                roomRevenue: Money.Of(300m, "EUR"),
                operatingExpenses: Money.Of(200m, "EUR"),
                capExNet: Money.Zero("EUR"),
                debtService: Money.Zero("EUR"),
                netCashFlow: Money.Of(100m, "EUR"),
                endingCash: Money.Of(60100m, "EUR"),
                cashRunwayDays: 999f);

            Assert.AreEqual(50f, snap.OccupancyPercent, 0.001f);
            Assert.AreEqual(Money.Of(100m, "EUR"), snap.Adr);
            Assert.AreEqual(Money.Of(50m, "EUR"), snap.RevPar);
            Assert.AreEqual(Money.Of(100m, "EUR"), snap.OperatingProfit);
        }

        [Test]
        public void Employee_ClampsStatsAndTriggersLowMoraleWarningDay3ResignDay7_Inv10()
        {
            var emp = new Employee(EmployeeId.New(), "Alex", EmployeeRole.Housekeeper, 150, Money.Of(2100m, "EUR"));
            Assert.AreEqual(100, emp.Skill);
            Assert.AreEqual(1.4f, emp.SkillSpeedMultiplier, 0.001f);

            emp.SetSkill(-5);
            Assert.AreEqual(1, emp.Skill);

            emp.SetMorale(150f);
            Assert.AreEqual(100f, emp.Morale);

            emp.SetFatigue(-10f);
            Assert.AreEqual(0f, emp.Fatigue);

            emp.SetFatigue(120f);
            Assert.AreEqual(100f, emp.Fatigue);

            emp.SetMorale(15f);
            Assert.AreEqual(LowMoraleEvaluationOutcome.None, emp.EvaluateDailyLowMorale()); // day 1
            Assert.AreEqual(LowMoraleEvaluationOutcome.None, emp.EvaluateDailyLowMorale()); // day 2
            Assert.AreEqual(LowMoraleEvaluationOutcome.WarningIssued, emp.EvaluateDailyLowMorale()); // day 3
            Assert.AreEqual(LowMoraleEvaluationOutcome.None, emp.EvaluateDailyLowMorale()); // day 4
            Assert.AreEqual(LowMoraleEvaluationOutcome.None, emp.EvaluateDailyLowMorale()); // day 5
            Assert.AreEqual(LowMoraleEvaluationOutcome.None, emp.EvaluateDailyLowMorale()); // day 6
            Assert.AreEqual(LowMoraleEvaluationOutcome.ShouldResign, emp.EvaluateDailyLowMorale()); // day 7

            // Daily salary accrual exact match to GDD §12.3.
            Assert.AreEqual(Money.Of(70m, "EUR"), emp.DailySalaryAccrual);
        }

        [Test]
        public void Loan_MonthlyInstallmentAndEarlyRepayment_EnforceInv09()
        {
            var loan = new Loan(LoanId.New(), LoanTier.Starter, Money.Of(25000m, "EUR"), 0.01m, 30, GameDate.Day1);
            Assert.IsTrue(loan.ApplyMonthlyInstallment(out Money principal, out Money interest).IsSuccess);
            Assert.AreEqual(Money.Of(833.33m, "EUR"), principal);
            Assert.AreEqual(Money.Of(250.00m, "EUR"), interest);
            Assert.AreEqual(Money.Of(24166.67m, "EUR"), loan.RemainingPrincipal);
            Assert.AreEqual(29, loan.RemainingMonths);

            DomainResult overpay = loan.ApplyEarlyRepayment(Money.Of(30000m, "EUR"));
            Assert.IsFalse(overpay.IsSuccess);
            Assert.AreEqual("REPAY_EXCEEDS_PRINCIPAL", overpay.ErrorCode);

            DomainResult payoff = loan.ApplyEarlyRepayment(loan.RemainingPrincipal);
            Assert.IsTrue(payoff.IsSuccess);
            Assert.IsTrue(loan.IsPaidOff);
        }

        [Test]
        public void MarketingAndReputationAndBalanceConfig_MatchGddDefaults()
        {
            var marketing = new MarketingState();
            Assert.IsFalse(marketing.Activate(MarketingTier.CityAds, isUnlocked: false).IsSuccess);
            Assert.IsTrue(marketing.Activate(MarketingTier.LocalListings, isUnlocked: true).IsSuccess);
            Assert.AreEqual(MarketingTier.LocalListings, marketing.ActiveTier);

            var rep = new ReputationState(50f);
            Assert.AreEqual(3.0f, rep.StarRating, 0.001f);
            float updated = rep.ApplyStayScore(100f, 0.08f);
            Assert.AreEqual(54f, updated, 0.001f);
            Assert.AreEqual(3.16f, rep.StarRating, 0.001f);

            var hotel = new Hotel(
                HotelId.New(),
                new UnitExternalRef("LocalDemo", "DEMO-MUC", "MUC"),
                "Hotel Isarblick Munich",
                "Demo property",
                new AddressInfo("Isarstr. 1", null, "80331", "Munich", "BY", "DE"),
                "Europe/Berlin",
                "EUR",
                GameTime.DefaultCheckIn,
                GameTime.DefaultCheckOut,
                isTestProperty: true,
                importedAtUtc: DateTimeOffset.UnixEpoch);
            Assert.AreEqual(ProgressionTier.Tier1Startup, hotel.CurrentTier);
            Assert.AreEqual(PropertyStartMode.EmptyGridWithStarterStub, hotel.StartMode);
            hotel.UpdateOverdraftDays(-10m);
            Assert.AreEqual(1, hotel.ConsecutiveOverdraftDays);
            hotel.UpdateOverdraftDays(0m);
            Assert.AreEqual(0, hotel.ConsecutiveOverdraftDays);

            BalanceConfig cfg = BalanceConfig.CreateDefault();
            Assert.IsTrue(cfg.Validate().IsSuccess);
            Assert.AreEqual(60000m, cfg.StartingCash);
            Assert.AreEqual(-5000m, cfg.OverdraftLimit);
            Assert.AreEqual(14, cfg.OverdraftGraceDays);
            Assert.AreEqual(7, cfg.GuestSegments.Count);
            Assert.IsFalse(cfg.EnableInspectionStep);
            Assert.AreEqual(CurrencyDisplayMode.OneToOne, cfg.CurrencyDisplayMode);
            Assert.AreEqual(PropertyStartMode.EmptyGridWithStarterStub, cfg.DefaultStartMode);
        }
    }
}
