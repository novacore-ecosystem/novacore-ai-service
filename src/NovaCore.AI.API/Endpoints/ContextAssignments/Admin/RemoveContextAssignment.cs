using NovaCore.AI.Application.Composition;

namespace NovaCore.AI.API.Endpoints.ContextAssignments.Admin;

public sealed class RemoveContextAssignmentEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app
            .MapDelete(
                "/admin/context/assignments/{id:guid}",
                async (
                    [FromRoute] Guid id,
                    [FromServices] ContextConfigService service,
                    CancellationToken ct = default) =>
                {
                    await service.UnassignAsync(id, ct);
                    return ApiResponse<bool>.Ok(true);
                })
            .WithTags("ContextAssignments (Admin)")
            .RequirePermissions(AiPermissions.Context.Manage)
            .WithSummary("AI_RemoveContextAssignment")
            .WithDisplayName("Remove Context Assignment API")
            .Produces<ApiResponse<bool>>();
    }
}
