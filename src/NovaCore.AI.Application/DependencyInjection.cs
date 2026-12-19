using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

using NovaCore.AI.Application.Abstractions.Composition;
using NovaCore.AI.Application.Composition;
using NovaCore.AI.Application.Context;
using NovaCore.AI.Application.Common.Models;
using NovaCore.AI.Application.Features.Models.Common;
using NovaCore.AI.Application.Packages;
using NovaCore.BuildingBlock.Application;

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

        var assembly = typeof(DependencyInjection).Assembly;
        services.AddMediatR(c => c.RegisterServicesFromAssembly(assembly));
        services.AddValidatorsFromAssembly(assembly);
        services.AddApplicationBehaviors();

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
        services.AddScoped<ModelCatalogGuard>();

        return services;
    }
}
