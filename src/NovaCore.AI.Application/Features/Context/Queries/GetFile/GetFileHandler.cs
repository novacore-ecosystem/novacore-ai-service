using NovaCore.AI.Application.Common.Context;
using NovaCore.AI.Application.Features.Context.Common;
using NovaCore.AI.Application.Features.Context.DTOs;

namespace NovaCore.AI.Application.Features.Context.Queries.GetFile;

public sealed class GetFileHandler(
    ContextFileLookup files) : IQueryHandler<GetFileQuery, ContextFile>
{
    public async Task<ContextFile> Handle(
        GetFileQuery request,
        CancellationToken ct = default)
    {
        return await files.GetAsync(request.Id, ct);
    }
}
