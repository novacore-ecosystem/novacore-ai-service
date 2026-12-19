using NovaCore.AI.Application.Common.Context;
using NovaCore.AI.Application.Features.Context.Common;
using NovaCore.AI.Application.Features.Context.DTOs;

using NovaCore.AI.Domain.Context.Enums;

namespace NovaCore.AI.Application.Features.Context.Queries.ListFileVersions;

public sealed class ListFileVersionsHandler(
    IContextStore store,
    ContextFileLookup files) : IQueryHandler<ListFileVersionsQuery, ContextFileVersion[]>
{
    public async Task<ContextFileVersion[]> Handle(
        ListFileVersionsQuery request,
        CancellationToken ct = default)
    {
        await files.GetAsync(request.Id, ct);
        var versions = await store.ListVersionsAsync(request.Id, ct);

        return [.. versions.Where(x => x.Status == VersionStatus.Committed)];
    }
}
