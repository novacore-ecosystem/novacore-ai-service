using NovaCore.AI.Application.Composition;

namespace NovaCore.AI.API.Endpoints.ContextConfigurations.Admin;

public sealed record ReplaceConfigurationRequest(
    string Name,
    string? Description,
    List<SelectorDto> Selectors);

public sealed class ReplaceContextConfigurationEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Replace Context Configuration API",
        "",
        "## User story",
        "As a context manager, I change the selectors of a configuration.",
        "",
        "## Notes",
        "- Replaces the whole selector list and bumps the configuration version, so cached results are not reused.",
        "",
        "## Values",
        "- `selectors[].kind`: `Folder` | `File` | `Category` | `Tag`",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPut("/admin/context/configurations/{id:guid}", async (
            [FromRoute] Guid id,
            [FromBody] ReplaceConfigurationRequest request,
            [FromServices] ContextConfigService service,
            CancellationToken ct = default) =>
        {
            var selectors = request.Selectors.Select(x => x.ToSelector()).ToList();
            var item = await service.ReplaceAsync(id, request.Name, request.Description, selectors, ct);
            return ApiResponse<ConfigurationDto>.Ok(ConfigurationDto.From(item));
        })
        .WithTags("ContextConfigurations (Admin)")
        .RequirePermissions(AiPermissions.Context.Manage)
        .WithSummary("AI_ReplaceContextConfiguration")
        .WithDisplayName("Replace Context Configuration API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<ConfigurationDto>>();
    }
}
