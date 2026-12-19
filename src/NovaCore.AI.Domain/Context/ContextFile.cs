using NovaCore.AI.Domain.Context.Enums;

namespace NovaCore.AI.Domain.Context;

/// <summary>
/// A file of the tenant context; the content lives in object storage
/// </summary>
public sealed class ContextFile : AggregateRoot<Guid>, IAuditable
{
    /// <summary>Folder holding the file, null at the top</summary>
    public Guid? FolderId { get; private set; }
    /// <summary>Display name, unique inside the folder</summary>
    public string Name { get; private set; } = string.Empty;
    /// <summary>Media type of the current content</summary>
    public string ContentType { get; private set; } = string.Empty;
    /// <summary>Size in bytes of the current content</summary>
    public long SizeBytes { get; private set; }
    /// <summary>Lifecycle state</summary>
    public ResourceStatus Status { get; private set; }
    /// <summary>Number of the committed version in use, 0 before the first upload is confirmed</summary>
    public int CurrentVersion { get; private set; }
    /// <summary>Number given to the next version</summary>
    public int NextVersion { get; private set; } = 1;
    /// <summary>Category key, empty when none</summary>
    public string Category { get; private set; } = string.Empty;
    /// <summary>Lower case tags</summary>
    public List<string> Tags { get; private set; } = [];
    /// <summary>Package and version this file was cloned from, empty for original files</summary>
    public string SourcePackage { get; private set; } = string.Empty;
    /// <summary>When it was deleted</summary>
    public DateTime? DeletedAt { get; private set; }

    private ContextFile()
    {
    }

    /// <summary>
    /// Creates a file that waits for its first upload
    /// </summary>
    /// <param name="folderId">Folder</param>
    /// <param name="name">Name</param>
    /// <param name="contentType">Media type</param>
    /// <returns>The file</returns>
    public static ContextFile CreatePending(
        Guid? folderId,
        string name,
        string contentType)
        => new()
        {
            Id = Guid.CreateVersion7(),
            FolderId = folderId,
            Name = ContextNames.Validate(name, "Name"),
            ContentType = Guard.Required(
                contentType,
                200,
                "Content type"),
            Status = ResourceStatus.Pending,
        };

    /// <summary>
    /// Creates an active file whose first version is already committed, for cloned content
    /// </summary>
    /// <param name="id">File id</param>
    /// <param name="folderId">Folder</param>
    /// <param name="name">Name</param>
    /// <param name="contentType">Media type</param>
    /// <param name="sizeBytes">Size in bytes</param>
    /// <param name="category">Category key</param>
    /// <param name="tags">Tags</param>
    /// <param name="source">Package id and version</param>
    /// <returns>The file</returns>
    public static ContextFile CreateImported(
        Guid id,
        Guid? folderId,
        string name,
        string contentType,
        long sizeBytes,
        string? category,
        IEnumerable<string>? tags,
        string source)
    {
        var file = new ContextFile
        {
            Id = id,
            FolderId = folderId,
            Name = ContextNames.Validate(name, "Name"),
            ContentType = Guard.Required(
                contentType,
                200,
                "Content type"),
            Status = ResourceStatus.Pending,
        };
        file.Classify(category, tags);
        file.MarkImported(source);
        file.NextVersion = 2;
        file.Activate(
            1,
            sizeBytes,
            file.ContentType);

        return file;
    }

    /// <summary>
    /// Takes the next version number
    /// </summary>
    /// <returns>The number reserved for an upload</returns>
    public int ReserveVersion()
        => NextVersion++;

    /// <summary>
    /// Makes a confirmed upload the current content
    /// </summary>
    /// <param name="versionNo">Version number</param>
    /// <param name="sizeBytes">Size in bytes</param>
    /// <param name="contentType">Media type</param>
    public void Activate(
        int versionNo,
        long sizeBytes,
        string contentType)
    {
        if (Status == ResourceStatus.Deleted)
            throw ExceptionFactory.InvalidState("A deleted file cannot receive content.");

        if (versionNo > CurrentVersion)
        {
            CurrentVersion = versionNo;
            SizeBytes = sizeBytes;
            ContentType = contentType;
        }

        Status = ResourceStatus.Active;
        Touch();
    }

    /// <summary>
    /// Renames the file
    /// </summary>
    /// <param name="name">New name</param>
    public void Rename(string name)
    {
        Name = ContextNames.Validate(name, "Name");
        Touch();
    }

    /// <summary>
    /// Moves the file to a folder
    /// </summary>
    /// <param name="folderId">Folder, null for the top</param>
    public void MoveTo(Guid? folderId)
    {
        FolderId = folderId;
        Touch();
    }

    /// <summary>
    /// Replaces category and tags
    /// </summary>
    /// <param name="category">Category key</param>
    /// <param name="tags">Tags</param>
    public void Classify(
        string? category,
        IEnumerable<string>? tags)
    {
        Category = Guard.Optional(
            category,
            100,
            "Category").ToLowerInvariant();
        Tags = ContextNames.NormalizeTags(tags);
        Touch();
    }

    /// <summary>
    /// Records where a cloned file came from
    /// </summary>
    /// <param name="source">Package id and version</param>
    public void MarkImported(string source)
    {
        SourcePackage = Guard.Required(
            source,
            200,
            "Source");
    }

    /// <summary>
    /// Removes the file from view
    /// </summary>
    public void MarkDeleted()
    {
        Status = ResourceStatus.Deleted;
        DeletedAt = DateTime.UtcNow;
        Touch();
    }
}
