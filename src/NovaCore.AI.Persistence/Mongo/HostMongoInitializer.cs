using MongoDB.Driver;

using NovaCore.AI.Domain.Marketplace;

namespace NovaCore.AI.Persistence.Mongo;

/// <summary>
/// Creates the indexes of the shared host collections
/// </summary>
public sealed class HostMongoInitializer(IMongoDatabase database)
{
    /// <summary>
    /// Creates every missing index; safe to run again
    /// </summary>
    public async Task EnsureIndexesAsync(CancellationToken ct = default)
    {
        var packages = database.GetCollection<MarketplacePackage>(HostCollections.Packages);
        var packageIndexes = Builders<MarketplacePackage>.IndexKeys;
        await packages.Indexes.CreateManyAsync(
            [
                new CreateIndexModel<MarketplacePackage>(
                    packageIndexes
                        .Ascending(x => x.Status)
                        .Ascending(x => x.Category)
                        .Descending(x => x.UpdatedAt)),
                new CreateIndexModel<MarketplacePackage>(packageIndexes.Ascending(x => x.Tags)),
                new CreateIndexModel<MarketplacePackage>(packageIndexes.Ascending(x => x.PublisherTenantId)),
            ],
            ct);

        var requests = database.GetCollection<AccessRequest>(HostCollections.AccessRequests);
        var requestIndexes = Builders<AccessRequest>.IndexKeys;
        var openStatuses = Builders<AccessRequest>.Filter.In(
            x => x.Status,
            [AccessRequestStatus.Pending, AccessRequestStatus.Approved]);
        await requests.Indexes.CreateManyAsync(
            [
                new CreateIndexModel<AccessRequest>(
                    requestIndexes
                        .Ascending(x => x.PackageId)
                        .Ascending(x => x.RequesterTenantId),
                    new CreateIndexOptions<AccessRequest>
                    {
                        Unique = true,
                        PartialFilterExpression = openStatuses,
                    }),
                new CreateIndexModel<AccessRequest>(
                    requestIndexes
                        .Ascending(x => x.PublisherTenantId)
                        .Descending(x => x.CreatedAt)),
                new CreateIndexModel<AccessRequest>(
                    requestIndexes
                        .Ascending(x => x.RequesterTenantId)
                        .Descending(x => x.CreatedAt)),
            ],
            ct);

        var versions = database.GetCollection<PackageVersionDocument>(HostCollections.PackageVersions);
        var versionIndexes = Builders<PackageVersionDocument>.IndexKeys;
        await versions.Indexes.CreateManyAsync(
            [
                new CreateIndexModel<PackageVersionDocument>(
                    versionIndexes
                        .Ascending(x => x.PackageId)
                        .Ascending(x => x.Status)),
            ],
            ct);
    }
}
