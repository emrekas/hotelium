using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using Hotelium.Application.Abstractions;
using Hotelium.Application.Common;
using Hotelium.Application.Services;
using Hotelium.Domain.Common;
using Hotelium.Infrastructure.Apaleo;
using Hotelium.Infrastructure.Persistence;
using NUnit.Framework;

namespace Hotelium.Tests.Application.Fixtures
{
    internal sealed class OfflineGuardDataProvider : IHotelDataProvider
    {
        public string ProviderName => "OfflineGuard";

        public Task<ProviderResult<ProviderConnectionStatus>> TestConnectionAsync(CancellationToken cancellationToken = default)
            => throw new InvalidOperationException("Provider must not be called in offline mode.");

        public Task<ProviderResult<IReadOnlyList<PropertySummaryDto>>> BrowsePropertiesAsync(PropertyBrowserFilter filter, CancellationToken cancellationToken = default)
            => throw new InvalidOperationException("Provider must not be called in offline mode.");

        public Task<ProviderResult<PropertySnapshot>> GetPropertySnapshotAsync(string externalPropertyId, PropertyImportOptions options, CancellationToken cancellationToken = default)
            => throw new InvalidOperationException("Provider must not be called in offline mode.");
    }

    internal sealed class TestHarness : IDisposable
    {
        public string TempRoot { get; }
        public string BalanceConfigPath { get; }
        public DefaultStoragePaths StoragePaths { get; }
        public JsonBalanceConfigLoader ConfigLoader { get; }
        public FilePropertySnapshotCache SnapshotCache { get; }
        public JsonSaveRepository SaveRepository { get; }
        public LocalDemoHotelDataProvider DemoProvider { get; }
        public InProcessGameEventBus EventBus { get; }
        public GameFacade Facade { get; }

        public TestHarness(
            bool enableAutosave = false,
            int autosaveDayInterval = 1,
            BalanceConfig? preloadedConfig = null)
        {
            TempRoot = Path.Combine(Path.GetTempPath(), "HoteliumTests_App_" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(TempRoot);

            BalanceConfigPath = FindBalanceConfigPath();
            StoragePaths = new DefaultStoragePaths(TempRoot, BalanceConfigPath);
            StoragePaths.EnsureDirectories();

            ConfigLoader = new JsonBalanceConfigLoader(StoragePaths);
            SnapshotCache = new FilePropertySnapshotCache(StoragePaths);
            SaveRepository = new JsonSaveRepository(StoragePaths);
            DemoProvider = new LocalDemoHotelDataProvider(() => new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero));
            EventBus = new InProcessGameEventBus();

            Facade = new GameFacade(
                DemoProvider,
                SnapshotCache,
                SaveRepository,
                ConfigLoader,
                EventBus,
                preloadedConfig: preloadedConfig,
                autosaveDayInterval: autosaveDayInterval,
                enableAutosave: enableAutosave,
                enableCommandJournal: true,
                utcNow: () => new DateTimeOffset(2026, 1, 1, 12, 0, 0, TimeSpan.Zero));
        }

        public static string FindBalanceConfigPath()
        {
            string? dir = TestContext.CurrentContext.TestDirectory;
            for (int i = 0; i < 8 && dir != null; i++)
            {
                string candidate = Path.Combine(dir, "config", "balance.json");
                if (File.Exists(candidate))
                {
                    return candidate;
                }

                dir = Directory.GetParent(dir)?.FullName;
            }

            throw new FileNotFoundException("Could not locate config/balance.json from test directory.");
        }

        public BalanceConfig LoadConfig()
        {
            ConfigLoadResult loaded = ConfigLoader.Load();
            Assert.That(loaded.IsSuccess, Is.True, loaded.ErrorMessage);
            return loaded.Config!;
        }

        public void Dispose()
        {
            Facade.Dispose();
            try
            {
                if (Directory.Exists(TempRoot))
                {
                    Directory.Delete(TempRoot, recursive: true);
                }
            }
            catch (IOException)
            {
            }
            catch (UnauthorizedAccessException)
            {
            }
        }
    }
}
