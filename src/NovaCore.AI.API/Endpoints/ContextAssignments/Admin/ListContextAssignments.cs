using NovaCore.AI.Application.Composition;

namespace NovaCore.AI.API.Endpoints.ContextAssignments.Admin;

public sealed class ListContextAssignmentsEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# List Context Assignments API",
        "",
        "## User story",
        "As a tenant admin, I see which configuration feeds which application feature.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapGet("/admin/context/assignments", async (
            [FromServices] ContextConfigService service,
            CancellationToken ct = default) =>
        {
            var items = await service.ListAssignmentsAsync(ct);
            var dtos = items.Select(AssignmentDto.From).ToArray();
            return ApiResponse<AssignmentDto[]>.Ok(dtos);
        })
        .WithTags("ContextAssignments (Admin)")
        .RequirePermissions(AiPermissions.Context.View)
        .WithSummary("AI_ListContextAssignments")
        .WithDisplayName("List Context Assignments API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<AssignmentDto[]>>();
    }
}
