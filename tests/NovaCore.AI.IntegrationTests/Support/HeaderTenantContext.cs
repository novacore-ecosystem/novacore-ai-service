using Microsoft.AspNetCore.Http;

using NovaCore.AI.Application.Abstractions.Tenancy;

namespace NovaCore.AI.IntegrationTests.Support;

/// <summary>
/// Lets a test pick the tenant per request; only the marketplace and namespace logic follows it
/// </summary>
public sealed class HeaderTenantContext(IHttpContextAccessor accessor) : ITenantContext
{
    public const string Header = "X-Test-Tenant";

    public Guid? TenantId
        => Guid.TryParse(accessor.HttpContext?.Request.Headers[Header].ToString(), out var id)
            ? id
            : null;

    public Task RefreshAsync(
        Guid tenantId,
        CancellationToken ct = default)
        => Task.CompletedTask;
}
