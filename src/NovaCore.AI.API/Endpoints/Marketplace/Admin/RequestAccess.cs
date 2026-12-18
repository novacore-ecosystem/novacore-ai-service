using NovaCore.AI.Application.Packages;

namespace NovaCore.AI.API.Endpoints.Marketplace.Admin;

public sealed record AccessRequestBody(
    string RequesterName,
    string? Message);

public sealed class RequestAccessEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app
            .MapPost(
                "/admin/marketplace/packages/{id:guid}/access-requests",
                async (
                    [FromRoute] Guid id,
                    [FromBody] AccessRequestBody request,
                    [FromServices] AccessRequestService service,
                    CancellationToken ct = default) =>
                {
                    var item = await service.RequestAsync(id, request.RequesterName, request.Message, ct);
                    return ApiResponse<AccessRequestDto>.Ok(AccessRequestDto.From(item, string.Empty));
                })
            .WithTags("Marketplace (Admin)")
            .RequirePermissions(AiPermissions.Marketplace.Share)
            .WithSummary("AI_RequestAccess")
            .WithDisplayName("Request Access API")
            .Produces<ApiResponse<AccessRequestDto>>();
    }
}
