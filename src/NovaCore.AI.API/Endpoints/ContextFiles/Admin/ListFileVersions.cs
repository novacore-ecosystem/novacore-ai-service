using NovaCore.AI.Application.Context;
using NovaCore.AI.Application.Context.Dtos;

namespace NovaCore.AI.API.Endpoints.ContextFiles.Admin;

public sealed class ListFileVersionsEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app
            .MapGet(
                "/admin/context/files/{id:guid}/versions",
                async (
                    [FromRoute] Guid id,
                    [FromServices] ContextFileService service,
                    CancellationToken ct = default) =>
                {
                    var versions = await service.ListVersionsAsync(id, ct);
                    var items = versions.Select(VersionDto.From).ToArray();
                    return ApiResponse<VersionDto[]>.Ok(items);
                })
            .WithTags("ContextFiles (Admin)")
            .RequirePermissions(AiPermissions.Context.View)
            .WithSummary("AI_ListFileVersions")
            .WithDisplayName("List File Versions API")
            .Produces<ApiResponse<VersionDto[]>>();
    }
}
