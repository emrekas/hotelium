using System;
using System.Collections.Generic;
using System.IO;
using Hotelium.Application.Abstractions;
using Newtonsoft.Json;

namespace Hotelium.Infrastructure.Apaleo
{
    /// <summary>
    /// Resolves Apaleo client credentials without committing secrets or writing them to saves (NFR-005).
    /// Precedence: in-memory session override -> environment variables -> gitignored apaleo.local.json -> null.
    /// </summary>
    public sealed class EnvironmentAndFileCredentialProvider : ICredentialProvider
    {
        public const string ClientIdEnvVar = "HOTELIUM_APALEO_CLIENT_ID";
        public const string ClientSecretEnvVar = "HOTELIUM_APALEO_CLIENT_SECRET";
        public const string BaseUrlEnvVar = "HOTELIUM_APALEO_BASE_URL";
        public const string TokenUrlEnvVar = "HOTELIUM_APALEO_TOKEN_URL";
        public const string DefaultLocalFileName = "apaleo.local.json";

        private readonly Func<string, string?> _environmentGetter;
        private readonly IReadOnlyList<string> _localFilePaths;
        private readonly object _sync = new object();
        private ProviderCredentials? _sessionCredentials;

        public EnvironmentAndFileCredentialProvider()
            : this(
                Environment.GetEnvironmentVariable,
                BuildDefaultLocalFilePaths())
        {
        }

        public EnvironmentAndFileCredentialProvider(
            Func<string, string?> environmentGetter,
            IReadOnlyList<string> localFilePaths)
        {
            _environmentGetter = environmentGetter ?? throw new ArgumentNullException(nameof(environmentGetter));
            _localFilePaths = localFilePaths ?? throw new ArgumentNullException(nameof(localFilePaths));
        }

        public ProviderCredentials? GetCredentials()
        {
            // 1. In-memory session override
            lock (_sync)
            {
                if (_sessionCredentials != null && _sessionCredentials.HasClientCredentials)
                {
                    return _sessionCredentials;
                }
            }

            // 2. Environment variables
            string? envClientId = NormalizeOptional(_environmentGetter(ClientIdEnvVar));
            string? envClientSecret = NormalizeOptional(_environmentGetter(ClientSecretEnvVar));
            if (envClientId != null && envClientSecret != null)
            {
                return new ProviderCredentials(
                    envClientId,
                    envClientSecret,
                    NormalizeOptional(_environmentGetter(BaseUrlEnvVar)),
                    NormalizeOptional(_environmentGetter(TokenUrlEnvVar)),
                    "environment");
            }

            // 3. Gitignored local JSON file
            for (int i = 0; i < _localFilePaths.Count; i++)
            {
                string path = _localFilePaths[i];
                if (string.IsNullOrWhiteSpace(path))
                {
                    continue;
                }

                ProviderCredentials? fileCredentials = TryReadFromFile(path);
                if (fileCredentials != null)
                {
                    return fileCredentials;
                }
            }

            // 4. Not configured
            return null;
        }

        public void SetSessionCredentials(ProviderCredentials? credentials)
        {
            lock (_sync)
            {
                _sessionCredentials = credentials;
            }
        }

        public void ClearSessionCredentials()
        {
            lock (_sync)
            {
                _sessionCredentials = null;
            }
        }

        private static IReadOnlyList<string> BuildDefaultLocalFilePaths()
        {
            var paths = new List<string>(2);
            try
            {
                string cwd = Directory.GetCurrentDirectory();
                if (!string.IsNullOrWhiteSpace(cwd))
                {
                    paths.Add(Path.Combine(cwd, DefaultLocalFileName));
                }
            }
            catch
            {
                // Ignore environments where current directory is unavailable.
            }

            string baseDir = AppContext.BaseDirectory;
            if (!string.IsNullOrWhiteSpace(baseDir))
            {
                string candidate = Path.Combine(baseDir, DefaultLocalFileName);
                if (!paths.Exists(p => string.Equals(p, candidate, StringComparison.OrdinalIgnoreCase)))
                {
                    paths.Add(candidate);
                }
            }

            return paths;
        }

        private static ProviderCredentials? TryReadFromFile(string path)
        {
            try
            {
                if (!File.Exists(path))
                {
                    return null;
                }

                string json = File.ReadAllText(path);
                if (string.IsNullOrWhiteSpace(json))
                {
                    return null;
                }

                LocalCredentialFileModel? parsed = JsonConvert.DeserializeObject<LocalCredentialFileModel>(json);
                if (parsed == null)
                {
                    return null;
                }

                string? clientId = NormalizeOptional(parsed.ClientId);
                string? clientSecret = NormalizeOptional(parsed.ClientSecret);
                if (clientId == null || clientSecret == null)
                {
                    return null;
                }

                return new ProviderCredentials(
                    clientId,
                    clientSecret,
                    NormalizeOptional(parsed.BaseUrl),
                    NormalizeOptional(parsed.TokenUrl),
                    $"file:{Path.GetFileName(path)}");
            }
            catch
            {
                return null;
            }
        }

        private static string? NormalizeOptional(string? value)
            => string.IsNullOrWhiteSpace(value) ? null : value!.Trim();

        private sealed class LocalCredentialFileModel
        {
            [JsonProperty("clientId")]
            public string? ClientId { get; set; }

            [JsonProperty("clientSecret")]
            public string? ClientSecret { get; set; }

            [JsonProperty("baseUrl")]
            public string? BaseUrl { get; set; }

            [JsonProperty("tokenUrl")]
            public string? TokenUrl { get; set; }
        }
    }
}
