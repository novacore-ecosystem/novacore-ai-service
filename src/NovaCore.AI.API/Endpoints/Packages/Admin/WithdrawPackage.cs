using NovaCore.AI.Application.Packages;
using NovaCore.AI.Domain.Marketplace;

namespace NovaCore.AI.API.Endpoints.Packages.Admin;

public sealed class WithdrawPackageEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Withdraw Package API",
        "",
        "## User story",
        "As a publisher, I hide a package from discovery.",
        "",
        "## Notes",
        "- Clones already imported are untouched. New access requests and imports are refused.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPost("/admin/packages/{id:guid}/withdraw", async (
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
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<bool>>();
    }
}
