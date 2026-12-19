namespace NovaCore.AI.Domain.Packages;

/// <summary>
/// Records that a package version was cloned into this tenant
/// </summary>
/// <remarks>
/// One record per package and version; it makes importing repeatable without creating copies twice
/// </remarks>
public sealed class ContextPackageImport : AggregateRoot<Guid>
{
    /// <summary>Marketplace package</summary>
    public Guid PackageId { get; private set; }
    /// <summary>Version text</summary>
    public string Version { get; private set; } = string.Empty;
    /// <summary>Package name when imported</summary>
    public string PackageName { get; private set; } = string.Empty;
    /// <summary>Folder that holds the copies</summary>
    public Guid FolderId { get; private set; }
    /// <summary>Number of files cloned</summary>
    public int FileCount { get; private set; }
    /// <summary>User who imported</summary>
    public Guid? ImportedBy { get; private set; }

    private ContextPackageImport()
    {
    }

    /// <summary>
    /// Creates the record
    /// </summary>
    /// <param name="packageId">Package</param>
    /// <param name="version">Version text</param>
    /// <param name="packageName">Package name</param>
    /// <param name="folderId">Destination folder</param>
    /// <param name="fileCount">Files cloned</param>
    /// <param name="importedBy">User</param>
    /// <returns>The record</returns>
    public static ContextPackageImport Create(
        Guid packageId,
        string version,
        string packageName,
        Guid folderId,
        int fileCount,
        Guid? importedBy)
        => new()
        {
            Id = Guid.CreateVersion7(),
            PackageId = packageId,
            Version = version,
            PackageName = Guard.Required(
                packageName,
                200,
                "Package name"),
            FolderId = folderId,
            FileCount = fileCount,
            ImportedBy = importedBy,
        };
}
