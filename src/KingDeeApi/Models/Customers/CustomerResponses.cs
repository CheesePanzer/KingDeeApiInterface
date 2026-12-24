using System.Text.Json;
using System.Text.Json.Serialization;

namespace KingDeeApi.Models.Customers;

public sealed record CustomerQueryResult
{
    /// <summary>操作执行的过滤条件。</summary>
    [JsonPropertyName("filter")]
    public string? Filter { get; init; }

    /// <summary>是否最后一页。</summary>
    [JsonPropertyName("lastPage")]
    public bool? IsLastPage { get; init; }

    /// <summary>查询页码。</summary>
    [JsonPropertyName("pageNo")]
    public int PageNumber { get; init; }

    /// <summary>分页数量。</summary>
    [JsonPropertyName("pageSize")]
    public int PageSize { get; init; }

    /// <summary>客户结果列表。</summary>
    [JsonPropertyName("rows")]
    public IReadOnlyList<CustomerRecord> Rows { get; init; } = [];

    /// <summary>结果总数。</summary>
    [JsonPropertyName("totalCount")]
    [JsonNumberHandling(JsonNumberHandling.AllowReadingFromString)]
    public long TotalCount { get; init; }
}

public sealed record CustomerRecord
{
    /// <summary>客户 ID。</summary>
    [JsonPropertyName("id")]
    public string? Id { get; init; }

    /// <summary>客户编码。</summary>
    [JsonPropertyName("number")]
    public string? Number { get; init; }

    /// <summary>客户名称。</summary>
    [JsonPropertyName("name")]
    public string? Name { get; init; }

    /// <summary>创建组织编码。</summary>
    [JsonPropertyName("createorg_number")]
    public string? CreateOrganizationNumber { get; init; }
}

public sealed record CustomerBatchOperationResult
{
    /// <summary>操作执行的过滤条件。</summary>
    [JsonPropertyName("filter")]
    public string? Filter { get; init; }

    /// <summary>返回结果详细信息。</summary>
    [JsonPropertyName("result")]
    public IReadOnlyList<Dictionary<string, JsonElement>> Result { get; init; } = [];

    /// <summary>操作失败数量。</summary>
    [JsonPropertyName("failCount")]
    public string? FailCount { get; init; }

    /// <summary>操作成功数量。</summary>
    [JsonPropertyName("successCount")]
    public string? SuccessCount { get; init; }

    /// <summary>操作总数。</summary>
    [JsonPropertyName("totalCount")]
    public string? TotalCount { get; init; }
}
