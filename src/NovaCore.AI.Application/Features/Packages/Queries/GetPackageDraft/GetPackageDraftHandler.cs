using NovaCore.AI.Application.Abstractions.Packages;
using NovaCore.AI.Application.Common.Context;
using NovaCore.AI.Application.Features.Packages.Common;
using NovaCore.AI.Application.Features.Packages.DTOs;
using NovaCore.AI.Domain.Packages;

namespace NovaCore.AI.Application.Features.Packages.Queries.GetPackageDraft;

public sealed class GetPackageDraftHandler(
    PackageDraftLookup lookup) : IQueryHandler<GetPackageDraftQuery, ContextPackageDraft>
{
    public async Task<ContextPackageDraft> Handle(
        GetPackageDraftQuery request,
        CancellationToken ct = default)
    {
        return await lookup.GetAsync(request.Id, ct);
    }
}
