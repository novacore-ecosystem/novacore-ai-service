using NovaCore.AI.Application.Packages;

namespace NovaCore.AI.API.Endpoints.Marketplace.Admin;

public sealed class CancelAccessRequestEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app
            .MapPost(
                "/admin/marketplace/access-requests/{id:guid}/cancel",
                async (
                    [FromRoute] Guid id,
                    [FromServices] AccessRequestService service,
                    CancellationToken ct = default) =>
                {
                    var item = await service.CancelAsync(id, ct);
                    return ApiResponse<AccessRequestDto>.Ok(AccessRequestDto.From(item, string.Empty));
                })
            .WithTags("Marketplace (Admin)")
            .RequirePermissions(AiPermissions.Marketplace.Share)
            .WithSummary("AI_CancelAccessRequest")
            .WithDisplayName("Cancel Access Request API")
            .Produces<ApiResponse<AccessRequestDto>>();
    }
}
