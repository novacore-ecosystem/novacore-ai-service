namespace NovaCore.AI.Application.Features.Packages.Queries.GetPackageDraft;

public sealed record GetPackageDraftQuery(
    Guid Id) : IQuery<ContextPackageDraft>;
