using NovaCore.AI.Application.Features.Composition.Commands.ReplaceConfiguration;
using NovaCore.AI.Application.Features.Composition.DTOs;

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
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var selectors = request.Selectors.Select(x => x.ToSelector()).ToList();
            var command = new ReplaceConfigurationCommand(
                id,
                request.Name,
                request.Description,
                selectors);
            var item = await sender.Send(command, ct);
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
