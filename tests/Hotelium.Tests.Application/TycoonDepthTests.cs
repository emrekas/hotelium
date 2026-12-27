using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Hotelium.Application.Commands;
using Hotelium.Application.Queries;
using Hotelium.Domain.Building;
using Hotelium.Domain.Common;
using Hotelium.Domain.Events;
using Hotelium.Domain.World;
using Hotelium.Simulation.Clock;
using Hotelium.Tests.Application.Fixtures;
using NUnit.Framework;

namespace Hotelium.Tests.Application
{
    [TestFixture]
    public sealed class TycoonDepthTests
    {
        private static BalanceConfig LoadFundedConfig(TestHarness harness, decimal cash = 500000m)
        {
            BalanceConfig cfg = harness.LoadConfig();
            cfg.StartingCash = cash;
            cfg.GetDifficultyPreset(DifficultyPreset.Normal).StartingCash = cash;
            return cfg;
        }

        [Test]
        public async Task SimulationSpeed_MatchesDayByDayRates_AndAdvanceDaysWorks()
        {
            using var harness = new TestHarness();
            var snap = (await harness.Facade.ImportPropertyAsync(new ImportPropertyCommand("DEMO-MUC"))).Value!;
            Assert.That(harness.Facade.StartNewGameFromSnapshot(snap, seed: 11UL, PropertyStartMode.AutoPlaceImportedRooms).IsSuccess, Is.True);

            // 1x: 6.0 real seconds ~= 1440 ticks (within 1 tick for IEEE-754 1/240s step subtraction; per-frame delta clamped to 0.25s)
            Assert.That(harness.Facade.SetSpeed(SimulationSpeed.Normal1x).IsSuccess, Is.True);
            int t1 = 0;
            for (int i = 0; i < 48; i++) t1 += harness.Facade.Advance(0.125).TicksExecuted;
            Assert.That(t1, Is.InRange(1439, 1441));

            // 2x: 3.0 real seconds ~= 1440 ticks (24 calls of 0.125s)
            Assert.That(harness.Facade.SetSpeed(SimulationSpeed.Fast2x).IsSuccess, Is.True);
            int t2 = 0;
            for (int i = 0; i < 24; i++) t2 += harness.Facade.Advance(0.125).TicksExecuted;
            Assert.That(t2, Is.InRange(1439, 1441));

            // 4x: 1.5 real seconds ~= 1440 ticks (12 calls of 0.125s)
            Assert.That(harness.Facade.SetSpeed(SimulationSpeed.VeryFast4x).IsSuccess, Is.True);
            int t4 = 0;
            for (int i = 0; i < 12; i++) t4 += harness.Facade.Advance(0.125).TicksExecuted;
            Assert.That(t4, Is.InRange(1439, 1441));
            Assert.That(t1 + t2 + t4, Is.EqualTo(4320).Within(1));

            int dayBefore = harness.Facade.GetKpiSummary().DayNumber;
            var dayRes = harness.Facade.AdvanceDays(1);
            Assert.That(dayRes.TicksExecuted, Is.EqualTo(1440));
            Assert.That(harness.Facade.GetKpiSummary().DayNumber, Is.EqualTo(dayBefore + 1));
        }

        [Test]
        public async Task ResearchGating_BlocksAndUnlocksFloorsRestaurantAndExpansion()
        {
            using var harness = new TestHarness();
            BalanceConfig cfg = LoadFundedConfig(harness);
            harness.Facade.SetActiveConfig(cfg);

            var snap = (await harness.Facade.ImportPropertyAsync(new ImportPropertyCommand("DEMO-MUC"))).Value!;
            Assert.That(harness.Facade.StartNewGameFromSnapshot(snap, seed: 22UL, PropertyStartMode.EmptyGridWithStarterStub).IsSuccess, Is.True);

            // Gates closed initially
            var floorFail = harness.Facade.ConstructNewFloor();
            Assert.That(floorFail.IsSuccess, Is.False);
            Assert.That(floorFail.ErrorCode, Is.EqualTo("RESEARCH_REQUIRED"));

            var restFail = harness.Facade.PlaceRoom(new PlaceRoomCommand(
                RoomCategory.Restaurant,
                new RoomRect(0, 0, 3, 3),
                Array.Empty<DoorPlacement>()));
            Assert.That(restFail.IsSuccess, Is.False);
            Assert.That(restFail.ErrorCode, Is.EqualTo("RESEARCH_REQUIRED"));

            var launchFail = harness.Facade.LaunchCountryHotel("FR", "Paris Atelier", HotelConceptType.BoutiqueArt);
            Assert.That(launchFail.IsSuccess, Is.False);
            Assert.That(launchFail.ErrorCode, Is.EqualTo("RESEARCH_REQUIRED"));

            // Research arch_floor_2 (5 days)
            Assert.That(harness.Facade.StartResearch("arch_floor_2").IsSuccess, Is.True);
            var rvActive = harness.Facade.GetResearchView();
            Assert.That(rvActive.ActiveNodeId, Is.EqualTo("arch_floor_2"));
            Assert.That(rvActive.ActiveRequiredDays, Is.EqualTo(5));

            harness.Facade.AdvanceDays(5);

            var rvDone = harness.Facade.GetResearchView();
            Assert.That(rvDone.ActiveNodeId, Is.Null);
            Assert.That(rvDone.Nodes.First(n => n.Id == "arch_floor_2").IsCompleted, Is.True);

            // Floor 2 now succeeds
            Assert.That(harness.Facade.ConstructNewFloor().IsSuccess, Is.True);
            Assert.That(harness.Facade.GetGridView().UnlockedFloors, Is.EqualTo(2));

            // Research amenity_restaurant (4 days)
            Assert.That(harness.Facade.StartResearch("amenity_restaurant").IsSuccess, Is.True);
            harness.Facade.AdvanceDays(4);

            var grid = harness.Facade.GetGridView();
            var spineDoor = new DoorPlacement(new GridCoord(grid.EntranceX - 1, 1), new GridCoord(grid.EntranceX, 1));
            var restOk = harness.Facade.PlaceRoom(new PlaceRoomCommand(
                RoomCategory.Restaurant,
                new RoomRect(grid.EntranceX - 4, 0, 4, 4),
                new[] { spineDoor },
                floorIndex: 0));
            Assert.That(restOk.IsSuccess, Is.True, restOk.ErrorMessage);
        }

        [Test]
        public async Task MultiFloorBuild_ElevatorAutoExtends_AndUpperFloorGuestRoomIsBookable()
        {
            using var harness = new TestHarness();
            BalanceConfig cfg = LoadFundedConfig(harness);
            harness.Facade.SetActiveConfig(cfg);

            var snap = (await harness.Facade.ImportPropertyAsync(new ImportPropertyCommand("DEMO-MUC"))).Value!;
            Assert.That(harness.Facade.StartNewGameFromSnapshot(snap, seed: 33UL, PropertyStartMode.EmptyGridWithStarterStub).IsSuccess, Is.True);

            Assert.That(harness.Facade.StartResearch("arch_floor_2").IsSuccess, Is.True);
            harness.Facade.AdvanceDays(5);

            var grid = harness.Facade.GetGridView();
            int elevX = grid.EntranceX - 2;
            int elevY = 0;

            // Place Elevator on Floor 0 connected to entrance corridor spine (x=EntranceX, y=0..2)
            var elevDoor = new DoorPlacement(new GridCoord(elevX + 1, 1), new GridCoord(grid.EntranceX, 1));
            var elevRes = harness.Facade.PlaceRoom(new PlaceRoomCommand(
                RoomCategory.Elevator,
                new RoomRect(elevX, elevY, 2, 2),
                new[] { elevDoor },
                floorIndex: 0));
            Assert.That(elevRes.IsSuccess, Is.True, elevRes.ErrorMessage);

            // Construct Floor 2 (index 1) -> auto-extends Elevator onto Floor 1
            Assert.That(harness.Facade.ConstructNewFloor().IsSuccess, Is.True);
            var gridAfterFloor = harness.Facade.GetGridView();
            Assert.That(gridAfterFloor.UnlockedFloors, Is.EqualTo(2));
            Assert.That(gridAfterFloor.Rooms.Any(r => r.FloorIndex == 1 && r.Category == RoomCategory.Elevator), Is.True);

            // Place Corridor on Floor 1 adjacent to auto-extended Elevator
            var corrRes = harness.Facade.PlaceRoom(new PlaceRoomCommand(
                RoomCategory.Corridor,
                new RoomRect(elevX + 2, elevY, 5, 1),
                Array.Empty<DoorPlacement>(),
                floorIndex: 1));
            Assert.That(corrRes.IsSuccess, Is.True, corrRes.ErrorMessage);

            // Place GuestRoom on Floor 1 connected to that corridor
            var roomType = harness.Facade.GetRoomTypesView().First(rt => rt.IsUnlocked);
            var guestBounds = new RoomRect(elevX + 2, elevY + 1, roomType.MinWidth, roomType.MinHeight);
            var guestDoor = new DoorPlacement(new GridCoord(elevX + 2, elevY + 1), new GridCoord(elevX + 2, elevY));
            var guestRes = harness.Facade.PlaceRoom(new PlaceRoomCommand(
                RoomCategory.GuestRoom,
                guestBounds,
                new[] { guestDoor },
                roomTypeId: roomType.Id,
                floorIndex: 1));
            Assert.That(guestRes.IsSuccess, Is.True, guestRes.ErrorMessage);

            var placedGuest = harness.Facade.GetGridView().Rooms.First(r => r.Id == guestRes.Value);
            Assert.That(placedGuest.FloorIndex, Is.EqualTo(1));
            Assert.That(placedGuest.IsConnectedToReception, Is.True, "Floor 1 guest room should connect via auto-extended Elevator.");
            Assert.That(placedGuest.IsBookable, Is.True, "Connected Floor 1 guest room should be bookable.");
        }

        [Test]
        public async Task WorldMapEmpire_LaunchDividendAndSwitchBranches_PreservesStateAndLedger()
        {
            using var harness = new TestHarness();
            BalanceConfig cfg = LoadFundedConfig(harness);
            harness.Facade.SetActiveConfig(cfg);

            int switchEvents = 0;
            harness.EventBus.Subscribe<ActiveHotelSwitchedEvent>(_ => switchEvents++);

            var snap = (await harness.Facade.ImportPropertyAsync(new ImportPropertyCommand("DEMO-MUC"))).Value!;
            Assert.That(harness.Facade.StartNewGameFromSnapshot(snap, seed: 44UL, PropertyStartMode.AutoPlaceImportedRooms).IsSuccess, Is.True);

            int munichRoomCount = harness.Facade.GetGridView().Rooms.Count;
            string munichBranchId = harness.Facade.GetWorldMapView().ActiveBranchId;

            // Unlock concept_boutique (5 days) then global_eu_license (7 days)
            Assert.That(harness.Facade.StartResearch("concept_boutique").IsSuccess, Is.True);
            harness.Facade.AdvanceDays(5);
            Assert.That(harness.Facade.StartResearch("global_eu_license").IsSuccess, Is.True);
            harness.Facade.AdvanceDays(7);

            // Launch France branch
            var launchRes = harness.Facade.LaunchCountryHotel("FR", "Paris Atelier", HotelConceptType.BoutiqueArt);
            Assert.That(launchRes.IsSuccess, Is.True, launchRes.ErrorMessage);

            var worldAfterLaunch = harness.Facade.GetWorldMapView();
            Assert.That(worldAfterLaunch.OwnedHotelsCount, Is.EqualTo(2));
            var frBranch = worldAfterLaunch.Branches.First(b => b.CountryCode == "FR");
            Assert.That(frBranch.HotelName, Is.EqualTo("Paris Atelier"));

            // Advance 1 day -> background branch dividend posted to Ledger
            harness.Facade.AdvanceDays(1);
            var fin = harness.Facade.GetFinanceView();
            Assert.That(fin.RecentTransactions.Any(t => t.Description.Contains("Paris Atelier", StringComparison.OrdinalIgnoreCase) || t.Description.Contains("dividend", StringComparison.OrdinalIgnoreCase) || t.Category == TransactionCategory.AncillaryRevenue), Is.True);
            decimal cashBeforeSwitch = harness.Facade.GetKpiSummary().CashBalance;

            // Switch to France branch
            var switchToFr = harness.Facade.SwitchActiveHotel(frBranch.BranchId);
            Assert.That(switchToFr.IsSuccess, Is.True, switchToFr.ErrorMessage);
            Assert.That(switchEvents, Is.EqualTo(1));

            var frKpi = harness.Facade.GetKpiSummary();
            Assert.That(frKpi.ActiveCountryCode, Is.EqualTo("FR"));
            Assert.That(frKpi.HotelName, Is.EqualTo("Paris Atelier"));
            Assert.That(frKpi.CashBalance, Is.EqualTo(cashBeforeSwitch));

            // Verify Paris rivals loaded
            var frRivals = harness.Facade.GetRivalsView();
            Assert.That(frRivals.Count, Is.EqualTo(3));
            var expectedParisRivalNames = CountryMarketCatalog.GetByCode("FR")!.Rivals.Select(r => r.Name).ToArray();
            Assert.That(frRivals.Select(r => r.Name), Is.EquivalentTo(expectedParisRivalNames));

            // Verify FloorGrid switched to starter stub
            Assert.That(harness.Facade.GetGridView().Rooms.Count, Is.LessThan(munichRoomCount));

            // Switch back to Munich HQ -> Munich rooms intact & Ledger continuous
            var switchBack = harness.Facade.SwitchActiveHotel(munichBranchId);
            Assert.That(switchBack.IsSuccess, Is.True, switchBack.ErrorMessage);
            Assert.That(switchEvents, Is.EqualTo(2));

            Assert.That(harness.Facade.GetKpiSummary().ActiveCountryCode, Is.EqualTo("DE"));
            Assert.That(harness.Facade.GetKpiSummary().CashBalance, Is.EqualTo(cashBeforeSwitch));
            Assert.That(harness.Facade.GetGridView().Rooms.Count, Is.EqualTo(munichRoomCount));
        }

        [Test]
        public async Task ExecutiveDecisions_SpawnResolveAndSaveLoadRoundTrip_IsDeterministic()
        {
            using var harness = new TestHarness();
            BalanceConfig cfg = LoadFundedConfig(harness);
            harness.Facade.SetActiveConfig(cfg);

            var snap = (await harness.Facade.ImportPropertyAsync(new ImportPropertyCommand("DEMO-MUC"))).Value!;
            Assert.That(harness.Facade.StartNewGameFromSnapshot(snap, seed: 55UL, PropertyStartMode.AutoPlaceImportedRooms).IsSuccess, Is.True);

            // Advance through Day 2/3 until a decision spawns
            IReadOnlyList<ExecutiveDecisionDto> pending = Array.Empty<ExecutiveDecisionDto>();
            for (int d = 0; d < 5 && pending.Count == 0; d++)
            {
                harness.Facade.AdvanceDays(1);
                pending = harness.Facade.GetExecutiveDecisionsView();
            }

            Assert.That(pending.Count, Is.GreaterThan(0), "Expected an executive decision to spawn by Day 5.");
            ExecutiveDecisionDto decision = pending[0];
            Assert.That(decision.Options.Count, Is.GreaterThanOrEqualTo(2));

            // Start a research node + unlock concept to test save/load of Research & Empire too
            Assert.That(harness.Facade.StartResearch("arch_floor_2").IsSuccess, Is.True);

            // Resolve decision with first affordable option
            var option = decision.Options.First(o => o.CanAfford);
            var resolveRes = harness.Facade.ResolveExecutiveDecision(decision.Id, option.OptionIndex);
            Assert.That(resolveRes.IsSuccess, Is.True, resolveRes.ErrorMessage);
            Assert.That(harness.Facade.GetExecutiveDecisionsView().Any(d => d.Id == decision.Id), Is.False);

            // Save / Load round-trip & deterministic hash check
            Assert.That((await harness.Facade.SaveGameAsync("tycoon-slot", "Tycoon Test")).IsSuccess, Is.True);
            string hashBeforeLoad = harness.Facade.ComputeStateHash();
            var kpiBeforeLoad = harness.Facade.GetKpiSummary();

            Assert.That((await harness.Facade.LoadGameAsync("tycoon-slot")).IsSuccess, Is.True);
            string hashAfterLoad = harness.Facade.ComputeStateHash();
            var kpiAfterLoad = harness.Facade.GetKpiSummary();

            Assert.That(hashAfterLoad, Is.EqualTo(hashBeforeLoad));
            Assert.That(kpiAfterLoad.ActiveResearchName, Is.EqualTo(kpiBeforeLoad.ActiveResearchName));
            Assert.That(kpiAfterLoad.ActiveCountryCode, Is.EqualTo(kpiBeforeLoad.ActiveCountryCode));
            Assert.That(kpiAfterLoad.UnlockedFloors, Is.EqualTo(kpiBeforeLoad.UnlockedFloors));
        }
    }
}
