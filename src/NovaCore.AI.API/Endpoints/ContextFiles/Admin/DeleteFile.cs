using NovaCore.AI.Application.Context;
using NovaCore.AI.Application.Context.Dtos;

namespace NovaCore.AI.API.Endpoints.ContextFiles.Admin;

public sealed class DeleteFileEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Delete File API",
        "",
        "## User story",
        "As a context manager, I delete a file.",
        "",
        "## Notes",
        "- Soft delete; the content is purged after a retention period.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapDelete("/admin/context/files/{id:guid}", async (
            [FromRoute] Guid id,
            [FromServices] ContextFileService service,
            CancellationToken ct = default) =>
        {
            await service.DeleteAsync(id, ct);
            return ApiResponse<bool>.Ok(true);
        })
        .WithTags("ContextFiles (Admin)")
        .RequirePermissions(AiPermissions.Context.Manage)
        .WithSummary("AI_DeleteFile")
        .WithDisplayName("Delete File API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<bool>>();
    }
}
