namespace NovaCore.AI.Domain.Marketplace;

public enum AccessRequestStatus
{
    /// <summary>Waiting for the publisher</summary>
    Pending = 1,
    /// <summary>Allows the requester to import any published version</summary>
    Approved = 2,
    /// <summary>Refused by the publisher</summary>
    Rejected = 3,
    /// <summary>Withdrawn by the requester before a decision</summary>
    Cancelled = 4,
}

/// <summary>
/// A tenant asking a publisher for access to a package
/// </summary>
public sealed class AccessRequest : Document<Guid>
{
    /// <summary>Requested package</summary>
    public Guid PackageId { get; set; }
    /// <summary>Tenant that owns the package</summary>
    public string PublisherTenantId { get; set; } = string.Empty;
    /// <summary>Tenant that asks</summary>
    public string RequesterTenantId { get; set; } = string.Empty;
    /// <summary>Name the requester shows</summary>
    public string RequesterName { get; set; } = string.Empty;
    /// <summary>Why access is needed</summary>
    public string Message { get; set; } = string.Empty;
    /// <summary>State</summary>
    public AccessRequestStatus Status { get; set; }
    /// <summary>User who decided</summary>
    public Guid? DecidedBy { get; set; }
    /// <summary>When it was decided</summary>
    public DateTime? DecidedAt { get; set; }
    /// <summary>Reason given with the decision</summary>
    public string DecisionNote { get; set; } = string.Empty;

    /// <summary>
    /// Creates a pending request
    /// </summary>
    /// <param name="package">Requested package</param>
    /// <param name="requesterTenantId">Requesting tenant</param>
    /// <param name="requesterName">Name shown to the publisher</param>
    /// <param name="message">Reason</param>
    /// <returns>The request</returns>
    public static AccessRequest Create(
        MarketplacePackage package,
        string requesterTenantId,
        string requesterName,
        string? message)
    {
        if (package.PublisherTenantId == requesterTenantId)
            throw ExceptionFactory.InvalidState("A tenant cannot request its own package.");

        if (package.Status != PackageStatus.Active)
            throw ExceptionFactory.InvalidState("The package is not available.");

        return new AccessRequest
        {
            Id = Guid.CreateVersion7(),
            PackageId = package.Id,
            PublisherTenantId = package.PublisherTenantId,
            RequesterTenantId = requesterTenantId,
            RequesterName = Guard.Required(
                requesterName,
                200,
                "Requester name"),
            Message = Guard.Optional(
                message,
                1000,
                "Message"),
            Status = AccessRequestStatus.Pending,
        };
    }

    /// <summary>
    /// Grants access; only the publisher decides
    /// </summary>
    /// <param name="tenantKey">Tenant that decides</param>
    /// <param name="userId">User that decides</param>
    /// <param name="note">Note</param>
    public void Approve(
        string tenantKey,
        Guid? userId,
        string? note)
        => Decide(
            AccessRequestStatus.Approved,
            tenantKey,
            userId,
            note);

    /// <summary>
    /// Refuses access; only the publisher decides
    /// </summary>
    /// <param name="tenantKey">Tenant that decides</param>
    /// <param name="userId">User that decides</param>
    /// <param name="note">Note</param>
    public void Reject(
        string tenantKey,
        Guid? userId,
        string? note)
        => Decide(
            AccessRequestStatus.Rejected,
            tenantKey,
            userId,
            note);

    /// <summary>
    /// Withdraws a pending request; only the requester can
    /// </summary>
    /// <param name="tenantKey">Tenant that cancels</param>
    /// <param name="userId">User that cancels</param>
    public void Cancel(
        string tenantKey,
        Guid? userId)
    {
        if (tenantKey != RequesterTenantId)
            throw ExceptionFactory.InvalidState("Only the requester can cancel a request.");

        EnsurePending();
        Status = AccessRequestStatus.Cancelled;
        DecidedBy = userId;
        DecidedAt = DateTime.UtcNow;
        Touch();
    }

    private void Decide(
        AccessRequestStatus status,
        string tenantKey,
        Guid? userId,
        string? note)
    {
        if (tenantKey != PublisherTenantId)
            throw ExceptionFactory.InvalidState("Only the publisher can decide a request.");

        EnsurePending();
        Status = status;
        DecidedBy = userId;
        DecidedAt = DateTime.UtcNow;
        DecisionNote = Guard.Optional(
            note,
            1000,
            "Note");
        Touch();
    }

    private void EnsurePending()
    {
        if (Status != AccessRequestStatus.Pending)
            throw ExceptionFactory.InvalidState($"The request is already {Status}.");
    }
}
