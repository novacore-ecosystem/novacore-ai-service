using NovaCore.BuildingBlock.MultiTenancy.Context;
using NovaCore.BuildingBlock.MultiTenancy.Models;
using NovaCore.BuildingBlock.MultiTenancy.Stores;

namespace NovaCore.AI.Infrastructure.Tenancy;

/// <summary>
/// Gives work outside a request the tenant a request would have had
/// </summary>
/// <remarks>
/// The tenant is switched before the scope is created, so scoped services connect to its database.
/// </remarks>
public sealed class TenantRunner(
    ICurrentTenant currentTenant,
    ITenantStore tenantStore,
    IServiceScopeFactory scopeFactory,
    IOptions<TenancySettings> settings) : ITenantRunner
{
    public async Task RunAsync(
        Guid? tenantId,
        Func<IServiceProvider, CancellationToken, Task> work,
        CancellationToken ct = default)
    {
        var tenant = await FindAsync(tenantId, ct);

        using var change = currentTenant.Change(tenant);
        await using var scope = scopeFactory.CreateAsyncScope();
        await work(scope.ServiceProvider, ct);
    }

    public async Task<IReadOnlyList<Guid?>> ListAsync(
        CancellationToken ct = default)
    {
        if (!settings.Value.Enabled) return [null];

        var tenants = await tenantStore.ListAsync(ct);
        var activeIds = tenants
            .Where(x => x.IsActive)
            .Select(x => (Guid?)x.Id);

        return [null, .. activeIds];
    }

    /// <summary>
    /// Reads the tenant to run as
    /// </summary>
    /// <param name="tenantId">Tenant id</param>
    /// <returns>The tenant, or null for the host</returns>
    private async Task<TenantConfiguration?> FindAsync(
        Guid? tenantId,
        CancellationToken ct)
    {
        if (!settings.Value.Enabled || tenantId is null) return null;

        return await tenantStore.FindByIdAsync(tenantId.Value, ct)
            ?? throw new InvalidOperationException($"Tenant {tenantId} is unknown.");
    }
}
