using Hotelium.Domain.Common;

namespace Hotelium.Application.Abstractions
{
    public sealed class ConfigLoadResult
    {
        public bool IsSuccess { get; }
        public BalanceConfig? Config { get; }
        public string? ErrorMessage { get; }
        public string SourcePath { get; }

        private ConfigLoadResult(bool isSuccess, BalanceConfig? config, string sourcePath, string? errorMessage)
        {
            IsSuccess = isSuccess;
            Config = config;
            SourcePath = sourcePath;
            ErrorMessage = errorMessage;
        }

        public static ConfigLoadResult Ok(BalanceConfig config, string sourcePath)
            => new ConfigLoadResult(true, config, sourcePath, null);

        public static ConfigLoadResult Fail(string sourcePath, string errorMessage)
            => new ConfigLoadResult(false, null, sourcePath, errorMessage);
    }

    /// <summary>
    /// Loads externalized GDD §12 balance configuration (NFR-010).
    /// </summary>
    public interface IGameConfigLoader
    {
        ConfigLoadResult Load(string? overrideFilePath = null);
    }
}
