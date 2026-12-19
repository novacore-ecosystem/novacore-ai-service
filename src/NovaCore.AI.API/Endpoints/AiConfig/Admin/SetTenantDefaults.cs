using NovaCore.AI.Application.Features.Models.Commands.SetTenantDefaults;
using NovaCore.AI.Application.Features.Models.DTOs;

namespace NovaCore.AI.API.Endpoints.AiConfig.Admin;

public sealed record SetTenantDefaultsRequest(
    string? Provider,
    string? Model,
    CredentialSource CredentialSource,
    ModelTier? Tier);

public sealed class SetTenantDefaultsEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Set Tenant Defaults API",
        "",
        "## User story",
        "As a tenant admin, I choose the default model or tier for my tenant.",
        "",
        "## Notes",
        "- Send either `provider` and `model`, or `tier`.",
        "- `credentialSource` `Tenant` requires a stored credential for the provider.",
        "",
        "## Values",
        "- `credentialSource`: `Platform` | `Tenant`",
        "- `tier`: `Economy` | `Standard` | `Advanced` | `Premium`",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPut("/admin/ai-config/defaults", async (
            [FromBody] SetTenantDefaultsRequest request,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var command = new SetTenantDefaultsCommand(
                request.Provider,
                request.Model,
                request.CredentialSource,
                request.Tier);
            var settings = await sender.Send(command, ct);
            return ApiResponse<TenantDefaultsDto>.Ok(TenantDefaultsDto.From(settings));
        })
        .WithTags("AiConfig (Admin)")
        .RequirePermissions(AiPermissions.Config.Manage)
        .WithSummary("AI_SetTenantDefaults")
        .WithDisplayName("Set Tenant Defaults API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<TenantDefaultsDto>>();
    }
}
