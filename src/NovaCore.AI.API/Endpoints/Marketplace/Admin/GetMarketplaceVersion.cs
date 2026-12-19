using NovaCore.AI.Application.Features.Marketplace.Queries.GetPackageVersion;
using NovaCore.AI.Application.Features.Marketplace.DTOs;
using NovaCore.AI.Application.Features.Packages.DTOs;

namespace NovaCore.AI.API.Endpoints.Marketplace.Admin;

public sealed class GetMarketplaceVersionEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Get Marketplace Version API",
        "",
        "## User story",
        "As a tenant admin, I read the manifest of one version before asking for access.",
        "",
        "## Notes",
        "- Only names, sizes and hashes are shown, never storage keys.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapGet("/admin/marketplace/packages/{id:guid}/versions/{version}", async (
            [FromRoute] Guid id,
            [FromRoute] string version,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var query = new GetPackageVersionQuery(id, version);
            var item = await sender.Send(query, ct);
            return ApiResponse<PackageVersionDto>.Ok(item);
        })
        .WithTags("Marketplace (Admin)")
        .RequirePermissions(AiPermissions.Marketplace.Browse)
        .WithSummary("AI_GetMarketplaceVersion")
        .WithDisplayName("Get Marketplace Version API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<PackageVersionDto>>();
    }
}
