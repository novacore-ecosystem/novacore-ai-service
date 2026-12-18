using NovaCore.AI.Application.Packages;
using NovaCore.AI.Domain.Marketplace;

namespace NovaCore.AI.API.Endpoints.Packages.Admin;

public sealed class RelistPackageEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Relist Package API",
        "",
        "## User story",
        "As a publisher, I show a withdrawn package again.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPost("/admin/packages/{id:guid}/relist", async (
            [FromRoute] Guid id,
            [FromServices] MarketplaceService service,
            CancellationToken ct = default) =>
        {
            await service.SetStatusAsync(id, PackageStatus.Active, ct);
            return ApiResponse<bool>.Ok(true);
        })
        .WithTags("Packages (Admin)")
        .RequirePermissions(AiPermissions.Package.Manage)
        .WithSummary("AI_RelistPackage")
        .WithDisplayName("Relist Package API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<bool>>();
    }
}
