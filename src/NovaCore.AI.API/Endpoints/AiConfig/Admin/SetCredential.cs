using NovaCore.AI.Application.Models.Configuration;
using NovaCore.AI.Application.Models.Dtos;

namespace NovaCore.AI.API.Endpoints.AiConfig.Admin;

public sealed record SetCredentialRequest(
    string Secret,
    string? BaseUrl);

public sealed class SetCredentialEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app
            .MapPut(
                "/admin/ai-config/credentials/{provider}",
                async (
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
            .Produces<ApiResponse<CredentialDto>>();
    }
}
