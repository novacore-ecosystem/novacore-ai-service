using NovaCore.AI.Application.Models.Configuration;
using NovaCore.AI.Application.Models.Dtos;

namespace NovaCore.AI.API.Endpoints.AiConfig.Admin;

public sealed record SetCredentialRequest(
    string Secret,
    string? BaseUrl);

public sealed class SetCredentialEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Set Credential API",
        "",
        "## User story",
        "As a tenant admin, I store my own provider key so usage is billed to my account.",
        "",
        "## Notes",
        "- The secret is encrypted at rest. Repeating the call replaces the key.",
        "- `baseUrl` is optional and only for OpenAI compatible gateways.",
        "",
        "## Values",
        "- `provider` (route): `openai` | `mock`",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPut("/admin/ai-config/credentials/{provider}", async (
            [FromRoute] string provider,
            [FromBody] SetCredentialRequest request,
            [FromServices] TenantModelConfigService service,
            CancellationToken ct = default) =>
        {
            var item = await service.SetCredentialAsync(
                provider,
                request.Secret,
                request.BaseUrl,
                ct);
            return ApiResponse<CredentialDto>.Ok(CredentialDto.From(item));
        })
        .WithTags("AiConfig (Admin)")
        .RequirePermissions(AiPermissions.Config.Manage)
        .WithSummary("AI_SetCredential")
        .WithDisplayName("Set Credential API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<CredentialDto>>();
    }
}
