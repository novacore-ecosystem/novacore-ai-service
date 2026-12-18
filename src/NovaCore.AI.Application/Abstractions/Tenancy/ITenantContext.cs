namespace NovaCore.AI.Application.Abstractions.Tenancy;

public interface ITenantContext
{
    /// <summary>Current tenant, or null for the host</summary>
    Guid? TenantId { get; }

    /// <summary>
    /// Drops what is cached about a tenant
    /// </summary>
    /// <param name="tenantId">Tenant</param>
    Task RefreshAsync(
        Guid tenantId,
        CancellationToken ct = default);
}
