using KingDeeApi;
using KingDeeApi.IntegrationTests;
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
var testErpApi = new TestErpApi(application.Services, settings, logger);

try
{
    // 步骤 1：创建物料及组织公共信息。
    //var materialNumber = await testErpApi.CreateMaterialAsync();

    // 步骤 2：更新创建物料时自动生成的生产信息。
    //await testErpApi.UpdateMaterialManufacturingAsync(materialNumber);

    // 步骤 3：新增客户并按编码查询确认。
    //var customerNumber = await testErpApi.CreateCustomerAsync();
    //await testErpApi.QueryCustomerAsync(customerNumber);

    // 步骤 4：物料审核后创建 BOM。
    //Console.WriteLine();
    //Console.WriteLine($"请在金蝶中审核物料 {materialNumber}，完成后按 Enter 继续创建 BOM...");
    //Console.ReadLine();
    //await testErpApi.CreateBomAsync(materialNumber);

    //Console.WriteLine();
    //Console.WriteLine($"请在金蝶中审核客户 {customerNumber}，完成后按 Enter 继续创建 销售订单...");
    //Console.ReadLine();
    // 步骤 5：使用新物料和新客户创建销售订单。
    await testErpApi.CreateSalesOrderAsync("KDAPI-IT-20261224042418480", "01.000248");
}
catch (Exception exception)
{
    logger.LogError(exception, "Kingdee API integration failed.");
    Environment.ExitCode = 1;
}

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
