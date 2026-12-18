using NovaCore.AI.Application.Context;
using NovaCore.AI.Application.Context.Dtos;

namespace NovaCore.AI.API.Endpoints.ContextFolders.Admin;

public sealed class BrowseContextEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Browse Context API",
        "",
        "## User story",
        "As a context manager, I open a folder and see its subfolders and files.",
        "",
        "## Notes",
        "- Omit `folderId` for the top level.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapGet("/admin/context/browse", async (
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
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<BrowseDto>>();
    }
}
