using NovaCore.AI.Application.Abstractions.Tenancy;
using NovaCore.AI.Application.Common.Context;
using NovaCore.AI.Application.Common.Tenancy;
using NovaCore.AI.Application.Features.Marketplace.Common;
using NovaCore.AI.Application.Features.Marketplace.DTOs;
using NovaCore.AI.Application.Features.Packages.DTOs;
using NovaCore.AI.Domain.Marketplace;

namespace NovaCore.AI.Application.Features.Marketplace.Commands.RejectAccessRequest;

public sealed class RejectAccessRequestHandler(
    ITenantContext tenantContext,
    ICurrentUserService user,
    AccessRequestLookup requests) : ICommandHandler<RejectAccessRequestCommand, AccessRequest>
{
    public async Task<AccessRequest> Handle(
        RejectAccessRequestCommand request,
        CancellationToken ct = default)
    {
        var tenantKey = tenantContext.GetKey();
        var accessRequest = await requests.FindOwnAsync(request.Id, tenantKey, ct);
        if (accessRequest.PublisherTenantId != tenantKey)
            throw new ForbiddenException("Only the publisher can decide a request.");

        accessRequest.Reject(
            tenantKey,
            user.GetUserId(),
            request.Note);

        return await requests.SaveDecisionAsync(
            accessRequest,
            "access.rejected",
            ct);
    }
}
