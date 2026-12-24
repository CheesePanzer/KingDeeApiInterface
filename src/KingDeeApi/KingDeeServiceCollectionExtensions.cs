using KingDeeApi.Authentication;
using KingDeeApi.Clients;
using KingDeeApi.Configuration;
using KingDeeApi.Services;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace KingDeeApi;

public static class KingDeeServiceCollectionExtensions
{
    public static KingDeeApiBuilder AddKingDeeErp(
        this IServiceCollection services,
        Action<KingDeeErpOptions> configure)
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentNullException.ThrowIfNull(configure);

        var options = new KingDeeErpOptions();
        configure(options);
        var domain = KingDeeErpOptionsValidator.Validate(options);

        services.AddLogging();
        services.AddSingleton(options);
        services.TryAddSingleton<IKingDeeTokenStore, InMemoryKingDeeTokenStore>();
        services.TryAddSingleton<KingDeeTokenManager>();
        services.TryAddTransient<KingDeeAuthenticationHandler>();
        services.TryAddTransient<IKingDeeMaterialService, KingDeeMaterialService>();
        services.TryAddTransient<IKingDeeBomService, KingDeeBomService>();
        services.TryAddTransient<IKingDeeSalesOrderService, KingDeeSalesOrderService>();
        services.TryAddTransient<IKingDeeCustomerService, KingDeeCustomerService>();
        services.TryAddTransient<
            IKingDeeMaterialManufacturingService,
            KingDeeMaterialManufacturingService>();

        services.AddHttpClient(KingDeeTokenManager.HttpClientName, client =>
        {
            client.BaseAddress = domain;
        });

        services.AddHttpClient<IKingDeeErpClient, KingDeeErpClient>(client =>
            {
                client.BaseAddress = domain;
            })
            .AddHttpMessageHandler<KingDeeAuthenticationHandler>();

        return new KingDeeApiBuilder(services);
    }
}
