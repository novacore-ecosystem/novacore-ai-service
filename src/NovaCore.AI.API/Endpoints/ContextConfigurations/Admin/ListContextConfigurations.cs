using NovaCore.AI.Application.Features.Composition.DTOs;
using NovaCore.AI.Application.Features.Composition.Queries.ListConfigurations;

namespace NovaCore.AI.API.Endpoints.ContextConfigurations.Admin;

public sealed class ListContextConfigurationsEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# List Context Configurations API",
        "",
        "## User story",
        "As a context manager, I list the configurations of the tenant.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapGet("/admin/context/configurations", async (
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var query = new ListConfigurationsQuery();
            var items = await sender.Send(query, ct);
            var dtos = items.Select(ConfigurationDto.From).ToArray();
            return ApiResponse<ConfigurationDto[]>.Ok(dtos);
        })
        .WithTags("ContextConfigurations (Admin)")
        .RequirePermissions(AiPermissions.Context.View)
        .WithSummary("AI_ListContextConfigurations")
        .WithDisplayName("List Context Configurations API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<ConfigurationDto[]>>();
    }
}
