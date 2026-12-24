using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using Hotelium.Application.Abstractions;
using Hotelium.Domain.Common;
using Hotelium.Infrastructure.Persistence;
using NUnit.Framework;

namespace Hotelium.Tests.Persistence
{
    [TestFixture]
    public sealed class PropertySnapshotCacheTests
    {
        private string _tempDir = string.Empty;
        private DefaultStoragePaths _paths = null!;
        private FilePropertySnapshotCache _cache = null!;

        [SetUp]
        public void SetUp()
        {
            _tempDir = Path.Combine(Path.GetTempPath(), "hotelium-tests-" + Guid.NewGuid().ToString("N"));
            _paths = new DefaultStoragePaths(_tempDir);
            _cache = new FilePropertySnapshotCache(_paths);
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
        public async Task SaveAndLoadOffline_RoundTripsSnapshotIdentically()
        {
            var snapshot = CreateSampleSnapshot("Apaleo", "PROP/MUC:01", "Hotel Isarblick Munich");

            var saveResult = await _cache.SaveAsync(snapshot);
            Assert.That(saveResult.IsSuccess, Is.True, saveResult.ErrorMessage);
            Assert.That(_cache.Exists("Apaleo", "PROP/MUC:01"), Is.True);

            // Confirm no temp/backup leftovers
            string[] files = Directory.GetFiles(_paths.PropertyCacheDirectory);
            Assert.That(files.Length, Is.EqualTo(1));
            Assert.That(Path.GetFileName(files[0]), Is.EqualTo("Apaleo_PROP_MUC_01.json"));

            var loadResult = await _cache.LoadAsync("Apaleo", "PROP/MUC:01");
            Assert.That(loadResult.IsSuccess, Is.True, loadResult.ErrorMessage);
            var loaded = loadResult.Snapshot!;

            Assert.That(loaded.SnapshotSchemaVersion, Is.EqualTo(snapshot.SnapshotSchemaVersion));
            Assert.That(loaded.ProviderName, Is.EqualTo(snapshot.ProviderName));
            Assert.That(loaded.ExternalPropertyId, Is.EqualTo(snapshot.ExternalPropertyId));
            Assert.That(loaded.ExternalCode, Is.EqualTo(snapshot.ExternalCode));
            Assert.That(loaded.ImportedAtUtc, Is.EqualTo(snapshot.ImportedAtUtc));
            Assert.That(loaded.Name, Is.EqualTo(snapshot.Name));
            Assert.That(loaded.Description, Is.EqualTo(snapshot.Description));
            Assert.That(loaded.IsTestProperty, Is.EqualTo(snapshot.IsTestProperty));
            Assert.That(loaded.Location.City, Is.EqualTo("Munich"));
            Assert.That(loaded.Location.CountryCode, Is.EqualTo("DE"));
            Assert.That(loaded.CurrencyCode, Is.EqualTo("EUR"));
            Assert.That(loaded.CheckInMinuteOfDay, Is.EqualTo(900));
            Assert.That(loaded.CheckOutMinuteOfDay, Is.EqualTo(660));
            Assert.That(loaded.RoomTypes.Count, Is.EqualTo(2));
            Assert.That(loaded.RoomTypes[0].BasePriceAmount, Is.EqualTo(125.50m));
            Assert.That(loaded.RoomTypes[0].SuggestedArchetype, Is.EqualTo(RoomArchetype.StandardDouble));
            Assert.That(loaded.RoomTypes[1].BasePriceAmount, Is.Null);
            Assert.That(loaded.Units.Count, Is.EqualTo(1));
            Assert.That(loaded.Units[0].FloorHint, Is.EqualTo(2));
            Assert.That(loaded.Units[0].InitialCondition, Is.EqualTo(UnitCondition.Dirty));
            Assert.That(loaded.Units[0].InitialMaintenance, Is.EqualTo(MaintenanceState.OutOfService));
            Assert.That(loaded.Warnings, Is.EqualTo(snapshot.Warnings));
        }

        [Test]
        public async Task ListCachedProperties_SortsByName_AndSkipsCorruptFiles()
        {
            await _cache.SaveAsync(CreateSampleSnapshot("LocalDemo", "DEMO-Z", "Zebra Inn"));
            await _cache.SaveAsync(CreateSampleSnapshot("LocalDemo", "DEMO-A", "Alpha Hotel"));

            Directory.CreateDirectory(_paths.PropertyCacheDirectory);
            File.WriteAllText(Path.Combine(_paths.PropertyCacheDirectory, "corrupt.json"), "{ invalid");

            var list = _cache.ListCachedProperties();
            Assert.That(list.Count, Is.EqualTo(2));
            Assert.That(list[0].Name, Is.EqualTo("Alpha Hotel"));
            Assert.That(list[1].Name, Is.EqualTo("Zebra Inn"));
        }

        [Test]
        public async Task LoadCorruptOrFutureSchemaOrMissing_ReturnsExpectedStatuses()
        {
            var missing = await _cache.LoadAsync("LocalDemo", "NOPE");
            Assert.That(missing.Status, Is.EqualTo(CacheLoadStatus.NotFound));

            string corruptPath = _cache.GetSnapshotPath("LocalDemo", "BAD");
            Directory.CreateDirectory(_paths.PropertyCacheDirectory);
            File.WriteAllText(corruptPath, "not json at all");
            var corrupt = await _cache.LoadAsync("LocalDemo", "BAD");
            Assert.That(corrupt.Status, Is.EqualTo(CacheLoadStatus.Corrupted));

            string futurePath = _cache.GetSnapshotPath("LocalDemo", "FUTURE");
            File.WriteAllText(futurePath, "{ \"snapshotSchemaVersion\": 99, \"providerName\": \"LocalDemo\", \"externalPropertyId\": \"FUTURE\" }");
            var future = await _cache.LoadAsync("LocalDemo", "FUTURE");
            Assert.That(future.Status, Is.EqualTo(CacheLoadStatus.Failed));
            Assert.That(future.ErrorMessage, Does.Contain("newer"));
        }

        [Test]
        public async Task DeleteAsync_RemovesCachedSnapshot()
        {
            await _cache.SaveAsync(CreateSampleSnapshot("LocalDemo", "DEMO-DEL", "Delete Me Hotel"));
            Assert.That(_cache.Exists("LocalDemo", "DEMO-DEL"), Is.True);

            var deleteResult = await _cache.DeleteAsync("LocalDemo", "DEMO-DEL");
            Assert.That(deleteResult.IsSuccess, Is.True);
            Assert.That(_cache.Exists("LocalDemo", "DEMO-DEL"), Is.False);
        }

        private static PropertySnapshot CreateSampleSnapshot(string provider, string propertyId, string name)
        {
            return new PropertySnapshot
            {
                SnapshotSchemaVersion = PropertySnapshot.CurrentSnapshotSchemaVersion,
                ProviderName = provider,
                ExternalPropertyId = propertyId,
                ExternalCode = "MUC",
                ImportedAtUtc = new DateTimeOffset(2026, 12, 24, 17, 15, 0, TimeSpan.Zero),
                Name = name,
                Description = "Cached property for offline play",
                IsTestProperty = true,
                Location = new AddressSnapshot
                {
                    Line1 = "Isarstrasse 10",
                    PostalCode = "80331",
                    City = "Munich",
                    RegionCode = "BY",
                    CountryCode = "DE"
                },
                TimeZone = "Europe/Berlin",
                CurrencyCode = "EUR",
                CheckInMinuteOfDay = 900,
                CheckOutMinuteOfDay = 660,
                RoomTypes = new List<RoomTypeSnapshot>
                {
                    new RoomTypeSnapshot
                    {
                        ExternalId = "rt-1",
                        Code = "DBL",
                        Name = "Standard Double",
                        MaxPersons = 2,
                        Rank = 1,
                        MemberCount = 4,
                        SuggestedArchetype = RoomArchetype.StandardDouble,
                        BasePriceAmount = 125.50m,
                        BasePriceSourceNote = "RatePlan",
                        AttributeTags = new List<string> { "Balcony", "Quiet" }
                    },
                    new RoomTypeSnapshot
                    {
                        ExternalId = "rt-2",
                        Code = "STE",
                        Name = "Suite",
                        MaxPersons = 4,
                        SuggestedArchetype = RoomArchetype.Suite,
                        BasePriceAmount = null,
                        BasePriceSourceNote = "FallbackNeeded"
                    }
                },
                Units = new List<UnitSnapshot>
                {
                    new UnitSnapshot
                    {
                        ExternalId = "u-101",
                        UnitNumber = "101",
                        ExternalRoomTypeId = "rt-1",
                        MaxPersons = 2,
                        InitialCondition = UnitCondition.Dirty,
                        InitialMaintenance = MaintenanceState.OutOfService,
                        FloorHint = 2,
                        AttributeTags = new List<string> { "Corner" }
                    }
                },
                Warnings = new List<string> { "Rate plan price missing for Suite" }
            };
        }
    }
}
