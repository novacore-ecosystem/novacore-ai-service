using NovaCore.AI.Application.Abstractions.Packages;
using NovaCore.AI.Application.Features.Marketplace.DTOs;
using NovaCore.AI.Application.Features.Marketplace.Queries.SearchPackages;
using NovaCore.AI.Application.Features.Packages.DTOs;

namespace NovaCore.AI.API.Endpoints.Packages.Admin;

public sealed class ListMyPackagesEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# List My Packages API",
        "",
        "## User story",
        "As a publisher, I list the packages my tenant published, including withdrawn ones.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapGet("/admin/packages/mine", async (
            [FromQuery] string? text,
            [FromQuery] int? page,
            [FromQuery] int? pageSize,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var criteria = new MarketplaceSearchCriteria(
                text,
                null,
                [],
                null,
                null,
                true,
                page ?? 1,
                pageSize ?? 20);
            var query = new SearchPackagesQuery(criteria, true);
            var result = await sender.Send(query, ct);
            return ApiResponse<PaginatedResult<PackageSummaryDto>>.Ok(result);
        })
        .WithTags("Packages (Admin)")
        .RequirePermissions(AiPermissions.Package.View)
        .WithSummary("AI_ListMyPackages")
        .WithDisplayName("List My Packages API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<PaginatedResult<PackageSummaryDto>>>();
    }
}
