using NovaCore.AI.Application.Features.Composition.DTOs;
using NovaCore.AI.Application.Features.Composition.Queries.GetConfiguration;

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
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var query = new GetConfigurationQuery(id);
            var item = await sender.Send(query, ct);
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
