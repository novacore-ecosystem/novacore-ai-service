using NovaCore.AI.Application.Models.Resolution;

namespace NovaCore.AI.Application.Models.Configuration;

public sealed class TenantModelConfigService(
    ITenantModelConfigStore store,
    IModelCatalogStore catalogStore,
    ISecretProtector protector,
    ModelConfigCache configCache)
{
    #region Defaults

    // Tenant wide model choice

    public async Task<TenantModelSettings> GetDefaultsAsync(CancellationToken ct = default)
        => await store.GetSettingsAsync(ct)
            ?? TenantModelSettings.CreateEmpty();

    public async Task SetDefaultsAsync(
        string? provider,
        string? model,
        CredentialSource source,
        ModelTier? tier,
        CancellationToken ct = default)
    {
        await EnsureInCatalogAsync(
            provider,
            model,
            ct);
        var settings = await store.GetSettingsAsync(ct)
            ?? TenantModelSettings.CreateEmpty();
        settings.Change(
            provider,
            model,
            source,
            tier);
        await store.SaveSettingsAsync(settings, ct);
        await configCache.InvalidateTenantAsync(ct);
    }

    #endregion

    #region Overrides

    // Per application and feature model choice

    public Task<FunctionModelOverride[]> ListOverridesAsync(CancellationToken ct = default)
        => store.ListOverridesAsync(ct);

    public async Task<FunctionModelOverride> SetOverrideAsync(
        string application,
        string feature,
        string? provider,
        string? model,
        CredentialSource source,
        ModelTier? tier,
        CancellationToken ct = default)
    {
        await EnsureInCatalogAsync(
            provider,
            model,
            ct);
        var existing = await store.FindOverrideAsync(
            application.Trim().ToLowerInvariant(),
            feature.Trim().ToLowerInvariant(),
            ct);
        var item = existing ?? FunctionModelOverride.Create(
            application,
            feature,
            provider,
            model,
            source,
            tier);
        if (existing is not null)
            item.Change(
                provider,
                model,
                source,
                tier);

        await store.SaveOverrideAsync(item, ct);
        await configCache.InvalidateTenantAsync(ct);

        return item;
    }

    public async Task RemoveOverrideAsync(
        Guid id,
        CancellationToken ct = default)
    {
        var existed = await store.DeleteOverrideAsync(id, ct);
        if (!existed)
            throw new NotFoundException(nameof(FunctionModelOverride), id);

        await configCache.InvalidateTenantAsync(ct);
    }

    #endregion

    #region Credentials

    // Tenant owned provider keys, stored encrypted

    public Task<ProviderCredential[]> ListCredentialsAsync(CancellationToken ct = default)
        => store.ListCredentialsAsync(ct);

    public async Task<ProviderCredential> SetCredentialAsync(
        string provider,
        string secret,
        string? baseUrl,
        CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(secret))
            throw new BadRequestException("Secret is required.");

        var key = provider.Trim().ToLowerInvariant();
        var cipher = protector.Protect(secret.Trim());
        var hint = secret.Trim()[^Math.Min(4, secret.Trim().Length)..];
        var existing = await store.FindCredentialAsync(key, ct);
        var credential = existing ?? ProviderCredential.Create(
            key,
            cipher,
            hint,
            baseUrl);
        if (existing is not null)
            credential.Replace(
                cipher,
                hint,
                baseUrl);

        await store.SaveCredentialAsync(credential, ct);
        await configCache.InvalidateTenantAsync(ct);

        return credential;
    }

    public async Task RemoveCredentialAsync(
        string provider,
        CancellationToken ct = default)
    {
        var existed = await store.DeleteCredentialAsync(provider.Trim().ToLowerInvariant(), ct);
        if (!existed)
            throw new NotFoundException(nameof(ProviderCredential), provider);

        await configCache.InvalidateTenantAsync(ct);
    }

    #endregion

    private async Task EnsureInCatalogAsync(
        string? provider,
        string? model,
        CancellationToken ct)
    {
        if (provider is null || model is null) return;

        var id = ModelDefinition.BuildId(provider, model);
        var found = await catalogStore.FindAsync(id, ct)
            ?? throw new BadRequestException($"Model '{id}' is not in the catalog.");
        if (!found.Enabled)
            throw new BadRequestException($"Model '{id}' is disabled.");
    }
}
