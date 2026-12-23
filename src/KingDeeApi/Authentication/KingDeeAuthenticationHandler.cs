using KingDeeApi.Configuration;

namespace KingDeeApi.Authentication;

internal sealed class KingDeeAuthenticationHandler : DelegatingHandler
{
    internal const string AccessTokenHeaderName = "accesstoken";
    internal const string IdentityHeaderName = "x-acgw-identity";

    private readonly KingDeeTokenManager _tokenManager;
    private readonly KingDeeErpOptions _options;

    public KingDeeAuthenticationHandler(
        KingDeeTokenManager tokenManager,
        KingDeeErpOptions options)
    {
        _tokenManager = tokenManager;
        _options = options;
    }

    protected override async Task<HttpResponseMessage> SendAsync(
        HttpRequestMessage request,
        CancellationToken cancellationToken)
    {
        var token = await _tokenManager
            .GetValidTokenAsync(cancellationToken);

        request.Headers.Remove(AccessTokenHeaderName);
        request.Headers.TryAddWithoutValidation(AccessTokenHeaderName, token.Value);
        request.Headers.Remove(IdentityHeaderName);
        request.Headers.TryAddWithoutValidation(IdentityHeaderName, _options.Identity);

        return await base.SendAsync(request, cancellationToken);
    }
}
