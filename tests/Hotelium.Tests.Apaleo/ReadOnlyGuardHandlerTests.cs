using System;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using Hotelium.Infrastructure.Apaleo;
using NUnit.Framework;

namespace Hotelium.Tests.Apaleo
{
    [TestFixture]
    public sealed class ReadOnlyGuardHandlerTests
    {
        [Test]
        public async Task SendAsync_AllowsGet()
        {
            var inner = new MockHttpMessageHandler(_ => MockHttpMessageHandler.Status(HttpStatusCode.OK));
            using var guard = new ReadOnlyGuardHandler(inner);
            using var client = new HttpClient(guard);

            using HttpResponseMessage response = await client.GetAsync("https://example.test/inventory/v1/properties");

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(inner.Requests, Has.Count.EqualTo(1));
            Assert.That(inner.Requests[0].Method, Is.EqualTo(HttpMethod.Get));
        }

        [TestCase("POST")]
        [TestCase("PUT")]
        [TestCase("PATCH")]
        [TestCase("DELETE")]
        [TestCase("HEAD")]
        [TestCase("OPTIONS")]
        public void SendAsync_BlocksNonGetMethods_WithoutCallingInnerHandler(string methodName)
        {
            var inner = new MockHttpMessageHandler(_ => MockHttpMessageHandler.Status(HttpStatusCode.OK));
            using var guard = new ReadOnlyGuardHandler(inner);
            using var client = new HttpClient(guard);
            using var request = new HttpRequestMessage(new HttpMethod(methodName), "https://example.test/booking/v1/bookings");

            InvalidOperationException? ex = Assert.ThrowsAsync<InvalidOperationException>(
                async () => await client.SendAsync(request));

            Assert.That(ex, Is.Not.Null);
            Assert.That(ex!.Message, Does.Contain(methodName));
            Assert.That(inner.Requests, Is.Empty);
        }
    }
}
