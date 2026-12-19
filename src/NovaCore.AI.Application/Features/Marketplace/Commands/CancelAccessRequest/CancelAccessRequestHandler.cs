using NovaCore.AI.Application.Abstractions.Tenancy;
using NovaCore.AI.Application.Common.Context;
using NovaCore.AI.Application.Common.Tenancy;
using NovaCore.AI.Application.Features.Marketplace.Common;
using NovaCore.AI.Application.Features.Marketplace.DTOs;
using NovaCore.AI.Application.Features.Packages.DTOs;
using NovaCore.AI.Domain.Marketplace;

namespace NovaCore.AI.Application.Features.Marketplace.Commands.CancelAccessRequest;

public sealed class CancelAccessRequestHandler(
    ITenantContext tenantContext,
    ICurrentUserService user,
    AccessRequestLookup requests) : ICommandHandler<CancelAccessRequestCommand, AccessRequest>
{
    public async Task<AccessRequest> Handle(
        CancelAccessRequestCommand request,
        CancellationToken ct = default)
    {
        var tenantKey = tenantContext.GetKey();
        var accessRequest = await requests.FindOwnAsync(request.Id, tenantKey, ct);
        if (accessRequest.RequesterTenantId != tenantKey)
            throw new ForbiddenException("Only the requester can cancel a request.");

        accessRequest.Cancel(tenantKey, user.GetUserId());

        return await requests.SaveDecisionAsync(
            accessRequest,
            "access.cancelled",
            ct);
    }
}
