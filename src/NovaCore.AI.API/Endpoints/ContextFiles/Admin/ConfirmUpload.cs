using NovaCore.AI.Application.Context;
using NovaCore.AI.Application.Context.Dtos;

namespace NovaCore.AI.API.Endpoints.ContextFiles.Admin;

public sealed class ConfirmUploadEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app
            .MapPost(
                "/admin/context/files/{id:guid}/versions/{versionNo:int}/confirm",
                async (
                    [FromRoute] Guid id,
                    [FromRoute] int versionNo,
                    [FromServices] ContextFileService service,
                    CancellationToken ct = default) =>
                {
                    var file = await service.ConfirmUploadAsync(id, versionNo, ct);
                    return ApiResponse<FileDto>.Ok(FileDto.From(file));
                })
            .WithTags("ContextFiles (Admin)")
            .RequirePermissions(AiPermissions.Context.Manage)
            .WithSummary("AI_ConfirmUpload")
            .WithDisplayName("Confirm Upload API")
            .Produces<ApiResponse<FileDto>>();
    }
}
