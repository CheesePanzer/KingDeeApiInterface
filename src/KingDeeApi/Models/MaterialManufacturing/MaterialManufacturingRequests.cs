using System.Text.Json.Serialization;

namespace KingDeeApi.Models.MaterialManufacturing;

public sealed record MaterialManufacturingBatchQueryRequest
{
    /// <summary>查询条件。</summary>
    [JsonPropertyName("data")]
    public MaterialManufacturingBatchQueryFilter Data { get; init; } = new();

    /// <summary>分页数量。</summary>
    [JsonPropertyName("pageSize")]
    public required int PageSize { get; init; }
}

public sealed record MaterialManufacturingBatchQueryFilter
{
    /// <summary>物料生产信息 ID 集合。</summary>
    [JsonPropertyName("id")]
    public IReadOnlyList<string>? Ids { get; init; }

    /// <summary>物料生产信息编码集合。</summary>
    [JsonPropertyName("number")]
    public IReadOnlyList<string>? Numbers { get; init; }
}

public sealed record MaterialManufacturingBatchSaveRequest
{
    /// <summary>待新增的物料生产信息集合。</summary>
    [JsonPropertyName("data")]
    public required IReadOnlyList<MaterialManufacturingSaveItem> Data { get; init; }
}

public sealed record MaterialManufacturingSaveItem
{
    /// <summary>物料编码。</summary>
    [JsonPropertyName("masterid_number")]
    public required string MaterialNumber { get; init; }

    /// <summary>生产信息创建组织编码。</summary>
    [JsonPropertyName("createorg_number")]
    public required string CreateOrganizationNumber { get; init; }

    /// <summary>物料属性。</summary>
    [JsonPropertyName("materialattr")]
    public required string MaterialAttribute { get; init; }

    /// <summary>领送料方式。</summary>
    [JsonPropertyName("issuemode")]
    public required string IssueMode { get; init; }

    /// <summary>倒冲方式。</summary>
    [JsonPropertyName("isbackflush")]
    public required string BackflushMode { get; init; }

    /// <summary>生产计量单位编码。</summary>
    [JsonPropertyName("mftunit_number")]
    public required string ManufacturingUnitNumber { get; init; }

    /// <summary>供货库存组织编码。</summary>
    [JsonPropertyName("supplyorgunitid_number")]
    public required string SupplyOrganizationNumber { get; init; }

    /// <summary>子项单位编码。</summary>
    [JsonPropertyName("subunitid_number")]
    public required string SubItemUnitNumber { get; init; }
}

public sealed record MaterialManufacturingBatchUpdateRequest
{
    /// <summary>待更新的物料生产信息集合。</summary>
    [JsonPropertyName("data")]
    public required IReadOnlyList<MaterialManufacturingUpdateItem> Data { get; init; }
}

public sealed record MaterialManufacturingUpdateItem
{
    /// <summary>物料编码。</summary>
    [JsonPropertyName("masterid_number")]
    public required string MaterialNumber { get; init; }

    /// <summary>生产信息创建组织编码。</summary>
    [JsonPropertyName("createorg_number")]
    public required string CreateOrganizationNumber { get; init; }
}
