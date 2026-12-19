using NovaCore.AI.Application.Features.Marketplace.Commands.CancelAccessRequest;
using NovaCore.AI.Application.Features.Marketplace.DTOs;
using NovaCore.AI.Application.Features.Packages.DTOs;

namespace NovaCore.AI.API.Endpoints.Marketplace.Admin;

public sealed class CancelAccessRequestEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Cancel Access Request API",
        "",
        "## User story",
        "As a requester, I withdraw a request that is still pending.",
        "",
        "## Notes",
        "- Only the requester can cancel.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPost("/admin/marketplace/access-requests/{id:guid}/cancel", async (
            [FromRoute] Guid id,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var command = new CancelAccessRequestCommand(id);
            var item = await sender.Send(command, ct);
            return ApiResponse<AccessRequestDto>.Ok(AccessRequestDto.From(item, string.Empty));
        })
        .WithTags("Marketplace (Admin)")
        .RequirePermissions(AiPermissions.Marketplace.Share)
        .WithSummary("AI_CancelAccessRequest")
        .WithDisplayName("Cancel Access Request API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<AccessRequestDto>>();
    }
}
