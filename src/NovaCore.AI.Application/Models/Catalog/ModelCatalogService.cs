using NovaCore.AI.Application.Models.Resolution;

namespace NovaCore.AI.Application.Models.Catalog;

public sealed class ModelCatalogService(
    IModelCatalogStore catalogStore,
    IPlatformSettingsStore platformStore,
    ModelConfigCache configCache)
{
    public Task<ModelDefinition[]> ListAsync(
        bool enabledOnly,
        CancellationToken ct = default)
        => catalogStore.ListAsync(enabledOnly, ct);

    public async Task<ModelDefinition> UpsertAsync(
        ModelDefinition model,
        CancellationToken ct = default)
    {
        await catalogStore.UpsertAsync(model, ct);
        await configCache.InvalidatePlatformAsync(ct);

        return model;
    }

    public async Task SetEnabledAsync(
        string id,
        bool enabled,
        CancellationToken ct = default)
    {
        var model = await catalogStore.FindAsync(id, ct)
            ?? throw new NotFoundException(nameof(ModelDefinition), id);
        model.Enabled = enabled;
        model.Touch();
        await catalogStore.UpsertAsync(model, ct);
        await configCache.InvalidatePlatformAsync(ct);
    }

    public async Task<PlatformModelSettings> GetPlatformSettingsAsync(CancellationToken ct = default)
        => await platformStore.GetAsync(ct)
            ?? throw new NotFoundException(nameof(PlatformModelSettings), PlatformModelSettings.SingletonId);

    public async Task SetPlatformDefaultsAsync(
        string defaultModelId,
        Dictionary<string, string> tierModels,
        CancellationToken ct = default)
    {
        var referenced = tierModels.Values.Append(defaultModelId).Distinct().ToArray();
        foreach (var id in referenced)
        {
            var model = await catalogStore.FindAsync(id, ct)
                ?? throw new BadRequestException($"Model '{id}' is not in the catalog.");
            if (!model.Enabled)
                throw new BadRequestException($"Model '{id}' is disabled.");
        }

        var settings = await platformStore.GetAsync(ct)
            ?? new PlatformModelSettings
            {
                Id = PlatformModelSettings.SingletonId,
            };
        settings.DefaultModelId = defaultModelId;
        settings.TierModels = tierModels;
        await platformStore.SaveAsync(settings, ct);
        await configCache.InvalidatePlatformAsync(ct);
    }
}
