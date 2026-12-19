using NovaCore.AI.Application.Common.Context;
using NovaCore.AI.Application.Features.Context.Common;
using NovaCore.AI.Application.Features.Context.DTOs;

namespace NovaCore.AI.Application.Features.Context.Commands.RenameFile;

public sealed class RenameFileHandler(
    IContextStore store,
    ContextFileLookup files,
    ContextAuditor auditor) : ICommandHandler<RenameFileCommand, ContextFile>
{
    public async Task<ContextFile> Handle(
        RenameFileCommand request,
        CancellationToken ct = default)
    {
        var file = await files.GetAsync(request.Id, ct);
        var cleanName = ContextNames.Validate(request.Name, "Name");
        await files.EnsureNameFreeAsync(
            file.FolderId,
            cleanName,
            request.Id,
            ct);

        file.Rename(cleanName);
        auditor.Record(
            "file.renamed",
            "file",
            request.Id,
            cleanName);
        await store.SaveAsync(ct);

        return file;
    }
}
