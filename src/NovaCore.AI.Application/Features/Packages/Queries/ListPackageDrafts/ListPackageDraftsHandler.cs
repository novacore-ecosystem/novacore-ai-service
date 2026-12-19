using NovaCore.AI.Application.Abstractions.Packages;
using NovaCore.AI.Application.Common.Context;
using NovaCore.AI.Application.Features.Packages.Common;
using NovaCore.AI.Application.Features.Packages.DTOs;
using NovaCore.AI.Domain.Packages;

namespace NovaCore.AI.Application.Features.Packages.Queries.ListPackageDrafts;

public sealed class ListPackageDraftsHandler(
    IPackageDraftStore drafts) : IQueryHandler<ListPackageDraftsQuery, ContextPackageDraft[]>
{
    public async Task<ContextPackageDraft[]> Handle(
        ListPackageDraftsQuery request,
        CancellationToken ct = default)
    {
        return await drafts.ListAsync(ct);
    }
}
