using NovaCore.AI.Domain.Context.Enums;

namespace NovaCore.AI.Application.Features.Context.Common;

public sealed class ContextFileLookup(IContextStore store)
{
    public async Task<ContextFile> GetAsync(
        Guid id,
        CancellationToken ct = default,
        bool allowPending = false)
    {
        var file = await store.FindFileAsync(id, ct);
        var isVisible = file is not null
            && (file.Status == ResourceStatus.Active || (allowPending && file.Status == ResourceStatus.Pending));
        if (!isVisible)
            throw new NotFoundException(nameof(ContextFile), id);

        return file!;
    }

    public async Task EnsureFolderAsync(
        Guid? folderId,
        CancellationToken ct = default)
    {
        if (folderId is null) return;

        var folder = await store.FindFolderAsync(folderId.Value, ct);
        var isMissing = folder is null || folder.Status != ResourceStatus.Active;
        if (isMissing)
            throw new NotFoundException(nameof(ContextFolder), folderId);
    }

    public async Task EnsureNameFreeAsync(
        Guid? folderId,
        string name,
        Guid? exceptId,
        CancellationToken ct = default)
    {
        var taken = await store.FileNameTakenAsync(
            folderId,
            name,
            exceptId,
            ct);
        if (taken)
            throw new ConflictException($"A file named '{name}' already exists here.");
    }
}
