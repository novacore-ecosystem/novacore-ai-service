namespace NovaCore.AI.Domain.Context.Enums;

public enum VersionStatus
{
    /// <summary>Upload URL issued, content not confirmed</summary>
    Pending = 1,
    /// <summary>Content confirmed and immutable</summary>
    Committed = 2,
    /// <summary>Upload expired or was rejected</summary>
    Failed = 3,
}
