using NovaCore.AI.Application.Packages;

namespace NovaCore.AI.API.Endpoints.Packages.Admin;

public sealed class ListImportsEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app
            .MapGet(
                "/admin/packages/imports",
                async (
                    [FromServices] PackageImportService service,
                    CancellationToken ct = default) =>
                {
                    var items = await service.ListAsync(ct);
                    return ApiResponse<List<PackageImportDto>>.Ok([.. items.Select(PackageImportDto.From)]);
                })
            .WithTags("Packages (Admin)")
            .RequirePermissions(AiPermissions.Package.View)
            .WithSummary("AI_ListImports")
            .WithDisplayName("List Package Imports API")
            .Produces<ApiResponse<List<PackageImportDto>>>();
    }
}
