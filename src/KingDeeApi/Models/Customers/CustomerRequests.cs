using System.Text.Json.Serialization;

namespace KingDeeApi.Models.Customers;

public sealed record CustomerAddRequest
{
    /// <summary>待新增的客户集合。</summary>
    [JsonPropertyName("data")]
    public required IReadOnlyList<CustomerAddItem> Data { get; init; }
}

public sealed record CustomerAddItem
{
    /// <summary>客户名称。</summary>
    [JsonPropertyName("name")]
    public required string Name { get; init; }

    /// <summary>创建组织编码。</summary>
    [JsonPropertyName("createorg_number")]
    public required string CreateOrganizationNumber { get; init; }

    /// <summary>客户编码。</summary>
    [JsonPropertyName("number")]
    public required string Number { get; init; }
}

public sealed record CustomerQueryRequest
{
    /// <summary>查询条件。</summary>
    [JsonPropertyName("data")]
    public CustomerQueryFilter Data { get; init; } = new();

    /// <summary>分页数量。</summary>
    [JsonPropertyName("pageSize")]
    public required int PageSize { get; init; }
}

public sealed record CustomerQueryFilter
{
    /// <summary>客户 ID 集合。</summary>
    [JsonPropertyName("id")]
    public IReadOnlyList<string>? Ids { get; init; }

    /// <summary>客户编码集合。</summary>
    [JsonPropertyName("number")]
    public IReadOnlyList<string>? Numbers { get; init; }
}

public sealed record CustomerBatchDeleteRequest
{
    /// <summary>删除条件。</summary>
    [JsonPropertyName("data")]
    public required CustomerBatchDeleteData Data { get; init; }
}

public sealed record CustomerBatchDeleteData
{
    /// <summary>待删除的客户 ID 集合。</summary>
    [JsonPropertyName("id")]
    public required IReadOnlyList<string> Ids { get; init; }
}
