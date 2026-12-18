using NovaCore.AI.Application.Packages;

namespace NovaCore.AI.API.Endpoints.Packages.Admin;

public sealed class DeletePackageDraftEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app
            .MapDelete(
                "/admin/packages/drafts/{id:guid}",
                async (
                    [FromRoute] Guid id,
                    [FromServices] PackageDraftService service,
                    CancellationToken ct = default) =>
                {
                    await service.DeleteAsync(id, ct);
                    return ApiResponse<bool>.Ok(true);
                })
            .WithTags("Packages (Admin)")
            .RequirePermissions(AiPermissions.Package.Manage)
            .WithSummary("AI_DeletePackageDraft")
            .WithDisplayName("Delete Package Draft API")
            .Produces<ApiResponse<bool>>();
    }
}
