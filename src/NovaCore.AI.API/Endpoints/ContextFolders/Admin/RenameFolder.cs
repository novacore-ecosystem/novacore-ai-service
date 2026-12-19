using NovaCore.AI.Application.Common.Context;
using NovaCore.AI.Application.Features.Context.Commands.RenameFolder;
using NovaCore.AI.Application.Features.Context.DTOs;

namespace NovaCore.AI.API.Endpoints.ContextFolders.Admin;

public sealed record RenameRequest(string Name);

public sealed class RenameFolderEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Rename Folder API",
        "",
        "## User story",
        "As a context manager, I rename a folder.",
        "",
        "## Notes",
        "- Paths of all descendants are updated.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPut("/admin/context/folders/{id:guid}/name", async (
            [FromRoute] Guid id,
            [FromBody] RenameRequest request,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var command = new RenameFolderCommand(id, request.Name);
            var folder = await sender.Send(command, ct);
            return ApiResponse<FolderDto>.Ok(FolderDto.From(folder));
        })
        .WithTags("ContextFolders (Admin)")
        .RequirePermissions(AiPermissions.Context.Manage)
        .WithSummary("AI_RenameFolder")
        .WithDisplayName("Rename Folder API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<FolderDto>>();
    }
}
