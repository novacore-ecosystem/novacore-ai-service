using NovaCore.AI.Application.Common.Context;
using NovaCore.AI.Application.Features.Context.Commands.ClassifyFile;
using NovaCore.AI.Application.Features.Context.DTOs;

namespace NovaCore.AI.API.Endpoints.ContextFiles.Admin;

public sealed record ClassifyFileRequest(
    string? Category,
    List<string>? Tags);

public sealed class ClassifyFileEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Classify File API",
        "",
        "## User story",
        "As a context manager, I set category and tags of a file so rules can select it.",
        "",
        "## Notes",
        "- Replaces both values. Tags are lower cased, at most 20, each up to 50 characters.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPut("/admin/context/files/{id:guid}/classification", async (
            [FromRoute] Guid id,
            [FromBody] ClassifyFileRequest request,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var command = new ClassifyFileCommand(
                id,
                request.Category,
                request.Tags);
            var file = await sender.Send(command, ct);
            return ApiResponse<FileDto>.Ok(FileDto.From(file));
        })
        .WithTags("ContextFiles (Admin)")
        .RequirePermissions(AiPermissions.Context.Manage)
        .WithSummary("AI_ClassifyFile")
        .WithDisplayName("Classify File API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<FileDto>>();
    }
}
