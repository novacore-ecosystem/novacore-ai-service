using NovaCore.AI.Application.Context;
using NovaCore.AI.Application.Context.Dtos;

namespace NovaCore.AI.API.Endpoints.ContextFiles.Admin;

public sealed record RequestUploadRequest(
    Guid? FolderId,
    Guid? FileId,
    string Name,
    string ContentType,
    long Size);

public sealed class RequestUploadUrlEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Request Upload URL API",
        "",
        "## User story",
        "As a context manager, I get a signed URL to upload a new file or a new version.",
        "",
        "## Notes",
        "- Step 1 of 2: PUT the bytes to the URL with the returned headers, then call confirm.",
        "- Send `fileId` to add a version to an existing file, otherwise a file is created in `folderId`.",
        "- Optional header `Idempotency-Key` makes a repeated request return the same upload.",
        "",
        "## Values",
        "- `contentType`: text types such as `text/markdown`, `text/plain`, `application/json`; others are rejected",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPost("/admin/context/files/upload-url", async (
            [FromBody] RequestUploadRequest request,
            [FromHeader(Name = "Idempotency-Key")] string? idempotencyKey,
            [FromServices] ContextFileService service,
            CancellationToken ct = default) =>
        {
            var input = new UploadInput(
                request.FolderId,
                request.FileId,
                request.Name,
                request.ContentType,
                request.Size,
                idempotencyKey);
            var ticket = await service.RequestUploadAsync(input, ct);
            return ApiResponse<UploadTicketDto>.Ok(ticket);
        })
        .WithTags("ContextFiles (Admin)")
        .RequirePermissions(AiPermissions.Context.Manage)
        .WithSummary("AI_RequestUploadUrl")
        .WithDisplayName("Request Upload URL API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<UploadTicketDto>>();
    }
}
