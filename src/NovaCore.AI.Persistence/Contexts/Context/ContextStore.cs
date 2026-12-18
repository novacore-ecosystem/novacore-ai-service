using NovaCore.AI.Application.Abstractions.Context;
using NovaCore.AI.Domain.Composition;
using NovaCore.AI.Domain.Context;
using NovaCore.AI.Domain.Context.Enums;

namespace NovaCore.AI.Persistence.Contexts.Context;

public sealed class ContextStore(AiDbContext context) : IContextStore
{
    #region Folders

    // Tree structure; paths make branch reads a prefix query

    public async Task<ContextFolder?> FindFolderAsync(
        Guid id,
        CancellationToken ct = default)
        => await context.ContextFolders.FirstOrDefaultAsync(x => x.Id == id, ct);

    public async Task<ContextFolder[]> ListFoldersAsync(
        Guid? parentId,
        CancellationToken ct = default)
        => await context.ContextFolders
            .Where(x => x.ParentId == parentId && x.Status == ResourceStatus.Active)
            .ToArrayAsync(ct);

    public async Task<ContextFolder[]> ListAllFoldersAsync(CancellationToken ct = default)
        => await context.ContextFolders
            .AsNoTracking()
            .Where(x => x.Status == ResourceStatus.Active)
            .ToArrayAsync(ct);

    public async Task<ContextFolder[]> ListDescendantsAsync(
        string path,
        CancellationToken ct = default)
    {
        var prefix = path + "/";

        return await context.ContextFolders
            .Where(x => x.Status == ResourceStatus.Active && x.Path.StartsWith(prefix))
            .ToArrayAsync(ct);
    }

    public async Task<bool> FolderNameTakenAsync(
        Guid? parentId,
        string name,
        Guid? exceptId,
        CancellationToken ct = default)
    {
        var lowered = name.ToLower();

        return await context.ContextFolders.AnyAsync(
            x => x.ParentId == parentId
                && x.Status != ResourceStatus.Deleted
                && x.Name.ToLower() == lowered
                && x.Id != exceptId,
            ct);
    }

    #endregion

    #region Files

    // File metadata, versions and search

    public async Task<ContextFile?> FindFileAsync(
        Guid id,
        CancellationToken ct = default)
        => await context.ContextFiles.FirstOrDefaultAsync(x => x.Id == id, ct);

    public async Task<ContextFile[]> FindFilesAsync(
        IReadOnlyCollection<Guid> ids,
        CancellationToken ct = default)
        => await context.ContextFiles
            .Where(x => ids.Contains(x.Id))
            .ToArrayAsync(ct);

    public async Task<ContextFile[]> ListFilesAsync(
        Guid? folderId,
        CancellationToken ct = default)
        => await context.ContextFiles
            .Where(x => x.FolderId == folderId && x.Status == ResourceStatus.Active)
            .ToArrayAsync(ct);

    public async Task<ContextFile[]> ListFilesInFoldersAsync(
        IReadOnlyCollection<Guid> folderIds,
        CancellationToken ct = default)
        => await context.ContextFiles
            .Where(x => x.FolderId != null
                && folderIds.Contains(x.FolderId.Value)
                && x.Status != ResourceStatus.Deleted)
            .ToArrayAsync(ct);

    public async Task<bool> FileNameTakenAsync(
        Guid? folderId,
        string name,
        Guid? exceptId,
        CancellationToken ct = default)
    {
        var lowered = name.ToLower();

        return await context.ContextFiles.AnyAsync(
            x => x.FolderId == folderId
                && x.Status != ResourceStatus.Deleted
                && x.Name.ToLower() == lowered
                && x.Id != exceptId,
            ct);
    }

    public async Task<ContextFileVersion?> FindVersionAsync(
        Guid fileId,
        int versionNo,
        CancellationToken ct = default)
        => await context.ContextFileVersions
            .FirstOrDefaultAsync(x => x.FileId == fileId && x.VersionNo == versionNo, ct);

    public async Task<ContextFileVersion?> FindVersionByKeyAsync(
        string idempotencyKey,
        CancellationToken ct = default)
        => await context.ContextFileVersions
            .FirstOrDefaultAsync(x => x.IdempotencyKey == idempotencyKey, ct);

    public async Task<ContextFileVersion[]> ListVersionsAsync(
        Guid fileId,
        CancellationToken ct = default)
        => await context.ContextFileVersions
            .AsNoTracking()
            .Where(x => x.FileId == fileId)
            .OrderByDescending(x => x.VersionNo)
            .ToArrayAsync(ct);

    public async Task<PaginatedResult<ContextFile>> SearchFilesAsync(
        ContextSearchCriteria criteria,
        CancellationToken ct = default)
    {
        var query = context.ContextFiles
            .AsNoTracking()
            .Where(x => x.Status == ResourceStatus.Active);

        query = await FilterByFolderAsync(
            query,
            criteria,
            ct);

        if (!string.IsNullOrWhiteSpace(criteria.Text))
        {
            var pattern = $"%{LikePattern.Escape(criteria.Text.Trim())}%";
            query = query.Where(x => EF.Functions.ILike(x.Name, pattern));
        }

        if (!string.IsNullOrWhiteSpace(criteria.Category))
        {
            var category = criteria.Category.Trim().ToLowerInvariant();
            query = query.Where(x => x.Category == category);
        }

        foreach (var tag in criteria.Tags.Select(x => x.Trim().ToLowerInvariant()))
            query = query.Where(x => x.Tags.Contains(tag));

        var total = await query.CountAsync(ct);
        var items = await query
            .OrderBy(x => x.Name)
            .Skip((criteria.Page - 1) * criteria.PageSize)
            .Take(criteria.PageSize)
            .ToListAsync(ct);

        return new PaginatedResult<ContextFile>
        {
            Items = items,
            PageNumber = criteria.Page,
            PageSize = criteria.PageSize,
            TotalCount = total,
        };
    }

    public async Task<SelectedFile[]> SelectFilesAsync(
        ContextSelector selector,
        CancellationToken ct = default)
    {
        var files = context.ContextFiles
            .AsNoTracking()
            .Where(x => x.Status == ResourceStatus.Active && x.CurrentVersion > 0);

        var folderPaths = await FolderPathsAsync(selector, ct);
        var folderIds = folderPaths.Keys.ToList();
        files = selector.Kind switch
        {
            SelectorKind.Folder => files.Where(x => x.FolderId != null && folderIds.Contains(x.FolderId.Value)),
            SelectorKind.File => files.Where(x => x.Id == selector.TargetId),
            SelectorKind.Category => files.Where(x => x.Category == selector.Key),
            _ => files.Where(x => x.Tags.Contains(selector.Key!)),
        };

        var found = await files.ToListAsync(ct);
        var ids = found.Select(x => x.Id).ToList();
        var keys = await context.ContextFileVersions
            .AsNoTracking()
            .Where(x => ids.Contains(x.FileId) && x.Status == VersionStatus.Committed)
            .Select(x => new { x.FileId, x.VersionNo, x.StorageKey })
            .ToListAsync(ct);
        var allFolders = await FolderPathLookupAsync(found, ct);

        return [.. found
            .Select(x => new SelectedFile(
                x,
                BuildPath(x, allFolders),
                keys.First(k => k.FileId == x.Id && k.VersionNo == x.CurrentVersion).StorageKey))
            .OrderBy(x => x.Path, StringComparer.Ordinal)];
    }

    #endregion

    #region Maintenance

    // Reads used by purge jobs

    public async Task<ContextFileVersion[]> ListExpiredUploadsAsync(
        DateTime now,
        int take,
        CancellationToken ct = default)
        => await context.ContextFileVersions
            .Where(x => x.Status == VersionStatus.Pending && x.ExpiresAt < now)
            .OrderBy(x => x.ExpiresAt)
            .Take(take)
            .ToArrayAsync(ct);

    public async Task<ContextFile[]> ListDeletedFilesAsync(
        DateTime before,
        int take,
        CancellationToken ct = default)
        => await context.ContextFiles
            .Where(x => x.Status == ResourceStatus.Deleted && x.DeletedAt < before)
            .OrderBy(x => x.DeletedAt)
            .Take(take)
            .ToArrayAsync(ct);

    public async Task<ContextFileVersion[]> ListVersionsOfFilesAsync(
        IReadOnlyCollection<Guid> fileIds,
        CancellationToken ct = default)
        => await context.ContextFileVersions
            .Where(x => fileIds.Contains(x.FileId))
            .ToArrayAsync(ct);

    #endregion

    #region Unit of work

    // Tracked changes are written together

    public void Reset()
        => context.ChangeTracker.Clear();

    public void Add(ContextFolder folder)
        => context.ContextFolders.Add(folder);

    public void Add(ContextFile file)
        => context.ContextFiles.Add(file);

    public void Add(ContextFileVersion version)
        => context.ContextFileVersions.Add(version);

    public void Add(ContextAuditEntry entry)
        => context.ContextAuditEntries.Add(entry);

    public void Remove(ContextFile file)
        => context.ContextFiles.Remove(file);

    public void Remove(ContextFileVersion version)
        => context.ContextFileVersions.Remove(version);

    public async Task SaveAsync(CancellationToken ct = default)
        => await context.SaveChangesAsync(ct);

    #endregion

    private async Task<IQueryable<ContextFile>> FilterByFolderAsync(
        IQueryable<ContextFile> query,
        ContextSearchCriteria criteria,
        CancellationToken ct)
    {
        if (criteria.FolderId is null) return query;

        var folderId = criteria.FolderId.Value;
        if (!criteria.IncludeSubfolders)
            return query.Where(x => x.FolderId == folderId);

        var root = await context.ContextFolders
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == folderId, ct);
        if (root is null) return query.Where(_ => false);

        var prefix = root.Path + "/";
        var ids = await context.ContextFolders
            .AsNoTracking()
            .Where(x => x.Status == ResourceStatus.Active && (x.Id == folderId || x.Path.StartsWith(prefix)))
            .Select(x => x.Id)
            .ToListAsync(ct);

        return query.Where(x => x.FolderId != null && ids.Contains(x.FolderId.Value));
    }

    private async Task<Dictionary<Guid, string>> FolderPathsAsync(
        ContextSelector selector,
        CancellationToken ct)
    {
        if (selector.Kind != SelectorKind.Folder || selector.TargetId is null) return [];

        var root = await context.ContextFolders
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == selector.TargetId && x.Status == ResourceStatus.Active, ct);
        if (root is null) return [];

        var prefix = root.Path + "/";
        var query = context.ContextFolders
            .AsNoTracking()
            .Where(x => x.Status == ResourceStatus.Active
                && (x.Id == root.Id || (selector.IncludeSubfolders && x.Path.StartsWith(prefix))));

        return await query.ToDictionaryAsync(x => x.Id, x => x.Path, ct);
    }

    private async Task<Dictionary<Guid, string>> FolderPathLookupAsync(
        List<ContextFile> files,
        CancellationToken ct)
    {
        var folderIds = files
            .Where(x => x.FolderId is not null)
            .Select(x => x.FolderId!.Value)
            .Distinct()
            .ToList();

        return await context.ContextFolders
            .AsNoTracking()
            .Where(x => folderIds.Contains(x.Id))
            .ToDictionaryAsync(x => x.Id, x => x.Path, ct);
    }

    private static string BuildPath(
        ContextFile file,
        Dictionary<Guid, string> folders)
    {
        var folder = file.FolderId is not null && folders.TryGetValue(file.FolderId.Value, out var path)
            ? path
            : string.Empty;

        return $"{folder}/{file.Name}".TrimStart('/');
    }
}
