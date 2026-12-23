using System.Text.Json.Serialization;

namespace KingDeeApi.Models.Boms;

public sealed record BomBatchAddRequest
{
    /// <summary>待新增的 BOM 集合。</summary>
    [JsonPropertyName("data")]
    public required IReadOnlyList<BomAddItem> Data { get; init; }
}

public sealed record BomAddItem
{
    /// <summary>BOM 编码。</summary>
    [JsonPropertyName("number")]
    public required string Number { get; init; }

    /// <summary>创建组织编码。</summary>
    [JsonPropertyName("createorg_number")]
    public required string CreateOrganizationNumber { get; init; }

    /// <summary>BOM 类型编码。</summary>
    [JsonPropertyName("type_number")]
    public required string TypeNumber { get; init; }

    /// <summary>BOM 用途：A 自制、B 委外、C 报价、D 组装。</summary>
    [JsonPropertyName("bomuse")]
    public required string BomUse { get; init; }

    /// <summary>产品编码。</summary>
    [JsonPropertyName("material_number")]
    public required string MaterialNumber { get; init; }

    /// <summary>生产单位编码。</summary>
    [JsonPropertyName("unitid_number")]
    public required string ManufacturingUnitNumber { get; init; }

    /// <summary>基本单位编码。</summary>
    [JsonPropertyName("baseunitid_number")]
    public required string BaseUnitNumber { get; init; }

    /// <summary>BOM 子项信息。</summary>
    [JsonPropertyName("entry")]
    public required IReadOnlyList<BomEntryItem> Entries { get; init; }
}

public sealed record BomEntryItem
{
    /// <summary>选配类型；库存件使用 A。</summary>
    [JsonPropertyName("entrytype")]
    public required string EntryType { get; init; }

    /// <summary>子项物料编码。</summary>
    [JsonPropertyName("entrymaterial_number")]
    public required string MaterialNumber { get; init; }

    /// <summary>子项类型：1 标准件、2 返还件。</summary>
    [JsonPropertyName("entrychildtype")]
    public required string ChildType { get; init; }

    /// <summary>用量类型：A 变动、B 固定、C 阶梯。</summary>
    [JsonPropertyName("entryqtytype")]
    public required string QuantityType { get; init; }

    /// <summary>子项单位编码。</summary>
    [JsonPropertyName("childunitid_number")]
    public required string UnitNumber { get; init; }

    /// <summary>用量分子。</summary>
    [JsonPropertyName("childnumerator")]
    public required string Numerator { get; init; }

    /// <summary>用量分母。</summary>
    [JsonPropertyName("childdenominator")]
    public required string Denominator { get; init; }

    /// <summary>货主类型：bos_org 业务组织、bd_supplier 供应商、bd_customer 客户。</summary>
    [JsonPropertyName("entryownertype")]
    public required string OwnerType { get; init; }

    /// <summary>领送料方式。</summary>
    [JsonPropertyName("entryissuemode")]
    public required string IssueMode { get; init; }

    /// <summary>发料组织编码。</summary>
    [JsonPropertyName("entrysupplyorg_number")]
    public required string SupplyOrganizationNumber { get; init; }

    /// <summary>默认发料仓库编码。</summary>
    [JsonPropertyName("entrywarehouse_number")]
    public required string WarehouseNumber { get; init; }

    /// <summary>倒冲方式：A 不倒冲、B 始终倒冲、C 由工作中心决定。</summary>
    [JsonPropertyName("entryisbackflush")]
    public required string BackflushMode { get; init; }

    /// <summary>生效时间，格式为 yyyy-MM-dd HH:mm:ss。</summary>
    [JsonPropertyName("entryvaliddate")]
    public required string ValidFrom { get; init; }

    /// <summary>失效时间，格式为 yyyy-MM-dd HH:mm:ss。</summary>
    [JsonPropertyName("entryinvaliddate")]
    public required string ValidTo { get; init; }
}
