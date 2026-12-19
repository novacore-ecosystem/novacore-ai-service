using NovaCore.AI.Application.Features.Marketplace.DTOs;
using NovaCore.AI.Application.Features.Packages.Commands.CreatePackageDraft;
using NovaCore.AI.Application.Features.Packages.DTOs;

namespace NovaCore.AI.API.Endpoints.Packages.Admin;

public sealed record PackageDraftRequest(
    string Name,
    string? Description,
    string? Category,
    List<string>? Tags,
    string? CoverUrl,
    string PublisherName,
    List<Guid> FileIds)
{
    public PackageDraftInput ToInput()
        => new(
            Name,
            Description,
            Category,
            Tags,
            CoverUrl,
            PublisherName,
            FileIds);
}

public sealed class CreatePackageDraftEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Create Package Draft API",
        "",
        "## User story",
        "As a publisher, I start a package from files of my context.",
        "",
        "## Notes",
        "- Files must be active and have content. At most 200 files. `coverUrl` must be https.",
        "- A draft stays private until published.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPost("/admin/packages/drafts", async (
            [FromBody] PackageDraftRequest request,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var command = new CreatePackageDraftCommand(request.ToInput());
            var item = await sender.Send(command, ct);
            return ApiResponse<PackageDraftDto>.Ok(PackageDraftDto.From(item));
        })
        .WithTags("Packages (Admin)")
        .RequirePermissions(AiPermissions.Package.Manage)
        .WithSummary("AI_CreatePackageDraft")
        .WithDisplayName("Create Package Draft API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<PackageDraftDto>>();
    }
}
