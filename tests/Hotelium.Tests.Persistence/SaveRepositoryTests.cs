using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using Hotelium.Application.Abstractions;
using Hotelium.Domain.Common;
using Hotelium.Infrastructure.Persistence;
using Newtonsoft.Json.Linq;
using NUnit.Framework;

namespace Hotelium.Tests.Persistence
{
    [TestFixture]
    public sealed class SaveRepositoryTests
    {
        private string _tempDir = string.Empty;
        private DefaultStoragePaths _paths = null!;
        private JsonSaveRepository _repo = null!;

        [SetUp]
        public void SetUp()
        {
            _tempDir = Path.Combine(Path.GetTempPath(), "hotelium-tests-" + Guid.NewGuid().ToString("N"));
            _paths = new DefaultStoragePaths(_tempDir);
            _repo = new JsonSaveRepository(_paths);
        }

        [TearDown]
        public void TearDown()
        {
            if (Directory.Exists(_tempDir))
            {
                Directory.Delete(_tempDir, recursive: true);
            }
        }

        [Test]
        public async Task SaveAndReload_PreservesExactDecimals_UlongRngStates_AndFloorGrid()
        {
            SaveWriteRequest request = CreateSampleSaveRequest("slot_01", dayNumber: 12, cashBalance: 48215.50m);
            var saveResult = await _repo.SaveAsync(request);

            Assert.That(saveResult.IsSuccess, Is.True, saveResult.ErrorMessage);
            Assert.That(File.Exists(_repo.GetSlotFilePath("slot_01")), Is.True);
            Assert.That(File.Exists(_repo.GetSlotFilePath("slot_01") + ".tmp"), Is.False);

            // Verify raw JSON stores RNG ulongs as strings
            string rawJson = File.ReadAllText(_repo.GetSlotFilePath("slot_01"));
            JObject rawDoc = HoteliumJsonSettings.ParseJObject(rawJson);
            Assert.That(rawDoc["payload"]!["simulation"]!["rngStreams"]!["demand"]!["state"]!.Type, Is.EqualTo(JTokenType.String));
            Assert.That(rawDoc["payload"]!["simulation"]!["rngStreams"]!["demand"]!["state"]!.Value<string>(), Is.EqualTo("18446744073709551613"));

            var loadResult = await _repo.LoadAsync("slot_01");
            Assert.That(loadResult.IsSuccess, Is.True, loadResult.ErrorMessage);
            Assert.That(loadResult.SchemaVersion, Is.EqualTo(1));
            Assert.That(loadResult.BalanceConfigVersion, Is.EqualTo("1.0.0"));

            GameSavePayload loaded = loadResult.Payload!;
            Assert.That(loaded.Ledger.Transactions.Count, Is.EqualTo(3));
            Assert.That(loaded.Ledger.Transactions[0].SignedAmount, Is.EqualTo(60000.00m));
            Assert.That(loaded.Ledger.Transactions[1].SignedAmount, Is.EqualTo(-12345.6789m));
            Assert.That(loaded.Ledger.Transactions[2].SignedAmount, Is.EqualTo(99999999999999.123456m));
            Assert.That(loaded.Ledger.DailySnapshots[0].RevParAmount, Is.EqualTo(104.25m));

            Assert.That(loaded.Simulation.RngStreams["demand"].State, Is.EqualTo("18446744073709551613"));
            Assert.That(loaded.Simulation.RngStreams["demand"].Increment, Is.EqualTo("18446744073709551615"));
            Assert.That(loaded.Simulation.RngStreams["guest"].State, Is.EqualTo("1442695040888963407"));
            Assert.That(loaded.Simulation.TotalGameMinutes, Is.EqualTo(16320));
            Assert.That(loaded.Simulation.Speed, Is.EqualTo("Fast2x"));

            Assert.That(loaded.FloorGrid.Width, Is.EqualTo(20));
            Assert.That(loaded.FloorGrid.Height, Is.EqualTo(16));
            Assert.That(loaded.FloorGrid.EntranceTile.X, Is.EqualTo(10));
            Assert.That(loaded.FloorGrid.EntranceTile.Y, Is.EqualTo(0));
            Assert.That(loaded.FloorGrid.Rooms.Count, Is.EqualTo(1));
            Assert.That(loaded.FloorGrid.Rooms[0].Category, Is.EqualTo(RoomCategory.Reception));
            Assert.That(loaded.FloorGrid.Rooms[0].Bounds.Width, Is.EqualTo(3));
            Assert.That(loaded.FloorGrid.Rooms[0].Bounds.Height, Is.EqualTo(3));
            Assert.That(loaded.FloorGrid.Rooms[0].Doors.Count, Is.EqualTo(1));
            Assert.That(loaded.FloorGrid.Rooms[0].Doors[0].AdjacentTile.X, Is.EqualTo(10));
            Assert.That(loaded.FloorGrid.Rooms[0].BuildCostPaidAmount, Is.EqualTo(2280.00m));
        }

        [Test]
        public async Task CorruptedPrimary_ReturnsCorruptedWithBackupAndAutosave_WithoutOverwritingPrimary()
        {
            await _repo.SaveAsync(CreateSampleSaveRequest("autosave_daily", dayNumber: 10, cashBalance: 50000m,
                savedAt: new DateTimeOffset(2026, 12, 24, 10, 0, 0, TimeSpan.Zero)));
            await _repo.SaveAsync(CreateSampleSaveRequest("autosave_monthly", dayNumber: 30, cashBalance: 72000m,
                savedAt: new DateTimeOffset(2026, 12, 24, 12, 0, 0, TimeSpan.Zero)));

            // Two saves rotate the first write to .bak
            await _repo.SaveAsync(CreateSampleSaveRequest("slot_01", dayNumber: 11, cashBalance: 51000m));
            await _repo.SaveAsync(CreateSampleSaveRequest("slot_01", dayNumber: 12, cashBalance: 52000m));
            Assert.That(File.Exists(_repo.GetBackupFilePath("slot_01")), Is.True);

            string primaryPath = _repo.GetSlotFilePath("slot_01");
            const string corruptContent = "{ \"schemaVersion\": 1, \"truncated";
            File.WriteAllText(primaryPath, corruptContent);

            var loadResult = await _repo.LoadAsync("slot_01");
            Assert.That(loadResult.Status, Is.EqualTo(SaveLoadStatus.Corrupted));
            Assert.That(loadResult.BackupAvailable, Is.True);
            Assert.That(loadResult.LatestAutosaveSlotId, Is.EqualTo("autosave_monthly"));
            // Primary corrupted file MUST remain untouched
            Assert.That(File.ReadAllText(primaryPath), Is.EqualTo(corruptContent));

            // Backup recovers Day 11 cleanly
            var backupResult = await _repo.LoadAsync("slot_01", useBackup: true);
            Assert.That(backupResult.IsSuccess, Is.True, backupResult.ErrorMessage);
            Assert.That(backupResult.Summary!.DayNumber, Is.EqualTo(11));
            Assert.That(backupResult.Summary.CashBalance, Is.EqualTo(51000m));
        }

        [Test]
        public async Task TamperedChecksum_ReturnsCorrupted_WithoutOverwritingPrimary()
        {
            await _repo.SaveAsync(CreateSampleSaveRequest("slot_02", dayNumber: 5, cashBalance: 40000m));
            await _repo.SaveAsync(CreateSampleSaveRequest("slot_02", dayNumber: 6, cashBalance: 41000m));

            string primaryPath = _repo.GetSlotFilePath("slot_02");
            string tampered = File.ReadAllText(primaryPath).Replace("60000.0", "99999.0");
            if (!tampered.Contains("99999.0"))
            {
                tampered = File.ReadAllText(primaryPath).Replace("60000", "99999");
            }
            File.WriteAllText(primaryPath, tampered);

            var loadResult = await _repo.LoadAsync("slot_02");
            Assert.That(loadResult.Status, Is.EqualTo(SaveLoadStatus.Corrupted));
            Assert.That(loadResult.BackupAvailable, Is.True);
            Assert.That(loadResult.ErrorMessage, Does.Contain("checksum"));
            Assert.That(File.ReadAllText(primaryPath), Is.EqualTo(tampered));
        }

        [Test]
        public async Task FutureSchemaVersion_ReturnsVersionTooNew()
        {
            Directory.CreateDirectory(_paths.SavesDirectory);
            string path = _repo.GetSlotFilePath("slot_future");
            File.WriteAllText(path, "{ \"schemaVersion\": 99, \"slotId\": \"slot_future\", \"payload\": {} }");

            var result = await _repo.LoadAsync("slot_future");
            Assert.That(result.Status, Is.EqualTo(SaveLoadStatus.VersionTooNew));
            Assert.That(result.ErrorCode, Is.EqualTo("SAVE_VERSION_TOO_NEW"));
            Assert.That(result.SchemaVersion, Is.EqualTo(99));
        }

        [Test]
        public async Task LegacyV0Fixture_MigratesThroughSaveMigrator_AndCreatesPreMigrationBackup()
        {
            Directory.CreateDirectory(_paths.SavesDirectory);
            string path = _repo.GetSlotFilePath("slot_v0");
            const string v0Json = @"{
              ""version"": 0,
              ""slotId"": ""slot_v0"",
              ""savedAt"": ""2026-12-20T08:00:00Z"",
              ""payload"": {
                ""hotel"": { ""name"": ""Old Prototype Hotel"", ""currencyCode"": ""EUR"" },
                ""ledger"": { ""currencyCode"": ""EUR"", ""transactions"": [], ""dailySnapshots"": [] },
                ""simulation"": { ""totalGameMinutes"": 420, ""rngStreams"": { ""demand"": { ""state"": ""42"", ""inc"": ""1"" } } }
              }
            }";
            File.WriteAllText(path, v0Json);

            var result = await _repo.LoadAsync("slot_v0");
            Assert.That(result.IsSuccess, Is.True, result.ErrorMessage);
            Assert.That(result.SchemaVersion, Is.EqualTo(1));
            Assert.That(result.Payload!.Hotel.Name, Is.EqualTo("Old Prototype Hotel"));
            Assert.That(result.Payload.Simulation.RngStreams["demand"].State, Is.EqualTo("42"));
            Assert.That(File.Exists(path + ".v0.bak"), Is.True);
        }

        [Test]
        public async Task ListSaveSlots_SortsHeadersDescending_HandlesPayloadAfterSummary_AndFlagsCorruptFiles()
        {
            await _repo.SaveAsync(CreateSampleSaveRequest("slot_old", dayNumber: 2, cashBalance: 55000m,
                savedAt: new DateTimeOffset(2026, 12, 24, 9, 0, 0, TimeSpan.Zero)));
            await _repo.SaveAsync(CreateSampleSaveRequest("slot_new", dayNumber: 15, cashBalance: 65000m,
                savedAt: new DateTimeOffset(2026, 12, 24, 15, 0, 0, TimeSpan.Zero)));

            // Place a file where summary follows payload
            string reorderedPath = _repo.GetSlotFilePath("slot_reordered");
            File.WriteAllText(reorderedPath, @"{
              ""schemaVersion"": 1,
              ""slotId"": ""slot_reordered"",
              ""displayName"": ""Reordered Slot"",
              ""payload"": { ""huge"": [1, 2, 3] },
              ""savedAtUtc"": ""2026-12-24T12:00:00Z"",
              ""summary"": { ""hotelName"": ""After Payload"", ""dayNumber"": 7, ""cashBalance"": 12345.67 }
            }");

            // Corrupt slot and a leftover .bak/.tmp that must be ignored
            File.WriteAllText(_repo.GetSlotFilePath("slot_bad"), "{ broken");
            File.WriteAllText(_repo.GetBackupFilePath("slot_new"), "{ ignored backup");
            File.WriteAllText(_repo.GetSlotFilePath("slot_new") + ".tmp", "{ ignored temp");

            var slots = _repo.ListSaveSlots();
            Assert.That(slots.Count, Is.EqualTo(4));
            Assert.That(slots[0].SlotId, Is.EqualTo("slot_new"));
            Assert.That(slots[0].BackupAvailable, Is.True);
            Assert.That(slots[0].IsCorrupted, Is.False);
            Assert.That(slots[1].SlotId, Is.EqualTo("slot_reordered"));
            Assert.That(slots[1].Summary.HotelName, Is.EqualTo("After Payload"));
            Assert.That(slots[1].Summary.CashBalance, Is.EqualTo(12345.67m));
            Assert.That(slots[2].SlotId, Is.EqualTo("slot_old"));
            Assert.That(slots[3].SlotId, Is.EqualTo("slot_bad"));
            Assert.That(slots[3].IsCorrupted, Is.True);
        }

        [Test]
        public async Task DeleteSlotAsync_RemovesPrimaryBackupAndTemp_AndRejectsPathTraversal()
        {
            await _repo.SaveAsync(CreateSampleSaveRequest("slot_del", dayNumber: 1, cashBalance: 60000m));
            await _repo.SaveAsync(CreateSampleSaveRequest("slot_del", dayNumber: 2, cashBalance: 61000m));
            File.WriteAllText(_repo.GetSlotFilePath("slot_del") + ".tmp", "temp");

            var badDelete = await _repo.DeleteSlotAsync("../escape");
            Assert.That(badDelete.IsSuccess, Is.False);
            Assert.That(badDelete.ErrorCode, Is.EqualTo("INVALID_SLOT_ID"));

            var deleteResult = await _repo.DeleteSlotAsync("slot_del");
            Assert.That(deleteResult.IsSuccess, Is.True);
            Assert.That(File.Exists(_repo.GetSlotFilePath("slot_del")), Is.False);
            Assert.That(File.Exists(_repo.GetBackupFilePath("slot_del")), Is.False);
            Assert.That(File.Exists(_repo.GetSlotFilePath("slot_del") + ".tmp"), Is.False);
        }

        private static SaveWriteRequest CreateSampleSaveRequest(
            string slotId,
            int dayNumber,
            decimal cashBalance,
            DateTimeOffset? savedAt = null)
        {
            var roomId = Guid.NewGuid();
            return new SaveWriteRequest
            {
                SlotId = slotId,
                DisplayName = $"Hotel Isarblick - Day {dayNumber}",
                GameVersion = "0.1.0",
                BalanceConfigVersion = "1.0.0",
                SavedAtUtc = savedAt ?? new DateTimeOffset(2026, 12, 24, 17, 10, 0, TimeSpan.Zero),
                Summary = new SaveSummaryData
                {
                    HotelName = "Hotel Isarblick Munich",
                    CurrencyCode = "EUR",
                    DayNumber = dayNumber,
                    CashBalance = cashBalance,
                    StarRating = 3.1f,
                    RoomCount = 8,
                    IsBankrupt = false
                },
                Payload = new GameSavePayload
                {
                    Hotel = new HotelSaveData
                    {
                        Id = Guid.NewGuid(),
                        Name = "Hotel Isarblick Munich",
                        CurrencyCode = "EUR",
                        TimeZone = "Europe/Berlin",
                        ImportedAtUtc = new DateTimeOffset(2026, 12, 24, 17, 0, 0, TimeSpan.Zero),
                        CurrentTier = ProgressionTier.Tier1Startup
                    },
                    FloorGrid = new FloorGridSaveData
                    {
                        Width = 20,
                        Height = 16,
                        ExpansionCount = 0,
                        EntranceTile = new GridCoordSaveData { X = 10, Y = 0 },
                        TopologyVersion = 3,
                        Rooms = new List<PlacedRoomSaveData>
                        {
                            new PlacedRoomSaveData
                            {
                                Id = roomId,
                                Category = RoomCategory.Reception,
                                Bounds = new RoomRectSaveData { X = 9, Y = 1, Width = 3, Height = 3 },
                                Doors = new List<DoorPlacementSaveData>
                                {
                                    new DoorPlacementSaveData
                                    {
                                        RoomEdgeTile = new GridCoordSaveData { X = 10, Y = 1 },
                                        AdjacentTile = new GridCoordSaveData { X = 10, Y = 0 }
                                    }
                                },
                                BuildCostPaidAmount = 2280.00m,
                                IsConnectedToEntrance = true,
                                IsConnectedToReception = true,
                                WorkAnchorTile = new GridCoordSaveData { X = 10, Y = 2 }
                            }
                        }
                    },
                    Ledger = new LedgerSaveData
                    {
                        CurrencyCode = "EUR",
                        Transactions = new List<FinancialTransactionSaveData>
                        {
                            new FinancialTransactionSaveData
                            {
                                Id = Guid.NewGuid(),
                                GameMinute = 420,
                                BusinessDayIndex = 1,
                                Category = TransactionCategory.LoanDraw,
                                SignedAmount = 60000.00m,
                                Description = "Opening capital"
                            },
                            new FinancialTransactionSaveData
                            {
                                Id = Guid.NewGuid(),
                                GameMinute = 500,
                                BusinessDayIndex = 1,
                                Category = TransactionCategory.ConstructionCapEx,
                                SignedAmount = -12345.6789m,
                                Description = "Precision test debit"
                            },
                            new FinancialTransactionSaveData
                            {
                                Id = Guid.NewGuid(),
                                GameMinute = 600,
                                BusinessDayIndex = 1,
                                Category = TransactionCategory.RoomRevenue,
                                SignedAmount = 99999999999999.123456m,
                                Description = "Beyond double precision test"
                            }
                        },
                        DailySnapshots = new List<DailyFinancialSnapshotSaveData>
                        {
                            new DailyFinancialSnapshotSaveData
                            {
                                DayIndex = dayNumber,
                                AvailableRooms = 8,
                                SoldRooms = 6,
                                RevParAmount = 104.25m,
                                EndingCashAmount = cashBalance
                            }
                        }
                    },
                    Simulation = new SimulationSaveData
                    {
                        TotalGameMinutes = 16320,
                        Speed = "Fast2x",
                        NextEventSequenceId = 482,
                        RngStreams = new Dictionary<string, RngStreamSaveData>
                        {
                            ["demand"] = new RngStreamSaveData
                            {
                                State = "18446744073709551613",
                                Increment = "18446744073709551615"
                            },
                            ["guest"] = new RngStreamSaveData
                            {
                                State = "1442695040888963407",
                                Increment = "1234567890123456789"
                            }
                        }
                    }
                }
            };
        }
    }
}
