using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading.Tasks;
using Hotelium.Application.Abstractions;
using Hotelium.Infrastructure.Apaleo;
using NUnit.Framework;

namespace Hotelium.Tests.Apaleo
{
    [TestFixture]
    public sealed class OAuthAndRetryHandlerTests
    {
        private static ICredentialProvider FixedCredentials(
            string clientId = "cid",
            string clientSecret = "super-secret-value",
            string baseUrl = "https://api.example.test",
            string tokenUrl = "https://auth.example.test/connect/token")
        {
            var provider = new EnvironmentAndFileCredentialProvider(_ => null, Array.Empty<string>());
            provider.SetSessionCredentials(new ProviderCredentials(clientId, clientSecret, baseUrl, tokenUrl, "test"));
            return provider;
        }

        [Test]
        public async Task TokenProvider_CachesUntilExpiryMargin_AndRefreshesOnForceOrExpiry()
        {
            DateTimeOffset now = new DateTimeOffset(2026, 5, 1, 12, 0, 0, TimeSpan.Zero);
            int counter = 0;
            var tokenHandler = new MockHttpMessageHandler(_ =>
            {
                counter++;
                return MockHttpMessageHandler.Json(
                    HttpStatusCode.OK,
                    $@"{{""access_token"":""tok-{counter}"",""expires_in"":300,""token_type"":""Bearer""}}");
            });

            var options = new ApaleoOptions
            {
                TokenUrl = "https://auth.example.test/connect/token",
                TokenExpiryMargin = TimeSpan.FromSeconds(60)
            };

            using var tokenProvider = new OAuthClientCredentialsTokenProvider(
                options,
                FixedCredentials(),
                tokenHandler,
                () => now);

            var r1 = await tokenProvider.GetAccessTokenAsync();
            var r2 = await tokenProvider.GetAccessTokenAsync();
            Assert.That(r1.IsSuccess && r2.IsSuccess, Is.True);
            Assert.That(r1.Value, Is.EqualTo("tok-1"));
            Assert.That(r2.Value, Is.EqualTo("tok-1"));
            Assert.That(counter, Is.EqualTo(1));

            // Advance inside expiry margin (241s elapsed of 300s, margin 60s)
            now = now.AddSeconds(241);
            var r3 = await tokenProvider.GetAccessTokenAsync();
            Assert.That(r3.Value, Is.EqualTo("tok-2"));
            Assert.That(counter, Is.EqualTo(2));

            // Force refresh
            var r4 = await tokenProvider.GetAccessTokenAsync(forceRefresh: true);
            Assert.That(r4.Value, Is.EqualTo("tok-3"));
            Assert.That(counter, Is.EqualTo(3));

            // Verify scopes are strictly read-only
            Assert.That(tokenHandler.Requests[0].Method, Is.EqualTo(HttpMethod.Post));
            Assert.That(tokenHandler.Requests[0].Body, Does.Contain("grant_type=client_credentials"));
            Assert.That(tokenHandler.Requests[0].Body, Does.Not.Contain("manage"));
            Assert.That(tokenHandler.Requests[0].Body, Does.Not.Contain("admin"));
            Assert.That(tokenHandler.Requests[0].Body, Does.Not.Contain("reservations"));
        }

        [Test]
        public async Task TokenProvider_OmitsScopeByDefault_AndSendsReadOnlyScopesWhenExplicitlyEnabled()
        {
            var defaultOptions = new ApaleoOptions();
            Assert.That(defaultOptions.BaseUrl, Is.EqualTo("https://api.apaleo.com"));
            Assert.That(defaultOptions.TokenUrl, Is.EqualTo("https://identity.apaleo.com/connect/token"));
            Assert.That(defaultOptions.SendExplicitScopes, Is.False);
            Assert.That(defaultOptions.BuildScopeString(), Is.Empty);

            var tokenHandler = new MockHttpMessageHandler(_ => MockHttpMessageHandler.Json(
                HttpStatusCode.OK,
                @"{""access_token"":""tok-default"",""expires_in"":3600,""token_type"":""Bearer""}"));

            var credsNoUrlOverride = new EnvironmentAndFileCredentialProvider(_ => null, Array.Empty<string>());
            credsNoUrlOverride.SetSessionCredentials(new ProviderCredentials("cid", "secret-val"));

            using (var tokenProvider = new OAuthClientCredentialsTokenProvider(defaultOptions, credsNoUrlOverride, tokenHandler))
            {
                var res = await tokenProvider.GetAccessTokenAsync();
                Assert.That(res.IsSuccess, Is.True);
            }

            Assert.That(tokenHandler.Requests, Has.Count.EqualTo(1));
            Assert.That(tokenHandler.Requests[0].RequestUri!.AbsoluteUri, Is.EqualTo("https://identity.apaleo.com/connect/token"));
            Assert.That(tokenHandler.Requests[0].Body, Does.Contain("grant_type=client_credentials"));
            Assert.That(tokenHandler.Requests[0].Body, Does.Not.Contain("scope="));

            var explicitOptions = new ApaleoOptions { SendExplicitScopes = true };
            Assert.That(explicitOptions.BuildScopeString(), Is.EqualTo("unitgroups.read units.read rateplans.read rates.read"));
            using (var tokenProvider = new OAuthClientCredentialsTokenProvider(explicitOptions, credsNoUrlOverride, tokenHandler))
            {
                var res = await tokenProvider.GetAccessTokenAsync();
                Assert.That(res.IsSuccess, Is.True);
            }

            Assert.That(tokenHandler.Requests, Has.Count.EqualTo(2));
            Assert.That(tokenHandler.Requests[1].Body, Does.Contain("scope="));
            Assert.That(tokenHandler.Requests[1].Body, Does.Contain("unitgroups.read"));
            Assert.That(tokenHandler.Requests[1].Body, Does.Not.Contain("manage"));
            Assert.That(tokenHandler.Requests[1].Body, Does.Not.Contain("admin"));
            Assert.That(tokenHandler.Requests[1].Body, Does.Not.Contain("reservations"));
        }

        [Test]
        public async Task TokenProvider_RejectsPendingPlaceholder_AndDoesNotLeakSecretOnError()
        {
            var tokenHandler = new MockHttpMessageHandler(_ => MockHttpMessageHandler.Status(HttpStatusCode.Unauthorized));
            var badOptions = new ApaleoOptions { TokenUrl = ApaleoOptions.PendingTokenUrlPlaceholder };
            var credsNoUrl = new EnvironmentAndFileCredentialProvider(_ => null, Array.Empty<string>());
            credsNoUrl.SetSessionCredentials(new ProviderCredentials("cid", "super-secret-value"));

            using var unconfigured = new OAuthClientCredentialsTokenProvider(badOptions, credsNoUrl, tokenHandler);
            var pendingRes = await unconfigured.GetAccessTokenAsync();
            Assert.That(pendingRes.IsSuccess, Is.False);
            Assert.That(pendingRes.ErrorKind, Is.EqualTo(ProviderErrorKind.InvalidConfiguration));

            using var unauthorized = new OAuthClientCredentialsTokenProvider(
                new ApaleoOptions(),
                FixedCredentials(),
                tokenHandler);
            var authRes = await unauthorized.GetAccessTokenAsync();
            Assert.That(authRes.IsSuccess, Is.False);
            Assert.That(authRes.ErrorKind, Is.EqualTo(ProviderErrorKind.Unauthorized));
            Assert.That(authRes.Message, Does.Not.Contain("super-secret-value"));
        }

        [Test]
        public async Task RetryBackoffHandler_RefreshesTokenExactlyOnceOn401()
        {
            int tokenCalls = 0;
            var tokenHandler = new MockHttpMessageHandler(_ =>
            {
                tokenCalls++;
                return MockHttpMessageHandler.Json(
                    HttpStatusCode.OK,
                    $@"{{""access_token"":""tok-{tokenCalls}"",""expires_in"":3600}}");
            });

            int apiCalls = 0;
            var apiHandler = new MockHttpMessageHandler(_ =>
            {
                apiCalls++;
                return apiCalls == 1
                    ? MockHttpMessageHandler.Status(HttpStatusCode.Unauthorized)
                    : MockHttpMessageHandler.Json(HttpStatusCode.OK, "{}");
            });

            using var tokenProvider = new OAuthClientCredentialsTokenProvider(
                new ApaleoOptions(),
                FixedCredentials(),
                tokenHandler);
            using var handler = new RetryBackoffHandler(apiHandler, tokenProvider);
            using var client = new HttpClient(handler);

            using HttpResponseMessage response = await client.GetAsync("https://api.example.test/inventory/v1/properties");

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(tokenCalls, Is.EqualTo(2));
            Assert.That(apiCalls, Is.EqualTo(2));
            Assert.That(apiHandler.Requests[0].AuthorizationParameter, Is.EqualTo("tok-1"));
            Assert.That(apiHandler.Requests[1].AuthorizationParameter, Is.EqualTo("tok-2"));
        }

        [Test]
        public async Task RetryBackoffHandler_StopsAfterSingleRefreshWhen401Persists()
        {
            int tokenCalls = 0;
            var tokenHandler = new MockHttpMessageHandler(_ =>
            {
                tokenCalls++;
                return MockHttpMessageHandler.Json(
                    HttpStatusCode.OK,
                    $@"{{""access_token"":""tok-{tokenCalls}"",""expires_in"":3600}}");
            });

            int apiCalls = 0;
            var apiHandler = new MockHttpMessageHandler(_ =>
            {
                apiCalls++;
                return MockHttpMessageHandler.Status(HttpStatusCode.Unauthorized);
            });

            using var tokenProvider = new OAuthClientCredentialsTokenProvider(
                new ApaleoOptions(),
                FixedCredentials(),
                tokenHandler);
            using var handler = new RetryBackoffHandler(apiHandler, tokenProvider);
            using var client = new HttpClient(handler);

            using HttpResponseMessage response = await client.GetAsync("https://api.example.test/inventory/v1/properties");

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.Unauthorized));
            Assert.That(tokenCalls, Is.EqualTo(2)); // initial + 1 refresh
            Assert.That(apiCalls, Is.EqualTo(2));   // initial + 1 retry
        }

        [Test]
        public async Task RetryBackoffHandler_Retries429WithRetryAfter_And503WithExponentialBackoff()
        {
            var delays = new List<TimeSpan>();
            var fakeDelay = new DelegateDelayProvider((d, _) =>
            {
                delays.Add(d);
                return Task.CompletedTask;
            });

            DateTimeOffset now = new DateTimeOffset(2026, 6, 1, 10, 0, 0, TimeSpan.Zero);
            int attempt = 0;
            var apiHandler = new MockHttpMessageHandler(_ =>
            {
                attempt++;
                if (attempt == 1)
                {
                    var r429 = new HttpResponseMessage((HttpStatusCode)429);
                    r429.Headers.RetryAfter = new RetryConditionHeaderValue(TimeSpan.FromSeconds(3));
                    return r429;
                }

                if (attempt == 2)
                {
                    return new HttpResponseMessage(HttpStatusCode.ServiceUnavailable);
                }

                return MockHttpMessageHandler.Json(HttpStatusCode.OK, "{}");
            });

            using var handler = new RetryBackoffHandler(
                apiHandler,
                tokenProvider: null,
                delayProvider: fakeDelay,
                maxRetryAttempts: 2,
                initialRetryDelay: TimeSpan.FromMilliseconds(200),
                maxRetryDelay: TimeSpan.FromSeconds(10),
                utcNow: () => now);
            using var client = new HttpClient(handler);

            using HttpResponseMessage response = await client.GetAsync("https://api.example.test/inventory/v1/properties");

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(attempt, Is.EqualTo(3));
            Assert.That(delays, Has.Count.EqualTo(2));
            Assert.That(delays[0], Is.EqualTo(TimeSpan.FromSeconds(3)));
            // Attempt index for second retry is 1 -> 200ms * 2^1 = 400ms
            Assert.That(delays[1], Is.EqualTo(TimeSpan.FromMilliseconds(400)));
        }
    }
}
