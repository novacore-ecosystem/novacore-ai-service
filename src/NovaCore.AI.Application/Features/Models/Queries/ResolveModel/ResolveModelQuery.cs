namespace NovaCore.AI.Application.Features.Models.Queries.ResolveModel;

public sealed record ResolveModelQuery(
    ModelRequest Model) : IQuery<ResolvedModel>;
