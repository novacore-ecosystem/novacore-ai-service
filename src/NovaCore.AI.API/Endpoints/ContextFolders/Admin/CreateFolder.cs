using NovaCore.AI.Application.Common.Context;
using NovaCore.AI.Application.Features.Context.Commands.CreateFolder;
using NovaCore.AI.Application.Features.Context.DTOs;

namespace NovaCore.AI.API.Endpoints.ContextFolders.Admin;

public sealed record CreateFolderRequest(
    Guid? ParentId,
    string Name);

public sealed class CreateFolderEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Create Folder API",
        "",
        "## User story",
        "As a context manager, I create a folder.",
        "",
        "## Notes",
        "- Names are unique among siblings.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPost("/admin/context/folders", async (
            [FromBody] CreateFolderRequest request,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var command = new CreateFolderCommand(request.ParentId, request.Name);
            var folder = await sender.Send(command, ct);
            return ApiResponse<FolderDto>.Ok(FolderDto.From(folder));
        })
        .WithTags("ContextFolders (Admin)")
        .RequirePermissions(AiPermissions.Context.Manage)
        .WithSummary("AI_CreateFolder")
        .WithDisplayName("Create Folder API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<FolderDto>>();
    }
}
