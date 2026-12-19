using NovaCore.BuildingBlock.MultiTenancy.Context;
using NovaCore.BuildingBlock.MultiTenancy.Grpc;
using NovaCore.BuildingBlock.MultiTenancy.Stores;
using NovaCore.AI.Application.Abstractions.Tenancy;

namespace NovaCore.AI.Infrastructure.Tenancy;

/// <summary>
/// Exposes the current tenant to the use cases
/// </summary>
public sealed class TenantContext(
    ICurrentTenant currentTenant,
    ITenantStore tenantStore,
    IEnumerable<ITenantCacheInvalidator> invalidators) : ITenantContext
{
    public Guid? TenantId => currentTenant.Id;

    public async Task RefreshAsync(
        Guid tenantId,
        CancellationToken ct = default)
    {
        var tenant = await tenantStore.FindByIdAsync(tenantId, ct);
        if (tenant is null) return;

        foreach (var invalidator in invalidators)
            invalidator.Invalidate(tenant.Key);
    }
}
