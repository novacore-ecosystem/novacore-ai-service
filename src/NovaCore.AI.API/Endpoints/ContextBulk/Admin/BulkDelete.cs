using NovaCore.AI.Application.Context;
using NovaCore.AI.Application.Context.Dtos;

namespace NovaCore.AI.API.Endpoints.ContextBulk.Admin;

public sealed record BulkDeleteRequest(List<BulkItem> Items);

public sealed class BulkDeleteEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app
            .MapPost(
                "/admin/context/bulk/delete",
                async (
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
            .Produces<ApiResponse<BulkItemResult[]>>();
    }
}
