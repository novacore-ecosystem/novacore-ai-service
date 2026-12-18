using NovaCore.AI.Domain.Context.Enums;

namespace NovaCore.AI.Domain.Context;

/// <summary>
/// One upload of a file; committed versions never change
/// </summary>
public sealed class ContextFileVersion : AggregateRoot<Guid>
{
    /// <summary>File it belongs to</summary>
    public Guid FileId { get; private set; }
    /// <summary>Number inside the file</summary>
    public int VersionNo { get; private set; }
    /// <summary>Object key in storage, built by the server only</summary>
    public string StorageKey { get; private set; } = string.Empty;
    /// <summary>Media type the upload was signed for</summary>
    public string ContentType { get; private set; } = string.Empty;
    /// <summary>Size the client announced</summary>
    public long DeclaredSize { get; private set; }
    /// <summary>Size found in storage when confirmed</summary>
    public long SizeBytes { get; private set; }
    /// <summary>Upload state</summary>
    public VersionStatus Status { get; private set; }
    /// <summary>Client key that makes a repeated request return the same upload</summary>
    public string? IdempotencyKey { get; private set; }
    /// <summary>When an unconfirmed upload is given up</summary>
    public DateTime ExpiresAt { get; private set; }
    /// <summary>When it was confirmed</summary>
    public DateTime? CommittedAt { get; private set; }
    /// <summary>User who started the upload</summary>
    public Guid? CreatedBy { get; private set; }

    private ContextFileVersion()
    {
    }

    /// <summary>
    /// Creates a pending upload
    /// </summary>
    /// <param name="fileId">File</param>
    /// <param name="versionNo">Version number</param>
    /// <param name="storageKey">Storage key</param>
    /// <param name="contentType">Media type</param>
    /// <param name="declaredSize">Announced size</param>
    /// <param name="idempotencyKey">Client key</param>
    /// <param name="expiresAt">Give up time</param>
    /// <param name="createdBy">User</param>
    /// <returns>The version</returns>
    public static ContextFileVersion CreatePending(
        Guid fileId,
        int versionNo,
        string storageKey,
        string contentType,
        long declaredSize,
        string? idempotencyKey,
        DateTime expiresAt,
        Guid? createdBy)
        => new()
        {
            Id = Guid.CreateVersion7(),
            FileId = fileId,
            VersionNo = versionNo,
            StorageKey = storageKey,
            ContentType = contentType,
            DeclaredSize = declaredSize,
            Status = VersionStatus.Pending,
            IdempotencyKey = string.IsNullOrWhiteSpace(idempotencyKey) ? null : idempotencyKey.Trim(),
            ExpiresAt = expiresAt,
            CreatedBy = createdBy,
        };

    /// <summary>
    /// Creates an already committed version, for content written by the server
    /// </summary>
    /// <param name="fileId">File</param>
    /// <param name="versionNo">Version number</param>
    /// <param name="storageKey">Storage key</param>
    /// <param name="contentType">Media type</param>
    /// <param name="sizeBytes">Size</param>
    /// <param name="createdBy">User</param>
    /// <returns>The version</returns>
    public static ContextFileVersion CreateCommitted(
        Guid fileId,
        int versionNo,
        string storageKey,
        string contentType,
        long sizeBytes,
        Guid? createdBy)
    {
        var version = CreatePending(
            fileId,
            versionNo,
            storageKey,
            contentType,
            sizeBytes,
            null,
            DateTime.UtcNow,
            createdBy);
        version.Commit(sizeBytes);

        return version;
    }

    /// <summary>
    /// Confirms the content; repeating it keeps the first result
    /// </summary>
    /// <param name="sizeBytes">Size found in storage</param>
    public void Commit(long sizeBytes)
    {
        if (Status == VersionStatus.Committed) return;

        if (Status == VersionStatus.Failed)
            throw ExceptionFactory.InvalidState("The upload was given up; request a new one.");

        SizeBytes = sizeBytes;
        Status = VersionStatus.Committed;
        CommittedAt = DateTime.UtcNow;
        Touch();
    }

    /// <summary>
    /// Gives the upload up
    /// </summary>
    public void Fail()
    {
        if (Status == VersionStatus.Committed) return;

        Status = VersionStatus.Failed;
        Touch();
    }
}
