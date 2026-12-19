namespace NovaCore.AI.Application.Features.Models.Queries.ResolveModel;

public sealed class ResolveModelHandler(
    IModelResolver resolver) : IQueryHandler<ResolveModelQuery, ResolvedModel>
{
    public async Task<ResolvedModel> Handle(
        ResolveModelQuery request,
        CancellationToken ct = default)
    {
        return await resolver.ResolveAsync(request.Model, ct);
    }
}
