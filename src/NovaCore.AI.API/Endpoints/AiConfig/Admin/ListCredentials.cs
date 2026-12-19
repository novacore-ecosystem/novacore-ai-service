using NovaCore.AI.Application.Features.Models.DTOs;
using NovaCore.AI.Application.Features.Models.Queries.ListCredentials;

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
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var query = new ListCredentialsQuery();
            var items = await sender.Send(query, ct);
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
