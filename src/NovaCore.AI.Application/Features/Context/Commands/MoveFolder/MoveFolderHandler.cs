using NovaCore.AI.Application.Common.Context;
using NovaCore.AI.Application.Features.Context.Common;

namespace NovaCore.AI.Application.Features.Context.Commands.MoveFolder;

public sealed class MoveFolderHandler(
    IContextStore store,
    ContextFolderLookup folders,
    ContextAuditor auditor) : ICommandHandler<MoveFolderCommand, ContextFolder>
{
    public async Task<ContextFolder> Handle(
        MoveFolderCommand request,
        CancellationToken ct = default)
    {
        var folder = await folders.GetAsync(request.Id, ct);
        var parent = await folders.FindParentAsync(request.NewParentId, ct);
        await folders.EnsureNameFreeAsync(
            request.NewParentId,
            folder.Name,
            request.Id,
            ct);

        var oldPath = folder.Path;
        folder.MoveTo(parent);
        await folders.RebaseDescendantsAsync(
            oldPath,
            folder.Path,
            ct);
        auditor.Record(
            "folder.moved",
            "folder",
            request.Id,
            $"{oldPath} -> {folder.Path}");
        await store.SaveAsync(ct);

        return folder;
    }
}
