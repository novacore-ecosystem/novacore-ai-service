using NovaCore.AI.Application.Context;
using NovaCore.AI.Application.Context.Dtos;

namespace NovaCore.AI.API.Endpoints.ContextFiles.Admin;

public sealed record ClassifyFileRequest(
    string? Category,
    List<string>? Tags);

public sealed class ClassifyFileEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app
            .MapPut(
                "/admin/context/files/{id:guid}/classification",
                async (
                    [FromRoute] Guid id,
                    [FromBody] ClassifyFileRequest request,
                    [FromServices] ContextFileService service,
                    CancellationToken ct = default) =>
                {
                    var file = await service.ClassifyAsync(id, request.Category, request.Tags, ct);
                    return ApiResponse<FileDto>.Ok(FileDto.From(file));
                })
            .WithTags("ContextFiles (Admin)")
            .RequirePermissions(AiPermissions.Context.Manage)
            .WithSummary("AI_ClassifyFile")
            .WithDisplayName("Classify File API")
            .Produces<ApiResponse<FileDto>>();
    }
}
