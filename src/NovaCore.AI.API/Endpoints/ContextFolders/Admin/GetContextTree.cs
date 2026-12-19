using NovaCore.AI.Application.Common.Context;
using NovaCore.AI.Application.Features.Context.DTOs;
using NovaCore.AI.Application.Features.Context.Queries.GetFolderTree;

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
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var query = new GetFolderTreeQuery();
            var tree = await sender.Send(query, ct);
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
