using NovaCore.AI.Application.Features.Marketplace.DTOs;
using NovaCore.AI.Application.Features.Packages.Commands.PublishPackage;
using NovaCore.AI.Application.Features.Packages.DTOs;

namespace NovaCore.AI.API.Endpoints.Packages.Admin;

public sealed record PublishRequest(
    string Version,
    string? Notes);

public sealed class PublishPackageEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Publish Package API",
        "",
        "## User story",
        "As a publisher, I publish the draft as a new immutable version.",
        "",
        "## Notes",
        "- `version` is `major.minor.patch` and must be greater than the latest published one.",
        "- The files are copied into the marketplace; later edits to the originals never change the version.",
        "- Repeating a publish with the same content returns the same version; different content for a published version is 409.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPost("/admin/packages/drafts/{id:guid}/publish", async (
            [FromRoute] Guid id,
            [FromBody] PublishRequest request,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var command = new PublishPackageCommand(
                id,
                request.Version,
                request.Notes);
            var item = await sender.Send(command, ct);
            return ApiResponse<PackageVersionDto>.Ok(PackageVersionDto.From(item, true));
        })
        .WithTags("Packages (Admin)")
        .RequirePermissions(AiPermissions.Package.Publish)
        .WithSummary("AI_PublishPackage")
        .WithDisplayName("Publish Package API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<PackageVersionDto>>();
    }
}
