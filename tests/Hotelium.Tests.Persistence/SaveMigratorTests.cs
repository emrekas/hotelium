using Hotelium.Infrastructure.Persistence;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using NUnit.Framework;

namespace Hotelium.Tests.Persistence
{
    [TestFixture]
    public sealed class SaveMigratorTests
    {
        private sealed class SampleV1ToV2Migration : ISaveMigration
        {
            public int FromVersion => 1;
            public int ToVersion => 2;

            public JObject Migrate(JObject rootEnvelope)
            {
                var next = (JObject)rootEnvelope.DeepClone();
                next["upgradedBy"] = "SampleV1ToV2";
                next["payload"]!["migrationTag"] = "v2";
                return next;
            }
        }

        private sealed class UlongDto
        {
            public ulong Required { get; set; }
            public ulong? Optional { get; set; }
            public ulong? Empty { get; set; }
        }

        [Test]
        public void V0ToV1Migration_UpgradesFixtureAndPreservesPayload()
        {
            var migrator = SaveMigrator.CreateDefault();
            JObject v0 = HoteliumJsonSettings.ParseJObject(@"{
              ""version"": 0,
              ""slotId"": ""legacy_slot"",
              ""savedAt"": ""2026-12-01T12:00:00Z"",
              ""payload"": { ""hotel"": { ""name"": ""Legacy Inn"" } }
            }");

            SaveMigrationResult result = migrator.Migrate(v0);

            Assert.That(result.IsSuccess, Is.True, result.ErrorMessage);
            Assert.That(result.WasMigrated, Is.True);
            Assert.That(result.OriginalVersion, Is.EqualTo(0));
            Assert.That(result.Envelope!["schemaVersion"]!.Value<int>(), Is.EqualTo(1));
            Assert.That(result.Envelope["version"], Is.Null);
            Assert.That(result.Envelope["displayName"]!.Value<string>(), Is.EqualTo("legacy_slot"));
            Assert.That(result.Envelope["savedAtUtc"]!.Value<string>(), Is.EqualTo("2026-12-01T12:00:00Z"));
            Assert.That(result.Envelope["contentChecksumSha256"]!.Value<string>(), Has.Length.EqualTo(64));
            // Original input must not be mutated
            Assert.That(v0["version"]!.Value<int>(), Is.EqualTo(0));
        }

        [Test]
        public void MultiStepMigration_RunsSequentially_V0ToV1ToV2()
        {
            var migrator = new SaveMigrator(2, new ISaveMigration[]
            {
                new V0ToV1SaveMigration(),
                new SampleV1ToV2Migration()
            });

            JObject v0 = HoteliumJsonSettings.ParseJObject(@"{ ""version"": 0, ""payload"": {} }");
            SaveMigrationResult result = migrator.Migrate(v0);

            Assert.That(result.IsSuccess, Is.True, result.ErrorMessage);
            Assert.That(result.Envelope!["schemaVersion"]!.Value<int>(), Is.EqualTo(2));
            Assert.That(result.Envelope["upgradedBy"]!.Value<string>(), Is.EqualTo("SampleV1ToV2"));
            Assert.That(result.Envelope["payload"]!["migrationTag"]!.Value<string>(), Is.EqualTo("v2"));
        }

        [Test]
        public void MissingMigrationStep_AndFutureVersion_ReturnExpectedErrors()
        {
            var migrator = new SaveMigrator(3, new ISaveMigration[] { new V0ToV1SaveMigration() });

            var gap = migrator.Migrate(HoteliumJsonSettings.ParseJObject(@"{ ""schemaVersion"": 0, ""payload"": {} }"));
            Assert.That(gap.Status, Is.EqualTo(SaveMigrationStatus.MissingMigration));
            Assert.That(gap.ErrorCode, Is.EqualTo("SAVE_MIGRATION_MISSING"));

            var future = migrator.Migrate(HoteliumJsonSettings.ParseJObject(@"{ ""schemaVersion"": 5, ""payload"": {} }"));
            Assert.That(future.Status, Is.EqualTo(SaveMigrationStatus.VersionTooNew));
            Assert.That(future.ErrorCode, Is.EqualTo("SAVE_VERSION_TOO_NEW"));
        }

        [Test]
        public void UlongStringConverter_PreservesFull64BitValuesAsStrings()
        {
            var settings = HoteliumJsonSettings.CreateSerializerSettings();
            var dto = new UlongDto
            {
                Required = ulong.MaxValue,
                Optional = 18446744073709551613UL,
                Empty = null
            };

            string json = JsonConvert.SerializeObject(dto, settings);
            JObject doc = HoteliumJsonSettings.ParseJObject(json);
            Assert.That(doc["required"]!.Type, Is.EqualTo(JTokenType.String));
            Assert.That(doc["required"]!.Value<string>(), Is.EqualTo("18446744073709551615"));

            UlongDto roundTripped = JsonConvert.DeserializeObject<UlongDto>(json, settings)!;
            Assert.That(roundTripped.Required, Is.EqualTo(ulong.MaxValue));
            Assert.That(roundTripped.Optional, Is.EqualTo(18446744073709551613UL));
            Assert.That(roundTripped.Empty, Is.Null);
        }
    }
}
