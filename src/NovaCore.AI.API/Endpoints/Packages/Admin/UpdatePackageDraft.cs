using NovaCore.AI.Application.Features.Marketplace.DTOs;
using NovaCore.AI.Application.Features.Packages.Commands.UpdatePackageDraft;
using NovaCore.AI.Application.Features.Packages.DTOs;

namespace NovaCore.AI.API.Endpoints.Packages.Admin;

public sealed class UpdatePackageDraftEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Update Package Draft API",
        "",
        "## User story",
        "As a publisher, I change the details or files of a draft.",
        "",
        "## Notes",
        "- Published versions are not affected.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPut("/admin/packages/drafts/{id:guid}", async (
            [FromRoute] Guid id,
            [FromBody] PackageDraftRequest request,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var command = new UpdatePackageDraftCommand(id, request.ToInput());
            var item = await sender.Send(command, ct);
            return ApiResponse<PackageDraftDto>.Ok(PackageDraftDto.From(item));
        })
        .WithTags("Packages (Admin)")
        .RequirePermissions(AiPermissions.Package.Manage)
        .WithSummary("AI_UpdatePackageDraft")
        .WithDisplayName("Update Package Draft API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<PackageDraftDto>>();
    }
}
