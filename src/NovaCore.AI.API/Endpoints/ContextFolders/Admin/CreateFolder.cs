using NovaCore.AI.Application.Context;
using NovaCore.AI.Application.Context.Dtos;

namespace NovaCore.AI.API.Endpoints.ContextFolders.Admin;

public sealed record CreateFolderRequest(
    Guid? ParentId,
    string Name);

public sealed class CreateFolderEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app
            .MapPost(
                "/admin/context/folders",
                async (
                    [FromBody] CreateFolderRequest request,
                    [FromServices] ContextFolderService service,
                    CancellationToken ct = default) =>
                {
                    var folder = await service.CreateAsync(request.ParentId, request.Name, ct);
                    return ApiResponse<FolderDto>.Ok(FolderDto.From(folder));
                })
            .WithTags("ContextFolders (Admin)")
            .RequirePermissions(AiPermissions.Context.Manage)
            .WithSummary("AI_CreateFolder")
            .WithDisplayName("Create Folder API")
            .Produces<ApiResponse<FolderDto>>();
    }
}
