namespace KingDeeApi.IntegrationTests;

internal sealed class KingDeeIntegrationOptions
{
    public KingDeeConnectionOptions Connection { get; set; } = new();

    public MockMaterialOptions MockMaterial { get; set; } = new();

    public MockBomOptions MockBom { get; set; } = new();

    public MockSalesOrderOptions MockSalesOrder { get; set; } = new();

    public MockCustomerOptions MockCustomer { get; set; } = new();
}

internal sealed class KingDeeConnectionOptions
{
    public string Domain { get; set; } = string.Empty;

    public string Identity { get; set; } = string.Empty;

    public string AppId { get; set; } = string.Empty;

    public string AppSecret { get; set; } = string.Empty;

    public string Username { get; set; } = string.Empty;

    public string AccountId { get; set; } = string.Empty;

    public string? Language { get; set; }
}

internal sealed class MockMaterialOptions
{
    public string NamePrefix { get; set; } = "KingDeeApi集成测试物料";

    public string NumberPrefix { get; set; } = "KDAPI-IT-";

    public string CreateOrganization { get; set; } = "01";

    public string BaseUnit { get; set; } = "pcs";

    public string MaterialType { get; set; } = "1";

    public string MaterialAttribute { get; set; } = "10030";

    public string InventoryCategory { get; set; } = "CHJZFL01-SYS";

    public string IssueMode { get; set; } = "11010";

    public string BackflushMode { get; set; } = "A";

    public string ManufacturingUnit { get; set; } = "pcs";

    public string SupplyOrganization { get; set; } = "01";

    public string SubItemUnit { get; set; } = "pcs";
}

internal sealed class MockBomOptions
{
    public string NumberSuffix { get; set; } = "-BOM001";

    public string ComponentMaterialNumber { get; set; } = "04.06.03.0001";

    public string ComponentUnit { get; set; } = "kg";

    public string BomType { get; set; } = "MFGBOM";

    public string BomUse { get; set; } = "A,B,C,D";

    public string EntryType { get; set; } = "A";

    public string ChildType { get; set; } = "1";

    public string QuantityType { get; set; } = "B";

    public string Numerator { get; set; } = "1";

    public string Denominator { get; set; } = "1";

    public string OwnerType { get; set; } = "bos_org";

    public string IssueMode { get; set; } = "11010";

    public string SupplyOrganization { get; set; } = "01";

    public string Warehouse { get; set; } = "CK-005";

    public string BackflushMode { get; set; } = "B";

    public string ValidFrom { get; set; } = "1970-01-01 00:00:00";

    public string ValidTo { get; set; } = "2999-12-31 23:59:59";
}

internal sealed class MockSalesOrderOptions
{
    public string CustomerNumber { get; set; } = string.Empty;

    public string SalesOrganization { get; set; } = "01";

    public string StockOrganization { get; set; } = "01";

    public string SettlementOrganization { get; set; } = "01";

    public string BillType { get; set; } = "sm_SalesOrder_STD_BT_S";

    public string BusinessType { get; set; } = "210";

    public string SalesDepartment { get; set; } = "010301";

    public string Salesperson { get; set; } = "ID-001026";

    public string ExchangeRateTable { get; set; } = "ERT-01";

    public string LineType { get; set; } = "010";

    public string Unit { get; set; } = "pcs";

    public decimal Quantity { get; set; } = 1;

    public string DiscountType { get; set; } = "A";
}

internal sealed class MockCustomerOptions
{
    public string NamePrefix { get; set; } = "KingDeeApi集成测试客户";

    public string NumberPrefix { get; set; } = "KDAPI-CUS-";

    public string CreateOrganization { get; set; } = "01";
}
