namespace NovaCore.AI.Domain.Marketplace;

public enum PackageStatus
{
    /// <summary>Listed and discoverable</summary>
    Active = 1,
    /// <summary>Hidden from discovery; imports already made are untouched</summary>
    Withdrawn = 2,
}

public enum PackageVersionStatus
{
    /// <summary>Reserved; assets are being copied</summary>
    Publishing = 1,
    /// <summary>Complete and immutable</summary>
    Published = 2,
}

/// <summary>
/// A package in the shared catalog
/// </summary>
public sealed class MarketplacePackage : Document<Guid>
{
    /// <summary>Tenant that owns the package</summary>
    public string PublisherTenantId { get; set; } = string.Empty;
    /// <summary>Name the publisher shows</summary>
    public string PublisherName { get; set; } = string.Empty;
    /// <summary>Package name</summary>
    public string Name { get; set; } = string.Empty;
    /// <summary>What the package gives</summary>
    public string Description { get; set; } = string.Empty;
    /// <summary>Category key</summary>
    public string Category { get; set; } = string.Empty;
    /// <summary>Lower case tags</summary>
    public List<string> Tags { get; set; } = [];
    /// <summary>Cover image address</summary>
    public string CoverUrl { get; set; } = string.Empty;
    /// <summary>Visibility</summary>
    public PackageStatus Status { get; set; }
    /// <summary>Highest published version</summary>
    public string LatestVersion { get; set; } = string.Empty;
}

/// <summary>
/// One file of a package version; points to a copy owned by the marketplace
/// </summary>
public sealed class ManifestFile
{
    /// <summary>Path inside the package, relative, no leading slash</summary>
    public string Path { get; set; } = string.Empty;
    /// <summary>File name</summary>
    public string Name { get; set; } = string.Empty;
    /// <summary>Media type</summary>
    public string ContentType { get; set; } = string.Empty;
    /// <summary>Size in bytes</summary>
    public long Size { get; set; }
    /// <summary>Content hash, hex</summary>
    public string Sha256 { get; set; } = string.Empty;
    /// <summary>Category key</summary>
    public string Category { get; set; } = string.Empty;
    /// <summary>Tags</summary>
    public List<string> Tags { get; set; } = [];
    /// <summary>Marketplace object key; internal, never sent to clients</summary>
    public string AssetKey { get; set; } = string.Empty;
}

/// <summary>
/// An immutable snapshot of a package
/// </summary>
/// <remarks>
/// After publishing only the status flips from Publishing to Published; the manifest never changes.
/// </remarks>
public sealed class PackageVersionDocument : Document<string>
{
    /// <summary>Package</summary>
    public Guid PackageId { get; set; }
    /// <summary>Version number text</summary>
    public string Version { get; set; } = string.Empty;
    /// <summary>Release notes</summary>
    public string Notes { get; set; } = string.Empty;
    /// <summary>Files of the snapshot</summary>
    public List<ManifestFile> Files { get; set; } = [];
    /// <summary>Sum of file sizes</summary>
    public long TotalSize { get; set; }
    /// <summary>Hash of the manifest, to recognise a repeated publish</summary>
    public string ManifestHash { get; set; } = string.Empty;
    /// <summary>State of the publish</summary>
    public PackageVersionStatus Status { get; set; }

    /// <summary>
    /// Builds the document id of a version
    /// </summary>
    /// <param name="packageId">Package</param>
    /// <param name="version">Version text</param>
    /// <returns>The id</returns>
    public static string BuildId(
        Guid packageId,
        string version)
        => $"{packageId:N}:{version}";
}
