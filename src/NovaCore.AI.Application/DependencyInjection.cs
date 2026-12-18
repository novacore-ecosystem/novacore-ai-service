using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

using NovaCore.AI.Application.Abstractions.Composition;
using NovaCore.AI.Application.Composition;
using NovaCore.AI.Application.Context;
using NovaCore.AI.Application.Models.Catalog;
using NovaCore.AI.Application.Models.Configuration;
using NovaCore.AI.Application.Models.Execution;
using NovaCore.AI.Application.Models.Resolution;
using NovaCore.AI.Application.Packages;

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

        services.AddScoped<ContextAuditor>();
        services.AddScoped<ContextFolderService>();
        services.AddScoped<ContextFileService>();
        services.AddScoped<ContextBulkService>();
        services.AddScoped<ContextPurgeService>();
        services.AddScoped<ContextConfigService>();
        services.AddScoped<PackageDraftService>();
        services.AddScoped<PackagePublishService>();
        services.AddScoped<MarketplaceService>();
        services.AddScoped<AccessRequestService>();
        services.AddScoped<PackageImportService>();
        services.AddScoped<IContextComposer, ContextComposer>();
        services.AddSingleton<ITokenEstimator, CharacterTokenEstimator>();
        services.AddSingleton<IContextTrimStrategy, WholeFileTrimStrategy>();

        services.AddScoped<ModelConfigCache>();
        services.AddScoped<IModelResolver, ModelResolver>();
        services.AddScoped<IAiExecutionService, AiExecutionService>();
        services.AddScoped<ModelCatalogService>();
        services.AddScoped<TenantModelConfigService>();

        return services;
    }
}
