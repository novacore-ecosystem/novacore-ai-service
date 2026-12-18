using NovaCore.AI.Application.Context;
using NovaCore.AI.Application.Context.Dtos;

namespace NovaCore.AI.API.Endpoints.ContextBulk.Admin;

public sealed record BulkDeleteRequest(List<BulkItem> Items);

public sealed class BulkDeleteEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Bulk Delete API",
        "",
        "## User story",
        "As a context manager, I delete many files and folders at once.",
        "",
        "## Notes",
        "- Each item succeeds or fails on its own; read the result per item. At most 200 items.",
        "- Deleting is soft; objects are purged later by a background job.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPost("/admin/context/bulk/delete", async (
            [FromBody] BulkDeleteRequest request,
            [FromServices] ContextBulkService service,
            CancellationToken ct = default) =>
        {
            var results = await service.DeleteAsync(request.Items, ct);
            return ApiResponse<BulkItemResult[]>.Ok(results);
        })
        .WithTags("ContextBulk (Admin)")
        .RequirePermissions(AiPermissions.Context.Manage)
        .WithSummary("AI_BulkDelete")
        .WithDisplayName("Bulk Delete API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<BulkItemResult[]>>();
    }
}
