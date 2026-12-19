using NovaCore.AI.Application.Features.Models.DTOs;
using NovaCore.AI.Application.Features.Models.Queries.GetPlatformDefaults;

namespace NovaCore.AI.API.Endpoints.AiModels.Admin;

public sealed class GetPlatformDefaultsEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Get Platform Defaults API",
        "",
        "## User story",
        "As a platform admin, I see the default model and the model of every tier.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapGet("/admin/ai-models/platform-defaults", async (
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var query = new GetPlatformDefaultsQuery();
            var settings = await sender.Send(query, ct);
            return ApiResponse<PlatformDefaultsDto>.Ok(PlatformDefaultsDto.From(settings));
        })
        .WithTags("AiModels (Admin)")
        .RequirePermissions(AiPermissions.Model.View)
        .WithSummary("AI_GetPlatformDefaults")
        .WithDisplayName("Get Platform Defaults API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<PlatformDefaultsDto>>();
    }
}
