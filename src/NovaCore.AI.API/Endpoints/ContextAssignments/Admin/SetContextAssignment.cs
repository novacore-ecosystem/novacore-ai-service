using NovaCore.AI.Application.Composition;

namespace NovaCore.AI.API.Endpoints.ContextAssignments.Admin;

public sealed record SetAssignmentRequest(
    string Application,
    string Feature,
    Guid ConfigurationId,
    int? MaxTokens,
    bool? IsActive);

public sealed class SetContextAssignmentEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app
            .MapPut(
                "/admin/context/assignments",
                async (
                    [FromBody] SetAssignmentRequest request,
                    [FromServices] ContextConfigService service,
                    CancellationToken ct = default) =>
                {
                    var item = await service.AssignAsync(
                        request.Application,
                        request.Feature,
                        request.ConfigurationId,
                        request.MaxTokens,
                        request.IsActive ?? true,
                        ct);
                    return ApiResponse<AssignmentDto>.Ok(AssignmentDto.From(item));
                })
            .WithTags("ContextAssignments (Admin)")
            .RequirePermissions(AiPermissions.Context.Manage)
            .WithSummary("AI_SetContextAssignment")
            .WithDisplayName("Set Context Assignment API")
            .Produces<ApiResponse<AssignmentDto>>();
    }
}
