using System;
using System.IO;
using Hotelium.Application.Abstractions;

namespace Hotelium.Infrastructure.Persistence
{
    public sealed class DefaultStoragePaths : IStoragePaths
    {
        public string DataRoot { get; }
        public string SavesDirectory { get; }
        public string PropertyCacheDirectory { get; }
        public string ConfigFilePath { get; }
        public string LogsDirectory { get; }

        public DefaultStoragePaths()
            : this(ResolveDefaultDataRoot(), ResolveDefaultConfigPath())
        {
        }

        public DefaultStoragePaths(string dataRoot, string? configFilePath = null)
        {
            if (string.IsNullOrWhiteSpace(dataRoot))
            {
                throw new ArgumentException("Data root path must not be null or empty.", nameof(dataRoot));
            }

            DataRoot = Path.GetFullPath(dataRoot);
            SavesDirectory = Path.Combine(DataRoot, "Saves");
            PropertyCacheDirectory = Path.Combine(DataRoot, "Cache", "Properties");
            LogsDirectory = Path.Combine(DataRoot, "Logs");
            ConfigFilePath = string.IsNullOrWhiteSpace(configFilePath)
                ? Path.Combine(DataRoot, "config", "balance.json")
                : Path.GetFullPath(configFilePath);
        }

        public void EnsureDirectories()
        {
            Directory.CreateDirectory(DataRoot);
            Directory.CreateDirectory(SavesDirectory);
            Directory.CreateDirectory(PropertyCacheDirectory);
            Directory.CreateDirectory(LogsDirectory);
        }

        private static string ResolveDefaultDataRoot()
        {
            string localAppData = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
            if (!string.IsNullOrWhiteSpace(localAppData))
            {
                return Path.Combine(localAppData, "Hotelium");
            }

            string appData = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
            if (!string.IsNullOrWhiteSpace(appData))
            {
                return Path.Combine(appData, "Hotelium");
            }

            string userProfile = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
            if (!string.IsNullOrWhiteSpace(userProfile))
            {
                return Path.Combine(userProfile, ".hotelium");
            }

            return Path.Combine(Path.GetTempPath(), "Hotelium");
        }

        private static string ResolveDefaultConfigPath()
        {
            string baseDirCandidate = Path.Combine(AppContext.BaseDirectory, "config", "balance.json");
            if (File.Exists(baseDirCandidate))
            {
                return baseDirCandidate;
            }

            string cwdCandidate = Path.Combine(Directory.GetCurrentDirectory(), "config", "balance.json");
            if (File.Exists(cwdCandidate))
            {
                return cwdCandidate;
            }

            return baseDirCandidate;
        }
    }
}
