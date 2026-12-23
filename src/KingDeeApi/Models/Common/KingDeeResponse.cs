using System.Text.Json.Serialization;

namespace KingDeeApi.Models.Common;

internal sealed record KingDeeResponse<TData>
{
    [JsonPropertyName("data")]
    public TData? Data { get; init; }

    [JsonPropertyName("errorCode")]
    public string? ErrorCode { get; init; }

    [JsonPropertyName("message")]
    public string? Message { get; init; }

    [JsonPropertyName("status")]
    public bool Status { get; init; }
}
