using NovaCore.AI.Application.Common.Context;
using NovaCore.AI.Application.Features.Context.DTOs;
using NovaCore.AI.Application.Features.Context.Queries.GetFile;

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
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var query = new GetFileQuery(id);
            var file = await sender.Send(query, ct);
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
