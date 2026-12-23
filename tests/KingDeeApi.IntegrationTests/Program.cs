using KingDeeApi;
using KingDeeApi.Http;
using KingDeeApi.IntegrationTests;
using KingDeeApi.Models.MaterialManufacturing;
using KingDeeApi.Models.Materials;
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
                        }
                    }
                ]
            },
            CreateRequestOptions());

    logger.LogInformation(
        "Material creation completed. Result: {Result}.",
        materialResult.GetRawText());

    logger.LogInformation(
        "Creating manufacturing information for material {MaterialNumber}.",
        materialNumber);

    var manufacturingResult = await application.Services
        .GetRequiredService<IKingDeeMaterialManufacturingService>()
        .BatchSaveAsync(
            new MaterialManufacturingBatchSaveRequest
            {
                Data =
                [
                    new MaterialManufacturingSaveItem
                    {
                        MaterialNumber = materialNumber,
                        CreateOrganizationNumber = settings.MockMaterial.CreateOrganization,
                        MaterialAttribute = settings.MockMaterial.MaterialAttribute,
                        IssueMode = settings.MockMaterial.IssueMode,
                        BackflushMode = settings.MockMaterial.BackflushMode,
                        ManufacturingUnitNumber = settings.MockMaterial.ManufacturingUnit,
                        SupplyOrganizationNumber = settings.MockMaterial.SupplyOrganization,
                        SubItemUnitNumber = settings.MockMaterial.SubItemUnit
                    }
                ]
            },
            CreateRequestOptions());

    logger.LogInformation(
        "Manufacturing information creation completed. Success: {SuccessCount}; Failed: {FailCount}.",
        manufacturingResult.SuccessCount,
        manufacturingResult.FailCount);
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
