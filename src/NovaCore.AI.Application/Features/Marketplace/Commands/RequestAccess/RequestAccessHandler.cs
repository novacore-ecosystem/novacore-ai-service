using NovaCore.AI.Application.Abstractions.Tenancy;
using NovaCore.AI.Application.Common.Context;
using NovaCore.AI.Application.Common.Tenancy;
using NovaCore.AI.Application.Features.Marketplace.Common;
using NovaCore.AI.Application.Features.Marketplace.DTOs;
using NovaCore.AI.Application.Features.Packages.DTOs;
using NovaCore.AI.Domain.Marketplace;

namespace NovaCore.AI.Application.Features.Marketplace.Commands.RequestAccess;

public sealed class RequestAccessHandler(
    IMarketplaceStore marketplace,
    IContextStore context,
    ITenantContext tenantContext,
    ContextAuditor auditor) : ICommandHandler<RequestAccessCommand, AccessRequest>
{
    public async Task<AccessRequest> Handle(
        RequestAccessCommand request,
        CancellationToken ct = default)
    {
        var tenantKey = tenantContext.GetKey();
        var package = await marketplace.FindPackageAsync(request.PackageId, ct);
        var isVisible = package is { Status: PackageStatus.Active };
        if (!isVisible)
            throw new NotFoundException(nameof(MarketplacePackage), request.PackageId);

        var existing = await marketplace.FindOpenRequestAsync(request.PackageId, tenantKey, ct);
        if (existing is not null) return existing;

        var accessRequest = AccessRequest.Create(
            package!,
            tenantKey,
            request.RequesterName,
            request.Message);
        var added = await marketplace.TryAddRequestAsync(accessRequest, ct);
        if (!added)
            return await marketplace.FindOpenRequestAsync(request.PackageId, tenantKey, ct)
                ?? throw new ConflictException("The request could not be created.");

        auditor.Record(
            "access.requested",
            "access-request",
            accessRequest.Id,
            request.PackageId.ToString("N"));
        await context.SaveAsync(ct);

        return accessRequest;
    }
}
