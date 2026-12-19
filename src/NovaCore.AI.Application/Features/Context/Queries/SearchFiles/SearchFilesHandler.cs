namespace NovaCore.AI.Application.Features.Context.Queries.SearchFiles;

public sealed class SearchFilesHandler(
    IContextStore store) : IQueryHandler<SearchFilesQuery, PaginatedResult<ContextFile>>
{
    public async Task<PaginatedResult<ContextFile>> Handle(
        SearchFilesQuery request,
        CancellationToken ct = default)
    {
        var criteria = request.Criteria with
        {
            Page = Math.Max(1, request.Criteria.Page),
            PageSize = Math.Clamp(request.Criteria.PageSize, 1, 100),
        };

        return await store.SearchFilesAsync(criteria, ct);
    }
}
