using NovaCore.AI.Application.Common.Context;
using NovaCore.AI.Application.Features.Context.Common;
using NovaCore.AI.Application.Features.Context.DTOs;

namespace NovaCore.AI.Application.Features.Context.Commands.DeleteFile;

public sealed class DeleteFileHandler(
    IContextStore store,
    ContextFileLookup files,
    ContextAuditor auditor) : ICommandHandler<DeleteFileCommand>
{
    public async Task Handle(
        DeleteFileCommand request,
        CancellationToken ct = default)
    {
        var file = await files.GetAsync(request.Id, ct);
        file.MarkDeleted();
        auditor.Record(
            "file.deleted",
            "file",
            request.Id);
        await store.SaveAsync(ct);
    }
}
