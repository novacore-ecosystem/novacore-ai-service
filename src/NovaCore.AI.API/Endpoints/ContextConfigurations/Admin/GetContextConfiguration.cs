using NovaCore.AI.Application.Composition;

namespace NovaCore.AI.API.Endpoints.ContextConfigurations.Admin;

public sealed class GetContextConfigurationEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app
            .MapGet(
                "/admin/context/configurations/{id:guid}",
                async (
                    [FromRoute] Guid id,
                    [FromServices] ContextConfigService service,
                    CancellationToken ct = default) =>
                {
                    var item = await service.GetAsync(id, ct);
                    return ApiResponse<ConfigurationDto>.Ok(ConfigurationDto.From(item));
                })
            .WithTags("ContextConfigurations (Admin)")
            .RequirePermissions(AiPermissions.Context.View)
            .WithSummary("AI_GetContextConfiguration")
            .WithDisplayName("Get Context Configuration API")
            .Produces<ApiResponse<ConfigurationDto>>();
    }
}
