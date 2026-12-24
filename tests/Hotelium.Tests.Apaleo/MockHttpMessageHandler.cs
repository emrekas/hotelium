using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Hotelium.Tests.Apaleo
{
    internal sealed class RecordedRequest
    {
        public HttpMethod Method { get; }
        public Uri? RequestUri { get; }
        public string? AuthorizationScheme { get; }
        public string? AuthorizationParameter { get; }
        public string? Body { get; }

        public RecordedRequest(
            HttpMethod method,
            Uri? requestUri,
            string? authorizationScheme,
            string? authorizationParameter,
            string? body)
        {
            Method = method;
            RequestUri = requestUri;
            AuthorizationScheme = authorizationScheme;
            AuthorizationParameter = authorizationParameter;
            Body = body;
        }
    }

    internal sealed class MockHttpMessageHandler : HttpMessageHandler
    {
        private readonly Func<HttpRequestMessage, CancellationToken, Task<HttpResponseMessage>> _responder;
        private readonly List<RecordedRequest> _requests = new List<RecordedRequest>();
        private readonly object _lock = new object();

        public IReadOnlyList<RecordedRequest> Requests
        {
            get
            {
                lock (_lock)
                {
                    return new List<RecordedRequest>(_requests);
                }
            }
        }

        public MockHttpMessageHandler(Func<HttpRequestMessage, HttpResponseMessage> responder)
            : this((req, _) => Task.FromResult(responder(req)))
        {
        }

        public MockHttpMessageHandler(Func<HttpRequestMessage, CancellationToken, Task<HttpResponseMessage>> responder)
        {
            _responder = responder ?? throw new ArgumentNullException(nameof(responder));
        }

        protected override async Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request,
            CancellationToken cancellationToken)
        {
            string? body = null;
            if (request.Content != null)
            {
                body = await request.Content.ReadAsStringAsync(cancellationToken).ConfigureAwait(false);
            }

            lock (_lock)
            {
                _requests.Add(new RecordedRequest(
                    request.Method,
                    request.RequestUri,
                    request.Headers.Authorization?.Scheme,
                    request.Headers.Authorization?.Parameter,
                    body));
            }

            return await _responder(request, cancellationToken).ConfigureAwait(false);
        }

        public static HttpResponseMessage Json(HttpStatusCode statusCode, string json)
            => new HttpResponseMessage(statusCode)
            {
                Content = new StringContent(json, Encoding.UTF8, "application/json")
            };

        public static HttpResponseMessage NoContent()
            => new HttpResponseMessage(HttpStatusCode.NoContent);

        public static HttpResponseMessage Status(HttpStatusCode statusCode)
            => new HttpResponseMessage(statusCode);
    }
}
