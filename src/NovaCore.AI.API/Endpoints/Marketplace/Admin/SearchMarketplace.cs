using NovaCore.AI.Application.Abstractions.Packages;
using NovaCore.AI.Application.Features.Marketplace.Queries.SearchPackages;
using NovaCore.AI.Application.Features.Marketplace.DTOs;
using NovaCore.AI.Application.Features.Packages.DTOs;

namespace NovaCore.AI.API.Endpoints.Marketplace.Admin;

public sealed class SearchMarketplaceEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Search Marketplace API",
        "",
        "## User story",
        "As a tenant admin, I discover packages shared by other tenants.",
        "",
        "## Notes",
        "- Only active packages are listed. `tags` must all match; `text` searches name and description.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapGet("/admin/marketplace/packages", async (
            [FromQuery] string? text,
            [FromQuery] string? category,
            [FromQuery] string[]? tags,
            [FromQuery] string? publisher,
            [FromQuery] int? page,
            [FromQuery] int? pageSize,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var criteria = new MarketplaceSearchCriteria(
                text,
                category,
                tags ?? [],
                publisher,
                null,
                false,
                page ?? 1,
                pageSize ?? 20);
            var query = new SearchPackagesQuery(criteria, false);
            var result = await sender.Send(query, ct);
            return ApiResponse<PaginatedResult<PackageSummaryDto>>.Ok(result);
        })
        .WithTags("Marketplace (Admin)")
        .RequirePermissions(AiPermissions.Marketplace.Browse)
        .WithSummary("AI_SearchMarketplace")
        .WithDisplayName("Search Marketplace API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<PaginatedResult<PackageSummaryDto>>>();
    }
}
