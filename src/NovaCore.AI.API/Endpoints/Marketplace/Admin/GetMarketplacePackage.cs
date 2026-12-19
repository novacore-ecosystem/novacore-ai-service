using NovaCore.AI.Application.Features.Marketplace.Queries.GetPackage;
using NovaCore.AI.Application.Features.Marketplace.DTOs;
using NovaCore.AI.Application.Features.Packages.DTOs;

namespace NovaCore.AI.API.Endpoints.Marketplace.Admin;

public sealed class GetMarketplacePackageEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Get Marketplace Package API",
        "",
        "## User story",
        "As a tenant admin, I read a package and its published versions.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapGet("/admin/marketplace/packages/{id:guid}", async (
            [FromRoute] Guid id,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var query = new GetPackageQuery(id);
            var item = await sender.Send(query, ct);
            return ApiResponse<PackageDetailDto>.Ok(item);
        })
        .WithTags("Marketplace (Admin)")
        .RequirePermissions(AiPermissions.Marketplace.Browse)
        .WithSummary("AI_GetMarketplacePackage")
        .WithDisplayName("Get Marketplace Package API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<PackageDetailDto>>();
    }
}
