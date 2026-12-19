namespace NovaCore.AI.Infrastructure.Tenancy;

public interface ITenantRunner
{
    /// <summary>
    /// Runs work as a tenant, in its own DI scope
    /// </summary>
    /// <param name="tenantId">Tenant, or null for the host</param>
    /// <param name="work">Work to run</param>
    Task RunAsync(
        Guid? tenantId,
        Func<IServiceProvider, CancellationToken, Task> work,
        CancellationToken ct = default);

    /// <summary>
    /// Lists everyone work can be run for
    /// </summary>
    /// <returns>The host as null, then every active tenant</returns>
    Task<IReadOnlyList<Guid?>> ListAsync(CancellationToken ct = default);
}
