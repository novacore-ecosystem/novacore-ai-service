using NovaCore.AI.Application.Abstractions.Tenancy;
using NovaCore.BuildingBlock.Caching;

namespace NovaCore.AI.Application.Models.Resolution;

/// <summary>
/// Caches the configuration a resolution reads, per tenant and for the platform
/// </summary>
/// <remarks>
/// Writers call the invalidate methods after saving; the short lifetime bounds staleness across instances.
/// </remarks>
public sealed class ModelConfigCache(
    ICacheService cache,
    ITenantContext tenantContext,
    IPlatformSettingsStore platformStore,
    IModelCatalogStore catalogStore,
    ITenantModelConfigStore tenantStore)
{
    private const string _platformKey = "ai:platform-config";
    private static readonly TimeSpan _lifetime = TimeSpan.FromSeconds(60);

    public async Task<PlatformSnapshot?> GetPlatformAsync(CancellationToken ct = default)
    {
        var cached = await cache.GetAsync<PlatformSnapshot>(_platformKey, ct);
        if (cached is not null) return cached;

        var settings = await platformStore.GetAsync(ct);
        if (settings is null) return null;

        var models = await catalogStore.ListAsync(false, ct);
        var infos = models
            .Select(x => new ModelInfo(
                x.Id,
                x.Provider,
                x.Model,
                x.Tier,
                x.Capabilities,
                x.Enabled))
            .ToDictionary(x => x.Id);
        var snapshot = new PlatformSnapshot(
            settings.DefaultModelId,
            settings.TierModels,
            infos);
        await cache.SetAsync(
            _platformKey,
            snapshot,
            _lifetime,
            ct);

        return snapshot;
    }

    public async Task<TenantSnapshot> GetTenantAsync(CancellationToken ct = default)
    {
        var key = TenantKey();
        var cached = await cache.GetAsync<TenantSnapshot>(key, ct);
        if (cached is not null) return cached;

        var settings = await tenantStore.GetSettingsAsync(ct);
        var overrides = await tenantStore.ListOverridesAsync(ct);
        var credentials = await tenantStore.ListCredentialsAsync(ct);

        var defaults = settings is null
            ? null
            : new TenantDefaults(
                settings.DefaultProvider,
                settings.DefaultModel,
                settings.DefaultCredentialSource,
                settings.DefaultTier);
        var choices = overrides
            .Select(x => new FunctionChoice(
                x.Application,
                x.Feature,
                x.Provider,
                x.Model,
                x.CredentialSource,
                x.Tier))
            .ToList();
        var providers = credentials
            .Where(x => x.IsActive)
            .Select(x => x.Provider)
            .ToList();
        var snapshot = new TenantSnapshot(
            defaults,
            choices,
            providers);
        await cache.SetAsync(
            key,
            snapshot,
            _lifetime,
            ct);

        return snapshot;
    }

    public Task InvalidatePlatformAsync(CancellationToken ct = default)
        => cache.RemoveAsync(_platformKey, ct);

    public Task InvalidateTenantAsync(CancellationToken ct = default)
        => cache.RemoveAsync(TenantKey(), ct);

    private string TenantKey()
        => $"ai:tenant-config:{tenantContext.TenantId?.ToString("N") ?? "host"}";
}
