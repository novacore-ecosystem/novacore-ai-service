using NovaCore.AI.Application.Models.Configuration;
using NovaCore.AI.Application.Models.Dtos;

namespace NovaCore.AI.API.Endpoints.AiConfig.Admin;

public sealed class ListCredentialsEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# List Credentials API",
        "",
        "## User story",
        "As a tenant admin, I see which providers have my own key.",
        "",
        "## Notes",
        "- Secrets are never returned, only a masked hint.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapGet("/admin/ai-config/credentials", async (
            [FromServices] TenantModelConfigService service,
            CancellationToken ct = default) =>
        {
            var items = await service.ListCredentialsAsync(ct);
            var dtos = items.Select(CredentialDto.From).ToArray();
            return ApiResponse<CredentialDto[]>.Ok(dtos);
        })
        .WithTags("AiConfig (Admin)")
        .RequirePermissions(AiPermissions.Config.View)
        .WithSummary("AI_ListCredentials")
        .WithDisplayName("List Credentials API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<CredentialDto[]>>();
    }
}
