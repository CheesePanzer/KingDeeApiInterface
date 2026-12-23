using System.Globalization;
using KingDeeApi.Authentication.Models;
using KingDeeApi.Configuration;
using KingDeeApi.Exceptions;
using KingDeeApi.Http;
using Microsoft.Extensions.Logging;

namespace KingDeeApi.Authentication;

internal sealed class KingDeeTokenManager : IDisposable
{
    public const string HttpClientName = "KingDeeApi.Authentication";

    private const string GetTokenPath = "kapi/oauth2/getToken";
    private const string VerifyTokenPath = "kapi/oauth2/verifyToken";
    private static readonly TimeSpan RefreshWindow = TimeSpan.FromMinutes(5);

    private readonly IKingDeeTokenStore _tokenStore;
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly KingDeeErpOptions _options;
    private readonly ILogger<KingDeeTokenManager> _logger;
    private readonly SemaphoreSlim _authenticationLock = new(1, 1);

    public KingDeeTokenManager(
        IKingDeeTokenStore tokenStore,
        IHttpClientFactory httpClientFactory,
        KingDeeErpOptions options,
        ILogger<KingDeeTokenManager> logger)
    {
        _tokenStore = tokenStore;
        _httpClientFactory = httpClientFactory;
        _options = options;
        _logger = logger;
    }

    public async ValueTask<KingDeeAccessToken> GetValidTokenAsync(
        CancellationToken cancellationToken = default)
    {
        var token = await _tokenStore.GetTokenAsync(cancellationToken);
        if (IsUsable(token))
        {
            return token!;
        }

        await _authenticationLock.WaitAsync(cancellationToken);
        try
        {
            token = await _tokenStore.GetTokenAsync(cancellationToken);
            if (IsUsable(token))
            {
                return token!;
            }

            _logger.LogInformation("Kingdee access token is missing or near expiry; re-authenticating.");

            var newToken = await RequestTokenAsync(cancellationToken);
            await _tokenStore
                .AddOrUpdateTokenAsync(newToken, cancellationToken);

            return newToken;
        }
        finally
        {
            _authenticationLock.Release();
        }
    }

    public async ValueTask MarkRejectedAsync(
        string rejectedToken,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(rejectedToken))
        {
            throw new ArgumentException("Rejected token is required.", nameof(rejectedToken));
        }

        await _authenticationLock.WaitAsync(cancellationToken);
        try
        {
            var current = await _tokenStore.GetTokenAsync(cancellationToken);
            if (current is null || !string.Equals(current.Value, rejectedToken, StringComparison.Ordinal))
            {
                return;
            }

            _logger.LogWarning("The current Kingdee access token was rejected by the server.");
            var expired = new KingDeeAccessToken(current.Value, DateTimeOffset.MinValue);
            await _tokenStore
                .AddOrUpdateTokenAsync(expired, cancellationToken);
        }
        finally
        {
            _authenticationLock.Release();
        }
    }

    public void Dispose() => _authenticationLock.Dispose();

    internal Task<VerifyTokenData> VerifyTokenAsync(
        string token,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(token))
        {
            throw new ArgumentException("Token is required.", nameof(token));
        }

        var request = new VerifyTokenRequest(
            _options.AppId,
            "access_token",
            token,
            _options.AccountId,
            CreateNonce(),
            CreateTimestamp());

        return PostAuthenticationAsync<VerifyTokenRequest, VerifyTokenData>(
            VerifyTokenPath,
            request,
            cancellationToken);
    }

    private async Task<KingDeeAccessToken> RequestTokenAsync(
        CancellationToken cancellationToken)
    {
        var request = new GetTokenRequest(
            _options.AppId,
            _options.AppSecret,
            _options.Username,
            _options.AccountId,
            _options.Language,
            CreateNonce(),
            CreateTimestamp());

        _logger.LogInformation("Requesting a new Kingdee access token.");

        var data = await PostAuthenticationAsync<GetTokenRequest, GetTokenData>(
            GetTokenPath,
            request,
            cancellationToken);

        if (string.IsNullOrWhiteSpace(data.AccessToken) || data.ExpiresIn is null or <= 0)
        {
            throw new KingDeeAuthenticationException(
                "Kingdee returned an invalid access token response.");
        }

        DateTimeOffset expiresAt;
        try
        {
            expiresAt = DateTimeOffset.UtcNow.AddMilliseconds(data.ExpiresIn.Value);
        }
        catch (ArgumentOutOfRangeException exception)
        {
            throw new KingDeeAuthenticationException(
                "Kingdee returned an invalid access token lifetime.",
                innerException: exception);
        }

        _logger.LogInformation(
            "Obtained a Kingdee access token valid until {ExpiresAt}.",
            expiresAt);

        return new KingDeeAccessToken(data.AccessToken, expiresAt);
    }

    private async Task<TData> PostAuthenticationAsync<TRequest, TData>(
        string requestPath,
        TRequest request,
        CancellationToken cancellationToken)
    {
        var httpClient = _httpClientFactory.CreateClient(HttpClientName);
        try
        {
            return await httpClient.PostKingDeeAsync<TRequest, TData>(
                requestPath,
                request,
                _logger,
                cancellationToken: cancellationToken);
        }
        catch (KingDeeApiException exception)
        {
            throw new KingDeeAuthenticationException(
                "Kingdee authentication failed.",
                exception.StatusCode,
                exception.ErrorCode,
                exception);
        }
    }

    private string CreateTimestamp()
    {
        var timestamp = TimeZoneInfo.ConvertTime(
            DateTimeOffset.UtcNow,
            _options.TimestampTimeZone);

        return timestamp.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture);
    }

    private static string CreateNonce() => Guid.NewGuid().ToString("N");

    private static bool IsUsable(KingDeeAccessToken? token) =>
        token is not null && token.ExpiresAt - DateTimeOffset.UtcNow > RefreshWindow;
}
