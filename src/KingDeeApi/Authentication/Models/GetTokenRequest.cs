using System.Text.Json.Serialization;

namespace KingDeeApi.Authentication.Models;

internal sealed record GetTokenRequest(
    [property: JsonPropertyName("client_id")] string ClientId,
    [property: JsonPropertyName("client_secret")] string ClientSecret,
    [property: JsonPropertyName("username")] string Username,
    [property: JsonPropertyName("accountId")] string AccountId,
    [property: JsonPropertyName("language")] string? Language,
    [property: JsonPropertyName("nonce")] string Nonce,
    [property: JsonPropertyName("timestamp")] string Timestamp);
