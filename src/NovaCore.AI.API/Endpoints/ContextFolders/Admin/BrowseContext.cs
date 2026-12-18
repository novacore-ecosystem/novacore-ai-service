using NovaCore.AI.Application.Context;
using NovaCore.AI.Application.Context.Dtos;

namespace NovaCore.AI.API.Endpoints.ContextFolders.Admin;

public sealed class BrowseContextEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app
            .MapGet(
                "/admin/context/browse",
                async (
                    [FromQuery] Guid? folderId,
                    [FromServices] ContextFolderService service,
                    CancellationToken ct = default) =>
                {
                    var result = await service.BrowseAsync(folderId, ct);
                    return ApiResponse<BrowseDto>.Ok(result);
                })
            .WithTags("ContextFolders (Admin)")
            .RequirePermissions(AiPermissions.Context.View)
            .WithSummary("AI_BrowseContext")
            .WithDisplayName("Browse Context API")
            .Produces<ApiResponse<BrowseDto>>();
    }
}
