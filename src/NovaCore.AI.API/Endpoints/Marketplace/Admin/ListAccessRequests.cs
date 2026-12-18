using NovaCore.AI.Application.Packages;
using NovaCore.AI.Domain.Marketplace;

namespace NovaCore.AI.API.Endpoints.Marketplace.Admin;

public sealed class ListAccessRequestsEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# List Access Requests API",
        "",
        "## User story",
        "As a tenant admin, I list requests I sent or received.",
        "",
        "## Notes",
        "- `incoming` true lists requests for my packages.",
        "",
        "## Values",
        "- `status`: `Pending` | `Approved` | `Rejected` | `Cancelled`",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapGet("/admin/marketplace/access-requests", async (
            [FromQuery] bool? incoming,
            [FromQuery] AccessRequestStatus? status,
            [FromQuery] int? page,
            [FromQuery] int? pageSize,
            [FromServices] AccessRequestService service,
            CancellationToken ct = default) =>
        {
            var isIncoming = incoming ?? false;
            var result = await service.ListAsync(isIncoming, status, page ?? 1, pageSize ?? 20, ct);
            var items = result.Items.Select(x => AccessRequestDto.From(x, isIncoming ? x.PublisherTenantId : string.Empty)).ToList();
            return ApiResponse<PaginatedResult<AccessRequestDto>>.Ok(
                PaginatedResult<AccessRequestDto>.Create(
                    items,
                    result.PageNumber,
                    result.PageSize,
                    result.TotalCount));
        })
        .WithTags("Marketplace (Admin)")
        .RequirePermissions(AiPermissions.Marketplace.Share)
        .WithSummary("AI_ListAccessRequests")
        .WithDisplayName("List Access Requests API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<PaginatedResult<AccessRequestDto>>>();
    }
}
