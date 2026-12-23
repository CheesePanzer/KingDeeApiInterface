namespace KingDeeApi.Http;

public sealed record KingDeeRequestOptions
{
    public string? IdempotencyKey { get; init; }

    public bool IncludeAppId { get; init; }
}
