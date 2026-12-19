using NovaCore.AI.Application.Common.Context;
using NovaCore.AI.Application.Features.Context.DTOs;
using NovaCore.AI.Application.Features.Context.Queries.BrowseFolder;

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
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var query = new BrowseFolderQuery(folderId);
            var result = await sender.Send(query, ct);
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
