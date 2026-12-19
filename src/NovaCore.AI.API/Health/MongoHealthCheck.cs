using Microsoft.Extensions.Diagnostics.HealthChecks;

using MongoDB.Bson;
using MongoDB.Driver;

namespace NovaCore.AI.API.Health;

/// <summary>
/// Reports whether the shared host database answers
/// </summary>
public sealed class MongoHealthCheck(IMongoDatabase database) : IHealthCheck
{
    public async Task<HealthCheckResult> CheckHealthAsync(
        HealthCheckContext context,
        CancellationToken ct = default)
    {
        var ping = new BsonDocument("ping", 1);
        await database.RunCommandAsync<BsonDocument>(ping, cancellationToken: ct);

        return HealthCheckResult.Healthy();
    }
}
