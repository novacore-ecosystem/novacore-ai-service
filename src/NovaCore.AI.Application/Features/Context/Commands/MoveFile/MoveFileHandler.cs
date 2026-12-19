using NovaCore.AI.Application.Common.Context;
using NovaCore.AI.Application.Features.Context.Common;
using NovaCore.AI.Application.Features.Context.DTOs;

namespace NovaCore.AI.Application.Features.Context.Commands.MoveFile;

public sealed class MoveFileHandler(
    IContextStore store,
    ContextFileLookup files,
    ContextAuditor auditor) : ICommandHandler<MoveFileCommand, ContextFile>
{
    public async Task<ContextFile> Handle(
        MoveFileCommand request,
        CancellationToken ct = default)
    {
        var file = await files.GetAsync(request.Id, ct);
        await files.EnsureFolderAsync(request.FolderId, ct);
        await files.EnsureNameFreeAsync(
            request.FolderId,
            file.Name,
            request.Id,
            ct);

        file.MoveTo(request.FolderId);
        auditor.Record(
            "file.moved",
            "file",
            request.Id,
            request.FolderId?.ToString("N"));
        await store.SaveAsync(ct);

        return file;
    }
}
