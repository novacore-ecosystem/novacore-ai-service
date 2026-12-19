using NovaCore.AI.Application.Features.Context.Common;
using NovaCore.AI.Application.Features.Context.Commands.MoveFile;
using NovaCore.AI.Application.Features.Context.Commands.MoveFolder;
using NovaCore.AI.Application.Features.Context.DTOs;

namespace NovaCore.AI.Application.Features.Context.Commands.BulkMove;

public sealed class BulkMoveHandler(
    ISender sender,
    IContextStore store) : ICommandHandler<BulkMoveCommand, BulkItemResult[]>
{
    public async Task<BulkItemResult[]> Handle(
        BulkMoveCommand request,
        CancellationToken ct = default)
    {
        return await BulkRunner.RunAsync(
            request.Items,
            store,
            (item, token) => item.IsFolder
                ? sender.Send(new MoveFolderCommand(item.Id, request.TargetFolderId), token)
                : sender.Send(new MoveFileCommand(item.Id, request.TargetFolderId), token),
            ct);
    }
}
