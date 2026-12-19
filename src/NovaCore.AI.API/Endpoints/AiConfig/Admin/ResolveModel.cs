using NovaCore.AI.Application.Features.Models.Queries.ResolveModel;
namespace NovaCore.AI.API.Endpoints.AiConfig.Admin;

public sealed record ResolveModelRequest(
    string Application,
    string Feature,
    ModelCapabilities? Required,
    ModelTier? Tier);

public sealed class ResolveModelEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Resolve Model API",
        "",
        "## User story",
        "As a tenant admin, I preview which model and credential a feature would use.",
        "",
        "## Notes",
        "- Nothing is executed or billed.",
        "",
        "## Values",
        "- `required`: comma separated flags, e.g. `Chat, Vision`",
        "- `tier`: `Economy` | `Standard` | `Advanced` | `Premium`",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPost("/admin/ai-config/resolve", async (
            [FromBody] ResolveModelRequest request,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var modelRequest = new ModelRequest(
                request.Application,
                request.Feature,
                request.Required ?? ModelCapabilities.Chat,
                request.Tier);
            var query = new ResolveModelQuery(modelRequest);
            var resolved = await sender.Send(query, ct);
            return ApiResponse<ResolvedModel>.Ok(resolved);
        })
        .WithTags("AiConfig (Admin)")
        .RequirePermissions(AiPermissions.Config.View)
        .WithSummary("AI_ResolveModel")
        .WithDisplayName("Resolve Model API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<ResolvedModel>>();
    }
}
