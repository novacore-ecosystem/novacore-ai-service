using NovaCore.AI.Application.Models.Configuration;
using NovaCore.AI.Application.Models.Dtos;

namespace NovaCore.AI.API.Endpoints.AiConfig.Admin;

public sealed record SetOverrideRequest(
    string Application,
    string Feature,
    string? Provider,
    string? Model,
    CredentialSource CredentialSource,
    ModelTier? Tier);

public sealed class SetOverrideEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app
            .MapPut(
                "/admin/ai-config/overrides",
                async (
                    [FromBody] SetOverrideRequest request,
                    [FromServices] TenantModelConfigService service,
                    CancellationToken ct = default) =>
                {
                    var item = await service.SetOverrideAsync(
                        request.Application,
                        request.Feature,
                        request.Provider,
                        request.Model,
                        request.CredentialSource,
                        request.Tier,
                        ct);
                    return ApiResponse<FunctionOverrideDto>.Ok(FunctionOverrideDto.From(item));
                })
            .WithTags("AiConfig (Admin)")
            .RequirePermissions(AiPermissions.Config.Manage)
            .WithSummary("AI_SetOverride")
            .WithDisplayName("Set Override API")
            .Produces<ApiResponse<FunctionOverrideDto>>();
    }
}
