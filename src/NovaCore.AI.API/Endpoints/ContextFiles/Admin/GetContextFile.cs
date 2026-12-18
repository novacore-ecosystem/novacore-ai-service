using NovaCore.AI.Application.Context;
using NovaCore.AI.Application.Context.Dtos;

namespace NovaCore.AI.API.Endpoints.ContextFiles.Admin;

public sealed class GetContextFileEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Get Context File API",
        "",
        "## User story",
        "As a context manager, I read the details of one file.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapGet("/admin/context/files/{id:guid}", async (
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
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<FileDto>>();
    }
}
