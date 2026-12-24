using System.Text.Json;
using System.Text.Json.Serialization;

namespace KingDeeApi.Models.SalesOrders;

public sealed record SalesOrderBatchOperationResult
{
    /// <summary>返回结果详细信息。</summary>
    [JsonPropertyName("result")]
    public IReadOnlyList<Dictionary<string, JsonElement>> Result { get; init; } = [];

    /// <summary>操作失败数量。</summary>
    [JsonPropertyName("failCount")]
    public string? FailCount { get; init; }

    /// <summary>操作成功数量。</summary>
    [JsonPropertyName("successCount")]
    public string? SuccessCount { get; init; }
}
