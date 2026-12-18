namespace NovaCore.AI.Domain.Context;

/// <summary>
/// One recorded action on a context resource
/// </summary>
public sealed class ContextAuditEntry : AggregateRoot<Guid>
{
    /// <summary>What happened, such as file.renamed</summary>
    public string Action { get; private set; } = string.Empty;
    /// <summary>Kind of resource</summary>
    public string ResourceType { get; private set; } = string.Empty;
    /// <summary>Resource id</summary>
    public Guid ResourceId { get; private set; }
    /// <summary>User who acted, null for the system</summary>
    public Guid? ActorId { get; private set; }
    /// <summary>Short detail, never content</summary>
    public string Detail { get; private set; } = string.Empty;

    private ContextAuditEntry()
    {
    }

    /// <summary>
    /// Creates an entry
    /// </summary>
    /// <param name="action">Action</param>
    /// <param name="resourceType">Resource kind</param>
    /// <param name="resourceId">Resource id</param>
    /// <param name="actorId">User</param>
    /// <param name="detail">Detail</param>
    /// <returns>The entry</returns>
    public static ContextAuditEntry Create(
        string action,
        string resourceType,
        Guid resourceId,
        Guid? actorId,
        string? detail)
        => new()
        {
            Id = Guid.CreateVersion7(),
            Action = action,
            ResourceType = resourceType,
            ResourceId = resourceId,
            ActorId = actorId,
            Detail = Guard.Optional(
                detail,
                500,
                "Detail"),
        };
}
