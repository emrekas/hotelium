using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace Hotelium.Application.Abstractions
{
    public enum CacheLoadStatus
    {
        Success = 0,
        NotFound = 1,
        Corrupted = 2,
        Failed = 3
    }

    public sealed class CacheLoadResult
    {
        public CacheLoadStatus Status { get; }
        public PropertySnapshot? Snapshot { get; }
        public string? ErrorMessage { get; }

        public bool IsSuccess => Status == CacheLoadStatus.Success && Snapshot != null;

        private CacheLoadResult(CacheLoadStatus status, PropertySnapshot? snapshot, string? errorMessage)
        {
            Status = status;
            Snapshot = snapshot;
            ErrorMessage = errorMessage;
        }

        public static CacheLoadResult Ok(PropertySnapshot snapshot)
            => new CacheLoadResult(CacheLoadStatus.Success, snapshot, null);

        public static CacheLoadResult NotFound(string message)
            => new CacheLoadResult(CacheLoadStatus.NotFound, null, message);

        public static CacheLoadResult Corrupted(string message)
            => new CacheLoadResult(CacheLoadStatus.Corrupted, null, message);

        public static CacheLoadResult Failed(string message)
            => new CacheLoadResult(CacheLoadStatus.Failed, null, message);
    }

    public interface IPropertySnapshotCache
    {
        Task<SaveOperationResult> SaveAsync(
            PropertySnapshot snapshot,
            CancellationToken cancellationToken = default);

        Task<CacheLoadResult> LoadAsync(
            string providerName,
            string externalPropertyId,
            CancellationToken cancellationToken = default);

        IReadOnlyList<CachedPropertySummaryDto> ListCachedProperties();

        bool Exists(string providerName, string externalPropertyId);

        Task<SaveOperationResult> DeleteAsync(
            string providerName,
            string externalPropertyId,
            CancellationToken cancellationToken = default);
    }
}
