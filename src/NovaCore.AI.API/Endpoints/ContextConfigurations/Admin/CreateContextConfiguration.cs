using NovaCore.AI.Application.Composition;

namespace NovaCore.AI.API.Endpoints.ContextConfigurations.Admin;

public sealed record ConfigurationRequest(
    string Name,
    string? Description,
    List<SelectorDto> Selectors);

public sealed class CreateContextConfigurationEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app
            .MapPost(
                "/admin/context/configurations",
                async (
                    [FromBody] ConfigurationRequest request,
                    [FromServices] ContextConfigService service,
                    CancellationToken ct = default) =>
                {
                    var selectors = request.Selectors.Select(x => x.ToSelector()).ToList();
                    var item = await service.CreateAsync(request.Name, request.Description, selectors, ct);
                    return ApiResponse<ConfigurationDto>.Ok(ConfigurationDto.From(item));
                })
            .WithTags("ContextConfigurations (Admin)")
            .RequirePermissions(AiPermissions.Context.Manage)
            .WithSummary("AI_CreateContextConfiguration")
            .WithDisplayName("Create Context Configuration API")
            .Produces<ApiResponse<ConfigurationDto>>();
    }
}
