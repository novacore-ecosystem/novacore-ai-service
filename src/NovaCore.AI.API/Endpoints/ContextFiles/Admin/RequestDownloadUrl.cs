using NovaCore.AI.Application.Context;
using NovaCore.AI.Application.Context.Dtos;

namespace NovaCore.AI.API.Endpoints.ContextFiles.Admin;

public sealed class RequestDownloadUrlEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Request Download URL API",
        "",
        "## User story",
        "As a context manager, I get a short-lived link to download a file.",
        "",
        "## Notes",
        "- Without `version` the current version is used. The permanent storage key is never returned.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapGet("/admin/context/files/{id:guid}/download-url", async (
            [FromRoute] Guid id,
            [FromQuery] int? version,
            [FromServices] ContextFileService service,
            CancellationToken ct = default) =>
        {
            var ticket = await service.RequestDownloadAsync(id, version, ct);
            return ApiResponse<DownloadTicketDto>.Ok(ticket);
        })
        .WithTags("ContextFiles (Admin)")
        .RequirePermissions(AiPermissions.Context.View)
        .WithSummary("AI_RequestDownloadUrl")
        .WithDisplayName("Request Download URL API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<DownloadTicketDto>>();
    }
}
