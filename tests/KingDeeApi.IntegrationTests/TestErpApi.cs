using KingDeeApi.Http;
using KingDeeApi.Models.Boms;
using KingDeeApi.Models.Customers;
using KingDeeApi.Models.MaterialManufacturing;
using KingDeeApi.Models.Materials;
using KingDeeApi.Models.SalesOrders;
using KingDeeApi.Services;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace KingDeeApi.IntegrationTests;

internal sealed class TestErpApi
{
    private readonly IServiceProvider _services;
    private readonly KingDeeIntegrationOptions _settings;
    private readonly ILogger _logger;

    public TestErpApi(
        IServiceProvider services,
        KingDeeIntegrationOptions settings,
        ILogger logger)
    {
        _services = services;
        _settings = settings;
        _logger = logger;
    }

    public async Task<string> CreateMaterialAsync()
    {
        var settings = _settings.MockMaterial;
        var suffix = DateTimeOffset.UtcNow.ToString("yyyyMMddHHmmssfff");
        var materialNumber = settings.NumberPrefix + suffix;

        _logger.LogInformation("Creating material {MaterialNumber}.", materialNumber);

        var result = await _services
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
                                Name = $"{settings.NamePrefix}-{suffix}",
                                Number = materialNumber,
                                CreateOrganization = settings.CreateOrganization,
                                BaseUnit = settings.BaseUnit
                            },
                            CommonInfo = new MaterialCommonData
                            {
                                MaterialType = settings.MaterialType,
                                MaterialAttribute = settings.MaterialAttribute,
                                InventoryCategory = settings.InventoryCategory
                            }
                        }
                    ]
                },
                CreateRequestOptions());

        _logger.LogInformation(
            "Material creation completed. Result: {Result}.",
            result.GetRawText());

        return materialNumber;
    }

    public async Task UpdateMaterialManufacturingAsync(string materialNumber)
    {
        _logger.LogInformation(
            "Updating manufacturing information for material {MaterialNumber}.",
            materialNumber);

        var result = await _services
            .GetRequiredService<IKingDeeMaterialManufacturingService>()
            .BatchUpdateAsync(
                new MaterialManufacturingBatchUpdateRequest
                {
                    Data =
                    [
                        new MaterialManufacturingUpdateItem
                        {
                            MaterialNumber = materialNumber,
                            CreateOrganizationNumber = _settings.MockMaterial.CreateOrganization
                        }
                    ]
                },
                CreateRequestOptions());

        _logger.LogInformation(
            "Manufacturing information update completed. Success: {SuccessCount}; Failed: {FailCount}.",
            result.SuccessCount,
            result.FailCount);
    }

    public async Task CreateBomAsync(string materialNumber)
    {
        var settings = _settings.MockBom;
        var bomNumber = materialNumber + settings.NumberSuffix;

        _logger.LogInformation(
            "Creating BOM {BomNumber} for material {MaterialNumber}.",
            bomNumber,
            materialNumber);

        var result = await _services
            .GetRequiredService<IKingDeeBomService>()
            .BatchAddAsync(
                new BomBatchAddRequest
                {
                    Data =
                    [
                        new BomAddItem
                        {
                            Number = bomNumber,
                            CreateOrganizationNumber = _settings.MockMaterial.CreateOrganization,
                            TypeNumber = settings.BomType,
                            BomUse = settings.BomUse,
                            MaterialNumber = materialNumber,
                            ManufacturingUnitNumber = _settings.MockMaterial.ManufacturingUnit,
                            BaseUnitNumber = _settings.MockMaterial.BaseUnit,
                            Entries =
                            [
                                new BomEntryItem
                                {
                                    EntryType = settings.EntryType,
                                    MaterialNumber = settings.ComponentMaterialNumber,
                                    ChildType = settings.ChildType,
                                    QuantityType = settings.QuantityType,
                                    UnitNumber = settings.ComponentUnit,
                                    Numerator = settings.Numerator,
                                    Denominator = settings.Denominator,
                                    OwnerType = settings.OwnerType,
                                    IssueMode = settings.IssueMode,
                                    SupplyOrganizationNumber = settings.SupplyOrganization,
                                    WarehouseNumber = settings.Warehouse,
                                    BackflushMode = settings.BackflushMode,
                                    ValidFrom = settings.ValidFrom,
                                    ValidTo = settings.ValidTo
                                }
                            ]
                        }
                    ]
                },
                CreateRequestOptions());

        _logger.LogInformation(
            "BOM creation completed. Success: {SuccessCount}; Failed: {FailCount}.",
            result.SuccessCount,
            result.FailCount);
    }

    public async Task<string> CreateCustomerAsync()
    {
        var settings = _settings.MockCustomer;
        var suffix = DateTimeOffset.UtcNow.ToString("yyyyMMddHHmmssfff");
        var customerNumber = settings.NumberPrefix + suffix;

        _logger.LogInformation("Creating customer {CustomerNumber}.", customerNumber);

        var result = await _services
            .GetRequiredService<IKingDeeCustomerService>()
            .AddAsync(
                new CustomerAddRequest
                {
                    Data =
                    [
                        new CustomerAddItem
                        {
                            Name = $"{settings.NamePrefix}-{suffix}",
                            Number = customerNumber,
                            CreateOrganizationNumber = settings.CreateOrganization
                        }
                    ]
                },
                CreateRequestOptions());

        _logger.LogInformation(
            "Customer creation completed. Success: {SuccessCount}; Failed: {FailCount}.",
            result.SuccessCount,
            result.FailCount);

        return customerNumber;
    }

    public async Task QueryCustomerAsync(string customerNumber)
    {
        var result = await _services
            .GetRequiredService<IKingDeeCustomerService>()
            .QueryAsync(
                new CustomerQueryRequest
                {
                    PageSize = 10,
                    Data = new CustomerQueryFilter
                    {
                        Numbers = [customerNumber]
                    }
                });

        _logger.LogInformation(
            "Customer query completed. Matched {Count} customer records.",
            result.Rows.Count);
    }

    public async Task DeleteCustomerAsync(params string[] customerIds)
    {
        var result = await _services
            .GetRequiredService<IKingDeeCustomerService>()
            .BatchDeleteAsync(
                new CustomerBatchDeleteRequest
                {
                    Data = new CustomerBatchDeleteData { Ids = customerIds }
                },
                CreateRequestOptions());

        _logger.LogInformation(
            "Customer deletion completed. Success: {SuccessCount}; Failed: {FailCount}.",
            result.SuccessCount,
            result.FailCount);
    }

    public async Task CreateSalesOrderAsync(
        string materialNumber,
        string? customerNumber = null)
    {
        var settings = _settings.MockSalesOrder;
        customerNumber ??= settings.CustomerNumber;
        if (string.IsNullOrWhiteSpace(customerNumber))
        {
            throw new InvalidOperationException(
                "Set KingDeeIntegration:MockSalesOrder:CustomerNumber before creating a sales order.");
        }

        _logger.LogInformation(
            "Creating sales order for customer {CustomerNumber} and material {MaterialNumber}.",
            customerNumber,
            materialNumber);

        var result = await _services
            .GetRequiredService<IKingDeeSalesOrderService>()
            .BatchAddAsync(
                new SalesOrderBatchAddRequest
                {
                    Data =
                    [
                        new SalesOrderAddItem
                        {
                            BusinessDate = DateTime.Today.ToString("yyyy-MM-dd"),
                            SalesOrganizationNumber = settings.SalesOrganization,
                            CustomerNumber = customerNumber,
                            BillTypeNumber = settings.BillType,
                            BusinessTypeNumber = settings.BusinessType,
                            SalesDepartmentNumber = settings.SalesDepartment,
                            SalespersonNumber = settings.Salesperson,
                            ExchangeRateTableNumber = settings.ExchangeRateTable,
                            Entries =
                            [
                                new SalesOrderEntryItem
                                {
                                    LineTypeNumber = settings.LineType,
                                    MaterialNumber = materialNumber,
                                    UnitNumber = settings.Unit,
                                    StockOrganizationNumber = settings.StockOrganization,
                                    SettlementOrganizationNumber = settings.SettlementOrganization,
                                    Quantity = settings.Quantity,
                                    DiscountType = settings.DiscountType
                                }
                            ]
                        }
                    ]
                },
                CreateRequestOptions());

        _logger.LogInformation(
            "Sales order creation completed. Success: {SuccessCount}; Failed: {FailCount}.",
            result.SuccessCount,
            result.FailCount);
    }

    private static KingDeeRequestOptions CreateRequestOptions() => new()
    {
        IdempotencyKey = Guid.NewGuid().ToString("N")
    };
}
