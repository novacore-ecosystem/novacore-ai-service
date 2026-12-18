using NovaCore.AI.Application.Models.Catalog;
using NovaCore.AI.Application.Models.Dtos;

namespace NovaCore.AI.API.Endpoints.AiModels.Admin;

public sealed class GetPlatformDefaultsEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app
            .MapGet(
                "/admin/ai-models/platform-defaults",
                async (
                    [FromServices] ModelCatalogService service,
                    CancellationToken ct = default) =>
                {
                    var settings = await service.GetPlatformSettingsAsync(ct);
                    return ApiResponse<PlatformDefaultsDto>.Ok(PlatformDefaultsDto.From(settings));
                })
            .WithTags("AiModels (Admin)")
            .RequirePermissions(AiPermissions.Model.View)
            .WithSummary("AI_GetPlatformDefaults")
            .WithDisplayName("Get Platform Defaults API")
            .Produces<ApiResponse<PlatformDefaultsDto>>();
    }
}
