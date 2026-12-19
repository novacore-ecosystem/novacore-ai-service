namespace NovaCore.AI.Application.Features.Context.Queries.ListFileVersions;

public sealed record ListFileVersionsQuery(
    Guid Id) : IQuery<ContextFileVersion[]>;
