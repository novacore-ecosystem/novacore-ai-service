using NovaCore.AI.Application.Abstractions.Packages;
using NovaCore.AI.Application.Common.Context;
using NovaCore.AI.Application.Features.Packages.Common;
using NovaCore.AI.Application.Features.Packages.DTOs;
using NovaCore.AI.Domain.Packages;

namespace NovaCore.AI.Application.Features.Packages.Queries.ListImports;

public sealed class ListImportsHandler(
    IPackageImportStore imports) : IQueryHandler<ListImportsQuery, ContextPackageImport[]>
{
    public async Task<ContextPackageImport[]> Handle(
        ListImportsQuery request,
        CancellationToken ct = default)
    {
        return await imports.ListAsync(ct);
    }
}
