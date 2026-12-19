using NovaCore.AI.Application.Abstractions.Composition;
using NovaCore.AI.Application.Common.Context;
using NovaCore.AI.Application.Features.Composition.Common;

namespace NovaCore.AI.Application.Features.Composition.Queries.GetConfiguration;

public sealed class GetConfigurationHandler(
    ContextConfigurationLookup lookup) : IQueryHandler<GetConfigurationQuery, ContextConfiguration>
{
    public async Task<ContextConfiguration> Handle(
        GetConfigurationQuery request,
        CancellationToken ct = default)
    {
        return await lookup.GetAsync(request.Id, ct);
    }
}
