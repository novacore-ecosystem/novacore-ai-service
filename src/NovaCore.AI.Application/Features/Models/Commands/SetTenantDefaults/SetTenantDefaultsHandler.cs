using NovaCore.AI.Application.Common.Models;
using NovaCore.AI.Application.Features.Models.Common;

namespace NovaCore.AI.Application.Features.Models.Commands.SetTenantDefaults;

public sealed class SetTenantDefaultsHandler(
    ITenantModelConfigStore store,
    ModelCatalogGuard catalogGuard,
    ModelConfigCache configCache) : ICommandHandler<SetTenantDefaultsCommand, TenantModelSettings>
{
    public async Task<TenantModelSettings> Handle(
        SetTenantDefaultsCommand request,
        CancellationToken ct = default)
    {
        await catalogGuard.EnsureAsync(
            request.Provider,
            request.Model,
            ct);
        var settings = await store.GetSettingsAsync(ct)
            ?? TenantModelSettings.CreateEmpty();
        settings.Change(
            request.Provider,
            request.Model,
            request.Source,
            request.Tier);
        await store.SaveSettingsAsync(settings, ct);
        await configCache.InvalidateTenantAsync(ct);

        return settings;
    }
}
