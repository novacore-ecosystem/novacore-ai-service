using NovaCore.AI.Application.Abstractions.Tenancy;
using NovaCore.AI.Application.Common.Context;
using NovaCore.AI.Application.Common.Tenancy;
using NovaCore.AI.Application.Features.Marketplace.Common;
using NovaCore.AI.Application.Features.Marketplace.DTOs;
using NovaCore.AI.Application.Features.Packages.DTOs;
using NovaCore.AI.Domain.Marketplace;

namespace NovaCore.AI.Application.Features.Marketplace.Queries.ListAccessRequests;

public sealed class ListAccessRequestsHandler(
    IMarketplaceStore marketplace,
    ITenantContext tenantContext) : IQueryHandler<ListAccessRequestsQuery, PaginatedResult<AccessRequest>>
{
    public async Task<PaginatedResult<AccessRequest>> Handle(
        ListAccessRequestsQuery request,
        CancellationToken ct = default)
    {
        return await marketplace.ListRequestsAsync(
            tenantContext.GetKey(),
            request.Incoming,
            request.Status,
            Math.Max(1, request.Page),
            Math.Clamp(request.PageSize, 1, 100),
            ct);
    }
}
