using NovaCore.AI.Application.Common.Context;
using NovaCore.AI.Application.Features.Context.Common;
using NovaCore.AI.Application.Features.Context.DTOs;

namespace NovaCore.AI.Application.Features.Context.Commands.ClassifyFile;

public sealed class ClassifyFileHandler(
    IContextStore store,
    ContextFileLookup files,
    ContextAuditor auditor) : ICommandHandler<ClassifyFileCommand, ContextFile>
{
    public async Task<ContextFile> Handle(
        ClassifyFileCommand request,
        CancellationToken ct = default)
    {
        var file = await files.GetAsync(request.Id, ct);
        file.Classify(request.Category, request.Tags);
        auditor.Record(
            "file.classified",
            "file",
            request.Id);
        await store.SaveAsync(ct);

        return file;
    }
}
