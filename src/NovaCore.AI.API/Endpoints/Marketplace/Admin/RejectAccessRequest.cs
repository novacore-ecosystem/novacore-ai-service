using NovaCore.AI.Application.Packages;

namespace NovaCore.AI.API.Endpoints.Marketplace.Admin;

public sealed class RejectAccessRequestEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Reject Access Request API",
        "",
        "## User story",
        "As a publisher, I refuse a request.",
        "",
        "## Notes",
        "- Only the publisher tenant can reject. A reason can be given in `note`.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPost("/admin/marketplace/access-requests/{id:guid}/reject", async (
            [FromRoute] Guid id,
            [FromBody] DecisionRequest request,
            [FromServices] AccessRequestService service,
            CancellationToken ct = default) =>
        {
            var item = await service.RejectAsync(id, request.Note, ct);
            return ApiResponse<AccessRequestDto>.Ok(AccessRequestDto.From(item, item.PublisherTenantId));
        })
        .WithTags("Marketplace (Admin)")
        .RequirePermissions(AiPermissions.Marketplace.Share)
        .WithSummary("AI_RejectAccessRequest")
        .WithDisplayName("Reject Access Request API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<AccessRequestDto>>();
    }
}
