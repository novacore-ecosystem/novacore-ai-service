using NovaCore.AI.Application.Packages;

namespace NovaCore.AI.API.Endpoints.Packages.Admin;

public sealed class ListPackageDraftsEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app
            .MapGet(
                "/admin/packages/drafts",
                async (
                    [FromServices] PackageDraftService service,
                    CancellationToken ct = default) =>
                {
                    var items = await service.ListAsync(ct);
                    return ApiResponse<List<PackageDraftDto>>.Ok([.. items.Select(PackageDraftDto.From)]);
                })
            .WithTags("Packages (Admin)")
            .RequirePermissions(AiPermissions.Package.View)
            .WithSummary("AI_ListPackageDrafts")
            .WithDisplayName("List Package Drafts API")
            .Produces<ApiResponse<List<PackageDraftDto>>>();
    }
}
