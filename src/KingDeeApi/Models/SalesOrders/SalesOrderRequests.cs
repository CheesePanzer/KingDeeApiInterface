using System.Text.Json.Serialization;

namespace KingDeeApi.Models.SalesOrders;

public sealed record SalesOrderBatchAddRequest
{
    /// <summary>待新增的销售订单集合。</summary>
    [JsonPropertyName("data")]
    public required IReadOnlyList<SalesOrderAddItem> Data { get; init; }
}

public sealed record SalesOrderAddItem
{
    /// <summary>物料明细。</summary>
    [JsonPropertyName("billentry")]
    public required IReadOnlyList<SalesOrderEntryItem> Entries { get; init; }

    /// <summary>订单日期，格式为 yyyy-MM-dd。</summary>
    [JsonPropertyName("bizdate")]
    public required string BusinessDate { get; init; }

    /// <summary>销售组织编码。</summary>
    [JsonPropertyName("org_number")]
    public required string SalesOrganizationNumber { get; init; }

    /// <summary>订货客户编码。</summary>
    [JsonPropertyName("customer_number")]
    public required string CustomerNumber { get; init; }

    /// <summary>单据类型编码。</summary>
    [JsonPropertyName("billtype_number")]
    public required string BillTypeNumber { get; init; }

    /// <summary>业务类型编码。</summary>
    [JsonPropertyName("biztype_number")]
    public required string BusinessTypeNumber { get; init; }

    /// <summary>销售部门编码。</summary>
    [JsonPropertyName("dept_number")]
    public required string SalesDepartmentNumber { get; init; }

    /// <summary>销售员业务员编码。</summary>
    [JsonPropertyName("operator_operatornumber")]
    public required string SalespersonNumber { get; init; }

    /// <summary>汇率表编码。</summary>
    [JsonPropertyName("exratetable_number")]
    public required string ExchangeRateTableNumber { get; init; }
}

public sealed record SalesOrderEntryItem
{
    /// <summary>行类型编码。</summary>
    [JsonPropertyName("linetype_number")]
    public required string LineTypeNumber { get; init; }

    /// <summary>物料编码。</summary>
    [JsonPropertyName("material_number")]
    public required string MaterialNumber { get; init; }

    /// <summary>销售单位编码。</summary>
    [JsonPropertyName("unit_number")]
    public required string UnitNumber { get; init; }

    /// <summary>发货组织编码。</summary>
    [JsonPropertyName("e_stockorg_number")]
    public required string StockOrganizationNumber { get; init; }

    /// <summary>结算组织编码。</summary>
    [JsonPropertyName("entrysettleorg_number")]
    public required string SettlementOrganizationNumber { get; init; }

    /// <summary>销售数量。</summary>
    [JsonPropertyName("qty")]
    public required decimal Quantity { get; init; }

    [JsonPropertyName("discounttype")]
    public required string DiscountType { get; init; }
}
