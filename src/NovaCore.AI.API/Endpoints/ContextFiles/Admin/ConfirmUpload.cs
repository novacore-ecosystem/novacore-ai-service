using NovaCore.AI.Application.Common.Context;
using NovaCore.AI.Application.Features.Context.Commands.ConfirmUpload;
using NovaCore.AI.Application.Features.Context.DTOs;

namespace NovaCore.AI.API.Endpoints.ContextFiles.Admin;

public sealed class ConfirmUploadEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Confirm Upload API",
        "",
        "## User story",
        "As a context manager, I confirm that the upload finished so the version becomes current.",
        "",
        "## Notes",
        "- The server checks that the object exists and its size is valid. Repeating the call is safe.",
        "- Fails with 409 when the upload URL expired; request a new one.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPost("/admin/context/files/{id:guid}/versions/{versionNo:int}/confirm", async (
            [FromRoute] Guid id,
            [FromRoute] int versionNo,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var command = new ConfirmUploadCommand(id, versionNo);
            var file = await sender.Send(command, ct);
            return ApiResponse<FileDto>.Ok(FileDto.From(file));
        })
        .WithTags("ContextFiles (Admin)")
        .RequirePermissions(AiPermissions.Context.Manage)
        .WithSummary("AI_ConfirmUpload")
        .WithDisplayName("Confirm Upload API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<FileDto>>();
    }
}
