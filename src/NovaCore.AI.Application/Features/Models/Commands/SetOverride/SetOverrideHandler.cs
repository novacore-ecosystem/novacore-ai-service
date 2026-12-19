using NovaCore.AI.Application.Common.Models;
using NovaCore.AI.Application.Features.Models.Common;

namespace NovaCore.AI.Application.Features.Models.Commands.SetOverride;

public sealed class SetOverrideHandler(
    ITenantModelConfigStore store,
    ModelCatalogGuard catalogGuard,
    ModelConfigCache configCache) : ICommandHandler<SetOverrideCommand, FunctionModelOverride>
{
    public async Task<FunctionModelOverride> Handle(
        SetOverrideCommand request,
        CancellationToken ct = default)
    {
        await catalogGuard.EnsureAsync(
            request.Provider,
            request.Model,
            ct);
        var existing = await store.FindOverrideAsync(
            request.Application.Trim().ToLowerInvariant(),
            request.Feature.Trim().ToLowerInvariant(),
            ct);
        var item = existing ?? FunctionModelOverride.Create(
            request.Application,
            request.Feature,
            request.Provider,
            request.Model,
            request.Source,
            request.Tier);
        if (existing is not null)
            item.Change(
                request.Provider,
                request.Model,
                request.Source,
                request.Tier);

        await store.SaveOverrideAsync(item, ct);
        await configCache.InvalidateTenantAsync(ct);

        return item;
    }
}
