using System;
using Hotelium.Domain.Building;
using Hotelium.Domain.Common;
using NUnit.Framework;

namespace Hotelium.Tests.Domain
{
    [TestFixture]
    public sealed class FloorGridTests
    {
        private static readonly Money ZeroEur = Money.Zero("EUR");

        [Test]
        public void PlaceRoom_OutOfBoundsOrTooSmallOrOverlapping_FailsInv04()
        {
            var grid = new FloorGrid(20, 16, new GridCoord(10, 0));

            DomainResult<PlacedRoom> outOfBounds = grid.PlaceRoom(
                PlacedRoomId.New(),
                RoomCategory.Corridor,
                new RoomRect(19, 15, 2, 2),
                new RoomSizeSpec(1, 1),
                Array.Empty<DoorPlacement>(),
                ZeroEur);
            Assert.IsFalse(outOfBounds.IsSuccess);
            Assert.AreEqual("BUILD_OUT_OF_BOUNDS", outOfBounds.ErrorCode);

            DomainResult<PlacedRoom> tooSmall = grid.PlaceRoom(
                PlacedRoomId.New(),
                RoomCategory.Reception,
                new RoomRect(9, 1, 2, 3),
                new RoomSizeSpec(3, 3),
                new[] { new DoorPlacement(new GridCoord(10, 1), new GridCoord(10, 0)) },
                ZeroEur);
            Assert.IsFalse(tooSmall.IsSuccess);
            Assert.AreEqual("BUILD_TOO_SMALL", tooSmall.ErrorCode);

            // Valid reception at entrance.
            DomainResult<PlacedRoom> reception = grid.PlaceRoom(
                PlacedRoomId.New(),
                RoomCategory.Reception,
                new RoomRect(9, 1, 3, 3),
                new RoomSizeSpec(3, 3),
                new[] { new DoorPlacement(new GridCoord(10, 1), new GridCoord(10, 0)) },
                Money.Of(2280m, "EUR"));
            Assert.IsTrue(reception.IsSuccess);

            // Overlap rejected.
            DomainResult<PlacedRoom> overlap = grid.PlaceRoom(
                PlacedRoomId.New(),
                RoomCategory.Corridor,
                new RoomRect(10, 2, 2, 2),
                new RoomSizeSpec(1, 1),
                Array.Empty<DoorPlacement>(),
                ZeroEur);
            Assert.IsFalse(overlap.IsSuccess);
            Assert.AreEqual("BUILD_OVERLAP", overlap.ErrorCode);
        }

        [Test]
        public void PlaceRoom_GuestRoomSupportsRotatedMinSizeAndRequiresCorridorDoor_Inv05()
        {
            var grid = new FloorGrid(20, 16, new GridCoord(10, 0));
            var recId = PlacedRoomId.New();
            Assert.IsTrue(grid.PlaceRoom(
                recId,
                RoomCategory.Reception,
                new RoomRect(9, 1, 3, 3),
                new RoomSizeSpec(3, 3),
                new[]
                {
                    new DoorPlacement(new GridCoord(10, 1), new GridCoord(10, 0)),
                    new DoorPlacement(new GridCoord(10, 3), new GridCoord(10, 4))
                },
                Money.Of(2280m, "EUR")).IsSuccess);

            var roomTypeId = RoomTypeId.New();

            // Missing door fails.
            DomainResult<PlacedRoom> noDoor = grid.PlaceRoom(
                PlacedRoomId.New(),
                RoomCategory.GuestRoom,
                new RoomRect(6, 5, 4, 3), // rotated 3x4!
                new RoomSizeSpec(3, 4),
                Array.Empty<DoorPlacement>(),
                Money.Of(4200m, "EUR"),
                roomTypeId,
                UnitId.New());
            Assert.IsFalse(noDoor.IsSuccess);
            Assert.AreEqual("BUILD_DOOR_REQUIRED", noDoor.ErrorCode);

            // Corridor linking from Reception north door (10,4) leftwards to (6,4).
            var corridorId = PlacedRoomId.New();
            Assert.IsTrue(grid.PlaceRoom(
                corridorId,
                RoomCategory.Corridor,
                new RoomRect(6, 4, 5, 1),
                new RoomSizeSpec(1, 1),
                Array.Empty<DoorPlacement>(),
                Money.Of(300m, "EUR")).IsSuccess);

            // Rotated 4x3 guest room facing corridor (9,4).
            var guestRoomId = PlacedRoomId.New();
            DomainResult<PlacedRoom> placed = grid.PlaceRoom(
                guestRoomId,
                RoomCategory.GuestRoom,
                new RoomRect(6, 5, 4, 3),
                new RoomSizeSpec(3, 4),
                new[] { new DoorPlacement(new GridCoord(9, 5), new GridCoord(9, 4)) },
                Money.Of(4200m, "EUR"),
                roomTypeId,
                UnitId.New());

            Assert.IsTrue(placed.IsSuccess);
            Assert.IsTrue(placed.Value!.IsConnectedToEntrance);
            Assert.IsTrue(placed.Value.IsConnectedToReception);

            // Demolishing corridor disconnects the guest room immediately (FR-013).
            int prevVersion = grid.TopologyVersion;
            Assert.IsTrue(grid.DemolishRoom(corridorId).IsSuccess);
            Assert.Greater(grid.TopologyVersion, prevVersion);
            Assert.IsFalse(grid.GetRoomById(guestRoomId)!.IsConnectedToReception);

            // Re-placing corridor restores connectivity.
            Assert.IsTrue(grid.PlaceRoom(
                PlacedRoomId.New(),
                RoomCategory.Corridor,
                new RoomRect(6, 4, 5, 1),
                new RoomSizeSpec(1, 1),
                Array.Empty<DoorPlacement>(),
                Money.Of(300m, "EUR")).IsSuccess);
            Assert.IsTrue(grid.GetRoomById(guestRoomId)!.IsConnectedToReception);
        }

        [Test]
        public void DemolishRoom_OccupiedRoom_RejectedInv07()
        {
            var grid = new FloorGrid(20, 16, new GridCoord(10, 0));
            var recId = PlacedRoomId.New();
            grid.PlaceRoom(
                recId,
                RoomCategory.Reception,
                new RoomRect(9, 1, 3, 3),
                new RoomSizeSpec(3, 3),
                new[] { new DoorPlacement(new GridCoord(10, 1), new GridCoord(10, 0)) },
                Money.Of(2280m, "EUR"));

            DomainResult<PlacedRoom> result = grid.DemolishRoom(recId, isLinkedUnitOccupied: true);
            Assert.IsFalse(result.IsSuccess);
            Assert.AreEqual("DEMOLISH_OCCUPIED", result.ErrorCode);
            Assert.IsNotNull(grid.GetRoomById(recId));
        }

        [Test]
        public void PlaceRoom_DoorOnlyFacingEmptyTile_RejectedInv05()
        {
            var grid = new FloorGrid(20, 16, new GridCoord(10, 0));
            DomainResult<PlacedRoom> result = grid.PlaceRoom(
                PlacedRoomId.New(),
                RoomCategory.Reception,
                new RoomRect(1, 1, 3, 3),
                new RoomSizeSpec(3, 3),
                new[] { new DoorPlacement(new GridCoord(2, 1), new GridCoord(2, 0)) },
                Money.Of(2280m, "EUR"));

            Assert.IsFalse(result.IsSuccess);
            Assert.AreEqual("BUILD_DOOR_INVALID_TARGET", result.ErrorCode);
        }

        [Test]
        public void Expand_IncreasesDimensionsAndTopologyVersion()
        {
            var grid = new FloorGrid(20, 16, new GridCoord(10, 0));
            int v0 = grid.TopologyVersion;

            grid.Expand(8, 4);

            Assert.AreEqual(28, grid.Width);
            Assert.AreEqual(20, grid.Height);
            Assert.AreEqual(1, grid.ExpansionCount);
            Assert.AreEqual(v0 + 1, grid.TopologyVersion);
        }
    }
}
