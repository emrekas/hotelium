using System;
using System.Collections.Generic;
using System.Linq;
using Hotelium.Domain.Building;
using Hotelium.Domain.Common;
using Hotelium.Domain.Events;
using Hotelium.Domain.Guests;
using Hotelium.Domain.Operations;
using Hotelium.Domain.Rooms;
using Hotelium.Simulation;
using Hotelium.Simulation.Clock;
using NUnit.Framework;

namespace Hotelium.Tests.Simulation
{
    [TestFixture]
    public sealed class SimulationSystemsTests
    {
        [Test]
        public void GuestCheckout_FlipsDirty_SpawnsCleaning_LogsSatisfaction_ShiftsReputation_EmitsEvent()
        {
            var engine = TestHotelFactory.CreateStarterHotel(singleRooms: 1, doubleRooms: 0);
            var unit = engine.World.Units[0];
            float initialRep = engine.World.Reputation.Score;

            var guest = new Guest(
                GuestId.New(), "Clara Weber", GuestSegment.Tourist,
                partySize: 1, desiredStayNights: 1,
                Money.Of(90m, "EUR"), priceSensitivity: 0.5f, serviceExpectation: 0.5f);

            var resResult = engine.CreateReservation(guest, unit.Id, new GameDate(0), new GameDate(1));
            Assert.That(resResult.IsSuccess, Is.True);

            var checkIn = engine.CheckInNow(resResult.Value!.Id, waitMinutes: 2);
            Assert.That(checkIn.IsSuccess, Is.True);
            Assert.That(unit.IsOccupied, Is.True);

            engine.DrainEvents();

            var checkOut = engine.CheckOutNow(resResult.Value.Id);
            Assert.That(checkOut.IsSuccess, Is.True);
            var events = engine.DrainEvents();

            Assert.That(resResult.Value.Status, Is.EqualTo(ReservationStatus.CheckedOut));
            Assert.That(unit.IsOccupied, Is.False);
            Assert.That(unit.Condition, Is.EqualTo(UnitCondition.Dirty));
            Assert.That(engine.World.Tasks.Any(t => t.Type == OperationalTaskType.Cleaning && t.TargetUnitId == unit.Id), Is.True);

            var stay = engine.World.GetStayByReservation(resResult.Value.Id)!;
            Assert.That(stay.FinalSatisfactionScore, Is.Not.Null);
            float expectedRep = ((1f - engine.Config.ReputationEmaNewWeight) * initialRep) +
                                (engine.Config.ReputationEmaNewWeight * stay.FinalSatisfactionScore!.Value);
            Assert.That(engine.World.Reputation.Score, Is.EqualTo(expectedRep).Within(0.001f));
            Assert.That(engine.World.Reputation.Reviews.Count, Is.EqualTo(1));
            Assert.That(events.OfType<GuestCheckedOutEvent>().Count(), Is.EqualTo(1));
        }

        [Test]
        public void MissingHousekeepingRoom_DoublesCleanTime_AndMissingStaffRoom_DoublesFatigueGain()
        {
            var withSupport = TestHotelFactory.CreateStarterHotel(singleRooms: 1, doubleRooms: 0, includeHousekeepingRoom: true, includeStaffRoom: true, startTotalGameMinutes: 420);
            var withoutSupport = TestHotelFactory.CreateStarterHotel(singleRooms: 1, doubleRooms: 0, includeHousekeepingRoom: false, includeStaffRoom: false, startTotalGameMinutes: 420);

            int ticksWith = RunSingleCleaningTask(withSupport, out float fatigueWith);
            int ticksWithout = RunSingleCleaningTask(withoutSupport, out float fatigueWithout);

            Assert.That(ticksWith, Is.EqualTo(45));
            Assert.That(ticksWithout, Is.EqualTo(90), "Missing Housekeeping Room must double cleaning time.");
            Assert.That(fatigueWithout / ticksWithout, Is.EqualTo((fatigueWith / ticksWith) * 2.0f).Within(0.001f),
                "Missing Staff Room must double fatigue gain per work minute.");
        }

        [Test]
        public void LowMorale_Below20_WarnsOnDay3_AndResignsOnDay7()
        {
            var engine = TestHotelFactory.CreateStarterHotel(singleRooms: 1, doubleRooms: 0);
            var emp = engine.HireEmployee("Alex Worker", EmployeeRole.Housekeeper, skill: 50).Value!;
            emp.SetMorale(15f);

            int? warnedDay = null;
            int? resignedDay = null;

            for (int day = 1; day <= 8; day++)
            {
                var res = engine.AdvanceDays(1);
                // Keep morale fixed at 15 in case any other modifier shifts it.
                if (emp.State != EmployeeState.Resigned) emp.SetMorale(15f);

                if (res.Events.OfType<EmployeeLowMoraleWarningEvent>().Any(e => e.EmployeeId == emp.Id))
                {
                    warnedDay = day;
                }

                if (res.Events.OfType<EmployeeResignedEvent>().Any(e => e.EmployeeId == emp.Id))
                {
                    resignedDay = day;
                }
            }

            Assert.That(warnedDay, Is.EqualTo(3));
            Assert.That(resignedDay, Is.EqualTo(7));
            Assert.That(emp.State, Is.EqualTo(EmployeeState.Resigned));
        }

        [Test]
        public void Demand_AllSevenSegmentsAppearOver100Days_AndDoublingPriceLowersConversions()
        {
            var baseline = TestHotelFactory.CreateStarterHotel(singleRooms: 2, doubleRooms: 4, seed: 777UL);
            // Unlock and add a Family room (maxOcc=4) so Family inquiries (party 3-4) can book too.
            var familyType = baseline.World.RoomTypes.First(rt => rt.Archetype == RoomArchetype.Family);
            familyType.Unlock();
            Assert.That(baseline.PlaceRoom(
                RoomCategory.Corridor,
                new RoomRect(0, 10, 10, 1),
                Array.Empty<DoorPlacement>(),
                chargeCost: false).IsSuccess, Is.True);
            Assert.That(baseline.PlaceRoom(
                RoomCategory.GuestRoom,
                new RoomRect(0, 11, 4, 4),
                new[] { new DoorPlacement(new GridCoord(1, 11), new GridCoord(1, 10)) },
                roomTypeId: familyType.Id,
                chargeCost: false).IsSuccess, Is.True);

            baseline.AdvanceDays(100);

            var observedSegments = new HashSet<GuestSegment>(baseline.World.Guests.Select(g => g.Segment));
            Assert.That(observedSegments.Count, Is.EqualTo(7), "All 7 guest segments must appear over 100 days.");

            var cheap = TestHotelFactory.CreateStarterHotel(singleRooms: 2, doubleRooms: 4, seed: 777UL);
            var expensive = TestHotelFactory.CreateStarterHotel(singleRooms: 2, doubleRooms: 4, seed: 777UL);

            foreach (var rt in expensive.World.RoomTypes)
            {
                expensive.SetRoomTypeRate(rt.Id, rt.BaseNightlyPrice.Amount * 2.0m);
            }

            cheap.AdvanceDays(30);
            expensive.AdvanceDays(30);

            Assert.That(expensive.World.Reservations.Count, Is.LessThan(cheap.World.Reservations.Count),
                "Doubling room price must lower booking conversions on identical seed.");
        }

        [Test]
        public void Demand_ZeroBookableRooms_IncrementsTurnedAwayCounter()
        {
            var engine = TestHotelFactory.CreateStarterHotel(singleRooms: 0, doubleRooms: 0, seed: 101UL);
            Assert.That(engine.World.CountBookableUnits(), Is.EqualTo(0));

            engine.AdvanceDays(5);
            Assert.That(engine.World.Hotel.TotalTurnedAwayCount, Is.GreaterThan(0));
        }

        [Test]
        public void NightAudit_ComputesExactOccupancyAdrAndRevPar()
        {
            var cfg = BalanceConfig.CreateDefault();
            cfg.BaseDemandInquiriesPerDay = 0f; // Isolate exact KPI math from stochastic demand.

            var engine = TestHotelFactory.CreateStarterHotel(singleRooms: 6, doubleRooms: 0, config: cfg, seed: 1UL);
            var singleType = engine.World.RoomTypes[0];
            engine.SetRoomTypeRate(singleType.Id, 100m);

            // Check in 3 guests into 3 of the 6 bookable units at €100/night for Night 0.
            for (int i = 0; i < 3; i++)
            {
                var unit = engine.World.SortedUnits[i];
                var guest = new Guest(GuestId.New(), $"Guest {i + 1}", GuestSegment.Business, 1, 2, Money.Of(100m, "EUR"), 0.3f, 0.5f);
                var r = engine.CreateReservation(guest, unit.Id, new GameDate(0), new GameDate(2));
                Assert.That(r.IsSuccess, Is.True);
                Assert.That(engine.CheckInNow(r.Value!.Id).IsSuccess, Is.True);
            }

            // Advance 1 day so Day 0 Night Audit executes at 00:00.
            engine.AdvanceDays(1);

            Assert.That(engine.World.Ledger.DailySnapshots.Count, Is.EqualTo(1));
            var snap = engine.World.Ledger.DailySnapshots[0];
            Assert.That(snap.AvailableRooms, Is.EqualTo(6));
            Assert.That(snap.SoldRooms, Is.EqualTo(3));
            Assert.That(snap.RoomRevenue.Amount, Is.EqualTo(300m));
            Assert.That(snap.OccupancyPercent, Is.EqualTo(50f).Within(0.01f));
            Assert.That(snap.Adr.Amount, Is.EqualTo(100m));
            Assert.That(snap.RevPar.Amount, Is.EqualTo(50m));
            Assert.That(engine.World.Ledger.VerifyIntegrity(), Is.True);
        }

        [Test]
        public void MonthlyCycle_Day30_SettlesPayrollAndLoanInstallments()
        {
            var cfg = BalanceConfig.CreateDefault();
            cfg.BaseDemandInquiriesPerDay = 0f;

            var engine = TestHotelFactory.CreateStarterHotel(singleRooms: 1, doubleRooms: 0, config: cfg, seed: 9UL);
            var emp = engine.HireEmployee("Pat Frontdesk", EmployeeRole.Receptionist, skill: 50, monthlySalary: Money.Of(2400m, "EUR")).Value!;
            var loan = engine.TakeLoan(LoanTier.Starter).Value!;

            decimal expectedInterest = loan.CalculateMonthlyInterest().Amount;
            decimal expectedPrincipal = loan.CalculateScheduledPrincipalPayment().Amount;

            var result = engine.AdvanceDays(30);
            var monthlyEvents = result.Events.OfType<MonthlyCycleCompletedEvent>().ToList();
            Assert.That(monthlyEvents.Count, Is.EqualTo(1));
            Assert.That(monthlyEvents[0].TotalPayrollPaid.Amount, Is.EqualTo(emp.MonthlySalary.Amount));
            Assert.That(monthlyEvents[0].TotalLoanPayment.Amount, Is.EqualTo(expectedInterest + expectedPrincipal));
            Assert.That(loan.RemainingMonths, Is.EqualTo(loan.TermMonths - 1));
            Assert.That(engine.World.Ledger.VerifyIntegrity(), Is.True);
        }

        [Test]
        public void Bankruptcy_TriggersBothBranches_OverdraftLimitAndGracePeriod()
        {
            // Branch 1: Cash < -5000 triggers immediately and freezes clock.
            var engineLimit = TestHotelFactory.CreateStarterHotel(singleRooms: 1, doubleRooms: 0, seedStartingCash: false);
            engineLimit.PostLedgerEntry(TransactionCategory.Utilities, Money.Of(-5001m, "EUR"), "Overdraft shock");
            var resLimit = engineLimit.AdvanceTicks(10);

            Assert.That(engineLimit.World.Hotel.IsBankrupt, Is.True);
            Assert.That(engineLimit.World.Hotel.BankruptcyCause, Is.EqualTo(BankruptcyReason.OverdraftLimitExceeded));
            Assert.That(resLimit.StoppedDueToBankruptcy, Is.True);
            Assert.That(resLimit.TicksExecuted, Is.EqualTo(1));
            Assert.That(resLimit.Events.OfType<BankruptcyTriggeredEvent>().Count(), Is.EqualTo(1));

            // Branch 2: Cash < 0 for 14 consecutive days with no eligible loan remaining.
            var cfg = BalanceConfig.CreateDefault();
            cfg.BaseDemandInquiriesPerDay = 0f;
            cfg.BaseDailyUtilities = 0m;
            cfg.UtilitiesPerRoom = 0m;

            var engineGrace = TestHotelFactory.CreateStarterHotel(singleRooms: 0, doubleRooms: 0, config: cfg, seedStartingCash: false);
            // Take the only Tier 1 loan (Starter) so no eligible loan remains at Tier 1.
            var loan = engineGrace.TakeLoan(LoanTier.Starter).Value!;
            engineGrace.PostLedgerEntry(TransactionCategory.Utilities, Money.Of(-(loan.OriginalPrincipal.Amount + 100m), "EUR"), "Burn to -100");
            Assert.That(engineGrace.World.Ledger.CurrentBalance.Amount, Is.EqualTo(-100m));

            engineGrace.AdvanceDays(13);
            Assert.That(engineGrace.World.Hotel.IsBankrupt, Is.False, "Should still be alive on Day 13.");
            Assert.That(engineGrace.World.Hotel.ConsecutiveOverdraftDays, Is.EqualTo(13));
            Assert.That(engineGrace.World.Hotel.IsInsolvencyWarning, Is.False);

            var day14 = engineGrace.AdvanceDays(1);
            Assert.That(engineGrace.World.Hotel.IsBankrupt, Is.False, "Day 14 triggers Insolvency Warning + 15-day recovery countdown.");
            Assert.That(engineGrace.World.Hotel.IsInsolvencyWarning, Is.True);
            Assert.That(engineGrace.World.Hotel.InsolvencyRecoveryDaysRemaining, Is.EqualTo(15));
            Assert.That(day14.Events.OfType<InsolvencyWarningEvent>().Count(), Is.EqualTo(1));

            // Countdown expires 15 days later -> Bankruptcy.
            var day29 = engineGrace.AdvanceDays(15);
            Assert.That(engineGrace.World.Hotel.IsBankrupt, Is.True);
            Assert.That(engineGrace.World.Hotel.BankruptcyCause, Is.EqualTo(BankruptcyReason.InsolvencyCountdownExpired));
            Assert.That(day29.StoppedDueToBankruptcy, Is.True);
        }

        [Test]
        public void DemolishRoom_Refunds50Percent_AndBlocksOccupiedRoom()
        {
            var engine = TestHotelFactory.CreateStarterHotel(singleRooms: 1, doubleRooms: 0, seedStartingCash: true);
            var rt = engine.World.RoomTypes[0];
            var placed = engine.PlaceRoom(
                RoomCategory.GuestRoom,
                new RoomRect(17, 6, 3, 4),
                new[] { new DoorPlacement(new GridCoord(18, 6), new GridCoord(18, 5)) },
                roomTypeId: rt.Id).Value!;

            decimal cashAfterBuild = engine.World.Ledger.CurrentBalance.Amount;
            var unit = engine.World.GetUnit(placed.LinkedUnitId!.Value)!;
            var guest = new Guest(GuestId.New(), "Stay Guest", GuestSegment.Business, 1, 1, Money.Of(90m, "EUR"), 0.3f, 0.5f);
            var res = engine.CreateReservation(guest, unit.Id, new GameDate(0), new GameDate(1)).Value!;
            engine.CheckInNow(res.Id);

            // Occupied demolish blocked (INV-07).
            Assert.That(engine.DemolishRoom(placed.Id).IsSuccess, Is.False);

            engine.CheckOutNow(res.Id);
            var demolish = engine.DemolishRoom(placed.Id);
            Assert.That(demolish.IsSuccess, Is.True);
            Assert.That(demolish.Value.Amount, Is.EqualTo(placed.BuildCostPaid.Amount * 0.50m));
            Assert.That(engine.World.Ledger.CurrentBalance.Amount, Is.EqualTo(cashAfterBuild + demolish.Value.Amount));
            Assert.That(engine.World.Ledger.VerifyIntegrity(), Is.True);
        }

        [Test]
        public void SingleDefaultShiftReceptionist_ChecksInArrivingGuestsDuringCheckInWindow_AndGeneratesRevenue()
        {
            var engine = TestHotelFactory.CreateStarterHotel(singleRooms: 2, doubleRooms: 2, seed: 42UL);

            var receptionist = engine.HireEmployee("Default Rec", EmployeeRole.Receptionist, skill: 60).Value!;
            var hkCandidate = engine.World.CandidatePool.First(c => c.Role == EmployeeRole.Housekeeper);
            var hk = engine.HireCandidate(hkCandidate.CandidateId).Value!;

            Assert.That(receptionist.ShiftStartMinuteOfDay, Is.EqualTo(840));
            Assert.That(hk.ShiftStartMinuteOfDay, Is.EqualTo(engine.Config.StartingMinuteOfDay));

            var result = engine.AdvanceDays(7);
            var checkedInEvents = result.Events.OfType<GuestCheckedInEvent>().ToList();
            var noShowEvents = result.Events.OfType<ReservationNoShowEvent>().ToList();
            decimal totalRoomRevenue = engine.World.Ledger.DailySnapshots.Sum(s => s.RoomRevenue.Amount);

            Assert.That(checkedInEvents.Count, Is.GreaterThan(0), "Default-shift Receptionist must check in guests arriving 15:00..22:00.");
            Assert.That(noShowEvents.Count, Is.EqualTo(0), "Arriving guests should not become NoShows when default-shift Receptionist is working.");
            Assert.That(totalRoomRevenue, Is.GreaterThan(0m), "Checked-in stays must generate room revenue.");
        }

        private static int RunSingleCleaningTask(SimulationEngine engine, out float fatigueGained)
        {
            var unit = engine.World.Units[0];
            var guestRoom = engine.World.FloorGrid.GetRoomById(unit.PlacedRoomId!.Value)!;
            unit.SetCondition(UnitCondition.Dirty);

            var hk = engine.HireEmployee(
                "HK Tester",
                EmployeeRole.Housekeeper,
                skill: 50,
                shiftStartMinuteOfDay: 0,
                startTile: guestRoom.WorkAnchorTile).Value!;
            hk.SetShift(0, 1440); // Always on shift for exact work-minute measurement.

            // Enqueue cleaning task directly at guest room anchor.
            var task = new OperationalTask(
                TaskId.New(),
                OperationalTaskType.Cleaning,
                EmployeeRole.Housekeeper,
                priority: 70,
                baseDurationMinutes: engine.Config.BaseCleaningMinutes,
                createdAtGameMinute: engine.TotalGameMinutes,
                targetPlacedRoomId: guestRoom.Id,
                targetUnitId: unit.Id);
            engine.World.AddTask(task);

            int ticks = 0;
            while (task.Status != OperationalTaskStatus.Completed && ticks < 200)
            {
                engine.AdvanceTicks(1);
                ticks++;
            }

            fatigueGained = hk.Fatigue;
            Assert.That(task.Status, Is.EqualTo(OperationalTaskStatus.Completed));
            Assert.That(unit.Condition, Is.EqualTo(UnitCondition.Clean));
            return ticks;
        }
    }
}
