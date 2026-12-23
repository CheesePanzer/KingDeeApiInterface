using KingDeeApi.Authentication;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace KingDeeApi.Configuration;

public sealed class KingDeeApiBuilder
{
    internal KingDeeApiBuilder(IServiceCollection services)
    {
        Services = services;
    }

    public IServiceCollection Services { get; }

    public KingDeeApiBuilder UseTokenStore<TStore>()
        where TStore : class, IKingDeeTokenStore
    {
        Services.Replace(ServiceDescriptor.Singleton<IKingDeeTokenStore, TStore>());
        return this;
    }
}
