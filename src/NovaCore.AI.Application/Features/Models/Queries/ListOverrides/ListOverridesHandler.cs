namespace NovaCore.AI.Application.Features.Models.Queries.ListOverrides;

public sealed class ListOverridesHandler(
    ITenantModelConfigStore store) : IQueryHandler<ListOverridesQuery, FunctionModelOverride[]>
{
    public async Task<FunctionModelOverride[]> Handle(
        ListOverridesQuery request,
        CancellationToken ct = default)
    {
        return await store.ListOverridesAsync(ct);
    }
}
