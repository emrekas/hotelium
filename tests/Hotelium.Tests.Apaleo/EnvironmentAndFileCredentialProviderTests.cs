using System;
using System.Collections.Generic;
using System.IO;
using Hotelium.Application.Abstractions;
using Hotelium.Infrastructure.Apaleo;
using NUnit.Framework;

namespace Hotelium.Tests.Apaleo
{
    [TestFixture]
    public sealed class EnvironmentAndFileCredentialProviderTests
    {
        private string _tempDir = string.Empty;

        [SetUp]
        public void SetUp()
        {
            _tempDir = Path.Combine(Path.GetTempPath(), "hotelium-apaleo-tests-" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(_tempDir);
        }

        [TearDown]
        public void TearDown()
        {
            if (Directory.Exists(_tempDir))
            {
                Directory.Delete(_tempDir, recursive: true);
            }
        }

        [Test]
        public void GetCredentials_FollowsPrecedence_Session_Env_File_Null()
        {
            string localFile = Path.Combine(_tempDir, "apaleo.local.json");
            File.WriteAllText(localFile, @"{
                ""clientId"": ""file-id"",
                ""clientSecret"": ""file-secret"",
                ""baseUrl"": ""https://file-api.example.test"",
                ""tokenUrl"": ""https://file-auth.example.test/token""
            }");

            var env = new Dictionary<string, string?>
            {
                [EnvironmentAndFileCredentialProvider.ClientIdEnvVar] = "env-id",
                [EnvironmentAndFileCredentialProvider.ClientSecretEnvVar] = "env-secret",
                [EnvironmentAndFileCredentialProvider.BaseUrlEnvVar] = "https://env-api.example.test",
                [EnvironmentAndFileCredentialProvider.TokenUrlEnvVar] = "https://env-auth.example.test/token"
            };

            var provider = new EnvironmentAndFileCredentialProvider(
                key => env.TryGetValue(key, out string? value) ? value : null,
                new[] { localFile });

            // 1. Session wins over env and file
            provider.SetSessionCredentials(new ProviderCredentials(
                "session-id",
                "session-secret",
                "https://session-api.example.test",
                "https://session-auth.example.test/token",
                "session"));
            ProviderCredentials? fromSession = provider.GetCredentials();
            Assert.That(fromSession, Is.Not.Null);
            Assert.That(fromSession!.ClientId, Is.EqualTo("session-id"));
            Assert.That(fromSession.ClientSecret, Is.EqualTo("session-secret"));
            Assert.That(fromSession.SourceDescription, Is.EqualTo("session"));

            // 2. Clearing session falls back to environment
            provider.ClearSessionCredentials();
            ProviderCredentials? fromEnv = provider.GetCredentials();
            Assert.That(fromEnv, Is.Not.Null);
            Assert.That(fromEnv!.ClientId, Is.EqualTo("env-id"));
            Assert.That(fromEnv.BaseUrl, Is.EqualTo("https://env-api.example.test"));
            Assert.That(fromEnv.TokenUrl, Is.EqualTo("https://env-auth.example.test/token"));
            Assert.That(fromEnv.SourceDescription, Is.EqualTo("environment"));

            // 3. Clearing env falls back to local file
            env.Clear();
            ProviderCredentials? fromFile = provider.GetCredentials();
            Assert.That(fromFile, Is.Not.Null);
            Assert.That(fromFile!.ClientId, Is.EqualTo("file-id"));
            Assert.That(fromFile.ClientSecret, Is.EqualTo("file-secret"));
            Assert.That(fromFile.BaseUrl, Is.EqualTo("https://file-api.example.test"));
            Assert.That(fromFile.TokenUrl, Is.EqualTo("https://file-auth.example.test/token"));
            Assert.That(fromFile.SourceDescription, Is.EqualTo("file:apaleo.local.json"));

            // 4. Removing file returns null
            File.Delete(localFile);
            Assert.That(provider.GetCredentials(), Is.Null);
        }

        [Test]
        public void GetCredentials_IgnoresMalformedLocalJson_AndReturnsNull()
        {
            string localFile = Path.Combine(_tempDir, "apaleo.local.json");
            File.WriteAllText(localFile, "{ invalid json");

            var provider = new EnvironmentAndFileCredentialProvider(_ => null, new[] { localFile });

            Assert.That(provider.GetCredentials(), Is.Null);
        }
    }
}
