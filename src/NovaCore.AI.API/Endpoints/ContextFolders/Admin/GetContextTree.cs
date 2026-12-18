using NovaCore.AI.Application.Context;
using NovaCore.AI.Application.Context.Dtos;

namespace NovaCore.AI.API.Endpoints.ContextFolders.Admin;

public sealed class GetContextTreeEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Get Context Tree API",
        "",
        "## User story",
        "As a context manager, I load the folder tree for navigation.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapGet("/admin/context/tree", async (
            [FromServices] ContextFolderService service,
            CancellationToken ct = default) =>
        {
            var tree = await service.GetTreeAsync(ct);
            return ApiResponse<List<FolderNodeDto>>.Ok(tree);
        })
        .WithTags("ContextFolders (Admin)")
        .RequirePermissions(AiPermissions.Context.View)
        .WithSummary("AI_GetContextTree")
        .WithDisplayName("Get Context Tree API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<List<FolderNodeDto>>>();
    }
}
