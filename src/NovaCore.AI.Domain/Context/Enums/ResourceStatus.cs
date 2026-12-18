namespace NovaCore.AI.Domain.Context.Enums;

public enum ResourceStatus
{
    /// <summary>Upload requested, content not confirmed yet</summary>
    Pending = 1,
    /// <summary>Visible and usable</summary>
    Active = 2,
    /// <summary>Removed from view, content kept until purged</summary>
    Deleted = 3,
}
