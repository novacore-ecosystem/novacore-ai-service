using NovaCore.AI.Application.Context.Dtos;
using NovaCore.AI.Domain.Context;

namespace NovaCore.AI.Application.Context;

public sealed class ContextFolderService(
    IContextStore store,
    ContextAuditor auditor)
{
    public async Task<ContextFolder> CreateAsync(
        Guid? parentId,
        string name,
        CancellationToken ct = default)
    {
        var parent = await FindParentAsync(parentId, ct);
        var cleanName = ContextNames.Validate(name, "Name");
        await EnsureNameFreeAsync(
            parentId,
            cleanName,
            null,
            ct);

        var folder = ContextFolder.Create(parent, cleanName);
        store.Add(folder);
        auditor.Record(
            "folder.created",
            "folder",
            folder.Id,
            folder.Path);
        await store.SaveAsync(ct);

        return folder;
    }

    public async Task<ContextFolder> RenameAsync(
        Guid id,
        string name,
        CancellationToken ct = default)
    {
        var folder = await GetAsync(id, ct);
        var parent = await FindParentAsync(folder.ParentId, ct);
        var cleanName = ContextNames.Validate(name, "Name");
        await EnsureNameFreeAsync(
            folder.ParentId,
            cleanName,
            id,
            ct);

        var oldPath = folder.Path;
        folder.Rename(cleanName, parent);
        await RebaseDescendantsAsync(
            oldPath,
            folder.Path,
            ct);
        auditor.Record(
            "folder.renamed",
            "folder",
            id,
            $"{oldPath} -> {folder.Path}");
        await store.SaveAsync(ct);

        return folder;
    }

    public async Task<ContextFolder> MoveAsync(
        Guid id,
        Guid? newParentId,
        CancellationToken ct = default)
    {
        var folder = await GetAsync(id, ct);
        var parent = await FindParentAsync(newParentId, ct);
        await EnsureNameFreeAsync(
            newParentId,
            folder.Name,
            id,
            ct);

        var oldPath = folder.Path;
        folder.MoveTo(parent);
        await RebaseDescendantsAsync(
            oldPath,
            folder.Path,
            ct);
        auditor.Record(
            "folder.moved",
            "folder",
            id,
            $"{oldPath} -> {folder.Path}");
        await store.SaveAsync(ct);

        return folder;
    }

    public async Task DeleteAsync(
        Guid id,
        CancellationToken ct = default)
    {
        var folder = await GetAsync(id, ct);
        var descendants = await store.ListDescendantsAsync(folder.Path, ct);
        ContextFolder[] branch = [folder, .. descendants];
        var folderIds = branch.Select(x => x.Id).ToArray();
        var files = await store.ListFilesInFoldersAsync(folderIds, ct);

        foreach (var item in branch)
            item.MarkDeleted();

        foreach (var file in files)
            file.MarkDeleted();

        auditor.Record(
            "folder.deleted",
            "folder",
            id,
            $"{folder.Path}: {branch.Length} folders, {files.Length} files");
        await store.SaveAsync(ct);
    }

    public async Task<List<FolderNodeDto>> GetTreeAsync(CancellationToken ct = default)
    {
        var folders = await store.ListAllFoldersAsync(ct);
        var childrenByParent = folders.ToLookup(x => x.ParentId);

        return BuildNodes(null, childrenByParent);
    }

    public async Task<BrowseDto> BrowseAsync(
        Guid? folderId,
        CancellationToken ct = default)
    {
        ContextFolder? folder = null;
        if (folderId is not null)
            folder = await GetAsync(folderId.Value, ct);

        var folders = await store.ListFoldersAsync(folderId, ct);
        var files = await store.ListFilesAsync(folderId, ct);
        var breadcrumb = await BuildBreadcrumbAsync(folder, ct);

        return new BrowseDto(
            folder is null ? null : FolderDto.From(folder),
            breadcrumb,
            [.. folders.OrderBy(x => x.Name).Select(FolderDto.From)],
            [.. files.OrderBy(x => x.Name).Select(FileDto.From)]);
    }

    public async Task<ContextFolder> GetAsync(
        Guid id,
        CancellationToken ct = default)
    {
        var folder = await store.FindFolderAsync(id, ct);
        var isMissing = folder is null || folder.Status != Domain.Context.Enums.ResourceStatus.Active;
        if (isMissing)
            throw new NotFoundException(nameof(ContextFolder), id);

        return folder!;
    }

    private async Task<ContextFolder?> FindParentAsync(
        Guid? parentId,
        CancellationToken ct)
    {
        if (parentId is null) return null;

        return await GetAsync(parentId.Value, ct);
    }

    private async Task EnsureNameFreeAsync(
        Guid? parentId,
        string name,
        Guid? exceptId,
        CancellationToken ct)
    {
        var taken = await store.FolderNameTakenAsync(
            parentId,
            name,
            exceptId,
            ct);
        if (taken)
            throw new ConflictException($"A folder named '{name}' already exists here.");
    }

    private async Task RebaseDescendantsAsync(
        string oldPath,
        string newPath,
        CancellationToken ct)
    {
        if (oldPath == newPath) return;

        var descendants = await store.ListDescendantsAsync(oldPath, ct);
        foreach (var item in descendants)
            item.Rebase(oldPath, newPath);
    }

    private async Task<List<FolderDto>> BuildBreadcrumbAsync(
        ContextFolder? folder,
        CancellationToken ct)
    {
        var trail = new List<FolderDto>();
        var current = folder;
        while (current is not null)
        {
            trail.Insert(0, FolderDto.From(current));
            current = current.ParentId is null
                ? null
                : await store.FindFolderAsync(current.ParentId.Value, ct);
        }

        return trail;
    }

    private static List<FolderNodeDto> BuildNodes(
        Guid? parentId,
        ILookup<Guid?, ContextFolder> childrenByParent)
        => [.. childrenByParent[parentId]
            .OrderBy(x => x.Name)
            .Select(x => new FolderNodeDto(
                x.Id,
                x.Name,
                BuildNodes(x.Id, childrenByParent)))];
}
