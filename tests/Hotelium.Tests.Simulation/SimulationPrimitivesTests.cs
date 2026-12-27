using System;
using System.Collections.Generic;
using Hotelium.Domain.Building;
using Hotelium.Domain.Common;
using Hotelium.Simulation.Clock;
using Hotelium.Simulation.Navigation;
using Hotelium.Simulation.Randomness;
using Hotelium.Simulation.Scheduling;
using NUnit.Framework;

namespace Hotelium.Tests.Simulation
{
    [TestFixture]
    public sealed class SimulationPrimitivesTests
    {
        [Test]
        public void Clock_SpeedMappings_MatchGddDurations()
        {
            var clock = new SimulationClock(initialTotalGameMinutes: 0, SimulationSpeed.Normal1x);

            // 1x: 6 real seconds ~= 1440 ticks (within 1 tick for IEEE-754 1/240s step subtraction)
            int t1 = 0;
            for (int i = 0; i < 48; i++) t1 += clock.ConsumeRealDelta(0.125, isFrozen: false);
            Assert.That(t1, Is.InRange(1439, 1440));

            // 2x: 3 real seconds ~= 1440 ticks
            clock.ResetAccumulator();
            clock.SetSpeed(SimulationSpeed.Fast2x);
            int t2 = 0;
            for (int i = 0; i < 24; i++) t2 += clock.ConsumeRealDelta(0.125, isFrozen: false);
            Assert.That(t2, Is.InRange(1439, 1440));

            // 4x: 1.5 real seconds ~= 1440 ticks
            clock.ResetAccumulator();
            clock.SetSpeed(SimulationSpeed.VeryFast4x);
            int t4 = 0;
            for (int i = 0; i < 12; i++) t4 += clock.ConsumeRealDelta(0.125, isFrozen: false);
            Assert.That(t4, Is.InRange(1439, 1440));

            // Paused and frozen execute 0 ticks
            clock.SetSpeed(SimulationSpeed.Paused);
            Assert.That(clock.ConsumeRealDelta(0.25, isFrozen: false), Is.EqualTo(0));
            clock.SetSpeed(SimulationSpeed.VeryFast4x);
            Assert.That(clock.ConsumeRealDelta(0.25, isFrozen: true), Is.EqualTo(0));
        }

        [Test]
        public void MinHeapPriorityQueue_BreaksTiesDeterministicallyBySequence()
        {
            var pq = new MinHeapPriorityQueue<ScheduledEvent>(ScheduledEventComparer.Instance);
            pq.EnqueueWithSequence(new ScheduledEvent(100, 1, "B"), 1);
            pq.EnqueueWithSequence(new ScheduledEvent(100, 2, "C"), 2);
            pq.EnqueueWithSequence(new ScheduledEvent(50, 3, "A"), 3);
            pq.EnqueueWithSequence(new ScheduledEvent(100, 4, "D"), 4);

            var snapshot = pq.ToOrderedList();
            Assert.That(snapshot.Count, Is.EqualTo(4));
            Assert.That(pq.Count, Is.EqualTo(4), "ToOrderedList must not mutate queue.");

            Assert.That(pq.Dequeue().EventType, Is.EqualTo("A"));
            Assert.That(pq.Dequeue().EventType, Is.EqualTo("B"));
            Assert.That(pq.Dequeue().EventType, Is.EqualTo("C"));
            Assert.That(pq.Dequeue().EventType, Is.EqualTo("D"));
            Assert.That(pq.Count, Is.EqualTo(0));
        }

        [Test]
        public void Pcg32RandomStreams_DecimalSerializationRoundTripsIdentically()
        {
            var streamsA = SimulationRandomStreams.FromMasterSeed(123456UL);
            for (int i = 0; i < 50; i++)
            {
                streamsA.Demand.NextUInt32();
                streamsA.Guest.NextDouble();
                streamsA.Staff.NextInt(0, 100);
                streamsA.Maintenance.NextPoisson(3.5);
                streamsA.Event.NextDeterministicGuid();
            }

            var captured = streamsA.CaptureAll();
            Assert.That(captured.Keys, Is.EquivalentTo(new[] { "demand", "guest", "staff", "maintenance", "event" }));

            var restoredMap = new Dictionary<string, RngStreamState>(StringComparer.Ordinal);
            foreach (var kvp in captured)
            {
                string stateStr = kvp.Value.StateDecimalString;
                string incStr = kvp.Value.IncrementDecimalString;
                restoredMap[kvp.Key] = RngStreamState.FromDecimalStrings(stateStr, incStr);
            }

            var streamsB = SimulationRandomStreams.FromMasterSeed(0UL);
            streamsB.RestoreAll(restoredMap);

            for (int i = 0; i < 100; i++)
            {
                Assert.That(streamsB.Demand.NextUInt32(), Is.EqualTo(streamsA.Demand.NextUInt32()));
                Assert.That(streamsB.Guest.NextDouble(), Is.EqualTo(streamsA.Guest.NextDouble()));
                Assert.That(streamsB.Staff.NextInt(0, 100), Is.EqualTo(streamsA.Staff.NextInt(0, 100)));
                Assert.That(streamsB.Maintenance.NextPoisson(25.0), Is.EqualTo(streamsA.Maintenance.NextPoisson(25.0)));
                Assert.That(streamsB.Event.NextDeterministicGuid(), Is.EqualTo(streamsA.Event.NextDeterministicGuid()));
            }
        }

        [Test]
        public void GridNavigationService_CachesPathsAndInvalidatesOnTopologyChange()
        {
            var engine = TestHotelFactory.CreateStarterHotel(singleRooms: 1, doubleRooms: 0);
            var grid = engine.World.FloorGrid;
            var nav = new GridNavigationService();

            var reception = nav.PrimaryReception;
            nav.EnsureCacheValid(grid);
            reception = nav.PrimaryReception;
            Assert.That(reception, Is.Not.Null);
            Assert.That(nav.HasConnectedHousekeepingRoom, Is.True);
            Assert.That(nav.HasConnectedStaffRoom, Is.True);

            var unit = engine.World.Units[0];
            var guestRoom = grid.GetRoomById(unit.PlacedRoomId!.Value)!;

            Assert.That(nav.TryFindPath(grid, reception!.WorkAnchorTile, guestRoom.WorkAnchorTile, out var path1), Is.True);
            Assert.That(path1.Count, Is.GreaterThan(0));
            Assert.That(path1[path1.Count - 1], Is.EqualTo(guestRoom.WorkAnchorTile));

            // Second lookup returns cached array instance.
            Assert.That(nav.TryFindPath(grid, reception.WorkAnchorTile, guestRoom.WorkAnchorTile, out var path2), Is.True);
            Assert.That(ReferenceEquals(path1, path2), Is.True);

            // Demolish wing corridor connecting the guest room -> cache invalidates and room disconnects.
            var wingCorridor = grid.GetRoomAt(new GridCoord(2, 5))!;
            engine.DemolishRoom(wingCorridor.Id);

            Assert.That(unit.IsConnected, Is.False);
            Assert.That(unit.IsBookable, Is.False);
            Assert.That(nav.TryFindPath(grid, reception.WorkAnchorTile, guestRoom.WorkAnchorTile, out _), Is.False);
        }
    }
}
