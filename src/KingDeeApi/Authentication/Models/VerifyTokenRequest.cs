using System.Text.Json.Serialization;

namespace KingDeeApi.Authentication.Models;

internal sealed record VerifyTokenRequest(
    [property: JsonPropertyName("client_id")] string ClientId,
    [property: JsonPropertyName("token_type_hint")] string TokenTypeHint,
    [property: JsonPropertyName("token")] string Token,
    [property: JsonPropertyName("accountId")] string AccountId,
    [property: JsonPropertyName("nonce")] string Nonce,
    [property: JsonPropertyName("timestamp")] string Timestamp);
