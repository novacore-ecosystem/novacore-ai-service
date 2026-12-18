using NovaCore.AI.Application.Abstractions.Tenancy;
using NovaCore.AI.Domain.Marketplace;

namespace NovaCore.AI.Application.Packages;

public sealed class AccessRequestService(
    IMarketplaceStore marketplace,
    IContextStore context,
    ITenantContext tenantContext,
    ICurrentUserService user,
    ContextAuditor auditor)
{
    public async Task<AccessRequest> RequestAsync(
        Guid packageId,
        string requesterName,
        string? message,
        CancellationToken ct = default)
    {
        var tenantKey = TenantKey();
        var package = await marketplace.FindPackageAsync(packageId, ct);
        var isVisible = package is { Status: PackageStatus.Active };
        if (!isVisible)
            throw new NotFoundException(nameof(MarketplacePackage), packageId);

        var existing = await marketplace.FindOpenRequestAsync(packageId, tenantKey, ct);
        if (existing is not null) return existing;

        var request = AccessRequest.Create(
            package!,
            tenantKey,
            requesterName,
            message);
        var added = await marketplace.TryAddRequestAsync(request, ct);
        if (!added)
            return await marketplace.FindOpenRequestAsync(packageId, tenantKey, ct)
                ?? throw new ConflictException("The request could not be created.");

        auditor.Record(
            "access.requested",
            "access-request",
            request.Id,
            packageId.ToString("N"));
        await context.SaveAsync(ct);

        return request;
    }

    public Task<PaginatedResult<AccessRequest>> ListAsync(
        bool incoming,
        AccessRequestStatus? status,
        int page,
        int pageSize,
        CancellationToken ct = default)
        => marketplace.ListRequestsAsync(
            TenantKey(),
            incoming,
            status,
            Math.Max(1, page),
            Math.Clamp(pageSize, 1, 100),
            ct);

    public Task<AccessRequest> ApproveAsync(
        Guid id,
        string? note,
        CancellationToken ct = default)
        => DecideAsync(
            id,
            "access.approved",
            (request, tenantKey) => request.Approve(tenantKey, user.GetUserId(), note),
            ct);

    public Task<AccessRequest> RejectAsync(
        Guid id,
        string? note,
        CancellationToken ct = default)
        => DecideAsync(
            id,
            "access.rejected",
            (request, tenantKey) => request.Reject(tenantKey, user.GetUserId(), note),
            ct);

    public async Task<AccessRequest> CancelAsync(
        Guid id,
        CancellationToken ct = default)
    {
        var tenantKey = TenantKey();
        var request = await FindOwnAsync(id, tenantKey, ct);
        if (request.RequesterTenantId != tenantKey)
            throw new ForbiddenException("Only the requester can cancel a request.");

        request.Cancel(tenantKey, user.GetUserId());

        return await SaveDecisionAsync(
            request,
            "access.cancelled",
            ct);
    }

    private async Task<AccessRequest> DecideAsync(
        Guid id,
        string action,
        Action<AccessRequest, string> decide,
        CancellationToken ct)
    {
        var tenantKey = TenantKey();
        var request = await FindOwnAsync(id, tenantKey, ct);
        if (request.PublisherTenantId != tenantKey)
            throw new ForbiddenException("Only the publisher can decide a request.");

        decide(request, tenantKey);

        return await SaveDecisionAsync(request, action, ct);
    }

    private async Task<AccessRequest> SaveDecisionAsync(
        AccessRequest request,
        string action,
        CancellationToken ct)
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

    // A request is visible only to its two tenants; others see nothing
    private async Task<AccessRequest> FindOwnAsync(
        Guid id,
        string tenantKey,
        CancellationToken ct)
    {
        var request = await marketplace.FindRequestAsync(id, ct);
        var isParty = request is not null
            && (request.PublisherTenantId == tenantKey || request.RequesterTenantId == tenantKey);

        return isParty
            ? request!
            : throw new NotFoundException(nameof(AccessRequest), id);
    }

    private string TenantKey()
        => tenantContext.TenantId?.ToString("N") ?? "host";
}
