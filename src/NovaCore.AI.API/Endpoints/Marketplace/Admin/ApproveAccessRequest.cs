using NovaCore.AI.Application.Packages;

namespace NovaCore.AI.API.Endpoints.Marketplace.Admin;

public sealed record DecisionRequest(string? Note);

public sealed class ApproveAccessRequestEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Approve Access Request API",
        "",
        "## User story",
        "As a publisher, I allow a tenant to import my package.",
        "",
        "## Notes",
        "- Only the publisher tenant can approve. Access covers every published version.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPost("/admin/marketplace/access-requests/{id:guid}/approve", async (
            [FromRoute] Guid id,
            [FromBody] DecisionRequest request,
            [FromServices] AccessRequestService service,
            CancellationToken ct = default) =>
        {
            var item = await service.ApproveAsync(id, request.Note, ct);
            return ApiResponse<AccessRequestDto>.Ok(AccessRequestDto.From(item, item.PublisherTenantId));
        })
        .WithTags("Marketplace (Admin)")
        .RequirePermissions(AiPermissions.Marketplace.Share)
        .WithSummary("AI_ApproveAccessRequest")
        .WithDisplayName("Approve Access Request API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<AccessRequestDto>>();
    }
}
