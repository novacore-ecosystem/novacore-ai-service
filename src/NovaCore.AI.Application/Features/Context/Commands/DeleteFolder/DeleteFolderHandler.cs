using NovaCore.AI.Application.Common.Context;
using NovaCore.AI.Application.Features.Context.Common;

namespace NovaCore.AI.Application.Features.Context.Commands.DeleteFolder;

public sealed class DeleteFolderHandler(
    IContextStore store,
    ContextFolderLookup folders,
    ContextAuditor auditor) : ICommandHandler<DeleteFolderCommand>
{
    public async Task Handle(
        DeleteFolderCommand request,
        CancellationToken ct = default)
    {
        var folder = await folders.GetAsync(request.Id, ct);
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
            request.Id,
            $"{folder.Path}: {branch.Length} folders, {files.Length} files");
        await store.SaveAsync(ct);
    }
}
