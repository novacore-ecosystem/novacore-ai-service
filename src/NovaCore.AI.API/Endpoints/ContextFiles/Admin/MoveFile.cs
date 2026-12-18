using NovaCore.AI.Application.Context;
using NovaCore.AI.Application.Context.Dtos;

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
            [FromServices] ContextFileService service,
            CancellationToken ct = default) =>
        {
            var file = await service.MoveAsync(id, request.TargetFolderId, ct);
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
