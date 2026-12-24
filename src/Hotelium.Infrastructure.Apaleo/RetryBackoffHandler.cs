using System;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading;
using System.Threading.Tasks;

namespace Hotelium.Infrastructure.Apaleo
{
    /// <summary>
    /// Handles Bearer token attachment, a single force-refresh retry on HTTP 401,
    /// and bounded exponential backoff (honoring Retry-After) on HTTP 429, 500, and 503.
    /// </summary>
    public sealed class RetryBackoffHandler : DelegatingHandler
    {
        private readonly IOAuthTokenProvider? _tokenProvider;
        private readonly IDelayProvider _delayProvider;
        private readonly int _maxRetryAttempts;
        private readonly TimeSpan _initialRetryDelay;
        private readonly TimeSpan _maxRetryDelay;
        private readonly Func<DateTimeOffset> _utcNow;

        public RetryBackoffHandler(
            IOAuthTokenProvider? tokenProvider = null,
            IDelayProvider? delayProvider = null,
            int maxRetryAttempts = 2,
            TimeSpan? initialRetryDelay = null,
            TimeSpan? maxRetryDelay = null,
            Func<DateTimeOffset>? utcNow = null)
        {
            _tokenProvider = tokenProvider;
            _delayProvider = delayProvider ?? SystemDelayProvider.Instance;
            _maxRetryAttempts = Math.Max(0, maxRetryAttempts);
            _initialRetryDelay = initialRetryDelay ?? TimeSpan.FromMilliseconds(250);
            _maxRetryDelay = maxRetryDelay ?? TimeSpan.FromSeconds(10);
            _utcNow = utcNow ?? (() => DateTimeOffset.UtcNow);
        }

        public RetryBackoffHandler(
            HttpMessageHandler innerHandler,
            IOAuthTokenProvider? tokenProvider = null,
            IDelayProvider? delayProvider = null,
            int maxRetryAttempts = 2,
            TimeSpan? initialRetryDelay = null,
            TimeSpan? maxRetryDelay = null,
            Func<DateTimeOffset>? utcNow = null)
            : this(tokenProvider, delayProvider, maxRetryAttempts, initialRetryDelay, maxRetryDelay, utcNow)
        {
            InnerHandler = innerHandler ?? throw new ArgumentNullException(nameof(innerHandler));
        }

        protected override async Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request,
            CancellationToken cancellationToken)
        {
            if (request == null)
            {
                throw new ArgumentNullException(nameof(request));
            }

            if (_tokenProvider != null && request.Headers.Authorization == null)
            {
                var tokenResult = await _tokenProvider
                    .GetAccessTokenAsync(forceRefresh: false, cancellationToken)
                    .ConfigureAwait(false);
                if (!tokenResult.IsSuccess || string.IsNullOrEmpty(tokenResult.Value))
                {
                    throw new ApaleoTokenException(
                        tokenResult.ErrorKind,
                        tokenResult.Message ?? "Failed to acquire Apaleo access token.",
                        tokenResult.HttpStatusCode);
                }

                request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", tokenResult.Value);
            }

            int retryAttempt = 0;
            bool tokenRefreshed = false;

            while (true)
            {
                cancellationToken.ThrowIfCancellationRequested();
                HttpResponseMessage response = await base.SendAsync(request, cancellationToken).ConfigureAwait(false);

                if (response.StatusCode == HttpStatusCode.Unauthorized && _tokenProvider != null && !tokenRefreshed)
                {
                    response.Dispose();
                    tokenRefreshed = true;

                    var refreshResult = await _tokenProvider
                        .GetAccessTokenAsync(forceRefresh: true, cancellationToken)
                        .ConfigureAwait(false);
                    if (!refreshResult.IsSuccess || string.IsNullOrEmpty(refreshResult.Value))
                    {
                        throw new ApaleoTokenException(
                            refreshResult.ErrorKind,
                            refreshResult.Message ?? "Failed to refresh Apaleo access token after HTTP 401.",
                            refreshResult.HttpStatusCode);
                    }

                    request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", refreshResult.Value);
                    continue;
                }

                if (IsTransientStatus(response.StatusCode) && retryAttempt < _maxRetryAttempts)
                {
                    TimeSpan delay = ComputeDelay(response, retryAttempt);
                    response.Dispose();
                    retryAttempt++;
                    await _delayProvider.DelayAsync(delay, cancellationToken).ConfigureAwait(false);
                    continue;
                }

                return response;
            }
        }

        private static bool IsTransientStatus(HttpStatusCode statusCode)
        {
            int code = (int)statusCode;
            return code == 429 ||
                   statusCode == HttpStatusCode.InternalServerError ||
                   statusCode == HttpStatusCode.ServiceUnavailable;
        }

        private TimeSpan ComputeDelay(HttpResponseMessage response, int retryAttempt)
        {
            RetryConditionHeaderValue? retryAfter = response.Headers.RetryAfter;
            if (retryAfter != null)
            {
                if (retryAfter.Delta.HasValue)
                {
                    return ClampDelay(retryAfter.Delta.Value);
                }

                if (retryAfter.Date.HasValue)
                {
                    TimeSpan fromDate = retryAfter.Date.Value - _utcNow();
                    return ClampDelay(fromDate);
                }
            }

            double multiplier = Math.Pow(2.0, retryAttempt);
            double millis = _initialRetryDelay.TotalMilliseconds * multiplier;
            if (double.IsNaN(millis) || double.IsInfinity(millis) || millis < 0)
            {
                return TimeSpan.Zero;
            }

            return ClampDelay(TimeSpan.FromMilliseconds(Math.Min(millis, _maxRetryDelay.TotalMilliseconds)));
        }

        private TimeSpan ClampDelay(TimeSpan delay)
        {
            if (delay < TimeSpan.Zero) return TimeSpan.Zero;
            if (delay > _maxRetryDelay) return _maxRetryDelay;
            return delay;
        }
    }
}
