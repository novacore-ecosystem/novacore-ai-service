using NovaCore.AI.Application.Common.Context;
using NovaCore.AI.Application.Features.Context.DTOs;
using NovaCore.AI.Application.Features.Context.Queries.ListFileVersions;

namespace NovaCore.AI.API.Endpoints.ContextFiles.Admin;

public sealed class ListFileVersionsEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# List File Versions API",
        "",
        "## User story",
        "As a context manager, I see every version of a file.",
        "",
        "## Notes",
        "- Committed versions never change.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapGet("/admin/context/files/{id:guid}/versions", async (
            [FromRoute] Guid id,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var query = new ListFileVersionsQuery(id);
            var versions = await sender.Send(query, ct);
            var items = versions.Select(VersionDto.From).ToArray();
            return ApiResponse<VersionDto[]>.Ok(items);
        })
        .WithTags("ContextFiles (Admin)")
        .RequirePermissions(AiPermissions.Context.View)
        .WithSummary("AI_ListFileVersions")
        .WithDisplayName("List File Versions API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<VersionDto[]>>();
    }
}
