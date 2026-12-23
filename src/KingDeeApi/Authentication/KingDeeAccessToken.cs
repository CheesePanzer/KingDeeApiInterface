namespace KingDeeApi.Authentication;

public sealed record KingDeeAccessToken
{
    public KingDeeAccessToken(string value, DateTimeOffset expiresAt)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new ArgumentException("Token value is required.", nameof(value));
        }

        Value = value;
        ExpiresAt = expiresAt;
    }

    public string Value { get; }

    public DateTimeOffset ExpiresAt { get; }

    public override string ToString() =>
        $"{nameof(KingDeeAccessToken)} {{ ExpiresAt = {ExpiresAt:O} }}";
}
