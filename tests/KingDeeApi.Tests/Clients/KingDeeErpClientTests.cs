using System.Net;
using System.Text;
using System.Text.Json.Serialization;
using KingDeeApi.Clients;
using KingDeeApi.Configuration;
using KingDeeApi.Exceptions;
using Microsoft.Extensions.Logging.Abstractions;

namespace KingDeeApi.Tests.Clients;

public sealed class KingDeeErpClientTests
{
    [Fact]
    public async Task PostAsync_ReturnsUnwrappedData()
    {
        var client = CreateClient(
            HttpStatusCode.OK,
            """
            {"data":{"value":"ok"},"errorCode":"","message":null,"status":true}
            """);

        var result = await client.PostAsync<object, TestData>("api/test", new { });

        Assert.Equal("ok", result.Value);
    }

    [Fact]
    public async Task PostAsync_ThrowsBusinessException()
    {
        var client = CreateClient(
            HttpStatusCode.OK,
            """
            {"data":null,"errorCode":"400","message":"failed","status":false}
            """);

        var exception = await Assert.ThrowsAsync<KingDeeApiException>(
            () => client.PostAsync<object, TestData>("api/test", new { }));

        Assert.Equal("400", exception.ErrorCode);
        Assert.Equal("failed", exception.Message);
    }

    [Fact]
    public async Task PostAsync_ThrowsForHttpFailureWithoutExposingBody()
    {
        var client = CreateClient(HttpStatusCode.BadGateway, "sensitive response body");

        var exception = await Assert.ThrowsAsync<KingDeeApiException>(
            () => client.PostAsync<object, TestData>("api/test", new { }));

        Assert.Equal(HttpStatusCode.BadGateway, exception.StatusCode);
        Assert.DoesNotContain("sensitive", exception.Message, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task PostAsync_ThrowsForInvalidJson()
    {
        var client = CreateClient(HttpStatusCode.OK, "not-json");

        await Assert.ThrowsAsync<KingDeeApiException>(
            () => client.PostAsync<object, TestData>("api/test", new { }));
    }

    [Fact]
    public async Task PostAsync_ThrowsWhenSuccessfulResponseHasNoData()
    {
        var client = CreateClient(
            HttpStatusCode.OK,
            """
            {"data":null,"errorCode":"","message":null,"status":true}
            """);

        await Assert.ThrowsAsync<KingDeeApiException>(
            () => client.PostAsync<object, TestData>("api/test", new { }));
    }

    [Fact]
    public async Task PostAsync_UsesExplicitJsonPropertyNames()
    {
        string? requestBody = null;
        var client = CreateClient(
            HttpStatusCode.OK,
            "{\"data\":{\"value\":\"ok\"},\"status\":true}",
            async request => requestBody = await request.Content!.ReadAsStringAsync());

        await client.PostAsync<MaterialRequest, TestData>(
            "api/test",
            new MaterialRequest("V11"));

        Assert.Equal("{\"taxrate_number\":\"V11\"}", requestBody);
    }

    private static KingDeeErpClient CreateClient(
        HttpStatusCode statusCode,
        string content,
        Func<HttpRequestMessage, Task>? onRequest = null)
    {
        var handler = new StubHttpMessageHandler(
            new HttpResponseMessage(statusCode)
            {
                Content = new StringContent(content, Encoding.UTF8, "application/json")
            },
            onRequest);

        return new KingDeeErpClient(
            new HttpClient(handler) { BaseAddress = new Uri("https://example.kingdee.com/") },
            new KingDeeErpOptions { AppId = "app-id" },
            NullLogger<KingDeeErpClient>.Instance);
    }

    private sealed record TestData(string Value);

    private sealed record MaterialRequest(
        [property: JsonPropertyName("taxrate_number")] string TaxRateNumber);

    private sealed class StubHttpMessageHandler : HttpMessageHandler
    {
        private readonly HttpResponseMessage _response;
        private readonly Func<HttpRequestMessage, Task>? _onRequest;

        public StubHttpMessageHandler(
            HttpResponseMessage response,
            Func<HttpRequestMessage, Task>? onRequest)
        {
            _response = response;
            _onRequest = onRequest;
        }

        protected override async Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request,
            CancellationToken cancellationToken)
        {
            if (_onRequest is not null)
            {
                await _onRequest(request);
            }

            return _response;
        }
    }
}
