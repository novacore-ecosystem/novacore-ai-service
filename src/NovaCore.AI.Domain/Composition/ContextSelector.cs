namespace NovaCore.AI.Domain.Composition;

/// <summary>
/// One rule that picks files for a configuration
/// </summary>
public sealed class ContextSelector
{
    /// <summary>What the rule picks by</summary>
    public SelectorKind Kind { get; set; }
    /// <summary>Folder or file id, for folder and file rules</summary>
    public Guid? TargetId { get; set; }
    /// <summary>Category or tag key, for those rules</summary>
    public string? Key { get; set; }
    /// <summary>Whether a folder rule also takes subfolders</summary>
    public bool IncludeSubfolders { get; set; } = true;

    /// <summary>
    /// Checks the rule has what its kind needs
    /// </summary>
    public void Validate()
    {
        var needsTarget = Kind is SelectorKind.Folder or SelectorKind.File;
        if (needsTarget && TargetId is null)
            throw ExceptionFactory.InvalidState("Folder and file rules need a target id.");

        var needsKey = Kind is SelectorKind.Category or SelectorKind.Tag;
        if (needsKey && string.IsNullOrWhiteSpace(Key))
            throw ExceptionFactory.InvalidState("Category and tag rules need a key.");

        if (Key is not null)
            Key = Key.Trim().ToLowerInvariant();
    }
}
