using NovaCore.AI.Application.Features.Models.DTOs;
using NovaCore.AI.Application.Features.Models.Queries.GetTenantDefaults;

namespace NovaCore.AI.API.Endpoints.AiConfig.Admin;

public sealed class GetTenantDefaultsEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Get Tenant Defaults API",
        "",
        "## User story",
        "As a tenant admin, I see which model my tenant uses by default.",
        "",
        "## Notes",
        "- Returns an empty value when the tenant never set one; the platform default then applies.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapGet("/admin/ai-config/defaults", async (
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var query = new GetTenantDefaultsQuery();
            var settings = await sender.Send(query, ct);
            return ApiResponse<TenantDefaultsDto>.Ok(TenantDefaultsDto.From(settings));
        })
        .WithTags("AiConfig (Admin)")
        .RequirePermissions(AiPermissions.Config.View)
        .WithSummary("AI_GetTenantDefaults")
        .WithDisplayName("Get Tenant Defaults API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<TenantDefaultsDto>>();
    }
}
