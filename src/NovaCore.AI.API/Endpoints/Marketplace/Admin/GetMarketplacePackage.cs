using NovaCore.AI.Application.Packages;

namespace NovaCore.AI.API.Endpoints.Marketplace.Admin;

public sealed class GetMarketplacePackageEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app
            .MapGet(
                "/admin/marketplace/packages/{id:guid}",
                async (
                    [FromRoute] Guid id,
                    [FromServices] MarketplaceService service,
                    CancellationToken ct = default) =>
                {
                    var item = await service.GetAsync(id, ct);
                    return ApiResponse<PackageDetailDto>.Ok(item);
                })
            .WithTags("Marketplace (Admin)")
            .RequirePermissions(AiPermissions.Marketplace.Browse)
            .WithSummary("AI_GetMarketplacePackage")
            .WithDisplayName("Get Marketplace Package API")
            .Produces<ApiResponse<PackageDetailDto>>();
    }
}
