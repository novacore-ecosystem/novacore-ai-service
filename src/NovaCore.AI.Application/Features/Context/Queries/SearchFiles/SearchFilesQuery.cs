namespace NovaCore.AI.Application.Features.Context.Queries.SearchFiles;

public sealed record SearchFilesQuery(
    ContextSearchCriteria Criteria) : IQuery<PaginatedResult<ContextFile>>;
