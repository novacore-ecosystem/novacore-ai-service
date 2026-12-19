using NovaCore.AI.Application.Common.Context;
using NovaCore.AI.Application.Features.Context.Commands.RenameFile;
using NovaCore.AI.Application.Features.Context.DTOs;

namespace NovaCore.AI.API.Endpoints.ContextFiles.Admin;

public sealed record RenameFileRequest(string Name);

public sealed class RenameFileEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Rename File API",
        "",
        "## User story",
        "As a context manager, I rename a file.",
        "",
        "## Notes",
        "- Names cannot contain `/` or `\\` and must be unique in the folder.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPut("/admin/context/files/{id:guid}/name", async (
            [FromRoute] Guid id,
            [FromBody] RenameFileRequest request,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var command = new RenameFileCommand(id, request.Name);
            var file = await sender.Send(command, ct);
            return ApiResponse<FileDto>.Ok(FileDto.From(file));
        })
        .WithTags("ContextFiles (Admin)")
        .RequirePermissions(AiPermissions.Context.Manage)
        .WithSummary("AI_RenameFile")
        .WithDisplayName("Rename File API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<FileDto>>();
    }
}
