using System.Text.Json;
using System.Text.Json.Serialization;

namespace KingDeeApi.Models.Materials;

public sealed record MaterialBatchQueryResult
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

    /// <summary>物料结果列表。</summary>
    [JsonPropertyName("rows")]
    public IReadOnlyList<MaterialRecord> Rows { get; init; } = [];

    /// <summary>结果总数。</summary>
    [JsonPropertyName("totalCount")]
    [JsonNumberHandling(JsonNumberHandling.AllowReadingFromString)]
    public long TotalCount { get; init; }
}

public sealed record MaterialRecord
{
    /// <summary>物料 ID。</summary>
    [JsonPropertyName("id")]
    public string? Id { get; init; }

    /// <summary>物料编码。</summary>
    [JsonPropertyName("number")]
    public string? Number { get; init; }

    /// <summary>物料名称。</summary>
    [JsonPropertyName("name")]
    public string? Name { get; init; }

    /// <summary>创建组织编码。</summary>
    [JsonPropertyName("createorg_number")]
    public string? CreateOrganization { get; init; }

    /// <summary>基本单位编码。</summary>
    [JsonPropertyName("baseunit_number")]
    public string? BaseUnit { get; init; }
}

public sealed record MaterialBatchDeleteResult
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
