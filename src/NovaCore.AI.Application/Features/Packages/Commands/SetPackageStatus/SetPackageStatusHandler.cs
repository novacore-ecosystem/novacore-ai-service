using NovaCore.AI.Application.Abstractions.Tenancy;
using NovaCore.AI.Application.Common.Context;
using NovaCore.AI.Application.Common.Tenancy;
using NovaCore.AI.Application.Features.Marketplace.Common;
using NovaCore.AI.Application.Features.Marketplace.DTOs;
using NovaCore.AI.Application.Features.Packages.DTOs;
using NovaCore.AI.Domain.Marketplace;

namespace NovaCore.AI.Application.Features.Packages.Commands.SetPackageStatus;

public sealed class SetPackageStatusHandler(
    IMarketplaceStore marketplace,
    ITenantContext tenantContext,
    ContextAuditor auditor,
    IContextStore context) : ICommandHandler<SetPackageStatusCommand>
{
    public async Task Handle(
        SetPackageStatusCommand request,
        CancellationToken ct = default)
    {
        var package = await marketplace.FindPackageAsync(request.PackageId, ct)
            ?? throw new NotFoundException(nameof(MarketplacePackage), request.PackageId);
        if (package.PublisherTenantId != tenantContext.GetKey())
            throw new ForbiddenException("Only the publisher can change a package.");

        package.Status = request.Status;
        await marketplace.ReplacePackageAsync(package, ct);
        auditor.Record(
            $"package.{request.Status.ToString().ToLowerInvariant()}",
            "package",
            request.PackageId);
        await context.SaveAsync(ct);
    }
}
