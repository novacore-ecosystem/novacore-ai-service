using NovaCore.AI.Application.Abstractions.Tenancy;
using NovaCore.AI.Application.Common.Context;
using NovaCore.AI.Application.Common.Tenancy;
using NovaCore.AI.Application.Features.Marketplace.Common;
using NovaCore.AI.Application.Features.Marketplace.DTOs;
using NovaCore.AI.Application.Features.Packages.DTOs;
using NovaCore.AI.Domain.Marketplace;

using NovaCore.AI.Domain.Packages;

namespace NovaCore.AI.Application.Features.Marketplace.Queries.GetPackageVersion;

public sealed class GetPackageVersionHandler(
    IMarketplaceStore marketplace,
    MarketplacePackageLookup lookup) : IQueryHandler<GetPackageVersionQuery, PackageVersionDto>
{
    public async Task<PackageVersionDto> Handle(
        GetPackageVersionQuery request,
        CancellationToken ct = default)
    {
        await lookup.FindVisibleAsync(request.PackageId, ct);
        var document = await marketplace.FindVersionAsync(request.PackageId, request.Version, ct);
        if (document is not { Status: PackageVersionStatus.Published })
            throw new NotFoundException(nameof(PackageVersionDocument), request.Version);

        return PackageVersionDto.From(document, true);
    }
}
