using System;
using System.Collections.Generic;
using Hotelium.Domain.Building;
using Hotelium.Domain.Common;
using Hotelium.Domain.Properties;
using Hotelium.Domain.Rooms;
using Hotelium.Simulation;
using Hotelium.Simulation.Clock;

namespace Hotelium.Tests.Simulation
{
    internal static class TestHotelFactory
    {
        public static Hotel CreateHotel(string currencyCode = "EUR")
        {
            return new Hotel(
                new HotelId(new Guid("10000000-0000-4000-8000-000000000001")),
                new UnitExternalRef("LocalDemo", "DEMO-MUC", "MUC"),
                "Hotel Isarblick Test",
                "Deterministic test hotel",
                new AddressInfo("Teststr. 1", null, "80331", "Munich", "BY", "DE"),
                "Europe/Berlin",
                currencyCode,
                GameTime.DefaultCheckIn,
                GameTime.DefaultCheckOut,
                isTestProperty: true,
                importedAtUtc: new DateTimeOffset(2026, 12, 24, 0, 0, 0, TimeSpan.Zero));
        }

        public static List<RoomType> CreateDefaultRoomTypes(BalanceConfig config, string currencyCode = "EUR")
        {
            var types = new List<RoomType>();
            RoomArchetype[] archetypes = new[]
            {
                RoomArchetype.StandardSingle,
                RoomArchetype.StandardDouble,
                RoomArchetype.Family,
                RoomArchetype.Deluxe,
                RoomArchetype.Suite
            };

            for (int i = 0; i < archetypes.Length; i++)
            {
                RoomArchetype arch = archetypes[i];
                RoomArchetypeConfig ac = config.GetArchetypeConfig(arch);
                types.Add(new RoomType(
                    new RoomTypeId(new Guid($"20000000-0000-4000-8000-00000000000{i + 1}")),
                    new UnitExternalRef("LocalDemo", $"RT-{arch}", arch.ToString()),
                    arch.ToString().ToUpperInvariant(),
                    arch.ToString(),
                    $"Test {arch}",
                    arch,
                    ac.MaxOccupancy,
                    i + 1,
                    new RoomSizeSpec(ac.MinWidth, ac.MinHeight),
                    Money.Of(ac.CostPerTile, currencyCode),
                    Money.Of(ac.FixtureKitCost, currencyCode),
                    Money.Of(ac.BaseNightlyPrice, currencyCode),
                    ac.BaseQuality,
                    ac.UnlockTier,
                    isUnlocked: ac.UnlockTier == ProgressionTier.Tier1Startup,
                    importedUnitCount: 6));
            }

            return types;
        }

        /// <summary>
        /// Creates a compact connected starter layout (Reception + Corridor + optional HK/Staff rooms + N guest rooms).
        /// </summary>
        public static SimulationEngine CreateStarterHotel(
            int singleRooms = 2,
            int doubleRooms = 4,
            bool includeHousekeepingRoom = true,
            bool includeStaffRoom = true,
            ulong seed = 42UL,
            BalanceConfig? config = null,
            bool seedStartingCash = true,
            long? startTotalGameMinutes = null)
        {
            BalanceConfig cfg = config ?? BalanceConfig.CreateDefault();
            Hotel hotel = CreateHotel("EUR");
            var grid = new FloorGrid(cfg.DefaultGridWidth, cfg.DefaultGridHeight, new GridCoord(10, 0));
            List<RoomType> roomTypes = CreateDefaultRoomTypes(cfg, "EUR");

            var engine = SimulationEngine.CreateNew(
                hotel, grid, roomTypes, Array.Empty<Unit>(), cfg, seed,
                seedStartingCash: seedStartingCash,
                startTotalGameMinutes: startTotalGameMinutes,
                initialSpeed: SimulationSpeed.Normal1x);

            // Place corridor spine along x=10, y=0..15 and horizontal wing y=5, x=0..19.
            void MustPlace(DomainResult<PlacedRoom> r)
            {
                if (!r.IsSuccess) throw new InvalidOperationException($"Test room placement failed: {r.ErrorCode} {r.ErrorMessage}");
            }

            MustPlace(engine.PlaceRoom(
                RoomCategory.Corridor,
                new RoomRect(10, 0, 1, 16),
                Array.Empty<DoorPlacement>(),
                chargeCost: false));

            MustPlace(engine.PlaceRoom(
                RoomCategory.Corridor,
                new RoomRect(0, 5, 10, 1),
                Array.Empty<DoorPlacement>(),
                chargeCost: false));

            MustPlace(engine.PlaceRoom(
                RoomCategory.Corridor,
                new RoomRect(11, 5, 9, 1),
                Array.Empty<DoorPlacement>(),
                chargeCost: false));

            // Reception (3x3) touching corridor x=10 at (10,1)
            MustPlace(engine.PlaceRoom(
                RoomCategory.Reception,
                new RoomRect(7, 1, 3, 3),
                new[] { new DoorPlacement(new GridCoord(9, 1), new GridCoord(10, 1)) },
                chargeCost: false));

            if (includeHousekeepingRoom)
            {
                MustPlace(engine.PlaceRoom(
                    RoomCategory.HousekeepingRoom,
                    new RoomRect(11, 1, 2, 3),
                    new[] { new DoorPlacement(new GridCoord(11, 1), new GridCoord(10, 1)) },
                    chargeCost: false));
            }

            if (includeStaffRoom)
            {
                var staffRes = engine.PlaceRoom(
                    RoomCategory.StaffRoom,
                    new RoomRect(14, 2, 3, 3),
                    new[] { new DoorPlacement(new GridCoord(14, 4), new GridCoord(14, 5)) },
                    chargeCost: false);
                if (!staffRes.IsSuccess)
                {
                    throw new InvalidOperationException($"Test StaffRoom placement failed: {staffRes.ErrorMessage}");
                }
            }

            RoomType singleType = roomTypes[0];
            RoomType doubleType = roomTypes[1];

            int placedCount = 0;
            // Top row north of y=5 corridor: x=0,3,6,11,14,17 (each 3x4 at y=6..9)
            int[] xs = new[] { 0, 3, 6, 11, 14, 17 };
            int total = singleRooms + doubleRooms;
            for (int i = 0; i < total && i < xs.Length; i++)
            {
                int x = xs[i];
                RoomType rt = i < singleRooms ? singleType : doubleType;
                engine.PlaceRoom(
                    RoomCategory.GuestRoom,
                    new RoomRect(x, 6, 3, 4),
                    new[] { new DoorPlacement(new GridCoord(x + 1, 6), new GridCoord(x + 1, 5)) },
                    roomTypeId: rt.Id,
                    chargeCost: false);
                placedCount++;
            }

            // Extra row north of y=10 if more than 6 requested
            if (total > xs.Length)
            {
                engine.PlaceRoom(
                    RoomCategory.Corridor,
                    new RoomRect(0, 10, 10, 1),
                    Array.Empty<DoorPlacement>(),
                    chargeCost: false);
                engine.PlaceRoom(
                    RoomCategory.Corridor,
                    new RoomRect(11, 10, 9, 1),
                    Array.Empty<DoorPlacement>(),
                    chargeCost: false);

                for (int i = 0; placedCount < total && i < xs.Length; i++)
                {
                    int x = xs[i];
                    RoomType rt = placedCount < singleRooms ? singleType : doubleType;
                    engine.PlaceRoom(
                        RoomCategory.GuestRoom,
                        new RoomRect(x, 11, 3, 4),
                        new[] { new DoorPlacement(new GridCoord(x + 1, 11), new GridCoord(x + 1, 10)) },
                        roomTypeId: rt.Id,
                        chargeCost: false);
                    placedCount++;
                }
            }

            engine.DrainEvents();
            return engine;
        }
    }
}
