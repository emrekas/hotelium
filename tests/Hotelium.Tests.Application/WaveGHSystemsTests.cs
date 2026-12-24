using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Hotelium.Application.Commands;
using Hotelium.Application.Queries;
using Hotelium.Application.Services;
using Hotelium.Domain.Building;
using Hotelium.Domain.Common;
using Hotelium.Domain.Events;
using Hotelium.Domain.Guests;
using Hotelium.Domain.Operations;
using Hotelium.Infrastructure.Persistence;
using Hotelium.Simulation;
using Hotelium.Tests.Application.Fixtures;
using Newtonsoft.Json.Linq;
using NUnit.Framework;

namespace Hotelium.Tests.Application
{
    [TestFixture]
    public sealed class WaveGHSystemsTests
    {
        [Test]
        public async Task StaffPolicyDials_ApplyBetweenTasksOnly_AndComputeCornellRatio()
        {
            using var harness = new TestHarness(enableAutosave: false);
            var snap = (await harness.Facade.ImportPropertyAsync(new ImportPropertyCommand("DEMO-MUC"))).Value!;
            Assert.That(harness.Facade.StartNewGameFromSnapshot(snap, seed: 101UL, PropertyStartMode.AutoPlaceImportedRooms, seedOpeningArrivals: false).IsSuccess, Is.True);

            var roster = harness.Facade.GetStaffView();
            Assert.That(roster.StaffPolicy.BreakFatigueThreshold, Is.EqualTo(75f));
            Assert.That(roster.StaffPolicy.PressureLevel, Is.EqualTo(StaffPressureLevel.Normal));
            Assert.That(roster.StaffPolicy.AutoBreakEnabled, Is.True);
            int expectedRecHk = Math.Max(1, (int)Math.Ceiling(harness.Facade.GetKpiSummary().BookableRoomCount / 13.0));
            Assert.That(roster.RecommendedHousekeepers, Is.EqualTo(expectedRecHk));
            Assert.That(roster.ActiveHousekeepers, Is.EqualTo(1));
            Assert.That(roster.RoomsPerHousekeeper, Is.EqualTo((float)harness.Facade.GetKpiSummary().BookableRoomCount).Within(0.01f));

            // Validate clamping to [40..95] and event emission.
            StaffPolicyChangedEvent? lastPolicyEvt = null;
            harness.EventBus.Subscribe<StaffPolicyChangedEvent>(e => lastPolicyEvt = e);
            Assert.That(harness.Facade.SetStaffPolicy(new StaffPolicySettings(20f, StaffPressureLevel.High, true)).IsSuccess, Is.True);
            Assert.That(harness.Facade.GetStaffPolicy().BreakFatigueThreshold, Is.EqualTo(40f));
            Assert.That(lastPolicyEvt, Is.Not.Null);
            Assert.That(lastPolicyEvt!.PressureLevel, Is.EqualTo(StaffPressureLevel.High));

            // Verify policy does NOT interrupt a task mid-flight:
            // Compare Normal vs mid-task switch to High vs starting task under High directly.
            var cfg = harness.LoadConfig();
            var engNormal = GameSessionFactory.CreateFromSnapshot(snap, cfg, 22UL, PropertyStartMode.AutoPlaceImportedRooms, includeStarterTeam: false, seedOpeningArrivals: false);
            var engMidSwitch = GameSessionFactory.CreateFromSnapshot(snap, cfg, 22UL, PropertyStartMode.AutoPlaceImportedRooms, includeStarterTeam: false, seedOpeningArrivals: false);
            var engHigh = GameSessionFactory.CreateFromSnapshot(snap, cfg, 22UL, PropertyStartMode.AutoPlaceImportedRooms, includeStarterTeam: false, seedOpeningArrivals: false);
            engHigh.SetStaffPolicy(new StaffPolicySettings(75f, StaffPressureLevel.High, true));

            int ticksNormal = MeasureCleaningWithOptionalMidSwitch(engNormal, switchToHighMidTask: false);
            int ticksMidSwitch = MeasureCleaningWithOptionalMidSwitch(engMidSwitch, switchToHighMidTask: true);
            int ticksHigh = MeasureCleaningWithOptionalMidSwitch(engHigh, switchToHighMidTask: false);

            Assert.That(ticksMidSwitch, Is.EqualTo(ticksNormal), "Changing pressure level mid-task must not affect the in-progress job.");
            Assert.That(ticksHigh, Is.LessThan(ticksNormal), "High pressure must speed up tasks started after the policy change.");

            // Verify next task after mid-switch picks up High pressure & AutoBreak threshold triggers between tasks.
            var hk = engMidSwitch.World.Employees.First(e => e.Role == EmployeeRole.Housekeeper);
            hk.SetFatigue(50f);
            engMidSwitch.SetStaffPolicy(new StaffPolicySettings(45f, StaffPressureLevel.High, true));
            engMidSwitch.AdvanceTicks(1);
            Assert.That(hk.State, Is.EqualTo(EmployeeState.Resting), "Idle employee above BreakFatigueThreshold must auto-break between tasks.");
        }

        [Test]
        public async Task GroundedReviews_HaveDriversFromStayEvents_AndDeterministicTraitsAssigned()
        {
            using var harness = new TestHarness(enableAutosave: false);
            var snap = (await harness.Facade.ImportPropertyAsync(new ImportPropertyCommand("DEMO-MUC"))).Value!;
            Assert.That(harness.Facade.StartNewGameFromSnapshot(snap, seed: 303UL, PropertyStartMode.AutoPlaceImportedRooms).IsSuccess, Is.True);

            // Install upgrade so room gets UpgradedFurniture positive driver.
            var guestRoom = harness.Facade.GetGridView().Rooms.First(r => r.Category == RoomCategory.GuestRoom);
            Assert.That(harness.Facade.PlaceFurniture(guestRoom.Id, "guest_bed_king").IsSuccess, Is.True);

            harness.Facade.AdvanceDays(12);

            var reservations = harness.Facade.GetReservationsView(200);
            Assert.That(reservations.Reservations.Any(r => r.Traits.Count > 0), Is.True, "Booked guests must receive deterministic GuestTrait tags.");

            var reviews = harness.Facade.GetReviewsView(50);
            Assert.That(reviews.TotalReviews, Is.GreaterThan(0));
            Assert.That(reviews.Reviews.Any(r => r.PositiveDrivers.Count > 0), Is.True, "Reviews must explain positive drivers from stay events.");
            Assert.That(reviews.Reviews.All(r => !string.IsNullOrWhiteSpace(r.BodyRendered)), Is.True);
        }

        [Test]
        public async Task UndercoverCritic_HiddenUntilCheckout_RevealsWith2xRepAnd3xPrestige()
        {
            using var harness = new TestHarness(enableAutosave: false);
            var snap = (await harness.Facade.ImportPropertyAsync(new ImportPropertyCommand("DEMO-MUC"))).Value!;
            var cfg = harness.LoadConfig();

            var engNormal = GameSessionFactory.CreateFromSnapshot(snap, cfg, 44UL, PropertyStartMode.AutoPlaceImportedRooms, includeStarterTeam: false, seedOpeningArrivals: false);
            var engCritic = GameSessionFactory.CreateFromSnapshot(snap, cfg, 44UL, PropertyStartMode.AutoPlaceImportedRooms, includeStarterTeam: false, seedOpeningArrivals: false);

            var unitN = engNormal.World.SortedUnits.First(u => u.IsBookable);
            var unitC = engCritic.World.SortedUnits.First(u => u.IsBookable);

            var gN = new Guest(GuestId.New(), "Normal Guest", GuestSegment.Tourist, 1, 1, Money.Of(125m, "EUR"), 0.5f, 0.5f);
            var gC = new Guest(GuestId.New(), "Hidden Critic", GuestSegment.Tourist, 1, 1, Money.Of(125m, "EUR"), 0.5f, 0.5f);

            var resN = engNormal.CreateReservation(gN, unitN.Id, engNormal.Clock.CurrentDate, engNormal.Clock.CurrentDate.AddDays(1)).Value!;
            var resC = engCritic.CreateReservation(gC, unitC.Id, engCritic.Clock.CurrentDate, engCritic.Clock.CurrentDate.AddDays(1)).Value!;
            resC.SetCritic(true, revealed: false);

            Assert.That(resC.CriticRevealed, Is.False, "Critic status must stay hidden before checkout.");

            float startRep = engNormal.World.Reputation.Score;
            Assert.That(engNormal.CheckInNow(resN.Id, waitMinutes: 1).IsSuccess, Is.True);
            Assert.That(engCritic.CheckInNow(resC.Id, waitMinutes: 1).IsSuccess, Is.True);
            Assert.That(engNormal.CheckOutNow(resN.Id).IsSuccess, Is.True);
            Assert.That(engCritic.CheckOutNow(resC.Id).IsSuccess, Is.True);

            float normalDelta = engNormal.World.Reputation.Score - startRep;
            float criticDelta = engCritic.World.Reputation.Score - startRep;
            Assert.That(criticDelta, Is.EqualTo(normalDelta * 2f).Within(0.01f), "Critic checkout must apply 2x reputation shift.");
            Assert.That(engCritic.World.PrestigePoints, Is.EqualTo(engNormal.World.PrestigePoints * 3), "Critic checkout must award 3x PrestigePoints.");
            Assert.That(resC.CriticRevealed, Is.True);
            Assert.That(engCritic.DrainEvents().OfType<CriticRevealedEvent>().Count(), Is.EqualTo(1));
            Assert.That(engCritic.World.Reputation.Reviews.Last().IsCriticReview, Is.True);

            // Verify facade hides IsRevealedCritic before checkout and exposes after checkout.
            Assert.That(harness.Facade.StartNewGameFromSnapshot(snap, seed: 555UL, PropertyStartMode.AutoPlaceImportedRooms).IsSuccess, Is.True);
            harness.Facade.AdvanceDays(20);
            var allRes = harness.Facade.GetReservationsView(200).Reservations;
            Assert.That(allRes.Where(r => r.Status != ReservationStatus.CheckedOut).All(r => !r.IsRevealedCritic), Is.True);
        }

        [Test]
        public async Task Incidents_Compensate80PctParadox_QuickRepair_AndEscalationPenalty()
        {
            using var harness = new TestHarness(enableAutosave: false);
            var snap = (await harness.Facade.ImportPropertyAsync(new ImportPropertyCommand("DEMO-MUC"))).Value!;
            var cfg = harness.LoadConfig();
            var engine = GameSessionFactory.CreateFromSnapshot(snap, cfg, 77UL, PropertyStartMode.AutoPlaceImportedRooms, includeStarterTeam: false, seedOpeningArrivals: false);

            var units = engine.World.SortedUnits.Where(u => u.IsBookable).Take(3).ToList();
            var resComp = engine.CreateReservation(new Guest(GuestId.New(), "Comp Guest", GuestSegment.Business, 1, 2, Money.Of(100m, "EUR"), 0.5f, 0.5f), units[0].Id, engine.Clock.CurrentDate, engine.Clock.CurrentDate.AddDays(2)).Value!;
            var resEsc = engine.CreateReservation(new Guest(GuestId.New(), "Esc Guest", GuestSegment.Business, 1, 2, Money.Of(100m, "EUR"), 0.5f, 0.5f), units[1].Id, engine.Clock.CurrentDate, engine.Clock.CurrentDate.AddDays(2)).Value!;
            var resQuick = engine.CreateReservation(new Guest(GuestId.New(), "Repair Guest", GuestSegment.Business, 1, 2, Money.Of(100m, "EUR"), 0.5f, 0.5f), units[2].Id, engine.Clock.CurrentDate, engine.Clock.CurrentDate.AddDays(2)).Value!;

            engine.CheckInNow(resComp.Id);
            engine.CheckInNow(resEsc.Id);
            engine.CheckInNow(resQuick.Id);

            // Spawn incidents deterministically.
            var incComp = engine.SpawnIncidentForTest(resComp.Id, IncidentType.PlumbingLeak, severity: 2)!;
            var incEsc = engine.SpawnIncidentForTest(resEsc.Id, IncidentType.PowerFlicker, severity: 2)!;
            var incQuick = engine.SpawnIncidentForTest(resQuick.Id, IncidentType.Lockout, severity: 1)!;

            decimal expectedComp = decimal.Round(resComp.LockedNightlyRate.Amount * 0.80m, 2, MidpointRounding.AwayFromZero);
            Assert.That(incComp.SuggestedCompensation, Is.EqualTo(expectedComp));
            Assert.That(incComp.EscalationDeadlineGameMinute, Is.EqualTo(incComp.CreatedAtGameMinute + 30));

            decimal cashBefore = engine.World.Ledger.CurrentBalance.Amount;
            float repBefore = engine.World.Reputation.Score;
            Assert.That(engine.ResolveIncident(incComp.Id, IncidentResponse.Compensate80Pct).IsSuccess, Is.True);
            Assert.That(engine.World.Ledger.CurrentBalance.Amount, Is.EqualTo(cashBefore - expectedComp));
            Assert.That(engine.World.Reputation.Score, Is.EqualTo(repBefore + 3.0f).Within(0.01f));
            Assert.That(resComp.StayEvents.Any(e => e.Code == StayEventCode.IncidentResolvedWell && e.Delta == 15f), Is.True);

            // QuickRepair spawns urgent priority-120 IncidentResponse task.
            Assert.That(engine.ResolveIncident(incQuick.Id, IncidentResponse.QuickRepair).IsSuccess, Is.True);
            Assert.That(engine.World.Tasks.Any(t => t.Type == OperationalTaskType.IncidentResponse && t.Priority == 120), Is.True);

            // Advance 35 min so ignored incident escalates past 30-minute deadline.
            engine.AdvanceTicks(35);
            Assert.That(incEsc.Status, Is.EqualTo(IncidentStatus.Escalated));
            Assert.That(resEsc.StayEvents.Any(e => e.Code == StayEventCode.IncidentIgnored && e.Delta == -18f), Is.True);
            Assert.That(engine.World.IncidentsEscalatedToday, Is.EqualTo(1));
        }

        [Test]
        public async Task ChannelMix_CalendarWeather_AndGopparAccounting_WorkEndToEnd()
        {
            using var harness = new TestHarness(enableAutosave: false);
            var snap = (await harness.Facade.ImportPropertyAsync(new ImportPropertyCommand("DEMO-MUC"))).Value!;
            Assert.That(harness.Facade.StartNewGameFromSnapshot(snap, seed: 88UL, PropertyStartMode.AutoPlaceImportedRooms).IsSuccess, Is.True);

            // Verify repo config/calendar.json loaded cleanly.
            var cfg = harness.LoadConfig();
            Assert.That(cfg.Calendar.Events.Any(e => e.Name == "Oktoberfest"), Is.True);
            Assert.That(cfg.Calendar.Events.Any(e => e.Name == "Trade Fair"), Is.True);
            Assert.That(cfg.Calendar.Events.Any(e => e.Name == "Holiday Market"), Is.True);
            Assert.That(cfg.Calendar.Events.Any(e => e.Name == "Summer Peak"), Is.True);
            Assert.That(cfg.Calendar.GetActiveEvent(265)?.Name, Is.EqualTo("Oktoberfest"));
            Assert.That(cfg.Calendar.GetSeasonMultiplier(190), Is.GreaterThan(cfg.Calendar.GetSeasonMultiplier(10)));

            // Channel mix 100% OTA -> 18% commission, demand boost 1.20x.
            Assert.That(harness.Facade.SetOtaShare(100f).IsSuccess, Is.True);
            var otaMix = harness.Facade.GetChannelMix();
            Assert.That(otaMix.OtaSharePercent, Is.EqualTo(100f));
            Assert.That(otaMix.DirectSharePercent, Is.EqualTo(0f));
            Assert.That(otaMix.OtaCommissionPct, Is.EqualTo(18f));
            Assert.That(otaMix.DirectCommissionPct, Is.EqualTo(6f));
            Assert.That(otaMix.DemandBoostMultiplier, Is.EqualTo(1.20f).Within(0.001f));

            harness.Facade.AdvanceDays(5);
            var finOta = harness.Facade.GetFinanceView(10);
            Assert.That(finOta.TotalChannelCommissions, Is.GreaterThan(0m), "Bookings must debit channel commissions to Ledger.");
            Assert.That(finOta.DailySnapshots.Count, Is.EqualTo(5));

            var market = harness.Facade.GetMarketView();
            Assert.That(market.UpcomingEvents.Count, Is.GreaterThan(0));
            Assert.That(Enum.IsDefined(typeof(WeatherCondition), market.TodayWeather), Is.True);
            Assert.That(market.DirectSharePct, Is.EqualTo(0f));

            var kpi = harness.Facade.GetKpiSummary();
            Assert.That(kpi.Goppar, Is.EqualTo(finOta.Goppar));
            Assert.That(kpi.PrestigePoints, Is.GreaterThanOrEqualTo(0));
            Assert.That(kpi.DirectSharePct, Is.EqualTo(0f));
        }

        [Test]
        public async Task NightReports_RollingHistory_AndPrestigePoints_Accumulate()
        {
            using var harness = new TestHarness(enableAutosave: false);
            var snap = (await harness.Facade.ImportPropertyAsync(new ImportPropertyCommand("DEMO-MUC"))).Value!;
            Assert.That(harness.Facade.StartNewGameFromSnapshot(snap, seed: 99UL, PropertyStartMode.AutoPlaceImportedRooms).IsSuccess, Is.True);

            harness.Facade.AdvanceDays(16);

            var latest = harness.Facade.GetLatestNightReport();
            Assert.That(latest, Is.Not.Null);
            Assert.That(latest!.DayNumber, Is.EqualTo(16));
            Assert.That(string.IsNullOrWhiteSpace(latest.SuggestedTip), Is.False);

            var last14 = harness.Facade.GetNightReports(14);
            Assert.That(last14.Count, Is.EqualTo(14));
            Assert.That(last14[0].DayNumber, Is.EqualTo(16));
            Assert.That(last14[13].DayNumber, Is.EqualTo(3));

            Assert.That(harness.Facade.GetKpiSummary().PrestigePoints, Is.GreaterThan(0));
        }

        [Test]
        public async Task BuildUndoRedo_ReversesPlaceDemolishAndFurnitureExactly_AndClearsOnLoad()
        {
            using var harness = new TestHarness(enableAutosave: false);
            var snap = (await harness.Facade.ImportPropertyAsync(new ImportPropertyCommand("DEMO-MUC"))).Value!;
            Assert.That(harness.Facade.StartNewGameFromSnapshot(snap, seed: 123UL, PropertyStartMode.EmptyGridWithStarterStub).IsSuccess, Is.True);

            // Build corridor extending south from starter stub (y = 0..2).
            decimal cash0 = harness.Facade.GetKpiSummary().CashBalance;
            int rooms0 = harness.Facade.GetGridView().Rooms.Count;
            var corrRes = harness.Facade.PlaceRoom(new PlaceRoomCommand(RoomCategory.Corridor, new RoomRect(10, 3, 1, 6)));
            Assert.That(corrRes.IsSuccess, Is.True, corrRes.ErrorMessage);
            Assert.That(harness.Facade.CanUndo, Is.True);

            decimal cashAfterCorr = harness.Facade.GetKpiSummary().CashBalance;
            var rt = harness.Facade.GetRoomTypesView().First(x => x.IsUnlocked);
            var roomRes = harness.Facade.PlaceRoom(new PlaceRoomCommand(
                RoomCategory.GuestRoom,
                new RoomRect(11, 4, rt.MinWidth, rt.MinHeight),
                new[] { new DoorPlacement(new GridCoord(11, 4), new GridCoord(10, 4)) },
                rt.Id));
            Assert.That(roomRes.IsSuccess, Is.True, roomRes.ErrorMessage);
            decimal cashAfterRoom = harness.Facade.GetKpiSummary().CashBalance;

            // Install & remove furniture.
            Assert.That(harness.Facade.PlaceFurniture(roomRes.Value, "guest_bed_king").IsSuccess, Is.True);
            decimal cashAfterBed = harness.Facade.GetKpiSummary().CashBalance;
            Assert.That(cashAfterBed, Is.EqualTo(cashAfterRoom - 1800m));

            // Undo furniture install -> exact cash restore!
            Assert.That(harness.Facade.UndoBuildAction().IsSuccess, Is.True);
            Assert.That(harness.Facade.GetKpiSummary().CashBalance, Is.EqualTo(cashAfterRoom));
            Assert.That(harness.Facade.GetRoomDetails(roomRes.Value)!.Room.InstalledFurnitureKeys.Count, Is.EqualTo(0));
            Assert.That(harness.Facade.CanRedo, Is.True);

            // Redo furniture install -> exact cash restore!
            Assert.That(harness.Facade.RedoBuildAction().IsSuccess, Is.True);
            Assert.That(harness.Facade.GetKpiSummary().CashBalance, Is.EqualTo(cashAfterBed));
            Assert.That(harness.Facade.GetRoomDetails(roomRes.Value)!.Room.InstalledFurnitureKeys, Does.Contain("guest_bed_king"));

            // Demolish room -> undo restores room + furniture + exact cash!
            var demRes = harness.Facade.DemolishRoom(new DemolishRoomCommand(roomRes.Value));
            Assert.That(demRes.IsSuccess, Is.True);
            Assert.That(harness.Facade.UndoBuildAction().IsSuccess, Is.True);
            Assert.That(harness.Facade.GetKpiSummary().CashBalance, Is.EqualTo(cashAfterBed));
            Assert.That(harness.Facade.GetRoomDetails(roomRes.Value)!.Room.InstalledFurnitureKeys, Does.Contain("guest_bed_king"));

            // Undo down to initial empty state: demolish undo -> redo? No, unwind all actions cleanly.
            Assert.That(harness.Facade.UndoBuildAction().IsSuccess, Is.True); // undo bed
            Assert.That(harness.Facade.UndoBuildAction().IsSuccess, Is.True); // undo room
            Assert.That(harness.Facade.GetKpiSummary().CashBalance, Is.EqualTo(cashAfterCorr));
            Assert.That(harness.Facade.UndoBuildAction().IsSuccess, Is.True); // undo corridor
            Assert.That(harness.Facade.GetKpiSummary().CashBalance, Is.EqualTo(cash0));
            Assert.That(harness.Facade.GetGridView().Rooms.Count, Is.EqualTo(rooms0));

            // Stack clears cleanly on LoadGameAsync.
            Assert.That(harness.Facade.CanRedo, Is.True);
            Assert.That((await harness.Facade.SaveGameAsync("undo_clear_test", "Undo Clear")).IsSuccess, Is.True);
            Assert.That((await harness.Facade.LoadGameAsync("undo_clear_test")).IsSuccess, Is.True);
            Assert.That(harness.Facade.CanUndo, Is.False);
            Assert.That(harness.Facade.CanRedo, Is.False);
        }

        [Test]
        public async Task RoomTemplates_SaveCloneWithFurniture_AndDelete()
        {
            using var harness = new TestHarness(enableAutosave: false);
            var snap = (await harness.Facade.ImportPropertyAsync(new ImportPropertyCommand("DEMO-MUC"))).Value!;
            Assert.That(harness.Facade.StartNewGameFromSnapshot(snap, seed: 202UL, PropertyStartMode.EmptyGridWithStarterStub).IsSuccess, Is.True);

            Assert.That(harness.Facade.PlaceRoom(new PlaceRoomCommand(RoomCategory.Corridor, new RoomRect(10, 3, 1, 10))).IsSuccess, Is.True);
            var rt = harness.Facade.GetRoomTypesView().First(x => x.IsUnlocked);
            var srcRoom = harness.Facade.PlaceRoom(new PlaceRoomCommand(
                RoomCategory.GuestRoom,
                new RoomRect(11, 4, rt.MinWidth, rt.MinHeight),
                new[] { new DoorPlacement(new GridCoord(11, 4), new GridCoord(10, 4)) },
                rt.Id)).Value;

            Assert.That(harness.Facade.PlaceFurniture(srcRoom, "guest_bed_king").IsSuccess, Is.True);
            Assert.That(harness.Facade.PlaceFurniture(srcRoom, "guest_tv_55").IsSuccess, Is.True);

            var saved = harness.Facade.SaveRoomTemplate(srcRoom, "Deluxe King Spec");
            Assert.That(saved.IsSuccess, Is.True, saved.ErrorMessage);
            Assert.That(saved.Value!.InstalledFurnitureKeys, Is.EquivalentTo(new[] { "guest_bed_king", "guest_tv_55" }));
            Assert.That(harness.Facade.GetRoomTemplates().Count, Is.EqualTo(1));

            // Clone template to west side of corridor with explicit doorSideHint "east".
            var cloneRes = harness.Facade.PlaceRoomTemplate(saved.Value.Id, 10 - rt.MinWidth, 4, rotated: false, doorSideHint: "east");
            Assert.That(cloneRes.IsSuccess, Is.True, cloneRes.ErrorMessage);
            var cloneDetails = harness.Facade.GetRoomDetails(cloneRes.Value)!;
            Assert.That(cloneDetails.Room.InstalledFurnitureKeys, Is.EquivalentTo(new[] { "guest_bed_king", "guest_tv_55" }));
            Assert.That(cloneDetails.Room.IsConnectedToReception, Is.True);
            Assert.That(cloneDetails.Room.Doors.Count, Is.EqualTo(1));
            Assert.That(cloneDetails.Room.Doors[0].AdjacentX, Is.EqualTo(10));

            Assert.That(harness.Facade.DeleteRoomTemplate(saved.Value.Id).IsSuccess, Is.True);
            Assert.That(harness.Facade.GetRoomTemplates().Count, Is.EqualTo(0));
        }

        [Test]
        public async Task SaveLoad_WaveGH_DeterminismMatchesDay10To30_AndOldV1StillLoads()
        {
            using var hA = new TestHarness(enableAutosave: false);
            using var hB = new TestHarness(enableAutosave: false);
            var snap = (await hA.Facade.ImportPropertyAsync(new ImportPropertyCommand("DEMO-MUC"))).Value!;

            Assert.That(hA.Facade.StartNewGameFromSnapshot(snap, seed: 4242UL, PropertyStartMode.AutoPlaceImportedRooms).IsSuccess, Is.True);
            Assert.That(hB.Facade.StartNewGameFromSnapshot(snap, seed: 4242UL, PropertyStartMode.AutoPlaceImportedRooms).IsSuccess, Is.True);

            hA.Facade.SetOtaShare(65f);
            hB.Facade.SetOtaShare(65f);
            hA.Facade.SetStaffPolicy(new StaffPolicySettings(68f, StaffPressureLevel.Low, true));
            hB.Facade.SetStaffPolicy(new StaffPolicySettings(68f, StaffPressureLevel.Low, true));

            hA.Facade.AdvanceDays(30);
            string expectedHash = hA.Facade.ComputeStateHash();

            hB.Facade.AdvanceDays(10);
            Assert.That((await hB.Facade.SaveGameAsync("wave_gh_d10", "Day 10")).IsSuccess, Is.True);
            Assert.That((await hB.Facade.LoadGameAsync("wave_gh_d10")).IsSuccess, Is.True);
            hB.Facade.AdvanceDays(20);
            Assert.That(hB.Facade.ComputeStateHash(), Is.EqualTo(expectedHash), "Save/reload at Day 10 must produce identical Day 30 state hash.");

            // Strip all new Wave G+H fields from saved JSON and confirm legacy v1 compatibility.
            string path = hB.SaveRepository.GetSlotFilePath("wave_gh_d10");
            JObject root = JObject.Parse(File.ReadAllText(path));
            JObject payload = (JObject)root["payload"]!;
            payload.Remove("incidents");
            payload.Remove("nightReports");
            payload.Remove("roomTemplates");
            JObject sim = (JObject)payload["simulation"]!;
            sim.Remove("staffPolicy");
            sim.Remove("otaSharePercent");
            sim.Remove("prestigePoints");
            sim.Remove("nextCriticSpawnDay");
            sim.Remove("nextIncidentSpawnMinute");
            sim.Remove("positiveDriverCountsToday");
            sim.Remove("negativeDriverCountsToday");
            foreach (JObject g in payload["guests"]!) g.Remove("traits");
            foreach (JObject r in payload["reservations"]!)
            {
                r.Remove("channel");
                r.Remove("isCritic");
                r.Remove("criticRevealed");
                r.Remove("stayEvents");
            }
            foreach (JObject rv in payload["reputation"]!["reviews"]!)
            {
                rv.Remove("positiveDrivers");
                rv.Remove("negativeDrivers");
                rv.Remove("isCriticReview");
            }
            foreach (JObject e in payload["employees"]!)
            {
                e.Remove("activeTaskSpeedMultiplier");
                e.Remove("activeTaskFatigueMultiplier");
            }
            foreach (JObject s in payload["ledger"]!["dailySnapshots"]!)
            {
                s.Remove("ancillaryRevenueAmount");
                s.Remove("gopparAmount");
            }

            JObject canonical = HoteliumJsonSettings.ToCanonicalPayloadObject(payload);
            root["payload"] = canonical;
            root["contentChecksumSha256"] = HoteliumJsonSettings.ComputeCanonicalSha256(canonical);
            File.WriteAllText(path, root.ToString());

            var compatLoad = await hB.Facade.LoadGameAsync("wave_gh_d10");
            Assert.That(compatLoad.IsSuccess, Is.True, compatLoad.ErrorMessage);
            Assert.That(hB.Facade.GetStaffPolicy().PressureLevel, Is.EqualTo(StaffPressureLevel.Normal));
            Assert.That(hB.Facade.GetChannelMix().OtaSharePercent, Is.EqualTo(50f));
        }

        private static int MeasureCleaningWithOptionalMidSwitch(SimulationEngine engine, bool switchToHighMidTask)
        {
            var room = engine.World.FloorGrid.Rooms.First(r => r.Category == RoomCategory.GuestRoom);
            var unit = engine.World.GetUnit(room.LinkedUnitId!.Value)!;
            unit.SetCondition(UnitCondition.Dirty);

            var hk = engine.HireEmployee("Policy HK", EmployeeRole.Housekeeper, skill: 50, shiftStartMinuteOfDay: 0, startTile: room.WorkAnchorTile).Value!;
            hk.SetShift(0, 1440);

            var task = new OperationalTask(
                TaskId.New(),
                OperationalTaskType.Cleaning,
                EmployeeRole.Housekeeper,
                priority: 70,
                baseDurationMinutes: engine.Config.BaseCleaningMinutes,
                createdAtGameMinute: engine.TotalGameMinutes,
                targetPlacedRoomId: room.Id,
                targetUnitId: unit.Id);
            engine.World.AddTask(task);

            int ticks = 0;
            while (task.Status != OperationalTaskStatus.Completed && ticks < 200)
            {
                engine.AdvanceTicks(1);
                ticks++;
                if (switchToHighMidTask && ticks == 10)
                {
                    engine.SetStaffPolicy(new StaffPolicySettings(75f, StaffPressureLevel.High, true));
                }
            }

            Assert.That(task.Status, Is.EqualTo(OperationalTaskStatus.Completed));
            return ticks;
        }
    }
}
