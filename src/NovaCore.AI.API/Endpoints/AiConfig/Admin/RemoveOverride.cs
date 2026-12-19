using NovaCore.AI.Application.Features.Models.Commands.RemoveOverride;
using NovaCore.AI.Application.Features.Models.DTOs;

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
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var command = new RemoveOverrideCommand(id);
            await sender.Send(command, ct);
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
