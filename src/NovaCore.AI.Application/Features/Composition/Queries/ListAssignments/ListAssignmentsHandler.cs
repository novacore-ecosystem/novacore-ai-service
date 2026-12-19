using NovaCore.AI.Application.Abstractions.Composition;
using NovaCore.AI.Application.Common.Context;
using NovaCore.AI.Application.Features.Composition.Common;

namespace NovaCore.AI.Application.Features.Composition.Queries.ListAssignments;

public sealed class ListAssignmentsHandler(
    IContextConfigStore store) : IQueryHandler<ListAssignmentsQuery, ContextAssignment[]>
{
    public async Task<ContextAssignment[]> Handle(
        ListAssignmentsQuery request,
        CancellationToken ct = default)
    {
        return await store.ListAssignmentsAsync(ct);
    }
}
