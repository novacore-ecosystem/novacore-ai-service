using NovaCore.AI.Application.Features.Models.Commands.SetPlatformDefaults;
using NovaCore.AI.Application.Features.Models.DTOs;

namespace NovaCore.AI.API.Endpoints.AiModels.Admin;

public sealed record SetPlatformDefaultsRequest(
    string DefaultModelId,
    Dictionary<string, string>? TierModels);

public sealed class SetPlatformDefaultsEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Set Platform Defaults API",
        "",
        "## User story",
        "As a platform admin, I set the fallback model of the platform and of each tier.",
        "",
        "## Notes",
        "- Model ids must exist and be enabled.",
        "",
        "## Values",
        "- `tierModels` keys: `Economy` | `Standard` | `Advanced` | `Premium`",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPut("/admin/ai-models/platform-defaults", async (
            [FromBody] SetPlatformDefaultsRequest request,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var command = new SetPlatformDefaultsCommand(
                request.DefaultModelId,
                request.TierModels ?? []);
            var settings = await sender.Send(command, ct);
            return ApiResponse<PlatformDefaultsDto>.Ok(PlatformDefaultsDto.From(settings));
        })
        .WithTags("AiModels (Admin)")
        .RequirePermissions(AiPermissions.Model.Manage)
        .WithSummary("AI_SetPlatformDefaults")
        .WithDisplayName("Set Platform Defaults API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<PlatformDefaultsDto>>();
    }
}
