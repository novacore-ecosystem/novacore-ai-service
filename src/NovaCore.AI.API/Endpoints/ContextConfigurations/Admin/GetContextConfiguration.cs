using NovaCore.AI.Application.Composition;

namespace NovaCore.AI.API.Endpoints.ContextConfigurations.Admin;

public sealed class GetContextConfigurationEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Get Context Configuration API",
        "",
        "## User story",
        "As a context manager, I read one configuration with its selectors.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapGet("/admin/context/configurations/{id:guid}", async (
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
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<ConfigurationDto>>();
    }
}
