using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using KingDeeApi.Exceptions;
using KingDeeApi.Models.Common;
using Microsoft.Extensions.Logging;

namespace KingDeeApi.Http;

internal static class KingDeeHttpClientExtensions
{
    public static async Task<TData> PostKingDeeAsync<TRequest, TData>(
        this HttpClient httpClient,
        string requestUri,
        TRequest request,
        ILogger logger,
        IReadOnlyCollection<(string Name, string Value)>? customHeaders = null,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(httpClient);
        ArgumentException.ThrowIfNullOrWhiteSpace(requestUri);
        ArgumentNullException.ThrowIfNull(request);
        ArgumentNullException.ThrowIfNull(logger);

        var json = JsonSerializer.Serialize(request, KingDeeJson.SerializerOptions);
        using var content = new StringContent(json, Encoding.UTF8);
        content.Headers.ContentType = new MediaTypeHeaderValue("application/json");
        using var requestMessage = new HttpRequestMessage(HttpMethod.Post, requestUri)
        {
            Content = content
        };

        if (customHeaders is not null)
        {
            foreach (var (name, value) in customHeaders)
            {
                requestMessage.Headers.TryAddWithoutValidation(name, value);
            }
        }

        logger.LogDebug("Sending Kingdee API request POST {RequestUri}.", requestUri);

        using var response = await httpClient.SendAsync(requestMessage, cancellationToken);
        var responseContent = await response.Content.ReadAsStringAsync(cancellationToken);

        if (!response.IsSuccessStatusCode)
        {
            var responseDetail = requestUri.Contains("/oauth2/", StringComparison.OrdinalIgnoreCase)
                ? "Authentication response body omitted."
                : responseContent;

            logger.LogWarning(
                "Kingdee API request POST {RequestUri} failed with HTTP {StatusCode}. Response: {Response}",
                requestUri,
                (int)response.StatusCode,
                responseDetail);

            throw new KingDeeApiException(
                $"Kingdee API returned HTTP {(int)response.StatusCode}: {responseDetail}",
                response.StatusCode);
        }

        KingDeeResponse<TData>? envelope;
        try
        {
            envelope = JsonSerializer.Deserialize<KingDeeResponse<TData>>(
                responseContent,
                KingDeeJson.SerializerOptions);
        }
        catch (JsonException exception)
        {
            logger.LogWarning(
                exception,
                "Kingdee API request POST {RequestUri} returned invalid JSON.",
                requestUri);

            throw new KingDeeApiException(
                "Kingdee API returned invalid JSON.",
                response.StatusCode,
                innerException: exception);
        }

        if (envelope is null)
        {
            throw new KingDeeApiException(
                "Kingdee API returned an empty response.",
                response.StatusCode);
        }

        if (!envelope.Status)
        {
            logger.LogWarning(
                "Kingdee API request POST {RequestUri} failed with business error {ErrorCode}.",
                requestUri,
                envelope.ErrorCode);

            throw new KingDeeApiException(
                string.IsNullOrWhiteSpace(envelope.Message)
                    ? "Kingdee API reported a business error."
                    : envelope.Message,
                response.StatusCode,
                envelope.ErrorCode);
        }

        return envelope.Data ?? throw new KingDeeApiException(
            "Kingdee API returned no data.",
            response.StatusCode,
            envelope.ErrorCode);
    }
}
