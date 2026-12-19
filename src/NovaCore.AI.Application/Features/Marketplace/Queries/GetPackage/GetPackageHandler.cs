using NovaCore.AI.Application.Abstractions.Tenancy;
using NovaCore.AI.Application.Common.Context;
using NovaCore.AI.Application.Common.Tenancy;
using NovaCore.AI.Application.Features.Marketplace.Common;
using NovaCore.AI.Application.Features.Marketplace.DTOs;
using NovaCore.AI.Application.Features.Packages.DTOs;
using NovaCore.AI.Domain.Marketplace;

namespace NovaCore.AI.Application.Features.Marketplace.Queries.GetPackage;

public sealed class GetPackageHandler(
    IMarketplaceStore marketplace,
    ITenantContext tenantContext,
    MarketplacePackageLookup lookup) : IQueryHandler<GetPackageQuery, PackageDetailDto>
{
    public async Task<PackageDetailDto> Handle(
        GetPackageQuery request,
        CancellationToken ct = default)
    {
        var package = await lookup.FindVisibleAsync(request.PackageId, ct);
        var versions = await marketplace.ListVersionsAsync(request.PackageId, true, ct);

        return new PackageDetailDto(
            PackageSummaryDto.From(package, tenantContext.GetKey()),
            [.. versions.Select(x => PackageVersionDto.From(x, false))]);
    }
}
