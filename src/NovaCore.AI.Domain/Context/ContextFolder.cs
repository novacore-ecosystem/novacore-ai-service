using NovaCore.AI.Domain.Context.Enums;

namespace NovaCore.AI.Domain.Context;

/// <summary>
/// A folder of the tenant context tree
/// </summary>
public sealed class ContextFolder : AggregateRoot<Guid>, IAuditable
{
    /// <summary>Folder above, null at the top</summary>
    public Guid? ParentId { get; private set; }
    /// <summary>Display name, unique among siblings</summary>
    public string Name { get; private set; } = string.Empty;
    /// <summary>Full path from the top, used to read whole branches in one query</summary>
    public string Path { get; private set; } = string.Empty;
    /// <summary>Active or deleted</summary>
    public ResourceStatus Status { get; private set; }
    /// <summary>When it was deleted</summary>
    public DateTime? DeletedAt { get; private set; }

    private ContextFolder()
    {
    }

    /// <summary>
    /// Creates an active folder
    /// </summary>
    /// <param name="parent">Folder above, null for the top</param>
    /// <param name="name">Name</param>
    /// <returns>The folder</returns>
    public static ContextFolder Create(
        ContextFolder? parent,
        string name)
    {
        var clean = ContextNames.Validate(name, "Name");

        return new ContextFolder
        {
            Id = Guid.CreateVersion7(),
            ParentId = parent?.Id,
            Name = clean,
            Path = BuildPath(parent, clean),
            Status = ResourceStatus.Active,
        };
    }

    /// <summary>
    /// Renames the folder; descendants need <see cref="Rebase"/> afterwards
    /// </summary>
    /// <param name="name">New name</param>
    /// <param name="parent">Folder above</param>
    public void Rename(
        string name,
        ContextFolder? parent)
    {
        Name = ContextNames.Validate(name, "Name");
        Path = BuildPath(parent, Name);
        Touch();
    }

    /// <summary>
    /// Places the folder under another one; descendants need <see cref="Rebase"/> afterwards
    /// </summary>
    /// <param name="parent">New parent, null for the top</param>
    public void MoveTo(ContextFolder? parent)
    {
        var isInsideItself = parent is not null
            && (parent.Id == Id || parent.Path.StartsWith(Path + "/", StringComparison.Ordinal));
        if (isInsideItself)
            throw ExceptionFactory.InvalidState("A folder cannot be moved into itself.");

        ParentId = parent?.Id;
        Path = BuildPath(parent, Name);
        Touch();
    }

    /// <summary>
    /// Rewrites the path of a descendant after an ancestor moved or was renamed
    /// </summary>
    /// <param name="oldPrefix">Previous path of the ancestor</param>
    /// <param name="newPrefix">New path of the ancestor</param>
    public void Rebase(
        string oldPrefix,
        string newPrefix)
    {
        Path = newPrefix + Path[oldPrefix.Length..];
        Touch();
    }

    /// <summary>
    /// Removes the folder from view
    /// </summary>
    public void MarkDeleted()
    {
        Status = ResourceStatus.Deleted;
        DeletedAt = DateTime.UtcNow;
        Touch();
    }

    private static string BuildPath(
        ContextFolder? parent,
        string name)
        => $"{parent?.Path}/{name}";
}
