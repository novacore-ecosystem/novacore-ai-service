using NovaCore.AI.Application.Features.Composition.Commands.SetAssignment;
using NovaCore.AI.Application.Features.Composition.DTOs;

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
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var command = new SetAssignmentCommand(
                request.Application,
                request.Feature,
                request.ConfigurationId,
                request.MaxTokens,
                request.IsActive ?? true);
            var item = await sender.Send(command, ct);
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
