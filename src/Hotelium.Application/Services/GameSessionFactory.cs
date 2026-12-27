using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;
using Hotelium.Application.Abstractions;
using Hotelium.Domain.Building;
using Hotelium.Domain.Common;
using Hotelium.Domain.Properties;
using Hotelium.Domain.Rooms;
using Hotelium.Simulation;
using Hotelium.Simulation.Clock;
using Hotelium.Simulation.State;

namespace Hotelium.Application.Services
{
    /// <summary>
    /// Builds a fresh deterministic <see cref="SimulationEngine"/> from an imported <see cref="PropertySnapshot"/>
    /// or restores one from a persisted <see cref="GameSavePayload"/>.
    /// </summary>
    public static class GameSessionFactory
    {
        public static SimulationEngine CreateFromSnapshot(
            PropertySnapshot snapshot,
            BalanceConfig config,
            ulong seed,
            PropertyStartMode startMode,
            SimulationSpeed initialSpeed = SimulationSpeed.Normal1x,
            bool includeStarterTeam = true,
            bool seedOpeningArrivals = true,
            DifficultyPreset difficulty = DifficultyPreset.Normal)
        {
            if (snapshot is null) throw new ArgumentNullException(nameof(snapshot));
            if (config is null) throw new ArgumentNullException(nameof(config));

            string currency = Money.NormalizeCurrencyCode(
                string.IsNullOrWhiteSpace(snapshot.CurrencyCode) ? "EUR" : snapshot.CurrencyCode);

            var hotelId = HotelId.From(CreateDeterministicGuid($"hotel|{snapshot.ProviderName}|{snapshot.ExternalPropertyId}|{seed}"));
            var hotelExtRef = new UnitExternalRef(snapshot.ProviderName, snapshot.ExternalPropertyId, snapshot.ExternalCode);

            int checkInMin = ClampMinuteOfDay(snapshot.CheckInMinuteOfDay, config.DefaultCheckInMinuteOfDay);
            int checkOutMin = ClampMinuteOfDay(snapshot.CheckOutMinuteOfDay, config.DefaultCheckOutMinuteOfDay);

            var hotel = new Hotel(
                hotelId,
                hotelExtRef,
                snapshot.Name,
                snapshot.Description,
                (snapshot.Location ?? new AddressSnapshot()).ToDomain(),
                snapshot.TimeZone,
                currency,
                new GameTime(checkInMin),
                new GameTime(checkOutMin),
                snapshot.IsTestProperty,
                snapshot.ImportedAtUtc,
                startMode,
                difficulty);

            var grid = new FloorGrid(
                config.DefaultGridWidth,
                config.DefaultGridHeight,
                new GridCoord(config.DefaultEntranceX, config.DefaultEntranceY));

            // Map imported RoomTypes (fallback cleanly when Apaleo rate is null — R-03).
            var roomTypes = new List<RoomType>(snapshot.RoomTypes.Count);
            var roomTypeIdByExternal = new Dictionary<string, RoomTypeId>(StringComparer.Ordinal);
            var fallbackRoomType = (RoomType?)null;

            for (int i = 0; i < snapshot.RoomTypes.Count; i++)
            {
                RoomTypeSnapshot rtSnap = snapshot.RoomTypes[i];
                RoomArchetypeConfig archCfg = config.GetArchetypeConfig(rtSnap.SuggestedArchetype);
                var rtId = RoomTypeId.From(CreateDeterministicGuid(
                    $"rt|{snapshot.ProviderName}|{snapshot.ExternalPropertyId}|{rtSnap.ExternalId}|{seed}"));

                decimal baseNightly = rtSnap.BasePriceAmount.HasValue && rtSnap.BasePriceAmount.Value > 0m
                    ? rtSnap.BasePriceAmount.Value
                    : archCfg.BaseNightlyPrice;

                bool isUnlocked = (int)archCfg.UnlockTier <= (int)ProgressionTier.Tier1Startup;
                string code = string.IsNullOrWhiteSpace(rtSnap.Code) ? $"RT{i + 1}" : rtSnap.Code;
                string name = string.IsNullOrWhiteSpace(rtSnap.Name) ? code : rtSnap.Name;

                var rt = new RoomType(
                    rtId,
                    new UnitExternalRef(snapshot.ProviderName, rtSnap.ExternalId, code),
                    code,
                    name,
                    rtSnap.Description,
                    rtSnap.SuggestedArchetype,
                    Math.Max(1, rtSnap.MaxPersons > 0 ? rtSnap.MaxPersons : archCfg.MaxOccupancy),
                    rtSnap.Rank,
                    new RoomSizeSpec(archCfg.MinWidth, archCfg.MinHeight),
                    Money.Of(archCfg.CostPerTile, currency),
                    Money.Of(archCfg.FixtureKitCost, currency),
                    Money.Of(baseNightly, currency),
                    archCfg.BaseQuality,
                    archCfg.UnlockTier,
                    isUnlocked,
                    Math.Max(0, rtSnap.MemberCount),
                    rtSnap.AttributeTags);

                roomTypes.Add(rt);
                if (!string.IsNullOrWhiteSpace(rtSnap.ExternalId))
                {
                    roomTypeIdByExternal[rtSnap.ExternalId] = rtId;
                }

                if (fallbackRoomType == null)
                {
                    fallbackRoomType = rt;
                }
            }

            // Ensure at least one default RoomType exists if an imported property has zero room types.
            if (roomTypes.Count == 0)
            {
                RoomArchetypeConfig archCfg = config.GetArchetypeConfig(RoomArchetype.StandardDouble);
                var defaultRt = new RoomType(
                    RoomTypeId.From(CreateDeterministicGuid($"rt|{snapshot.ProviderName}|{snapshot.ExternalPropertyId}|DEFAULT|{seed}")),
                    null,
                    "DBL",
                    "Standard Double",
                    "Default room type",
                    RoomArchetype.StandardDouble,
                    archCfg.MaxOccupancy,
                    1,
                    new RoomSizeSpec(archCfg.MinWidth, archCfg.MinHeight),
                    Money.Of(archCfg.CostPerTile, currency),
                    Money.Of(archCfg.FixtureKitCost, currency),
                    Money.Of(archCfg.BaseNightlyPrice, currency),
                    archCfg.BaseQuality,
                    ProgressionTier.Tier1Startup,
                    true,
                    0);
                roomTypes.Add(defaultRt);
                fallbackRoomType = defaultRt;
            }

            // Map imported physical Units.
            var units = new List<Unit>(snapshot.Units.Count);
            for (int i = 0; i < snapshot.Units.Count; i++)
            {
                UnitSnapshot uSnap = snapshot.Units[i];
                RoomTypeId rtId;
                if (!string.IsNullOrWhiteSpace(uSnap.ExternalRoomTypeId) &&
                    roomTypeIdByExternal.TryGetValue(uSnap.ExternalRoomTypeId!, out RoomTypeId mappedId))
                {
                    rtId = mappedId;
                }
                else
                {
                    rtId = fallbackRoomType!.Id;
                }

                var unitId = UnitId.From(CreateDeterministicGuid(
                    $"unit|{snapshot.ProviderName}|{snapshot.ExternalPropertyId}|{uSnap.ExternalId}|{seed}"));

                string unitNum = string.IsNullOrWhiteSpace(uSnap.UnitNumber) ? $"{i + 101}" : uSnap.UnitNumber;
                units.Add(new Unit(
                    unitId,
                    new UnitExternalRef(snapshot.ProviderName, uSnap.ExternalId, unitNum),
                    unitNum,
                    rtId,
                    Math.Max(1, uSnap.MaxPersons),
                    uSnap.AttributeTags,
                    uSnap.InitialCondition,
                    uSnap.InitialMaintenance));
            }

            SimulationEngine engine = SimulationEngine.CreateNew(
                hotel,
                grid,
                roomTypes,
                units,
                config,
                seed,
                seedStartingCash: true,
                initialSpeed: initialSpeed);

            if (startMode == PropertyStartMode.AutoPlaceImportedRooms)
            {
                AutoPlacer.PlaceImportedRooms(engine, chargeCost: true);
                if (includeStarterTeam)
                {
                    engine.SeedStarterTeam();
                }

                if (seedOpeningArrivals)
                {
                    engine.SeedOpeningArrivals();
                }
            }
            else
            {
                AutoPlacer.PlaceStarterStub(engine, chargeCost: false);
            }

            engine.EvaluateMentorMissions();
            return engine;
        }

        public static SimulationEngine RestoreFromPayload(GameSavePayload payload, BalanceConfig config)
        {
            if (payload is null) throw new ArgumentNullException(nameof(payload));
            if (config is null) throw new ArgumentNullException(nameof(config));

            SimulationWorldSnapshot worldSnapshot = SavePayloadMapper.ToSimulationSnapshot(payload);
            return SimulationEngine.RestoreFromSaveData(worldSnapshot, config);
        }

        internal static Guid CreateDeterministicGuid(string key)
        {
            using (SHA256 sha = SHA256.Create())
            {
                byte[] hash = sha.ComputeHash(Encoding.UTF8.GetBytes(key));
                var bytes = new byte[16];
                Array.Copy(hash, 0, bytes, 0, 16);
                return new Guid(bytes);
            }
        }

        private static int ClampMinuteOfDay(int candidate, int fallback)
        {
            if (candidate >= 0 && candidate <= GameTime.MaxMinuteOfDay)
            {
                return candidate;
            }

            if (fallback >= 0 && fallback <= GameTime.MaxMinuteOfDay)
            {
                return fallback;
            }

            return 900;
        }
    }
}
