using NovaCore.AI.Application.Context;
using NovaCore.AI.Application.Context.Dtos;

namespace NovaCore.AI.API.Endpoints.ContextFiles.Admin;

public sealed class GetContextFileEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app
            .MapGet(
                "/admin/context/files/{id:guid}",
                async (
                    [FromRoute] Guid id,
                    [FromServices] ContextFileService service,
                    CancellationToken ct = default) =>
                {
                    var file = await service.GetAsync(id, ct);
                    return ApiResponse<FileDto>.Ok(FileDto.From(file));
                })
            .WithTags("ContextFiles (Admin)")
            .RequirePermissions(AiPermissions.Context.View)
            .WithSummary("AI_GetContextFile")
            .WithDisplayName("Get Context File API")
            .Produces<ApiResponse<FileDto>>();
    }
}
