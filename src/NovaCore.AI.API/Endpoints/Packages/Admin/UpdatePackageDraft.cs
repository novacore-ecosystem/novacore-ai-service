using NovaCore.AI.Application.Packages;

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
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<PackageDraftDto>>();
    }
}
