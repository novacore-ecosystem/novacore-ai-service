using NovaCore.AI.Application.Packages;

namespace NovaCore.AI.API.Endpoints.Packages.Admin;

public sealed class UpdatePackageDraftEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app
            .MapPut(
                "/admin/packages/drafts/{id:guid}",
                async (
                    [FromRoute] Guid id,
                    [FromBody] PackageDraftRequest request,
                    [FromServices] PackageDraftService service,
                    CancellationToken ct = default) =>
                {
                    var item = await service.UpdateAsync(id, request.ToInput(), ct);
                    return ApiResponse<PackageDraftDto>.Ok(PackageDraftDto.From(item));
                })
            .WithTags("Packages (Admin)")
            .RequirePermissions(AiPermissions.Package.Manage)
            .WithSummary("AI_UpdatePackageDraft")
            .WithDisplayName("Update Package Draft API")
            .Produces<ApiResponse<PackageDraftDto>>();
    }
}
