using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

using NovaCore.AI.DbMigrator.Hosting;
using NovaCore.AI.DbMigrator.Seeders.Models.Processors.DefaultCatalog;
using NovaCore.AI.Infrastructure.Storage;
using NovaCore.AI.Infrastructure.Tenancy;
using NovaCore.AI.Persistence.Engine;
using NovaCore.AI.Persistence.Mongo;
using NovaCore.BuildingBlock.Migration;

var environmentName = Environment.GetEnvironmentVariable("DOTNET_ENVIRONMENT") ?? "Development";
var configuration = ConfigurationEngine.BuildConfiguration(environmentName);
var services = ConfigurationEngine.BuildServices(configuration);
services.AddMigration(
    new ConfigurationMigrationSettings(configuration),
    workflow => workflow.OnBefore = async (context, ct) =>
    {
        // The host and every tenant database carry the same tables
        var tenantRunner = context.Services.GetRequiredService<ITenantRunner>();
        var tenantIds = await tenantRunner.ListAsync(ct);
        foreach (var tenantId in tenantIds)
        {
            await tenantRunner.RunAsync(
                tenantId,
                async (scope, token) => await scope
                    .GetRequiredService<AiDbContext>()
                    .Database
                    .MigrateAsync(token),
                ct);
        }

        // Shared host collections, their indexes and starting data
        await context.Services
            .GetRequiredService<HostMongoInitializer>()
            .EnsureIndexesAsync(ct);

        var storage = context.Services.GetService<S3ObjectStorage>();
        if (storage is not null)
            await storage.EnsureBucketAsync(ct);

        await using var scope = context.Services.CreateAsyncScope();
        await scope.ServiceProvider
            .GetRequiredService<DefaultCatalogProcessor>()
            .RunAsync(ct);
    },
    typeof(Program).Assembly);

await using var provider = services.BuildServiceProvider();
var logger = provider.GetRequiredService<ILogger<Program>>();
logger.LogInformation("AI.DbMigrator starting (environment: {Environment})",
    environmentName);

if (!await provider.RunMigrationsAsync())
{
    logger.LogCritical("AI.DbMigrator failed");
    return 1;
}

logger.LogInformation("AI.DbMigrator completed");
return 0;
