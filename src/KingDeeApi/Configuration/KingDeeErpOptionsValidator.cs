namespace KingDeeApi.Configuration;

internal static class KingDeeErpOptionsValidator
{
    public static Uri Validate(KingDeeErpOptions options)
    {
        if (options is null)
        {
            throw new ArgumentNullException(nameof(options));
        }

        EnsureRequired(options.Domain, nameof(options.Domain));
        EnsureRequired(options.Identity, nameof(options.Identity));
        EnsureRequired(options.AppId, nameof(options.AppId));
        EnsureRequired(options.AppSecret, nameof(options.AppSecret));
        EnsureRequired(options.Username, nameof(options.Username));
        EnsureRequired(options.AccountId, nameof(options.AccountId));

        if (options.Language is not null && string.IsNullOrWhiteSpace(options.Language))
        {
            throw new ArgumentException("Language cannot be empty when specified.", nameof(options));
        }

        if (options.TimestampTimeZone is null)
        {
            throw new ArgumentException("TimestampTimeZone is required.", nameof(options));
        }

        if (!Uri.TryCreate(options.Domain, UriKind.Absolute, out var domain) ||
            (domain.Scheme != Uri.UriSchemeHttp && domain.Scheme != Uri.UriSchemeHttps))
        {
            throw new ArgumentException("Domain must be an absolute HTTP or HTTPS URI.", nameof(options));
        }

        if (domain.Query.Length > 0 || domain.Fragment.Length > 0 ||
            domain.AbsolutePath.Trim('/').Length > 0)
        {
            throw new ArgumentException("Domain must contain only the environment root address.", nameof(options));
        }

        return new Uri(domain.GetLeftPart(UriPartial.Authority) + "/", UriKind.Absolute);
    }

    private static void EnsureRequired(string? value, string name)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new ArgumentException($"{name} is required.", nameof(KingDeeErpOptions));
        }
    }
}
