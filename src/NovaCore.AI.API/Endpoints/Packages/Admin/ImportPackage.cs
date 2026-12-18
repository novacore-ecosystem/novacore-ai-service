using NovaCore.AI.Application.Packages;

namespace NovaCore.AI.API.Endpoints.Packages.Admin;

public sealed class ImportPackageEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app
            .MapPost(
                "/admin/packages/{id:guid}/versions/{version}/import",
                async (
                    [FromRoute] Guid id,
                    [FromRoute] string version,
                    [FromServices] PackageImportService service,
                    CancellationToken ct = default) =>
                {
                    var item = await service.ImportAsync(id, version, ct);
                    return ApiResponse<PackageImportDto>.Ok(PackageImportDto.From(item));
                })
            .WithTags("Packages (Admin)")
            .RequirePermissions(AiPermissions.Package.Manage)
            .WithSummary("AI_ImportPackage")
            .WithDisplayName("Import Package API")
            .Produces<ApiResponse<PackageImportDto>>();
    }
}
