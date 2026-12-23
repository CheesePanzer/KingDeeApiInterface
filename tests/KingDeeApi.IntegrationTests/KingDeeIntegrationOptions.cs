namespace KingDeeApi.IntegrationTests;

internal sealed class KingDeeIntegrationOptions
{
    public KingDeeConnectionOptions Connection { get; set; } = new();

    public MockMaterialOptions MockMaterial { get; set; } = new();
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
