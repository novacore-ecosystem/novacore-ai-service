using NovaCore.AI.Application.Features.Models.Commands.RemoveCredential;
using NovaCore.AI.Application.Features.Models.DTOs;

namespace NovaCore.AI.API.Endpoints.AiConfig.Admin;

public sealed class RemoveCredentialEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Remove Credential API",
        "",
        "## User story",
        "As a tenant admin, I remove my provider key.",
        "",
        "## Notes",
        "- Overrides that use `Tenant` credentials for this provider stop resolving until a key is stored again.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapDelete("/admin/ai-config/credentials/{provider}", async (
            [FromRoute] string provider,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var command = new RemoveCredentialCommand(provider);
            await sender.Send(command, ct);
            return ApiResponse<bool>.Ok(true);
        })
        .WithTags("AiConfig (Admin)")
        .RequirePermissions(AiPermissions.Config.Manage)
        .WithSummary("AI_RemoveCredential")
        .WithDisplayName("Remove Credential API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<bool>>();
    }
}
