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
    private readonly string[] API_DESC = [
        "# Set Context Assignment API",
        "",
        "## User story",
        "As a tenant admin, I assign a context configuration to an application feature.",
        "",
        "## Notes",
        "- Feature `*` matches any feature of the application; an exact feature wins over `*`.",
        "- `maxTokens` caps the composed text; files beyond the budget are dropped whole and reported.",
        "- Assigning does not create or change files.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPut("/admin/context/assignments", async (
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
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<AssignmentDto>>();
    }
}
