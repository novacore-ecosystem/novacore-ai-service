using NovaCore.AI.Application.Context;
using NovaCore.AI.Application.Context.Dtos;

namespace NovaCore.AI.API.Endpoints.ContextFolders.Admin;

public sealed record MoveRequest(Guid? TargetFolderId);

public sealed class MoveFolderEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app
            .MapPut(
                "/admin/context/folders/{id:guid}/parent",
                async (
                    [FromRoute] Guid id,
                    [FromBody] MoveRequest request,
                    [FromServices] ContextFolderService service,
                    CancellationToken ct = default) =>
                {
                    var folder = await service.MoveAsync(id, request.TargetFolderId, ct);
                    return ApiResponse<FolderDto>.Ok(FolderDto.From(folder));
                })
            .WithTags("ContextFolders (Admin)")
            .RequirePermissions(AiPermissions.Context.Manage)
            .WithSummary("AI_MoveFolder")
            .WithDisplayName("Move Folder API")
            .Produces<ApiResponse<FolderDto>>();
    }
}
