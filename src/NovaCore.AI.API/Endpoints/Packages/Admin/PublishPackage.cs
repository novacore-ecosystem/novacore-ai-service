using NovaCore.AI.Application.Packages;

namespace NovaCore.AI.API.Endpoints.Packages.Admin;

public sealed record PublishRequest(
    string Version,
    string? Notes);

public sealed class PublishPackageEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app
            .MapPost(
                "/admin/packages/drafts/{id:guid}/publish",
                async (
                    [FromRoute] Guid id,
                    [FromBody] PublishRequest request,
                    [FromServices] PackagePublishService service,
                    CancellationToken ct = default) =>
                {
                    var item = await service.PublishAsync(id, request.Version, request.Notes, ct);
                    return ApiResponse<PackageVersionDto>.Ok(PackageVersionDto.From(item, true));
                })
            .WithTags("Packages (Admin)")
            .RequirePermissions(AiPermissions.Package.Manage)
            .WithSummary("AI_PublishPackage")
            .WithDisplayName("Publish Package API")
            .Produces<ApiResponse<PackageVersionDto>>();
    }
}
