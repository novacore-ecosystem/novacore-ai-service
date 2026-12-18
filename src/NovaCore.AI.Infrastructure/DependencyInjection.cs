using NovaCore.AI.Infrastructure.Jobs;
using NovaCore.AI.Infrastructure.Models;
using NovaCore.AI.Infrastructure.Storage;
using NovaCore.BuildingBlock.Caching.InMemory.DependencyInjection;
using NovaCore.BuildingBlock.Infrastructure.Extensions;

namespace NovaCore.AI.Infrastructure;

public static class DependencyInjection
{
    /// <summary>
    /// Registers logging and external adapters
    /// </summary>
    /// <param name="services">Service collection</param>
    /// <param name="configuration">Configuration</param>
    /// <returns>The same collection</returns>
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services
            .AddAppLogger()
            .AddInMemoryCache()
            .AddAiModels(configuration)
            .AddObjectStorage(configuration)
            .AddJobs(configuration);

        return services;
    }
}
