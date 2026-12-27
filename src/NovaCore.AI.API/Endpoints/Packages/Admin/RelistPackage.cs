using NovaCore.AI.Application.Features.Marketplace.DTOs;
using NovaCore.AI.Application.Features.Packages.Commands.SetPackageStatus;
using NovaCore.AI.Application.Features.Packages.DTOs;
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
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var command = new SetPackageStatusCommand(id, PackageStatus.Active);
            await sender.Send(command, ct);
            return ApiResponse<bool>.Ok(true);
        })
        .WithTags("Packages (Admin)")
        .RequirePermissions(AiPermissions.Package.Publish)
        .WithSummary("AI_RelistPackage")
        .WithDisplayName("Relist Package API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<bool>>();
    }
}
