using NovaCore.AI.Application.Models.Configuration;
using NovaCore.AI.Application.Models.Dtos;

namespace NovaCore.AI.API.Endpoints.AiConfig.Admin;

public sealed class RemoveCredentialEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app
            .MapDelete(
                "/admin/ai-config/credentials/{provider}",
                async (
                    [FromRoute] string provider,
                    [FromServices] TenantModelConfigService service,
                    CancellationToken ct = default) =>
                {
                    await service.RemoveCredentialAsync(provider, ct);
                    return ApiResponse<bool>.Ok(true);
                })
            .WithTags("AiConfig (Admin)")
            .RequirePermissions(AiPermissions.Config.Manage)
            .WithSummary("AI_RemoveCredential")
            .WithDisplayName("Remove Credential API")
            .Produces<ApiResponse<bool>>();
    }
}
