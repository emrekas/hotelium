using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Hotelium.Application.Commands;
using Hotelium.Application.Common;
using Hotelium.Application.Events;
using Hotelium.Application.Services;
using Hotelium.Domain.Common;
using Hotelium.Domain.Events;
using Hotelium.Simulation.Clock;
using Hotelium.Tests.Application.Fixtures;
using NUnit.Framework;

namespace Hotelium.Tests.Application
{
    [TestFixture]
    public sealed class AutoPlacerAndServicesTests
    {
        [TestCase("DEMO-MUC", 7, 7)]
        [TestCase("DEMO-BRS", 6, 4)]
        public async Task AutoPlacer_IsDeterministicAndFullyConnected_ForBothDemoProperties(
            string propertyId,
            int expectedPlacedGuestRooms,
            int expectedLockedGuestRooms)
        {
            using var h1 = new TestHarness(enableAutosave: false);
            using var h2 = new TestHarness(enableAutosave: false);

            var snap1 = (await h1.Facade.ImportPropertyAsync(new ImportPropertyCommand(propertyId))).Value!;
            var snap2 = (await h2.Facade.ImportPropertyAsync(new ImportPropertyCommand(propertyId))).Value!;

            Assert.That(h1.Facade.StartNewGameFromSnapshot(snap1, seed: 42UL, PropertyStartMode.EmptyGridWithStarterStub).IsSuccess, Is.True);
            Assert.That(h2.Facade.StartNewGameFromSnapshot(snap2, seed: 42UL, PropertyStartMode.EmptyGridWithStarterStub).IsSuccess, Is.True);

            var auto1 = h1.Facade.AutoPlaceImportedRooms(chargeCost: true);
            var auto2 = h2.Facade.AutoPlaceImportedRooms(chargeCost: true);

            Assert.That(auto1.IsSuccess && auto2.IsSuccess, Is.True);
            Assert.That(auto1.Value!.PlacedGuestRoomsCount, Is.EqualTo(expectedPlacedGuestRooms));
            Assert.That(auto1.Value.LockedGuestRoomsSkippedCount, Is.EqualTo(expectedLockedGuestRooms));
            Assert.That(auto1.Value.SkippedGuestRoomsCount, Is.EqualTo(0));
            Assert.That(auto1.Value.Warnings, Is.Empty);

            Assert.That(h1.Facade.ComputeStateHash(), Is.EqualTo(h2.Facade.ComputeStateHash()), "AutoPlacer must produce identical hashes across runs.");
            Assert.That(h1.Facade.GetKpiSummary().CashBalance, Is.GreaterThan(0m));
            Assert.That(h1.Facade.GetKpiSummary().HasHousekeepingRoom, Is.True);
            Assert.That(h1.Facade.GetKpiSummary().HasStaffRoom, Is.True);
            Assert.That(h1.Facade.GetKpiSummary().HasReception, Is.True);

            VerticalSliceE2ETests.AssertAllRoomsReachableViaBfs(h1.Facade.GetGridView());
        }

        [Test]
        public void InProcessGameEventBus_DispatchesTypedEvents_AndSupportsUnsubscribeDuringPublish()
        {
            var bus = new InProcessGameEventBus();
            var received = new List<string>();
            IDisposable? subA = null;

            subA = bus.Subscribe<RoomPlacedEvent>(e =>
            {
                received.Add("A:" + e.Category);
                subA!.Dispose(); // Safe mutation during dispatch
            });

            bus.Subscribe<RoomPlacedEvent>(e => received.Add("B:" + e.Category));

            var evt = new RoomPlacedEvent(10, PlacedRoomId.New(), RoomCategory.Reception, null);
            bus.Publish(evt);
            bus.Publish(evt);

            Assert.That(received, Is.EqualTo(new[] { "A:Reception", "B:Reception", "B:Reception" }));
        }

        [Test]
        public async Task AutosaveCoordinator_WritesDailyAndMonthlySlots_AndSpeedControlsWork()
        {
            using var harness = new TestHarness(enableAutosave: true, autosaveDayInterval: 1);
            var importRes = await harness.Facade.ImportPropertyAsync(new ImportPropertyCommand("DEMO-BRS"));
            Assert.That(harness.Facade.StartNewGameFromSnapshot(importRes.Value!, seed: 12UL, PropertyStartMode.AutoPlaceImportedRooms).IsSuccess, Is.True);

            // Speed controls and Advance(dt).
            Assert.That(harness.Facade.SetSpeed(SimulationSpeed.Fast2x).IsSuccess, Is.True);
            var advRes = harness.Facade.Advance(0.25); // 480 game min/sec * 0.25s = 120 ticks
            Assert.That(advRes.TicksExecuted, Is.EqualTo(120));

            Assert.That(harness.Facade.TogglePause().IsSuccess, Is.True);
            Assert.That(harness.Facade.GetKpiSummary().SimulationSpeed, Is.EqualTo(SimulationSpeed.Paused));
            Assert.That(harness.Facade.Advance(0.25).TicksExecuted, Is.EqualTo(0));

            Assert.That(harness.Facade.TogglePause().IsSuccess, Is.True);
            Assert.That(harness.Facade.GetKpiSummary().SimulationSpeed, Is.EqualTo(SimulationSpeed.Fast2x));

            // Day 30 triggers both daily and monthly autosaves.
            harness.Facade.AdvanceDays(30);
            if (harness.Facade.Autosave.PendingAutosaveTask != null)
            {
                await harness.Facade.Autosave.PendingAutosaveTask;
            }

            var slots = harness.Facade.ListSaveSlots();
            Assert.That(slots, Has.Some.Matches<Hotelium.Application.Abstractions.SaveSlotSummaryDto>(s => s.SlotId == AutosaveCoordinator.DailySlotId));
            Assert.That(slots, Has.Some.Matches<Hotelium.Application.Abstractions.SaveSlotSummaryDto>(s => s.SlotId == AutosaveCoordinator.MonthlySlotId));

            // Delete slot works cleanly.
            var delRes = await harness.Facade.DeleteSaveSlotAsync(AutosaveCoordinator.DailySlotId);
            Assert.That(delRes.IsSuccess, Is.True);
        }

        [Test]
        public async Task GameFacade_PublishesDomainEventsToBus_ForCommandsAndTicks()
        {
            using var harness = new TestHarness(enableAutosave: false);
            int roomPlacedCount = 0;
            int txCount = 0;
            int hiredCount = 0;
            int nightAuditCount = 0;

            harness.EventBus.Subscribe<RoomPlacedEvent>(_ => roomPlacedCount++);
            harness.EventBus.Subscribe<TransactionRecordedEvent>(_ => txCount++);
            harness.EventBus.Subscribe<EmployeeHiredEvent>(_ => hiredCount++);
            harness.EventBus.Subscribe<NightAuditCompletedEvent>(_ => nightAuditCount++);

            var importRes = await harness.Facade.ImportPropertyAsync(new ImportPropertyCommand("DEMO-MUC"));
            Assert.That(harness.Facade.StartNewGameFromSnapshot(importRes.Value!, seed: 5UL, PropertyStartMode.AutoPlaceImportedRooms).IsSuccess, Is.True);

            var pool = harness.Facade.GetStaffView().Candidates;
            Assert.That(pool.Count, Is.GreaterThan(0));
            Assert.That(harness.Facade.HireCandidate(pool[0].CandidateId).IsSuccess, Is.True);
            Assert.That(harness.Facade.RefreshCandidates(chargeFee: true).IsSuccess, Is.True);

            harness.Facade.AdvanceDays(1);

            Assert.That(roomPlacedCount, Is.GreaterThanOrEqualTo(10));
            Assert.That(txCount, Is.GreaterThan(0));
            Assert.That(hiredCount, Is.EqualTo(5), "4 starter team members + 1 hired candidate.");
            Assert.That(nightAuditCount, Is.EqualTo(1));
        }
    }
}
