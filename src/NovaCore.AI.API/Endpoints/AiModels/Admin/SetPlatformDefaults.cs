using NovaCore.AI.Application.Models.Catalog;
using NovaCore.AI.Application.Models.Dtos;

namespace NovaCore.AI.API.Endpoints.AiModels.Admin;

public sealed record SetPlatformDefaultsRequest(
    string DefaultModelId,
    Dictionary<string, string>? TierModels);

public sealed class SetPlatformDefaultsEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app
            .MapPut(
                "/admin/ai-models/platform-defaults",
                async (
                    [FromBody] SetPlatformDefaultsRequest request,
                    [FromServices] ModelCatalogService service,
                    CancellationToken ct = default) =>
                {
                    await service.SetPlatformDefaultsAsync(
                        request.DefaultModelId,
                        request.TierModels ?? [],
                        ct);
                    var settings = await service.GetPlatformSettingsAsync(ct);
                    return ApiResponse<PlatformDefaultsDto>.Ok(PlatformDefaultsDto.From(settings));
                })
            .WithTags("AiModels (Admin)")
            .RequirePermissions(AiPermissions.Model.Manage)
            .WithSummary("AI_SetPlatformDefaults")
            .WithDisplayName("Set Platform Defaults API")
            .Produces<ApiResponse<PlatformDefaultsDto>>();
    }
}
