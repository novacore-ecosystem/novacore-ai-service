using NovaCore.AI.Application.Models.Configuration;
using NovaCore.AI.Application.Models.Dtos;

namespace NovaCore.AI.API.Endpoints.AiConfig.Admin;

public sealed class RemoveOverrideEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app
            .MapDelete(
                "/admin/ai-config/overrides/{id:guid}",
                async (
                    [FromRoute] Guid id,
                    [FromServices] TenantModelConfigService service,
                    CancellationToken ct = default) =>
                {
                    await service.RemoveOverrideAsync(id, ct);
                    return ApiResponse<bool>.Ok(true);
                })
            .WithTags("AiConfig (Admin)")
            .RequirePermissions(AiPermissions.Config.Manage)
            .WithSummary("AI_RemoveOverride")
            .WithDisplayName("Remove Override API")
            .Produces<ApiResponse<bool>>();
    }
}
