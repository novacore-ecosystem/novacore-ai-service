using NovaCore.AI.Application.Features.Models.Commands.SetCredential;
using NovaCore.AI.Application.Features.Models.DTOs;
using NovaCore.BuildingBlock.SharedKernel.Security;

namespace NovaCore.AI.API.Endpoints.AiConfig.Admin;

public sealed record SetCredentialRequest(
    [Sensitive] string Secret,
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
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var command = new SetCredentialCommand(
                provider,
                request.Secret,
                request.BaseUrl);
            var item = await sender.Send(command, ct);
            return ApiResponse<CredentialDto>.Ok(CredentialDto.From(item));
        })
        .WithTags("AiConfig (Admin)")
        .RequirePermissions(AiPermissions.Config.Update)
        .WithSummary("AI_SetCredential")
        .WithDisplayName("Set Credential API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<CredentialDto>>();
    }
}
