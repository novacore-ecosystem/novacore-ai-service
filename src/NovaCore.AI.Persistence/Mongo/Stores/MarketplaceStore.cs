using System.Text.RegularExpressions;

using MongoDB.Driver;

using NovaCore.AI.Domain.Marketplace;

namespace NovaCore.AI.Persistence.Mongo.Stores;

public sealed class MarketplaceStore(IMongoDatabase database) : IMarketplaceStore
{
    private IMongoCollection<MarketplacePackage> Packages
        => database.GetCollection<MarketplacePackage>(HostCollections.Packages);

    private IMongoCollection<PackageVersionDocument> Versions
        => database.GetCollection<PackageVersionDocument>(HostCollections.PackageVersions);

    #region Packages

    public async Task<MarketplacePackage?> FindPackageAsync(
        Guid id,
        CancellationToken ct = default)
        => await Packages
            .Find(x => x.Id == id)
            .FirstOrDefaultAsync(ct);

    public async Task<bool> TryAddPackageAsync(
        MarketplacePackage package,
        CancellationToken ct = default)
    {
        try
        {
            await Packages.InsertOneAsync(package, cancellationToken: ct);

            return true;
        }
        catch (MongoWriteException ex) when (ex.WriteError.Category == ServerErrorCategory.DuplicateKey)
        {
            return false;
        }
    }

    public async Task ReplacePackageAsync(
        MarketplacePackage package,
        CancellationToken ct = default)
    {
        package.Touch();
        await Packages.ReplaceOneAsync(
            x => x.Id == package.Id,
            package,
            cancellationToken: ct);
    }

    public async Task<PaginatedResult<MarketplacePackage>> SearchPackagesAsync(
        MarketplaceSearchCriteria criteria,
        CancellationToken ct = default)
    {
        var filter = BuildFilter(criteria);
        var total = await Packages.CountDocumentsAsync(filter, cancellationToken: ct);
        var items = await Packages
            .Find(filter)
            .SortByDescending(x => x.UpdatedAt)
            .ThenBy(x => x.Id)
            .Skip((criteria.Page - 1) * criteria.PageSize)
            .Limit(criteria.PageSize)
            .ToListAsync(ct);

        return new PaginatedResult<MarketplacePackage>
        {
            Items = items,
            PageNumber = criteria.Page,
            PageSize = criteria.PageSize,
            TotalCount = (int)total,
        };
    }

    private static FilterDefinition<MarketplacePackage> BuildFilter(MarketplaceSearchCriteria criteria)
    {
        var builder = Builders<MarketplacePackage>.Filter;
        var filters = new List<FilterDefinition<MarketplacePackage>>();

        if (criteria.OnlyPublisherTenantId is not null)
            filters.Add(builder.Eq(x => x.PublisherTenantId, criteria.OnlyPublisherTenantId));

        if (!criteria.IncludeWithdrawn)
            filters.Add(builder.Eq(x => x.Status, PackageStatus.Active));

        if (!string.IsNullOrWhiteSpace(criteria.Category))
            filters.Add(builder.Eq(x => x.Category, criteria.Category.Trim().ToLowerInvariant()));

        if (criteria.Tags.Count > 0)
            filters.Add(builder.All(x => x.Tags, criteria.Tags.Select(x => x.Trim().ToLowerInvariant())));

        if (!string.IsNullOrWhiteSpace(criteria.Publisher))
            filters.Add(builder.Regex(x => x.PublisherName, Contains(criteria.Publisher)));

        if (!string.IsNullOrWhiteSpace(criteria.Text))
        {
            var pattern = Contains(criteria.Text);
            filters.Add(builder.Or(
                builder.Regex(x => x.Name, pattern),
                builder.Regex(x => x.Description, pattern)));
        }

        return filters.Count == 0
            ? builder.Empty
            : builder.And(filters);
    }

    private static MongoDB.Bson.BsonRegularExpression Contains(string text)
        => new(Regex.Escape(text.Trim()), "i");

    #endregion

    #region Access requests

    private IMongoCollection<AccessRequest> Requests
        => database.GetCollection<AccessRequest>(HostCollections.AccessRequests);

    public async Task<AccessRequest?> FindRequestAsync(
        Guid id,
        CancellationToken ct = default)
        => await Requests
            .Find(x => x.Id == id)
            .FirstOrDefaultAsync(ct);

    public async Task<AccessRequest?> FindOpenRequestAsync(
        Guid packageId,
        string requesterTenantId,
        CancellationToken ct = default)
        => await Requests
            .Find(x => x.PackageId == packageId
                && x.RequesterTenantId == requesterTenantId
                && (x.Status == AccessRequestStatus.Pending
                    || x.Status == AccessRequestStatus.Approved))
            .FirstOrDefaultAsync(ct);

    public async Task<bool> TryAddRequestAsync(
        AccessRequest request,
        CancellationToken ct = default)
    {
        try
        {
            await Requests.InsertOneAsync(request, cancellationToken: ct);

            return true;
        }
        catch (MongoWriteException ex) when (ex.WriteError.Category == ServerErrorCategory.DuplicateKey)
        {
            return false;
        }
    }

    public async Task ReplaceRequestAsync(
        AccessRequest request,
        CancellationToken ct = default)
    {
        request.Touch();
        await Requests.ReplaceOneAsync(
            x => x.Id == request.Id,
            request,
            cancellationToken: ct);
    }

    public async Task<PaginatedResult<AccessRequest>> ListRequestsAsync(
        string tenantKey,
        bool incoming,
        AccessRequestStatus? status,
        int page,
        int pageSize,
        CancellationToken ct = default)
    {
        var builder = Builders<AccessRequest>.Filter;
        var filter = incoming
            ? builder.Eq(x => x.PublisherTenantId, tenantKey)
            : builder.Eq(x => x.RequesterTenantId, tenantKey);
        if (status is not null)
            filter &= builder.Eq(x => x.Status, status.Value);

        var total = await Requests.CountDocumentsAsync(filter, cancellationToken: ct);
        var items = await Requests
            .Find(filter)
            .SortByDescending(x => x.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Limit(pageSize)
            .ToListAsync(ct);

        return new PaginatedResult<AccessRequest>
        {
            Items = items,
            PageNumber = page,
            PageSize = pageSize,
            TotalCount = (int)total,
        };
    }

    #endregion

    #region Versions

    public async Task<PackageVersionDocument?> FindVersionAsync(
        Guid packageId,
        string version,
        CancellationToken ct = default)
    {
        var id = PackageVersionDocument.BuildId(packageId, version);

        return await Versions
            .Find(x => x.Id == id)
            .FirstOrDefaultAsync(ct);
    }

    public async Task<PackageVersionDocument[]> ListVersionsAsync(
        Guid packageId,
        bool publishedOnly,
        CancellationToken ct = default)
    {
        var builder = Builders<PackageVersionDocument>.Filter;
        var filter = builder.Eq(x => x.PackageId, packageId);
        if (publishedOnly)
            filter &= builder.Eq(x => x.Status, PackageVersionStatus.Published);

        var items = await Versions
            .Find(filter)
            .SortByDescending(x => x.CreatedAt)
            .ToListAsync(ct);

        return [.. items];
    }

    public async Task<bool> SaveUnpublishedVersionAsync(
        PackageVersionDocument version,
        CancellationToken ct = default)
    {
        version.Touch();
        try
        {
            await Versions.ReplaceOneAsync(
                x => x.Id == version.Id && x.Status == PackageVersionStatus.Publishing,
                version,
                new ReplaceOptions
                {
                    IsUpsert = true,
                },
                ct);

            return true;
        }
        catch (MongoWriteException ex) when (ex.WriteError.Category == ServerErrorCategory.DuplicateKey)
        {
            return false;
        }
    }

    public async Task MarkPublishedAsync(
        string id,
        CancellationToken ct = default)
    {
        var update = Builders<PackageVersionDocument>.Update
            .Set(x => x.Status, PackageVersionStatus.Published)
            .Set(x => x.UpdatedAt, DateTime.UtcNow);
        await Versions.UpdateOneAsync(
            x => x.Id == id && x.Status == PackageVersionStatus.Publishing,
            update,
            cancellationToken: ct);
    }

    #endregion
}
