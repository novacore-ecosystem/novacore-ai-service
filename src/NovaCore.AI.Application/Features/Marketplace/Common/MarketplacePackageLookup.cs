using NovaCore.AI.Application.Abstractions.Tenancy;
using NovaCore.AI.Application.Common.Tenancy;
using NovaCore.AI.Domain.Marketplace;

namespace NovaCore.AI.Application.Features.Marketplace.Common;

public sealed class MarketplacePackageLookup(
    IMarketplaceStore marketplace,
    ITenantContext tenantContext)
{
    public async Task<MarketplacePackage> FindVisibleAsync(
        Guid packageId,
        CancellationToken ct = default)
    {
        var package = await marketplace.FindPackageAsync(packageId, ct)
            ?? throw new NotFoundException(nameof(MarketplacePackage), packageId);
        var isOwn = package.PublisherTenantId == tenantContext.GetKey();
        if (package.Status != PackageStatus.Active && !isOwn)
            throw new NotFoundException(nameof(MarketplacePackage), packageId);

        return package;
    }
}
