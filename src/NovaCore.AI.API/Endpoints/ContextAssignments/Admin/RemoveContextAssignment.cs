using NovaCore.AI.Application.Composition;

namespace NovaCore.AI.API.Endpoints.ContextAssignments.Admin;

public sealed class RemoveContextAssignmentEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Remove Context Assignment API",
        "",
        "## User story",
        "As a tenant admin, I stop feeding context to an application feature.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapDelete("/admin/context/assignments/{id:guid}", async (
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
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<bool>>();
    }
}
