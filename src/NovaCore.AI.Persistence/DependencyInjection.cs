using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Options;

using MongoDB.Driver;

using NovaCore.AI.Application.Abstractions.Composition;
using NovaCore.AI.Application.Abstractions.Context;
using NovaCore.AI.Application.Abstractions.Models;
using NovaCore.AI.Application.Abstractions.Packages;
using NovaCore.AI.Persistence.Contexts.Context;
using NovaCore.AI.Persistence.Contexts.Models;
using NovaCore.AI.Persistence.Contexts.Packages;
using NovaCore.AI.Persistence.Engine.UnitOfWork;
using NovaCore.AI.Persistence.Mongo;
using NovaCore.AI.Persistence.Mongo.Stores;
using NovaCore.BuildingBlock.MultiTenancy.Ef;
using NovaCore.BuildingBlock.MultiTenancy.Ef.Configuration;
using NovaCore.BuildingBlock.Mongo;

using Npgsql;

using OpenTelemetry.Trace;

namespace NovaCore.AI.Persistence;

public static class DependencyInjection
{
    /// <summary>
    /// Registers database access; the multi-tenancy services must be registered first
    /// </summary>
    /// <param name="services">Service collection</param>
    /// <param name="configuration">Configuration</param>
    /// <returns>The same collection</returns>
    public static IServiceCollection AddPersistence(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services
            .AddTenantDatabase(configuration)
            .AddHostMongo(configuration)
            .AddUnitOfWork();

        services.TryAddSingleton(TimeProvider.System);
        services.TryAddSingleton<HostMongoInitializer>();
        services.TryAddScoped<IModelCatalogStore, ModelCatalogStore>();
        services.TryAddScoped<IPlatformSettingsStore, PlatformSettingsStore>();
        services.TryAddScoped<ITenantModelConfigStore, TenantModelConfigStore>();
        services.TryAddScoped<IContextStore, ContextStore>();
        services.TryAddScoped<IContextConfigStore, ContextConfigStore>();
        services.TryAddScoped<IPackageDraftStore, PackageDraftStore>();
        services.TryAddScoped<IMarketplaceStore, MarketplaceStore>();
        services.TryAddScoped<IPackageImportStore, PackageImportStore>();

        return services;
    }

    /// <summary>
    /// Traces database calls
    /// </summary>
    /// <param name="builder">Tracer builder</param>
    /// <returns>The same builder</returns>
    public static TracerProviderBuilder AddPersistenceTracing(
        this TracerProviderBuilder builder)
    {
        return builder.AddNpgsql();
    }

    /// <summary>
    /// Registers the context that follows the current tenant
    /// </summary>
    /// <param name="services">Service collection</param>
    /// <param name="configuration">Configuration</param>
    /// <returns>The same collection</returns>
    private static IServiceCollection AddTenantDatabase(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("ConnectionStrings:DefaultConnection is not configured.");
        var options = new TenantDbOptions
        {
            HostConnectionString = connectionString,
        };

        services.AddTenantDbContext<AiDbContext>(options);

        return services;
    }

    /// <summary>
    /// Registers the shared host MongoDB; only marketplace and platform data live there
    /// </summary>
    /// <param name="services">Service collection</param>
    /// <param name="configuration">Configuration</param>
    /// <returns>The same collection</returns>
    private static IServiceCollection AddHostMongo(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("MongoDB")
            ?? throw new InvalidOperationException("ConnectionStrings:MongoDB is not configured.");
        services.Configure<MongoSettings>(
            configuration.GetSection(MongoSettings.Section));

        MongoDocumentConventions.Register();
        services.TryAddSingleton<IMongoClient>(
            _ => new MongoClient(connectionString));
        services.TryAddSingleton(provider =>
        {
            var settings = provider.GetRequiredService<IOptions<MongoSettings>>().Value;
            return provider
                .GetRequiredService<IMongoClient>()
                .GetDatabase(settings.Database);
        });

        return services;
    }

    /// <summary>
    /// Registers the unit of work
    /// </summary>
    /// <param name="services">Service collection</param>
    /// <returns>The same collection</returns>
    private static IServiceCollection AddUnitOfWork(
        this IServiceCollection services)
    {
        services.AddScoped<IUnitOfWork, AiUnitOfWork>();

        return services;
    }
}
