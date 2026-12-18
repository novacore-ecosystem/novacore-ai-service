using NovaCore.AI.Domain.Context;

namespace NovaCore.AI.Domain.Packages;

/// <summary>
/// A tenant owned package under construction; publishing turns it into immutable versions
/// </summary>
public sealed class ContextPackageDraft : AggregateRoot<Guid>, IAuditable
{
    /// <summary>Most files in one package</summary>
    public const int MaxFiles = 200;

    /// <summary>Package name shown in the marketplace</summary>
    public string Name { get; private set; } = string.Empty;
    /// <summary>What the package gives</summary>
    public string Description { get; private set; } = string.Empty;
    /// <summary>Category key</summary>
    public string Category { get; private set; } = string.Empty;
    /// <summary>Lower case tags</summary>
    public List<string> Tags { get; private set; } = [];
    /// <summary>Cover image address, empty when none</summary>
    public string CoverUrl { get; private set; } = string.Empty;
    /// <summary>Name the publisher shows publicly</summary>
    public string PublisherName { get; private set; } = string.Empty;
    /// <summary>Files in package order</summary>
    public List<Guid> FileIds { get; private set; } = [];
    /// <summary>Marketplace id, set at the first publish</summary>
    public Guid? PackageId { get; private set; }
    /// <summary>Latest version published from this draft</summary>
    public string LastVersion { get; private set; } = string.Empty;

    private ContextPackageDraft()
    {
    }

    /// <summary>
    /// Creates a draft
    /// </summary>
    /// <param name="name">Name</param>
    /// <param name="description">Description</param>
    /// <param name="category">Category</param>
    /// <param name="tags">Tags</param>
    /// <param name="coverUrl">Cover image address</param>
    /// <param name="publisherName">Public publisher name</param>
    /// <param name="fileIds">Files</param>
    /// <returns>The draft</returns>
    public static ContextPackageDraft Create(
        string name,
        string? description,
        string? category,
        IEnumerable<string>? tags,
        string? coverUrl,
        string publisherName,
        IEnumerable<Guid> fileIds)
    {
        var draft = new ContextPackageDraft
        {
            Id = Guid.CreateVersion7(),
        };
        draft.Change(
            name,
            description,
            category,
            tags,
            coverUrl,
            publisherName,
            fileIds);

        return draft;
    }

    /// <summary>
    /// Replaces every editable field
    /// </summary>
    /// <param name="name">Name</param>
    /// <param name="description">Description</param>
    /// <param name="category">Category</param>
    /// <param name="tags">Tags</param>
    /// <param name="coverUrl">Cover image address</param>
    /// <param name="publisherName">Public publisher name</param>
    /// <param name="fileIds">Files</param>
    public void Change(
        string name,
        string? description,
        string? category,
        IEnumerable<string>? tags,
        string? coverUrl,
        string publisherName,
        IEnumerable<Guid> fileIds)
    {
        var files = fileIds.Distinct().ToList();
        if (files.Count == 0)
            throw ExceptionFactory.RequiredField("A package needs at least one file.");

        if (files.Count > MaxFiles)
            throw ExceptionFactory.ValueTooLarge($"A package takes at most {MaxFiles} files.");

        Name = Guard.Required(
            name,
            200,
            "Name");
        Description = Guard.Optional(
            description,
            2000,
            "Description");
        Category = Guard.Optional(
            category,
            100,
            "Category").ToLowerInvariant();
        Tags = ContextNames.NormalizeTags(tags);
        CoverUrl = ValidateCover(coverUrl);
        PublisherName = Guard.Required(
            publisherName,
            200,
            "Publisher name");
        FileIds = files;
        Touch();
    }

    /// <summary>
    /// Records a successful publish
    /// </summary>
    /// <param name="packageId">Marketplace id</param>
    /// <param name="version">Published version</param>
    public void RecordPublished(
        Guid packageId,
        string version)
    {
        PackageId = packageId;
        LastVersion = version;
        Touch();
    }

    /// <summary>
    /// Fixes the marketplace id before the first publish, so a retry reuses it
    /// </summary>
    /// <param name="packageId">Marketplace id</param>
    public void ReservePackageId(Guid packageId)
    {
        PackageId ??= packageId;
    }

    private static string ValidateCover(string? coverUrl)
    {
        if (string.IsNullOrWhiteSpace(coverUrl)) return string.Empty;

        var isHttps = Uri.TryCreate(coverUrl.Trim(), UriKind.Absolute, out var uri)
            && uri.Scheme == "https";
        if (!isHttps)
            throw ExceptionFactory.InvalidState("Cover image must be an https address.");

        return Guard.Required(
            coverUrl,
            500,
            "Cover image");
    }
}
