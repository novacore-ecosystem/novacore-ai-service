using NovaCore.AI.Application.Models.Configuration;
using NovaCore.AI.Application.Models.Dtos;

namespace NovaCore.AI.API.Endpoints.AiConfig.Admin;

public sealed class ListCredentialsEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app
            .MapGet(
                "/admin/ai-config/credentials",
                async (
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
            .Produces<ApiResponse<CredentialDto[]>>();
    }
}
