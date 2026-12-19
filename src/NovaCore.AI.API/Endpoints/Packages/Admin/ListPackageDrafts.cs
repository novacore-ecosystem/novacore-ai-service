using NovaCore.AI.Application.Features.Marketplace.DTOs;
using NovaCore.AI.Application.Features.Packages.DTOs;
using NovaCore.AI.Application.Features.Packages.Queries.ListPackageDrafts;

namespace NovaCore.AI.API.Endpoints.Packages.Admin;

public sealed class ListPackageDraftsEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# List Package Drafts API",
        "",
        "## User story",
        "As a publisher, I list my drafts.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapGet("/admin/packages/drafts", async (
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var query = new ListPackageDraftsQuery();
            var items = await sender.Send(query, ct);
            return ApiResponse<List<PackageDraftDto>>.Ok([.. items.Select(PackageDraftDto.From)]);
        })
        .WithTags("Packages (Admin)")
        .RequirePermissions(AiPermissions.Package.View)
        .WithSummary("AI_ListPackageDrafts")
        .WithDisplayName("List Package Drafts API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<List<PackageDraftDto>>>();
    }
}
