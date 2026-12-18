using NovaCore.AI.Application.Packages;
using NovaCore.AI.Domain.Marketplace;

namespace NovaCore.AI.API.Endpoints.Packages.Admin;

public sealed class WithdrawPackageEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app
            .MapPost(
                "/admin/packages/{id:guid}/withdraw",
                async (
                    [FromRoute] Guid id,
                    [FromServices] MarketplaceService service,
                    CancellationToken ct = default) =>
                {
                    await service.SetStatusAsync(id, PackageStatus.Withdrawn, ct);
                    return ApiResponse<bool>.Ok(true);
                })
            .WithTags("Packages (Admin)")
            .RequirePermissions(AiPermissions.Package.Manage)
            .WithSummary("AI_WithdrawPackage")
            .WithDisplayName("Withdraw Package API")
            .Produces<ApiResponse<bool>>();
    }
}
