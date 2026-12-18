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
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app
            .MapPost(
                "/admin/context/files/upload-url",
                async (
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
            .Produces<ApiResponse<UploadTicketDto>>();
    }
}
