using NovaCore.AI.Application.Composition;

namespace NovaCore.AI.API.Endpoints.ContextConfigurations.Admin;

public sealed class DeleteContextConfigurationEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app
            .MapDelete(
                "/admin/context/configurations/{id:guid}",
                async (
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
            .Produces<ApiResponse<bool>>();
    }
}
