using NovaCore.AI.Application.Common.Context;
using NovaCore.AI.Domain.Marketplace;

namespace NovaCore.AI.Application.Features.Marketplace.Common;

public sealed class AccessRequestLookup(
    IMarketplaceStore marketplace,
    IContextStore context,
    ContextAuditor auditor)
{
    // A request is visible only to its two tenants; others see nothing
    public async Task<AccessRequest> FindOwnAsync(
        Guid id,
        string tenantKey,
        CancellationToken ct = default)
    {
        var request = await marketplace.FindRequestAsync(id, ct);
        var isParty = request is not null
            && (request.PublisherTenantId == tenantKey || request.RequesterTenantId == tenantKey);

        return isParty
            ? request!
            : throw new NotFoundException(nameof(AccessRequest), id);
    }

    public async Task<AccessRequest> SaveDecisionAsync(
        AccessRequest request,
        string action,
        CancellationToken ct = default)
    {
        await marketplace.ReplaceRequestAsync(request, ct);
        auditor.Record(
            action,
            "access-request",
            request.Id,
            request.PackageId.ToString("N"));
        await context.SaveAsync(ct);

        return request;
    }
}
