using NovaCore.AI.Application.Abstractions.Tenancy;

namespace NovaCore.AI.Application.Common.Tenancy;

public static class TenantContextExtensions
{
    /// <summary>
    /// Gets the storage key of the current tenant, or host when there is none
    /// </summary>
    /// <param name="tenantContext">Tenant context</param>
    /// <returns>The tenant key</returns>
    public static string GetKey(this ITenantContext tenantContext)
        => tenantContext.TenantId?.ToString("N") ?? "host";
}
