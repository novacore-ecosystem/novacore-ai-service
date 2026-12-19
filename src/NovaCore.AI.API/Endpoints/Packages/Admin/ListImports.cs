using NovaCore.AI.Application.Features.Marketplace.DTOs;
using NovaCore.AI.Application.Features.Packages.DTOs;
using NovaCore.AI.Application.Features.Packages.Queries.ListImports;

namespace NovaCore.AI.API.Endpoints.Packages.Admin;

public sealed class ListImportsEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# List Package Imports API",
        "",
        "## User story",
        "As a context manager, I see which package versions were imported into my tenant.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapGet("/admin/packages/imports", async (
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var query = new ListImportsQuery();
            var items = await sender.Send(query, ct);
            return ApiResponse<List<PackageImportDto>>.Ok([.. items.Select(PackageImportDto.From)]);
        })
        .WithTags("Packages (Admin)")
        .RequirePermissions(AiPermissions.Package.View)
        .WithSummary("AI_ListImports")
        .WithDisplayName("List Package Imports API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<List<PackageImportDto>>>();
    }
}
