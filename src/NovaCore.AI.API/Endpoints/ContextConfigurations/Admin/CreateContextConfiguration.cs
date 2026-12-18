using NovaCore.AI.Application.Composition;

namespace NovaCore.AI.API.Endpoints.ContextConfigurations.Admin;

public sealed record ConfigurationRequest(
    string Name,
    string? Description,
    List<SelectorDto> Selectors);

public sealed class CreateContextConfigurationEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Create Context Configuration API",
        "",
        "## User story",
        "As a context manager, I define which files make up a context.",
        "",
        "## Notes",
        "- Selectors are applied in order; the composed text follows that order, then path. Names are unique.",
        "",
        "## Values",
        "- `selectors[].kind`: `Folder` | `File` | `Category` | `Tag`",
        "- Folder and File use `targetId`; Category and Tag use `key`. `includeSubfolders` applies to Folder.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPost("/admin/context/configurations", async (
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
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<ConfigurationDto>>();
    }
}
