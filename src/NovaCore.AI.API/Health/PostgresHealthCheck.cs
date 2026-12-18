using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Diagnostics.HealthChecks;

using NovaCore.AI.Persistence.Engine;

namespace NovaCore.AI.API.Health;

/// <summary>
/// Reports whether the database of the current tenant answers
/// </summary>
public sealed class PostgresHealthCheck(AiDbContext context) : IHealthCheck
{
    public async Task<HealthCheckResult> CheckHealthAsync(
        HealthCheckContext healthContext,
        CancellationToken ct = default)
    {
        var canConnect = await context.Database.CanConnectAsync(ct);

        return canConnect
            ? HealthCheckResult.Healthy()
            : HealthCheckResult.Unhealthy("PostgreSQL is unreachable");
    }
}
