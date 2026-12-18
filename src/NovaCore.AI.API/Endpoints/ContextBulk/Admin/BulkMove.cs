using NovaCore.AI.Application.Context;
using NovaCore.AI.Application.Context.Dtos;

namespace NovaCore.AI.API.Endpoints.ContextBulk.Admin;

public sealed record BulkMoveRequest(
    List<BulkItem> Items,
    Guid? TargetFolderId);

public sealed class BulkMoveEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Bulk Move API",
        "",
        "## User story",
        "As a context manager, I move many files and folders to one folder.",
        "",
        "## Notes",
        "- Each item succeeds or fails on its own. At most 200 items. Omit `targetFolderId` for the top level.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPost("/admin/context/bulk/move", async (
            [FromBody] BulkMoveRequest request,
            [FromServices] ContextBulkService service,
            CancellationToken ct = default) =>
        {
            var results = await service.MoveAsync(request.Items, request.TargetFolderId, ct);
            return ApiResponse<BulkItemResult[]>.Ok(results);
        })
        .WithTags("ContextBulk (Admin)")
        .RequirePermissions(AiPermissions.Context.Manage)
        .WithSummary("AI_BulkMove")
        .WithDisplayName("Bulk Move API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<BulkItemResult[]>>();
    }
}
