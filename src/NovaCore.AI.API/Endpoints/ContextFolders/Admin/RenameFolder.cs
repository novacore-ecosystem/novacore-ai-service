using NovaCore.AI.Application.Context;
using NovaCore.AI.Application.Context.Dtos;

namespace NovaCore.AI.API.Endpoints.ContextFolders.Admin;

public sealed record RenameRequest(string Name);

public sealed class RenameFolderEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app
            .MapPut(
                "/admin/context/folders/{id:guid}/name",
                async (
                    [FromRoute] Guid id,
                    [FromBody] RenameRequest request,
                    [FromServices] ContextFolderService service,
                    CancellationToken ct = default) =>
                {
                    var folder = await service.RenameAsync(id, request.Name, ct);
                    return ApiResponse<FolderDto>.Ok(FolderDto.From(folder));
                })
            .WithTags("ContextFolders (Admin)")
            .RequirePermissions(AiPermissions.Context.Manage)
            .WithSummary("AI_RenameFolder")
            .WithDisplayName("Rename Folder API")
            .Produces<ApiResponse<FolderDto>>();
    }
}
