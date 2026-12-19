using NovaCore.AI.Application.Features.Marketplace.DTOs;
using NovaCore.AI.Application.Features.Packages.Commands.ImportPackage;
using NovaCore.AI.Application.Features.Packages.DTOs;

namespace NovaCore.AI.API.Endpoints.Packages.Admin;

public sealed class ImportPackageEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Import Package API",
        "",
        "## User story",
        "As a tenant admin, I clone a package version into my own context.",
        "",
        "## Notes",
        "- Needs an approved access request. Files are copied into a new folder of my tenant and then belong to me; nothing is activated automatically.",
        "- Repeating the call for the same package and version returns the first import.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPost("/admin/packages/{id:guid}/versions/{version}/import", async (
            [FromRoute] Guid id,
            [FromRoute] string version,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var command = new ImportPackageCommand(id, version);
            var item = await sender.Send(command, ct);
            return ApiResponse<PackageImportDto>.Ok(PackageImportDto.From(item));
        })
        .WithTags("Packages (Admin)")
        .RequirePermissions(AiPermissions.Package.Manage)
        .WithSummary("AI_ImportPackage")
        .WithDisplayName("Import Package API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<PackageImportDto>>();
    }
}
