using System;
using System.IO;
using System.Linq;
using Hotelium.Domain.Common;
using Hotelium.Infrastructure.Persistence;
using NUnit.Framework;

namespace Hotelium.Tests.Persistence
{
    [TestFixture]
    public sealed class BalanceConfigTests
    {
        private string _tempDir = string.Empty;

        [SetUp]
        public void SetUp()
        {
            _tempDir = Path.Combine(Path.GetTempPath(), "hotelium-tests-" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(_tempDir);
        }

        [TearDown]
        public void TearDown()
        {
            if (Directory.Exists(_tempDir))
            {
                Directory.Delete(_tempDir, recursive: true);
            }
        }

        [Test]
        public void RepoBalanceJson_LoadsCleanly_AndMatchesDefaultAndGdd12()
        {
            string repoConfigPath = FindRepoBalanceConfigPath();
            var paths = new DefaultStoragePaths(_tempDir, repoConfigPath);
            var loader = new JsonBalanceConfigLoader(paths);

            var result = loader.Load();

            Assert.That(result.IsSuccess, Is.True, result.ErrorMessage);
            Assert.That(result.Config, Is.Not.Null);
            Assert.That(result.Config!.Validate().IsSuccess, Is.True);

            BalanceConfig actual = result.Config;
            BalanceConfig expected = BalanceConfig.CreateDefault();

            Assert.That(actual.Version, Is.EqualTo(expected.Version));
            Assert.That(actual.StartingCash, Is.EqualTo(60000m));
            Assert.That(actual.OverdraftLimit, Is.EqualTo(-5000m));
            Assert.That(actual.OverdraftGraceDays, Is.EqualTo(14));
            Assert.That(actual.StartingReputation, Is.EqualTo(50f));
            Assert.That(actual.DefaultGridWidth, Is.EqualTo(20));
            Assert.That(actual.DefaultGridHeight, Is.EqualTo(16));
            Assert.That(actual.DemolishRefundRatio, Is.EqualTo(0.50m));
            Assert.That(actual.CandidateRefreshFee, Is.EqualTo(100m));
            Assert.That(actual.BaseDailyUtilities, Is.EqualTo(35m));
            Assert.That(actual.UtilitiesPerRoom, Is.EqualTo(4m));
            Assert.That(actual.CleaningSuppliesCost, Is.EqualTo(6m));
            Assert.That(actual.MinorRepairCost, Is.EqualTo(45m));
            Assert.That(actual.OutOfOrderRepairCost, Is.EqualTo(180m));
            Assert.That(actual.EmergencyRepairCost, Is.EqualTo(250m));
            Assert.That(actual.BaseDemandInquiriesPerDay, Is.EqualTo(5.5f));
            Assert.That(actual.BaseCleaningMinutes, Is.EqualTo(45f));
            Assert.That(actual.BaseCheckInMinutes, Is.EqualTo(10f));
            Assert.That(actual.PayrollCycleDays, Is.EqualTo(30));
            Assert.That(actual.MaxConcurrentLoans, Is.EqualTo(2));
            Assert.That(actual.EnableInspectionStep, Is.False);
            Assert.That(actual.CurrencyDisplayMode, Is.EqualTo(CurrencyDisplayMode.OneToOne));
            Assert.That(actual.DefaultStartMode, Is.EqualTo(PropertyStartMode.EmptyGridWithStarterStub));
            Assert.That(actual.DayOfWeekDemandMultipliers, Is.EqualTo(expected.DayOfWeekDemandMultipliers));

            Assert.That(actual.SatisfactionWeights.Cleanliness, Is.EqualTo(expected.SatisfactionWeights.Cleanliness));
            Assert.That(actual.SatisfactionWeights.RoomQuality, Is.EqualTo(expected.SatisfactionWeights.RoomQuality));
            Assert.That(actual.SatisfactionWeights.CheckInService, Is.EqualTo(expected.SatisfactionWeights.CheckInService));
            Assert.That(actual.SatisfactionWeights.ValueForMoney, Is.EqualTo(expected.SatisfactionWeights.ValueForMoney));
            Assert.That(actual.SatisfactionWeights.Facilities, Is.EqualTo(expected.SatisfactionWeights.Facilities));

            Assert.That(actual.RoomCategoryCosts.Select(x => (x.Category, x.MinWidth, x.MinHeight, x.CostPerTile, x.FixtureKitCost, x.UnlockTier)),
                Is.EqualTo(expected.RoomCategoryCosts.Select(x => (x.Category, x.MinWidth, x.MinHeight, x.CostPerTile, x.FixtureKitCost, x.UnlockTier))));

            Assert.That(actual.RoomArchetypes.Select(x => (x.Archetype, x.MinWidth, x.MinHeight, x.CostPerTile, x.FixtureKitCost, x.BaseNightlyPrice, x.MaxOccupancy, x.BaseQuality, x.UnlockTier)),
                Is.EqualTo(expected.RoomArchetypes.Select(x => (x.Archetype, x.MinWidth, x.MinHeight, x.CostPerTile, x.FixtureKitCost, x.BaseNightlyPrice, x.MaxOccupancy, x.BaseQuality, x.UnlockTier))));

            Assert.That(actual.StaffRoles.Select(x => (x.Role, x.BaseMonthlySalary)),
                Is.EqualTo(expected.StaffRoles.Select(x => (x.Role, x.BaseMonthlySalary))));

            Assert.That(actual.GuestSegments.Count, Is.EqualTo(expected.GuestSegments.Count));
            for (int i = 0; i < expected.GuestSegments.Count; i++)
            {
                var a = actual.GuestSegments[i];
                var e = expected.GuestSegments[i];
                Assert.That(a.Segment, Is.EqualTo(e.Segment));
                Assert.That(a.ShareWeight, Is.EqualTo(e.ShareWeight));
                Assert.That(a.MinPartySize, Is.EqualTo(e.MinPartySize));
                Assert.That(a.MaxPartySize, Is.EqualTo(e.MaxPartySize));
                Assert.That(a.MinNights, Is.EqualTo(e.MinNights));
                Assert.That(a.MaxNights, Is.EqualTo(e.MaxNights));
                Assert.That(a.PriceSensitivity, Is.EqualTo(e.PriceSensitivity));
                Assert.That(a.ServiceExpectation, Is.EqualTo(e.ServiceExpectation));
                Assert.That(a.FairPriceMultiplier, Is.EqualTo(e.FairPriceMultiplier));
                Assert.That(a.PreferredArchetypes, Is.EqualTo(e.PreferredArchetypes));
            }

            Assert.That(actual.LoanTiers.Select(x => (x.Tier, x.Principal, x.MonthlyInterestRate, x.TermMonths, x.MinReputation, x.MinProfitableMonths, x.RequiredProgressionTier)),
                Is.EqualTo(expected.LoanTiers.Select(x => (x.Tier, x.Principal, x.MonthlyInterestRate, x.TermMonths, x.MinReputation, x.MinProfitableMonths, x.RequiredProgressionTier))));

            Assert.That(actual.MarketingTiers.Select(x => (x.Tier, x.DailyCost, x.DemandMultiplier, x.MinReputation, x.RequiredProgressionTier)),
                Is.EqualTo(expected.MarketingTiers.Select(x => (x.Tier, x.DailyCost, x.DemandMultiplier, x.MinReputation, x.RequiredProgressionTier))));

            Assert.That(actual.ProgressionTiers.Select(x => (x.Tier, x.MinBookableRooms, x.MinReputation, x.MinProfitableMonths, x.MinCash)),
                Is.EqualTo(expected.ProgressionTiers.Select(x => (x.Tier, x.MinBookableRooms, x.MinReputation, x.MinProfitableMonths, x.MinCash))));

            Assert.That(actual.FurnitureCatalog.Count, Is.EqualTo(16));
            Assert.That(actual.FurnitureCatalog.Select(x => (x.Key, x.DisplayName, x.Category, x.CostEur, x.CheckInSpeedBonusPct, x.CleanSpeedBonusPct, x.RepairSpeedBonusPct, x.ComfortBonus, x.PrestigeBonus, x.RateBonusPct, x.MoraleRecoveryBonusPct, x.FatigueRecoveryBonusPct, x.MaxPerRoom)),
                Is.EqualTo(expected.FurnitureCatalog.Select(x => (x.Key, x.DisplayName, x.Category, x.CostEur, x.CheckInSpeedBonusPct, x.CleanSpeedBonusPct, x.RepairSpeedBonusPct, x.ComfortBonus, x.PrestigeBonus, x.RateBonusPct, x.MoraleRecoveryBonusPct, x.FatigueRecoveryBonusPct, x.MaxPerRoom))));
        }

        [Test]
        public void EditingStartingCashInTempBalanceJson_ChangesLoadedValueWithoutRecompile()
        {
            string repoConfigPath = FindRepoBalanceConfigPath();
            string tempConfigPath = Path.Combine(_tempDir, "balance.json");
            string content = File.ReadAllText(repoConfigPath);
            string modified = content.Replace("\"startingCash\": 60000", "\"startingCash\": 95432.75");
            File.WriteAllText(tempConfigPath, modified);

            var loader = new JsonBalanceConfigLoader(new DefaultStoragePaths(_tempDir));
            var result = loader.Load(tempConfigPath);

            Assert.That(result.IsSuccess, Is.True, result.ErrorMessage);
            Assert.That(result.Config!.StartingCash, Is.EqualTo(95432.75m));
            Assert.That(result.SourcePath, Is.EqualTo(tempConfigPath));
        }

        [Test]
        public void MissingOrInvalidConfigFile_ReturnsClearFailure()
        {
            var loader = new JsonBalanceConfigLoader(new DefaultStoragePaths(_tempDir));

            var missing = loader.Load(Path.Combine(_tempDir, "does-not-exist.json"));
            Assert.That(missing.IsSuccess, Is.False);
            Assert.That(missing.ErrorMessage, Does.Contain("not found"));

            string invalidJsonPath = Path.Combine(_tempDir, "bad.json");
            File.WriteAllText(invalidJsonPath, "{ \"startingCash\": ");
            var badJson = loader.Load(invalidJsonPath);
            Assert.That(badJson.IsSuccess, Is.False);
            Assert.That(badJson.ErrorMessage, Does.Contain("Invalid JSON"));

            string invalidSemanticPath = Path.Combine(_tempDir, "invalid-values.json");
            File.WriteAllText(invalidSemanticPath, "{ \"overdraftLimit\": 100, \"roomArchetypes\": [] }");
            var badSemantic = loader.Load(invalidSemanticPath);
            Assert.That(badSemantic.IsSuccess, Is.False);
            Assert.That(badSemantic.ErrorMessage, Does.Contain("CONFIG_INVALID_OVERDRAFT"));
        }

        [Test]
        public void DefaultStoragePaths_IsolatesCustomRoot_AndDefaultConstructorUsesHoteliumFolder()
        {
            var custom = new DefaultStoragePaths(_tempDir);
            Assert.That(custom.DataRoot, Is.EqualTo(Path.GetFullPath(_tempDir)));
            Assert.That(custom.SavesDirectory, Is.EqualTo(Path.Combine(custom.DataRoot, "Saves")));
            Assert.That(custom.PropertyCacheDirectory, Is.EqualTo(Path.Combine(custom.DataRoot, "Cache", "Properties")));
            Assert.That(custom.LogsDirectory, Is.EqualTo(Path.Combine(custom.DataRoot, "Logs")));
            Assert.That(custom.ConfigFilePath, Is.EqualTo(Path.Combine(custom.DataRoot, "config", "balance.json")));

            custom.EnsureDirectories();
            Assert.That(Directory.Exists(custom.SavesDirectory), Is.True);
            Assert.That(Directory.Exists(custom.PropertyCacheDirectory), Is.True);
            Assert.That(Directory.Exists(custom.LogsDirectory), Is.True);

            var defaultPaths = new DefaultStoragePaths();
            Assert.That(defaultPaths.DataRoot, Does.EndWith("Hotelium"));
        }

        private static string FindRepoBalanceConfigPath()
        {
            var dir = new DirectoryInfo(TestContext.CurrentContext.TestDirectory);
            while (dir != null)
            {
                string candidate = Path.Combine(dir.FullName, "config", "balance.json");
                if (File.Exists(candidate))
                {
                    return candidate;
                }

                dir = dir.Parent;
            }

            Assert.Fail("Could not locate repo config/balance.json.");
            return string.Empty;
        }
    }
}
