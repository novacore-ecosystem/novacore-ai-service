using NovaCore.AI.Application.Packages;

namespace NovaCore.AI.API.Endpoints.Packages.Admin;

public sealed class GetPackageDraftEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Get Package Draft API",
        "",
        "## User story",
        "As a publisher, I read one draft.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapGet("/admin/packages/drafts/{id:guid}", async (
            [FromRoute] Guid id,
            [FromServices] PackageDraftService service,
            CancellationToken ct = default) =>
        {
            var item = await service.GetAsync(id, ct);
            return ApiResponse<PackageDraftDto>.Ok(PackageDraftDto.From(item));
        })
        .WithTags("Packages (Admin)")
        .RequirePermissions(AiPermissions.Package.View)
        .WithSummary("AI_GetPackageDraft")
        .WithDisplayName("Get Package Draft API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<PackageDraftDto>>();
    }
}
