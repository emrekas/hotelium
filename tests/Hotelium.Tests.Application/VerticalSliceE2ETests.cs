using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Hotelium.Application.Abstractions;
using Hotelium.Application.Commands;
using Hotelium.Application.Common;
using Hotelium.Application.Events;
using Hotelium.Application.Queries;
using Hotelium.Application.Services;
using Hotelium.Domain.Building;
using Hotelium.Domain.Common;
using Hotelium.Domain.Events;
using Hotelium.Simulation.Clock;
using Hotelium.Simulation.Navigation;
using Hotelium.Tests.Application.Fixtures;
using NUnit.Framework;

namespace Hotelium.Tests.Application
{
    [TestFixture]
    public sealed class VerticalSliceE2ETests
    {
        [Test]
        public async Task FullVerticalSlice_ImportCacheOffline_Play30Days_VerifyKpisPayrollAndLoans()
        {
            using var harness = new TestHarness(enableAutosave: false);
            var facade = harness.Facade;

            // 1. Test connection, browse, and import DEMO-MUC into offline cache.
            var connRes = await facade.TestProviderConnectionAsync();
            Assert.That(connRes.IsSuccess, Is.True);
            Assert.That(connRes.Value!.IsConnected, Is.True);

            var browseRes = await facade.BrowsePropertiesAsync();
            Assert.That(browseRes.IsSuccess, Is.True);
            Assert.That(browseRes.Value!.Count, Is.EqualTo(2));

            var importRes = await facade.ImportPropertyAsync(new ImportPropertyCommand("DEMO-MUC"));
            Assert.That(importRes.IsSuccess, Is.True, importRes.ErrorMessage);
            Assert.That(importRes.Value!.CurrencyCode, Is.EqualTo("EUR"));

            // 2. Reopen offline without calling any provider.
            using var offlineFacade = new GameFacade(
                new OfflineGuardDataProvider(),
                harness.SnapshotCache,
                harness.SaveRepository,
                harness.ConfigLoader,
                new InProcessGameEventBus(),
                enableAutosave: false);

            var cachedList = offlineFacade.ListCachedProperties();
            Assert.That(cachedList.Count, Is.EqualTo(1));
            Assert.That(cachedList[0].ExternalPropertyId, Is.EqualTo("DEMO-MUC"));

            var startRes = await offlineFacade.StartNewGameAsync(
                new StartNewGameCommand("LocalDemo", "DEMO-MUC", seed: 12345UL, PropertyStartMode.EmptyGridWithStarterStub));
            Assert.That(startRes.IsSuccess, Is.True, startRes.ErrorMessage);
            Assert.That(offlineFacade.HasActiveGame, Is.True);

            // Starter stub leaves full starting cash (60,000 EUR).
            var initialKpi = offlineFacade.GetKpiSummary();
            Assert.That(initialKpi.CashBalance, Is.EqualTo(60000m));
            Assert.That(initialKpi.HasReception, Is.True);

            // 3. Auto-place imported rooms and verify BFS connectivity on every placed non-corridor room.
            var autoRes = offlineFacade.AutoPlaceImportedRooms(chargeCost: true);
            Assert.That(autoRes.IsSuccess, Is.True, autoRes.ErrorMessage);
            Assert.That(autoRes.Value!.PlacedGuestRoomsCount, Is.EqualTo(7), "DEMO-MUC has 3 SGL + 4 DBL unlocked at Tier 1.");
            Assert.That(autoRes.Value.LockedGuestRoomsSkippedCount, Is.EqualTo(7), "3 FAM + 2 DLX + 2 STE are locked at Tier 1.");

            var gridView = offlineFacade.GetGridView();
            AssertAllRoomsReachableViaBfs(gridView);

            // 4. PlaceRoom & DemolishRoom -> verify exact 50% refund.
            var roomTypes = offlineFacade.GetRoomTypesView();
            var singleRt = roomTypes.First(r => r.Archetype == RoomArchetype.StandardSingle && r.IsUnlocked);
            decimal cashBeforeBuild = offlineFacade.GetKpiSummary().CashBalance;

            // Band C corridor spine + corridor at y=8 + one extra room at (0, 9, 3, 4)
            var spineRes = offlineFacade.PlaceRoom(new PlaceRoomCommand(RoomCategory.Corridor, new RoomRect(10, 4, 1, 4)));
            Assert.That(spineRes.IsSuccess, Is.True, spineRes.ErrorMessage);
            var row2Res = offlineFacade.PlaceRoom(new PlaceRoomCommand(RoomCategory.Corridor, new RoomRect(0, 8, 11, 1)));
            Assert.That(row2Res.IsSuccess, Is.True, row2Res.ErrorMessage);

            decimal cashBeforeExtraRoom = offlineFacade.GetKpiSummary().CashBalance;
            var extraRoomRes = offlineFacade.PlaceRoom(new PlaceRoomCommand(
                RoomCategory.GuestRoom,
                new RoomRect(0, 9, 3, 4),
                new[] { new DoorPlacement(new GridCoord(1, 9), new GridCoord(1, 8)) },
                singleRt.Id));
            Assert.That(extraRoomRes.IsSuccess, Is.True, extraRoomRes.ErrorMessage);

            decimal buildCostPaid = cashBeforeExtraRoom - offlineFacade.GetKpiSummary().CashBalance;
            Assert.That(buildCostPaid, Is.GreaterThan(0m));
            Assert.That(cashBeforeBuild, Is.GreaterThan(cashBeforeExtraRoom));

            var demolishRes = offlineFacade.DemolishRoom(new DemolishRoomCommand(extraRoomRes.Value));
            Assert.That(demolishRes.IsSuccess, Is.True, demolishRes.ErrorMessage);
            decimal expectedRefund = decimal.Round(buildCostPaid * 0.50m, 2, MidpointRounding.AwayFromZero);
            Assert.That(demolishRes.Value!.RefundAmount, Is.EqualTo(expectedRefund));
            Assert.That(offlineFacade.GetKpiSummary().CashBalance, Is.EqualTo(cashBeforeExtraRoom - buildCostPaid + expectedRefund));

            // 5. Hire staff covering morning check-outs (07:00-15:00) and afternoon/evening check-ins (14:00-22:00).
            var recMorning = offlineFacade.HireEmployee(new HireEmployeeCommand("Alice Morning", EmployeeRole.Receptionist, 65, shiftStartMinuteOfDay: 420));
            var recEvening = offlineFacade.HireEmployee(new HireEmployeeCommand("Dan Evening", EmployeeRole.Receptionist, 65, shiftStartMinuteOfDay: 840));
            var hkHire = offlineFacade.HireEmployee(new HireEmployeeCommand("Bob Clean", EmployeeRole.Housekeeper, 60, shiftStartMinuteOfDay: 480));
            var techHire = offlineFacade.HireEmployee(new HireEmployeeCommand("Cara Fix", EmployeeRole.MaintenanceTechnician, 70, shiftStartMinuteOfDay: 480));
            Assert.That(recMorning.IsSuccess && recEvening.IsSuccess && hkHire.IsSuccess && techHire.IsSuccess, Is.True);

            var doubleRt = roomTypes.First(r => r.Archetype == RoomArchetype.StandardDouble && r.IsUnlocked);
            var rateRes = offlineFacade.SetRoomTypeRate(doubleRt.Id, doubleRt.BaseNightlyPrice * 1.10m);
            Assert.That(rateRes.IsSuccess, Is.True);

            var mktRes = offlineFacade.SetMarketingTier(MarketingTier.LocalListings);
            Assert.That(mktRes.IsSuccess, Is.True);

            decimal cashBeforeLoan = offlineFacade.GetKpiSummary().CashBalance;
            var loanRes = offlineFacade.TakeLoan(LoanTier.Starter);
            Assert.That(loanRes.IsSuccess, Is.True, loanRes.ErrorMessage);
            Assert.That(offlineFacade.GetKpiSummary().CashBalance, Is.EqualTo(cashBeforeLoan + 25000m));

            // 6. Track events during 30-day run (+1 day so Day 31 Night Audit captures Day 30 00:05 debt service).
            int nightAudits = 0;
            int monthlyCycles = 0;
            bool sawPayroll = false;
            bool sawLoanInterest = false;
            bool sawLoanPrincipal = false;
            offlineFacade.Events.Subscribe<NightAuditCompletedEvent>(_ => nightAudits++);
            offlineFacade.Events.Subscribe<MonthlyCycleCompletedEvent>(_ => monthlyCycles++);
            offlineFacade.Events.Subscribe<TransactionRecordedEvent>(e =>
            {
                if (e.Category == TransactionCategory.Payroll) sawPayroll = true;
                if (e.Category == TransactionCategory.LoanInterest) sawLoanInterest = true;
                if (e.Category == TransactionCategory.LoanPrincipal) sawLoanPrincipal = true;
            });

            var tickRes = offlineFacade.AdvanceDays(30);
            Assert.That(tickRes.StoppedDueToBankruptcy, Is.False);
            Assert.That(nightAudits, Is.EqualTo(30));
            Assert.That(monthlyCycles, Is.EqualTo(1));
            Assert.That(sawPayroll, Is.True, "Day 30 monthly cycle must settle payroll.");
            Assert.That(sawLoanInterest, Is.True, "Day 30 monthly cycle must charge loan interest.");
            Assert.That(sawLoanPrincipal, Is.True, "Day 30 monthly cycle must deduct loan principal.");

            // Advance 1 more day so Day 31 Night Audit aggregates Day 30 00:05 debt service into daily snapshots.
            offlineFacade.AdvanceDays(1);
            Assert.That(nightAudits, Is.EqualTo(31));

            // Verify read models & ledger integrity.
            var finance = offlineFacade.GetFinanceView(31);
            Assert.That(finance.LedgerIntegrityValid, Is.True);
            Assert.That(finance.DailySnapshots.Count, Is.EqualTo(31));
            Assert.That(finance.TotalRoomRevenue, Is.GreaterThan(0m));
            Assert.That(finance.TotalOperatingExpenses, Is.GreaterThan(0m));
            Assert.That(finance.TotalDebtService, Is.GreaterThan(0m));
            Assert.That(finance.AverageOccupancyPercent, Is.GreaterThan(0f));

            var loans = offlineFacade.GetLoansView();
            Assert.That(loans.ActiveLoanCount, Is.EqualTo(1));
            Assert.That(loans.Loans[0].RemainingMonths, Is.EqualTo(29));
            Assert.That(loans.Loans[0].RemainingPrincipal, Is.LessThan(25000m));

            var market = offlineFacade.GetMarketView();
            Assert.That(market.ActiveMarketingTier, Is.EqualTo(MarketingTier.LocalListings));
            Assert.That(market.SegmentShares.Sum(s => s.GuestCount), Is.GreaterThan(0));

            var staff = offlineFacade.GetStaffView();
            Assert.That(staff.Employees.Count, Is.EqualTo(4));
            Assert.That(offlineFacade.GetAgentsView().Count, Is.EqualTo(4));

            Assert.That(offlineFacade.GetReviewsView().TotalReviews, Is.GreaterThan(0));
            Assert.That(offlineFacade.GetEventLog(50).Count, Is.GreaterThan(0));
            Assert.That(offlineFacade.Journal.Entries.Count, Is.GreaterThanOrEqualTo(10));

            var fullSnap = offlineFacade.GetFullSnapshot();
            Assert.That(fullSnap.Kpi.DayNumber, Is.EqualTo(32));
            Assert.That(fullSnap.GameOver, Is.Null);
        }

        [Test]
        public async Task Determinism_SaveAtDay10_Reload_ReplayToDay30_MatchesHashesExactly()
        {
            using var harness = new TestHarness(enableAutosave: false);
            var importRes = await harness.Facade.ImportPropertyAsync(new ImportPropertyCommand("DEMO-MUC"));
            Assert.That(importRes.IsSuccess, Is.True);

            var startRes = harness.Facade.StartNewGameFromSnapshot(
                importRes.Value!, seed: 777UL, PropertyStartMode.AutoPlaceImportedRooms);
            Assert.That(startRes.IsSuccess, Is.True);

            Assert.That(harness.Facade.HireEmployee(new HireEmployeeCommand("Hanna", EmployeeRole.Housekeeper, 60)).IsSuccess, Is.True);
            Assert.That(harness.Facade.HireEmployee(new HireEmployeeCommand("Leo", EmployeeRole.Receptionist, 60)).IsSuccess, Is.True);
            Assert.That(harness.Facade.SetMarketingTier(MarketingTier.LocalListings).IsSuccess, Is.True);
            Assert.That(harness.Facade.TakeLoan(LoanTier.Starter).IsSuccess, Is.True);

            harness.Facade.AdvanceDays(10);
            var saveRes = await harness.Facade.SaveGameAsync("day10_slot", "Day 10 Checkpoint");
            Assert.That(saveRes.IsSuccess, Is.True, saveRes.ErrorMessage);

            // Continue straight through Day 30.
            harness.Facade.AdvanceDays(20);
            string expectedStateHash = harness.Facade.ComputeStateHash();
            string expectedLedgerHash = harness.Facade.ComputeLedgerHash();

            // Reload Day 10 into a brand new facade and replay 20 days.
            using var reloadFacade = new GameFacade(
                harness.DemoProvider,
                harness.SnapshotCache,
                harness.SaveRepository,
                harness.ConfigLoader,
                new InProcessGameEventBus(),
                enableAutosave: false);

            var loadRes = await reloadFacade.LoadGameAsync("day10_slot");
            Assert.That(loadRes.IsSuccess, Is.True, loadRes.ErrorMessage);
            reloadFacade.AdvanceDays(20);

            Assert.That(reloadFacade.ComputeStateHash(), Is.EqualTo(expectedStateHash), "Full SimulationStateHash must match after save/reload replay (NFR-002).");
            Assert.That(reloadFacade.ComputeLedgerHash(), Is.EqualTo(expectedLedgerHash), "LedgerHash must match identically after save/reload replay (FR-063).");
        }

        [Test]
        public async Task Bankruptcy_FreezesClock_BlocksMutations_AndReportsGameOverSummary()
        {
            using var harness = new TestHarness(enableAutosave: false);
            BalanceConfig cfg = harness.LoadConfig();
            cfg.StartingCash = 1000m;
            cfg.OverdraftLimit = -500m;
            cfg.BaseDailyUtilities = 2000m; // Drops cash below overdraft limit on Day 1 Night Audit.
            harness.Facade.SetActiveConfig(cfg);

            var importRes = await harness.Facade.ImportPropertyAsync(new ImportPropertyCommand("DEMO-MUC"));
            Assert.That(harness.Facade.StartNewGameFromSnapshot(importRes.Value!, seed: 99UL, PropertyStartMode.EmptyGridWithStarterStub).IsSuccess, Is.True);

            BankruptcyTriggeredEvent? bankruptcyEvt = null;
            harness.Facade.Events.Subscribe<BankruptcyTriggeredEvent>(e => bankruptcyEvt = e);

            var tickRes = harness.Facade.AdvanceDays(3);
            Assert.That(tickRes.StoppedDueToBankruptcy, Is.True);
            Assert.That(bankruptcyEvt, Is.Not.Null);
            Assert.That(bankruptcyEvt!.Reason, Is.EqualTo(BankruptcyReason.OverdraftLimitExceeded));

            long frozenMinute = harness.Facade.GetKpiSummary().TotalGameMinutes;
            var frozenAdvance = harness.Facade.AdvanceDays(5);
            Assert.That(frozenAdvance.TicksExecuted, Is.EqualTo(0));
            Assert.That(frozenAdvance.StoppedDueToBankruptcy, Is.True);
            Assert.That(harness.Facade.GetKpiSummary().TotalGameMinutes, Is.EqualTo(frozenMinute));

            // Mutating commands must return GAME_OVER.
            var hireAfter = harness.Facade.HireEmployee(new HireEmployeeCommand("Blocked", EmployeeRole.Housekeeper, 50));
            Assert.That(hireAfter.IsSuccess, Is.False);
            Assert.That(hireAfter.ErrorCode, Is.EqualTo("GAME_OVER"));

            var speedAfter = harness.Facade.SetSpeed(SimulationSpeed.Fast2x);
            Assert.That(speedAfter.IsSuccess, Is.False);
            Assert.That(speedAfter.ErrorCode, Is.EqualTo("GAME_OVER"));

            var summary = harness.Facade.GetBankruptcySummary();
            Assert.That(summary, Is.Not.Null);
            Assert.That(summary!.Reason, Is.EqualTo(BankruptcyReason.OverdraftLimitExceeded));
            Assert.That(summary.FinalCash, Is.LessThan(-500m));
        }

        [Test]
        public async Task ProgressionTierUnlock_AdvancesToTier2_AndUnlocksHigherTierAssets()
        {
            using var harness = new TestHarness(enableAutosave: false);
            BalanceConfig cfg = harness.LoadConfig();
            // Lower Tier 2 threshold slightly for a fast deterministic test while keeping real profitable-month check.
            var tier2 = cfg.ProgressionTiers.First(t => t.Tier == ProgressionTier.Tier2Boutique);
            tier2.MinBookableRooms = 6;
            tier2.MinReputation = 40f;
            tier2.MinProfitableMonths = 1;
            harness.Facade.SetActiveConfig(cfg);

            var importRes = await harness.Facade.ImportPropertyAsync(new ImportPropertyCommand("DEMO-MUC"));
            Assert.That(harness.Facade.StartNewGameFromSnapshot(importRes.Value!, seed: 55UL, PropertyStartMode.AutoPlaceImportedRooms, includeStarterTeam: false, seedOpeningArrivals: false).IsSuccess, Is.True);

            // Hire receptionists (morning + evening), housekeeper, and technician so rooms stay repaired & bookable.
            Assert.That(harness.Facade.HireEmployee(new HireEmployeeCommand("Eva", EmployeeRole.Receptionist, 80, shiftStartMinuteOfDay: 420)).IsSuccess, Is.True);
            Assert.That(harness.Facade.HireEmployee(new HireEmployeeCommand("Noah", EmployeeRole.Receptionist, 80, shiftStartMinuteOfDay: 840)).IsSuccess, Is.True);
            Assert.That(harness.Facade.HireEmployee(new HireEmployeeCommand("Tom", EmployeeRole.Housekeeper, 80, shiftStartMinuteOfDay: 480)).IsSuccess, Is.True);
            Assert.That(harness.Facade.HireEmployee(new HireEmployeeCommand("Cara", EmployeeRole.MaintenanceTechnician, 80, shiftStartMinuteOfDay: 480)).IsSuccess, Is.True);
            Assert.That(harness.Facade.SetMarketingTier(MarketingTier.LocalListings).IsSuccess, Is.True);

            TierUnlockedEvent? tierEvent = null;
            harness.Facade.Events.Subscribe<TierUnlockedEvent>(e => tierEvent = e);

            harness.Facade.AdvanceDays(31);

            var prog = harness.Facade.GetProgressionView();
            Assert.That(prog.CurrentTier, Is.EqualTo(ProgressionTier.Tier2Boutique));
            Assert.That(tierEvent, Is.Not.Null);
            Assert.That(tierEvent!.NewTier, Is.EqualTo(ProgressionTier.Tier2Boutique));

            var roomTypes = harness.Facade.GetRoomTypesView();
            Assert.That(roomTypes.First(rt => rt.Archetype == RoomArchetype.Family).IsUnlocked, Is.True);
            Assert.That(roomTypes.First(rt => rt.Archetype == RoomArchetype.Deluxe).IsUnlocked, Is.True);

            var loans = harness.Facade.GetLoansView();
            Assert.That(loans.Offers.First(o => o.Tier == LoanTier.Growth).IsUnlocked, Is.True);

            var market = harness.Facade.GetMarketView();
            Assert.That(market.MarketingOffers.First(o => o.Tier == MarketingTier.CityAds).IsUnlocked, Is.True);
        }

        [Test]
        public async Task CorruptPrimarySave_ReturnsCorruptedWithoutOverwriting_AndBackupRecovers()
        {
            using var harness = new TestHarness(enableAutosave: false);
            var importRes = await harness.Facade.ImportPropertyAsync(new ImportPropertyCommand("DEMO-BRS"));
            Assert.That(harness.Facade.StartNewGameFromSnapshot(importRes.Value!, seed: 101UL, PropertyStartMode.AutoPlaceImportedRooms).IsSuccess, Is.True);

            harness.Facade.AdvanceDays(2);
            Assert.That((await harness.Facade.SaveGameAsync("slot_recovery", "First")).IsSuccess, Is.True);
            string backupExpectedHash = harness.Facade.ComputeStateHash();

            // Save again so primary rotates the first save into .bak.
            harness.Facade.AdvanceDays(3);
            Assert.That((await harness.Facade.SaveGameAsync("slot_recovery", "Second")).IsSuccess, Is.True);

            // Corrupt the primary file directly.
            string primaryPath = harness.SaveRepository.GetSlotFilePath("slot_recovery");
            File.WriteAllText(primaryPath, "{ CORRUPTED JSON !!!");

            var failLoad = await harness.Facade.LoadGameAsync("slot_recovery", useBackup: false);
            Assert.That(failLoad.IsSuccess, Is.False);
            Assert.That(failLoad.ErrorCode, Is.EqualTo("SAVE_CORRUPTED"));
            Assert.That(harness.Facade.LastLoadFailure, Is.Not.Null);
            Assert.That(harness.Facade.LastLoadFailure!.BackupAvailable, Is.True);
            Assert.That(File.ReadAllText(primaryPath), Is.EqualTo("{ CORRUPTED JSON !!!"), "Corrupt primary must not be overwritten.");

            // Recover from .bak.
            var backupLoad = await harness.Facade.LoadGameAsync("slot_recovery", useBackup: true);
            Assert.That(backupLoad.IsSuccess, Is.True, backupLoad.ErrorMessage);
            Assert.That(harness.Facade.ComputeStateHash(), Is.EqualTo(backupExpectedHash));
            Assert.That(harness.Facade.LastLoadFailure, Is.Null);
        }

        internal static void AssertAllRoomsReachableViaBfs(FloorGridReadModel gridView)
        {
            var grid = FloorGrid.Rehydrate(
                gridView.Width,
                gridView.Height,
                gridView.ExpansionCount,
                new GridCoord(gridView.EntranceX, gridView.EntranceY),
                gridView.TopologyVersion,
                gridView.Rooms.Select(r => PlacedRoom.Rehydrate(
                    r.Id,
                    r.Category,
                    r.RoomTypeId,
                    r.LinkedUnitId,
                    new RoomRect(r.X, r.Y, r.Width, r.Height),
                    r.Doors.Select(d => new DoorPlacement(new GridCoord(d.RoomEdgeX, d.RoomEdgeY), new GridCoord(d.AdjacentX, d.AdjacentY))),
                    Money.Zero("EUR"),
                    r.IsConnectedToEntrance,
                    r.IsConnectedToReception,
                    new GridCoord(r.WorkAnchorX, r.WorkAnchorY))));

            var nav = new GridNavigationService();
            nav.RecomputeConnectivity(grid);

            var entrance = grid.EntranceTile;
            foreach (PlacedRoom room in grid.Rooms)
            {
                if (room.Category == RoomCategory.Corridor)
                {
                    continue;
                }

                Assert.That(room.IsConnectedToEntrance, Is.True, $"Room {room.Category} {room.Bounds} must connect to entrance.");
                Assert.That(room.IsConnectedToReception, Is.True, $"Room {room.Category} {room.Bounds} must connect to reception.");

                bool reachable = nav.TryFindPath(grid, entrance, room.WorkAnchorTile, out IReadOnlyList<GridCoord> path);
                Assert.That(reachable, Is.True, $"BFS path from {entrance} to {room.Category} anchor {room.WorkAnchorTile} must exist.");
                Assert.That(path.Count, Is.GreaterThan(0));
            }
        }
    }
}
