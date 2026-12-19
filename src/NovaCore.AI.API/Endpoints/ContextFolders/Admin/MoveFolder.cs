using NovaCore.AI.Application.Common.Context;
using NovaCore.AI.Application.Features.Context.Commands.MoveFolder;
using NovaCore.AI.Application.Features.Context.DTOs;

namespace NovaCore.AI.API.Endpoints.ContextFolders.Admin;

public sealed record MoveRequest(Guid? TargetFolderId);

public sealed class MoveFolderEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Move Folder API",
        "",
        "## User story",
        "As a context manager, I move a folder under another folder.",
        "",
        "## Notes",
        "- A folder cannot move into itself or its descendants.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPut("/admin/context/folders/{id:guid}/parent", async (
            [FromRoute] Guid id,
            [FromBody] MoveRequest request,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var command = new MoveFolderCommand(id, request.TargetFolderId);
            var folder = await sender.Send(command, ct);
            return ApiResponse<FolderDto>.Ok(FolderDto.From(folder));
        })
        .WithTags("ContextFolders (Admin)")
        .RequirePermissions(AiPermissions.Context.Manage)
        .WithSummary("AI_MoveFolder")
        .WithDisplayName("Move Folder API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<FolderDto>>();
    }
}
