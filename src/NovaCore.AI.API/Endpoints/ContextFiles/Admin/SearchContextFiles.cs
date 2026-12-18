using NovaCore.AI.Application.Abstractions.Context;
using NovaCore.AI.Application.Context;
using NovaCore.AI.Application.Context.Dtos;

namespace NovaCore.AI.API.Endpoints.ContextFiles.Admin;

public sealed class SearchContextFilesEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app
            .MapGet(
                "/admin/context/files",
                async (
                    [FromQuery] string? text,
                    [FromQuery] Guid? folderId,
                    [FromQuery] bool? includeSubfolders,
                    [FromQuery] string? category,
                    [FromQuery] string[]? tags,
                    [FromQuery] int? page,
                    [FromQuery] int? pageSize,
                    [FromServices] ContextFileService service,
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
                    var result = await service.SearchAsync(criteria, ct);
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
            .Produces<ApiResponse<PaginatedResult<FileDto>>>();
    }
}
