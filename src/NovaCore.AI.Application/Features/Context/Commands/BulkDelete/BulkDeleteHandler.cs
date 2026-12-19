using NovaCore.AI.Application.Features.Context.Common;
using NovaCore.AI.Application.Features.Context.Commands.DeleteFile;
using NovaCore.AI.Application.Features.Context.Commands.DeleteFolder;
using NovaCore.AI.Application.Features.Context.DTOs;

namespace NovaCore.AI.Application.Features.Context.Commands.BulkDelete;

public sealed class BulkDeleteHandler(
    ISender sender,
    IContextStore store) : ICommandHandler<BulkDeleteCommand, BulkItemResult[]>
{
    public async Task<BulkItemResult[]> Handle(
        BulkDeleteCommand request,
        CancellationToken ct = default)
    {
        return await BulkRunner.RunAsync(
            request.Items,
            store,
            (item, token) => item.IsFolder
                ? sender.Send(new DeleteFolderCommand(item.Id), token)
                : sender.Send(new DeleteFileCommand(item.Id), token),
            ct);
    }
}
