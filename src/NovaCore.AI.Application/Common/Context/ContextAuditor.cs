using NovaCore.AI.Domain.Context;

namespace NovaCore.AI.Application.Common.Context;

/// <summary>
/// Adds audit entries to the unit of work of the caller
/// </summary>
public sealed class ContextAuditor(
    IContextStore store,
    ICurrentUserService user)
{
    public void Record(
        string action,
        string resourceType,
        Guid resourceId,
        string? detail = null)
    {
        var entry = ContextAuditEntry.Create(
            action,
            resourceType,
            resourceId,
            user.GetUserId(),
            detail);
        store.Add(entry);
    }
}
