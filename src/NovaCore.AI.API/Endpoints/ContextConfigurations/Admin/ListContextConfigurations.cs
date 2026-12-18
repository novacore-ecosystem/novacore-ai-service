using NovaCore.AI.Application.Composition;

namespace NovaCore.AI.API.Endpoints.ContextConfigurations.Admin;

public sealed class ListContextConfigurationsEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app
            .MapGet(
                "/admin/context/configurations",
                async (
                    [FromServices] ContextConfigService service,
                    CancellationToken ct = default) =>
                {
                    var items = await service.ListAsync(ct);
                    var dtos = items.Select(ConfigurationDto.From).ToArray();
                    return ApiResponse<ConfigurationDto[]>.Ok(dtos);
                })
            .WithTags("ContextConfigurations (Admin)")
            .RequirePermissions(AiPermissions.Context.View)
            .WithSummary("AI_ListContextConfigurations")
            .WithDisplayName("List Context Configurations API")
            .Produces<ApiResponse<ConfigurationDto[]>>();
    }
}
