using NovaCore.AI.Application.Composition;

namespace NovaCore.AI.API.Endpoints.ContextConfigurations.Admin;

public sealed class DeleteContextConfigurationEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Delete Context Configuration API",
        "",
        "## User story",
        "As a context manager, I delete a configuration I no longer use.",
        "",
        "## Notes",
        "- Fails with 409 while assignments still use it.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapDelete("/admin/context/configurations/{id:guid}", async (
            [FromRoute] Guid id,
            [FromServices] ContextConfigService service,
            CancellationToken ct = default) =>
        {
            await service.DeleteAsync(id, ct);
            return ApiResponse<bool>.Ok(true);
        })
        .WithTags("ContextConfigurations (Admin)")
        .RequirePermissions(AiPermissions.Context.Manage)
        .WithSummary("AI_DeleteContextConfiguration")
        .WithDisplayName("Delete Context Configuration API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<bool>>();
    }
}
