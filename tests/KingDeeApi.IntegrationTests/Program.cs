using KingDeeApi;
using KingDeeApi.Http;
using KingDeeApi.IntegrationTests;
using KingDeeApi.Models.MaterialManufacturing;
using KingDeeApi.Models.Materials;
using KingDeeApi.Models.Boms;
using KingDeeApi.Services;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

var builder = WebApplication.CreateBuilder(new WebApplicationOptions
{
    EnvironmentName = "Development"
});

builder.Configuration
    .SetBasePath(AppContext.BaseDirectory)
    .AddJsonFile("appsettings.IntegrationTests.json", optional: false)
    .AddJsonFile("appsettings.Development.json", optional: false)
    .AddJsonFile("appsettings.IntegrationTests.local.json", optional: true)
    .AddEnvironmentVariables();

var settings = builder.Configuration
    .GetRequiredSection("KingDeeIntegration")
    .Get<KingDeeIntegrationOptions>()
    ?? throw new InvalidOperationException("KingDeeIntegration configuration is missing.");

ValidateConnection(settings.Connection);

builder.Services.AddKingDeeErp(options =>
{
    options.Domain = settings.Connection.Domain;
    options.Identity = settings.Connection.Identity;
    options.AppId = settings.Connection.AppId;
    options.AppSecret = settings.Connection.AppSecret;
    options.Username = settings.Connection.Username;
    options.AccountId = settings.Connection.AccountId;
    options.Language = settings.Connection.Language;
});

await using var application = builder.Build();
var logger = application.Services
    .GetRequiredService<ILoggerFactory>()
    .CreateLogger("KingDeeApi.Integration");

try
{
    var suffix = DateTimeOffset.UtcNow.ToString("yyyyMMddHHmmssfff");
    var materialNumber = settings.MockMaterial.NumberPrefix + suffix;

    logger.LogInformation("Creating material {MaterialNumber}.", materialNumber);

    var materialResult = await application.Services
        .GetRequiredService<IKingDeeMaterialService>()
        .BatchAddAllAsync(
            new MaterialBatchAddAllRequest
            {
                Materials =
                [
                    new MaterialData
                    {
                        MaterialInfo = new MaterialMasterData
                        {
                            Name = $"{settings.MockMaterial.NamePrefix}-{suffix}",
                            Number = materialNumber,
                            CreateOrganization = settings.MockMaterial.CreateOrganization,
                            BaseUnit = settings.MockMaterial.BaseUnit
                        },
                        CommonInfo = new MaterialCommonData
                        {
                            MaterialType = settings.MockMaterial.MaterialType,
                            MaterialAttribute = settings.MockMaterial.MaterialAttribute,
                            InventoryCategory = settings.MockMaterial.InventoryCategory
                        }
                    }
                ]
            },
            CreateRequestOptions());

    logger.LogInformation(
        "Material creation completed. Result: {Result}.",
        materialResult.GetRawText());

    logger.LogInformation(
        "Updating manufacturing information for material {MaterialNumber}.",
        materialNumber);

    var manufacturingResult = await application.Services
        .GetRequiredService<IKingDeeMaterialManufacturingService>()
        .BatchUpdateAsync(
            new MaterialManufacturingBatchUpdateRequest
            {
                Data =
                [
                    new MaterialManufacturingUpdateItem
                    {
                        MaterialNumber = materialNumber,
                        CreateOrganizationNumber = settings.MockMaterial.CreateOrganization
                    }
                ]
            },
            CreateRequestOptions());

    logger.LogInformation(
        "Manufacturing information update completed. Success: {SuccessCount}; Failed: {FailCount}.",
        manufacturingResult.SuccessCount,
        manufacturingResult.FailCount);

    Console.WriteLine();
    Console.WriteLine($"请在金蝶中审核物料 {materialNumber}，完成后按 Enter 继续创建 BOM...");
    Console.ReadLine();

    var bomSettings = settings.MockBom;
    var bomNumber = materialNumber + bomSettings.NumberSuffix;
    logger.LogInformation(
        "Creating BOM {BomNumber} for material {MaterialNumber}.",
        bomNumber,
        materialNumber);

    var bomResult = await application.Services
        .GetRequiredService<IKingDeeBomService>()
        .BatchAddAsync(
            new BomBatchAddRequest
            {
                Data =
                [
                    new BomAddItem
                    {
                        Number = bomNumber,
                        CreateOrganizationNumber = settings.MockMaterial.CreateOrganization,
                        TypeNumber = bomSettings.BomType,
                        BomUse = bomSettings.BomUse,
                        MaterialNumber = materialNumber,
                        ManufacturingUnitNumber = settings.MockMaterial.ManufacturingUnit,
                        BaseUnitNumber = settings.MockMaterial.BaseUnit,
                        Entries =
                        [
                            new BomEntryItem
                            {
                                EntryType = bomSettings.EntryType,
                                MaterialNumber = bomSettings.ComponentMaterialNumber,
                                ChildType = bomSettings.ChildType,
                                QuantityType = bomSettings.QuantityType,
                                UnitNumber = bomSettings.ComponentUnit,
                                Numerator = bomSettings.Numerator,
                                Denominator = bomSettings.Denominator,
                                OwnerType = bomSettings.OwnerType,
                                IssueMode = bomSettings.IssueMode,
                                SupplyOrganizationNumber = bomSettings.SupplyOrganization,
                                WarehouseNumber = bomSettings.Warehouse,
                                BackflushMode = bomSettings.BackflushMode,
                                ValidFrom = bomSettings.ValidFrom,
                                ValidTo = bomSettings.ValidTo
                            }
                        ]
                    }
                ]
            },
            CreateRequestOptions());

    logger.LogInformation(
        "BOM creation completed. Success: {SuccessCount}; Failed: {FailCount}.",
        bomResult.SuccessCount,
        bomResult.FailCount);
}
catch (Exception exception)
{
    logger.LogError(exception, "Kingdee API integration failed.");
    Environment.ExitCode = 1;
}

static KingDeeRequestOptions CreateRequestOptions() => new()
{
    IdempotencyKey = Guid.NewGuid().ToString("N")
};

static void ValidateConnection(KingDeeConnectionOptions connection)
{
    var missing = new List<string>();

    AddIfMissing(connection.Domain, nameof(connection.Domain));
    AddIfMissing(connection.Identity, nameof(connection.Identity));
    AddIfMissing(connection.AppId, nameof(connection.AppId));
    AddIfMissing(connection.AppSecret, nameof(connection.AppSecret));
    AddIfMissing(connection.Username, nameof(connection.Username));
    AddIfMissing(connection.AccountId, nameof(connection.AccountId));

    if (missing.Count > 0)
    {
        throw new InvalidOperationException(
            $"Complete KingDeeIntegration:Connection in appsettings.Development.json. Missing: {string.Join(", ", missing)}.");
    }

    void AddIfMissing(string value, string name)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            missing.Add(name);
        }
    }
}
