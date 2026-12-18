using NovaCore.AI.Application.Packages;

namespace NovaCore.AI.API.Endpoints.Marketplace.Admin;

public sealed class GetMarketplaceVersionEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app
            .MapGet(
                "/admin/marketplace/packages/{id:guid}/versions/{version}",
                async (
                    [FromRoute] Guid id,
                    [FromRoute] string version,
                    [FromServices] MarketplaceService service,
                    CancellationToken ct = default) =>
                {
                    var item = await service.GetVersionAsync(id, version, ct);
                    return ApiResponse<PackageVersionDto>.Ok(item);
                })
            .WithTags("Marketplace (Admin)")
            .RequirePermissions(AiPermissions.Marketplace.Browse)
            .WithSummary("AI_GetMarketplaceVersion")
            .WithDisplayName("Get Marketplace Version API")
            .Produces<ApiResponse<PackageVersionDto>>();
    }
}
