using KingDeeApi.Configuration;
using KingDeeApi.Http;
using Microsoft.Extensions.Logging;

namespace KingDeeApi.Clients;

internal sealed class KingDeeErpClient : IKingDeeErpClient
{
    private const string AppIdHeaderName = "x-acgw-appid";
    private const string IdempotencyKeyHeaderName = "Idempotency-Key";

    private readonly HttpClient _httpClient;
    private readonly KingDeeErpOptions _options;
    private readonly ILogger<KingDeeErpClient> _logger;

    public KingDeeErpClient(
        HttpClient httpClient,
        KingDeeErpOptions options,
        ILogger<KingDeeErpClient> logger)
    {
        _httpClient = httpClient;
        _options = options;
        _logger = logger;
    }

    public async Task<TResponse> PostAsync<TRequest, TResponse>(
        string requestPath,
        TRequest request,
        KingDeeRequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default)
    {
        var normalizedPath = NormalizeBusinessPath(requestPath);
        ValidateRequestOptions(requestOptions);

        return await _httpClient.PostKingDeeAsync<TRequest, TResponse>(
            normalizedPath,
            request,
            _logger,
            CreateCustomHeaders(requestOptions),
            cancellationToken);
    }

    private static string NormalizeBusinessPath(string requestPath)
    {
        if (string.IsNullOrWhiteSpace(requestPath))
        {
            throw new ArgumentException("Request path is required.", nameof(requestPath));
        }

        if (Uri.TryCreate(requestPath, UriKind.Absolute, out _))
        {
            throw new ArgumentException("Request path must be relative.", nameof(requestPath));
        }

        var path = requestPath.TrimStart('/');
        return path.StartsWith("kapi/", StringComparison.OrdinalIgnoreCase)
            ? path
            : $"kapi/{path}";
    }

    private static void ValidateRequestOptions(KingDeeRequestOptions? requestOptions)
    {
        if (requestOptions?.IdempotencyKey is not null &&
            string.IsNullOrWhiteSpace(requestOptions.IdempotencyKey))
        {
            throw new ArgumentException(
                "IdempotencyKey cannot be empty when specified.",
                nameof(requestOptions));
        }
    }

    private IReadOnlyCollection<(string Name, string Value)>? CreateCustomHeaders(
        KingDeeRequestOptions? requestOptions)
    {
        if (requestOptions is null)
        {
            return null;
        }

        var headers = new List<(string Name, string Value)>(2);

        if (requestOptions.IdempotencyKey is not null)
        {
            headers.Add((IdempotencyKeyHeaderName, requestOptions.IdempotencyKey));
        }

        if (requestOptions.IncludeAppId)
        {
            headers.Add((AppIdHeaderName, _options.AppId));
        }

        return headers;
    }
}
