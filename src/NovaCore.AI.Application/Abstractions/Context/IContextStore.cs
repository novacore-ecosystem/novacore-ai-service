using NovaCore.AI.Domain.Composition;
using NovaCore.AI.Domain.Context;

namespace NovaCore.AI.Application.Abstractions.Context;

/// <summary>
/// Tenant context metadata; entities are tracked until <see cref="SaveAsync"/>
/// </summary>
public interface IContextStore
{
    Task<ContextFolder?> FindFolderAsync(
        Guid id,
        CancellationToken ct = default);

    /// <summary>
    /// Lists active child folders
    /// </summary>
    /// <param name="parentId">Parent, null for the top</param>
    Task<ContextFolder[]> ListFoldersAsync(
        Guid? parentId,
        CancellationToken ct = default);

    Task<ContextFolder[]> ListAllFoldersAsync(CancellationToken ct = default);

    /// <summary>
    /// Lists active folders below a path
    /// </summary>
    /// <param name="path">Path of the ancestor</param>
    Task<ContextFolder[]> ListDescendantsAsync(
        string path,
        CancellationToken ct = default);

    Task<bool> FolderNameTakenAsync(
        Guid? parentId,
        string name,
        Guid? exceptId,
        CancellationToken ct = default);

    Task<ContextFile?> FindFileAsync(
        Guid id,
        CancellationToken ct = default);

    Task<ContextFile[]> FindFilesAsync(
        IReadOnlyCollection<Guid> ids,
        CancellationToken ct = default);

    /// <summary>
    /// Lists active files of one folder
    /// </summary>
    /// <param name="folderId">Folder, null for the top</param>
    Task<ContextFile[]> ListFilesAsync(
        Guid? folderId,
        CancellationToken ct = default);

    Task<ContextFile[]> ListFilesInFoldersAsync(
        IReadOnlyCollection<Guid> folderIds,
        CancellationToken ct = default);

    Task<bool> FileNameTakenAsync(
        Guid? folderId,
        string name,
        Guid? exceptId,
        CancellationToken ct = default);

    Task<ContextFileVersion?> FindVersionAsync(
        Guid fileId,
        int versionNo,
        CancellationToken ct = default);

    Task<ContextFileVersion?> FindVersionByKeyAsync(
        string idempotencyKey,
        CancellationToken ct = default);

    Task<ContextFileVersion[]> ListVersionsAsync(
        Guid fileId,
        CancellationToken ct = default);

    Task<PaginatedResult<ContextFile>> SearchFilesAsync(
        ContextSearchCriteria criteria,
        CancellationToken ct = default);

    /// <summary>
    /// Lists pending uploads whose time ran out
    /// </summary>
    Task<ContextFileVersion[]> ListExpiredUploadsAsync(
        DateTime now,
        int take,
        CancellationToken ct = default);

    /// <summary>
    /// Lists deleted files older than a time
    /// </summary>
    Task<ContextFile[]> ListDeletedFilesAsync(
        DateTime before,
        int take,
        CancellationToken ct = default);

    Task<ContextFileVersion[]> ListVersionsOfFilesAsync(
        IReadOnlyCollection<Guid> fileIds,
        CancellationToken ct = default);

    /// <summary>
    /// Forgets every tracked change, after a failed operation
    /// </summary>
    void Reset();

    /// <summary>
    /// Lists the active files a rule picks, in a stable order
    /// </summary>
    /// <param name="selector">Rule</param>
    Task<SelectedFile[]> SelectFilesAsync(
        ContextSelector selector,
        CancellationToken ct = default);

    void Add(ContextFolder folder);
    void Add(ContextFile file);
    void Add(ContextFileVersion version);
    void Add(ContextAuditEntry entry);
    void Remove(ContextFile file);
    void Remove(ContextFileVersion version);

    Task SaveAsync(CancellationToken ct = default);
}

public sealed record SelectedFile(
    ContextFile File,
    string Path,
    string StorageKey);

public sealed record ContextSearchCriteria(
    string? Text,
    Guid? FolderId,
    bool IncludeSubfolders,
    string? Category,
    IReadOnlyCollection<string> Tags,
    int Page,
    int PageSize);
