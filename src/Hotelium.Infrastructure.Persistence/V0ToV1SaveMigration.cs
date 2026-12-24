using System;
using Newtonsoft.Json.Linq;

namespace Hotelium.Infrastructure.Persistence
{
    /// <summary>
    /// Upgrades legacy v0 prototype save envelopes to v1 schema format.
    /// </summary>
    public sealed class V0ToV1SaveMigration : ISaveMigration
    {
        public int FromVersion => 0;
        public int ToVersion => 1;

        public JObject Migrate(JObject rootEnvelope)
        {
            var migrated = (JObject)rootEnvelope.DeepClone();

            migrated.Remove("version");
            migrated["schemaVersion"] = 1;

            if (migrated["saveId"] == null || string.IsNullOrWhiteSpace(migrated["saveId"]?.ToString()))
            {
                migrated["saveId"] = Guid.NewGuid().ToString();
            }

            string slotId = migrated["slotId"]?.ToString() ?? string.Empty;
            if (migrated["displayName"] == null || string.IsNullOrWhiteSpace(migrated["displayName"]?.ToString()))
            {
                migrated["displayName"] = string.IsNullOrWhiteSpace(slotId) ? "Migrated Save" : slotId;
            }

            if (migrated["savedAtUtc"] == null && migrated["savedAt"] != null)
            {
                migrated["savedAtUtc"] = migrated["savedAt"]!.DeepClone();
                migrated.Remove("savedAt");
            }

            if (migrated["savedAtUtc"] == null)
            {
                migrated["savedAtUtc"] = DateTimeOffset.UtcNow.ToString("O");
            }

            if (migrated["gameVersion"] == null)
            {
                migrated["gameVersion"] = "0.1.0";
            }

            if (migrated["balanceConfigVersion"] == null)
            {
                migrated["balanceConfigVersion"] = "1.0.0";
            }

            if (migrated["summary"] == null || migrated["summary"]!.Type != JTokenType.Object)
            {
                migrated["summary"] = new JObject();
            }

            if (migrated["payload"] is not JObject payload)
            {
                payload = new JObject();
                migrated["payload"] = payload;
            }

            if (migrated["contentChecksumSha256"] == null && migrated["checksum"] != null)
            {
                migrated["contentChecksumSha256"] = migrated["checksum"]!.DeepClone();
                migrated.Remove("checksum");
            }

            string? existingChecksum = migrated["contentChecksumSha256"]?.ToString();
            if (string.IsNullOrWhiteSpace(existingChecksum))
            {
                migrated["contentChecksumSha256"] = HoteliumJsonSettings.ComputeCanonicalSha256(payload);
            }

            return migrated;
        }
    }
}
