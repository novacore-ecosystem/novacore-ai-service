using NovaCore.AI.Application.Context;
using NovaCore.AI.Application.Context.Dtos;

namespace NovaCore.AI.API.Endpoints.ContextFolders.Admin;

public sealed class DeleteFolderEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app
            .MapDelete(
                "/admin/context/folders/{id:guid}",
                async (
                    [FromRoute] Guid id,
                    [FromServices] ContextFolderService service,
                    CancellationToken ct = default) =>
                {
                    await service.DeleteAsync(id, ct);
                    return ApiResponse<bool>.Ok(true);
                })
            .WithTags("ContextFolders (Admin)")
            .RequirePermissions(AiPermissions.Context.Manage)
            .WithSummary("AI_DeleteFolder")
            .WithDisplayName("Delete Folder API")
            .Produces<ApiResponse<bool>>();
    }
}
