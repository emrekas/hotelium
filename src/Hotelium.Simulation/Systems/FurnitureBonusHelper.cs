using System;
using System.Collections.Generic;
using Hotelium.Domain.Building;
using Hotelium.Domain.Common;
using Hotelium.Domain.Rooms;
using Hotelium.Simulation.State;

namespace Hotelium.Simulation.Systems
{
    public readonly struct RoomFurnitureBonuses
    {
        public readonly float ComfortBonus;
        public readonly float PrestigeBonus;
        public readonly float RateBonusPct;
        public readonly float CheckInSpeedBonusPct;
        public readonly float CleanSpeedBonusPct;
        public readonly float RepairSpeedBonusPct;
        public readonly float MoraleRecoveryBonusPct;
        public readonly float FatigueRecoveryBonusPct;

        public RoomFurnitureBonuses(
            float comfortBonus,
            float prestigeBonus,
            float rateBonusPct,
            float checkInSpeedBonusPct,
            float cleanSpeedBonusPct,
            float repairSpeedBonusPct,
            float moraleRecoveryBonusPct,
            float fatigueRecoveryBonusPct)
        {
            ComfortBonus = comfortBonus;
            PrestigeBonus = prestigeBonus;
            RateBonusPct = rateBonusPct;
            CheckInSpeedBonusPct = checkInSpeedBonusPct;
            CleanSpeedBonusPct = cleanSpeedBonusPct;
            RepairSpeedBonusPct = repairSpeedBonusPct;
            MoraleRecoveryBonusPct = moraleRecoveryBonusPct;
            FatigueRecoveryBonusPct = fatigueRecoveryBonusPct;
        }
    }

    /// <summary>
    /// Computes deterministic gameplay bonuses from furniture/equipment installed in placed rooms.
    /// Zero bonus when no items are installed, preserving baseline balance and test hashes.
    /// </summary>
    public static class FurnitureBonusHelper
    {
        public static RoomFurnitureBonuses SumRoomBonuses(PlacedRoom? room, BalanceConfig cfg)
        {
            if (room == null || room.InstalledFurnitureKeys.Count == 0)
            {
                return default;
            }

            float comfort = 0f;
            float prestige = 0f;
            float ratePct = 0f;
            float checkInPct = 0f;
            float cleanPct = 0f;
            float repairPct = 0f;
            float moralePct = 0f;
            float fatiguePct = 0f;

            IReadOnlyList<string> keys = room.InstalledFurnitureKeys;
            for (int i = 0; i < keys.Count; i++)
            {
                FurnitureItemDefinition? item = cfg.GetFurnitureItem(keys[i]);
                if (item == null) continue;
                comfort += item.ComfortBonus;
                prestige += item.PrestigeBonus;
                ratePct += item.RateBonusPct;
                checkInPct += item.CheckInSpeedBonusPct;
                cleanPct += item.CleanSpeedBonusPct;
                repairPct += item.RepairSpeedBonusPct;
                moralePct += item.MoraleRecoveryBonusPct;
                fatiguePct += item.FatigueRecoveryBonusPct;
            }

            return new RoomFurnitureBonuses(
                comfort, prestige, ratePct, checkInPct, cleanPct, repairPct, moralePct, fatiguePct);
        }

        public static float GetCheckInSpeedMultiplier(SimulationWorld world, BalanceConfig cfg)
        {
            float bonusPct = SumCategoryBonus(world.FloorGrid, RoomCategory.Reception, cfg, item => item.CheckInSpeedBonusPct, requireConnectedToEntrance: true);
            return 1f + (bonusPct / 100f);
        }

        public static float GetCleaningSpeedMultiplier(SimulationWorld world, BalanceConfig cfg)
        {
            float bonusPct = SumCategoryBonus(world.FloorGrid, RoomCategory.HousekeepingRoom, cfg, item => item.CleanSpeedBonusPct, requireConnectedToReception: true);
            return 1f + (bonusPct / 100f);
        }

        public static float GetRepairSpeedMultiplier(SimulationWorld world, BalanceConfig cfg)
        {
            float bonusPct = SumCategoryBonus(world.FloorGrid, RoomCategory.StaffRoom, cfg, item => item.RepairSpeedBonusPct, requireConnectedToReception: true);
            return 1f + (bonusPct / 100f);
        }

        public static (float FatigueMultiplier, float MoraleMultiplier) GetStaffRecoveryMultipliers(SimulationWorld world, BalanceConfig cfg)
        {
            float fatiguePct = 0f;
            float moralePct = 0f;
            IReadOnlyList<PlacedRoom> rooms = world.FloorGrid.Rooms;
            for (int i = 0; i < rooms.Count; i++)
            {
                PlacedRoom room = rooms[i];
                if (room.Category != RoomCategory.StaffRoom || !room.IsConnectedToReception) continue;
                IReadOnlyList<string> keys = room.InstalledFurnitureKeys;
                for (int k = 0; k < keys.Count; k++)
                {
                    FurnitureItemDefinition? item = cfg.GetFurnitureItem(keys[k]);
                    if (item == null) continue;
                    fatiguePct += item.FatigueRecoveryBonusPct;
                    moralePct += item.MoraleRecoveryBonusPct;
                }
            }

            return (1f + (fatiguePct / 100f), 1f + (moralePct / 100f));
        }

        public static float GetAverageRateBonusPctForRoomType(SimulationWorld world, RoomTypeId roomTypeId, BalanceConfig cfg)
        {
            int roomCount = 0;
            float sumRatePct = 0f;
            IReadOnlyList<PlacedRoom> rooms = world.FloorGrid.Rooms;
            for (int i = 0; i < rooms.Count; i++)
            {
                PlacedRoom room = rooms[i];
                if (room.Category != RoomCategory.GuestRoom || room.RoomTypeId != roomTypeId || !room.IsConnectedToReception)
                {
                    continue;
                }

                roomCount++;
                sumRatePct += SumRoomBonuses(room, cfg).RateBonusPct;
            }

            return roomCount > 0 ? sumRatePct / roomCount : 0f;
        }

        public static float ComputeRoomQualityScore(PlacedRoom? room, RoomType? roomType, BalanceConfig cfg)
        {
            float baseQuality = roomType != null ? roomType.BaseQuality : 50f;
            if (room == null)
            {
                return Clamp(baseQuality, 10f, 100f);
            }

            RoomFurnitureBonuses b = SumRoomBonuses(room, cfg);
            float score = baseQuality + b.ComfortBonus + (b.PrestigeBonus * 0.6f);
            return Clamp(score, 10f, 100f);
        }

        public static int ComputeRoomQualityStars(float qualityScore)
        {
            int stars = (int)Math.Ceiling(qualityScore / 20f);
            if (stars < 1) return 1;
            if (stars > 5) return 5;
            return stars;
        }

        public static int CountTotalInstalledFurniture(FloorGrid grid)
        {
            int total = 0;
            IReadOnlyList<PlacedRoom> rooms = grid.Rooms;
            for (int i = 0; i < rooms.Count; i++)
            {
                total += rooms[i].InstalledFurnitureKeys.Count;
            }

            return total;
        }

        private static float SumCategoryBonus(
            FloorGrid grid,
            RoomCategory category,
            BalanceConfig cfg,
            Func<FurnitureItemDefinition, float> selector,
            bool requireConnectedToEntrance = false,
            bool requireConnectedToReception = false)
        {
            float total = 0f;
            IReadOnlyList<PlacedRoom> rooms = grid.Rooms;
            for (int i = 0; i < rooms.Count; i++)
            {
                PlacedRoom room = rooms[i];
                if (room.Category != category) continue;
                if (requireConnectedToEntrance && !room.IsConnectedToEntrance) continue;
                if (requireConnectedToReception && !room.IsConnectedToReception) continue;
                IReadOnlyList<string> keys = room.InstalledFurnitureKeys;
                for (int k = 0; k < keys.Count; k++)
                {
                    FurnitureItemDefinition? item = cfg.GetFurnitureItem(keys[k]);
                    if (item != null)
                    {
                        total += selector(item);
                    }
                }
            }

            return total;
        }

        private static float Clamp(float value, float min, float max)
        {
            if (value < min) return min;
            if (value > max) return max;
            return value;
        }
    }
}
