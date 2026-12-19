using NovaCore.AI.Application.Common.Context;
using NovaCore.AI.Application.Features.Context.Common;

namespace NovaCore.AI.Application.Features.Context.Commands.CreateFolder;

public sealed class CreateFolderHandler(
    IContextStore store,
    ContextFolderLookup folders,
    ContextAuditor auditor) : ICommandHandler<CreateFolderCommand, ContextFolder>
{
    public async Task<ContextFolder> Handle(
        CreateFolderCommand request,
        CancellationToken ct = default)
    {
        var parent = await folders.FindParentAsync(request.ParentId, ct);
        var cleanName = ContextNames.Validate(request.Name, "Name");
        await folders.EnsureNameFreeAsync(
            request.ParentId,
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
}
