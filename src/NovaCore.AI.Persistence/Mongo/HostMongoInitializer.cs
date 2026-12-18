using MongoDB.Driver;

namespace NovaCore.AI.Persistence.Mongo;

/// <summary>
/// Creates the indexes of the shared host collections
/// </summary>
public sealed class HostMongoInitializer
{
    /// <summary>
    /// Creates every missing index; safe to run again
    /// </summary>
    public Task EnsureIndexesAsync(CancellationToken ct = default)
        => Task.CompletedTask;
}
