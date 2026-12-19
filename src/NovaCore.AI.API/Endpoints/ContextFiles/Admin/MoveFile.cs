using NovaCore.AI.Application.Common.Context;
using NovaCore.AI.Application.Features.Context.Commands.MoveFile;
using NovaCore.AI.Application.Features.Context.DTOs;

namespace NovaCore.AI.API.Endpoints.ContextFiles.Admin;

public sealed record MoveFileRequest(Guid? TargetFolderId);

public sealed class MoveFileEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Move File API",
        "",
        "## User story",
        "As a context manager, I move a file to another folder.",
        "",
        "## Notes",
        "- Omit `targetFolderId` for the top level. The name must be free in the target.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPut("/admin/context/files/{id:guid}/folder", async (
            [FromRoute] Guid id,
            [FromBody] MoveFileRequest request,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var command = new MoveFileCommand(id, request.TargetFolderId);
            var file = await sender.Send(command, ct);
            return ApiResponse<FileDto>.Ok(FileDto.From(file));
        })
        .WithTags("ContextFiles (Admin)")
        .RequirePermissions(AiPermissions.Context.Manage)
        .WithSummary("AI_MoveFile")
        .WithDisplayName("Move File API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<FileDto>>();
    }
}
