using NovaCore.AI.Domain.Marketplace;

namespace NovaCore.AI.Application.Abstractions.Packages;

/// <summary>
/// The shared catalog in the host database
/// </summary>
public interface IMarketplaceStore
{
    Task<MarketplacePackage?> FindPackageAsync(
        Guid id,
        CancellationToken ct = default);

    /// <summary>
    /// Adds a package; a repeated id is ignored
    /// </summary>
    /// <param name="package">Package</param>
    /// <returns>True when added</returns>
    Task<bool> TryAddPackageAsync(
        MarketplacePackage package,
        CancellationToken ct = default);

    Task ReplacePackageAsync(
        MarketplacePackage package,
        CancellationToken ct = default);

    Task<PaginatedResult<MarketplacePackage>> SearchPackagesAsync(
        MarketplaceSearchCriteria criteria,
        CancellationToken ct = default);

    Task<PackageVersionDocument?> FindVersionAsync(
        Guid packageId,
        string version,
        CancellationToken ct = default);

    /// <summary>
    /// Lists versions of a package, newest first by publish time
    /// </summary>
    /// <param name="packageId">Package</param>
    /// <param name="publishedOnly">Skip versions still being published</param>
    Task<PackageVersionDocument[]> ListVersionsAsync(
        Guid packageId,
        bool publishedOnly,
        CancellationToken ct = default);

    /// <summary>
    /// Writes a version that is still being published; a published version is never replaced
    /// </summary>
    /// <param name="version">Version</param>
    /// <returns>False when the version is already published</returns>
    Task<bool> SaveUnpublishedVersionAsync(
        PackageVersionDocument version,
        CancellationToken ct = default);

    Task<AccessRequest?> FindRequestAsync(
        Guid id,
        CancellationToken ct = default);

    /// <summary>
    /// Finds the pending or approved request of a tenant for a package
    /// </summary>
    /// <param name="packageId">Package</param>
    /// <param name="requesterTenantId">Requesting tenant</param>
    Task<AccessRequest?> FindOpenRequestAsync(
        Guid packageId,
        string requesterTenantId,
        CancellationToken ct = default);

    /// <summary>
    /// Adds a request; false when the tenant already has an open one
    /// </summary>
    /// <param name="request">Request</param>
    Task<bool> TryAddRequestAsync(
        AccessRequest request,
        CancellationToken ct = default);

    Task ReplaceRequestAsync(
        AccessRequest request,
        CancellationToken ct = default);

    /// <summary>
    /// Lists requests a tenant sent or received, newest first
    /// </summary>
    /// <param name="tenantKey">Tenant</param>
    /// <param name="incoming">True for requests about its packages</param>
    /// <param name="status">Status filter</param>
    /// <param name="page">Page number</param>
    /// <param name="pageSize">Page size</param>
    Task<PaginatedResult<AccessRequest>> ListRequestsAsync(
        string tenantKey,
        bool incoming,
        AccessRequestStatus? status,
        int page,
        int pageSize,
        CancellationToken ct = default);

    /// <summary>
    /// Seals a version
    /// </summary>
    /// <param name="id">Version document id</param>
    Task MarkPublishedAsync(
        string id,
        CancellationToken ct = default);
}

public sealed record MarketplaceSearchCriteria(
    string? Text,
    string? Category,
    IReadOnlyCollection<string> Tags,
    string? Publisher,
    string? OnlyPublisherTenantId,
    bool IncludeWithdrawn,
    int Page,
    int PageSize);
