using NovaCore.AI.Application.Features.Composition.Commands.DeleteConfiguration;
using NovaCore.AI.Application.Features.Composition.DTOs;

namespace NovaCore.AI.API.Endpoints.ContextConfigurations.Admin;

public sealed class DeleteContextConfigurationEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Delete Context Configuration API",
        "",
        "## User story",
        "As a context manager, I delete a configuration I no longer use.",
        "",
        "## Notes",
        "- Fails with 409 while assignments still use it.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapDelete("/admin/context/configurations/{id:guid}", async (
            [FromRoute] Guid id,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var command = new DeleteConfigurationCommand(id);
            await sender.Send(command, ct);
            return ApiResponse<bool>.Ok(true);
        })
        .WithTags("ContextConfigurations (Admin)")
        .RequirePermissions(AiPermissions.Context.Manage)
        .WithSummary("AI_DeleteContextConfiguration")
        .WithDisplayName("Delete Context Configuration API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<bool>>();
    }
}
