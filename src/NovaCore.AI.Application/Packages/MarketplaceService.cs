using NovaCore.AI.Application.Abstractions.Tenancy;
using NovaCore.AI.Domain.Marketplace;

namespace NovaCore.AI.Application.Packages;

/// <summary>
/// Discovery of shared packages and their versions
/// </summary>
public sealed class MarketplaceService(
    IMarketplaceStore marketplace,
    ITenantContext tenantContext,
    ContextAuditor auditor,
    IContextStore context)
{
    public async Task<PaginatedResult<PackageSummaryDto>> SearchAsync(
        MarketplaceSearchCriteria criteria,
        bool mineOnly,
        CancellationToken ct = default)
    {
        var tenantKey = TenantKey();
        var effective = criteria with
        {
            OnlyPublisherTenantId = mineOnly ? tenantKey : null,
            IncludeWithdrawn = mineOnly,
            Page = Math.Max(1, criteria.Page),
            PageSize = Math.Clamp(criteria.PageSize, 1, 100),
        };
        var page = await marketplace.SearchPackagesAsync(effective, ct);

        return new PaginatedResult<PackageSummaryDto>
        {
            Items = [.. page.Items.Select(x => PackageSummaryDto.From(x, tenantKey))],
            PageNumber = page.PageNumber,
            PageSize = page.PageSize,
            TotalCount = page.TotalCount,
        };
    }

    public async Task<PackageDetailDto> GetAsync(
        Guid packageId,
        CancellationToken ct = default)
    {
        var package = await FindVisibleAsync(packageId, ct);
        var versions = await marketplace.ListVersionsAsync(packageId, true, ct);

        return new PackageDetailDto(
            PackageSummaryDto.From(package, TenantKey()),
            [.. versions.Select(x => PackageVersionDto.From(x, false))]);
    }

    public async Task<PackageVersionDto> GetVersionAsync(
        Guid packageId,
        string version,
        CancellationToken ct = default)
    {
        await FindVisibleAsync(packageId, ct);
        var document = await marketplace.FindVersionAsync(packageId, version, ct);
        if (document is not { Status: PackageVersionStatus.Published })
            throw new NotFoundException(nameof(PackageVersionDocument), version);

        return PackageVersionDto.From(document, true);
    }

    public async Task SetStatusAsync(
        Guid packageId,
        PackageStatus status,
        CancellationToken ct = default)
    {
        var package = await marketplace.FindPackageAsync(packageId, ct)
            ?? throw new NotFoundException(nameof(MarketplacePackage), packageId);
        if (package.PublisherTenantId != TenantKey())
            throw new ForbiddenException("Only the publisher can change a package.");

        package.Status = status;
        await marketplace.ReplacePackageAsync(package, ct);
        auditor.Record(
            $"package.{status.ToString().ToLowerInvariant()}",
            "package",
            packageId);
        await context.SaveAsync(ct);
    }

    private async Task<MarketplacePackage> FindVisibleAsync(
        Guid packageId,
        CancellationToken ct)
    {
        var package = await marketplace.FindPackageAsync(packageId, ct)
            ?? throw new NotFoundException(nameof(MarketplacePackage), packageId);
        var isOwn = package.PublisherTenantId == TenantKey();
        if (package.Status != PackageStatus.Active && !isOwn)
            throw new NotFoundException(nameof(MarketplacePackage), packageId);

        return package;
    }

    private string TenantKey()
        => tenantContext.TenantId?.ToString("N") ?? "host";
}
