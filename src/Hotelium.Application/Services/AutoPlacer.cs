using System;
using System.Collections.Generic;
using Hotelium.Application.Queries;
using Hotelium.Domain.Building;
using Hotelium.Domain.Common;
using Hotelium.Domain.Rooms;
using Hotelium.Simulation;

namespace Hotelium.Application.Services
{
    /// <summary>
    /// Deterministic starter/auto layout packer placing Entrance spine corridor, Reception,
    /// HousekeepingRoom, StaffRoom, horizontal corridors, and all unplaced unlocked guest units
    /// with valid door adjacency and guaranteed BFS connectivity (ADR-017, FR-011).
    /// </summary>
    public static class AutoPlacer
    {
        public static AutoPlaceResultDto PlaceStarterStub(SimulationEngine engine, bool chargeCost = false)
        {
            if (engine is null) throw new ArgumentNullException(nameof(engine));

            FloorGrid grid = engine.World.FloorGrid;
            int spineX = grid.EntranceTile.X;
            int spineY = grid.EntranceTile.Y;
            var warnings = new List<string>();
            int placed = 0;

            int spineHeight = Math.Min(3, grid.Height - spineY);
            placed += EnsureCorridorSpan(engine, spineX, spineY, 1, spineHeight, chargeCost, warnings);

            if (!grid.HasRoomOfCategory(RoomCategory.Reception))
            {
                if (TryPlaceReception(engine, spineX, spineY, chargeCost, warnings))
                {
                    placed++;
                }
            }

            return new AutoPlaceResultDto
            {
                PlacedRoomsCount = placed,
                Warnings = warnings
            };
        }

        public static AutoPlaceResultDto PlaceImportedRooms(SimulationEngine engine, bool chargeCost = true)
        {
            if (engine is null) throw new ArgumentNullException(nameof(engine));

            FloorGrid grid = engine.World.FloorGrid;
            int w = grid.Width;
            int h = grid.Height;
            int spineX = grid.EntranceTile.X;
            int spineY = grid.EntranceTile.Y;

            var warnings = new List<string>();
            int placedTotal = 0;
            int placedGuest = 0;
            int skippedGuest = 0;
            int lockedSkipped = 0;

            if (spineY != 0 || h < 8 || w < 14)
            {
                warnings.Add($"Grid {w}x{h} with entrance {grid.EntranceTile} is smaller than recommended 14x8 layout.");
            }

            // 1. Entrance vertical corridor spine (y = 0..2).
            int row1Y = Math.Min(spineY + 3, h - 1);
            placedTotal += EnsureCorridorSpan(engine, spineX, spineY, 1, row1Y - spineY, chargeCost, warnings);

            // 2. Main horizontal corridor row (y = 3 across full width).
            placedTotal += EnsureCorridorSpan(engine, 0, row1Y, w, 1, chargeCost, warnings);

            // 3. Reception (3x3) adjacent to entrance spine.
            if (!grid.HasRoomOfCategory(RoomCategory.Reception))
            {
                if (TryPlaceReception(engine, spineX, spineY, chargeCost, warnings))
                {
                    placedTotal++;
                }
            }

            // 4. HousekeepingRoom (2x3) adjacent to left side of entrance spine.
            if (!grid.HasRoomOfCategory(RoomCategory.HousekeepingRoom))
            {
                if (TryPlaceServiceRoom(
                    engine,
                    RoomCategory.HousekeepingRoom,
                    new RoomRect(spineX - 2, spineY, 2, 3),
                    new[] { new DoorPlacement(new GridCoord(spineX - 1, spineY + 1), new GridCoord(spineX, spineY + 1)) },
                    new RoomRect(spineX + 4, spineY, 2, 3),
                    new[] { new DoorPlacement(new GridCoord(spineX + 4, row1Y - 1), new GridCoord(spineX + 4, row1Y)) },
                    chargeCost,
                    warnings))
                {
                    placedTotal++;
                }
            }

            // 5. StaffRoom (3x3) facing main horizontal corridor.
            if (!grid.HasRoomOfCategory(RoomCategory.StaffRoom))
            {
                if (TryPlaceServiceRoom(
                    engine,
                    RoomCategory.StaffRoom,
                    new RoomRect(spineX - 5, spineY, 3, 3),
                    new[] { new DoorPlacement(new GridCoord(spineX - 4, row1Y - 1), new GridCoord(spineX - 4, row1Y)) },
                    new RoomRect(spineX + 6, spineY, 3, 3),
                    new[] { new DoorPlacement(new GridCoord(spineX + 7, row1Y - 1), new GridCoord(spineX + 7, row1Y)) },
                    chargeCost,
                    warnings))
                {
                    placedTotal++;
                }
            }

            // 6. Gather unplaced units in deterministic order (UnitNumber, then Id).
            var unplacedUnlocked = new List<(Unit Unit, RoomType RoomType)>();
            var sortedUnits = new List<Unit>(engine.World.Units);
            sortedUnits.Sort((a, b) =>
            {
                int cmp = string.Compare(a.UnitNumber, b.UnitNumber, StringComparison.Ordinal);
                return cmp != 0 ? cmp : a.Id.CompareTo(b.Id);
            });

            for (int i = 0; i < sortedUnits.Count; i++)
            {
                Unit u = sortedUnits[i];
                if (u.PlacedRoomId.HasValue)
                {
                    continue;
                }

                RoomType? rt = engine.World.GetRoomType(u.RoomTypeId);
                if (rt == null)
                {
                    skippedGuest++;
                    continue;
                }

                if (!rt.IsUnlocked)
                {
                    lockedSkipped++;
                    continue;
                }

                unplacedUnlocked.Add((u, rt));
            }

            // Track units still waiting to be placed.
            var remaining = new List<RoomType>(unplacedUnlocked.Count);
            for (int i = 0; i < unplacedUnlocked.Count; i++)
            {
                remaining.Add(unplacedUnlocked[i].RoomType);
            }

            // Band A (y = spineY..row1Y-1, height 3): rotated 4x3 guest room slots on right and left wings.
            int bandAHeight = row1Y - spineY;
            if (bandAHeight >= 3)
            {
                // Right wing starting past Reception (spineX + 4)
                placedGuest += TryFillHorizontalBandRange(
                    engine, remaining, spineX + 4, w, spineY, bandAHeight, doorOnTop: true, doorCorridorY: row1Y,
                    chargeCost, warnings);
                // Left wing before StaffRoom (0..spineX-5)
                placedGuest += TryFillHorizontalBandRange(
                    engine, remaining, 0, Math.Max(0, spineX - 5), spineY, bandAHeight, doorOnTop: true, doorCorridorY: row1Y,
                    chargeCost, warnings);
            }

            // Band B (y = row1Y+1..row1Y+4, height 4): split around spineX so Band C+ can always connect upward.
            int bandBY = row1Y + 1;
            int bandBHeight = Math.Min(4, h - bandBY);
            if (remaining.Count > 0 && bandBHeight >= 3)
            {
                placedGuest += TryFillHorizontalBandRange(
                    engine, remaining, 0, spineX, bandBY, bandBHeight, doorOnTop: false, doorCorridorY: row1Y,
                    chargeCost, warnings);
                placedGuest += TryFillHorizontalBandRange(
                    engine, remaining, spineX + 1, w, bandBY, bandBHeight, doorOnTop: false, doorCorridorY: row1Y,
                    chargeCost, warnings);
            }

            // Band C+ (dynamically allocated horizontal corridors for remaining rooms and expanded grids).
            int nextCorridorY = bandBY + bandBHeight;
            int prevCorridorY = row1Y;
            while (remaining.Count > 0 && nextCorridorY + 3 < h)
            {
                int bandY = nextCorridorY + 1;
                int availableHeight = h - bandY;
                int desiredHeight = ComputeBandHeightForRemaining(remaining, availableHeight);
                if (desiredHeight < 3)
                {
                    break;
                }

                // Connect vertical spine corridor between prevCorridorY and nextCorridorY.
                int spineGapHeight = nextCorridorY - (prevCorridorY + 1);
                if (spineGapHeight > 0)
                {
                    placedTotal += EnsureCorridorSpan(engine, spineX, prevCorridorY + 1, 1, spineGapHeight, chargeCost, warnings);
                }

                placedTotal += EnsureCorridorSpan(engine, 0, nextCorridorY, w, 1, chargeCost, warnings);

                // Keep spineX open only if another band can still fit above this one.
                int afterBandCorridorY = bandY + desiredHeight;
                bool reserveSpine = afterBandCorridorY + 3 < h;

                int addedThisBand;
                if (reserveSpine)
                {
                    addedThisBand = TryFillHorizontalBandRange(
                        engine, remaining, 0, spineX, bandY, desiredHeight, doorOnTop: false, doorCorridorY: nextCorridorY,
                        chargeCost, warnings);
                    addedThisBand += TryFillHorizontalBandRange(
                        engine, remaining, spineX + 1, w, bandY, desiredHeight, doorOnTop: false, doorCorridorY: nextCorridorY,
                        chargeCost, warnings);
                }
                else
                {
                    addedThisBand = TryFillHorizontalBandRange(
                        engine, remaining, 0, w, bandY, desiredHeight, doorOnTop: false, doorCorridorY: nextCorridorY,
                        chargeCost, warnings);
                }

                placedGuest += addedThisBand;
                if (addedThisBand == 0)
                {
                    break;
                }

                prevCorridorY = nextCorridorY;
                nextCorridorY = afterBandCorridorY;
            }

            placedTotal += placedGuest;
            skippedGuest += remaining.Count;

            if (remaining.Count > 0)
            {
                warnings.Add($"{remaining.Count} unlocked guest unit(s) could not be placed due to space or budget limits.");
            }

            return new AutoPlaceResultDto
            {
                PlacedRoomsCount = placedTotal,
                PlacedGuestRoomsCount = placedGuest,
                SkippedGuestRoomsCount = skippedGuest,
                LockedGuestRoomsSkippedCount = lockedSkipped,
                Warnings = warnings
            };
        }

        private static bool TryPlaceReception(
            SimulationEngine engine,
            int spineX,
            int spineY,
            bool chargeCost,
            List<string> warnings)
        {
            FloorGrid grid = engine.World.FloorGrid;
            RoomSizeSpec minSize = new RoomSizeSpec(3, 3);

            // Preferred: right side of entrance spine.
            var rightBounds = new RoomRect(spineX + 1, spineY, 3, 3);
            var rightDoors = new[] { new DoorPlacement(new GridCoord(spineX + 1, spineY + 1), new GridCoord(spineX, spineY + 1)) };
            if (grid.ValidatePlacement(RoomCategory.Reception, rightBounds, minSize, rightDoors).IsSuccess)
            {
                var placed = engine.PlaceRoom(RoomCategory.Reception, rightBounds, rightDoors, chargeCost: chargeCost);
                if (placed.IsSuccess) return true;
                warnings.Add($"Reception placement failed: {placed.ErrorMessage}");
                return false;
            }

            // Fallback: left side of entrance spine.
            var leftBounds = new RoomRect(spineX - 3, spineY, 3, 3);
            var leftDoors = new[] { new DoorPlacement(new GridCoord(spineX - 1, spineY + 1), new GridCoord(spineX, spineY + 1)) };
            if (grid.ValidatePlacement(RoomCategory.Reception, leftBounds, minSize, leftDoors).IsSuccess)
            {
                var placed = engine.PlaceRoom(RoomCategory.Reception, leftBounds, leftDoors, chargeCost: chargeCost);
                if (placed.IsSuccess) return true;
                warnings.Add($"Reception placement failed: {placed.ErrorMessage}");
                return false;
            }

            warnings.Add("Could not find a free slot for Reception.");
            return false;
        }

        private static bool TryPlaceServiceRoom(
            SimulationEngine engine,
            RoomCategory category,
            RoomRect preferred,
            DoorPlacement[] preferredDoors,
            RoomRect fallback,
            DoorPlacement[] fallbackDoors,
            bool chargeCost,
            List<string> warnings)
        {
            FloorGrid grid = engine.World.FloorGrid;
            RoomCategoryCostConfig catCfg = engine.Config.GetCategoryCostConfig(category);
            var minSize = new RoomSizeSpec(catCfg.MinWidth, catCfg.MinHeight);

            if (grid.ValidatePlacement(category, preferred, minSize, preferredDoors).IsSuccess)
            {
                var placed = engine.PlaceRoom(category, preferred, preferredDoors, chargeCost: chargeCost);
                if (placed.IsSuccess) return true;
                warnings.Add($"{category} placement failed: {placed.ErrorMessage}");
                return false;
            }

            if (grid.ValidatePlacement(category, fallback, minSize, fallbackDoors).IsSuccess)
            {
                var placed = engine.PlaceRoom(category, fallback, fallbackDoors, chargeCost: chargeCost);
                if (placed.IsSuccess) return true;
                warnings.Add($"{category} placement failed: {placed.ErrorMessage}");
                return false;
            }

            warnings.Add($"Could not find a free slot for {category}.");
            return false;
        }

        private static int EnsureCorridorSpan(
            SimulationEngine engine,
            int startX,
            int startY,
            int width,
            int height,
            bool chargeCost,
            List<string> warnings)
        {
            FloorGrid grid = engine.World.FloorGrid;
            int placedCount = 0;

            for (int y = startY; y < startY + height && y < grid.Height; y++)
            {
                if (y < 0) continue;
                int runStart = -1;
                for (int x = startX; x <= startX + width; x++)
                {
                    bool needsCorridor = x < startX + width &&
                                         x >= 0 &&
                                         x < grid.Width &&
                                         grid.GetRoomAt(new GridCoord(x, y)) == null;

                    if (needsCorridor)
                    {
                        if (runStart < 0) runStart = x;
                    }
                    else if (runStart >= 0)
                    {
                        int runWidth = x - runStart;
                        var rect = new RoomRect(runStart, y, runWidth, 1);
                        var res = engine.PlaceRoom(RoomCategory.Corridor, rect, Array.Empty<DoorPlacement>(), chargeCost: chargeCost);
                        if (res.IsSuccess)
                        {
                            placedCount++;
                        }
                        else
                        {
                            warnings.Add($"Corridor {rect} failed: {res.ErrorMessage}");
                        }

                        runStart = -1;
                    }
                }
            }

            return placedCount;
        }

        private static int TryFillHorizontalBandRange(
            SimulationEngine engine,
            List<RoomType> remaining,
            int xStart,
            int xEndExclusive,
            int bandY,
            int bandHeight,
            bool doorOnTop,
            int doorCorridorY,
            bool chargeCost,
            List<string> warnings)
        {
            FloorGrid grid = engine.World.FloorGrid;
            int placed = 0;
            int cursorX = xStart;

            while (cursorX < xEndExclusive && remaining.Count > 0)
            {
                int availWidth = xEndExclusive - cursorX;
                int chosenIndex = -1;
                int chosenW = 0;
                int chosenH = 0;

                for (int i = 0; i < remaining.Count; i++)
                {
                    RoomType rt = remaining[i];
                    if (TryChooseOrientation(rt.MinSize, availWidth, bandHeight, out int rw, out int rh))
                    {
                        // Check tiles are clear before committing.
                        var candidateRect = new RoomRect(cursorX, bandY, rw, rh);
                        if (AreAllTilesFree(grid, candidateRect))
                        {
                            chosenIndex = i;
                            chosenW = rw;
                            chosenH = rh;
                            break;
                        }
                    }
                }

                if (chosenIndex < 0)
                {
                    cursorX++;
                    continue;
                }

                RoomType chosenType = remaining[chosenIndex];
                var bounds = new RoomRect(cursorX, bandY, chosenW, chosenH);
                int doorX = cursorX + (chosenW / 2);
                int doorEdgeY = doorOnTop ? (bounds.Top - 1) : bounds.Y;
                var doors = new[]
                {
                    new DoorPlacement(new GridCoord(doorX, doorEdgeY), new GridCoord(doorX, doorCorridorY))
                };

                var result = engine.PlaceRoom(
                    RoomCategory.GuestRoom,
                    bounds,
                    doors,
                    roomTypeId: chosenType.Id,
                    chargeCost: chargeCost);

                if (result.IsSuccess)
                {
                    remaining.RemoveAt(chosenIndex);
                    placed++;
                    cursorX += chosenW;
                }
                else
                {
                    if (result.ErrorCode == "INSUFFICIENT_FUNDS")
                    {
                        warnings.Add($"Stopped auto-placement: {result.ErrorMessage}");
                        return placed;
                    }

                    cursorX++;
                }
            }

            return placed;
        }

        private static bool TryChooseOrientation(RoomSizeSpec minSize, int maxW, int maxH, out int chosenW, out int chosenH)
        {
            // Prefer natural orientation when it fits.
            if (minSize.Width <= maxW && minSize.Height <= maxH)
            {
                chosenW = minSize.Width;
                chosenH = minSize.Height;
                return true;
            }

            // Otherwise support 90-degree rotation.
            if (minSize.Height <= maxW && minSize.Width <= maxH)
            {
                chosenW = minSize.Height;
                chosenH = minSize.Width;
                return true;
            }

            chosenW = 0;
            chosenH = 0;
            return false;
        }

        private static bool AreAllTilesFree(FloorGrid grid, RoomRect rect)
        {
            if (!rect.IsWithinBounds(grid.Width, grid.Height))
            {
                return false;
            }

            foreach (GridCoord tile in rect.EnumerateTiles())
            {
                if (grid.GetRoomAt(tile) != null)
                {
                    return false;
                }
            }

            return true;
        }

        private static int ComputeBandHeightForRemaining(List<RoomType> remaining, int maxAvailableHeight)
        {
            int maxNeeded = 0;
            for (int i = 0; i < remaining.Count; i++)
            {
                int minDim = Math.Min(remaining[i].MinSize.Width, remaining[i].MinSize.Height);
                int natH = remaining[i].MinSize.Height;
                int h = natH <= maxAvailableHeight ? natH : minDim;
                if (h <= maxAvailableHeight && h > maxNeeded)
                {
                    maxNeeded = h;
                }
            }

            return maxNeeded;
        }
    }
}
