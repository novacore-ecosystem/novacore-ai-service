using NovaCore.AI.Application.Abstractions.Tenancy;
using NovaCore.AI.Application.Common.Context;
using NovaCore.AI.Application.Common.Tenancy;
using NovaCore.AI.Application.Features.Marketplace.Common;
using NovaCore.AI.Application.Features.Marketplace.DTOs;
using NovaCore.AI.Application.Features.Packages.DTOs;
using NovaCore.AI.Domain.Marketplace;

namespace NovaCore.AI.Application.Features.Marketplace.Queries.SearchPackages;

public sealed class SearchPackagesHandler(
    IMarketplaceStore marketplace,
    ITenantContext tenantContext) : IQueryHandler<SearchPackagesQuery, PaginatedResult<PackageSummaryDto>>
{
    public async Task<PaginatedResult<PackageSummaryDto>> Handle(
        SearchPackagesQuery request,
        CancellationToken ct = default)
    {
        var tenantKey = tenantContext.GetKey();
        var effective = request.Criteria with
        {
            OnlyPublisherTenantId = request.MineOnly ? tenantKey : null,
            IncludeWithdrawn = request.MineOnly,
            Page = Math.Max(1, request.Criteria.Page),
            PageSize = Math.Clamp(request.Criteria.PageSize, 1, 100),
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
}
