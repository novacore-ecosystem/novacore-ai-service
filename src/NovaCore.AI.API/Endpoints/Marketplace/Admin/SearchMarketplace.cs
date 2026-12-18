using NovaCore.AI.Application.Abstractions.Packages;
using NovaCore.AI.Application.Packages;

namespace NovaCore.AI.API.Endpoints.Marketplace.Admin;

public sealed class SearchMarketplaceEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app
            .MapGet(
                "/admin/marketplace/packages",
                async (
                    [FromQuery] string? text,
                    [FromQuery] string? category,
                    [FromQuery] string[]? tags,
                    [FromQuery] string? publisher,
                    [FromQuery] int? page,
                    [FromQuery] int? pageSize,
                    [FromServices] MarketplaceService service,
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
                    var result = await service.SearchAsync(criteria, false, ct);
                    return ApiResponse<PaginatedResult<PackageSummaryDto>>.Ok(result);
                })
            .WithTags("Marketplace (Admin)")
            .RequirePermissions(AiPermissions.Marketplace.Browse)
            .WithSummary("AI_SearchMarketplace")
            .WithDisplayName("Search Marketplace API")
            .Produces<ApiResponse<PaginatedResult<PackageSummaryDto>>>();
    }
}
