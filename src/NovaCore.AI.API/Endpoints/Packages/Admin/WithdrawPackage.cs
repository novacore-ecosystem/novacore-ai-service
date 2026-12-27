using NovaCore.AI.Application.Features.Marketplace.DTOs;
using NovaCore.AI.Application.Features.Packages.Commands.SetPackageStatus;
using NovaCore.AI.Application.Features.Packages.DTOs;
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
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var command = new SetPackageStatusCommand(id, PackageStatus.Withdrawn);
            await sender.Send(command, ct);
            return ApiResponse<bool>.Ok(true);
        })
        .WithTags("Packages (Admin)")
        .RequirePermissions(AiPermissions.Package.Publish)
        .WithSummary("AI_WithdrawPackage")
        .WithDisplayName("Withdraw Package API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<bool>>();
    }
}
