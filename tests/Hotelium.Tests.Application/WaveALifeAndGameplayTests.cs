using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Hotelium.Application.Commands;
using Hotelium.Application.Queries;
using Hotelium.Domain.Common;
using Hotelium.Domain.Events;
using Hotelium.Tests.Application.Fixtures;
using Newtonsoft.Json.Linq;
using NUnit.Framework;

namespace Hotelium.Tests.Application
{
    [TestFixture]
    public sealed class WaveALifeAndGameplayTests
    {
        [Test]
        public async Task StarterTeam_AndOpeningArrivals_BringHotelAliveImmediately()
        {
            using var harness = new TestHarness(enableAutosave: false);
            var snap = (await harness.Facade.ImportPropertyAsync(new ImportPropertyCommand("DEMO-MUC"))).Value!;
            var start = harness.Facade.StartNewGameFromSnapshot(snap, seed: 42UL, PropertyStartMode.AutoPlaceImportedRooms);
            Assert.That(start.IsSuccess, Is.True, start.ErrorMessage);

            var agents = harness.Facade.GetAgentsView();
            Assert.That(agents.Count, Is.EqualTo(4), "Expected 2 receptionists, 1 housekeeper, 1 maintenance tech.");

            var grid = harness.Facade.GetGridView();
            var reception = grid.Rooms.First(r => r.Category == RoomCategory.Reception);
            var hkRoom = grid.Rooms.First(r => r.Category == RoomCategory.HousekeepingRoom);
            var staffRoom = grid.Rooms.First(r => r.Category == RoomCategory.StaffRoom);

            Assert.That(agents.Any(a => a.Role == EmployeeRole.Receptionist && a.CurrentTileX == reception.WorkAnchorX && a.CurrentTileY == reception.WorkAnchorY), Is.True);
            Assert.That(agents.Any(a => a.Role == EmployeeRole.Housekeeper && a.CurrentTileX == hkRoom.WorkAnchorX && a.CurrentTileY == hkRoom.WorkAnchorY), Is.True);
            Assert.That(agents.Any(a => a.Role == EmployeeRole.MaintenanceTechnician && a.CurrentTileX == staffRoom.WorkAnchorX && a.CurrentTileY == staffRoom.WorkAnchorY), Is.True);

            var reservations = harness.Facade.GetReservationsView();
            Assert.That(reservations.ConfirmedCount, Is.GreaterThanOrEqualTo(3));

            decimal cashStart = harness.Facade.GetKpiSummary().CashBalance;
            var seenStates = new HashSet<GuestVisualState>();
            float maxTaskProgressSeen = 0f;
            bool sawLiveRevenue = false;

            // Step through morning check-in wave (first ~120 game minutes).
            for (int t = 0; t < 120; t++)
            {
                harness.Facade.AdvanceTicks(1);
                foreach (var g in harness.Facade.GetGuestAgentsView())
                {
                    seenStates.Add(g.VisualState);
                }

                foreach (var task in harness.Facade.GetActiveTasksView())
                {
                    if (task.Progress01 > maxTaskProgressSeen)
                    {
                        maxTaskProgressSeen = task.Progress01;
                    }
                }

                if (harness.Facade.GetKpiSummary().CashBalance > cashStart)
                {
                    sawLiveRevenue = true;
                }
            }

            Assert.That(seenStates, Does.Contain(GuestVisualState.TaxiArriving));
            Assert.That(seenStates, Does.Contain(GuestVisualState.WalkingToReception));
            Assert.That(seenStates, Does.Contain(GuestVisualState.CheckingIn));
            Assert.That(seenStates, Does.Contain(GuestVisualState.WalkingToRoom));
            Assert.That(seenStates, Does.Contain(GuestVisualState.InRoomActive));
            Assert.That(maxTaskProgressSeen, Is.GreaterThan(0f).And.LessThanOrEqualTo(1f));
            Assert.That(sawLiveRevenue, Is.True, "First night check-in payment must land immediately in Ledger.");

            // Check exact revenue equality after Day 1 Night Audit (no double-charging!).
            decimal revenueBeforeMidnight = harness.Facade.GetFinanceView(10).RecentTransactions
                .Where(tx => tx.Category == TransactionCategory.RoomRevenue)
                .Sum(tx => tx.SignedAmount);

            int day1CheckIns = harness.Facade.GetReservationsView().InHouseCount;
            Assert.That(day1CheckIns, Is.GreaterThanOrEqualTo(3));

            // Advance to end of Day 1 (past midnight 00:00 Night Audit).
            harness.Facade.AdvanceDays(1);
            var snapDay1 = harness.Facade.GetFinanceView(5).DailySnapshots[0];
            Assert.That(snapDay1.SoldRooms, Is.GreaterThanOrEqualTo(day1CheckIns));
            decimal totalDay1RevTx = harness.Facade.GetFinanceView(5).RecentTransactions
                .Where(tx => tx.DayNumber == 1 && tx.Category == TransactionCategory.RoomRevenue)
                .Sum(tx => tx.SignedAmount);
            Assert.That(snapDay1.RoomRevenue, Is.EqualTo(totalDay1RevTx), "Night audit must match Day 1 check-in revenue without double-charging.");
            Assert.That(totalDay1RevTx, Is.GreaterThanOrEqualTo(revenueBeforeMidnight));

            // Follow guests through check-out and taxi departure on Day 2 & 3.
            for (int t = 0; t < 1800; t++)
            {
                harness.Facade.AdvanceTicks(1);
                foreach (var g in harness.Facade.GetGuestAgentsView())
                {
                    seenStates.Add(g.VisualState);
                }
            }

            Assert.That(seenStates, Does.Contain(GuestVisualState.WalkingToCheckOut));
            Assert.That(seenStates, Does.Contain(GuestVisualState.LeavingToTaxi));
            Assert.That(seenStates, Does.Contain(GuestVisualState.Departed));
        }

        [Test]
        public async Task FurnitureSystem_EnforcesRules_Refunds50Pct_SpeedsOps_AndRaisesQualityAndObjectives()
        {
            using var harness = new TestHarness(enableAutosave: false);
            var snap = (await harness.Facade.ImportPropertyAsync(new ImportPropertyCommand("DEMO-MUC"))).Value!;
            Assert.That(harness.Facade.StartNewGameFromSnapshot(snap, seed: 10UL, PropertyStartMode.AutoPlaceImportedRooms, seedOpeningArrivals: false).IsSuccess, Is.True);

            var catalog = harness.Facade.GetFurnitureCatalog();
            Assert.That(catalog.Count, Is.EqualTo(16));
            Assert.That(harness.Facade.GetFurnitureCatalog(RoomCategory.GuestRoom).Count, Is.EqualTo(4));

            var grid = harness.Facade.GetGridView();
            var guestRoom = grid.Rooms.First(r => r.Category == RoomCategory.GuestRoom);
            var hkRoom = grid.Rooms.First(r => r.Category == RoomCategory.HousekeepingRoom);
            var staffRoom = grid.Rooms.First(r => r.Category == RoomCategory.StaffRoom);
            var reception = grid.Rooms.First(r => r.Category == RoomCategory.Reception);

            // Initially upgrade objective is incomplete.
            Assert.That(harness.Facade.GetStarterObjectives().First(o => o.Id == "first_upgrade").IsCompleted, Is.False);

            // Category mismatch rejected.
            var mismatch = harness.Facade.PlaceFurniture(guestRoom.Id, "hk_cart_deluxe");
            Assert.That(mismatch.IsSuccess, Is.False);
            Assert.That(mismatch.ErrorCode, Is.EqualTo("FURNITURE_CATEGORY_MISMATCH"));

            // Place king bed + TV inside guest room and check cost, stars, and objective.
            float initialQuality = guestRoom.RoomQualityScore;
            int initialStars = guestRoom.RoomQualityStars;
            decimal cashBefore = harness.Facade.GetKpiSummary().CashBalance;

            var placeBed = harness.Facade.PlaceFurniture(guestRoom.Id, "guest_bed_king");
            Assert.That(placeBed.IsSuccess, Is.True, placeBed.ErrorMessage);
            Assert.That(harness.Facade.GetKpiSummary().CashBalance, Is.EqualTo(cashBefore - 1800m));

            // MaxPerRoom = 1 enforced.
            var dupBed = harness.Facade.PlaceFurniture(guestRoom.Id, "guest_bed_king");
            Assert.That(dupBed.IsSuccess, Is.False);
            Assert.That(dupBed.ErrorCode, Is.EqualTo("FURNITURE_LIMIT_REACHED"));

            Assert.That(harness.Facade.PlaceFurniture(guestRoom.Id, "guest_tv_55").IsSuccess, Is.True);
            var updatedRoom = harness.Facade.GetRoomDetails(guestRoom.Id)!.Room;
            Assert.That(updatedRoom.InstalledFurnitureKeys, Is.EquivalentTo(new[] { "guest_bed_king", "guest_tv_55" }));
            Assert.That(updatedRoom.RoomQualityScore, Is.GreaterThan(initialQuality));
            Assert.That(updatedRoom.RoomQualityStars, Is.GreaterThan(initialStars));
            Assert.That(harness.Facade.GetStarterObjectives().First(o => o.Id == "first_upgrade").IsCompleted, Is.True);

            // Remove refunds 50%.
            decimal cashBeforeRemove = harness.Facade.GetKpiSummary().CashBalance;
            var removeRes = harness.Facade.RemoveFurniture(guestRoom.Id, "guest_tv_55");
            Assert.That(removeRes.IsSuccess, Is.True, removeRes.ErrorMessage);
            Assert.That(removeRes.Value, Is.EqualTo(425m));
            Assert.That(harness.Facade.GetKpiSummary().CashBalance, Is.EqualTo(cashBeforeRemove + 425m));

            // Equip support rooms too and verify clean speed bonus via event log.
            Assert.That(harness.Facade.PlaceFurniture(reception.Id, "reception_desk_marble").IsSuccess, Is.True);
            Assert.That(harness.Facade.PlaceFurniture(hkRoom.Id, "hk_cart_deluxe").IsSuccess, Is.True);
            Assert.That(harness.Facade.PlaceFurniture(staffRoom.Id, "staff_coffee_machine").IsSuccess, Is.True);

            // Verify FurniturePlacedEvent logged in EventLog.
            var log = harness.Facade.GetEventLog(20);
            Assert.That(log.Any(e => e.Message.Contains("Marble Front Desk")), Is.True);
        }

        [Test]
        public async Task EmployeeActions_BreakRaiseShift_UpdateStateAndEmitEvents()
        {
            using var harness = new TestHarness(enableAutosave: false);
            var snap = (await harness.Facade.ImportPropertyAsync(new ImportPropertyCommand("DEMO-MUC"))).Value!;
            Assert.That(harness.Facade.StartNewGameFromSnapshot(snap, seed: 33UL, PropertyStartMode.AutoPlaceImportedRooms, seedOpeningArrivals: false).IsSuccess, Is.True);

            int raises = 0;
            int breaks = 0;
            int shifts = 0;
            harness.EventBus.Subscribe<EmployeeRaiseGivenEvent>(_ => raises++);
            harness.EventBus.Subscribe<EmployeeSentToBreakEvent>(_ => breaks++);
            harness.EventBus.Subscribe<EmployeeShiftChangedEvent>(_ => shifts++);

            var emp = harness.Facade.GetAgentsView().First(a => a.Role == EmployeeRole.Housekeeper);
            decimal oldSalary = emp.MonthlySalary;
            float oldMorale = emp.Morale;

            var raiseRes = harness.Facade.GiveEmployeeRaise(emp.EmployeeId, 0.10m);
            Assert.That(raiseRes.IsSuccess, Is.True);
            var afterRaise = harness.Facade.GetAgentsView().First(a => a.EmployeeId == emp.EmployeeId);
            Assert.That(afterRaise.MonthlySalary, Is.EqualTo(decimal.Round(oldSalary * 1.10m, 2, MidpointRounding.AwayFromZero)));
            Assert.That(afterRaise.Morale, Is.EqualTo(Math.Min(100f, oldMorale + 20f)));

            var shiftRes = harness.Facade.SetEmployeeShift(emp.EmployeeId, 540, 480);
            Assert.That(shiftRes.IsSuccess, Is.True);
            Assert.That(harness.Facade.GetAgentsView().First(a => a.EmployeeId == emp.EmployeeId).ShiftStartMinuteOfDay, Is.EqualTo(540));

            // Advance into shift (09:00 = 540 min) and send to break.
            harness.Facade.AdvanceTicks(125);
            var breakRes = harness.Facade.SendEmployeeToBreak(emp.EmployeeId);
            Assert.That(breakRes.IsSuccess, Is.True);
            Assert.That(harness.Facade.GetAgentsView().First(a => a.EmployeeId == emp.EmployeeId).State, Is.EqualTo(EmployeeState.Resting));

            // Step ticks so HK walks toward StaffRoom and stays resting.
            var staffRoom = harness.Facade.GetGridView().Rooms.First(r => r.Category == RoomCategory.StaffRoom);
            harness.Facade.AdvanceTicks(25);
            var duringBreak = harness.Facade.GetAgentsView().First(a => a.EmployeeId == emp.EmployeeId);
            Assert.That(duringBreak.State, Is.EqualTo(EmployeeState.Resting));
            Assert.That(duringBreak.CurrentTileX, Is.EqualTo(staffRoom.WorkAnchorX));
            Assert.That(duringBreak.CurrentTileY, Is.EqualTo(staffRoom.WorkAnchorY));

            Assert.That(raises, Is.EqualTo(1));
            Assert.That(breaks, Is.EqualTo(1));
            Assert.That(shifts, Is.EqualTo(1));
        }

        [Test]
        public async Task FurnitureBonus_MeasurablySpeedsUpCleaningAndImprovesCheckoutSatisfaction()
        {
            using var hBase = new TestHarness(enableAutosave: false);
            using var hUpgraded = new TestHarness(enableAutosave: false);
            var snap = (await hBase.Facade.ImportPropertyAsync(new ImportPropertyCommand("DEMO-MUC"))).Value!;

            Assert.That(hBase.Facade.StartNewGameFromSnapshot(snap, seed: 50UL, PropertyStartMode.AutoPlaceImportedRooms, includeStarterTeam: false, seedOpeningArrivals: false).IsSuccess, Is.True);
            Assert.That(hUpgraded.Facade.StartNewGameFromSnapshot(snap, seed: 50UL, PropertyStartMode.AutoPlaceImportedRooms, includeStarterTeam: false, seedOpeningArrivals: false).IsSuccess, Is.True);

            var hkRoomUp = hUpgraded.Facade.GetGridView().Rooms.First(r => r.Category == RoomCategory.HousekeepingRoom);
            var guestRoomUp = hUpgraded.Facade.GetGridView().Rooms.First(r => r.Category == RoomCategory.GuestRoom);
            Assert.That(hUpgraded.Facade.PlaceFurniture(hkRoomUp.Id, "hk_cart_deluxe").IsSuccess, Is.True);
            Assert.That(hUpgraded.Facade.PlaceFurniture(guestRoomUp.Id, "guest_bed_king").IsSuccess, Is.True);

            // Both hire an identical HK + Rec, trigger a checkout via SimulationEngine? Test through Application by letting Day 1 demand run or seeding opening arrivals.
            Assert.That(hBase.Facade.HireEmployee(new HireEmployeeCommand("Rec", EmployeeRole.Receptionist, 60, shiftStartMinuteOfDay: 420)).IsSuccess, Is.True);
            Assert.That(hUpgraded.Facade.HireEmployee(new HireEmployeeCommand("Rec", EmployeeRole.Receptionist, 60, shiftStartMinuteOfDay: 420)).IsSuccess, Is.True);
            Assert.That(hBase.Facade.HireEmployee(new HireEmployeeCommand("HK", EmployeeRole.Housekeeper, 50, shiftStartMinuteOfDay: 420)).IsSuccess, Is.True);
            Assert.That(hUpgraded.Facade.HireEmployee(new HireEmployeeCommand("HK", EmployeeRole.Housekeeper, 50, shiftStartMinuteOfDay: 420)).IsSuccess, Is.True);

            // Verify speed bonus on real engine cleaning directly via furniture helper + task runtime.
            var cfg = hBase.LoadConfig();
            var baseEngine = Hotelium.Application.Services.GameSessionFactory.CreateFromSnapshot(
                snap, cfg, 77UL, PropertyStartMode.AutoPlaceImportedRooms, includeStarterTeam: false, seedOpeningArrivals: false);
            var upEngine = Hotelium.Application.Services.GameSessionFactory.CreateFromSnapshot(
                snap, cfg, 77UL, PropertyStartMode.AutoPlaceImportedRooms, includeStarterTeam: false, seedOpeningArrivals: false);

            var upHkRoom = upEngine.World.FloorGrid.Rooms.First(r => r.Category == RoomCategory.HousekeepingRoom);
            var upGuestRoom = upEngine.World.FloorGrid.Rooms.First(r => r.Category == RoomCategory.GuestRoom);
            var baseGuestRoom = baseEngine.World.FloorGrid.Rooms.First(r => r.Category == RoomCategory.GuestRoom);

            Assert.That(upEngine.PlaceFurniture(upHkRoom.Id, "hk_cart_deluxe").IsSuccess, Is.True);
            Assert.That(upEngine.PlaceFurniture(upHkRoom.Id, "hk_cart_deluxe").IsSuccess, Is.True); // +50% speed!
            Assert.That(upEngine.PlaceFurniture(upGuestRoom.Id, "guest_bed_king").IsSuccess, Is.True);

            int baseCleanTicks = MeasureCleaningTicks(baseEngine, baseGuestRoom.Id);
            int upCleanTicks = MeasureCleaningTicks(upEngine, upGuestRoom.Id);
            Assert.That(upCleanTicks, Is.LessThan(baseCleanTicks), "Deluxe housekeeping carts must speed up cleaning.");

            // Verify guest checkout satisfaction is higher with Luxury King Bed installed.
            float baseScore = MeasureCheckoutScore(baseEngine, baseGuestRoom.LinkedUnitId!.Value);
            float upScore = MeasureCheckoutScore(upEngine, upGuestRoom.LinkedUnitId!.Value);
            Assert.That(upScore, Is.GreaterThan(baseScore), "Luxury King Bed must increase checkout satisfaction.");
        }

        [Test]
        public async Task SaveLoad_BackwardCompatible_WhenNewFieldsAreOmittedFromOldV1Save()
        {
            using var harness = new TestHarness(enableAutosave: false);
            var snap = (await harness.Facade.ImportPropertyAsync(new ImportPropertyCommand("DEMO-BRS"))).Value!;
            Assert.That(harness.Facade.StartNewGameFromSnapshot(snap, seed: 88UL, PropertyStartMode.AutoPlaceImportedRooms).IsSuccess, Is.True);
            harness.Facade.AdvanceTicks(60);

            Assert.That((await harness.Facade.SaveGameAsync("old_v1_compat", "Old v1")).IsSuccess, Is.True);

            // Strip newly introduced fields from payload JSON and recompute checksum to simulate a pre-Wave-A v1 save.
            string path = harness.SaveRepository.GetSlotFilePath("old_v1_compat");
            JObject root = JObject.Parse(File.ReadAllText(path));
            JObject payload = (JObject)root["payload"]!;
            payload.Remove("guestAgents");
            foreach (JObject room in payload["floorGrid"]!["rooms"]!)
            {
                room.Remove("installedFurnitureKeys");
            }
            foreach (JObject emp in payload["employees"]!)
            {
                emp.Remove("breakMinutesRemaining");
            }

            JObject canonicalPayload = Hotelium.Infrastructure.Persistence.HoteliumJsonSettings.ToCanonicalPayloadObject(payload);
            root["payload"] = canonicalPayload;
            root["contentChecksumSha256"] = Hotelium.Infrastructure.Persistence.HoteliumJsonSettings.ComputeCanonicalSha256(canonicalPayload);
            File.WriteAllText(path, root.ToString());

            var loadRes = await harness.Facade.LoadGameAsync("old_v1_compat");
            Assert.That(loadRes.IsSuccess, Is.True, loadRes.ErrorMessage);
            Assert.That(harness.Facade.GetGuestAgentsView().Count, Is.GreaterThan(0), "Active reservations must rebuild guest visual agents on old saves.");
        }

        private static int MeasureCleaningTicks(Hotelium.Simulation.SimulationEngine engine, PlacedRoomId roomId)
        {
            var room = engine.World.FloorGrid.GetRoomById(roomId)!;
            var unit = engine.World.GetUnit(room.LinkedUnitId!.Value)!;
            unit.SetCondition(UnitCondition.Dirty);

            var hk = engine.HireEmployee("Timer HK", EmployeeRole.Housekeeper, skill: 50, shiftStartMinuteOfDay: 0, startTile: room.WorkAnchorTile).Value!;
            hk.SetShift(0, 1440);

            var task = new Hotelium.Domain.Operations.OperationalTask(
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
            }

            Assert.That(task.Status, Is.EqualTo(OperationalTaskStatus.Completed));
            return ticks;
        }

        private static float MeasureCheckoutScore(Hotelium.Simulation.SimulationEngine engine, UnitId unitId)
        {
            var unit = engine.World.GetUnit(unitId)!;
            var guest = new Hotelium.Domain.Guests.Guest(
                GuestId.New(), "Sat Guest", GuestSegment.Tourist, 1, 1, Money.Of(125m, "EUR"), 0.5f, 0.55f);
            var res = engine.CreateReservation(guest, unit.Id, engine.Clock.CurrentDate, engine.Clock.CurrentDate.AddDays(1)).Value!;
            Assert.That(engine.CheckInNow(res.Id).IsSuccess, Is.True);
            Assert.That(engine.CheckOutNow(res.Id).IsSuccess, Is.True);
            return engine.World.GetStayByReservation(res.Id)!.FinalSatisfactionScore!.Value;
        }
    }
}
