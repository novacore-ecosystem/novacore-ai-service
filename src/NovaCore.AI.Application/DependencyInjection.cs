using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

using NovaCore.AI.Application.Abstractions.Composition;
using NovaCore.AI.Application.Common.Composition;
using NovaCore.AI.Application.Common.Context;
using NovaCore.AI.Application.Common.Models;
using NovaCore.AI.Application.Features.Context.Common;
using NovaCore.AI.Application.Features.Composition.Common;
using NovaCore.AI.Application.Features.Marketplace.Common;
using NovaCore.AI.Application.Features.Packages.Common;
using NovaCore.AI.Application.Features.Models.Common;
using NovaCore.AI.Application.Features.Marketplace.DTOs;
using NovaCore.AI.Application.Features.Packages.DTOs;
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
        services.AddScoped<ContextFolderLookup>();
        services.AddScoped<ContextFileLookup>();
        services.AddScoped<ContextConfigurationLookup>();
        services.AddScoped<PackageDraftLookup>();
        services.AddScoped<AccessRequestLookup>();
        services.AddScoped<MarketplacePackageLookup>();
        services.AddScoped<IContextComposer, ContextComposer>();
        services.AddSingleton<ITokenEstimator, CharacterTokenEstimator>();
        services.AddSingleton<IContextTrimStrategy, WholeFileTrimStrategy>();

        services.AddScoped<ModelConfigCache>();
        services.AddScoped<IModelResolver, ModelResolver>();
        services.AddScoped<ModelCatalogGuard>();

        return services;
    }
}
