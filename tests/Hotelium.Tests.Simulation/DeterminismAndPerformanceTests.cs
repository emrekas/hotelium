using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text.Json;
using Hotelium.Domain.Building;
using Hotelium.Domain.Common;
using Hotelium.Domain.Economy;
using Hotelium.Domain.Guests;
using Hotelium.Domain.Market;
using Hotelium.Domain.Operations;
using Hotelium.Domain.Properties;
using Hotelium.Domain.Reservations;
using Hotelium.Domain.Rooms;
using Hotelium.Simulation;
using Hotelium.Simulation.Clock;
using Hotelium.Simulation.State;
using NUnit.Framework;

namespace Hotelium.Tests.Simulation
{
    [TestFixture]
    public sealed class DeterminismAndPerformanceTests
    {
        [Test]
        public void Determinism_Day0To30Hash_Matches_Day0To10_SnapshotRestore_ToDay30()
        {
            var cfg = BalanceConfig.CreateDefault();

            // Run A: straight Day 0 -> Day 30
            var engineA = TestHotelFactory.CreateStarterHotel(singleRooms: 2, doubleRooms: 4, seed: 42UL, config: cfg);
            engineA.HireEmployee("Alice Rec", EmployeeRole.Receptionist, 55);
            engineA.HireEmployee("Bob HK", EmployeeRole.Housekeeper, 60);
            engineA.HireEmployee("Carl Maint", EmployeeRole.MaintenanceTechnician, 50);
            engineA.AdvanceDays(30);
            string hashA = engineA.ComputeStateHash();
            Assert.That(engineA.World.Ledger.VerifyIntegrity(), Is.True);

            // Run B: Day 0 -> Day 10 -> deep snapshot round-trip (JSON sim payload + rehydrated domain) -> Day 30
            var engineB1 = TestHotelFactory.CreateStarterHotel(singleRooms: 2, doubleRooms: 4, seed: 42UL, config: cfg);
            engineB1.HireEmployee("Alice Rec", EmployeeRole.Receptionist, 55);
            engineB1.HireEmployee("Bob HK", EmployeeRole.Housekeeper, 60);
            engineB1.HireEmployee("Carl Maint", EmployeeRole.MaintenanceTechnician, 50);
            engineB1.AdvanceDays(10);

            string hashAtDay10 = engineB1.ComputeStateHash();
            SimulationWorldSnapshot clonedSnapshot = DeepCloneSnapshot(engineB1.ExportSaveData());

            var engineB2 = SimulationEngine.RestoreFromSaveData(clonedSnapshot, cfg);
            Assert.That(engineB2.ComputeStateHash(), Is.EqualTo(hashAtDay10), "Restored hash at Day 10 must match pre-save hash.");

            engineB2.AdvanceDays(20);
            string hashB = engineB2.ComputeStateHash();

            Assert.That(hashB, Is.EqualTo(hashA));
            Assert.That(engineB2.World.Ledger.CurrentBalance, Is.EqualTo(engineA.World.Ledger.CurrentBalance));
            Assert.That(engineB2.World.Ledger.Transactions.Count, Is.EqualTo(engineA.World.Ledger.Transactions.Count));
            Assert.That(engineB2.World.Ledger.VerifyIntegrity(), Is.True);
        }

        [Test]
        public void Performance_50Rooms_100Agents_30Days_CompletesUnder2000ms()
        {
            var cfg = BalanceConfig.CreateDefault();
            cfg.BaseDemandInquiriesPerDay = 30f; // Keep hotel lively with many guest arrivals/stays.

            // Larger grid fitting 50 built guest rooms + Reception + HK + Staff rooms.
            var hotel = TestHotelFactory.CreateHotel("EUR");
            var grid = new FloorGrid(40, 32, new GridCoord(20, 0));
            var roomTypes = TestHotelFactory.CreateDefaultRoomTypes(cfg, "EUR");
            var engine = SimulationEngine.CreateNew(hotel, grid, roomTypes, Array.Empty<Unit>(), cfg, masterSeed: 2026UL, initialSpeed: SimulationSpeed.VeryFast4x);

            // Central vertical corridor + 5 horizontal corridors.
            engine.PlaceRoom(RoomCategory.Corridor, new RoomRect(20, 0, 1, 32), Array.Empty<DoorPlacement>(), chargeCost: false);
            int[] corridorYs = new[] { 5, 10, 15, 20, 25 };
            for (int i = 0; i < corridorYs.Length; i++)
            {
                engine.PlaceRoom(RoomCategory.Corridor, new RoomRect(0, corridorYs[i], 20, 1), Array.Empty<DoorPlacement>(), chargeCost: false);
                engine.PlaceRoom(RoomCategory.Corridor, new RoomRect(21, corridorYs[i], 19, 1), Array.Empty<DoorPlacement>(), chargeCost: false);
            }

            Assert.That(engine.PlaceRoom(RoomCategory.Reception, new RoomRect(17, 1, 3, 3), new[] { new DoorPlacement(new GridCoord(19, 1), new GridCoord(20, 1)) }, chargeCost: false).IsSuccess, Is.True);
            Assert.That(engine.PlaceRoom(RoomCategory.HousekeepingRoom, new RoomRect(21, 1, 2, 3), new[] { new DoorPlacement(new GridCoord(21, 1), new GridCoord(20, 1)) }, chargeCost: false).IsSuccess, Is.True);
            Assert.That(engine.PlaceRoom(RoomCategory.StaffRoom, new RoomRect(24, 2, 3, 3), new[] { new DoorPlacement(new GridCoord(24, 4), new GridCoord(24, 5)) }, chargeCost: false).IsSuccess, Is.True);

            // Place 50 guest rooms (10 per row across 5 rows, 3x4 each).
            int[] xs = new[] { 2, 5, 8, 11, 14, 21, 24, 27, 30, 33 };
            int roomCount = 0;
            RoomType rtSingle = roomTypes[0];
            RoomType rtDouble = roomTypes[1];
            for (int r = 0; r < corridorYs.Length && roomCount < 50; r++)
            {
                int y = corridorYs[r] + 1;
                for (int c = 0; c < xs.Length && roomCount < 50; c++)
                {
                    int x = xs[c];
                    RoomType rt = (roomCount % 2 == 0) ? rtSingle : rtDouble;
                    var res = engine.PlaceRoom(
                        RoomCategory.GuestRoom,
                        new RoomRect(x, y, 3, 4),
                        new[] { new DoorPlacement(new GridCoord(x + 1, y), new GridCoord(x + 1, corridorYs[r])) },
                        roomTypeId: rt.Id,
                        chargeCost: false);
                    Assert.That(res.IsSuccess, Is.True, res.ErrorMessage);
                    roomCount++;
                }
            }

            Assert.That(engine.World.CountBookableUnits(), Is.EqualTo(50));

            // Hire 30 staff (10 per role) + seed 70 initial guests/reservations -> 100+ active agents!
            for (int i = 0; i < 10; i++)
            {
                engine.HireEmployee($"Rec {i}", EmployeeRole.Receptionist, 55, shiftStartMinuteOfDay: (i % 3) * 480);
                engine.HireEmployee($"HK {i}", EmployeeRole.Housekeeper, 60, shiftStartMinuteOfDay: (i % 3) * 480);
                engine.HireEmployee($"Maint {i}", EmployeeRole.MaintenanceTechnician, 50, shiftStartMinuteOfDay: (i % 3) * 480);
            }

            for (int i = 0; i < 50; i++)
            {
                var unit = engine.World.SortedUnits[i];
                var guest = new Guest(GuestId.New(), $"Seed Guest {i}", GuestSegment.Tourist, 1, 3, Money.Of(120m, "EUR"), 0.5f, 0.5f);
                var r = engine.CreateReservation(guest, unit.Id, new GameDate(0), new GameDate(3));
                Assert.That(r.IsSuccess, Is.True);
                engine.CheckInNow(r.Value!.Id);
            }

            // Warm up JIT slightly on a separate throwaway call
            var warmup = TestHotelFactory.CreateStarterHotel(1, 0, seed: 1UL);
            warmup.AdvanceDays(1);

            var sw = Stopwatch.StartNew();
            engine.AdvanceDays(30);
            sw.Stop();

            TestContext.WriteLine($"50-room / 100+-agent / 30-day sim completed in {sw.ElapsedMilliseconds} ms " +
                                  $"(Reservations={engine.World.Reservations.Count}, Tx={engine.World.Ledger.Transactions.Count}, Reviews={engine.World.Reputation.Reviews.Count}).");

            Assert.That(engine.World.Ledger.VerifyIntegrity(), Is.True);
            Assert.That(sw.ElapsedMilliseconds, Is.LessThan(2000),
                $"NFR-003 exceeded: took {sw.ElapsedMilliseconds} ms (limit 2,000 ms).");
        }

        private static SimulationWorldSnapshot DeepCloneSnapshot(SimulationWorldSnapshot src)
        {
            // Round-trip simulation metadata through JSON to verify string-encoded RNG & events.
            string simJson = JsonSerializer.Serialize(src.Simulation);
            var simClone = JsonSerializer.Deserialize<SimulationSaveSnapshot>(simJson)!;

            var h = src.Hotel;
            var hotelClone = Hotel.Rehydrate(
                h.Id, h.ExternalRef, h.Name, h.Description, h.Location, h.TimeZone, h.CurrencyCode,
                h.CheckInTime, h.CheckOutTime, h.IsTestProperty, h.ImportedAtUtc,
                h.CurrentTier, h.ProfitableMonthsCount, h.ConsecutiveOverdraftDays, h.IsBankrupt, h.BankruptcyCause,
                h.TurnedAwayTodayCount, h.TotalTurnedAwayCount, h.LastCandidateRefreshDay, h.StartMode,
                h.PeakBookableRooms, h.PeakReputation, h.PeakRevPar,
                h.Difficulty, h.IsInsolvencyWarning, h.InsolvencyRecoveryDaysRemaining,
                h.CrisisRecoveryUntilDay, h.TotalRenovationSpend);

            var roomsClone = src.FloorGrid.Rooms.Select(r =>
                PlacedRoom.Rehydrate(r.Id, r.Category, r.RoomTypeId, r.LinkedUnitId, r.Bounds,
                    r.Doors.ToList(), r.BuildCostPaid, r.IsConnectedToEntrance, r.IsConnectedToReception, r.WorkAnchorTile,
                    r.InstalledFurnitureKeys.ToList(), r.FloorIndex)).ToList();
            var gridClone = FloorGrid.Rehydrate(
                src.FloorGrid.Width, src.FloorGrid.Height, src.FloorGrid.ExpansionCount,
                src.FloorGrid.EntranceTile, src.FloorGrid.TopologyVersion, roomsClone, src.FloorGrid.UnlockedFloors);

            var rtClone = src.RoomTypes.Select(rt =>
                RoomType.Rehydrate(rt.Id, rt.ExternalRef, rt.Code, rt.Name, rt.Description, rt.Archetype,
                    rt.MaxOccupancy, rt.Rank, rt.MinSize, rt.CostPerTile, rt.FixtureKitCost,
                    rt.BaseNightlyPrice, rt.PlayerNightlyRate, rt.BaseQuality, rt.UnlockTier, rt.IsUnlocked,
                    rt.ImportedUnitCount, rt.AttributeTags)).ToList();

            var unitsClone = src.Units.Select(u =>
                Unit.Rehydrate(u.Id, u.ExternalRef, u.UnitNumber, u.RoomTypeId, u.PlacedRoomId,
                    u.MaxOccupancy, u.AttributeTags, u.Condition, u.Maintenance, u.WearLevel,
                    u.IsOccupied, u.CurrentReservationId, u.IsConnected,
                    u.RenovatedUntilDay, u.LastRenovatedOnDay)).ToList();

            var guestsClone = src.Guests.Select(g =>
                new Guest(g.Id, g.DisplayName, g.Segment, g.PartySize, g.DesiredStayNights,
                    g.FairPriceBudget, g.PriceSensitivity, g.ServiceExpectation, g.Preferences, g.Traits)).ToList();

            var resClone = src.Reservations.Select(r =>
                Reservation.Rehydrate(r.Id, r.GuestId, r.RoomTypeId, r.AssignedUnitId,
                    r.CheckInDate, r.CheckOutDate, r.PartySize, r.LockedNightlyRate, r.Status, r.BookedAtGameMinute,
                    LocalFolio.Rehydrate(r.Folio.CurrencyCode,
                        r.Folio.Items.Select(fi => new FolioLineItem(fi.ItemId, fi.Type, fi.PostedAtGameMinute, fi.Description, fi.SignedAmount)),
                        r.Folio.TotalPaid, r.Folio.Status),
                    r.Channel, r.IsCritic, r.CriticRevealed, r.StayEvents)).ToList();

            var staysClone = src.Stays.Select(s =>
                Stay.Rehydrate(s.Id, s.ReservationId, s.UnitId, s.ActualCheckInMinute, s.ActualCheckOutMinute,
                    s.CheckInWaitMinutes, s.ExperiencedUnreadyRoomDelay, s.ConditionAtCheckIn,
                    s.FinalSatisfactionScore, s.Breakdown)).ToList();

            var empClone = src.Employees.Select(e =>
                Employee.Rehydrate(e.Id, e.DisplayName, e.Role, e.Skill, e.Morale, e.Fatigue, e.MonthlySalary,
                    e.ConsecutiveLowMoraleDays, e.LowMoraleWarningIssued, e.ShiftStartMinuteOfDay,
                    e.ShiftDurationMinutes, e.State, e.CurrentTile, e.MoveProgress, e.CurrentTaskId,
                    e.BreakMinutesRemaining, e.ActiveTaskSpeedMultiplier, e.ActiveTaskFatigueMultiplier,
                    e.PoachRiskActive, e.PoachExpiresOnDay, e.PoachRivalId, e.PoachOfferSalary,
                    e.RetentionProtectedUntilDay)).ToList();

            var candClone = src.CandidatePool.Select(c =>
                new EmployeeCandidate(c.CandidateId, c.DisplayName, c.Role, c.Skill, c.MonthlySalary)).ToList();

            var tasksClone = src.Tasks.Select(t =>
                OperationalTask.Rehydrate(t.Id, t.Type, t.RequiredRole, t.Priority, t.TargetPlacedRoomId,
                    t.TargetUnitId, t.TargetReservationId, t.AssignedEmployeeId, t.BaseDurationMinutes,
                    t.RemainingWorkMinutes, t.Status, t.CreatedAtGameMinute, t.CompletedAtGameMinute)).ToList();

            var ledgerClone = Ledger.Rehydrate(
                src.Ledger.CurrencyCode,
                src.Ledger.Transactions.Select(tx => new FinancialTransaction(tx.Id, tx.GameMinute, tx.BusinessDay, tx.Category, tx.SignedAmount, tx.Description, tx.ReferenceId)),
                src.Ledger.DailySnapshots);

            var loansClone = src.Loans.Select(l =>
                Loan.Rehydrate(l.Id, l.Tier, l.OriginalPrincipal, l.RemainingPrincipal, l.MonthlyInterestRate,
                    l.TermMonths, l.RemainingMonths, l.OriginatedOnDay, l.ScheduledMonthlyPrincipal)).ToList();

            var repClone = ReputationState.Rehydrate(
                src.Reputation.Score,
                src.Reputation.Reviews.Select(rv => new GuestReview(rv.Id, rv.ReservationId, rv.Day, rv.Segment,
                    rv.OverallScore, rv.Breakdown, rv.Headline, rv.BodyTemplateKey, rv.BodyRendered,
                    rv.PositiveDrivers, rv.NegativeDrivers, rv.IsCriticReview)));

            string guestAgentJson = JsonSerializer.Serialize(src.GuestAgents);
            var guestAgentsClone = JsonSerializer.Deserialize<List<GuestAgentSnapshot>>(guestAgentJson)!;

            var incidentsClone = src.Incidents.Select(inc => HotelIncident.Rehydrate(
                inc.Id, inc.Type, inc.TargetPlacedRoomId, inc.TargetUnitId, inc.TargetReservationId,
                inc.CreatedAtGameMinute, inc.EscalationDeadlineGameMinute, inc.Severity,
                inc.SuggestedCompensation, inc.Status, inc.ChosenResponse, inc.ResolvedAtGameMinute, inc.Summary)).ToList();

            var nightReportsClone = src.NightReports.Select(nr => new NightReportRecord(
                nr.DayNumber, nr.OccupancyPercent, nr.Adr, nr.RevPar, nr.Goppar,
                nr.Revenue, nr.Expenses, nr.NetProfit, nr.CheckIns, nr.CheckOuts,
                nr.AvgSatisfaction, nr.CriticVisits, nr.IncidentsResolved, nr.IncidentsEscalated,
                nr.TopPositiveDriver, nr.TopNegativeDriver, nr.SuggestedTip,
                nr.DailyRent, nr.DailyUtilities, nr.DailyPropertyTaxAccrual, nr.DailyInterest,
                nr.DailyInspectionFines, nr.InsolvencyWarningActive, nr.InsolvencyDaysRemaining,
                nr.EconomicPhase)).ToList();

            var templatesClone = src.RoomTemplates.Select(bp => new RoomBlueprint(
                bp.Id, bp.Name, bp.Category, bp.RoomTypeId, bp.Width, bp.Height,
                bp.InstalledFurnitureKeys, bp.EstimatedCost)).ToList();

            var rivalsClone = src.Rivals.Select(r => RivalHotelState.Rehydrate(
                r.Id, r.Name, r.Archetype, r.Stars, r.BaseRate, r.CurrentRate, r.OperatingCostFloor,
                r.Occupancy, r.MarketShare, r.MarketingBudget, r.PricingAggressiveness,
                r.ActiveAction, r.ActiveActionUntilDay, r.ActiveActionMagnitude,
                r.PlayerCounterPromoUntilDay, r.LastMatchedOnDay, r.CooldownUntilDay,
                r.RecentActions.Select(a => new RivalActionRecord(
                    a.Kind, a.OccurredOnDay, a.Magnitude, a.DurationDays, a.PublicDescription, a.TargetEmployeeId)))).ToList();

            var macroClone = MacroEconomyState.Rehydrate(
                src.MacroEconomy.Phase, src.MacroEconomy.LaggedDemandIndex,
                src.MacroEconomy.WeeksInPhase, src.MacroEconomy.LastUpdatedWeekIndex);

            var complianceClone = new ComplianceState
            {
                NextInspectionDayIndex = src.Compliance.NextInspectionDayIndex,
                NextInspectionType = src.Compliance.NextInspectionType,
                LastInspectionScore = src.Compliance.LastInspectionScore,
                LastInspectionDayIndex = src.Compliance.LastInspectionDayIndex
            };
            complianceClone.ReplaceState(
                src.Compliance.Violations.Select(v => ComplianceViolation.Rehydrate(
                    v.Id, v.Type, v.Severity, v.DailyFineRate, v.IssuedOnDay, v.DaysOpen, v.Reason, v.IsResolved, v.ResolvedOnDay)),
                src.Compliance.History.Select(hr => new InspectionRecord(hr.Id, hr.DayIndex, hr.Type, hr.Score, hr.Passed, hr.Summary)));

            var mentorMissionsClone = new MentorMissionState();
            mentorMissionsClone.Restore(
                src.MentorMissions.TotalCheckIns,
                src.MentorMissions.TotalCheckOuts,
                src.MentorMissions.TotalIncidentsResolved,
                src.MentorMissions.CompletedMissionIds,
                src.MentorMissions.ClaimedMissionIds);

            return new SimulationWorldSnapshot(
                hotelClone, gridClone, rtClone, unitsClone, guestsClone, resClone, staysClone,
                empClone, candClone, tasksClone, ledgerClone, loansClone,
                new MarketingState(src.Marketing.ActiveTier), repClone,
                new List<MarketEvent>(src.MarketEvents), simClone, guestAgentsClone,
                incidentsClone, nightReportsClone, templatesClone,
                rivalsClone, macroClone, complianceClone, mentorMissionsClone,
                src.Research.Clone(), src.Empire.Clone(), src.Decisions.Clone());
        }
    }
}
