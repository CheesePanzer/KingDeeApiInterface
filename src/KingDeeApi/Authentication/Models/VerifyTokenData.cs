using System.Text.Json.Serialization;

namespace KingDeeApi.Authentication.Models;

internal sealed record VerifyTokenData
{
    [JsonPropertyName("expires_in")]
    [JsonNumberHandling(JsonNumberHandling.AllowReadingFromString)]
    public long? ExpiresIn { get; init; }

    [JsonPropertyName("active")]
    public bool Active { get; init; }

    [JsonPropertyName("scope")]
    public string? Scope { get; init; }
}
