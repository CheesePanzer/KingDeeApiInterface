using System.Text.Json;
using System.Text.Json.Serialization;

namespace KingDeeApi.Models.MaterialManufacturing;

public sealed record MaterialManufacturingBatchQueryResult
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

    /// <summary>物料生产信息列表。</summary>
    [JsonPropertyName("rows")]
    public IReadOnlyList<MaterialManufacturingRecord> Rows { get; init; } = [];

    /// <summary>结果总数。</summary>
    [JsonPropertyName("totalCount")]
    [JsonNumberHandling(JsonNumberHandling.AllowReadingFromString)]
    public long TotalCount { get; init; }
}

public sealed record MaterialManufacturingRecord
{
    /// <summary>物料生产信息 ID。</summary>
    [JsonPropertyName("id")]
    public string? Id { get; init; }

    /// <summary>物料生产信息编码。</summary>
    [JsonPropertyName("number")]
    public string? Number { get; init; }

    /// <summary>物料编码。</summary>
    [JsonPropertyName("masterid_number")]
    public string? MaterialNumber { get; init; }

    /// <summary>生产信息创建组织编码。</summary>
    [JsonPropertyName("createorg_number")]
    public string? CreateOrganizationNumber { get; init; }

    /// <summary>物料属性。</summary>
    [JsonPropertyName("materialattr")]
    public string? MaterialAttribute { get; init; }

    /// <summary>领送料方式。</summary>
    [JsonPropertyName("issuemode")]
    public string? IssueMode { get; init; }

    /// <summary>倒冲方式。</summary>
    [JsonPropertyName("isbackflush")]
    public string? BackflushMode { get; init; }

    /// <summary>生产计量单位编码。</summary>
    [JsonPropertyName("mftunit_number")]
    public string? ManufacturingUnitNumber { get; init; }

    /// <summary>供货库存组织编码。</summary>
    [JsonPropertyName("supplyorgunitid_number")]
    public string? SupplyOrganizationNumber { get; init; }

    /// <summary>子项单位编码。</summary>
    [JsonPropertyName("subunitid_number")]
    public string? SubItemUnitNumber { get; init; }
}

public sealed record MaterialManufacturingBatchOperationResult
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
