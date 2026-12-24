using System;
using System.IO;
using Hotelium.Application.Abstractions;
using UnityEngine;

namespace Hotelium.Presentation.Bootstrap
{
    /// <summary>
    /// Unity implementation of <see cref="IStoragePaths"/> rooted at <see cref="Application.persistentDataPath"/>.
    /// Balance config resolves user override first, then StreamingAssets/Config/balance.json.
    /// </summary>
    public sealed class UnityStoragePaths : IStoragePaths
    {
        public string DataRoot { get; }
        public string SavesDirectory { get; }
        public string PropertyCacheDirectory { get; }
        public string ConfigFilePath { get; }
        public string LogsDirectory { get; }

        public UnityStoragePaths()
            : this(Path.Combine(UnityEngine.Application.persistentDataPath, "Hotelium"))
        {
        }

        public UnityStoragePaths(string dataRoot)
        {
            if (string.IsNullOrWhiteSpace(dataRoot))
            {
                throw new ArgumentException("Data root must not be empty.", nameof(dataRoot));
            }

            DataRoot = Path.GetFullPath(dataRoot);
            SavesDirectory = Path.Combine(DataRoot, "Saves");
            PropertyCacheDirectory = Path.Combine(DataRoot, "Cache", "Properties");
            LogsDirectory = Path.Combine(DataRoot, "Logs");
            ConfigFilePath = ResolveConfigFilePath(DataRoot);
        }

        public void EnsureDirectories()
        {
            Directory.CreateDirectory(DataRoot);
            Directory.CreateDirectory(SavesDirectory);
            Directory.CreateDirectory(PropertyCacheDirectory);
            Directory.CreateDirectory(LogsDirectory);
        }

        private static string ResolveConfigFilePath(string dataRoot)
        {
            string overridePath = Path.Combine(dataRoot, "Config", "balance.json");
            if (File.Exists(overridePath))
            {
                return overridePath;
            }

            string streamingPath = Path.Combine(UnityEngine.Application.streamingAssetsPath, "Config", "balance.json");
            if (File.Exists(streamingPath))
            {
                return streamingPath;
            }

#if UNITY_EDITOR
            // Repo root fallback when running in Editor before tools/sync-unity-libs.ps1 copies balance.json.
            string repoConfigPath = Path.GetFullPath(Path.Combine(UnityEngine.Application.dataPath, "..", "..", "config", "balance.json"));
            if (File.Exists(repoConfigPath))
            {
                return repoConfigPath;
            }
#endif

            return streamingPath;
        }
    }
}
