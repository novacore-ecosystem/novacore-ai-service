using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace NovaCore.AI.Application;

public static class DependencyInjection
{
    /// <summary>
    /// Registers the use case services
    /// </summary>
    /// <param name="services">Service collection</param>
    /// <returns>The same collection</returns>
    public static IServiceCollection AddApplication(
        this IServiceCollection services)
    {
        services.TryAddSingleton(TimeProvider.System);

        return services;
    }
}
