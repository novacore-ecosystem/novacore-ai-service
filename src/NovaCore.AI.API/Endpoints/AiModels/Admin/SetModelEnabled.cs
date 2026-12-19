using NovaCore.AI.Application.Features.Models.Commands.SetModelEnabled;
using NovaCore.AI.Application.Features.Models.DTOs;

namespace NovaCore.AI.API.Endpoints.AiModels.Admin;

public sealed record SetModelEnabledRequest(bool Enabled);

public sealed class SetModelEnabledEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Set Model Enabled API",
        "",
        "## User story",
        "As a platform admin, I switch a model on or off without deleting it.",
        "",
        "## Notes",
        "- A disabled model is no longer resolved; features using it fail until reconfigured.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPut("/admin/ai-models/{provider}/{model}/enabled", async (
            [FromRoute] string provider,
            [FromRoute] string model,
            [FromBody] SetModelEnabledRequest request,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var id = ModelDefinition.BuildId(provider, model);
            var command = new SetModelEnabledCommand(id, request.Enabled);
            await sender.Send(command, ct);
            return ApiResponse<bool>.Ok(request.Enabled);
        })
        .WithTags("AiModels (Admin)")
        .RequirePermissions(AiPermissions.Model.Manage)
        .WithSummary("AI_SetModelEnabled")
        .WithDisplayName("Set Model Enabled API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<bool>>();
    }
}
