namespace NovaCore.AI.Application.Features.Models.Queries.ListModels;

public sealed class ListModelsHandler(
    IModelCatalogStore catalogStore) : IQueryHandler<ListModelsQuery, ModelDefinition[]>
{
    public async Task<ModelDefinition[]> Handle(
        ListModelsQuery request,
        CancellationToken ct = default)
    {
        return await catalogStore.ListAsync(request.EnabledOnly, ct);
    }
}
