using NovaCore.AI.Application.Features.Marketplace.DTOs;
using NovaCore.AI.Application.Features.Packages.Commands.DeletePackageDraft;
using NovaCore.AI.Application.Features.Packages.DTOs;

namespace NovaCore.AI.API.Endpoints.Packages.Admin;

public sealed class DeletePackageDraftEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Delete Package Draft API",
        "",
        "## User story",
        "As a publisher, I delete a draft.",
        "",
        "## Notes",
        "- Versions already published stay in the marketplace; withdraw the package to hide them.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapDelete("/admin/packages/drafts/{id:guid}", async (
            [FromRoute] Guid id,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var command = new DeletePackageDraftCommand(id);
            await sender.Send(command, ct);
            return ApiResponse<bool>.Ok(true);
        })
        .WithTags("Packages (Admin)")
        .RequirePermissions(AiPermissions.Package.Manage)
        .WithSummary("AI_DeletePackageDraft")
        .WithDisplayName("Delete Package Draft API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<bool>>();
    }
}
