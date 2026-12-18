using NovaCore.AI.Application.Models.Configuration;
using NovaCore.AI.Application.Models.Dtos;

namespace NovaCore.AI.API.Endpoints.AiConfig.Admin;

public sealed record SetTenantDefaultsRequest(
    string? Provider,
    string? Model,
    CredentialSource CredentialSource,
    ModelTier? Tier);

public sealed class SetTenantDefaultsEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app
            .MapPut(
                "/admin/ai-config/defaults",
                async (
                    [FromBody] SetTenantDefaultsRequest request,
                    [FromServices] TenantModelConfigService service,
                    CancellationToken ct = default) =>
                {
                    await service.SetDefaultsAsync(
                        request.Provider,
                        request.Model,
                        request.CredentialSource,
                        request.Tier,
                        ct);
                    var settings = await service.GetDefaultsAsync(ct);
                    return ApiResponse<TenantDefaultsDto>.Ok(TenantDefaultsDto.From(settings));
                })
            .WithTags("AiConfig (Admin)")
            .RequirePermissions(AiPermissions.Config.Manage)
            .WithSummary("AI_SetTenantDefaults")
            .WithDisplayName("Set Tenant Defaults API")
            .Produces<ApiResponse<TenantDefaultsDto>>();
    }
}
