using NovaCore.AI.Domain.Context.Enums;

namespace NovaCore.AI.Application.Features.Context.Common;

public sealed class ContextFolderLookup(IContextStore store)
{
    public async Task<ContextFolder> GetAsync(
        Guid id,
        CancellationToken ct = default)
    {
        var folder = await store.FindFolderAsync(id, ct);
        var isMissing = folder is null || folder.Status != ResourceStatus.Active;
        if (isMissing)
            throw new NotFoundException(nameof(ContextFolder), id);

        return folder!;
    }

    public async Task<ContextFolder?> FindParentAsync(
        Guid? parentId,
        CancellationToken ct = default)
    {
        if (parentId is null) return null;

        return await GetAsync(parentId.Value, ct);
    }

    public async Task EnsureNameFreeAsync(
        Guid? parentId,
        string name,
        Guid? exceptId,
        CancellationToken ct = default)
    {
        var taken = await store.FolderNameTakenAsync(
            parentId,
            name,
            exceptId,
            ct);
        if (taken)
            throw new ConflictException($"A folder named '{name}' already exists here.");
    }

    public async Task RebaseDescendantsAsync(
        string oldPath,
        string newPath,
        CancellationToken ct = default)
    {
        if (oldPath == newPath) return;

        var descendants = await store.ListDescendantsAsync(oldPath, ct);
        foreach (var item in descendants)
            item.Rebase(oldPath, newPath);
    }
}
