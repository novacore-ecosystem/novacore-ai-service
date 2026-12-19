using NovaCore.AI.Application.Abstractions.Composition;
using NovaCore.AI.Application.Common.Context;
using NovaCore.AI.Application.Features.Composition.Common;

namespace NovaCore.AI.Application.Features.Composition.Queries.ListConfigurations;

public sealed class ListConfigurationsHandler(
    IContextConfigStore store) : IQueryHandler<ListConfigurationsQuery, ContextConfiguration[]>
{
    public async Task<ContextConfiguration[]> Handle(
        ListConfigurationsQuery request,
        CancellationToken ct = default)
    {
        return await store.ListConfigurationsAsync(ct);
    }
}
