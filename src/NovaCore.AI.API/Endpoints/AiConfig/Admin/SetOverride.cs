using NovaCore.AI.Application.Features.Models.Commands.SetOverride;
using NovaCore.AI.Application.Features.Models.DTOs;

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
    private readonly string[] API_DESC = [
        "# Set Override API",
        "",
        "## User story",
        "As a tenant admin, I fix the model of one application feature.",
        "",
        "## Notes",
        "- Repeating the call for the same application and feature replaces it. Feature `*` matches every feature of the application.",
        "",
        "## Values",
        "- `credentialSource`: `Platform` | `Tenant`",
        "- `tier`: `Economy` | `Standard` | `Advanced` | `Premium`",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPut("/admin/ai-config/overrides", async (
            [FromBody] SetOverrideRequest request,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var command = new SetOverrideCommand(
                request.Application,
                request.Feature,
                request.Provider,
                request.Model,
                request.CredentialSource,
                request.Tier);
            var item = await sender.Send(command, ct);
            return ApiResponse<FunctionOverrideDto>.Ok(FunctionOverrideDto.From(item));
        })
        .WithTags("AiConfig (Admin)")
        .RequirePermissions(AiPermissions.Config.Manage)
        .WithSummary("AI_SetOverride")
        .WithDisplayName("Set Override API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<FunctionOverrideDto>>();
    }
}
