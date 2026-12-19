using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

using NovaCore.AI.DbMigrator.Seeders.Models.Processors.DefaultCatalog;
using NovaCore.AI.Infrastructure.Storage;
using NovaCore.AI.Infrastructure.Tenancy;
using NovaCore.AI.Persistence;

namespace NovaCore.AI.DbMigrator.Hosting;

/// <summary>
/// Composes configuration and services of the migrator
/// </summary>
public static class ConfigurationEngine
{
    /// <summary>
    /// Loads settings files and environment variables; the migrator never reads Vault
    /// </summary>
    /// <param name="environmentName">Environment name</param>
    /// <returns>The configuration</returns>
    public static IConfiguration BuildConfiguration(string environmentName)
    {
        var builder = new ConfigurationBuilder()
            .SetBasePath(AppContext.BaseDirectory)
            .AddJsonFile(
                "appsettings.json",
                optional: true,
                reloadOnChange: false)
            .AddJsonFile(
                $"appsettings.{environmentName}.json",
                optional: true,
                reloadOnChange: false)
            .AddEnvironmentVariables()
            // Personal secret files come after environment variables, so they always win
            .AddJsonFile(
                "appsettings.secret.json",
                optional: true,
                reloadOnChange: false)
            .AddJsonFile(
                $"appsettings.{environmentName}.secret.json",
                optional: true,
                reloadOnChange: false);
        return builder.Build();
    }

    /// <summary>
    /// Registers what migration and seeding need
    /// </summary>
    /// <param name="configuration">Configuration</param>
    /// <returns>The collection</returns>
    public static IServiceCollection BuildServices(IConfiguration configuration)
    {
        var services = new ServiceCollection();
        services.AddLogging(logging => logging
            .AddConsole()
            .SetMinimumLevel(LogLevel.Information));
        services.AddSingleton(configuration);
        services.AddTenancy(configuration);
        services.AddPersistence(configuration);
        services.AddScoped<DefaultCatalogProcessor>();
        services.AddObjectStorage(configuration);

        return services;
    }
}
