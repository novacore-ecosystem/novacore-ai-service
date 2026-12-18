using NovaCore.AI.Application.Models.Configuration;
using NovaCore.AI.Application.Models.Dtos;

namespace NovaCore.AI.API.Endpoints.AiConfig.Admin;

public sealed class GetTenantDefaultsEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app
            .MapGet(
                "/admin/ai-config/defaults",
                async (
                    [FromServices] TenantModelConfigService service,
                    CancellationToken ct = default) =>
                {
                    var settings = await service.GetDefaultsAsync(ct);
                    return ApiResponse<TenantDefaultsDto>.Ok(TenantDefaultsDto.From(settings));
                })
            .WithTags("AiConfig (Admin)")
            .RequirePermissions(AiPermissions.Config.View)
            .WithSummary("AI_GetTenantDefaults")
            .WithDisplayName("Get Tenant Defaults API")
            .Produces<ApiResponse<TenantDefaultsDto>>();
    }
}
