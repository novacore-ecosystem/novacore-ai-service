using NovaCore.AI.Application.Common.Context;
using NovaCore.AI.Application.Features.Context.Common;

namespace NovaCore.AI.Application.Features.Context.Commands.RenameFolder;

public sealed class RenameFolderHandler(
    IContextStore store,
    ContextFolderLookup folders,
    ContextAuditor auditor) : ICommandHandler<RenameFolderCommand, ContextFolder>
{
    public async Task<ContextFolder> Handle(
        RenameFolderCommand request,
        CancellationToken ct = default)
    {
        var folder = await folders.GetAsync(request.Id, ct);
        var parent = await folders.FindParentAsync(folder.ParentId, ct);
        var cleanName = ContextNames.Validate(request.Name, "Name");
        await folders.EnsureNameFreeAsync(
            folder.ParentId,
            cleanName,
            request.Id,
            ct);

        var oldPath = folder.Path;
        folder.Rename(cleanName, parent);
        await folders.RebaseDescendantsAsync(
            oldPath,
            folder.Path,
            ct);
        auditor.Record(
            "folder.renamed",
            "folder",
            request.Id,
            $"{oldPath} -> {folder.Path}");
        await store.SaveAsync(ct);

        return folder;
    }
}
