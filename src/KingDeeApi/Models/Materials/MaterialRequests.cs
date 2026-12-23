using System.Text.Json.Serialization;

namespace KingDeeApi.Models.Materials;

public sealed record MaterialBatchQueryRequest
{
    /// <summary>查询条件；当前未保留可选过滤字段。</summary>
    [JsonPropertyName("data")]
    public MaterialBatchQueryFilter Data { get; init; } = new();

    /// <summary>分页数量。</summary>
    [JsonPropertyName("pageSize")]
    public required int PageSize { get; init; }
}

public sealed record MaterialBatchQueryFilter
{
    /// <summary>物料 ID 集合。</summary>
    [JsonPropertyName("id")]
    public IReadOnlyList<string>? Ids { get; init; }

    /// <summary>物料编码集合。</summary>
    [JsonPropertyName("number")]
    public IReadOnlyList<string>? Numbers { get; init; }
}

public sealed record MaterialBatchDeleteRequest
{
    /// <summary>删除条件。</summary>
    [JsonPropertyName("data")]
    public required MaterialBatchDeleteData Data { get; init; }
}

public sealed record MaterialBatchDeleteData
{
    /// <summary>待删除的物料 ID。</summary>
    [JsonPropertyName("id")]
    public required string Id { get; init; }
}

public sealed record MaterialBatchAddAllRequest
{
    /// <summary>待新增的物料数据集合。</summary>
    [JsonPropertyName("materials")]
    public required IReadOnlyList<MaterialData> Materials { get; init; }
}

public sealed record MaterialData
{
    /// <summary>物料主档信息。</summary>
    [JsonPropertyName("materialInfoVo")]
    public required MaterialMasterData MaterialInfo { get; init; }

    /// <summary>物料组织公共信息。</summary>
    [JsonPropertyName("commonInfoVo")]
    public required MaterialCommonData CommonInfo { get; init; }
}

public sealed record MaterialMasterData
{
    /// <summary>物料名称。</summary>
    [JsonPropertyName("name")]
    public required string Name { get; init; }

    /// <summary>物料编码。</summary>
    [JsonPropertyName("number")]
    public required string Number { get; init; }

    /// <summary>创建组织编码。</summary>
    [JsonPropertyName("createorg")]
    public required string CreateOrganization { get; init; }

    /// <summary>基本单位编码。</summary>
    [JsonPropertyName("baseunit")]
    public required string BaseUnit { get; init; }
}

public sealed record MaterialCommonData
{
    /// <summary>物料类型：1 物资、7 费用、8 资产、9 服务。</summary>
    [JsonPropertyName("materialtype")]
    public required string MaterialType { get; init; }

    /// <summary>物料属性：10030 自制、10040 外购、10050 委外、10020 虚拟。</summary>
    [JsonPropertyName("materialattr")]
    public required string MaterialAttribute { get; init; }

    /// <summary>存货类别编码。</summary>
    [JsonPropertyName("group")]
    public required string InventoryCategory { get; init; }

    /// <summary>是否启用采购信息。</summary>
    [JsonPropertyName("enablepur")]
    public bool EnablePurchase { get; init; } = true;

    /// <summary>是否启用销售信息。</summary>
    [JsonPropertyName("enablesale")]
    public bool EnableSale { get; init; } = true;

    /// <summary>是否启用库存信息。</summary>
    [JsonPropertyName("enableinv")]
    public bool EnableInventory { get; init; } = true;

    /// <summary>是否启用生产信息。</summary>
    [JsonPropertyName("enableproduct")]
    public bool EnableProduction { get; init; } = true;

    /// <summary>是否启用计划信息。</summary>
    [JsonPropertyName("enableplan")]
    public bool EnablePlanning { get; init; } = true;

    /// <summary>是否启用质检信息。</summary>
    [JsonPropertyName("enableinspect")]
    public bool EnableInspection { get; init; }

    /// <summary>是否允许委外。</summary>
    [JsonPropertyName("enableoutsource")]
    public bool EnableOutsource { get; init; } = true;
}
