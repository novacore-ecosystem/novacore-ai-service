using NovaCore.AI.Application.Context;
using NovaCore.AI.Application.Context.Dtos;

namespace NovaCore.AI.API.Endpoints.ContextFiles.Admin;

public sealed record RenameFileRequest(string Name);

public sealed class RenameFileEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app
            .MapPut(
                "/admin/context/files/{id:guid}/name",
                async (
                    [FromRoute] Guid id,
                    [FromBody] RenameFileRequest request,
                    [FromServices] ContextFileService service,
                    CancellationToken ct = default) =>
                {
                    var file = await service.RenameAsync(id, request.Name, ct);
                    return ApiResponse<FileDto>.Ok(FileDto.From(file));
                })
            .WithTags("ContextFiles (Admin)")
            .RequirePermissions(AiPermissions.Context.Manage)
            .WithSummary("AI_RenameFile")
            .WithDisplayName("Rename File API")
            .Produces<ApiResponse<FileDto>>();
    }
}
