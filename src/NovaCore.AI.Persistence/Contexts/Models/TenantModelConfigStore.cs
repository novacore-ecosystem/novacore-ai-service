using NovaCore.AI.Application.Abstractions.Models;

namespace NovaCore.AI.Persistence.Contexts.Models;

public sealed class TenantModelConfigStore(AiDbContext context) : ITenantModelConfigStore
{
    public async Task<TenantModelSettings?> GetSettingsAsync(CancellationToken ct = default)
        => await context.TenantModelSettings
            .AsNoTracking()
            .FirstOrDefaultAsync(ct);

    public async Task SaveSettingsAsync(
        TenantModelSettings settings,
        CancellationToken ct = default)
    {
        var exists = await context.TenantModelSettings.AnyAsync(ct);
        if (exists)
            context.TenantModelSettings.Update(settings);
        else
            context.TenantModelSettings.Add(settings);

        await context.SaveChangesAsync(ct);
        context.ChangeTracker.Clear();
    }

    public async Task<FunctionModelOverride[]> ListOverridesAsync(CancellationToken ct = default)
        => await context.FunctionModelOverrides
            .AsNoTracking()
            .OrderBy(x => x.Application)
            .ThenBy(x => x.Feature)
            .ToArrayAsync(ct);

    public async Task<FunctionModelOverride?> FindOverrideAsync(
        string application,
        string feature,
        CancellationToken ct = default)
        => await context.FunctionModelOverrides
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Application == application && x.Feature == feature, ct);

    public async Task SaveOverrideAsync(
        FunctionModelOverride item,
        CancellationToken ct = default)
    {
        var exists = await context.FunctionModelOverrides.AnyAsync(x => x.Id == item.Id, ct);
        if (exists)
            context.FunctionModelOverrides.Update(item);
        else
            context.FunctionModelOverrides.Add(item);

        await context.SaveChangesAsync(ct);
        context.ChangeTracker.Clear();
    }

    public async Task<bool> DeleteOverrideAsync(
        Guid id,
        CancellationToken ct = default)
    {
        var deleted = await context.FunctionModelOverrides
            .Where(x => x.Id == id)
            .ExecuteDeleteAsync(ct);

        return deleted > 0;
    }

    public async Task<ProviderCredential[]> ListCredentialsAsync(CancellationToken ct = default)
        => await context.ProviderCredentials
            .AsNoTracking()
            .OrderBy(x => x.Provider)
            .ToArrayAsync(ct);

    public async Task<ProviderCredential?> FindCredentialAsync(
        string provider,
        CancellationToken ct = default)
        => await context.ProviderCredentials
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Provider == provider, ct);

    public async Task SaveCredentialAsync(
        ProviderCredential credential,
        CancellationToken ct = default)
    {
        var exists = await context.ProviderCredentials.AnyAsync(x => x.Id == credential.Id, ct);
        if (exists)
            context.ProviderCredentials.Update(credential);
        else
            context.ProviderCredentials.Add(credential);

        await context.SaveChangesAsync(ct);
        context.ChangeTracker.Clear();
    }

    public async Task<bool> DeleteCredentialAsync(
        string provider,
        CancellationToken ct = default)
    {
        var deleted = await context.ProviderCredentials
            .Where(x => x.Provider == provider)
            .ExecuteDeleteAsync(ct);

        return deleted > 0;
    }
}
