using System;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;

namespace Hotelium.Infrastructure.Apaleo
{
    /// <summary>
    /// Structural safety guard enforcing strictly read-only HTTP GET calls on the Apaleo API client (FR-003, ADR-015).
    /// OAuth token POST calls run on a separate dedicated HttpClient so this handler unconditionally rejects non-GET methods.
    /// </summary>
    public sealed class ReadOnlyGuardHandler : DelegatingHandler
    {
        public ReadOnlyGuardHandler()
        {
        }

        public ReadOnlyGuardHandler(HttpMessageHandler innerHandler)
            : base(innerHandler ?? throw new ArgumentNullException(nameof(innerHandler)))
        {
        }

        protected override Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request,
            CancellationToken cancellationToken)
        {
            if (request == null)
            {
                throw new ArgumentNullException(nameof(request));
            }

            if (request.Method != HttpMethod.Get)
            {
                throw new InvalidOperationException(
                    $"ReadOnlyGuardHandler blocked disallowed HTTP method '{request.Method.Method}' to '{request.RequestUri}'. Only GET is permitted.");
            }

            return base.SendAsync(request, cancellationToken);
        }
    }
}
