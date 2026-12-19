using NovaCore.AI.Application.Abstractions.Context;
using NovaCore.AI.Application.Common.Context;
using NovaCore.AI.Application.Features.Context.DTOs;
using NovaCore.AI.Application.Features.Context.Queries.SearchFiles;

namespace NovaCore.AI.API.Endpoints.ContextFiles.Admin;

public sealed class SearchContextFilesEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Search Context Files API",
        "",
        "## User story",
        "As a context manager, I find files by text, folder, category or tag.",
        "",
        "## Notes",
        "- Paged; `pageSize` is limited to 100.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapGet("/admin/context/files", async (
            [FromQuery] string? text,
            [FromQuery] Guid? folderId,
            [FromQuery] bool? includeSubfolders,
            [FromQuery] string? category,
            [FromQuery] string[]? tags,
            [FromQuery] int? page,
            [FromQuery] int? pageSize,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var criteria = new ContextSearchCriteria(
                text,
                folderId,
                includeSubfolders ?? true,
                category,
                tags ?? [],
                page ?? 1,
                pageSize ?? 20);
            var query = new SearchFilesQuery(criteria);
            var result = await sender.Send(query, ct);
            var items = result.Items.Select(FileDto.From).ToList();
            return ApiResponse<PaginatedResult<FileDto>>.Ok(
                PaginatedResult<FileDto>.Create(
                    items,
                    result.PageNumber,
                    result.PageSize,
                    result.TotalCount));
        })
        .WithTags("ContextFiles (Admin)")
        .RequirePermissions(AiPermissions.Context.View)
        .WithSummary("AI_SearchContextFiles")
        .WithDisplayName("Search Context Files API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<PaginatedResult<FileDto>>>();
    }
}
