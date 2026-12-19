using NovaCore.AI.Application.Abstractions.Tenancy;
using NovaCore.AI.Application.Common.Context;
using NovaCore.AI.Application.Common.Tenancy;
using NovaCore.AI.Application.Features.Marketplace.Common;
using NovaCore.AI.Application.Features.Marketplace.DTOs;
using NovaCore.AI.Application.Features.Packages.DTOs;
using NovaCore.AI.Domain.Marketplace;

namespace NovaCore.AI.Application.Features.Marketplace.Commands.ApproveAccessRequest;

public sealed class ApproveAccessRequestHandler(
    ITenantContext tenantContext,
    ICurrentUserService user,
    AccessRequestLookup requests) : ICommandHandler<ApproveAccessRequestCommand, AccessRequest>
{
    public async Task<AccessRequest> Handle(
        ApproveAccessRequestCommand request,
        CancellationToken ct = default)
    {
        var tenantKey = tenantContext.GetKey();
        var accessRequest = await requests.FindOwnAsync(request.Id, tenantKey, ct);
        if (accessRequest.PublisherTenantId != tenantKey)
            throw new ForbiddenException("Only the publisher can decide a request.");

        accessRequest.Approve(
            tenantKey,
            user.GetUserId(),
            request.Note);

        return await requests.SaveDecisionAsync(
            accessRequest,
            "access.approved",
            ct);
    }
}
