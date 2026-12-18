using NovaCore.AI.Application.Models.Configuration;
using NovaCore.AI.Application.Models.Dtos;

namespace NovaCore.AI.API.Endpoints.AiConfig.Admin;

public sealed class RemoveOverrideEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Remove Override API",
        "",
        "## User story",
        "As a tenant admin, I remove a feature override so the tenant default applies again.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapDelete("/admin/ai-config/overrides/{id:guid}", async (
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
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<bool>>();
    }
}
