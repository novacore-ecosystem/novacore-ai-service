using NovaCore.AI.Application.Features.Marketplace.Commands.RequestAccess;
using NovaCore.AI.Application.Features.Marketplace.DTOs;
using NovaCore.AI.Application.Features.Packages.DTOs;

namespace NovaCore.AI.API.Endpoints.Marketplace.Admin;

public sealed record AccessRequestBody(
    string RequesterName,
    string? Message);

public sealed class RequestAccessEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Request Access API",
        "",
        "## User story",
        "As a tenant admin, I ask the publisher for access to a package.",
        "",
        "## Notes",
        "- Repeating the call returns the open request. After a rejection a new request can be sent.",
        "- A tenant cannot request its own package.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPost("/admin/marketplace/packages/{id:guid}/access-requests", async (
            [FromRoute] Guid id,
            [FromBody] AccessRequestBody request,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var command = new RequestAccessCommand(
                id,
                request.RequesterName,
                request.Message);
            var item = await sender.Send(command, ct);
            return ApiResponse<AccessRequestDto>.Ok(AccessRequestDto.From(item, string.Empty));
        })
        .WithTags("Marketplace (Admin)")
        .RequirePermissions(AiPermissions.Marketplace.Share)
        .WithSummary("AI_RequestAccess")
        .WithDisplayName("Request Access API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<AccessRequestDto>>();
    }
}
