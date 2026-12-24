using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace Hotelium.Application.Abstractions
{
    public sealed class SaveSummaryData
    {
        public string HotelName { get; set; } = string.Empty;
        public string CurrencyCode { get; set; } = "EUR";
        public int DayNumber { get; set; } = 1;
        public decimal CashBalance { get; set; }
        public float StarRating { get; set; } = 3.0f;
        public int RoomCount { get; set; }
        public bool IsBankrupt { get; set; }
    }

    public sealed class SaveSlotSummaryDto
    {
        public string SlotId { get; set; } = string.Empty;
        public string DisplayName { get; set; } = string.Empty;
        public int SchemaVersion { get; set; }
        public DateTimeOffset SavedAtUtc { get; set; }
        public string GameVersion { get; set; } = string.Empty;
        public string BalanceConfigVersion { get; set; } = string.Empty;
        public bool IsCorrupted { get; set; }
        public bool BackupAvailable { get; set; }
        public SaveSummaryData Summary { get; set; } = new SaveSummaryData();
    }

    public sealed class SaveWriteRequest
    {
        public string SlotId { get; set; } = string.Empty;
        public string DisplayName { get; set; } = string.Empty;
        public string GameVersion { get; set; } = "0.1.0";
        public string BalanceConfigVersion { get; set; } = "1.0.0";
        public DateTimeOffset SavedAtUtc { get; set; } = DateTimeOffset.UtcNow;
        public SaveSummaryData Summary { get; set; } = new SaveSummaryData();
        public GameSavePayload Payload { get; set; } = new GameSavePayload();
    }

    public sealed class SaveOperationResult
    {
        public bool IsSuccess { get; }
        public string? ErrorCode { get; }
        public string? ErrorMessage { get; }

        private SaveOperationResult(bool isSuccess, string? errorCode, string? errorMessage)
        {
            IsSuccess = isSuccess;
            ErrorCode = errorCode;
            ErrorMessage = errorMessage;
        }

        public static SaveOperationResult Ok() => new SaveOperationResult(true, null, null);

        public static SaveOperationResult Fail(string errorCode, string errorMessage)
            => new SaveOperationResult(false, errorCode, errorMessage);
    }

    public enum SaveLoadStatus
    {
        Success = 0,
        NotFound = 1,
        Corrupted = 2,
        VersionTooNew = 3,
        Failed = 4
    }

    public sealed class SaveLoadResult
    {
        public SaveLoadStatus Status { get; }
        public string? ErrorCode { get; }
        public string? ErrorMessage { get; }
        public bool BackupAvailable { get; }
        public string? LatestAutosaveSlotId { get; }
        public int SchemaVersion { get; }
        public string? BalanceConfigVersion { get; }
        public SaveSummaryData? Summary { get; }
        public GameSavePayload? Payload { get; }

        public bool IsSuccess => Status == SaveLoadStatus.Success && Payload != null;

        private SaveLoadResult(
            SaveLoadStatus status,
            string? errorCode,
            string? errorMessage,
            bool backupAvailable,
            string? latestAutosaveSlotId,
            int schemaVersion,
            string? balanceConfigVersion,
            SaveSummaryData? summary,
            GameSavePayload? payload)
        {
            Status = status;
            ErrorCode = errorCode;
            ErrorMessage = errorMessage;
            BackupAvailable = backupAvailable;
            LatestAutosaveSlotId = latestAutosaveSlotId;
            SchemaVersion = schemaVersion;
            BalanceConfigVersion = balanceConfigVersion;
            Summary = summary;
            Payload = payload;
        }

        public static SaveLoadResult Ok(
            int schemaVersion,
            string balanceConfigVersion,
            SaveSummaryData summary,
            GameSavePayload payload)
            => new SaveLoadResult(
                SaveLoadStatus.Success, null, null, false, null,
                schemaVersion, balanceConfigVersion, summary, payload);

        public static SaveLoadResult NotFound(string slotId)
            => new SaveLoadResult(
                SaveLoadStatus.NotFound, "SAVE_NOT_FOUND", $"Save slot '{slotId}' was not found.",
                false, null, 0, null, null, null);

        public static SaveLoadResult Corrupted(
            string message,
            bool backupAvailable,
            string? latestAutosaveSlotId)
            => new SaveLoadResult(
                SaveLoadStatus.Corrupted, "SAVE_CORRUPTED", message,
                backupAvailable, latestAutosaveSlotId, 0, null, null, null);

        public static SaveLoadResult VersionTooNew(int foundVersion, int supportedVersion)
            => new SaveLoadResult(
                SaveLoadStatus.VersionTooNew,
                "SAVE_VERSION_TOO_NEW",
                $"Save schema version {foundVersion} is newer than supported version {supportedVersion}.",
                false, null, foundVersion, null, null, null);

        public static SaveLoadResult Failed(string errorCode, string message)
            => new SaveLoadResult(
                SaveLoadStatus.Failed, errorCode, message,
                false, null, 0, null, null, null);
    }

    public interface ISaveRepository
    {
        int CurrentSchemaVersion { get; }

        Task<SaveOperationResult> SaveAsync(
            SaveWriteRequest request,
            CancellationToken cancellationToken = default);

        Task<SaveLoadResult> LoadAsync(
            string slotId,
            bool useBackup = false,
            CancellationToken cancellationToken = default);

        IReadOnlyList<SaveSlotSummaryDto> ListSaveSlots();

        Task<SaveOperationResult> DeleteSlotAsync(
            string slotId,
            CancellationToken cancellationToken = default);
    }
}
