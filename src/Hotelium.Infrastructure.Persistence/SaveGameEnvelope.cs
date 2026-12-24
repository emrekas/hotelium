using System;
using Hotelium.Application.Abstractions;

namespace Hotelium.Infrastructure.Persistence
{
    public sealed class SaveGameEnvelope
    {
        public const int DefaultCurrentSchemaVersion = 1;

        public int SchemaVersion { get; set; } = DefaultCurrentSchemaVersion;
        public string SaveId { get; set; } = Guid.NewGuid().ToString();
        public string SlotId { get; set; } = string.Empty;
        public string DisplayName { get; set; } = string.Empty;
        public DateTimeOffset SavedAtUtc { get; set; } = DateTimeOffset.UtcNow;
        public string GameVersion { get; set; } = "0.1.0";
        public string BalanceConfigVersion { get; set; } = "1.0.0";
        public string ContentChecksumSha256 { get; set; } = string.Empty;
        public SaveSummaryData Summary { get; set; } = new SaveSummaryData();
        public GameSavePayload Payload { get; set; } = new GameSavePayload();
    }
}
